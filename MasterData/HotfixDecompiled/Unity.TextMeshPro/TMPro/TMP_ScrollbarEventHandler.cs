namespace TMPro
{
	public class TMP_ScrollbarEventHandler : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, ISelectHandler, IDeselectHandler
	{
		public bool isSelected;

		public void OnPointerClick(PointerEventData eventData)
		{
			UnityEngine.Debug.Log("Scrollbar click...");
		}

		public void OnSelect(BaseEventData eventData)
		{
			UnityEngine.Debug.Log("Scrollbar selected");
			isSelected = true;
		}

		public void OnDeselect(BaseEventData eventData)
		{
			UnityEngine.Debug.Log("Scrollbar De-Selected");
			isSelected = false;
		}
	}
}
