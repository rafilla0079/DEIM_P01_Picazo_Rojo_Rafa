using UnityEngine;

public class FakeJump : MonoBehaviour
{
    public SpriteRenderer plr;
    public Sprite idleSprite;
    public Sprite jumpSprite;

    public float jumpDuration = 1f;
    private bool isJumping = false;
    private float timer = 0f;

    void Update()
    {
        if (isJumping)
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                isJumping = false;
                plr.sprite = idleSprite;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        StartFakeJump();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        StartFakeJump();
    }

    void StartFakeJump()
    {
        if (isJumping) return;

        isJumping = true;
        timer = jumpDuration;
        plr.sprite = jumpSprite;
    }
}
