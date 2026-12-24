namespace VGame.UniScript.Impl
{
	public class CLIP_WwiseStateHandler : AActionClipHandler<CLIP_WwiseState>
	{
		private string curGroup;

		private string curState;

		public override void OnEnter(CLIP_WwiseState clip)
		{
			int num;
			if (clip != null)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0098;
			IL_0098:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((CLIP_WwiseState)(clip)).state != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					if (((CLIP_WwiseState)(clip)).stateGroup != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					curGroup = ((CLIP_WwiseState)(clip)).stateGroup;
					curState = ((CLIP_WwiseState)(clip)).state;
					BattleAudioManager.SetState((string)(curGroup), (string)(curState));
					break;
				case 2:
					TraceRt.ViewEnter((216667440));
					((AActionClipHandler<CLIP_WwiseState>)(this)).OnEnter((CLIP_WwiseState)(clip));
					TraceRt.ViewExit();
					return;
				}
				break;
			}
			goto IL_0098;
		}

		public override void OnReverseEnter(CLIP_WwiseState clip)
		{
		}

		public override void OnExit(CLIP_WwiseState clip)
		{
			int num;
			if (clip != null)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0085;
			IL_0085:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((VGameAudioManager)(VGameAudioManager.Instance)).SetState((string)(curGroup), (string)("None"));
					curGroup = null;
					curState = null;
					break;
				case 0:
					if (!string.IsNullOrEmpty(curGroup))
					{
						num = 1;
						continue;
					}
					break;
				default:
					if (clip.needStopWhenClipEnd)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					TraceRt.ViewEnter((206632619));
					((AActionClipHandler<CLIP_WwiseState>)(this)).OnExit((CLIP_WwiseState)(clip));
					TraceRt.ViewExit();
					return;
				}
				break;
			}
			goto IL_0085;
		}

		public override void OnRootDestroyed(CLIP_WwiseState clip)
		{
			int num;
			if (clip != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_006e;
			IL_006e:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				default:
					if (clip.needStopWhenTimelineEnd)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					((VGameAudioManager)(VGameAudioManager.Instance)).SetState((string)(curGroup), (string)("None"));
					curGroup = null;
					curState = null;
					break;
				case 3:
					if (!string.IsNullOrEmpty(curGroup))
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					TraceRt.ViewEnter((335951097));
					((AActionClipHandler<CLIP_WwiseState>)(this)).OnRootDestroyed((CLIP_WwiseState)(clip));
					TraceRt.ViewExit();
					return;
				}
				break;
			}
			goto IL_006e;
		}
	}
}
