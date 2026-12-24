namespace Slate.ActionClips
{
	[Category("Utility")]
	public class DebugLog : DirectorActionClip
	{
		[LeftToggle]
		public bool neverSkip;

		public string text;

		public override string info => $"Debug Log\n'{text}'";

		protected override void OnEnter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((Slate.IDirectable)(this)).WithinBufferTriggerRange((((Slate.IDirector)(((Slate.ActionClip)(this)).root)).currentTime), (((Slate.ActionClip)(this)).startTime), ((neverSkip ? ((byte)1) : ((byte)0))) != 0))
					{
						break;
					}
					return;
				case 0:
					UnityEngine.Debug.Log(($"<b>Cutscene:</b> {text}"));
					return;
				}
				num = 0;
			}
		}
	}
}
