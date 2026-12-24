namespace uLipSync.Timeline
{
	[ExecuteAlways]
	public class uLipSyncTimelineEvent : MonoBehaviour
	{
		public LipSyncUpdateEvent onLipSyncUpdate = new LipSyncUpdateEvent();

		private BakedFrame _frame = BakedFrame.zero;

		private bool _isTimelineActive;

		public void OnFrame(BakedFrame frame)
		{
			_frame = frame;
			_isTimelineActive = true;
		}

		public void OnStop()
		{
			_isTimelineActive = false;
		}

		private void Update()
		{
			if (_isTimelineActive)
			{
				LipSyncInfo lipSyncInfo = BakedData.GetLipSyncInfo(_frame);
				onLipSyncUpdate.Invoke(lipSyncInfo);
			}
		}
	}
}
