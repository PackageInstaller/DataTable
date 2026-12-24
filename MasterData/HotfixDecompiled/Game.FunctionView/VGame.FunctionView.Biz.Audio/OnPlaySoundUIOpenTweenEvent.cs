namespace VGame.FunctionView.Biz.Audio
{
	[Event(SceneType.Client)]
	public class OnPlaySoundUIOpenTweenEvent : AEvent<Evt_PlaySoundUIOpenTween>
	{
		protected override void Run(Scene scene, Evt_PlaySoundUIOpenTween evt)
		{
			int num = 3;
			EUICategory category = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30038), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					return;
				default:
					category = evt.Category;
					num = ((category == (EUICategory)(1)) ? 2 : 0);
					break;
				case 0:
					if (category != (EUICategory)2)
					{
						return;
					}
					num = 1;
					break;
				case 1:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30045), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				}
			}
		}
	}
}
