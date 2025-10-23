using System.Collections;
using UnityEngine;

namespace ProjectFiles.Scripts.Mono
{
    public class VFXLifeTimer:MonoBehaviour
    {
        [SerializeField] private float lifeTime;

        private void OnEnable()
        {
            StartCoroutine(LifeTimerDelay());
        }

        private IEnumerator LifeTimerDelay()
        {
            yield return new WaitForSeconds(lifeTime);
            gameObject.SetActive(false);
        }
    }
}