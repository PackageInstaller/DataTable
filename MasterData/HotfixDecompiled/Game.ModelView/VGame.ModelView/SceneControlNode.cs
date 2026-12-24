namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("处理场景资源", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class SceneControlNode : TriggerNode, IMemoryPackable<SceneControlNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class SceneControlNodeFormatter : MemoryPackFormatter<SceneControlNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SceneControlNode value)
			{
				SceneControlNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SceneControlNode value)
			{
				SceneControlNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<GameObject> sceneObjIn;

		static SceneControlNode()
		{
			SceneControlNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_996_default;
			__obf_state_996_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SceneControlNode[]>)(new ArrayFormatter<SceneControlNode>()));
				goto IL_0074;
			__obf_state_996_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_996_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_996_4;
				}
				return;
			__obf_state_996_2:
				if (!MemoryPackFormatterProvider.IsRegistered<SceneControlNode[]>())
				{
					goto __obf_state_996_3;
				}
				goto IL_0074;
			__obf_state_996_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SceneControlNode>())
				{
					goto __obf_state_996_1;
				}
				goto IL_0026;
			__obf_state_996_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SceneControlNode>)(new SceneControlNodeFormatter()));
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_996_2;
			IL_0074:
				goto __obf_state_996_5;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SceneControlNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SceneControlNode? value)
		{
			int num = 5;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int num3 = default;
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
				case 2:
					value = null;
					return;
				case 22:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 27;
						break;
					}
					goto IL_03aa;
				case 33:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_03b6;
				case 49:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 25;
						break;
					}
					goto IL_0696;
				case 53:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 50;
						break;
					}
					goto IL_03aa;
				case 26:
					value._grouptag = grouptag;
					goto IL_0841;
				case 55:
					value._inputPortValues = inputPortValues;
					goto IL_06ba;
				case 3:
					if (2 <= b)
					{
						num = 44;
						break;
					}
					goto IL_06d2;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 41;
						break;
					}
					goto IL_03aa;
				case 30:
					b2 = (byte)num3;
					num = ((b != b2) ? 17 : 24);
					break;
				case 6:
					if (6 <= b)
					{
						num = 12;
						break;
					}
					goto IL_067a;
				case 9:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04ab;
				case 34:
					if (7 <= b)
					{
						num = 42;
						break;
					}
					return;
				case 15:
					value = new SceneControlNode();
					num = (MemoryPackSerializer.release ? 52 : 33);
					break;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 51;
						break;
					}
					goto IL_03aa;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 28;
						break;
					}
					goto IL_03aa;
				case 19:
					if (value == null)
					{
						goto IL_084d;
					}
					goto IL_08ee;
				case 32:
					value.nodeIndex = num2;
					return;
				case 42:
					value.nodeIndex = num2;
					return;
				case 39:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 50:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_03aa;
				case 45:
					value._tag = text;
					goto IL_055e;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 2;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 30;
					break;
				case 1:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_03aa;
				case 12:
					value._inputPortValues = inputPortValues;
					goto IL_067a;
				case 24:
					num = ((value != null) ? 18 : 23);
					break;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_03aa;
				case 17:
					num = ((b > b2) ? 8 : 10);
					break;
				case 44:
					value._name = text2;
					goto IL_06d2;
				case 29:
					value._ID = iD;
					goto IL_0103;
				case 54:
					value._UID = uID;
					goto IL_019f;
				case 7:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_04ab;
				case 43:
					value._name = text2;
					goto IL_0135;
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_03aa;
				case 0:
					value._UID = uID;
					goto IL_03b6;
				case 20:
					if (5 <= b)
					{
						num = 4;
						break;
					}
					goto IL_06ae;
				case 23:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_084d;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_03aa;
				case 11:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 46;
						break;
					}
					goto IL_03aa;
				case 14:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 45;
						break;
					}
					goto IL_055e;
				case 38:
					if (6 <= b)
					{
						num = 55;
						break;
					}
					goto IL_06ba;
				case 47:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0103;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 37;
						break;
					}
					goto IL_03aa;
				case 21:
					value._grouptag = grouptag;
					goto IL_01fb;
				case 4:
					value._ID = iD;
					goto IL_06ae;
				case 52:
					if ((1) <= b)
					{
						num = 54;
						break;
					}
					goto IL_019f;
				case 18:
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
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_08ee;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SceneControlNode)), ((b2)), ((b)));
					return;
				case 27:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 40;
						break;
					}
					goto IL_03aa;
				case 10:
					num = ((value != null) ? 7 : 9);
					break;
				case 40:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 48;
						break;
					}
					goto IL_03aa;
				case 31:
					if (2 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0135;
				case 16:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_01fb;
				case 13:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 25:
					value._tag = text;
					goto IL_0696;
				case 35:
					{
						if (3 <= b)
						{
							num = 26;
							break;
						}
						goto IL_0841;
					}
					IL_08ee:
					num = 13;
					break;
					IL_084d:
					num = 15;
					break;
					IL_06d2:
					num = 35;
					break;
					IL_01fb:
					num = 14;
					break;
					IL_06ba:
					num = 39;
					break;
					IL_0841:
					num = 49;
					break;
					IL_04ab:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 36 : 53);
						break;
					}
					goto IL_03aa;
					IL_06ae:
					num = 6;
					break;
					IL_0135:
					num = 16;
					break;
					IL_019f:
					num = 31;
					break;
					IL_0103:
					num = 38;
					break;
					IL_067a:
					num = 34;
					break;
					IL_0696:
					num = 20;
					break;
					IL_03aa:
					num = 19;
					break;
					IL_055e:
					num = 47;
					break;
					IL_03b6:
					num = 3;
					break;
				}
			}
		}
	}
}
