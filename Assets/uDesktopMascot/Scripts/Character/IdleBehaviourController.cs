using UnityEngine;

namespace uDesktopMascot
{
    /// <summary>
    /// マスコットのアイドル挙動を管理する
    /// </summary>
    public class IdleBehaviourController : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private string[] triggers = {"Relax", "Exercise", "ReadBook", "PlayGame"};
        [SerializeField] private float minInterval = 10f;
        [SerializeField] private float maxInterval = 30f;

        private float _timer;
        private float _nextTime;

        private void Start()
        {
            if (animator == null)
            {
                animator = GetComponent<Animator>();
            }
            ScheduleNext();
        }

        private void Update()
        {
            _timer += Time.deltaTime;
            if (_timer >= _nextTime)
            {
                PlayRandomTrigger();
                ScheduleNext();
            }
        }

        private void ScheduleNext()
        {
            _timer = 0f;
            _nextTime = Random.Range(minInterval, maxInterval);
        }

        private void PlayRandomTrigger()
        {
            if (animator == null || triggers.Length == 0) return;
            var trigger = triggers[Random.Range(0, triggers.Length)];
            animator.SetTrigger(trigger);
        }
    }
}
