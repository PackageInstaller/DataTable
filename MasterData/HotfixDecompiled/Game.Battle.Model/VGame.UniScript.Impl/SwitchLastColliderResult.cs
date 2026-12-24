namespace VGame.UniScript.Impl
{
	[Name("上次判定结果", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Switch Last Collider Result", "")]
	[GraphType(EGraphType.Skill)]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchLastColliderResult : FlowControlNode, IMemoryPackable<SwitchLastColliderResult>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchLastColliderResultFormatter : MemoryPackFormatter<SwitchLastColliderResult>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchLastColliderResult value)
			{
				SwitchLastColliderResult.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchLastColliderResult value)
			{
				SwitchLastColliderResult.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("t")]
		[MemoryPackOrder(0)]
		[Name("类型", 0)]
		public EColliderCheckType type;

		static SwitchLastColliderResult()
		{
			SwitchLastColliderResult.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2197_default;
			__obf_state_2197_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0071;
			__obf_state_2197_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2197_5;
				}
				goto IL_0071;
			__obf_state_2197_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EColliderCheckType>)(new UnmanagedFormatter<EColliderCheckType>()));
				return;
			__obf_state_2197_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchLastColliderResult[]>)(new ArrayFormatter<SwitchLastColliderResult>()));
				goto IL_002e;
			__obf_state_2197_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchLastColliderResult>())
				{
					goto __obf_state_2197_2;
				}
				goto IL_00c4;
			__obf_state_2197_7:
				if (!MemoryPackFormatterProvider.IsRegistered<EColliderCheckType>())
				{
					goto __obf_state_2197_1;
				}
				return;
			__obf_state_2197_3:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchLastColliderResult[]>())
				{
					goto __obf_state_2197_4;
				}
				goto IL_002e;
			__obf_state_2197_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchLastColliderResult>)(new SwitchLastColliderResultFormatter()));
					goto IL_00c4;
				}
			IL_0071:
				goto __obf_state_2197_7;
			IL_00c4:
				goto __obf_state_2197_3;
			IL_002e:
				goto __obf_state_2197_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchLastColliderResult? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.type, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchLastColliderResult? value)
		{
			int num = 27;
			EColliderCheckType eColliderCheckType = default;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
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
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EColliderCheckType>(out eColliderCheckType);
					if (b != 7)
					{
						num = 58;
						break;
					}
					goto IL_010b;
				case 7:
					value._grouptag = grouptag;
					goto IL_03f2;
				case 14:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.type = eColliderCheckType;
					value.nodeIndex = num2;
					return;
				case 36:
					value.type = eColliderCheckType;
					goto IL_0226;
				case 34:
					value._ID = iD;
					goto IL_04e0;
				case 19:
					value._grouptag = grouptag;
					goto IL_0730;
				case 6:
					value.nodeIndex = num2;
					return;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 42;
						break;
					}
					goto IL_010b;
				case 5:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_010b;
				case 33:
					value._name = text;
					goto IL_040a;
				case 15:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 21;
						break;
					}
					goto IL_010b;
				case 56:
					if (3 <= b)
					{
						num = 7;
						break;
					}
					goto IL_03f2;
				case 45:
					value._UID = uID;
					goto IL_042c;
				case 39:
					value._tag = text2;
					goto IL_0291;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 47;
						break;
					}
					goto IL_010b;
				case 55:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchLastColliderResult)), ((b2)), ((b)));
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 23;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 30;
					break;
				case 30:
					b2 = (byte)num3;
					num = ((b != b2) ? 40 : 18);
					break;
				case 57:
					value._inputPortValues = inputPortValues;
					goto IL_0489;
				case 0:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 53;
						break;
					}
					goto IL_010b;
				case 25:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0a43;
				case 50:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 31;
						break;
					}
					goto IL_010b;
				case 28:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_010b;
				case 17:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					goto IL_04e0;
				case 43:
					if (4 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0254;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 32;
						break;
					}
					goto IL_010b;
				case 20:
					if (6 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0489;
				case 48:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EColliderCheckType, int>(out eColliderCheckType, out num2);
					goto IL_0355;
				case 18:
					num = ((value != null) ? 38 : 48);
					break;
				case 51:
					value._tag = text2;
					goto IL_0254;
				case 41:
					value = new SwitchLastColliderResult();
					num = (MemoryPackSerializer.release ? 35 : 25);
					break;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_010b;
				case 35:
					if ((1) <= b)
					{
						num = 45;
						break;
					}
					goto IL_042c;
				case 59:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_040a;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EColliderCheckType>(out eColliderCheckType);
					if (b != 7)
					{
						num = 22;
						break;
					}
					goto IL_010b;
				case 12:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eColliderCheckType = value.type;
					num2 = value.nodeIndex;
					goto IL_0564;
				case 44:
					if (8 <= b)
					{
						num = 37;
						break;
					}
					return;
				case 10:
					value._ID = iD;
					goto IL_091e;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 50;
						break;
					}
					goto IL_010b;
				case 3:
					if (3 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0730;
				case 4:
					if (7 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0226;
				case 60:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_01f1;
				case 8:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_010b;
				case 13:
					value._name = text;
					goto IL_01f1;
				case 24:
					value._inputPortValues = inputPortValues;
					goto IL_0192;
				case 49:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 39;
						break;
					}
					goto IL_0291;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 54;
						break;
					}
					goto IL_010b;
				case 37:
					value.nodeIndex = num2;
					return;
				case 52:
					if (8 <= b)
					{
						num = 6;
						break;
					}
					return;
				case 38:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eColliderCheckType = value.type;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EColliderCheckType>(out eColliderCheckType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_05e2;
				case 40:
					num = ((b <= b2) ? 29 : 55);
					break;
				case 2:
					if (value == null)
					{
						goto IL_0355;
					}
					goto IL_05e2;
				case 26:
					if (7 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0285;
				case 9:
					if (6 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0192;
				case 16:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_091e;
				case 46:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					eColliderCheckType = (EColliderCheckType)(0);
					num2 = 0;
					goto IL_0564;
				case 29:
					num = ((value != null) ? 12 : 46);
					break;
				case 23:
					value = null;
					return;
				case 31:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 15;
						break;
					}
					goto IL_010b;
				case 1:
					value._UID = uID;
					goto IL_0a43;
				case 61:
					value.type = eColliderCheckType;
					goto IL_0285;
				case 22:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
						if (b != 8)
						{
						}
						goto IL_010b;
					}
					IL_0a43:
					num = 60;
					break;
					IL_0285:
					num = 52;
					break;
					IL_010b:
					num = 2;
					break;
					IL_05e2:
					num = 14;
					break;
					IL_0489:
					num = 26;
					break;
					IL_0192:
					num = 4;
					break;
					IL_01f1:
					num = 56;
					break;
					IL_0730:
					num = 43;
					break;
					IL_091e:
					num = 20;
					break;
					IL_0226:
					num = 44;
					break;
					IL_0564:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 5 : 11);
						break;
					}
					goto IL_010b;
					IL_04e0:
					num = 9;
					break;
					IL_0291:
					num = 16;
					break;
					IL_042c:
					num = 59;
					break;
					IL_0355:
					num = 41;
					break;
					IL_03f2:
					num = 49;
					break;
					IL_0254:
					num = 17;
					break;
					IL_040a:
					num = 3;
					break;
				}
			}
		}
	}
}
