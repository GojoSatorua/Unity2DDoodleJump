using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class JetpackBonus : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private Rigidbody2D playerRb;
    [SerializeField] private GameObject jetpackObject;
    [SerializeField] private Animator jetpackAnimator;

    [Header("Настройки бонуса")]
    [SerializeField] private float duration = 3f;
    [SerializeField] private float upwardSpeed = 8f;
    [SerializeField] private int charges;

    private Coroutine bonusRoutine;
    private bool isActive;
    private float currentDuration;

    public bool HasCharge => charges > 0;

    private void Awake()
    {
        if (playerRb == null)
            playerRb = GetComponent<Rigidbody2D>();

        currentDuration = duration;
        SetJetpackVisible(false);
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.jKey.wasPressedThisFrame && charges > 0 && !isActive)
        {
            charges--;
            bonusRoutine = StartCoroutine(BonusTimer(currentDuration));
        }
    }

    private void FixedUpdate()
    {
        if (!isActive || playerRb == null) return;

        Vector2 velocity = playerRb.linearVelocity;
        velocity.y = upwardSpeed;
        playerRb.linearVelocity = velocity;
    }

    public void GrantJetpack(int amount = 1, float customDuration = -1f)
    {
        charges += Mathf.Max(1, amount);
        if (customDuration > 0f)
            currentDuration = customDuration;
    }

    private IEnumerator BonusTimer(float activeTime)
    {
        isActive = true;
        SetJetpackVisible(true);

        yield return new WaitForSeconds(activeTime);

        isActive = false;
        SetJetpackVisible(false);
        bonusRoutine = null;
    }

    private void SetJetpackVisible(bool visible)
    {
        if (jetpackObject != null)
            jetpackObject.SetActive(visible);

        if (jetpackAnimator != null)
            jetpackAnimator.enabled = visible;
    }
}