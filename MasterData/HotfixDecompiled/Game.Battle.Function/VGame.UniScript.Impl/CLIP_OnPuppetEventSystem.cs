namespace VGame.UniScript.Impl
{
	public static class CLIP_OnPuppetEventSystem
	{
		public static void OnPupetEvent(this CLIP_OnPuppetEvent clip, Evt_OnPupetEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_008a;
			IL_008a:
			num = 3;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			PuppetOwnerComponent puppetOwnerComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 5;
					continue;
				case 2:
					((EventClip)(clip)).Trigger();
					return;
				case 3:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 0;
						continue;
					}
					return;
				case 5:
					puppetOwnerComponent = ((Entity)(unit)).GetComponent<PuppetOwnerComponent>();
					if (puppetOwnerComponent != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					if (((PuppetOwnerComponent)(puppetOwnerComponent)).CheckPuppetEvent(((clip.bAny ? ((byte)1) : ((byte)0))) != 0, (string)(clip.pupetKey), (string)(clip.eventStr)))
					{
						num = 2;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((1400560831), (245334372))));
			goto IL_008a;
		}
	}
}
