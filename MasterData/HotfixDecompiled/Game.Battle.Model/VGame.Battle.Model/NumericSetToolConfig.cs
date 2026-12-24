namespace VGame.Battle.Model
{
	public class NumericSetToolConfig
	{
		public static readonly string ConfigPath = GameCfgPath.Key((string)(GameCfgPath.Setting((string)("NumericSetToolConfig.json"))));

		[fsSerializeAs("items")]
		public List<NumericSetItemConfig> items = new List<NumericSetItemConfig>();

		public bool bDirty;

		public void TrySave()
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
					((NumericSetToolConfig)(this)).Save();
					return;
				case 1:
					if (bDirty)
					{
						goto IL_001c;
					}
					return;
				}
				break;
				IL_001c:
				num = 0;
			}
			TraceRt.E0((229457289));
			goto IL_0031;
		}

		public void Save()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00c8;
			IL_00c8:
			num = 0;
			goto IL_000b;
			IL_000b:
			NumericSetToolConfig numericSetToolConfig = default;
			int num2 = default;
			while (true)
			{
				NumericSetToolConfig numericSetToolConfig2;
				int num3;
				switch (num)
				{
				case 2:
					numericSetToolConfig2 = numericSetToolConfig;
					num3 = TraceRt.WI((num2), (379997594));
					goto IL_00f4;
				case 0:
				{
					string contents = JSONSerializer.Serialize((System.Type)(typeof(NumericSetToolConfig)), (this), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					File.WriteAllText(ConfigPath, contents, Encoding.UTF8);
					numericSetToolConfig2 = this;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						numericSetToolConfig = numericSetToolConfig2;
						num = 2;
						continue;
					}
					goto IL_00f4;
				}
				case 1:
					{
						numericSetToolConfig.bDirty = (byte)num2 != 0;
						return;
					}
					IL_00f4:
					num2 = num3;
					numericSetToolConfig = numericSetToolConfig2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((134452148));
			goto IL_00c8;
		}

		public static NumericSetToolConfig LoadData()
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0037;
			IL_0037:
			num = 3;
			goto IL_000b;
			IL_000b:
			NumericSetToolConfig numericSetToolConfig = default;
			object obj = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (numericSetToolConfig.items.Count > 0)
					{
						return numericSetToolConfig;
					}
					goto IL_00b2;
				case 3:
					obj = ((!File.Exists(ConfigPath)) ? null : File.ReadAllText(ConfigPath));
					num = 0;
					continue;
				case 2:
					numericSetToolConfig = JSONSerializer.Deserialize<NumericSetToolConfig>((string)(text));
					if (numericSetToolConfig != null)
					{
						num = 4;
						continue;
					}
					goto IL_00b2;
				case 4:
					if (numericSetToolConfig.items != null)
					{
						num = 1;
						continue;
					}
					goto IL_00b2;
				case 0:
					text = (string)obj;
					if (!string.IsNullOrEmpty(text))
					{
						num = 2;
						continue;
					}
					goto IL_00b2;
				case 6:
					{
						return NumericSetToolConfig.CreateDefault();
					}
					IL_00b2:
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((162376112));
			goto IL_0037;
		}

		public static void LoadGrouped(out List<NumericSetItemConfig> teamConfigs, out List<NumericSetItemConfig> unitConfigs)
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
			NumericSetToolConfig numericSetToolConfig = default;
			List<NumericSetItemConfig> list2 = default;
			NumericSetItemConfig numericSetItemConfig4 = default;
			NumericSetItemConfig current = default;
			List<NumericSetItemConfig> list = default;
			NumericSetItemConfig numericSetItemConfig2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (numericSetToolConfig.items == null)
					{
						return;
					}
					num = 3;
					continue;
				case 0:
					teamConfigs = new List<NumericSetItemConfig>();
					unitConfigs = new List<NumericSetItemConfig>();
					numericSetToolConfig = NumericSetToolConfig.LoadData();
					if (numericSetToolConfig != null)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
				{
					List<NumericSetItemConfig>.Enumerator enumerator = numericSetToolConfig.items.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								object obj2;
								NumericSetItemConfig numericSetItemConfig3;
								object obj;
								NumericSetItemConfig numericSetItemConfig;
								switch (num)
								{
								case 2:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 3;
									continue;
								case 4:
									list2.Add(numericSetItemConfig4);
									break;
								case 7:
									obj2 = list2;
									numericSetItemConfig3 = numericSetItemConfig4;
									TraceRt.WS((143042840));
									goto IL_0187;
								default:
									current = enumerator.Current;
									num = (current.bTeam ? 5 : 6);
									continue;
								case 6:
									obj2 = unitConfigs;
									numericSetItemConfig3 = current;
									if (TraceRt.On)
									{
										numericSetItemConfig4 = numericSetItemConfig3;
										list2 = (List<NumericSetItemConfig>)obj2;
										num = 7;
										continue;
									}
									goto IL_0187;
								case 0:
									obj = list;
									numericSetItemConfig = numericSetItemConfig2;
									TraceRt.WS((428990150));
									goto IL_0169;
								case 1:
									list.Add(numericSetItemConfig2);
									break;
								case 5:
									{
										obj = teamConfigs;
										numericSetItemConfig = current;
										if (TraceRt.On)
										{
											numericSetItemConfig2 = numericSetItemConfig;
											list = (List<NumericSetItemConfig>)obj;
											num = 0;
											continue;
										}
										goto IL_0169;
									}
									IL_0169:
									numericSetItemConfig2 = numericSetItemConfig;
									list = (List<NumericSetItemConfig>)obj;
									num = 1;
									continue;
									IL_0187:
									numericSetItemConfig4 = numericSetItemConfig3;
									list2 = (List<NumericSetItemConfig>)obj2;
									num = 4;
									continue;
								}
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				break;
			}
			TraceRt.E0((128186403));
			goto IL_0020;
		}

		public static NumericSetToolConfig CreateDefault()
		{
			int num;
			if (TraceRt.On)
			{
				num = 37;
				goto IL_000b;
			}
			goto IL_07d9;
			IL_07d9:
			num = 41;
			goto IL_000b;
			IL_000b:
			NumericSetToolConfig numericSetToolConfig41 = default;
			List<NumericSetItemConfig> list41 = default;
			NumericSetItemConfig numericSetItemConfig69 = default;
			NumericSetItemConfig numericSetItemConfig71 = default;
			int num21 = default;
			NumericSetItemConfig numericSetItemConfig45 = default;
			List<NumericSetItemConfig> list27 = default;
			NumericSetToolConfig numericSetToolConfig27 = default;
			NumericSetToolConfig numericSetToolConfig13 = default;
			List<NumericSetItemConfig> list13 = default;
			NumericSetItemConfig numericSetItemConfig22 = default;
			NumericSetItemConfig numericSetItemConfig21 = default;
			int num9 = default;
			int num19 = default;
			NumericSetItemConfig numericSetItemConfig67 = default;
			NumericSetItemConfig numericSetItemConfig65 = default;
			List<NumericSetItemConfig> list39 = default;
			NumericSetToolConfig numericSetToolConfig39 = default;
			NumericSetToolConfig numericSetToolConfig52 = default;
			List<NumericSetItemConfig> list52 = default;
			NumericSetItemConfig numericSetItemConfig91 = default;
			NumericSetItemConfig numericSetItemConfig90 = default;
			object obj13 = default;
			int num5 = default;
			NumericSetItemConfig numericSetItemConfig8 = default;
			NumericSetItemConfig numericSetItemConfig10 = default;
			List<NumericSetItemConfig> list5 = default;
			NumericSetToolConfig numericSetToolConfig5 = default;
			NumericSetToolConfig numericSetToolConfig25 = default;
			List<NumericSetItemConfig> list25 = default;
			NumericSetItemConfig numericSetItemConfig42 = default;
			NumericSetItemConfig numericSetItemConfig43 = default;
			int num12 = default;
			NumericSetToolConfig numericSetToolConfig50 = default;
			List<NumericSetItemConfig> list50 = default;
			NumericSetItemConfig numericSetItemConfig85 = default;
			NumericSetItemConfig numericSetItemConfig87 = default;
			int num27 = default;
			NumericSetToolConfig numericSetToolConfig47 = default;
			List<NumericSetItemConfig> list47 = default;
			NumericSetItemConfig numericSetItemConfig81 = default;
			NumericSetItemConfig numericSetItemConfig82 = default;
			int num25 = default;
			NumericSetToolConfig numericSetToolConfig57 = default;
			List<NumericSetItemConfig> list57 = default;
			NumericSetItemConfig numericSetItemConfig96 = default;
			NumericSetItemConfig numericSetItemConfig97 = default;
			object obj14 = default;
			int num29 = default;
			NumericSetItemConfig numericSetItemConfig99 = default;
			NumericSetItemConfig numericSetItemConfig100 = default;
			List<NumericSetItemConfig> list58 = default;
			NumericSetToolConfig numericSetToolConfig58 = default;
			NumericSetToolConfig numericSetToolConfig54 = default;
			List<NumericSetItemConfig> list54 = default;
			NumericSetItemConfig numericSetItemConfig93 = default;
			object obj10 = default;
			NumericSetItemConfig numericSetItemConfig59 = default;
			NumericSetItemConfig numericSetItemConfig57 = default;
			List<NumericSetItemConfig> list34 = default;
			NumericSetToolConfig numericSetToolConfig34 = default;
			NumericSetToolConfig numericSetToolConfig32 = default;
			List<NumericSetItemConfig> list32 = default;
			NumericSetItemConfig numericSetItemConfig53 = default;
			NumericSetItemConfig numericSetItemConfig55 = default;
			int num16 = default;
			NumericSetToolConfig numericSetToolConfig15 = default;
			List<NumericSetItemConfig> list15 = default;
			NumericSetItemConfig numericSetItemConfig24 = default;
			NumericSetItemConfig numericSetItemConfig26 = default;
			object obj3 = default;
			NumericSetToolConfig numericSetToolConfig17 = default;
			List<NumericSetItemConfig> list17 = default;
			NumericSetItemConfig numericSetItemConfig28 = default;
			NumericSetItemConfig numericSetItemConfig30 = default;
			int num11 = default;
			NumericSetItemConfig numericSetItemConfig = default;
			List<NumericSetItemConfig> list = default;
			NumericSetToolConfig numericSetToolConfig = default;
			object obj8 = default;
			NumericSetItemConfig numericSetItemConfig48 = default;
			NumericSetItemConfig numericSetItemConfig47 = default;
			List<NumericSetItemConfig> list29 = default;
			NumericSetToolConfig numericSetToolConfig29 = default;
			int num24 = default;
			NumericSetItemConfig numericSetItemConfig80 = default;
			NumericSetItemConfig numericSetItemConfig78 = default;
			List<NumericSetItemConfig> list46 = default;
			NumericSetToolConfig numericSetToolConfig46 = default;
			NumericSetToolConfig numericSetToolConfig19 = default;
			List<NumericSetItemConfig> list18 = default;
			NumericSetItemConfig numericSetItemConfig31 = default;
			NumericSetToolConfig numericSetToolConfig36 = default;
			List<NumericSetItemConfig> list36 = default;
			NumericSetItemConfig numericSetItemConfig61 = default;
			NumericSetItemConfig numericSetItemConfig62 = default;
			int num17 = default;
			NumericSetToolConfig numericSetToolConfig9 = default;
			List<NumericSetItemConfig> list9 = default;
			NumericSetItemConfig numericSetItemConfig15 = default;
			NumericSetToolConfig numericSetToolConfig37 = default;
			List<NumericSetItemConfig> list37 = default;
			NumericSetItemConfig numericSetItemConfig63 = default;
			NumericSetToolConfig numericSetToolConfig22 = default;
			List<NumericSetItemConfig> list22 = default;
			NumericSetItemConfig numericSetItemConfig37 = default;
			object obj7 = default;
			NumericSetItemConfig numericSetItemConfig41 = default;
			NumericSetItemConfig numericSetItemConfig39 = default;
			List<NumericSetItemConfig> list24 = default;
			NumericSetToolConfig numericSetToolConfig24 = default;
			int num2 = default;
			NumericSetItemConfig numericSetItemConfig4 = default;
			NumericSetItemConfig numericSetItemConfig3 = default;
			List<NumericSetItemConfig> list3 = default;
			NumericSetToolConfig numericSetToolConfig3 = default;
			NumericSetToolConfig numericSetToolConfig20 = default;
			List<NumericSetItemConfig> list20 = default;
			NumericSetItemConfig numericSetItemConfig35 = default;
			NumericSetItemConfig numericSetItemConfig34 = default;
			object obj5 = default;
			NumericSetItemConfig numericSetItemConfig83 = default;
			List<NumericSetItemConfig> list48 = default;
			NumericSetToolConfig numericSetToolConfig48 = default;
			NumericSetToolConfig numericSetToolConfig12 = default;
			List<NumericSetItemConfig> list12 = default;
			NumericSetItemConfig numericSetItemConfig18 = default;
			NumericSetItemConfig numericSetItemConfig19 = default;
			object obj = default;
			NumericSetToolConfig numericSetToolConfig4 = default;
			List<NumericSetItemConfig> list4 = default;
			NumericSetItemConfig numericSetItemConfig7 = default;
			NumericSetItemConfig numericSetItemConfig6 = default;
			int num4 = default;
			NumericSetToolConfig numericSetToolConfig30 = default;
			List<NumericSetItemConfig> list30 = default;
			NumericSetItemConfig numericSetItemConfig51 = default;
			NumericSetItemConfig numericSetItemConfig50 = default;
			int num14 = default;
			int num7 = default;
			NumericSetItemConfig numericSetItemConfig14 = default;
			NumericSetItemConfig numericSetItemConfig13 = default;
			List<NumericSetItemConfig> list8 = default;
			NumericSetToolConfig numericSetToolConfig8 = default;
			while (true)
			{
				NumericSetToolConfig numericSetToolConfig26;
				List<NumericSetItemConfig> list26;
				NumericSetItemConfig numericSetItemConfig44;
				NumericSetToolConfig numericSetToolConfig38;
				List<NumericSetItemConfig> list38;
				NumericSetItemConfig numericSetItemConfig64;
				NumericSetItemConfig numericSetItemConfig66;
				int num18;
				NumericSetToolConfig numericSetToolConfig6;
				List<NumericSetItemConfig> list6;
				NumericSetItemConfig numericSetItemConfig11;
				NumericSetItemConfig numericSetItemConfig9;
				int num6;
				NumericSetToolConfig numericSetToolConfig62;
				List<NumericSetItemConfig> list62;
				NumericSetItemConfig numericSetItemConfig107;
				NumericSetItemConfig numericSetItemConfig108;
				int num33;
				NumericSetToolConfig numericSetToolConfig60;
				List<NumericSetItemConfig> list60;
				NumericSetItemConfig numericSetItemConfig103;
				NumericSetItemConfig numericSetItemConfig104;
				int num31;
				NumericSetToolConfig numericSetToolConfig56;
				List<NumericSetItemConfig> list56;
				NumericSetItemConfig numericSetItemConfig95;
				NumericSetItemConfig numericSetItemConfig98;
				int num28;
				NumericSetToolConfig numericSetToolConfig53;
				List<NumericSetItemConfig> list53;
				NumericSetItemConfig numericSetItemConfig92;
				NumericSetToolConfig numericSetToolConfig49;
				List<NumericSetItemConfig> list49;
				NumericSetItemConfig numericSetItemConfig84;
				NumericSetItemConfig numericSetItemConfig86;
				int num26;
				NumericSetToolConfig numericSetToolConfig33;
				List<NumericSetItemConfig> list33;
				NumericSetItemConfig numericSetItemConfig56;
				NumericSetItemConfig numericSetItemConfig58;
				object obj9;
				NumericSetToolConfig numericSetToolConfig31;
				List<NumericSetItemConfig> list31;
				NumericSetItemConfig numericSetItemConfig52;
				NumericSetItemConfig numericSetItemConfig54;
				int num15;
				NumericSetToolConfig numericSetToolConfig14;
				List<NumericSetItemConfig> list14;
				NumericSetItemConfig numericSetItemConfig23;
				NumericSetItemConfig numericSetItemConfig25;
				object obj2;
				NumericSetToolConfig numericSetToolConfig10;
				List<NumericSetItemConfig> list10;
				NumericSetItemConfig numericSetItemConfig16;
				NumericSetToolConfig numericSetToolConfig64;
				List<NumericSetItemConfig> list64;
				NumericSetItemConfig numericSetItemConfig111;
				NumericSetItemConfig numericSetItemConfig112;
				object obj16;
				NumericSetToolConfig numericSetToolConfig45;
				List<NumericSetItemConfig> list45;
				NumericSetItemConfig numericSetItemConfig77;
				NumericSetItemConfig numericSetItemConfig79;
				int num23;
				NumericSetToolConfig numericSetToolConfig51;
				List<NumericSetItemConfig> list51;
				NumericSetItemConfig numericSetItemConfig88;
				NumericSetItemConfig numericSetItemConfig89;
				object obj12;
				NumericSetToolConfig numericSetToolConfig43;
				List<NumericSetItemConfig> list43;
				NumericSetItemConfig numericSetItemConfig74;
				NumericSetToolConfig numericSetToolConfig61;
				List<NumericSetItemConfig> list61;
				NumericSetItemConfig numericSetItemConfig105;
				NumericSetItemConfig numericSetItemConfig106;
				int num32;
				NumericSetToolConfig numericSetToolConfig63;
				List<NumericSetItemConfig> list63;
				NumericSetItemConfig numericSetItemConfig109;
				NumericSetItemConfig numericSetItemConfig110;
				object obj15;
				NumericSetToolConfig numericSetToolConfig35;
				List<NumericSetItemConfig> list35;
				NumericSetItemConfig numericSetItemConfig60;
				NumericSetToolConfig numericSetToolConfig16;
				List<NumericSetItemConfig> list16;
				NumericSetItemConfig numericSetItemConfig27;
				NumericSetItemConfig numericSetItemConfig29;
				int num10;
				NumericSetToolConfig numericSetToolConfig23;
				List<NumericSetItemConfig> list23;
				NumericSetItemConfig numericSetItemConfig38;
				NumericSetItemConfig numericSetItemConfig40;
				object obj6;
				NumericSetToolConfig numericSetToolConfig59;
				List<NumericSetItemConfig> list59;
				NumericSetItemConfig numericSetItemConfig101;
				NumericSetItemConfig numericSetItemConfig102;
				int num30;
				NumericSetToolConfig numericSetToolConfig55;
				List<NumericSetItemConfig> list55;
				NumericSetItemConfig numericSetItemConfig94;
				NumericSetToolConfig numericSetToolConfig18;
				List<NumericSetItemConfig> list19;
				NumericSetItemConfig numericSetItemConfig32;
				NumericSetItemConfig numericSetItemConfig33;
				object obj4;
				NumericSetToolConfig numericSetToolConfig44;
				List<NumericSetItemConfig> list44;
				NumericSetItemConfig numericSetItemConfig75;
				NumericSetItemConfig numericSetItemConfig76;
				object obj11;
				NumericSetToolConfig numericSetToolConfig2;
				List<NumericSetItemConfig> list2;
				NumericSetItemConfig numericSetItemConfig2;
				NumericSetItemConfig numericSetItemConfig5;
				int num3;
				NumericSetToolConfig numericSetToolConfig7;
				List<NumericSetItemConfig> list7;
				NumericSetItemConfig numericSetItemConfig12;
				NumericSetToolConfig numericSetToolConfig40;
				List<NumericSetItemConfig> list40;
				NumericSetItemConfig numericSetItemConfig68;
				NumericSetItemConfig numericSetItemConfig70;
				int num20;
				NumericSetToolConfig numericSetToolConfig42;
				List<NumericSetItemConfig> list42;
				NumericSetItemConfig numericSetItemConfig72;
				NumericSetItemConfig numericSetItemConfig73;
				int num22;
				NumericSetToolConfig numericSetToolConfig28;
				List<NumericSetItemConfig> list28;
				NumericSetItemConfig numericSetItemConfig46;
				NumericSetItemConfig numericSetItemConfig49;
				int num13;
				NumericSetToolConfig numericSetToolConfig11;
				List<NumericSetItemConfig> list11;
				NumericSetItemConfig numericSetItemConfig17;
				NumericSetItemConfig numericSetItemConfig20;
				int num8;
				NumericSetToolConfig numericSetToolConfig21;
				List<NumericSetItemConfig> list21;
				NumericSetItemConfig numericSetItemConfig36;
				switch (num)
				{
				case 10:
					numericSetToolConfig26 = numericSetToolConfig41;
					list26 = list41;
					numericSetItemConfig44 = numericSetItemConfig69;
					numericSetItemConfig71.bTeam = (byte)num21 != 0;
					if (TraceRt.On)
					{
						numericSetItemConfig45 = numericSetItemConfig44;
						list27 = list26;
						numericSetToolConfig27 = numericSetToolConfig26;
						num = 51;
						continue;
					}
					goto IL_0e1e;
				case 19:
					numericSetToolConfig38 = numericSetToolConfig13;
					list38 = list13;
					numericSetItemConfig64 = numericSetItemConfig22;
					numericSetItemConfig21.nid = (cfg.numeric.ENumericId)num9;
					numericSetItemConfig66 = numericSetItemConfig64;
					num18 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num19 = num18;
						numericSetItemConfig67 = numericSetItemConfig66;
						numericSetItemConfig65 = numericSetItemConfig64;
						list39 = list38;
						numericSetToolConfig39 = numericSetToolConfig38;
						num = 60;
						continue;
					}
					goto IL_0ad8;
				case 34:
					numericSetToolConfig6 = numericSetToolConfig52;
					list6 = list52;
					numericSetItemConfig11 = numericSetItemConfig91;
					numericSetItemConfig90.name = (string)obj13;
					numericSetItemConfig9 = numericSetItemConfig11;
					num6 = 109;
					if (TraceRt.On)
					{
						num5 = num6;
						numericSetItemConfig8 = numericSetItemConfig9;
						numericSetItemConfig10 = numericSetItemConfig11;
						list5 = list6;
						numericSetToolConfig5 = numericSetToolConfig6;
						num = 46;
						continue;
					}
					goto IL_0d2e;
				case 38:
					numericSetToolConfig62 = numericSetToolConfig25;
					list62 = list25;
					numericSetItemConfig107 = numericSetItemConfig42;
					numericSetItemConfig108 = numericSetItemConfig43;
					num33 = TraceRt.WI((num12), (2116081920 ^ 0x71D3EDC7));
					goto IL_0c18;
				case 44:
					numericSetToolConfig62 = numericSetToolConfig50;
					list62 = list50;
					numericSetItemConfig107 = numericSetItemConfig85;
					numericSetItemConfig87.nid = (cfg.numeric.ENumericId)num27;
					numericSetItemConfig108 = numericSetItemConfig107;
					num33 = 0;
					if (TraceRt.On)
					{
						num12 = num33;
						numericSetItemConfig43 = numericSetItemConfig108;
						numericSetItemConfig42 = numericSetItemConfig107;
						list25 = list62;
						numericSetToolConfig25 = numericSetToolConfig62;
						num = 38;
						continue;
					}
					goto IL_0c18;
				case 29:
					numericSetToolConfig60 = numericSetToolConfig47;
					list60 = list47;
					numericSetItemConfig103 = numericSetItemConfig81;
					numericSetItemConfig104 = numericSetItemConfig82;
					num31 = TraceRt.WI((num25), (90421875));
					goto IL_0e6e;
				case 2:
					numericSetToolConfig56 = numericSetToolConfig57;
					list56 = list57;
					numericSetItemConfig95 = numericSetItemConfig96;
					numericSetItemConfig97.name = (string)obj14;
					numericSetItemConfig98 = numericSetItemConfig95;
					num28 = 113;
					if (TraceRt.On)
					{
						num29 = num28;
						numericSetItemConfig99 = numericSetItemConfig98;
						numericSetItemConfig100 = numericSetItemConfig95;
						list58 = list56;
						numericSetToolConfig58 = numericSetToolConfig56;
						num = 49;
						continue;
					}
					goto IL_0f0e;
				case 55:
					numericSetToolConfig53 = numericSetToolConfig54;
					list53 = list54;
					numericSetItemConfig92 = numericSetItemConfig93;
					TraceRt.WS((251974237));
					goto IL_0d7e;
				case 31:
					numericSetToolConfig49 = numericSetToolConfig50;
					list49 = list50;
					numericSetItemConfig84 = numericSetItemConfig85;
					numericSetItemConfig86 = numericSetItemConfig87;
					num26 = TraceRt.WI((num27), (45302751));
					goto IL_0bee;
				case 12:
					numericSetToolConfig33 = numericSetToolConfig27;
					list27.Add(numericSetItemConfig45);
					list33 = numericSetToolConfig33.items;
					numericSetItemConfig56 = new NumericSetItemConfig();
					numericSetItemConfig58 = numericSetItemConfig56;
					obj9 = "破招";
					if (TraceRt.On)
					{
						obj10 = obj9;
						numericSetItemConfig59 = numericSetItemConfig58;
						numericSetItemConfig57 = numericSetItemConfig56;
						list34 = list33;
						numericSetToolConfig34 = numericSetToolConfig33;
						num = 36;
						continue;
					}
					goto IL_0e44;
				case 57:
					numericSetToolConfig31 = numericSetToolConfig32;
					list31 = list32;
					numericSetItemConfig52 = numericSetItemConfig53;
					numericSetItemConfig54 = numericSetItemConfig55;
					num15 = TraceRt.WI((num16), (4893584));
					goto IL_0c8e;
				case 51:
					numericSetToolConfig26 = numericSetToolConfig27;
					list26 = list27;
					numericSetItemConfig44 = numericSetItemConfig45;
					TraceRt.WS((386993410));
					goto IL_0e1e;
				case 22:
					numericSetToolConfig14 = numericSetToolConfig15;
					list14 = list15;
					numericSetItemConfig23 = numericSetItemConfig24;
					numericSetItemConfig25 = numericSetItemConfig26;
					obj2 = obj3;
					TraceRt.WO((obj2), (30211494));
					goto IL_0b24;
				case 28:
					numericSetToolConfig10 = numericSetToolConfig17;
					list10 = list17;
					numericSetItemConfig16 = numericSetItemConfig28;
					numericSetItemConfig30.bTeam = (byte)num11 != 0;
					if (TraceRt.On)
					{
						numericSetItemConfig = numericSetItemConfig16;
						list = list10;
						numericSetToolConfig = numericSetToolConfig10;
						num = 39;
						continue;
					}
					goto IL_0f5e;
				case 65:
					numericSetToolConfig60 = numericSetToolConfig34;
					list60 = list34;
					numericSetItemConfig103 = numericSetItemConfig57;
					numericSetItemConfig59.name = (string)obj10;
					numericSetItemConfig104 = numericSetItemConfig103;
					num31 = 115;
					if (TraceRt.On)
					{
						num25 = num31;
						numericSetItemConfig82 = numericSetItemConfig104;
						numericSetItemConfig81 = numericSetItemConfig103;
						list47 = list60;
						numericSetToolConfig47 = numericSetToolConfig60;
						num = 29;
						continue;
					}
					goto IL_0e6e;
				case 49:
					numericSetToolConfig56 = numericSetToolConfig58;
					list56 = list58;
					numericSetItemConfig95 = numericSetItemConfig100;
					numericSetItemConfig98 = numericSetItemConfig99;
					num28 = TraceRt.WI((num29), (1647424007 ^ 0x75AEFFC3));
					goto IL_0f0e;
				case 0:
					numericSetToolConfig64 = numericSetToolConfig54;
					list54.Add(numericSetItemConfig93);
					list64 = numericSetToolConfig64.items;
					numericSetItemConfig111 = new NumericSetItemConfig();
					numericSetItemConfig112 = numericSetItemConfig111;
					obj16 = "闪避";
					if (TraceRt.On)
					{
						obj8 = obj16;
						numericSetItemConfig48 = numericSetItemConfig112;
						numericSetItemConfig47 = numericSetItemConfig111;
						list29 = list64;
						numericSetToolConfig29 = numericSetToolConfig64;
						num = 64;
						continue;
					}
					goto IL_0da4;
				case 35:
					numericSetToolConfig45 = numericSetToolConfig5;
					list45 = list5;
					numericSetItemConfig77 = numericSetItemConfig10;
					numericSetItemConfig8.nid = (cfg.numeric.ENumericId)num5;
					numericSetItemConfig79 = numericSetItemConfig77;
					num23 = 0;
					if (TraceRt.On)
					{
						num24 = num23;
						numericSetItemConfig80 = numericSetItemConfig79;
						numericSetItemConfig78 = numericSetItemConfig77;
						list46 = list45;
						numericSetToolConfig46 = numericSetToolConfig45;
						num = 52;
						continue;
					}
					goto IL_0d58;
				case 54:
					numericSetToolConfig53 = numericSetToolConfig46;
					list53 = list46;
					numericSetItemConfig92 = numericSetItemConfig78;
					numericSetItemConfig80.bTeam = (byte)num24 != 0;
					if (TraceRt.On)
					{
						numericSetItemConfig93 = numericSetItemConfig92;
						list54 = list53;
						numericSetToolConfig54 = numericSetToolConfig53;
						num = 55;
						continue;
					}
					goto IL_0d7e;
				case 64:
					numericSetToolConfig64 = numericSetToolConfig29;
					list64 = list29;
					numericSetItemConfig111 = numericSetItemConfig47;
					numericSetItemConfig112 = numericSetItemConfig48;
					obj16 = obj8;
					TraceRt.WO((obj16), (508308010));
					goto IL_0da4;
				case 47:
					numericSetToolConfig51 = numericSetToolConfig52;
					list51 = list52;
					numericSetItemConfig88 = numericSetItemConfig91;
					numericSetItemConfig89 = numericSetItemConfig90;
					obj12 = obj13;
					TraceRt.WO((obj12), (364501883));
					goto IL_0d04;
				case 21:
					numericSetToolConfig43 = numericSetToolConfig19;
					list43 = list18;
					numericSetItemConfig74 = numericSetItemConfig31;
					TraceRt.WS((14591854));
					goto IL_0b9e;
				case 11:
					numericSetToolConfig61 = numericSetToolConfig36;
					list61 = list36;
					numericSetItemConfig105 = numericSetItemConfig61;
					numericSetItemConfig106 = numericSetItemConfig62;
					num32 = TraceRt.WI((num17), (511193040));
					goto IL_0cb8;
				case 7:
					numericSetToolConfig63 = numericSetToolConfig9;
					list9.Add(numericSetItemConfig15);
					list63 = numericSetToolConfig63.items;
					numericSetItemConfig109 = new NumericSetItemConfig();
					numericSetItemConfig110 = numericSetItemConfig109;
					obj15 = "格挡";
					if (TraceRt.On)
					{
						obj14 = obj15;
						numericSetItemConfig97 = numericSetItemConfig110;
						numericSetItemConfig96 = numericSetItemConfig109;
						list57 = list63;
						numericSetToolConfig57 = numericSetToolConfig63;
						num = 50;
						continue;
					}
					goto IL_0ee4;
				case 14:
					numericSetToolConfig35 = numericSetToolConfig37;
					list35 = list37;
					numericSetItemConfig60 = numericSetItemConfig63;
					TraceRt.WS((284805848));
					goto IL_0cde;
				case 50:
					numericSetToolConfig63 = numericSetToolConfig57;
					list63 = list57;
					numericSetItemConfig109 = numericSetItemConfig96;
					numericSetItemConfig110 = numericSetItemConfig97;
					obj15 = obj14;
					TraceRt.WO((obj15), (285281764));
					goto IL_0ee4;
				case 3:
					numericSetToolConfig16 = numericSetToolConfig58;
					list16 = list58;
					numericSetItemConfig27 = numericSetItemConfig100;
					numericSetItemConfig99.nid = (cfg.numeric.ENumericId)num29;
					numericSetItemConfig29 = numericSetItemConfig27;
					num10 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num11 = num10;
						numericSetItemConfig30 = numericSetItemConfig29;
						numericSetItemConfig28 = numericSetItemConfig27;
						list17 = list16;
						numericSetToolConfig17 = numericSetToolConfig16;
						num = 56;
						continue;
					}
					goto IL_0f38;
				case 1:
					numericSetToolConfig61 = numericSetToolConfig32;
					list61 = list32;
					numericSetItemConfig105 = numericSetItemConfig53;
					numericSetItemConfig55.nid = (cfg.numeric.ENumericId)num16;
					numericSetItemConfig106 = numericSetItemConfig105;
					num32 = 0;
					if (TraceRt.On)
					{
						num17 = num32;
						numericSetItemConfig62 = numericSetItemConfig106;
						numericSetItemConfig61 = numericSetItemConfig105;
						list36 = list61;
						numericSetToolConfig36 = numericSetToolConfig61;
						num = 11;
						continue;
					}
					goto IL_0cb8;
				case 58:
					numericSetToolConfig23 = numericSetToolConfig22;
					list22.Add(numericSetItemConfig37);
					list23 = numericSetToolConfig23.items;
					numericSetItemConfig38 = new NumericSetItemConfig();
					numericSetItemConfig40 = numericSetItemConfig38;
					obj6 = "Mana";
					if (TraceRt.On)
					{
						obj7 = obj6;
						numericSetItemConfig41 = numericSetItemConfig40;
						numericSetItemConfig39 = numericSetItemConfig38;
						list24 = list23;
						numericSetToolConfig24 = numericSetToolConfig23;
						num = 40;
						continue;
					}
					goto IL_0c64;
				case 8:
					numericSetToolConfig59 = numericSetToolConfig15;
					list59 = list15;
					numericSetItemConfig101 = numericSetItemConfig24;
					numericSetItemConfig26.name = (string)obj3;
					numericSetItemConfig102 = numericSetItemConfig101;
					num30 = 2;
					if (TraceRt.On)
					{
						num2 = num30;
						numericSetItemConfig4 = numericSetItemConfig102;
						numericSetItemConfig3 = numericSetItemConfig101;
						list3 = list59;
						numericSetToolConfig3 = numericSetToolConfig59;
						num = 6;
						continue;
					}
					goto IL_0b4e;
				case 61:
					numericSetToolConfig49 = numericSetToolConfig20;
					list49 = list20;
					numericSetItemConfig84 = numericSetItemConfig35;
					numericSetItemConfig34.name = (string)obj5;
					numericSetItemConfig86 = numericSetItemConfig84;
					num26 = 8;
					if (TraceRt.On)
					{
						num27 = num26;
						numericSetItemConfig87 = numericSetItemConfig86;
						numericSetItemConfig85 = numericSetItemConfig84;
						list50 = list49;
						numericSetToolConfig50 = numericSetToolConfig49;
						num = 31;
						continue;
					}
					goto IL_0bee;
				case 46:
					numericSetToolConfig6 = numericSetToolConfig5;
					list6 = list5;
					numericSetItemConfig11 = numericSetItemConfig10;
					numericSetItemConfig9 = numericSetItemConfig8;
					num6 = TraceRt.WI((num5), (ExprUtility.Add((-724000714), (761957559))));
					goto IL_0d2e;
				case 6:
					numericSetToolConfig59 = numericSetToolConfig3;
					list59 = list3;
					numericSetItemConfig101 = numericSetItemConfig3;
					numericSetItemConfig102 = numericSetItemConfig4;
					num30 = TraceRt.WI((num2), (501191322));
					goto IL_0b4e;
				case 9:
					numericSetToolConfig55 = numericSetToolConfig39;
					list55 = list39;
					numericSetItemConfig94 = numericSetItemConfig65;
					numericSetItemConfig67.bTeam = (byte)num19 != 0;
					if (TraceRt.On)
					{
						numericSetItemConfig83 = numericSetItemConfig94;
						list48 = list55;
						numericSetToolConfig48 = numericSetToolConfig55;
						num = 4;
						continue;
					}
					goto IL_0afe;
				case 39:
					numericSetToolConfig10 = numericSetToolConfig;
					list10 = list;
					numericSetItemConfig16 = numericSetItemConfig;
					TraceRt.WS((ExprUtility.Multiply((-555918049), (1724648068))));
					goto IL_0f5e;
				case 4:
					numericSetToolConfig55 = numericSetToolConfig48;
					list55 = list48;
					numericSetItemConfig94 = numericSetItemConfig83;
					TraceRt.WS((156353401));
					goto IL_0afe;
				case 45:
					numericSetToolConfig18 = numericSetToolConfig20;
					list19 = list20;
					numericSetItemConfig32 = numericSetItemConfig35;
					numericSetItemConfig33 = numericSetItemConfig34;
					obj4 = obj5;
					TraceRt.WO((obj4), (432681137));
					goto IL_0bc4;
				case 5:
					numericSetToolConfig44 = numericSetToolConfig12;
					list44 = list12;
					numericSetItemConfig75 = numericSetItemConfig18;
					numericSetItemConfig76 = numericSetItemConfig19;
					obj11 = obj;
					TraceRt.WO((obj11), (176211735));
					goto IL_0a87;
				case 42:
					numericSetToolConfig2 = numericSetToolConfig4;
					list2 = list4;
					numericSetItemConfig2 = numericSetItemConfig7;
					numericSetItemConfig5 = numericSetItemConfig6;
					num3 = TraceRt.WI((num4), (222439330));
					goto IL_0b78;
				case 26:
					numericSetToolConfig31 = numericSetToolConfig24;
					list31 = list24;
					numericSetItemConfig52 = numericSetItemConfig39;
					numericSetItemConfig41.name = (string)obj7;
					numericSetItemConfig54 = numericSetItemConfig52;
					num15 = 100;
					if (TraceRt.On)
					{
						num16 = num15;
						numericSetItemConfig55 = numericSetItemConfig54;
						numericSetItemConfig53 = numericSetItemConfig52;
						list32 = list31;
						numericSetToolConfig32 = numericSetToolConfig31;
						num = 57;
						continue;
					}
					goto IL_0c8e;
				case 18:
					numericSetToolConfig51 = numericSetToolConfig37;
					list37.Add(numericSetItemConfig63);
					list51 = numericSetToolConfig51.items;
					numericSetItemConfig88 = new NumericSetItemConfig();
					numericSetItemConfig89 = numericSetItemConfig88;
					obj12 = "会心";
					if (TraceRt.On)
					{
						obj13 = obj12;
						numericSetItemConfig90 = numericSetItemConfig89;
						numericSetItemConfig91 = numericSetItemConfig88;
						list52 = list51;
						numericSetToolConfig52 = numericSetToolConfig51;
						num = 47;
						continue;
					}
					goto IL_0d04;
				case 30:
					numericSetToolConfig7 = numericSetToolConfig9;
					list7 = list9;
					numericSetItemConfig12 = numericSetItemConfig15;
					TraceRt.WS((4141359));
					goto IL_0ebe;
				case 24:
					numericSetToolConfig40 = numericSetToolConfig30;
					list40 = list30;
					numericSetItemConfig68 = numericSetItemConfig51;
					numericSetItemConfig50.nid = (cfg.numeric.ENumericId)num14;
					numericSetItemConfig70 = numericSetItemConfig68;
					num20 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num21 = num20;
						numericSetItemConfig71 = numericSetItemConfig70;
						numericSetItemConfig69 = numericSetItemConfig68;
						list41 = list40;
						numericSetToolConfig41 = numericSetToolConfig40;
						num = 53;
						continue;
					}
					goto IL_0df8;
				case 23:
					numericSetToolConfig14 = numericSetToolConfig48;
					list48.Add(numericSetItemConfig83);
					list14 = numericSetToolConfig14.items;
					numericSetItemConfig23 = new NumericSetItemConfig();
					numericSetItemConfig25 = numericSetItemConfig23;
					obj2 = "抗压";
					if (TraceRt.On)
					{
						obj3 = obj2;
						numericSetItemConfig26 = numericSetItemConfig25;
						numericSetItemConfig24 = numericSetItemConfig23;
						list15 = list14;
						numericSetToolConfig15 = numericSetToolConfig14;
						num = 22;
						continue;
					}
					goto IL_0b24;
				case 25:
					numericSetToolConfig42 = numericSetToolConfig47;
					list42 = list47;
					numericSetItemConfig72 = numericSetItemConfig81;
					numericSetItemConfig82.nid = (cfg.numeric.ENumericId)num25;
					numericSetItemConfig73 = numericSetItemConfig72;
					num22 = 0;
					if (TraceRt.On)
					{
						num7 = num22;
						numericSetItemConfig14 = numericSetItemConfig73;
						numericSetItemConfig13 = numericSetItemConfig72;
						list8 = list42;
						numericSetToolConfig8 = numericSetToolConfig42;
						num = 63;
						continue;
					}
					goto IL_0e98;
				case 52:
					numericSetToolConfig45 = numericSetToolConfig46;
					list45 = list46;
					numericSetItemConfig77 = numericSetItemConfig78;
					numericSetItemConfig79 = numericSetItemConfig80;
					num23 = TraceRt.WI((num24), (474662845));
					goto IL_0d58;
				case 41:
					numericSetToolConfig44 = new NumericSetToolConfig();
					list44 = numericSetToolConfig44.items;
					numericSetItemConfig75 = new NumericSetItemConfig();
					numericSetItemConfig76 = numericSetItemConfig75;
					obj11 = "血量";
					if (TraceRt.On)
					{
						obj = obj11;
						numericSetItemConfig19 = numericSetItemConfig76;
						numericSetItemConfig18 = numericSetItemConfig75;
						list12 = list44;
						numericSetToolConfig12 = numericSetToolConfig44;
						num = 5;
						continue;
					}
					goto IL_0a87;
				case 62:
					numericSetToolConfig43 = numericSetToolConfig4;
					list43 = list4;
					numericSetItemConfig74 = numericSetItemConfig7;
					numericSetItemConfig6.bTeam = (byte)num4 != 0;
					if (TraceRt.On)
					{
						numericSetItemConfig31 = numericSetItemConfig74;
						list18 = list43;
						numericSetToolConfig19 = numericSetToolConfig43;
						num = 21;
						continue;
					}
					goto IL_0b9e;
				case 33:
					numericSetToolConfig28 = numericSetToolConfig30;
					list28 = list30;
					numericSetItemConfig46 = numericSetItemConfig51;
					numericSetItemConfig49 = numericSetItemConfig50;
					num13 = TraceRt.WI((num14), (ExprUtility.Add((928183697), (-584616563))));
					goto IL_0dce;
				case 63:
					numericSetToolConfig42 = numericSetToolConfig8;
					list42 = list8;
					numericSetItemConfig72 = numericSetItemConfig13;
					numericSetItemConfig73 = numericSetItemConfig14;
					num22 = TraceRt.WI((num7), (330976435));
					goto IL_0e98;
				case 53:
					numericSetToolConfig40 = numericSetToolConfig41;
					list40 = list41;
					numericSetItemConfig68 = numericSetItemConfig69;
					numericSetItemConfig70 = numericSetItemConfig71;
					num20 = TraceRt.WI((num21), (357705342));
					goto IL_0df8;
				case 60:
					numericSetToolConfig38 = numericSetToolConfig39;
					list38 = list39;
					numericSetItemConfig64 = numericSetItemConfig65;
					numericSetItemConfig66 = numericSetItemConfig67;
					num18 = TraceRt.WI((num19), (1556995818 ^ 0x42182A4B));
					goto IL_0ad8;
				case 15:
					numericSetToolConfig11 = numericSetToolConfig13;
					list11 = list13;
					numericSetItemConfig17 = numericSetItemConfig22;
					numericSetItemConfig20 = numericSetItemConfig21;
					num8 = TraceRt.WI((num9), (ExprUtility.Xor((-846189854), (-683695813))));
					goto IL_0aae;
				case 13:
					numericSetToolConfig35 = numericSetToolConfig36;
					list35 = list36;
					numericSetItemConfig60 = numericSetItemConfig61;
					numericSetItemConfig62.bTeam = (byte)num17 != 0;
					if (TraceRt.On)
					{
						numericSetItemConfig63 = numericSetItemConfig60;
						list37 = list35;
						numericSetToolConfig37 = numericSetToolConfig35;
						num = 14;
						continue;
					}
					goto IL_0cde;
				case 36:
					numericSetToolConfig33 = numericSetToolConfig34;
					list33 = list34;
					numericSetItemConfig56 = numericSetItemConfig57;
					numericSetItemConfig58 = numericSetItemConfig59;
					obj9 = obj10;
					TraceRt.WO((obj9), (157778133));
					goto IL_0e44;
				case 17:
					numericSetToolConfig28 = numericSetToolConfig29;
					list28 = list29;
					numericSetItemConfig46 = numericSetItemConfig47;
					numericSetItemConfig48.name = (string)obj8;
					numericSetItemConfig49 = numericSetItemConfig46;
					num13 = 111;
					if (TraceRt.On)
					{
						num14 = num13;
						numericSetItemConfig50 = numericSetItemConfig49;
						numericSetItemConfig51 = numericSetItemConfig46;
						list30 = list28;
						numericSetToolConfig30 = numericSetToolConfig28;
						num = 33;
						continue;
					}
					goto IL_0dce;
				case 59:
					numericSetToolConfig21 = numericSetToolConfig25;
					list21 = list25;
					numericSetItemConfig36 = numericSetItemConfig42;
					numericSetItemConfig43.bTeam = (byte)num12 != 0;
					if (TraceRt.On)
					{
						numericSetItemConfig37 = numericSetItemConfig36;
						list22 = list21;
						numericSetToolConfig22 = numericSetToolConfig21;
						num = 16;
						continue;
					}
					goto IL_0c3e;
				case 40:
					numericSetToolConfig23 = numericSetToolConfig24;
					list23 = list24;
					numericSetItemConfig38 = numericSetItemConfig39;
					numericSetItemConfig40 = numericSetItemConfig41;
					obj6 = obj7;
					TraceRt.WO((obj6), (188904064));
					goto IL_0c64;
				case 16:
					numericSetToolConfig21 = numericSetToolConfig22;
					list21 = list22;
					numericSetItemConfig36 = numericSetItemConfig37;
					TraceRt.WS((81985931));
					goto IL_0c3e;
				case 27:
					numericSetToolConfig18 = numericSetToolConfig19;
					list18.Add(numericSetItemConfig31);
					list19 = numericSetToolConfig18.items;
					numericSetItemConfig32 = new NumericSetItemConfig();
					numericSetItemConfig33 = numericSetItemConfig32;
					obj4 = "攻击";
					if (TraceRt.On)
					{
						obj5 = obj4;
						numericSetItemConfig34 = numericSetItemConfig33;
						numericSetItemConfig35 = numericSetItemConfig32;
						list20 = list19;
						numericSetToolConfig20 = numericSetToolConfig18;
						num = 45;
						continue;
					}
					goto IL_0bc4;
				case 56:
					numericSetToolConfig16 = numericSetToolConfig17;
					list16 = list17;
					numericSetItemConfig27 = numericSetItemConfig28;
					numericSetItemConfig29 = numericSetItemConfig30;
					num10 = TraceRt.WI((num11), (ExprUtility.Multiply((-399452625), (935158292))));
					goto IL_0f38;
				case 48:
					numericSetToolConfig11 = numericSetToolConfig12;
					list11 = list12;
					numericSetItemConfig17 = numericSetItemConfig18;
					numericSetItemConfig19.name = (string)obj;
					numericSetItemConfig20 = numericSetItemConfig17;
					num8 = 1;
					if (TraceRt.On)
					{
						num9 = num8;
						numericSetItemConfig21 = numericSetItemConfig20;
						numericSetItemConfig22 = numericSetItemConfig17;
						list13 = list11;
						numericSetToolConfig13 = numericSetToolConfig11;
						num = 15;
						continue;
					}
					goto IL_0aae;
				case 20:
					numericSetToolConfig7 = numericSetToolConfig8;
					list7 = list8;
					numericSetItemConfig12 = numericSetItemConfig13;
					numericSetItemConfig14.bTeam = (byte)num7 != 0;
					if (TraceRt.On)
					{
						numericSetItemConfig15 = numericSetItemConfig12;
						list9 = list7;
						numericSetToolConfig9 = numericSetToolConfig7;
						num = 30;
						continue;
					}
					goto IL_0ebe;
				case 43:
					numericSetToolConfig2 = numericSetToolConfig3;
					list2 = list3;
					numericSetItemConfig2 = numericSetItemConfig3;
					numericSetItemConfig4.nid = (cfg.numeric.ENumericId)num2;
					numericSetItemConfig5 = numericSetItemConfig2;
					num3 = 0;
					if (TraceRt.On)
					{
						num4 = num3;
						numericSetItemConfig6 = numericSetItemConfig5;
						numericSetItemConfig7 = numericSetItemConfig2;
						list4 = list2;
						numericSetToolConfig4 = numericSetToolConfig2;
						num = 42;
						continue;
					}
					goto IL_0b78;
				case 32:
					{
						NumericSetToolConfig result = numericSetToolConfig;
						list.Add(numericSetItemConfig);
						return result;
					}
					IL_0d2e:
					num5 = num6;
					numericSetItemConfig8 = numericSetItemConfig9;
					numericSetItemConfig10 = numericSetItemConfig11;
					list5 = list6;
					numericSetToolConfig5 = numericSetToolConfig6;
					num = 35;
					continue;
					IL_0f5e:
					numericSetItemConfig = numericSetItemConfig16;
					list = list10;
					numericSetToolConfig = numericSetToolConfig10;
					num = 32;
					continue;
					IL_0b24:
					obj3 = obj2;
					numericSetItemConfig26 = numericSetItemConfig25;
					numericSetItemConfig24 = numericSetItemConfig23;
					list15 = list14;
					numericSetToolConfig15 = numericSetToolConfig14;
					num = 8;
					continue;
					IL_0c3e:
					numericSetItemConfig37 = numericSetItemConfig36;
					list22 = list21;
					numericSetToolConfig22 = numericSetToolConfig21;
					num = 58;
					continue;
					IL_0c8e:
					num16 = num15;
					numericSetItemConfig55 = numericSetItemConfig54;
					numericSetItemConfig53 = numericSetItemConfig52;
					list32 = list31;
					numericSetToolConfig32 = numericSetToolConfig31;
					num = 1;
					continue;
					IL_0aae:
					num9 = num8;
					numericSetItemConfig21 = numericSetItemConfig20;
					numericSetItemConfig22 = numericSetItemConfig17;
					list13 = list11;
					numericSetToolConfig13 = numericSetToolConfig11;
					num = 19;
					continue;
					IL_0dce:
					num14 = num13;
					numericSetItemConfig50 = numericSetItemConfig49;
					numericSetItemConfig51 = numericSetItemConfig46;
					list30 = list28;
					numericSetToolConfig30 = numericSetToolConfig28;
					num = 24;
					continue;
					IL_0e44:
					obj10 = obj9;
					numericSetItemConfig59 = numericSetItemConfig58;
					numericSetItemConfig57 = numericSetItemConfig56;
					list34 = list33;
					numericSetToolConfig34 = numericSetToolConfig33;
					num = 65;
					continue;
					IL_0e98:
					num7 = num22;
					numericSetItemConfig14 = numericSetItemConfig73;
					numericSetItemConfig13 = numericSetItemConfig72;
					list8 = list42;
					numericSetToolConfig8 = numericSetToolConfig42;
					num = 20;
					continue;
					IL_0bee:
					num27 = num26;
					numericSetItemConfig87 = numericSetItemConfig86;
					numericSetItemConfig85 = numericSetItemConfig84;
					list50 = list49;
					numericSetToolConfig50 = numericSetToolConfig49;
					num = 44;
					continue;
					IL_0df8:
					num21 = num20;
					numericSetItemConfig71 = numericSetItemConfig70;
					numericSetItemConfig69 = numericSetItemConfig68;
					list41 = list40;
					numericSetToolConfig41 = numericSetToolConfig40;
					num = 10;
					continue;
					IL_0ebe:
					numericSetItemConfig15 = numericSetItemConfig12;
					list9 = list7;
					numericSetToolConfig9 = numericSetToolConfig7;
					num = 7;
					continue;
					IL_0d7e:
					numericSetItemConfig93 = numericSetItemConfig92;
					list54 = list53;
					numericSetToolConfig54 = numericSetToolConfig53;
					num = 0;
					continue;
					IL_0b78:
					num4 = num3;
					numericSetItemConfig6 = numericSetItemConfig5;
					numericSetItemConfig7 = numericSetItemConfig2;
					list4 = list2;
					numericSetToolConfig4 = numericSetToolConfig2;
					num = 62;
					continue;
					IL_0a87:
					obj = obj11;
					numericSetItemConfig19 = numericSetItemConfig76;
					numericSetItemConfig18 = numericSetItemConfig75;
					list12 = list44;
					numericSetToolConfig12 = numericSetToolConfig44;
					num = 48;
					continue;
					IL_0bc4:
					obj5 = obj4;
					numericSetItemConfig34 = numericSetItemConfig33;
					numericSetItemConfig35 = numericSetItemConfig32;
					list20 = list19;
					numericSetToolConfig20 = numericSetToolConfig18;
					num = 61;
					continue;
					IL_0afe:
					numericSetItemConfig83 = numericSetItemConfig94;
					list48 = list55;
					numericSetToolConfig48 = numericSetToolConfig55;
					num = 23;
					continue;
					IL_0e1e:
					numericSetItemConfig45 = numericSetItemConfig44;
					list27 = list26;
					numericSetToolConfig27 = numericSetToolConfig26;
					num = 12;
					continue;
					IL_0f0e:
					num29 = num28;
					numericSetItemConfig99 = numericSetItemConfig98;
					numericSetItemConfig100 = numericSetItemConfig95;
					list58 = list56;
					numericSetToolConfig58 = numericSetToolConfig56;
					num = 3;
					continue;
					IL_0b4e:
					num2 = num30;
					numericSetItemConfig4 = numericSetItemConfig102;
					numericSetItemConfig3 = numericSetItemConfig101;
					list3 = list59;
					numericSetToolConfig3 = numericSetToolConfig59;
					num = 43;
					continue;
					IL_0c64:
					obj7 = obj6;
					numericSetItemConfig41 = numericSetItemConfig40;
					numericSetItemConfig39 = numericSetItemConfig38;
					list24 = list23;
					numericSetToolConfig24 = numericSetToolConfig23;
					num = 26;
					continue;
					IL_0e6e:
					num25 = num31;
					numericSetItemConfig82 = numericSetItemConfig104;
					numericSetItemConfig81 = numericSetItemConfig103;
					list47 = list60;
					numericSetToolConfig47 = numericSetToolConfig60;
					num = 25;
					continue;
					IL_0f38:
					num11 = num10;
					numericSetItemConfig30 = numericSetItemConfig29;
					numericSetItemConfig28 = numericSetItemConfig27;
					list17 = list16;
					numericSetToolConfig17 = numericSetToolConfig16;
					num = 28;
					continue;
					IL_0cde:
					numericSetItemConfig63 = numericSetItemConfig60;
					list37 = list35;
					numericSetToolConfig37 = numericSetToolConfig35;
					num = 18;
					continue;
					IL_0ad8:
					num19 = num18;
					numericSetItemConfig67 = numericSetItemConfig66;
					numericSetItemConfig65 = numericSetItemConfig64;
					list39 = list38;
					numericSetToolConfig39 = numericSetToolConfig38;
					num = 9;
					continue;
					IL_0ee4:
					obj14 = obj15;
					numericSetItemConfig97 = numericSetItemConfig110;
					numericSetItemConfig96 = numericSetItemConfig109;
					list57 = list63;
					numericSetToolConfig57 = numericSetToolConfig63;
					num = 2;
					continue;
					IL_0cb8:
					num17 = num32;
					numericSetItemConfig62 = numericSetItemConfig106;
					numericSetItemConfig61 = numericSetItemConfig105;
					list36 = list61;
					numericSetToolConfig36 = numericSetToolConfig61;
					num = 13;
					continue;
					IL_0b9e:
					numericSetItemConfig31 = numericSetItemConfig74;
					list18 = list43;
					numericSetToolConfig19 = numericSetToolConfig43;
					num = 27;
					continue;
					IL_0d04:
					obj13 = obj12;
					numericSetItemConfig90 = numericSetItemConfig89;
					numericSetItemConfig91 = numericSetItemConfig88;
					list52 = list51;
					numericSetToolConfig52 = numericSetToolConfig51;
					num = 34;
					continue;
					IL_0c18:
					num12 = num33;
					numericSetItemConfig43 = numericSetItemConfig108;
					numericSetItemConfig42 = numericSetItemConfig107;
					list25 = list62;
					numericSetToolConfig25 = numericSetToolConfig62;
					num = 59;
					continue;
					IL_0d58:
					num24 = num23;
					numericSetItemConfig80 = numericSetItemConfig79;
					numericSetItemConfig78 = numericSetItemConfig77;
					list46 = list45;
					numericSetToolConfig46 = numericSetToolConfig45;
					num = 54;
					continue;
					IL_0da4:
					obj8 = obj16;
					numericSetItemConfig48 = numericSetItemConfig112;
					numericSetItemConfig47 = numericSetItemConfig111;
					list29 = list64;
					numericSetToolConfig29 = numericSetToolConfig64;
					num = 17;
					continue;
				}
				break;
			}
			TraceRt.E0((404694423));
			goto IL_07d9;
		}
	}
}
