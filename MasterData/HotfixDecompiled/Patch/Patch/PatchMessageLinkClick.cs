namespace Patch
{
	public class PatchMessageLinkClick : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		public Action<string> OnLink;

		public void OnPointerClick(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(707))
			{
				WrappersManagerImpl.GetPatch(707).__Gen_Wrap_3(this, eventData);
			}
			else
			{
				if (OnLink == null)
				{
					return;
				}
				TMP_Text component = GetComponent<TMP_Text>();
				if (component == null)
				{
					return;
				}
				Camera camera = eventData.pressEventCamera;
				if (camera == null)
				{
					Canvas componentInParent = GetComponentInParent<Canvas>();
					if (componentInParent != null && componentInParent.renderMode != RenderMode.ScreenSpaceOverlay)
					{
						camera = componentInParent.worldCamera;
					}
				}
				int num = TMP_TextUtilities.FindIntersectingLink(component, eventData.position, camera);
				if (num >= 0)
				{
					OnLink(component.textInfo.linkInfo[num].GetLinkID());
				}
			}
		}
	}
}
