using UnityEngine;
using UnityEngine.UI;

namespace TAU.Presentation
{
    /// <summary>
    /// Lightweight 2D talking-avatar animator: swaps closed/open/blink sprites,
    /// adds natural blinking and subtle speech/breathing motion.
    /// </summary>
    public sealed class TalkingAvatar2D : MonoBehaviour
    {
        [SerializeField] private Image targetImage;

        private Sprite closedSprite;
        private Sprite openSprite;
        private Sprite blinkSprite;

        private bool isTalking;
        private float talkTimer;
        private bool mouthOpen;
        private float blinkCooldown = 2.6f;
        private float blinkRemaining;
        private Vector3 baseScale = Vector3.one;
        private Vector2 baseAnchoredPos;
        private RectTransform rectTransform;

        private void Awake()
        {
            if (targetImage == null)
            {
                targetImage = GetComponent<Image>();
            }
            rectTransform = GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                baseAnchoredPos = rectTransform.anchoredPosition;
                baseScale = rectTransform.localScale;
            }
        }

        public void SetCharacterSprites(Sprite closed, Sprite open, Sprite blink)
        {
            closedSprite = closed;
            openSprite = open != null ? open : closed;
            blinkSprite = blink != null ? blink : closed;
            mouthOpen = false;
            blinkRemaining = 0f;
            ApplyCurrentSprite();
        }

        public void SetTalking(bool talking)
        {
            isTalking = talking;
            if (!talking)
            {
                mouthOpen = false;
                ApplyCurrentSprite();
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            // Blinking timer
            if (blinkRemaining > 0f)
            {
                blinkRemaining -= dt;
                if (blinkRemaining <= 0f)
                {
                    ApplyCurrentSprite();
                }
            }
            else
            {
                blinkCooldown -= dt;
                if (blinkCooldown <= 0f)
                {
                    blinkRemaining = 0.13f;
                    blinkCooldown = Random.Range(2.4f, 4.6f);
                    ApplyCurrentSprite();
                }
            }

            // Lip-sync frame toggle while talking
            if (isTalking)
            {
                talkTimer += dt;
                if (talkTimer >= 0.11f)
                {
                    talkTimer = 0f;
                    mouthOpen = !mouthOpen;
                    ApplyCurrentSprite();
                }
            }

            // Subtle breathing + speech bounce
            if (rectTransform != null)
            {
                float breath = Mathf.Sin(Time.time * 2.1f) * 0.012f;
                float bounce = isTalking ? Mathf.Abs(Mathf.Sin(Time.time * 13f)) * 5.5f : 0f;
                rectTransform.localScale = new Vector3(
                    baseScale.x * (1f - breath * 0.4f),
                    baseScale.y * (1f + breath),
                    baseScale.z);
                rectTransform.anchoredPosition = new Vector2(baseAnchoredPos.x, baseAnchoredPos.y + bounce);
            }
        }

        private void ApplyCurrentSprite()
        {
            if (targetImage == null) return;

            if (blinkRemaining > 0f && blinkSprite != null)
            {
                targetImage.sprite = blinkSprite;
            }
            else if (isTalking && mouthOpen && openSprite != null)
            {
                targetImage.sprite = openSprite;
            }
            else if (closedSprite != null)
            {
                targetImage.sprite = closedSprite;
            }
        }
    }
}
