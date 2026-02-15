using UnityEngine;
using System.Collections;

public class DamageEffect : MonoBehaviour
{
   private SpriteRenderer spriteRenderer;
   private Color originalColor;

   void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
    }

    public void Flash()
    {
        StartCoroutine(FlashRed());
    }

     IEnumerator FlashRed()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = originalColor;
    }
}
