namespace VGame.YIUI
{
	[RequireComponent(typeof(Button))]
	public class UIButtonSound : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		public int soundId;

		public void OnPointerClick(PointerEventData eventData)
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((soundId), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}
	}
}
