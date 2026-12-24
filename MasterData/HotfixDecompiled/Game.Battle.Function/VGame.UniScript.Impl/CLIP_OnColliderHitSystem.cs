namespace VGame.UniScript.Impl
{
	public static class CLIP_OnColliderHitSystem
	{
		public static void OnAttackHit(this CLIP_OnColliderHit clip, Evt_ColliderHit evt)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_0078;
			IL_0078:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (clip.correctPos)
					{
						num = 5;
						continue;
					}
					goto IL_0070;
				case 0:
					if (evt.Defender != null)
					{
						num = 4;
						continue;
					}
					goto IL_0070;
				case 4:
					((Unit)(evt.Attacker)).Position = (new TSVector(((Unit)(evt.Defender)).Position.x, ((Unit)(evt.Attacker)).Position.y, ((Unit)(evt.Defender)).Position.z));
					goto IL_0070;
				case 1:
					if (evt.ColliderCheckType == clip.colliderType)
					{
						num = 2;
						continue;
					}
					return;
				case 5:
					if (evt.Attacker != null)
					{
						num = 0;
						continue;
					}
					goto IL_0070;
				case 3:
					{
						((EventClip)(clip)).Trigger();
						return;
					}
					IL_0070:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((204029719));
			goto IL_0078;
		}
	}
}
