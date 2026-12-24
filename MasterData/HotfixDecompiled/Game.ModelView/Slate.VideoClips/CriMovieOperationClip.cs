namespace Slate.VideoClips
{
	[Attachable(new System.Type[] { typeof(CriMovieTrack) })]
	[Name("视频操作")]
	public class CriMovieOperationClip : ActionClip
	{
		private bool _firstGUI;

		private bool _videoPrepared;

		private bool _isInit;

		public EVideoOperationType operation = (EVideoOperationType)(1);

		public override string info => ZString.Format((string)("视频操作 {0}"), (string)(operation.ToString()));

		private CriMovieTrack track => (CriMovieTrack)((Slate.ActionClip)(this)).parent;

		protected override void OnEnter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((CriMovieTrack)(((CriMovieOperationClip)(this)).track)).PauseVideo((((byte)(0))) != 0);
					goto IL_0103;
				case 4:
					((CriMovieTrack)(((CriMovieOperationClip)(this)).track)).ResumeVideo((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0103;
				case 3:
					((CriMovieTrack)(((CriMovieOperationClip)(this)).track)).StopVideo((((byte)(0))) != 0);
					goto IL_0103;
				case 0:
					switch (operation)
					{
					case EVideoOperationType.Resume:
						num = 4;
						goto end_IL_0007;
					case EVideoOperationType.Pause:
						num = 2;
						goto end_IL_0007;
					case EVideoOperationType.Stop:
						num = 3;
						goto end_IL_0007;
					}
					goto IL_0103;
				default:
					if ((UnityEngine.Object)(((CriMovieOperationClip)(this)).track) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0103;
				case 5:
					{
						((Slate.ActionClip)(this)).OnEnter();
						return;
					}
					IL_0103:
					num = 5;
					break;
					end_IL_0007:
					break;
				}
			}
		}
	}
}
