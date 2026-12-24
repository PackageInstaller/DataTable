namespace VGame.FunctionView.Biz.Audio
{
	[Event(SceneType.Client)]
	public class OnPlaySoundUICloseTweenEvent : AEvent<Evt_PlaySoundUICloseTween>
	{
		protected override void Run(Scene scene, Evt_PlaySoundUICloseTween evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (evt.Category == (EUICategory)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						break;
					}
					return;
				case 1:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Add((833470000), (-833439961))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				}
				num = 1;
			}
		}
	}
}
