namespace Slate.ActionClips
{
	public class InteractableTrigger : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		public Transform targetActor;

		public void OnPointerClick(PointerEventData eventData)
		{
			CharacterAnimator characterAnimator = ((UnityEngine.Component)(targetActor)).GetComponent<CharacterAnimator>();
			((EventDispatcherSystem)(EventDispatcherSystem.Instance)).FireEventGlobal((InteractEvent)(new InteractEvent(characterAnimator)));
		}
	}
}
