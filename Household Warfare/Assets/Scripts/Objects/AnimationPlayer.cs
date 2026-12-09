using UnityEditor.Animations;
using UnityEngine;

public class AnimationPlayer : MonoBehaviour
{
    [SerializeField] Animator animator;

    public void play()
    {
        animator.SetTrigger("Fire");
    }
}