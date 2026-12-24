namespace VGame.Battle.Model
{
	public static class BattleLockstepCommandCatalog
	{
		public static BattleLockstepCommandKind KindOf(int vkey)
		{
			int num = 9;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (BattleLockstepCommandKind)(4);
				case 6:
					if (vkey != 492)
					{
						num = 1;
						continue;
					}
					goto IL_00fa;
				case 8:
					num = ((vkey > 499) ? 5 : 6);
					continue;
				case 2:
					switch (vkey - 400)
					{
					case 5:
						break;
					case 0:
					case 1:
					case 2:
					case 3:
					case 4:
					case 6:
					case 7:
					case 8:
						goto IL_014b;
					default:
						goto IL_017e;
					}
					goto IL_0112;
				case 1:
					if (vkey != 499)
					{
						break;
					}
					goto IL_0112;
				case 5:
					if (vkey != 502)
					{
						num = 3;
						continue;
					}
					goto IL_00fa;
				case 7:
					if (vkey != 441)
					{
						break;
					}
					goto IL_00fa;
				case 3:
					if (vkey != 507)
					{
						break;
					}
					goto IL_00fa;
				default:
					num = ((vkey <= 441) ? 2 : 8);
					continue;
				case 4:
					return (BattleLockstepCommandKind)(1);
				case 10:
					{
						if (vkey != 420)
						{
							num = 7;
							continue;
						}
						goto IL_014b;
					}
					IL_00fa:
					num = 0;
					continue;
					IL_017e:
					num = 10;
					continue;
					IL_014b:
					return (BattleLockstepCommandKind)2;
					IL_0112:
					num = 4;
					continue;
				}
				break;
			}
			return (BattleLockstepCommandKind)3;
		}

		public static bool IsSimulation(int vkey)
		{
			return BattleLockstepCommandCatalog.KindOf((vkey)) == (BattleLockstepCommandKind)3;
		}

		public static bool IsReplayInput(int vkey)
		{
						goto __obf_state_2410_default;
			__obf_state_2410_2:
				return vkey == (407);
			__obf_state_2410_0:
				if (vkey != 402)
				{
					goto __obf_state_2410_2;
				}
				goto IL_0026;
			__obf_state_2410_default:
				if (!BattleLockstepCommandCatalog.IsSimulation((vkey)))
				{
					goto __obf_state_2410_0;
				}
				goto IL_0026;
			__obf_state_2410_3:
				{
					return (byte)(1) != 0;
				}
			IL_0026:
				goto __obf_state_2410_3;


		}

		public static bool ShouldExecuteInSimulation(int vkey)
		{
			int num = 1;
			BattleLockstepCommandKind battleLockstepCommandKind = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return battleLockstepCommandKind == (BattleLockstepCommandKind)(4);
				case 2:
					return (byte)(1) != 0;
				}
				battleLockstepCommandKind = BattleLockstepCommandCatalog.KindOf((vkey));
				num = ((battleLockstepCommandKind != (BattleLockstepCommandKind)3) ? 0 : 2);
			}
		}
	}
}
