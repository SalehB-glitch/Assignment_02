using UnityEngine;

public class UtilityFunctions : MonoBehaviour
{
   // Returns true when the given state is NOT playing, or when it reached its end.
   public static bool IsAnimationFinished(Animator animator, string animationName)
   {
      if (animator == null) return true;

      // get current state
      AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

      if (stateInfo.IsName(animationName))
      {
         // check if state finished
         return stateInfo.normalizedTime >= 1.0f;
      }

      return true;
   }

   // Returns true while the animator is currently inside the given state.
   public static bool IsAnimationPlaying(Animator animator, string animationName)
   {
      if (animator == null) return false;

      AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
      return stateInfo.IsName(animationName);
   }
}
