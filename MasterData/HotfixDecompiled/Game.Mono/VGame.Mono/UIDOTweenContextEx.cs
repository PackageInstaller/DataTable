namespace VGame.Mono
{
	[Serializable]
	public class UIDOTweenContextEx
	{
		public string name;

		public bool bNeedInitState;

		public string initStateName;

		public List<string> abortList;

		private Sequence seq;

		public List<UITweenElement> tweens = new List<UITweenElement>();

		[HideInInspector]
		public float dynTargetFillAmount;

		public void KillALl(bool complete = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((DG.Tweening.Tween)(seq)).Kill(((complete ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if (seq != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public Sequence DoAll(float extraDelay)
		{
			switch (0)
			{
			default:
			{
				((UIDOTweenContextEx)(this)).KillALl((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				Application.isPlaying;
				Sequence sequence = DOTween.Sequence();
				seq = sequence;
				List<UITweenElement>.Enumerator enumerator = tweens.GetEnumerator();
				try
				{
					while (true)
					{
						IL_00c3:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_006a;
							}
							UITweenElement current = enumerator.Current;
							((Sequence)(seq)).Insert((extraDelay + current.delay), (DG.Tweening.Tween)(((UITweenElement)(current)).PlayTween((dynTargetFillAmount))));
							goto IL_00c3;
							continue;
							end_IL_006a:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				default:
					TweenExtensions.Play((Sequence)(seq));
					((Sequence)(seq)).SetUpdate((((byte)(1))) != 0);
					return seq;
				}
			}
			}
		}
	}
}
