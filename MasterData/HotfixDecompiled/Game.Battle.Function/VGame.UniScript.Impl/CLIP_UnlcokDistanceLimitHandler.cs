namespace VGame.UniScript.Impl
{
	public class CLIP_UnlcokDistanceLimitHandler : AActionClipHandler<CLIP_UnlcokDistanceLimit>
	{
		public override void OnEnter(CLIP_UnlcokDistanceLimit clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0053;
			IL_0053:
			num = 3;
			goto IL_0008;
			IL_0008:
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					num2 = TraceRt.WI((num3), (365804373));
					goto IL_00d7;
				case 3:
					if (!((CLIP_UnlcokDistanceLimit)(clip)).bUnlock)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					Unit.DistanceLimitUnlock = num3;
					return;
				case 2:
					{
						((CLIP_UnlcokDistanceLimit)(clip)).bUnlock = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
						num2 = Unit.DistanceLimitUnlock + (1);
						if (TraceRt.On)
						{
							num3 = num2;
							num = 0;
							continue;
						}
						goto IL_00d7;
					}
					IL_00d7:
					num3 = num2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((24309344));
			goto IL_0053;
		}

		public override void OnExit(CLIP_UnlcokDistanceLimit clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_005b;
			IL_005b:
			num = 5;
			goto IL_0008;
			IL_0008:
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					Unit.DistanceLimitUnlock = num3;
					goto IL_0033;
				case 5:
					if (((CLIP_UnlcokDistanceLimit)(clip)).bUnlock)
					{
						num = 4;
						continue;
					}
					goto IL_0033;
				case 4:
					((CLIP_UnlcokDistanceLimit)(clip)).bUnlock = (((byte)(0))) != 0;
					num2 = Unit.DistanceLimitUnlock - (1);
					if (TraceRt.On)
					{
						num3 = num2;
						num = 1;
						continue;
					}
					goto IL_00cb;
				case 1:
					num2 = TraceRt.WI((num3), (43099961));
					goto IL_00cb;
				case 2:
					{
						((AActionClipHandler<CLIP_UnlcokDistanceLimit>)(this)).OnExit((CLIP_UnlcokDistanceLimit)(clip));
						return;
					}
					IL_00cb:
					num3 = num2;
					num = 3;
					continue;
					IL_0033:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((108527948));
			goto IL_005b;
		}

		public override void OnRootDestroyed(CLIP_UnlcokDistanceLimit clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00b3;
			IL_00b3:
			num = 3;
			goto IL_000b;
			IL_000b:
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					Unit.DistanceLimitUnlock = num3;
					goto IL_00d6;
				case 3:
					if (((CLIP_UnlcokDistanceLimit)(clip)).bUnlock)
					{
						num = 5;
						continue;
					}
					goto IL_00d6;
				case 5:
					((CLIP_UnlcokDistanceLimit)(clip)).bUnlock = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					num2 = ExprUtility.Subtract((Unit.DistanceLimitUnlock), (1));
					if (TraceRt.On)
					{
						num3 = num2;
						num = 0;
						continue;
					}
					goto IL_00f8;
				case 0:
					num2 = TraceRt.WI((num3), (197461257));
					goto IL_00f8;
				case 2:
					{
						((AActionClipHandler<CLIP_UnlcokDistanceLimit>)(this)).OnRootDestroyed((CLIP_UnlcokDistanceLimit)(clip));
						return;
					}
					IL_00f8:
					num3 = num2;
					num = 1;
					continue;
					IL_00d6:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((458709063));
			goto IL_00b3;
		}
	}
}
