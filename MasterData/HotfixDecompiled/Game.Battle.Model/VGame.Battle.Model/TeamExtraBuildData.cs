namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class TeamExtraBuildData : IMemoryPackable<TeamExtraBuildData>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TeamExtraBuildDataFormatter : MemoryPackFormatter<TeamExtraBuildData>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TeamExtraBuildData value)
			{
				TeamExtraBuildData.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TeamExtraBuildData value)
			{
				VGame.Battle.Model.TeamExtraBuildData.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		[fsSerializeAs("data")]
		public Dictionary<int, CharacterExtraBuildData> data = new Dictionary<int, CharacterExtraBuildData>();

		[MemoryPackOrder(1)]
		[fsSerializeAs("fans")]
		public int fans;

		[MemoryPackOrder(2)]
		[fsSerializeAs("teamName")]
		public string teamName = "";

		[MemoryPackOrder(3)]
		[fsSerializeAs("teamIcon")]
		public string teamIcon;

		[MemoryPackOrder(4)]
		[fsSerializeAs("rankNameTextID")]
		public int rankNameTextID;

		[MemoryPackOrder(5)]
		[fsSerializeAs("rankLevel")]
		public cfg.Cultivation.EMemoryCardGradeType rankLevel;

		[MemoryPackOrder(6)]
		[fsSerializeAs("score")]
		public int score;

		[MemoryPackOrder(7)]
		[fsSerializeAs("CellsData")]
		public Dictionary<Vector2_Int, CellBuff> CellsData = new Dictionary<Vector2_Int, CellBuff>();

		[MemoryPackOrder(8)]
		[fsSerializeAs("ExtraFeatures")]
		public List<int> ExtraFeatures = new List<int>();

		public bool IsCharacterForceOnStage(int ipid)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return data[ipid].OnStageState == (EOnStageState)ExprUtility.Xor((-2097817526), (-2097817525));
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((!data.ContainsKey(ipid)) ? 0 : 1);
			}
		}

		public bool IsCharacterCanOnStage(int ipid)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((data[ipid].OnStageState == (EOnStageState)2) ? 1 : 0) == 0;
				case 2:
					return (byte)(1) != 0;
				}
				num = (data.ContainsKey(ipid) ? 0 : 2);
			}
		}

		public int GetCharacterAttr(int ipid, cfg.Cultivation.EAttributeType attr)
		{
			int num = 2;
			Dictionary<int, int> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return ExprUtility.Multiply((-1691519837), (0));
				case 4:
					return dictionary.GetValueOrDefault((int)attr);
				default:
					num = (data.ContainsKey(ipid) ? 0 : 1);
					break;
				case 0:
				{
					Dictionary<int, int> attributes = data[ipid].Attributes;
					if (attributes == null)
					{
						dictionary = attributes;
						num = 3;
					}
					else
					{
						dictionary = attributes;
						num = 4;
					}
					break;
				}
				case 1:
					return 0;
				}
			}
		}

		public int GetStarLevel(int ipid)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return data[ipid].StarLevel;
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				}
				num = ((!data.ContainsKey(ipid)) ? 0 : 2);
			}
		}

		public bool IsCharacterStyleUnlock(int ipid, int vTypeID, int styleID)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = (data[ipid].StyleList.ContainsKey(vTypeID) ? 1 : 0);
					break;
				default:
					num = ((!data.ContainsKey(ipid)) ? 2 : 4);
					break;
				case 1:
					return data[ipid].StyleList[vTypeID].styleID.Contains(styleID);
				case 0:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public int GetFirstUnlockedStyleId(int ipid, int vTypeID)
		{
			int num = 8;
			int num2 = default;
			CharacterStyleInfo value = default;
			object obj2 = default;
			object obj = default;
			CharacterExtraBuildData value2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					return 0;
				case 7:
					num = ((num2 < value.styleID.Count) ? 6 : 2);
					break;
				case 3:
					if (obj2 != null)
					{
						num = 9;
						break;
					}
					goto IL_0096;
				case 4:
					if (obj != null)
					{
						num = 1;
						break;
					}
					goto IL_00b8;
				case 1:
					if (value2.StyleList.TryGetValue(vTypeID, out value))
					{
						obj2 = value?.styleID;
						num = 3;
						break;
					}
					goto IL_0096;
				case 11:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00a1;
				default:
					if (data.TryGetValue(ipid, out value2))
					{
						obj = value2?.StyleList;
						num = 4;
						break;
					}
					goto IL_00b8;
				case 0:
					return value.styleID[num2];
				case 6:
					num = ((value.styleID[num2] > ExprUtility.Multiply((-1691519837), (0))) ? 0 : 11);
					break;
				case 9:
					num2 = 0;
					goto IL_00a1;
				case 5:
					return 0;
				case 2:
					{
						return 0;
					}
					IL_0096:
					num = 5;
					break;
					IL_00b8:
					num = 10;
					break;
					IL_00a1:
					num = 7;
					break;
				}
			}
		}

		static TeamExtraBuildData()
		{
			VGame.Battle.Model.TeamExtraBuildData.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2476_default;
			__obf_state_2476_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VGame.Battle.Model.TeamExtraBuildData[]>)(new ArrayFormatter<TeamExtraBuildData>()));
				goto IL_00e6;
			__obf_state_2476_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<Vector2_Int, VGame.Battle.Model.CellBuff>>)(new DictionaryFormatter<Vector2_Int, CellBuff>()));
				goto IL_00b1;
			__obf_state_2476_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VGame.Battle.Model.TeamExtraBuildData>)(new TeamExtraBuildDataFormatter()));
				goto IL_003e;
			__obf_state_2476_default:
				if (!MemoryPackFormatterProvider.IsRegistered<VGame.Battle.Model.TeamExtraBuildData>())
				{
					goto __obf_state_2476_2;
				}
				goto IL_003e;
			__obf_state_2476_0:
				if (!MemoryPackFormatterProvider.IsRegistered<VGame.Battle.Model.TeamExtraBuildData[]>())
				{
					goto __obf_state_2476_3;
				}
				goto IL_00e6;
			__obf_state_2476_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Cultivation.EMemoryCardGradeType>)(new UnmanagedFormatter<cfg.Cultivation.EMemoryCardGradeType>()));
				goto IL_011d;
			__obf_state_2476_10:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_2476_11:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<int, VGame.Battle.Model.CharacterExtraBuildData>>)(new DictionaryFormatter<int, CharacterExtraBuildData>()));
				goto IL_00fc;
			__obf_state_2476_7:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<Vector2_Int, VGame.Battle.Model.CellBuff>>())
				{
					goto __obf_state_2476_4;
				}
				goto IL_00b1;
			__obf_state_2476_1:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Cultivation.EMemoryCardGradeType>())
				{
					goto __obf_state_2476_6;
				}
				goto IL_011d;
			__obf_state_2476_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<int, VGame.Battle.Model.CharacterExtraBuildData>>())
				{
					goto __obf_state_2476_11;
				}
				goto IL_00fc;
			__obf_state_2476_9:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
					{
						goto __obf_state_2476_10;
					}
					return;
				}
			IL_003e:
				goto __obf_state_2476_0;
			IL_00b1:
				goto __obf_state_2476_9;
			IL_00fc:
				goto __obf_state_2476_1;
			IL_011d:
				goto __obf_state_2476_7;
			IL_00e6:
				goto __obf_state_2476_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TeamExtraBuildData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteObjectHeader(memberCount);
			writer.WriteValue(in value.data);
			writer.WriteUnmanaged(in value.fans);
			writer.WriteString(value.teamName);
			writer.WriteString(value.teamIcon);
			writer.WriteUnmanaged(in value.rankNameTextID, in value.rankLevel, in value.score);
			writer.WriteValue(in value.CellsData);
			writer.WriteValue(in value.ExtraFeatures);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TeamExtraBuildData? value)
		{
			int num = 65;
			List<int> extraFeatures = default;
			int num3 = default;
			int num2 = default;
			byte b = default;
			Dictionary<Vector2_Int, CellBuff> cellsData = default;
			cfg.Cultivation.EMemoryCardGradeType eMemoryCardGradeType = default;
			int num5 = default;
			Dictionary<int, CharacterExtraBuildData> dictionary = default;
			string text = default;
			string text2 = default;
			int num4 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					value.ExtraFeatures = extraFeatures;
					return;
				case 52:
					value.score = num3;
					goto IL_096b;
				case 27:
					value.score = num3;
					goto IL_0563;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_0466;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
						num = 61;
						break;
					}
					goto IL_0466;
				case 5:
					value.CellsData = cellsData;
					goto IL_03ee;
				case 11:
					value.rankLevel = eMemoryCardGradeType;
					goto IL_01bf;
				case 0:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_070f;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num5);
					if (b != 5)
					{
						num = 45;
						break;
					}
					goto IL_0466;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref extraFeatures);
					if (b != 9)
					{
					}
					goto IL_0466;
				case 60:
					value.rankLevel = eMemoryCardGradeType;
					goto IL_04b5;
				case 38:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 57;
						break;
					}
					goto IL_0466;
				case 50:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 28;
						break;
					}
					goto IL_0409;
				case 16:
					dictionary = value.data;
					num2 = value.fans;
					text = value.teamName;
					text2 = value.teamIcon;
					num5 = value.rankNameTextID;
					eMemoryCardGradeType = value.rankLevel;
					num3 = value.score;
					cellsData = value.CellsData;
					extraFeatures = value.ExtraFeatures;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref dictionary);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num5);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Cultivation.EMemoryCardGradeType>(out eMemoryCardGradeType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref cellsData);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref extraFeatures);
					goto IL_0650;
				case 8:
					num = ((value == null) ? 54 : 53);
					break;
				case 51:
					value.rankNameTextID = num5;
					goto IL_014c;
				case 7:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_014c;
				case 4:
					if (value != null)
					{
						goto IL_0650;
					}
					goto IL_0b66;
				case 64:
					if ((1) <= b)
					{
						num = 34;
						break;
					}
					goto IL_0512;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 24;
						break;
					}
					num4 = ((!MemoryPackSerializer.release) ? 9 : 9);
					num = 30;
					break;
				case 10:
					if (6 <= b)
					{
						num = 60;
						break;
					}
					goto IL_04b5;
				case 47:
					value.CellsData = cellsData;
					goto IL_018a;
				case 66:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_07de;
				case 15:
					value = new TeamExtraBuildData();
					num = (MemoryPackSerializer.release ? 13 : 64);
					break;
				case 13:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 55;
						break;
					}
					goto IL_03d6;
				case 35:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_05da;
				case 32:
					if (9 <= b)
					{
						num = 20;
						break;
					}
					return;
				case 40:
					value.fans = num2;
					goto IL_0902;
				case 24:
					value = null;
					return;
				case 28:
					value.teamIcon = text2;
					goto IL_0409;
				case 58:
					if (8 <= b)
					{
						num = 5;
						break;
					}
					goto IL_03ee;
				case 44:
					num = ((b <= b2) ? 8 : 43);
					break;
				case 62:
					if (9 <= b)
					{
						num = 6;
						break;
					}
					return;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref cellsData);
					if (b != 8)
					{
						num = 56;
						break;
					}
					goto IL_0466;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Cultivation.EMemoryCardGradeType>(out eMemoryCardGradeType);
					if (b != 6)
					{
						num = 41;
						break;
					}
					goto IL_0466;
				case 36:
					value.data = dictionary;
					value.fans = num2;
					value.teamName = text;
					value.teamIcon = text2;
					value.rankNameTextID = num5;
					value.rankLevel = eMemoryCardGradeType;
					value.score = num3;
					value.CellsData = cellsData;
					value.ExtraFeatures = extraFeatures;
					return;
				case 29:
					if (8 <= b)
					{
						num = 47;
						break;
					}
					goto IL_018a;
				case 57:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 31;
						break;
					}
					goto IL_0466;
				case 34:
					value.data = dictionary;
					goto IL_0512;
				case 9:
					value.teamIcon = text2;
					goto IL_0a5c;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num5);
					if (b != 5)
					{
						num = 59;
						break;
					}
					goto IL_0466;
				case 30:
					b2 = (byte)num4;
					num = ((b == b2) ? 67 : 44);
					break;
				case 2:
					if (5 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0a21;
				case 53:
					dictionary = value.data;
					num2 = value.fans;
					text = value.teamName;
					text2 = value.teamIcon;
					num5 = value.rankNameTextID;
					eMemoryCardGradeType = value.rankLevel;
					num3 = value.score;
					cellsData = value.CellsData;
					extraFeatures = value.ExtraFeatures;
					goto IL_09c7;
				case 20:
					value.ExtraFeatures = extraFeatures;
					return;
				case 48:
					dictionary = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<int, VGame.Battle.Model.CharacterExtraBuildData>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, cfg.Cultivation.EMemoryCardGradeType, int>(out num5, out eMemoryCardGradeType, out num3);
					cellsData = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<Vector2_Int, VGame.Battle.Model.CellBuff>>();
					extraFeatures = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					goto IL_0b66;
				case 1:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0902;
				case 54:
					dictionary = null;
					num2 = 0;
					text = null;
					text2 = null;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					eMemoryCardGradeType = (cfg.Cultivation.EMemoryCardGradeType)(0);
					num3 = 0;
					cellsData = null;
					extraFeatures = null;
					goto IL_09c7;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref extraFeatures);
					_ = 9;
					goto IL_0466;
				case 18:
					if (6 <= b)
					{
						num = 11;
						break;
					}
					goto IL_01bf;
				case 49:
					value.rankNameTextID = num5;
					goto IL_0a21;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref dictionary);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 19;
						break;
					}
					goto IL_0466;
				case 67:
					num = ((value != null) ? 16 : 48);
					break;
				case 26:
					value.teamName = text;
					goto IL_07de;
				case 63:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					goto IL_096b;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 2)
					{
						num = 38;
						break;
					}
					goto IL_0466;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref cellsData);
					if (b != 8)
					{
						num = 23;
						break;
					}
					goto IL_0466;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Cultivation.EMemoryCardGradeType>(out eMemoryCardGradeType);
					if (b != 6)
					{
						num = 12;
						break;
					}
					goto IL_0466;
				case 46:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 42;
						break;
					}
					goto IL_0466;
				case 3:
					if (4 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0a5c;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
						num = 39;
						break;
					}
					goto IL_0466;
				case 42:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 37;
						break;
					}
					goto IL_0466;
				case 43:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TeamExtraBuildData)), ((b2)), ((b)));
					return;
				case 33:
					if (7 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0563;
				case 55:
					value.data = dictionary;
					goto IL_03d6;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref dictionary);
					if (b != (1))
					{
						num = 17;
						break;
					}
					goto IL_0466;
				case 21:
					value.teamName = text;
					goto IL_05da;
				case 14:
					{
						value.fans = num2;
						goto IL_070f;
					}
					IL_07de:
					num = 50;
					break;
					IL_018a:
					num = 62;
					break;
					IL_070f:
					num = 66;
					break;
					IL_03ee:
					num = 32;
					break;
					IL_01bf:
					num = 33;
					break;
					IL_0512:
					num = 0;
					break;
					IL_09c7:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 25 : 22);
						break;
					}
					goto IL_0466;
					IL_0b66:
					num = 15;
					break;
					IL_096b:
					num = 29;
					break;
					IL_0a21:
					num = 18;
					break;
					IL_014c:
					num = 10;
					break;
					IL_0a5c:
					num = 2;
					break;
					IL_0650:
					num = 36;
					break;
					IL_0466:
					num = 4;
					break;
					IL_0409:
					num = 7;
					break;
					IL_0902:
					num = 35;
					break;
					IL_04b5:
					num = 63;
					break;
					IL_05da:
					num = 3;
					break;
					IL_03d6:
					num = 1;
					break;
					IL_0563:
					num = 58;
					break;
				}
			}
		}
	}
}
