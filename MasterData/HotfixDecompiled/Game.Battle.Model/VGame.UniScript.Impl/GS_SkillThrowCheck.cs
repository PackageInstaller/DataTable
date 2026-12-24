namespace VGame.UniScript.Impl
{
	[Name("投技检测", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[Game.Base.UniScript.CanvasCore.Design.Description("判断目标是否可被投技(硬编码：ConfigId=90009001的角色不可被投)。checkEnemy=true检测敌方主战，false检测己方主战。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SkillThrowCheck : AGlobalScriptBase, IMemoryPackable<GS_SkillThrowCheck>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_SkillThrowCheckFormatter : MemoryPackFormatter<GS_SkillThrowCheck>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SkillThrowCheck value)
			{
				GS_SkillThrowCheck.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SkillThrowCheck value)
			{
				GS_SkillThrowCheck.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<bool> checkEnemy;

		[NonSerialized]
		public FlowOutput outCanThrow;

		[NonSerialized]
		public FlowOutput outCannotThrow;

		static GS_SkillThrowCheck()
		{
			GS_SkillThrowCheck.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2166_default;
			__obf_state_2166_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SkillThrowCheck[]>())
				{
					goto __obf_state_2166_2;
				}
				goto IL_0034;
			__obf_state_2166_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2166_1;
				}
				return;
			__obf_state_2166_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2166_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SkillThrowCheck>)(new GS_SkillThrowCheckFormatter()));
				goto IL_003c;
			__obf_state_2166_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SkillThrowCheck[]>)(new ArrayFormatter<GS_SkillThrowCheck>()));
				goto IL_0034;
			__obf_state_2166_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_SkillThrowCheck>())
					{
						goto __obf_state_2166_3;
					}
					goto IL_003c;
				}
			IL_003c:
				goto __obf_state_2166_4;
			IL_0034:
				goto __obf_state_2166_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SkillThrowCheck? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SkillThrowCheck? value)
		{
			int num = 51;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 37:
					value._name = text;
					goto IL_0321;
				case 18:
					if (2 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0321;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 36;
						break;
					}
					goto IL_07af;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_07af;
				case 9:
					if (value != null)
					{
						goto IL_0137;
					}
					goto IL_04d6;
				case 1:
					value._ID = iD;
					goto IL_07bb;
				case 34:
					value.nodeIndex = num2;
					return;
				case 44:
					b2 = (byte)num3;
					num = ((b == b2) ? 52 : 16);
					break;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_07af;
				case 13:
					value._name = text;
					goto IL_0772;
				case 25:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 10;
						break;
					}
					goto IL_0315;
				case 15:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_0184;
				case 52:
					num = ((value == null) ? 47 : 53);
					break;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_07af;
				case 7:
					value._inputPortValues = inputPortValues;
					goto IL_078a;
				case 32:
					value._inputPortValues = inputPortValues;
					goto IL_019e;
				case 14:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					goto IL_019e;
				case 22:
					value.nodeIndex = num2;
					return;
				case 33:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_07af;
				case 24:
					value = new GS_SkillThrowCheck();
					num = (MemoryPackSerializer.release ? 20 : 15);
					break;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_07af;
				case 47:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_04d6;
				case 28:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_07af;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 0;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 44;
					break;
				case 16:
					num = ((b > b2) ? 50 : 6);
					break;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_07af;
				case 26:
					value._tag = text2;
					goto IL_0435;
				case 0:
					value = null;
					return;
				case 20:
					if ((1) <= b)
					{
						num = 27;
						break;
					}
					goto IL_0464;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 40;
						break;
					}
					goto IL_07af;
				case 2:
					if (7 <= b)
					{
						num = 22;
						break;
					}
					return;
				case 38:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0772;
				case 39:
					if (4 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0435;
				case 50:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SkillThrowCheck)), ((b2)), ((b)));
					return;
				case 29:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_07af;
				case 8:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_033b;
				case 42:
					value._grouptag = grouptag;
					goto IL_049f;
				case 48:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 10:
					value._tag = text2;
					goto IL_0315;
				case 6:
					num = ((value == null) ? 4 : 8);
					break;
				case 3:
					value._UID = uID;
					goto IL_0184;
				case 31:
					if (7 <= b)
					{
						num = 34;
						break;
					}
					return;
				case 19:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_07bb;
				case 49:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 54;
						break;
					}
					goto IL_07af;
				case 23:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_07af;
				case 17:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 45;
						break;
					}
					goto IL_07af;
				case 43:
					if (6 <= b)
					{
						num = 7;
						break;
					}
					goto IL_078a;
				case 35:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_049f;
				case 21:
					value._grouptag = grouptag;
					goto IL_0571;
				case 5:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0571;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 12;
						break;
					}
					goto IL_07af;
				case 4:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_033b;
				case 53:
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
					goto IL_0137;
				case 46:
					if (5 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0766;
				case 27:
					value._UID = uID;
					goto IL_0464;
				case 55:
					{
						value._ID = iD;
						goto IL_0766;
					}
					IL_0766:
					num = 43;
					break;
					IL_07bb:
					num = 14;
					break;
					IL_0571:
					num = 25;
					break;
					IL_0137:
					num = 48;
					break;
					IL_019e:
					num = 2;
					break;
					IL_078a:
					num = 31;
					break;
					IL_049f:
					num = 39;
					break;
					IL_033b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 33 : 11);
						break;
					}
					goto IL_07af;
					IL_04d6:
					num = 24;
					break;
					IL_0321:
					num = 5;
					break;
					IL_0184:
					num = 38;
					break;
					IL_0464:
					num = 18;
					break;
					IL_0435:
					num = 46;
					break;
					IL_0315:
					num = 19;
					break;
					IL_0772:
					num = 35;
					break;
					IL_07af:
					num = 9;
					break;
				}
			}
		}
	}
}
