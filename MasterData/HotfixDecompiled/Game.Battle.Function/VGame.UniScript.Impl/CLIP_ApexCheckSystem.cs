namespace VGame.UniScript.Impl
{
	public static class CLIP_ApexCheckSystem
	{
		public static void OnFloatApex(this CLIP_ApexCheck clip, Evt_FloatApex evt)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					((EventClip)(clip)).Trigger();
					return;
				case 1:
					if ((evt.velocityY) <= (clip.targetVelocityY))
					{
						goto IL_0074;
					}
					return;
				}
				break;
				IL_0074:
				num = 0;
			}
			TraceRt.E0((469199971));
			goto IL_0031;
		}
	}
}
