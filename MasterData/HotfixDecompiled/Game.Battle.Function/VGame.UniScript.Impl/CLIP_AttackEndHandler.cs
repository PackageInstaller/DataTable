namespace VGame.UniScript.Impl
{
	public class CLIP_AttackEndHandler : AActionClipHandler<CLIP_AttackEnd>
	{
		public override void OnEnter(CLIP_AttackEnd clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_004c;
			IL_004c:
			num = 1;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					BattleUtil.AttackEnd((Unit)(unit));
					return;
				case 3:
					if (((Entity)(unit)).Domain != null)
					{
						num = 2;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((199438380));
			goto IL_004c;
		}
	}
}
