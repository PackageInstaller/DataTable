namespace VGame.ModelView
{
	public class AudioInit : MonoBehaviour
	{
		private void Awake()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).InitAuido();
		}
	}
}
