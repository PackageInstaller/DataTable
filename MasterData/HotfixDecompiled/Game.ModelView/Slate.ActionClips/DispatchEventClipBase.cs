namespace Slate.ActionClips
{
	public abstract class DispatchEventClipBase : ActionClip
	{
		public enum EEventType
		{
			EventDispatcher = 1,
			EventSystem
		}

		public EEventType EventType = (EEventType)ExprUtility.Xor((-2097817526), (-2097817525));
	}
}
