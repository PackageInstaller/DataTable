namespace VGame.UniScript.Impl
{
	public class CLIP_RoundEndHandler : AActionClipHandler<CLIP_RoundEnd>
	{
		public override void OnEnter(CLIP_RoundEnd clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0092;
			IL_0092:
			num = 1;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					BattleUtil.RoundEnd((Unit)(unit));
					return;
				case 1:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 3;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((453326164));
			goto IL_0092;
		}
	}
}
