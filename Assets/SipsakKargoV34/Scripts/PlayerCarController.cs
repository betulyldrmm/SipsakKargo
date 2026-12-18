using UnityEngine;
namespace SipsakKargo.V34
{
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerCarController : MonoBehaviour
{
    public float acceleration = 9, maxSpeed = 6, reverseSpeed = 3, turnSpeed = 160, brakePower = 15;
    Rigidbody2D rb;
    Vector2 spawn;
    float spawnRotation, throttle, steering, lastCrash = -10;
    bool braking;
    public float CurrentSpeed => rb ? rb.linearVelocity.magnitude : 0;
    void Awake() {
        rb = GetComponent<Rigidbody2D>(); spawn = rb.position; spawnRotation = rb.rotation;
        rb.gravityScale = 0; rb.linearDamping = 1.1f; rb.angularDamping = 5;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }
    void Update() {
        bool playing = GameManager.Instance && GameManager.Instance.State == GameManager.GameState.Playing;
        throttle = playing ? KargoInput.Gas : 0; steering = playing ? KargoInput.Turn : 0;
        braking = playing && KargoInput.Brake;
    }
    void FixedUpdate() {
        if (!GameManager.Instance || GameManager.Instance.State != GameManager.GameState.Playing) return;
        Vector2 safe = CityLayout.ClampVehicle(rb.position,DeliveryManager.Instance?DeliveryManager.Instance.unlockedStage:0);
        if ((rb.position - safe).sqrMagnitude > .00001f) {
            rb.position = safe; rb.linearVelocity = Vector2.zero; rb.angularVelocity = 0;
        }
        Vector2 forward = transform.up;
        float speed = Vector2.Dot(rb.linearVelocity, forward);
        Vector2 side = rb.linearVelocity - forward * speed;
        rb.linearVelocity -= side * Mathf.Clamp01(8 * Time.fixedDeltaTime);
        if (braking) rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, Vector2.zero, brakePower * Time.fixedDeltaTime);
        else {
            rb.AddForce(forward * throttle * acceleration);
            rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, throttle < 0 ? reverseSpeed : maxSpeed);
        }
        float direction = speed < -.1f ? -1 : 1;
        rb.MoveRotation(rb.rotation - steering * turnSpeed * direction * Mathf.Clamp01(Mathf.Abs(speed) / 1.4f) * Time.fixedDeltaTime);
    }
    public void ResetCar() {
        rb.position = spawn; rb.rotation = spawnRotation; rb.linearVelocity = Vector2.zero; rb.angularVelocity = 0;
        throttle = steering = 0; braking = false; lastCrash = -10;
    }
    void OnCollisionEnter2D(Collision2D c) {
        if (!GameManager.Instance || GameManager.Instance.State != GameManager.GameState.Playing || Time.time - lastCrash < .65f) return;
        if (c.relativeVelocity.magnitude < 1.2f) return;
        lastCrash = Time.time;
        if (DeliveryManager.Instance) DeliveryManager.Instance.ApplyDamage(Mathf.Clamp(c.relativeVelocity.magnitude * 5, 5, 28));
        if (AudioManager.Instance) AudioManager.Instance.PlayCrash();
    }
}

}
