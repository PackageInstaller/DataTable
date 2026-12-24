namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("判断今日参赛条件是否满足", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/ServersCmd")]
	[Color("FFE4C4", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class CheckBattleConditionNode : TriggerNode, IMemoryPackable<CheckBattleConditionNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CheckBattleConditionNodeFormatter : MemoryPackFormatter<CheckBattleConditionNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckBattleConditionNode value)
			{
				CheckBattleConditionNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CheckBattleConditionNode value)
			{
				CheckBattleConditionNode.Deserialize(ref reader, ref value);
			}
		}

		static CheckBattleConditionNode()
		{
			CheckBattleConditionNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				case 4:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 2;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<CheckBattleConditionNode>())
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckBattleConditionNode>)(new CheckBattleConditionNodeFormatter()));
					break;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckBattleConditionNode[]>)(new ArrayFormatter<CheckBattleConditionNode>()));
					goto IL_0060;
				case 0:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<CheckBattleConditionNode[]>())
						{
							num = 1;
							continue;
						}
						goto IL_0060;
					}
					IL_0060:
					num = 4;
					continue;
				}
				num = 0;
			}
		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckBattleConditionNode? value) where TBufferWriter : class, IBufferWriter<byte>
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

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckBattleConditionNode? value)
		{
			int num = 50;
			int num3 = default;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 30:
					value.nodeIndex = num3;
					return;
				case 20:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_05dc;
				case 22:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_03ba;
				case 34:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0505;
				case 0:
					if (4 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0872;
				case 27:
					value = new CheckBattleConditionNode();
					num = ((!MemoryPackSerializer.release) ? 25 : 53);
					break;
				case 54:
					if (3 <= b)
					{
						num = 38;
						break;
					}
					goto IL_084c;
				case 10:
					if (7 <= b)
					{
						num = 33;
						break;
					}
					return;
				case 28:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_0358;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 42;
						break;
					}
					goto IL_0358;
				case 36:
					value._inputPortValues = inputPortValues;
					goto IL_03a1;
				case 1:
					num = ((value != null) ? 13 : 34);
					break;
				case 15:
					b2 = (byte)num2;
					num = ((b != b2) ? 9 : 1);
					break;
				case 23:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0456;
				case 24:
					value._tag = text;
					goto IL_03c2;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 7;
					goto IL_0358;
				case 16:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num3 = 0;
					goto IL_03ba;
				case 37:
					value._UID = uID;
					goto IL_044a;
				case 19:
					if (4 <= b)
					{
						num = 24;
						break;
					}
					goto IL_03c2;
				case 41:
					if (5 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0551;
				case 11:
					if (5 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0569;
				case 38:
					value._grouptag = grouptag;
					goto IL_084c;
				case 13:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0638;
				case 2:
					num = ((value != null) ? 22 : 16);
					break;
				case 6:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 21;
						break;
					}
					goto IL_0358;
				case 55:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_0358;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 3;
						break;
					}
					goto IL_0358;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_0358;
				case 35:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_03a1;
				case 21:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 48;
						break;
					}
					goto IL_0358;
				case 14:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 18;
						break;
					}
					goto IL_0358;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 12;
						break;
					}
					goto IL_0358;
				case 40:
					if (2 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0250;
				case 44:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CheckBattleConditionNode)), ((b2)), ((b)));
					return;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 7)
					{
					}
					goto IL_0358;
				case 52:
					value._name = text2;
					goto IL_0250;
				case 53:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_0928;
				case 45:
					if (7 <= b)
					{
						num = 30;
						break;
					}
					return;
				case 25:
					if ((1) <= b)
					{
						num = 37;
						break;
					}
					goto IL_044a;
				case 46:
					value._tag = text;
					goto IL_0872;
				case 49:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_05e8;
				case 33:
					value.nodeIndex = num3;
					return;
				case 7:
					value._UID = uID;
					goto IL_0928;
				case 18:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 51;
						break;
					}
					goto IL_0358;
				case 47:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_0358;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 31;
						break;
					}
					goto IL_0358;
				case 5:
					value = null;
					return;
				case 43:
					if (value == null)
					{
						goto IL_0505;
					}
					goto IL_0638;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_05e8;
				case 4:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 9:
					num = ((b <= b2) ? 2 : 44);
					break;
				case 39:
					value._ID = iD;
					goto IL_0551;
				case 32:
					value._name = text2;
					goto IL_05dc;
				case 29:
					value._grouptag = grouptag;
					goto IL_0456;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 5;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 7 : 7);
					num = 15;
					break;
				case 26:
					{
						value._ID = iD;
						goto IL_0569;
					}
					IL_044a:
					num = 20;
					break;
					IL_03c2:
					num = 41;
					break;
					IL_05dc:
					num = 23;
					break;
					IL_0456:
					num = 19;
					break;
					IL_05e8:
					num = 45;
					break;
					IL_0358:
					num = 43;
					break;
					IL_0872:
					num = 11;
					break;
					IL_0928:
					num = 40;
					break;
					IL_0250:
					num = 54;
					break;
					IL_03a1:
					num = 10;
					break;
					IL_0505:
					num = 27;
					break;
					IL_03ba:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 47 : 55);
						break;
					}
					goto IL_0358;
					IL_0638:
					num = 4;
					break;
					IL_084c:
					num = 0;
					break;
					IL_0569:
					num = 49;
					break;
					IL_0551:
					num = 35;
					break;
				}
			}
		}
	}
}
