namespace VGame.UniScript.Impl
{
	[Name("禁止角色出场", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("给forbidTarget挂上禁止出场标记（幂等：多次封印仍为1，多次解封仍为0）；unlock=true时解除封印；uiViewType用于告知UI该封印的表现类型。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ForbidCharacterOnStage : AGlobalScriptBase, IMemoryPackable<GS_ForbidCharacterOnStage>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_ForbidCharacterOnStageFormatter : MemoryPackFormatter<GS_ForbidCharacterOnStage>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ForbidCharacterOnStage value)
			{
				GS_ForbidCharacterOnStage.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ForbidCharacterOnStage value)
			{
				GS_ForbidCharacterOnStage.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<Entity> forbidTarget;

		[NonSerialized]
		public ValueInput<bool> unlock;

		[NonSerialized]
		public ValueInput<EBuffUIViewType> uiViewType;

		[NonSerialized]
		public FlowOutput output;

		public Unit lastForbidTarget;

		static GS_ForbidCharacterOnStage()
		{
			GS_ForbidCharacterOnStage.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2098_default;
			__obf_state_2098_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ForbidCharacterOnStage[]>())
				{
					goto __obf_state_2098_0;
				}
				goto IL_0044;
			__obf_state_2098_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2098_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ForbidCharacterOnStage>())
				{
					goto __obf_state_2098_2;
				}
				goto IL_009a;
			__obf_state_2098_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2098_5;
				}
				return;
			__obf_state_2098_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ForbidCharacterOnStage[]>)(new ArrayFormatter<GS_ForbidCharacterOnStage>()));
				goto IL_0044;
			__obf_state_2098_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ForbidCharacterOnStage>)(new GS_ForbidCharacterOnStageFormatter()));
					goto IL_009a;
				}
			IL_0044:
				goto __obf_state_2098_4;
			IL_009a:
				goto __obf_state_2098_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ForbidCharacterOnStage? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ForbidCharacterOnStage? value)
		{
			int num = 17;
			byte b = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int iD = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 41:
					if (value != null)
					{
						goto IL_025a;
					}
					goto IL_05e2;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 28;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 35;
					break;
				case 44:
					if ((1) <= b)
					{
						num = 37;
						break;
					}
					goto IL_0699;
				case 19:
					value._grouptag = grouptag;
					goto IL_07d7;
				case 5:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_020d;
				case 38:
					value = new GS_ForbidCharacterOnStage();
					num = ((!MemoryPackSerializer.release) ? 14 : 44);
					break;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_020d;
				case 36:
					value._grouptag = grouptag;
					goto IL_0159;
				case 42:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 6:
					num = ((b > b2) ? 4 : 2);
					break;
				case 33:
					if (2 <= b)
					{
						num = 48;
						break;
					}
					goto IL_06b5;
				case 21:
					value._tag = text;
					goto IL_0889;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 39;
						break;
					}
					goto IL_020d;
				case 16:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 18:
					if (5 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0389;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 24;
						break;
					}
					goto IL_020d;
				case 12:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_083d;
				case 20:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 15;
						break;
					}
					goto IL_020d;
				case 52:
					if (4 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0889;
				case 3:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_05e2;
				case 49:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_020d;
				case 34:
					value._name = text2;
					goto IL_0310;
				case 26:
					num = ((value != null) ? 11 : 3);
					break;
				case 50:
					if (6 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0108;
				case 47:
					value._ID = iD;
					goto IL_01d1;
				case 35:
					b2 = (byte)num3;
					num = ((b != b2) ? 6 : 26);
					break;
				case 40:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 37:
					value._UID = uID;
					goto IL_0699;
				case 48:
					value._name = text2;
					goto IL_06b5;
				case 11:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_025a;
				case 22:
					value._inputPortValues = inputPortValues;
					goto IL_083d;
				case 43:
					if (3 <= b)
					{
						num = 19;
						break;
					}
					goto IL_07d7;
				case 25:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 54;
						break;
					}
					goto IL_08bb;
				case 32:
					value._ID = iD;
					goto IL_0389;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_020d;
				case 2:
					num = ((value != null) ? 27 : 9);
					break;
				case 29:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0310;
				case 1:
					value.nodeIndex = num2;
					return;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 55;
						break;
					}
					goto IL_020d;
				case 45:
					if (3 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0159;
				case 27:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_07f5;
				case 8:
					value._UID = uID;
					goto IL_0831;
				case 46:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_020d;
				case 31:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 23;
						break;
					}
					goto IL_020d;
				case 30:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 20;
						break;
					}
					goto IL_020d;
				case 51:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_01d1;
				case 7:
					value.nodeIndex = num2;
					return;
				case 28:
					value = null;
					return;
				case 9:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_07f5;
				case 10:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 49;
						break;
					}
					goto IL_020d;
				case 0:
					value._inputPortValues = inputPortValues;
					goto IL_0108;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ForbidCharacterOnStage)), ((b2)), ((b)));
					return;
				case 53:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_020d;
				case 54:
					value._tag = text;
					goto IL_08bb;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_020d;
				case 14:
					{
						if ((1) <= b)
						{
							num = 8;
							break;
						}
						goto IL_0831;
					}
					IL_083d:
					num = 16;
					break;
					IL_05e2:
					num = 38;
					break;
					IL_0389:
					num = 50;
					break;
					IL_0831:
					num = 33;
					break;
					IL_07f5:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 46 : 53);
						break;
					}
					goto IL_020d;
					IL_020d:
					num = 41;
					break;
					IL_0889:
					num = 18;
					break;
					IL_06b5:
					num = 43;
					break;
					IL_08bb:
					num = 51;
					break;
					IL_07d7:
					num = 52;
					break;
					IL_01d1:
					num = 12;
					break;
					IL_025a:
					num = 40;
					break;
					IL_0108:
					num = 42;
					break;
					IL_0159:
					num = 25;
					break;
					IL_0310:
					num = 45;
					break;
					IL_0699:
					num = 29;
					break;
				}
			}
		}
	}
}
