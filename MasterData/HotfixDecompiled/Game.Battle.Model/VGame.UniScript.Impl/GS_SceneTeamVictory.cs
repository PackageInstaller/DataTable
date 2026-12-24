namespace VGame.UniScript.Impl
{
	[Name("队伍胜利", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/场景特性")]
	[Game.Base.UniScript.CanvasCore.Design.Description("宣告Winner队伍胜利：派发胜利事件；若passiveSkillId非0，则给胜利队伍挂上指定的被动技能（用于赛点特性）。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SceneTeamVictory : AGlobalScriptBase, IMemoryPackable<GS_SceneTeamVictory>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_SceneTeamVictoryFormatter : MemoryPackFormatter<GS_SceneTeamVictory>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SceneTeamVictory value)
			{
				GS_SceneTeamVictory.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SceneTeamVictory value)
			{
				GS_SceneTeamVictory.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<IUniAgent> winner;

		[NonSerialized]
		public ValueInput<int> passiveSkillId;

		[NonSerialized]
		public ValueInput<int> skillLevel;

		[NonSerialized]
		public FlowOutput output;

		static GS_SceneTeamVictory()
		{
			GS_SceneTeamVictory.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2147_default;
			__obf_state_2147_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SceneTeamVictory>)(new GS_SceneTeamVictoryFormatter()));
				goto IL_00ae;
			__obf_state_2147_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SceneTeamVictory[]>())
				{
					goto __obf_state_2147_3;
				}
				goto IL_006c;
			__obf_state_2147_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2147_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2147_2;
				}
				return;
			__obf_state_2147_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SceneTeamVictory[]>)(new ArrayFormatter<GS_SceneTeamVictory>()));
				goto IL_006c;
			__obf_state_2147_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_SceneTeamVictory>())
					{
						goto __obf_state_2147_1;
					}
					goto IL_00ae;
				}
			IL_006c:
				goto __obf_state_2147_4;
			IL_00ae:
				goto __obf_state_2147_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SceneTeamVictory? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SceneTeamVictory? value)
		{
			int num = 12;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_02d8;
				case 52:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_02d8;
				case 31:
					b2 = (byte)num3;
					num = ((b == b2) ? 20 : 19);
					break;
				case 13:
					if (5 <= b)
					{
						num = 4;
						break;
					}
					goto IL_084c;
				case 45:
					if (value == null)
					{
						goto IL_064f;
					}
					goto IL_0715;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 51;
						break;
					}
					goto IL_02d8;
				case 46:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 33;
						break;
					}
					goto IL_0338;
				case 17:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 3;
						break;
					}
					goto IL_02d8;
				case 9:
					value._ID = iD;
					goto IL_069a;
				case 28:
					value._name = text;
					goto IL_07c3;
				case 36:
					value = null;
					return;
				case 27:
					value._inputPortValues = inputPortValues;
					goto IL_017f;
				case 49:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 23:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0517;
				case 43:
					value._inputPortValues = inputPortValues;
					goto IL_06f1;
				case 48:
					if (5 <= b)
					{
						num = 9;
						break;
					}
					goto IL_069a;
				case 40:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 24;
						break;
					}
					goto IL_02d8;
				case 16:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_06c2;
				case 20:
					num = ((value != null) ? 35 : 44);
					break;
				case 44:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_064f;
				case 8:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 33:
					value._tag = text2;
					goto IL_0338;
				case 32:
					if (7 <= b)
					{
						num = 34;
						break;
					}
					return;
				case 15:
					if (4 <= b)
					{
						num = 29;
						break;
					}
					goto IL_03c9;
				case 34:
					value.nodeIndex = num2;
					return;
				case 21:
					if (6 <= b)
					{
						num = 43;
						break;
					}
					goto IL_06f1;
				case 53:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_042a;
				case 42:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SceneTeamVictory)), ((b2)), ((b)));
					return;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 38;
						break;
					}
					goto IL_02d8;
				case 35:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0715;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 31;
					}
					else
					{
						num = 36;
					}
					break;
				case 41:
					num = ((value == null) ? 23 : 6);
					break;
				case 11:
					value._name = text;
					goto IL_06c2;
				case 2:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 40;
						break;
					}
					goto IL_02d8;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 26;
						break;
					}
					goto IL_02d8;
				case 10:
					if (2 <= b)
					{
						num = 28;
						break;
					}
					goto IL_07c3;
				case 14:
					if ((1) <= b)
					{
						num = 39;
						break;
					}
					goto IL_0173;
				case 47:
					value._grouptag = grouptag;
					goto IL_0412;
				case 25:
					if (6 <= b)
					{
						num = 27;
						break;
					}
					goto IL_017f;
				case 30:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_02d8;
				case 19:
					num = ((b <= b2) ? 41 : 42);
					break;
				case 54:
					value._grouptag = grouptag;
					goto IL_010f;
				case 18:
					if (3 <= b)
					{
						num = 54;
						break;
					}
					goto IL_010f;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_02d8;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_02d8;
				case 6:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0517;
				case 5:
					value._UID = uID;
					goto IL_042a;
				case 39:
					value._UID = uID;
					goto IL_0173;
				case 29:
					value._tag = text2;
					goto IL_03c9;
				case 1:
					value.nodeIndex = num2;
					return;
				case 50:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 52;
						break;
					}
					goto IL_02d8;
				case 4:
					value._ID = iD;
					goto IL_084c;
				case 55:
					if (3 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0412;
				case 7:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 0;
						break;
					}
					goto IL_02d8;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 22;
						break;
					}
					goto IL_02d8;
				case 37:
					{
						value = new GS_SceneTeamVictory();
						num = (MemoryPackSerializer.release ? 14 : 53);
						break;
					}
					IL_06c2:
					num = 55;
					break;
					IL_0715:
					num = 8;
					break;
					IL_010f:
					num = 46;
					break;
					IL_06f1:
					num = 32;
					break;
					IL_0517:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 7 : 50);
						break;
					}
					goto IL_02d8;
					IL_0412:
					num = 15;
					break;
					IL_064f:
					num = 37;
					break;
					IL_0173:
					num = 10;
					break;
					IL_084c:
					num = 21;
					break;
					IL_017f:
					num = 49;
					break;
					IL_07c3:
					num = 18;
					break;
					IL_069a:
					num = 25;
					break;
					IL_042a:
					num = 16;
					break;
					IL_03c9:
					num = 13;
					break;
					IL_02d8:
					num = 45;
					break;
					IL_0338:
					num = 48;
					break;
				}
			}
		}
	}
}
