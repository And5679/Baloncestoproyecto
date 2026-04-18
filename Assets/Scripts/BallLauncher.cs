using UnityEngine;

public class BallLauncher : MonoBehaviour
{
    [Header("Ball")]
    public GameObject ballPrefab;

    [Header("Launch Settings")]
    public float minAngle = 30f;
    public float maxAngle = 75f;
    public float angleSpeed = 50f;
    public float maxPower = 14f;
    public float minPower = 2f;
    public float chargeSpeed = 8f;

    [Header("Aim Visuals")]
    public LineRenderer aimLine;
    public float aimLineLength = 2.5f;
    public LineRenderer trajectoryLine;
    public int trajectoryPoints = 25;

    [Header("Ball Settings")]
    public float ballGravity = 1.8f;
    public float ballMass = 0.5f;
    public float ballDrag = 0.1f;
    public float ballAngularDrag = 0.3f;

    private float currentAngle = 50f;
    private float currentPower;
    private bool isCharging;
    private bool canShoot = true;
    private GameObject currentBall;

    void Start()
    {
        SpawnBall();
        UpdateAimVisual();
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateAngleDisplay(currentAngle);
            GameManager.Instance.UpdatePowerBar(0f, 0f);
        }
    }

    void Update()
    {
        if (!canShoot) return;

        HandleAngleInput();
        HandlePowerInput();
        UpdateAimVisual();
        UpdateTrajectoryPreview();
    }

    private void HandleAngleInput()
    {
        if (Input.GetKey(KeyCode.W))
            currentAngle += angleSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.S))
            currentAngle -= angleSpeed * Time.deltaTime;

        currentAngle = Mathf.Clamp(currentAngle, minAngle, maxAngle);

        if (GameManager.Instance != null)
            GameManager.Instance.UpdateAngleDisplay(currentAngle);
    }

    private void HandlePowerInput()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isCharging = true;
            currentPower = minPower;
        }

        if (isCharging && Input.GetKey(KeyCode.Space))
        {
            currentPower = Mathf.Min(currentPower + chargeSpeed * Time.deltaTime, maxPower);
            float normalized = (currentPower - minPower) / (maxPower - minPower);
            if (GameManager.Instance != null)
                GameManager.Instance.UpdatePowerBar(normalized, currentPower);
        }

        if (isCharging && Input.GetKeyUp(KeyCode.Space))
        {
            Launch();
            isCharging = false;
        }
    }

    private void Launch()
    {
        if (currentBall == null) return;

        var rb = currentBall.GetComponent<Rigidbody2D>();
        if (rb == null) return;

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = ballGravity;
        rb.mass = ballMass;
        rb.linearDamping = ballDrag;
        rb.angularDamping = ballAngularDrag;

        float rad = currentAngle * Mathf.Deg2Rad;
        Vector2 direction = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
        rb.AddForce(direction * currentPower, ForceMode2D.Impulse);
        rb.AddTorque(-2f, ForceMode2D.Impulse);

        canShoot = false;
        currentPower = 0f;

        if (GameManager.Instance != null)
            GameManager.Instance.UpdatePowerBar(0f, 0f);

        if (trajectoryLine != null)
            trajectoryLine.positionCount = 0;

        Invoke(nameof(ResetShot), 3f);
    }

    private void ResetShot()
    {
        if (currentBall != null)
            Destroy(currentBall);

        SpawnBall();
        canShoot = true;
    }

    private void SpawnBall()
    {
        if (ballPrefab == null) return;

        currentBall = Instantiate(ballPrefab, transform.position, Quaternion.identity);
        var rb = currentBall.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.bodyType = RigidbodyType2D.Kinematic;
    }

    private void UpdateAimVisual()
    {
        if (aimLine == null) return;

        float rad = currentAngle * Mathf.Deg2Rad;
        Vector3 dir = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f);

        aimLine.SetPosition(0, transform.position);
        aimLine.SetPosition(1, transform.position + dir * aimLineLength);
    }

    private void UpdateTrajectoryPreview()
    {
        if (trajectoryLine == null) return;

        float power = isCharging ? currentPower : minPower;
        if (power < 0.1f) { trajectoryLine.positionCount = 0; return; }

        float rad = currentAngle * Mathf.Deg2Rad;
        Vector2 vel = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * (power / ballMass);
        Vector2 pos = (Vector2)transform.position;
        float gravity = Physics2D.gravity.y * ballGravity;
        float dt = 0.08f;

        trajectoryLine.positionCount = trajectoryPoints;
        for (int i = 0; i < trajectoryPoints; i++)
        {
            trajectoryLine.SetPosition(i, new Vector3(pos.x, pos.y, 0f));
            vel.y += gravity * dt;
            pos += vel * dt;
        }
    }
}
