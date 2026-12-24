namespace VGame.Battle.Model
{
	public class BattleToolBoxSetting
	{
		public static readonly string ConfigPath = GameCfgPath.Key((string)(GameCfgPath.Setting((string)("BattleToolBoxSetting.json"))));

		[fsSerializeAs("fans")]
		public int fans;

		[fsSerializeAs("attrs")]
		public Dictionary<int, int> attrs = new Dictionary<int, int>();

		[fsSerializeAs("vTypeList")]
		public Dictionary<int, CharacterVTypeInfo> vTypeList = new Dictionary<int, CharacterVTypeInfo>();

		public bool bDirty;

		public void TrySave()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0045;
			IL_0045:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (bDirty)
					{
						goto IL_006d;
					}
					return;
				case 2:
					((BattleToolBoxSetting)(this)).Save();
					return;
				}
				break;
				IL_006d:
				num = 2;
			}
			TraceRt.E0((ExprUtility.Add((137909620), (-128499321))));
			goto IL_0045;
		}

		public void Save()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			BattleToolBoxSetting battleToolBoxSetting = default;
			while (true)
			{
				BattleToolBoxSetting battleToolBoxSetting2;
				int num3;
				switch (num)
				{
				case 0:
				{
					string contents = JSONSerializer.Serialize((System.Type)(typeof(BattleToolBoxSetting)), (this), (((byte)(1))) != 0, (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					File.WriteAllText(ConfigPath, contents, Encoding.UTF8);
					battleToolBoxSetting2 = this;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						battleToolBoxSetting = battleToolBoxSetting2;
						num = 3;
						continue;
					}
					goto IL_00dc;
				}
				case 3:
					battleToolBoxSetting2 = battleToolBoxSetting;
					num3 = TraceRt.WI((num2), (32776273));
					goto IL_00dc;
				case 2:
					{
						battleToolBoxSetting.bDirty = (byte)num2 != 0;
						return;
					}
					IL_00dc:
					num2 = num3;
					battleToolBoxSetting = battleToolBoxSetting2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((0x76825881 ^ 1979064623));
			goto IL_0020;
		}

		public static BattleToolBoxSetting LoadData()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002c;
			IL_002c:
			num = 1;
			goto IL_0008;
			IL_0008:
			string text = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return JSONSerializer.Deserialize<BattleToolBoxSetting>((string)(text));
				case 3:
					text = (string)obj;
					if (!string.IsNullOrEmpty(text))
					{
						num = 2;
						continue;
					}
					return new BattleToolBoxSetting();
				case 1:
					obj = ((!File.Exists(ConfigPath)) ? null : File.ReadAllText(ConfigPath));
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((26858548));
			goto IL_002c;
		}

		public int GetCurStyleIdx(int vtype, List<int> styleIDs)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_003d;
				case 3:
					num = ((num2 >= styleIDs.Count) ? 5 : 2);
					break;
				case 4:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					if (styleIDs[num2] != vTypeList[vtype].curStyleID)
					{
						num = 1;
						break;
					}
					return num2;
				case 6:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_003d;
				default:
					num = (vTypeList.ContainsKey(vtype) ? 6 : 4);
					break;
				case 5:
					{
						return 0;
					}
					IL_003d:
					num = 3;
					break;
				}
			}
		}

		public void FreshSkillData(int vtype, int styleID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_0008;
			}
			goto IL_0190;
			IL_0190:
			num = 12;
			goto IL_0008;
			IL_0008:
			BattleToolBoxSetting battleToolBoxSetting3 = default;
			int num6 = default;
			BattleToolBoxSetting battleToolBoxSetting2 = default;
			int num5 = default;
			CharacterVTypeInfo characterVTypeInfo4 = default;
			int num9 = default;
			CharacterVTypeInfo characterVTypeInfo2 = default;
			int num3 = default;
			Dictionary<int, CharacterVTypeInfo> dictionary2 = default;
			while (true)
			{
				CharacterVTypeInfo characterVTypeInfo3;
				int num8;
				BattleToolBoxSetting battleToolBoxSetting4;
				int num7;
				Dictionary<int, CharacterVTypeInfo> dictionary;
				int num2;
				CharacterVTypeInfo characterVTypeInfo;
				BattleToolBoxSetting battleToolBoxSetting;
				int num4;
				switch (num)
				{
				case 7:
					battleToolBoxSetting3.bDirty = (byte)num6 != 0;
					return;
				case 0:
					battleToolBoxSetting2.bDirty = (byte)num5 != 0;
					goto IL_0055;
				case 6:
					characterVTypeInfo3 = characterVTypeInfo4;
					num8 = TraceRt.WI((num9), (0x32E1311C ^ 958566271));
					goto IL_0209;
				case 3:
					characterVTypeInfo4.curStyleID = num9;
					battleToolBoxSetting4 = this;
					num7 = 1;
					if (TraceRt.On)
					{
						num6 = num7;
						battleToolBoxSetting3 = battleToolBoxSetting4;
						num = 9;
						continue;
					}
					goto IL_0227;
				case 4:
					if (vTypeList[vtype].curStyleID != styleID)
					{
						num = 10;
						continue;
					}
					return;
				case 12:
					if (!vTypeList.ContainsKey(vtype))
					{
						num = 1;
						continue;
					}
					goto IL_0055;
				case 9:
					battleToolBoxSetting4 = battleToolBoxSetting3;
					num7 = TraceRt.WI((num6), (200771244));
					goto IL_0227;
				case 1:
					dictionary = vTypeList;
					num2 = vtype;
					characterVTypeInfo = new CharacterVTypeInfo();
					if (TraceRt.On)
					{
						characterVTypeInfo2 = characterVTypeInfo;
						num3 = num2;
						dictionary2 = dictionary;
						num = 2;
						continue;
					}
					goto IL_01ce;
				case 10:
					characterVTypeInfo3 = vTypeList[vtype];
					num8 = styleID;
					if (TraceRt.On)
					{
						num9 = num8;
						characterVTypeInfo4 = characterVTypeInfo3;
						num = 6;
						continue;
					}
					goto IL_0209;
				case 11:
					dictionary2[num3] = characterVTypeInfo2;
					battleToolBoxSetting = this;
					num4 = 1;
					if (TraceRt.On)
					{
						num5 = num4;
						battleToolBoxSetting2 = battleToolBoxSetting;
						num = 5;
						continue;
					}
					goto IL_01eb;
				case 5:
					battleToolBoxSetting = battleToolBoxSetting2;
					num4 = TraceRt.WI((num5), (333914509));
					goto IL_01eb;
				case 2:
					{
						dictionary = dictionary2;
						num2 = num3;
						characterVTypeInfo = characterVTypeInfo2;
						TraceRt.WS((189310406));
						goto IL_01ce;
					}
					IL_0227:
					num6 = num7;
					battleToolBoxSetting3 = battleToolBoxSetting4;
					num = 7;
					continue;
					IL_01eb:
					num5 = num4;
					battleToolBoxSetting2 = battleToolBoxSetting;
					num = 0;
					continue;
					IL_0209:
					num9 = num8;
					characterVTypeInfo4 = characterVTypeInfo3;
					num = 3;
					continue;
					IL_01ce:
					characterVTypeInfo2 = characterVTypeInfo;
					num3 = num2;
					dictionary2 = dictionary;
					num = 11;
					continue;
					IL_0055:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E2((206019746), (vtype), (styleID));
			goto IL_0190;
		}
	}
}
