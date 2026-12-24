namespace VGame.Battle.Model
{
	public static class BattleToolBoxLocalDebugSession
	{
		public const string PresetName = "REFLECTION_ALL";

		private static bool isActive;

		private static string pendingPresetName;

		public static bool IsActive => isActive;

		public static bool HasPendingAutoOpen => (string.IsNullOrEmpty(pendingPresetName) ? 1 : 0) == 0;

		public static void BeginAutoOpen()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				BattleToolBoxLocalDebugSession.BeginAutoOpen((string)("REFLECTION_ALL"));
				return;
			}
			TraceRt.E0((301441835));
			goto IL_002f;
		}

		public static void BeginAutoOpen(string presetName)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_00aa;
			IL_00aa:
			num = 5;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			object obj = default;
			while (true)
			{
				int num3;
				object obj2;
				switch (num)
				{
				case 5:
					num = ((!string.IsNullOrWhiteSpace(presetName)) ? 2 : 6);
					continue;
				case 1:
					num3 = TraceRt.WI((num2), (22169388));
					goto IL_00f2;
				case 2:
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						num = 1;
						continue;
					}
					goto IL_00f2;
				case 7:
					obj2 = obj;
					TraceRt.WO((obj2), (0xE5892B1 ^ 267468687));
					goto IL_010a;
				case 6:
					throw new ArgumentException("自动打开芯盒需要有效的预设名。", "presetName");
				case 3:
					isActive = (byte)num2 != 0;
					obj2 = presetName;
					if (TraceRt.On)
					{
						obj = obj2;
						num = 7;
						continue;
					}
					goto IL_010a;
				case 0:
					{
						pendingPresetName = (string)obj;
						return;
					}
					IL_00f2:
					num2 = num3;
					num = 3;
					continue;
					IL_010a:
					obj = obj2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((238938395));
			goto IL_00aa;
		}

		public static bool ContainsRequiredPreset(IReadOnlyList<string> teamFiles)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_0008;
			}
			goto IL_00c9;
			IL_00c9:
			num = 8;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = 0;
					goto IL_0061;
				case 0:
					return (byte)(1) != 0;
				case 6:
					num = ((!string.Equals(teamFiles[num2], "REFLECTION_ALL", (StringComparison)ExprUtility.Add((2018297415), (-2018297411)))) ? 1 : 0);
					continue;
				case 1:
					num2 += 1;
					goto IL_0061;
				case 8:
					num = ((teamFiles != null) ? 4 : 3);
					continue;
				case 2:
					num = ((num2 < teamFiles.Count) ? 6 : 5);
					continue;
				case 3:
					return (byte)(0) != 0;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_0061:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((252948205));
			goto IL_00c9;
		}

		public static bool TryConsumeAutoOpen(out string presetName)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_006d;
			IL_006d:
			num = 2;
			goto IL_0008;
			IL_0008:
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					presetName = pendingPresetName;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						num = 3;
						continue;
					}
					goto IL_007e;
				case 3:
					obj2 = obj;
					TraceRt.WO((obj2), (408382184));
					goto IL_007e;
				case 0:
					{
						pendingPresetName = (string)obj;
						return (string.IsNullOrEmpty(presetName) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					}
					IL_007e:
					obj = obj2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((526806863));
			goto IL_006d;
		}

		public static void End()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0094;
			IL_0094:
			num = 1;
			goto IL_0008;
			IL_0008:
			int num3 = default;
			object obj = default;
			while (true)
			{
				int num2;
				object obj2;
				switch (num)
				{
				case 1:
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						num = 3;
						continue;
					}
					goto IL_00ab;
				case 2:
					isActive = (byte)num3 != 0;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						num = 5;
						continue;
					}
					goto IL_00c3;
				case 3:
					num2 = TraceRt.WI((num3), (41959360));
					goto IL_00ab;
				case 5:
					obj2 = obj;
					TraceRt.WO((obj2), (345299008));
					goto IL_00c3;
				case 0:
					{
						pendingPresetName = (string)obj;
						return;
					}
					IL_00ab:
					num3 = num2;
					num = 2;
					continue;
					IL_00c3:
					obj = obj2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((507278952));
			goto IL_0094;
		}
	}
}
