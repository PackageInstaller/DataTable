namespace VGame.UniScript.Impl
{
	public static class CLIP_CheckDefenderStateOnHitSystem
	{
		public static void OnHit(this CLIP_CheckDefenderStateOnHit clip, Evt_DefenderHitState evt)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_000b;
			IL_000b:
			ECheckDefenderType checkType = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((EventClip)(clip)).Trigger();
					return;
				case 7:
					if (clip.stateList.Contains(evt.HitState))
					{
						num = 5;
						continue;
					}
					return;
				case 3:
					if (clip.bGuildHit == ((evt.bHasRestGuild ? 1 : 0) == 0))
					{
						return;
					}
					goto IL_012a;
				case 1:
					checkType = clip.checkType;
					num = ((checkType != ECheckDefenderType.AttackResult) ? 8 : 6);
					continue;
				case 8:
					if (checkType == (ECheckDefenderType)(1))
					{
						num = 7;
						continue;
					}
					return;
				case 6:
					if (clip.resultList.Contains(evt.AttackResult))
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					if (evt.AttackResult == (EAttackResult)(1))
					{
						num = 3;
						continue;
					}
					goto IL_012a;
				case 0:
					{
						((EventClip)(clip)).Trigger();
						return;
					}
					IL_012a:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-649741782), (-934140725))));
			goto IL_003a;
		}
	}
}
