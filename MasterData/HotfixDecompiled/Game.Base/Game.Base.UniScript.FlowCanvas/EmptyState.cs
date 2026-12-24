namespace Game.Base.UniScript.FlowCanvas
{
	[Game.Base.UniScript.CanvasCore.Design.Description("This node has no functionality and you can use this for organization.\nIn comparison to an empty Action State, Transitions here are immediately evaluated in the same frame that this node is entered.", "")]
	[Color("6ebbff", "eed9a7")]
	[Name("Pass", 98)]
	[MemoryPackable(GenerateType.Object)]
	public class EmptyState : FSMState, IMemoryPackable<EmptyState>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class EmptyStateFormatter : MemoryPackFormatter<EmptyState>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref EmptyState value)
			{
				EmptyState.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref EmptyState value)
			{
				EmptyState.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(EmptyState?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override string name => ((Node)(this)).name.ToUpper();

		protected override void OnEnter()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((FSMState)(this)).Finish();
				((FSMState)(this)).CheckTransitions();
				return;
			}
			TraceRt.E0((499523398));
			goto IL_0021;
		}

		static EmptyState()
		{
			EmptyState.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<EmptyState[]>)(new ArrayFormatter<EmptyState>()));
					return;
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<EmptyState[]>())
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<EmptyState>)(new EmptyStateFormatter()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<EmptyState>())
					{
						num = 0;
						continue;
					}
					break;
				}
				num = 3;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref EmptyState? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID, in value.tag);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref EmptyState? value)
		{
			int num = 49;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			int iD = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 30:
					if (4 <= b)
					{
						num = 31;
						break;
					}
					goto IL_02a0;
				case 35:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_0832;
				case 21:
					b2 = (byte)num2;
					num = ((b == b2) ? 36 : 28);
					break;
				case 20:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					num3 = 0;
					goto IL_082a;
				case 8:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_0832;
				case 24:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 45;
						break;
					}
					goto IL_0832;
				case 38:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(EmptyState)), ((b2)), ((b)));
					return;
				case 33:
					if (5 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0710;
				case 48:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_04ea;
				case 18:
					value._tag = text;
					goto IL_056a;
				case 22:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					return;
				case 42:
					if (6 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 34:
					value._grouptag = grouptag;
					goto IL_0787;
				case 43:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 6;
					goto IL_0832;
				case 27:
					value._name = text2;
					goto IL_0644;
				case 4:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&iD)), out *(int*)((UIntPtr)(&num3)));
					goto IL_0540;
				case 7:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 11;
						break;
					}
					goto IL_0832;
				case 31:
					value._tag = text;
					goto IL_02a0;
				case 47:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value.tag = num3;
					return;
				case 46:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_06b3;
				case 36:
					num = ((value == null) ? 4 : 14);
					break;
				case 37:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 19;
						break;
					}
					goto IL_0832;
				case 23:
					value._UID = uID;
					goto IL_01f1;
				case 3:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_0832;
				case 17:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0644;
				case 6:
					value = new EmptyState();
					num = ((!MemoryPackSerializer.release) ? 16 : 41);
					break;
				case 32:
					value._grouptag = grouptag;
					goto IL_04ea;
				case 45:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_0832;
				case 40:
					if (3 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0787;
				case 26:
					value._ID = iD;
					goto IL_0710;
				case 16:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 44;
						break;
					}
					goto IL_06bf;
				case 29:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0162;
				case 44:
					value._UID = uID;
					goto IL_06bf;
				case 14:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					num3 = value.tag;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_040e;
				case 10:
					value._ID = iD;
					goto IL_0162;
				case 9:
					num = ((value == null) ? 20 : 2);
					break;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 43;
						break;
					}
					goto IL_0832;
				case 0:
					value._name = text2;
					goto IL_06b3;
				case 13:
					if (4 <= b)
					{
						num = 18;
						break;
					}
					goto IL_056a;
				case 12:
					if (value != null)
					{
						goto IL_040e;
					}
					goto IL_0540;
				case 15:
					value.tag = num3;
					return;
				case 41:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_01f1;
				case 1:
					value = null;
					return;
				case 25:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 37;
						break;
					}
					goto IL_0832;
				case 5:
					value.tag = num3;
					return;
				case 28:
					num = ((b <= b2) ? 9 : 38);
					break;
				case 2:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					num3 = value.tag;
					goto IL_082a;
				case 19:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 6)
					{
					}
					goto IL_0832;
				case 39:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 7;
						break;
					}
					goto IL_0832;
				default:
					{
						if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
						{
							num = 1;
							break;
						}
						num2 = ((!MemoryPackSerializer.release) ? 6 : 6);
						num = 21;
						break;
					}
					IL_0540:
					num = 6;
					break;
					IL_0644:
					num = 40;
					break;
					IL_0787:
					num = 30;
					break;
					IL_082a:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 24 : 35);
						break;
					}
					goto IL_0832;
					IL_040e:
					num = 47;
					break;
					IL_056a:
					num = 33;
					break;
					IL_0162:
					num = 22;
					break;
					IL_06bf:
					num = 17;
					break;
					IL_04ea:
					num = 13;
					break;
					IL_02a0:
					num = 29;
					break;
					IL_0710:
					num = 42;
					break;
					IL_01f1:
					num = 46;
					break;
					IL_0832:
					num = 12;
					break;
					IL_06b3:
					num = 48;
					break;
				}
			}
		}
	}
}
