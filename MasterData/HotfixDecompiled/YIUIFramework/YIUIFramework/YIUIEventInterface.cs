namespace YIUIFramework
{
	public abstract class YIUIEventInterface
	{
		public static YIUIEventInterface Instance;

		public abstract void OnOpenPanelStart(PanelInfo info);

		public abstract void OnOpenPanelAfter(PanelInfo info);

		public abstract void OnClosePanelStart(PanelInfo info);

		public abstract void OnUIOpenTweenStart(BaseWindow panel);

		public abstract void OnUIOpenTweenAfter(BaseWindow panel);

		public abstract void OnUICloseTweenStart(BaseWindow panel);

		public abstract void OnUICloseTweenAfter(BaseWindow panel);

		public abstract void PlaySound(int btnAudioId);

		public abstract void PublishUIAnimFrameEvent(string eventName);
	}
}
