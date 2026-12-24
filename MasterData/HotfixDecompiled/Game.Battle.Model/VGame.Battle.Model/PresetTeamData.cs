namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class PresetTeamData : IMemoryPackable<PresetTeamData>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class PresetTeamDataFormatter : MemoryPackFormatter<PresetTeamData>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PresetTeamData value)
			{
				PresetTeamData.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref PresetTeamData value)
			{
				PresetTeamData.Deserialize(ref reader, ref value);
			}
		}

		public static string jsonRootPath;

		public static string assetCachePath;

		[fsSerializeAs("info")]
		[MemoryPackOrder(0)]
		public TeamSaveData info = new TeamSaveData();

		[fsSerializeAs("extra")]
		[MemoryPackOrder(1)]
		public TeamExtraBuildData data = new TeamExtraBuildData();

		[NonSerialized]
		[MemoryPackIgnore]
		public ESaveDataSource dataSource;

		[NonSerialized]
		[MemoryPackIgnore]
		public string fileName;

		public static string RuntimeWritableRoot
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_002f;
				IL_002f:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return ZString.Concat((string)(Application.persistentDataPath), (string)("/PresetTeam/"));
				}
				TraceRt.E0((0x3929189 ^ 312358143));
				goto IL_002f;
			}
		}

		[MemoryPackConstructor]
		public PresetTeamData()
		{
		}

		public static PresetTeamData CreateOnlyCharacterDefaultData(int boardID, PVEDebugInfo info)
		{
			int num;
			if (TraceRt.On)
			{
				num = 13;
				goto IL_000c;
			}
			goto IL_0099;
			IL_0099:
			num = 9;
			goto IL_000c;
			IL_000c:
			Dictionary<int, List<int>> dictionary5 = default;
			int num11 = default;
			List<int> list3 = default;
			PresetTeamData presetTeamData = default;
			int num4 = default;
			int debugCharacterID = default;
			int num7 = default;
			List<int> list = default;
			TeamExtraBuildData teamExtraBuildData2 = default;
			int num9 = default;
			Dictionary<int, int> dictionary = default;
			CharacterExtraBuildData characterExtraBuildData4 = default;
			int num6 = default;
			Dictionary<int, CharacterExtraBuildData> dictionary3 = default;
			CharacterExtraBuildData characterExtraBuildData2 = default;
			int num3 = default;
			cfg.character.CCharacter cCharacter = default;
			int debugCharacterStyle = default;
			while (true)
			{
				List<int> list4;
				int num12;
				TeamExtraBuildData teamExtraBuildData;
				int num8;
				Dictionary<int, CharacterExtraBuildData> dictionary2;
				int num5;
				CharacterExtraBuildData characterExtraBuildData3;
				Dictionary<int, int> dictionary6;
				CharacterExtraBuildData characterExtraBuildData;
				int num2;
				Dictionary<int, List<int>> dictionary4;
				int num10;
				List<int> list2;
				switch (num)
				{
				case 8:
					dictionary5.Add(num11, list3);
					list4 = presetTeamData.info.characterVTypeList[num4];
					num12 = debugCharacterID;
					if (TraceRt.On)
					{
						num7 = num12;
						list = list4;
						num = 3;
						continue;
					}
					goto IL_0372;
				case 14:
					teamExtraBuildData = teamExtraBuildData2;
					num8 = TraceRt.WI((num9), (474390503));
					goto IL_0392;
				case 2:
					dictionary.Clear();
					((ICollection<KeyValuePair<int, int>>)(presetTeamData.data.data[num4].Attributes)).AddRange((IEnumerable<KeyValuePair<int, int>>)(info.debugCharacterAttrs));
					goto IL_0402;
				case 3:
					list4 = list;
					num12 = num7;
					TraceRt.WS((199975741));
					goto IL_0372;
				case 5:
					teamExtraBuildData2.fans = num9;
					dictionary2 = presetTeamData.data.data;
					num5 = num4;
					characterExtraBuildData3 = new CharacterExtraBuildData();
					if (TraceRt.On)
					{
						characterExtraBuildData4 = characterExtraBuildData3;
						num6 = num5;
						dictionary3 = dictionary2;
						num = 12;
						continue;
					}
					goto IL_03b4;
				case 1:
					characterExtraBuildData2.OnStageState = (EOnStageState)num3;
					dictionary6 = presetTeamData.data.data[num4].Attributes;
					if (TraceRt.On)
					{
						dictionary = dictionary6;
						num = 0;
						continue;
					}
					goto IL_03f4;
				case 0:
					dictionary6 = dictionary;
					TraceRt.WS((154312576));
					goto IL_03f4;
				case 4:
					dictionary3[num6] = characterExtraBuildData4;
					characterExtraBuildData = presetTeamData.data.data[num4];
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num2;
						characterExtraBuildData2 = characterExtraBuildData;
						num = 6;
						continue;
					}
					goto IL_03d6;
				case 7:
					dictionary4 = dictionary5;
					num10 = num11;
					list2 = list3;
					TraceRt.WS((ExprUtility.Add((-346873726), (392177655))));
					goto IL_0350;
				case 11:
					num4 = (int)((cfg.character.CCharacter)(cCharacter)).IpId;
					dictionary4 = presetTeamData.info.characterVTypeList;
					num10 = num4;
					list2 = new List<int>();
					if (TraceRt.On)
					{
						list3 = list2;
						num11 = num10;
						dictionary5 = dictionary4;
						num = 7;
						continue;
					}
					goto IL_0350;
				case 10:
				{
					list.Add(num7);
					cfg.ip_character.CIPCharacter cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)(num4));
					((TeamSaveData)(presetTeamData.info)).AddChess((((cfg.ip_character.CIPCharacter)(cIPCharacter)).ChessID), (TeamSaveData.DefaultChessLv));
					((TeamSaveData)(presetTeamData.info)).AddOnlyCharacterBoard((boardID), (num4), (debugCharacterID), (debugCharacterStyle));
					teamExtraBuildData = presetTeamData.data;
					num8 = info.debugCharacterFans;
					if (TraceRt.On)
					{
						num9 = num8;
						teamExtraBuildData2 = teamExtraBuildData;
						num = 14;
						continue;
					}
					goto IL_0392;
				}
				case 12:
					dictionary2 = dictionary3;
					num5 = num6;
					characterExtraBuildData3 = characterExtraBuildData4;
					TraceRt.WS((430823990));
					goto IL_03b4;
				case 9:
					presetTeamData = new PresetTeamData();
					debugCharacterID = info.debugCharacterID;
					debugCharacterStyle = info.debugCharacterStyle;
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((debugCharacterID));
					if (cCharacter != null)
					{
						num = 11;
						continue;
					}
					goto IL_0402;
				case 6:
					{
						characterExtraBuildData = characterExtraBuildData2;
						num2 = TraceRt.WI((num3), (ExprUtility.Xor((-1558967966), (-1143905221))));
						goto IL_03d6;
					}
					IL_0402:
					return presetTeamData;
					IL_0350:
					list3 = list2;
					num11 = num10;
					dictionary5 = dictionary4;
					num = 8;
					continue;
					IL_0392:
					num9 = num8;
					teamExtraBuildData2 = teamExtraBuildData;
					num = 5;
					continue;
					IL_03d6:
					num3 = num2;
					characterExtraBuildData2 = characterExtraBuildData;
					num = 1;
					continue;
					IL_03f4:
					dictionary = dictionary6;
					num = 2;
					continue;
					IL_0372:
					num7 = num12;
					list = list4;
					num = 10;
					continue;
					IL_03b4:
					characterExtraBuildData4 = characterExtraBuildData3;
					num6 = num5;
					dictionary3 = dictionary2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E1((491097306), (boardID));
			goto IL_0099;
		}

		public static string GetRuntimeWritablePath(string fileName)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ZString.Concat((string)(PresetTeamData.RuntimeWritableRoot), (string)(fileName), (string)(".json"));
			}
			TraceRt.E0((224465788));
			goto IL_003a;
		}

		private void WriteToJson(string fileName)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0100;
			IL_0100:
			num = 4;
			goto IL_000b;
			IL_000b:
			string contents = default;
			string path = default;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 4:
					contents = JSONSerializer.Serialize((System.Type)(typeof(PresetTeamData)), (this), (((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (!string.IsNullOrEmpty(Path.GetDirectoryName(fileName)))
					{
						num = 3;
						continue;
					}
					text = PresetTeamData.RuntimeWritableRoot;
					goto IL_010b;
				case 5:
					path = (string)obj;
					if (!Directory.Exists(path))
					{
						num = 0;
						continue;
					}
					goto IL_002e;
				case 0:
					Directory.CreateDirectory(path);
					goto IL_002e;
				case 3:
					text = Path.GetDirectoryName(PresetTeamData.GetRuntimeWritablePath((string)(fileName)));
					goto IL_010b;
				case 2:
					{
						File.WriteAllText(PresetTeamData.GetRuntimeWritablePath((string)(fileName)), contents, Encoding.UTF8);
						return;
					}
					IL_010b:
					obj = text;
					num = 5;
					continue;
					IL_002e:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((174730478));
			goto IL_0100;
		}

		public static string GetConfLoadPath(string fileName)
		{
			return PathUtil.GetPresetTeamPath((string)(fileName));
		}

		public static PresetTeamData LoadData(string fileName)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_003d;
			IL_003d:
			num = 1;
			goto IL_0009;
			IL_0009:
			PresetTeamData presetTeamData;
			TeamSaveData teamSaveData4 = default;
			PresetTeamData presetTeamData6 = default;
			int num2 = default;
			TeamSaveData teamSaveData = default;
			int num4 = default;
			PresetTeamData presetTeamData3 = default;
			object obj = default;
			PresetTeamData presetTeamData4 = default;
			switch (num)
			{
			case 1:
				{
					presetTeamData = null;
					try
					{
						num = 2;
						string text = default;
						string path = default;
						while (true)
						{
							switch (num)
							{
							case 1:
								presetTeamData = JSONSerializer.Deserialize<PresetTeamData>((string)(text));
								break;
							default:
								path = PresetTeamData.GetRuntimeWritablePath((string)(fileName));
								if (File.Exists(path))
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								text = File.ReadAllText(path);
								if (!string.IsNullOrEmpty(text))
								{
									num = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception ex2 = ex;
							Log.LogError((string)("PresetTeamData 读取沙盒存档失败 fileName={0} err={1}"), (string)(fileName), (string)(ex2.Message));
							presetTeamData = null;
							break;
						}
						}
					}
					if (presetTeamData == null)
					{
						num = 5;
						goto IL_0107;
					}
					goto IL_01d2;
				}
				IL_01d2:
				if (presetTeamData != null)
				{
					num = 7;
					goto IL_0107;
				}
				return null;
				IL_0107:
				while (true)
				{
					TeamSaveData teamSaveData2;
					int num5;
					TeamSaveData teamSaveData3;
					PresetTeamData presetTeamData5;
					PresetTeamData presetTeamData2;
					int num3;
					PresetTeamData presetTeamData7;
					object obj2;
					switch (num)
					{
					case 8:
						teamSaveData4.parent = presetTeamData6;
						teamSaveData2 = presetTeamData.info;
						num5 = 1;
						if (TraceRt.On)
						{
							num2 = num5;
							teamSaveData = teamSaveData2;
							num = 6;
							continue;
						}
						goto IL_02d4;
					case 1:
						teamSaveData3 = teamSaveData4;
						presetTeamData5 = presetTeamData6;
						TraceRt.WO((presetTeamData5), (336206572));
						goto IL_02b4;
					case 7:
						presetTeamData2 = presetTeamData;
						num3 = 1;
						if (TraceRt.On)
						{
							num4 = num3;
							presetTeamData3 = presetTeamData2;
							num = 3;
							continue;
						}
						goto IL_0274;
					case 2:
						presetTeamData3.dataSource = (ESaveDataSource)num4;
						presetTeamData7 = presetTeamData;
						obj2 = fileName;
						if (TraceRt.On)
						{
							obj = obj2;
							presetTeamData4 = presetTeamData7;
							num = 4;
							continue;
						}
						goto IL_0294;
					case 4:
						presetTeamData7 = presetTeamData4;
						obj2 = obj;
						TraceRt.WO((obj2), (384183018));
						goto IL_0294;
					case 0:
						presetTeamData4.fileName = (string)obj;
						teamSaveData3 = presetTeamData.info;
						presetTeamData5 = presetTeamData;
						if (TraceRt.On)
						{
							presetTeamData6 = presetTeamData5;
							teamSaveData4 = teamSaveData3;
							num = 1;
							continue;
						}
						goto IL_02b4;
					case 6:
						teamSaveData2 = teamSaveData;
						num5 = TraceRt.WI((num2), (455126838));
						goto IL_02d4;
					case 3:
						presetTeamData2 = presetTeamData3;
						num3 = TraceRt.WI((num4), (ExprUtility.Multiply((-1415494401), (1791440779))));
						goto IL_0274;
					case 9:
						{
							teamSaveData.dataSource = (ESaveDataSource)num2;
							((TeamSaveData)(presetTeamData.info)).FreshChessInstanceID();
							return presetTeamData;
						}
						IL_02b4:
						presetTeamData6 = presetTeamData5;
						teamSaveData4 = teamSaveData3;
						num = 8;
						continue;
						IL_0294:
						obj = obj2;
						presetTeamData4 = presetTeamData7;
						num = 0;
						continue;
						IL_02d4:
						num2 = num5;
						teamSaveData = teamSaveData2;
						num = 9;
						continue;
						IL_0274:
						num4 = num3;
						presetTeamData3 = presetTeamData2;
						num = 2;
						continue;
					}
					break;
				}
				presetTeamData = SerializeHelper.Deserialize<PresetTeamData>((string)(PresetTeamData.GetConfLoadPath((string)(fileName))), (((byte)(1))) != 0);
				goto IL_01d2;
			}
			TraceRt.E0((323877202));
			goto IL_003d;
		}

		public void SaveData()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0037;
			IL_0037:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((PresetTeamData)(this)).WriteToJson((string)(fileName));
				return;
			}
			TraceRt.E0((237679587));
			goto IL_0037;
		}

		public void SaveData(TeamSaveData teamData)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_013a;
			IL_013a:
			num = 0;
			goto IL_000b;
			IL_000b:
			PresetTeamData presetTeamData9 = default;
			PresetTeamData presetTeamData11 = default;
			TeamExtraBuildData teamExtraBuildData2 = default;
			PresetTeamData presetTeamData7 = default;
			PresetTeamData presetTeamData6 = default;
			TeamSaveData teamSaveData2 = default;
			PresetTeamData presetTeamData2 = default;
			PresetTeamData presetTeamData3 = default;
			object obj = default;
			PresetTeamData presetTeamData13 = default;
			PresetTeamData presetTeamData15 = default;
			int num3 = default;
			while (true)
			{
				PresetTeamData presetTeamData8;
				PresetTeamData presetTeamData10;
				TeamExtraBuildData teamExtraBuildData;
				PresetTeamData presetTeamData4;
				PresetTeamData presetTeamData5;
				TeamSaveData teamSaveData;
				PresetTeamData presetTeamData16;
				PresetTeamData presetTeamData17;
				object obj2;
				PresetTeamData presetTeamData12;
				PresetTeamData presetTeamData14;
				int num2;
				switch (num)
				{
				case 2:
					if (teamData == info)
					{
						goto IL_0169;
					}
					num = 3;
					continue;
				case 5:
					presetTeamData8 = presetTeamData9;
					presetTeamData10 = presetTeamData11;
					teamExtraBuildData = teamExtraBuildData2;
					TraceRt.WO((teamExtraBuildData), (439727276));
					goto IL_01d8;
				case 8:
					presetTeamData4 = presetTeamData7;
					presetTeamData5 = presetTeamData6;
					teamSaveData = teamSaveData2;
					TraceRt.WO((teamSaveData), (448623740));
					goto IL_01b9;
				case 10:
					presetTeamData16 = presetTeamData2;
					presetTeamData17 = presetTeamData3;
					obj2 = obj;
					TraceRt.WO((obj2), (126189565));
					goto IL_021c;
				case 4:
					presetTeamData16 = presetTeamData13;
					presetTeamData15.dataSource = (ESaveDataSource)num3;
					presetTeamData17 = presetTeamData16;
					obj2 = fileName;
					if (TraceRt.On)
					{
						obj = obj2;
						presetTeamData3 = presetTeamData17;
						presetTeamData2 = presetTeamData16;
						num = 10;
						continue;
					}
					goto IL_021c;
				case 7:
					presetTeamData12 = presetTeamData9;
					presetTeamData11.data = teamExtraBuildData2;
					presetTeamData14 = presetTeamData12;
					num2 = (int)dataSource;
					if (TraceRt.On)
					{
						num3 = num2;
						presetTeamData15 = presetTeamData14;
						presetTeamData13 = presetTeamData12;
						num = 12;
						continue;
					}
					goto IL_01fa;
				case 12:
					presetTeamData12 = presetTeamData13;
					presetTeamData14 = presetTeamData15;
					num2 = TraceRt.WI((num3), (88798109));
					goto IL_01fa;
				case 1:
					presetTeamData8 = presetTeamData7;
					presetTeamData6.info = teamSaveData2;
					presetTeamData10 = presetTeamData8;
					teamExtraBuildData = data;
					if (TraceRt.On)
					{
						teamExtraBuildData2 = teamExtraBuildData;
						presetTeamData11 = presetTeamData10;
						presetTeamData9 = presetTeamData8;
						num = 5;
						continue;
					}
					goto IL_01d8;
				case 11:
					((PresetTeamData)(this)).SaveData();
					return;
				case 0:
					if (teamData != null)
					{
						num = 2;
						continue;
					}
					goto IL_0169;
				case 3:
					presetTeamData4 = new PresetTeamData();
					presetTeamData5 = presetTeamData4;
					teamSaveData = teamData;
					if (TraceRt.On)
					{
						teamSaveData2 = teamSaveData;
						presetTeamData6 = presetTeamData5;
						presetTeamData7 = presetTeamData4;
						num = 8;
						continue;
					}
					goto IL_01b9;
				case 6:
					{
						PresetTeamData presetTeamData = presetTeamData2;
						presetTeamData3.fileName = (string)obj;
						((PresetTeamData)(presetTeamData)).WriteToJson((string)(fileName));
						return;
					}
					IL_01b9:
					teamSaveData2 = teamSaveData;
					presetTeamData6 = presetTeamData5;
					presetTeamData7 = presetTeamData4;
					num = 1;
					continue;
					IL_01d8:
					teamExtraBuildData2 = teamExtraBuildData;
					presetTeamData11 = presetTeamData10;
					presetTeamData9 = presetTeamData8;
					num = 7;
					continue;
					IL_01fa:
					num3 = num2;
					presetTeamData15 = presetTeamData14;
					presetTeamData13 = presetTeamData12;
					num = 4;
					continue;
					IL_0169:
					num = 11;
					continue;
					IL_021c:
					obj = obj2;
					presetTeamData3 = presetTeamData17;
					presetTeamData2 = presetTeamData16;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((681564917), (889352983))));
			goto IL_013a;
		}

		[LogTrackIgnore]
		public static void GetAllFiles(List<string> ret)
		{
			string[] files = default;
			int num2 = default;
						goto __obf_state_2473_default;
			__obf_state_2473_0:
				{
					string path = files[num2];
					ret.Add(Path.ChangeExtension(Path.GetRelativePath(jsonRootPath, path), null).Replace((char)(92), (char)47));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_002a;
				}
			__obf_state_2473_2:
				if (num2 < files.Length)
				{
					goto __obf_state_2473_0;
				}
				return;
			__obf_state_2473_default:
				{
					ret.Clear();
					files = Directory.GetFiles(jsonRootPath, "*.json", (SearchOption)(1));
					num2 = 0;
					goto IL_002a;
				}
			IL_002a:
				goto __obf_state_2473_2;


		}

		static PresetTeamData()
		{
			jsonRootPath = ZString.Concat((string)(GameCfgPath.Key((string)(GameCfgPath.SkillBoardRoot((string)("PresetTeam"))))), (string)("/"));
			assetCachePath = ZString.Concat((string)(GameCfgPath.Key((string)(GameCfgPath.SkillBoardRoot((string)("PresetTeam"))))), (string)("/"));
			PresetTeamData.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2474_default;
			__obf_state_2474_0:
				if (!MemoryPackFormatterProvider.IsRegistered<PresetTeamData[]>())
				{
					goto __obf_state_2474_1;
				}
				return;
			__obf_state_2474_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<PresetTeamData>)(new PresetTeamDataFormatter()));
				goto IL_0064;
			__obf_state_2474_default:
				if (!MemoryPackFormatterProvider.IsRegistered<PresetTeamData>())
				{
					goto __obf_state_2474_3;
				}
				goto IL_0064;
			__obf_state_2474_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<PresetTeamData[]>)(new ArrayFormatter<PresetTeamData>()));
					return;
				}
			IL_0064:
				goto __obf_state_2474_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PresetTeamData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteObjectHeader(memberCount);
			writer.WritePackable(in value.info);
			writer.WritePackable(in value.data);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref PresetTeamData? value)
		{
			int num = 17;
			byte b = default;
			byte b2 = default;
			TeamSaveData teamSaveData = default;
			TeamExtraBuildData teamExtraBuildData = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((b > b2) ? 24 : 11);
					break;
				case 5:
					teamSaveData = value.info;
					teamExtraBuildData = value.data;
					goto IL_0136;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(PresetTeamData)), ((b2)), ((b)));
					return;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref teamSaveData);
					if (b != (1))
					{
						num = 13;
						break;
					}
					goto IL_0271;
				case 12:
					value.info = teamSaveData;
					goto IL_007b;
				case 23:
					b2 = (byte)num2;
					num = ((b != b2) ? 6 : 22);
					break;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref teamExtraBuildData);
					_ = 2;
					goto IL_0271;
				case 4:
					value = new PresetTeamData();
					num = ((!MemoryPackSerializer.release) ? 21 : 7);
					break;
				case 14:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					return;
				case 7:
					if ((1) <= b)
					{
						num = 12;
						break;
					}
					goto IL_007b;
				case 11:
					num = ((value == null) ? 16 : 5);
					break;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref teamSaveData);
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_0271;
				case 22:
					num = ((value == null) ? 0 : 3);
					break;
				case 25:
					value.info = teamSaveData;
					goto IL_0326;
				case 18:
					value.data = teamExtraBuildData;
					return;
				case 9:
					value = null;
					return;
				case 16:
					teamSaveData = null;
					teamExtraBuildData = null;
					goto IL_0136;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 23;
					}
					else
					{
						num = 9;
					}
					break;
				case 20:
					value.info = teamSaveData;
					value.data = teamExtraBuildData;
					return;
				case 3:
					teamSaveData = value.info;
					teamExtraBuildData = value.data;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref teamSaveData);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref teamExtraBuildData);
					goto IL_00d2;
				case 10:
					if (value != null)
					{
						goto IL_00d2;
					}
					goto IL_0101;
				case 0:
					teamSaveData = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<TeamSaveData>();
					teamExtraBuildData = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<VGame.Battle.Model.TeamExtraBuildData>();
					goto IL_0101;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref teamExtraBuildData);
					if (b != 2)
					{
					}
					goto IL_0271;
				case 8:
					value.data = teamExtraBuildData;
					return;
				case 2:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					return;
				case 21:
					{
						if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
						{
							num = 25;
							break;
						}
						goto IL_0326;
					}
					IL_0101:
					num = 4;
					break;
					IL_00d2:
					num = 20;
					break;
					IL_0271:
					num = 10;
					break;
					IL_0326:
					num = 2;
					break;
					IL_0136:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 1 : 15);
						break;
					}
					goto IL_0271;
					IL_007b:
					num = 14;
					break;
				}
			}
		}
	}
}
