namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("巅峰备战模式", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Condition")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("009038", "eed9a7")]
	public class GuidePvpModeCondNode : GuideBoolCondNodeBase, IMemoryPackable<GuidePvpModeCondNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuidePvpModeCondNodeFormatter : MemoryPackFormatter<GuidePvpModeCondNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuidePvpModeCondNode value)
			{
				GuidePvpModeCondNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuidePvpModeCondNode value)
			{
				GuidePvpModeCondNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("PVP模式", 0)]
		[fsSerializeAs("RequiredMode")]
		[MemoryPackOrder(1)]
		public EPVPGameMode RequiredMode;

		[Game.Base.UniScript.CanvasCore.Design.Name("需要房主", 0)]
		[fsSerializeAs("RequireOwner")]
		[MemoryPackOrder(2)]
		public bool RequireOwner;

		static GuidePvpModeCondNode()
		{
			GuidePvpModeCondNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuidePvpModeCondNode[]>)(new ArrayFormatter<GuidePvpModeCondNode>()));
					goto IL_0036;
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<EPVPGameMode>())
					{
						num = 7;
						continue;
					}
					return;
				case 7:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<EPVPGameMode>)(new UnmanagedFormatter<EPVPGameMode>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<GuidePvpModeCondNode>())
					{
						num = 6;
						continue;
					}
					goto IL_003e;
				case 6:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuidePvpModeCondNode>)(new GuidePvpModeCondNodeFormatter()));
					goto IL_003e;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					break;
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<GuidePvpModeCondNode[]>())
						{
							num = 3;
							continue;
						}
						goto IL_0036;
					}
					IL_0036:
					num = 0;
					continue;
					IL_003e:
					num = 4;
					continue;
				}
				num = 1;
			}
		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuidePvpModeCondNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.RequiredMode, in value.RequireOwner, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuidePvpModeCondNode? value)
		{
			int num = 57;
			byte b = default;
			EPVPGameMode requiredMode = default;
			byte b2 = default;
			bool requireOwner = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 67:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 30;
						break;
					}
					goto IL_0aa8;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EPVPGameMode>(out *(EPVPGameMode*)((UIntPtr)(&requiredMode)));
					if (b != 7)
					{
						num = 23;
						break;
					}
					goto IL_0aa8;
				case 54:
					if (8 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0421;
				case 66:
					value = null;
					return;
				case 40:
					num = ((b > b2) ? 7 : 53);
					break;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&requireOwner)));
					if (b != 8)
					{
						num = 14;
						break;
					}
					goto IL_0aa8;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 62;
						break;
					}
					goto IL_0aa8;
				case 15:
					value._inputPortValues = inputPortValues;
					goto IL_0743;
				case 41:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 67;
						break;
					}
					goto IL_0aa8;
				case 49:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_03ca;
				case 34:
					value.RequireOwner = requireOwner;
					goto IL_044e;
				case 64:
					if (7 <= b)
					{
						num = 2;
						break;
					}
					goto IL_08cb;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&requireOwner)));
					if (b != 8)
					{
						num = 63;
						break;
					}
					goto IL_0aa8;
				case 39:
					b2 = (byte)num3;
					num = ((b == b2) ? 16 : 40);
					break;
				case 3:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 1;
						break;
					}
					goto IL_0aa8;
				case 12:
					if (8 <= b)
					{
						num = 34;
						break;
					}
					goto IL_044e;
				case 24:
					value.RequiredMode = requiredMode;
					goto IL_04b0;
				case 17:
					value._name = text;
					goto IL_0324;
				case 28:
					value.nodeIndex = num2;
					return;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EPVPGameMode>(out *(EPVPGameMode*)((UIntPtr)(&requiredMode)));
					if (b != 7)
					{
						num = 13;
						break;
					}
					goto IL_0aa8;
				case 42:
					if (9 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 18:
					if (6 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0743;
				case 52:
					if (5 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0849;
				case 38:
					if (7 <= b)
					{
						num = 24;
						break;
					}
					goto IL_04b0;
				case 37:
					if (5 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0af3;
				case 65:
					if (4 <= b)
					{
						num = 60;
						break;
					}
					goto IL_05e6;
				case 25:
					value._ID = iD;
					goto IL_0849;
				case 16:
					num = ((value != null) ? 21 : 19);
					break;
				case 7:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuidePvpModeCondNode)), ((b2)), ((b)));
					return;
				case 44:
					value._UID = uID;
					goto IL_03ca;
				case 2:
					value.RequiredMode = requiredMode;
					goto IL_08cb;
				case 43:
					value._grouptag = grouptag;
					goto IL_050a;
				case 10:
					if (6 <= b)
					{
						num = 55;
						break;
					}
					goto IL_05a6;
				case 60:
					value._tag = text2;
					goto IL_05e6;
				case 20:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0ab4;
				case 45:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 59;
						break;
					}
					goto IL_0aa8;
				case 31:
					value = new GuidePvpModeCondNode();
					num = ((!MemoryPackSerializer.release) ? 49 : 56);
					break;
				case 32:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 6;
						break;
					}
					goto IL_0aa8;
				case 6:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_0aa8;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EPVPGameMode, bool, int>(out *(EPVPGameMode*)((UIntPtr)(&requiredMode)), out *(bool*)((UIntPtr)(&requireOwner)), out *(int*)((UIntPtr)(&num2)));
					goto IL_05b2;
				case 58:
					value._grouptag = grouptag;
					goto IL_0b6e;
				case 5:
					if (3 <= b)
					{
						num = 43;
						break;
					}
					goto IL_050a;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
					}
					goto IL_0aa8;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 35;
						break;
					}
					goto IL_0aa8;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 9;
					goto IL_0aa8;
				case 8:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.RequiredMode = requiredMode;
					value.RequireOwner = requireOwner;
					value.nodeIndex = num2;
					return;
				case 0:
					value._UID = uID;
					goto IL_020c;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 9 : 9);
						num = 39;
					}
					else
					{
						num = 66;
					}
					break;
				case 51:
					if (value == null)
					{
						goto IL_05b2;
					}
					goto IL_0a9c;
				case 22:
					value._name = text;
					goto IL_0ab4;
				case 1:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 47;
						break;
					}
					goto IL_0aa8;
				case 56:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 0;
						break;
					}
					goto IL_020c;
				case 4:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					requiredMode = (EPVPGameMode)(0);
					requireOwner = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 0;
					goto IL_0a47;
				case 50:
					value._ID = iD;
					goto IL_0af3;
				case 55:
					value._inputPortValues = inputPortValues;
					goto IL_05a6;
				case 21:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					requiredMode = value.RequiredMode;
					requireOwner = value.RequireOwner;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EPVPGameMode>(out *(EPVPGameMode*)((UIntPtr)(&requiredMode)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&requireOwner)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0a9c;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 9;
						break;
					}
					goto IL_0aa8;
				case 53:
					num = ((value != null) ? 11 : 4);
					break;
				case 46:
					value._tag = text2;
					goto IL_0678;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 33;
						break;
					}
					goto IL_0aa8;
				case 26:
					if (9 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 36:
					if (3 <= b)
					{
						num = 58;
						break;
					}
					goto IL_0b6e;
				case 48:
					value.nodeIndex = num2;
					return;
				case 27:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 46;
						break;
					}
					goto IL_0678;
				case 61:
					value.RequireOwner = requireOwner;
					goto IL_0421;
				case 59:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_0aa8;
				case 29:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0324;
				case 11:
					{
						uID = value._UID;
						text = value._name;
						grouptag = value._grouptag;
						text2 = value._tag;
						iD = value._ID;
						inputPortValues = value._inputPortValues;
						requiredMode = value.RequiredMode;
						requireOwner = value.RequireOwner;
						num2 = value.nodeIndex;
						goto IL_0a47;
					}
					IL_0849:
					num = 18;
					break;
					IL_0678:
					num = 37;
					break;
					IL_0743:
					num = 64;
					break;
					IL_0a47:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 32 : 45);
						break;
					}
					goto IL_0aa8;
					IL_0324:
					num = 36;
					break;
					IL_0a9c:
					num = 8;
					break;
					IL_04b0:
					num = 54;
					break;
					IL_020c:
					num = 20;
					break;
					IL_0421:
					num = 42;
					break;
					IL_0b6e:
					num = 27;
					break;
					IL_05b2:
					num = 31;
					break;
					IL_0aa8:
					num = 51;
					break;
					IL_08cb:
					num = 12;
					break;
					IL_0ab4:
					num = 5;
					break;
					IL_05a6:
					num = 38;
					break;
					IL_050a:
					num = 65;
					break;
					IL_044e:
					num = 26;
					break;
					IL_05e6:
					num = 52;
					break;
					IL_03ca:
					num = 29;
					break;
					IL_0af3:
					num = 10;
					break;
				}
			}
		}
	}
}
