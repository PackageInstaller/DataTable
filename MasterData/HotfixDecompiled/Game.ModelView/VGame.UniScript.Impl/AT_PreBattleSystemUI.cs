namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("战斗剧情的右侧UI", 0)]
	[ViewScript]
	[ReplayAfterCatchUp]
	[MemoryPackable(GenerateType.Object)]
	public class AT_PreBattleSystemUI : SimpleTask, IMemoryPackable<AT_PreBattleSystemUI>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_PreBattleSystemUIFormatter : MemoryPackFormatter<AT_PreBattleSystemUI>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PreBattleSystemUI value)
			{
				AT_PreBattleSystemUI.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_PreBattleSystemUI value)
			{
				AT_PreBattleSystemUI.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("LoadType")]
		[MemoryPackOrder(0)]
		public int LoadType;

		[fsSerializeAs("LoadStatus")]
		[MemoryPackOrder(1)]
		public int LoadStatus;

		[fsSerializeAs("Close")]
		[MemoryPackOrder(2)]
		public bool Close;

		[fsSerializeAs("ChangeType")]
		[MemoryPackOrder(3)]
		public int ChangeType;

		[fsSerializeAs("ChangeStatus")]
		[MemoryPackOrder(4)]
		public int ChangeStatus;

		[fsSerializeAs("Open")]
		[MemoryPackOrder(5)]
		public bool Open;

		[fsSerializeAs("Load")]
		[MemoryPackOrder(6)]
		public bool Load;

		[fsSerializeAs("Change")]
		[MemoryPackOrder(7)]
		public bool Change;

		static AT_PreBattleSystemUI()
		{
			AT_PreBattleSystemUI.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_743_default;
			__obf_state_743_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PreBattleSystemUI>)(new AT_PreBattleSystemUIFormatter()));
				goto IL_005b;
			__obf_state_743_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_PreBattleSystemUI[]>())
				{
					goto __obf_state_743_1;
				}
				return;
			__obf_state_743_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_PreBattleSystemUI>())
				{
					goto __obf_state_743_3;
				}
				goto IL_005b;
			__obf_state_743_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PreBattleSystemUI[]>)(new ArrayFormatter<AT_PreBattleSystemUI>()));
					return;
				}
			IL_005b:
				goto __obf_state_743_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PreBattleSystemUI? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.LoadType, in value.LoadStatus, in value.Close, in value.ChangeType, in value.ChangeStatus, in value.Open, in value.Load, in value.Change);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_PreBattleSystemUI? value)
		{
			int num = 55;
			bool isUserDisabled = default;
			int loadType = default;
			int loadStatus = default;
			bool close = default;
			int changeType = default;
			int changeStatus = default;
			bool open = default;
			bool load = default;
			bool change = default;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			AT_PreBattleSystemUI aT_PreBattleSystemUI = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					num = ((value == null) ? 11 : 67);
					break;
				case 53:
					isUserDisabled = (byte)(0) != 0;
					loadType = 0;
					loadStatus = 0;
					close = (byte)(0) != 0;
					changeType = ExprUtility.Multiply((-1691519837), (0));
					changeStatus = ExprUtility.Multiply((-1691519837), (0));
					open = (byte)(0) != 0;
					load = (byte)(0) != 0;
					change = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_09cc;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&close)));
					if (b != 4)
					{
						num = 14;
						break;
					}
					goto IL_012f;
				case 10:
					if (9 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0713;
				case 67:
					isUserDisabled = value._isUserDisabled;
					loadType = value.LoadType;
					loadStatus = value.LoadStatus;
					close = value.Close;
					changeType = value.ChangeType;
					changeStatus = value.ChangeStatus;
					open = value.Open;
					load = value.Load;
					change = value.Change;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&loadType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&loadStatus)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&close)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&changeType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&changeStatus)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&open)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&load)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&change)));
					goto IL_0af9;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&loadStatus)));
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_012f;
				case 0:
					value._isUserDisabled = isUserDisabled;
					value.LoadType = loadType;
					value.LoadStatus = loadStatus;
					value.Close = close;
					value.ChangeType = changeType;
					value.ChangeStatus = changeStatus;
					value.Open = open;
					value.Load = load;
					value.Change = change;
					goto IL_0713;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 9 : 9);
						num = 35;
					}
					else
					{
						num = 18;
					}
					break;
				case 29:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_052b;
				case 28:
					value.ChangeStatus = changeStatus;
					goto IL_0ae9;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 46;
						break;
					}
					goto IL_012f;
				case 30:
					if (9 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0713;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&change)));
					_ = 9;
					goto IL_012f;
				case 45:
					if (6 <= b)
					{
						num = 19;
						break;
					}
					goto IL_04ab;
				case 3:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 54;
						break;
					}
					goto IL_015d;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&changeType)));
					if (b != 5)
					{
						num = 57;
						break;
					}
					goto IL_012f;
				case 8:
					value.Load = load;
					goto IL_0461;
				case 52:
					value.LoadStatus = loadStatus;
					goto IL_03c5;
				case 22:
					value.Change = change;
					goto IL_0713;
				case 70:
					if (value == null)
					{
						goto IL_0569;
					}
					goto IL_0af9;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&changeStatus)));
					if (b != 6)
					{
						num = 43;
						break;
					}
					goto IL_012f;
				case 37:
					value.LoadType = loadType;
					goto IL_058f;
				case 32:
					value.Close = close;
					goto IL_07ba;
				case 49:
					if (3 <= b)
					{
						num = 52;
						break;
					}
					goto IL_03c5;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&open)));
					if (b != 7)
					{
						num = 50;
						break;
					}
					goto IL_012f;
				case 40:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 20;
						break;
					}
					goto IL_0acd;
				case 48:
					isUserDisabled = value._isUserDisabled;
					loadType = value.LoadType;
					loadStatus = value.LoadStatus;
					close = value.Close;
					changeType = value.ChangeType;
					changeStatus = value.ChangeStatus;
					open = value.Open;
					load = value.Load;
					change = value.Change;
					goto IL_09cc;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&changeStatus)));
					if (b != 6)
					{
						num = 51;
						break;
					}
					goto IL_012f;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&changeType)));
					if (b != 5)
					{
						num = 58;
						break;
					}
					goto IL_012f;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&load)));
					if (b != 8)
					{
						num = 64;
						break;
					}
					goto IL_012f;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&close)));
					if (b != 4)
					{
						num = 60;
						break;
					}
					goto IL_012f;
				case 20:
					value.Close = close;
					goto IL_0acd;
				case 25:
					value = new AT_PreBattleSystemUI();
					num = ((!MemoryPackSerializer.release) ? 38 : 3);
					break;
				case 1:
					if (4 <= b)
					{
						num = 32;
						break;
					}
					goto IL_07ba;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&loadType)));
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_012f;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&load)));
					if (b != 8)
					{
						num = 68;
						break;
					}
					goto IL_012f;
				case 39:
					value.Open = open;
					goto IL_0b3c;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&loadType)));
					if (b != 2)
					{
						num = 23;
						break;
					}
					goto IL_012f;
				case 35:
					b2 = (byte)num2;
					num = ((b == b2) ? 15 : 17);
					break;
				case 44:
					value.Change = change;
					goto IL_0713;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 61;
						break;
					}
					goto IL_012f;
				case 65:
					if (3 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0b48;
				case 34:
					if (8 <= b)
					{
						num = 4;
						break;
					}
					goto IL_07c6;
				case 26:
					if (8 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0461;
				case 66:
					value.LoadStatus = loadStatus;
					goto IL_0b48;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, int, bool, int, int, bool, bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(int*)((UIntPtr)(&loadType)), out *(int*)((UIntPtr)(&loadStatus)), out *(bool*)((UIntPtr)(&close)), out *(int*)((UIntPtr)(&changeType)), out *(int*)((UIntPtr)(&changeStatus)), out *(bool*)((UIntPtr)(&open)), out *(bool*)((UIntPtr)(&load)), out *(bool*)((UIntPtr)(&change)));
					goto IL_0569;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&open)));
					if (b != 7)
					{
						num = 16;
						break;
					}
					goto IL_012f;
				case 36:
					if (6 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0ae9;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&change)));
					if (b != 9)
					{
					}
					goto IL_012f;
				case 2:
					value.ChangeType = changeType;
					goto IL_09fe;
				case 19:
					value.ChangeStatus = changeStatus;
					goto IL_04ab;
				case 17:
					num = ((b <= b2) ? 5 : 9);
					break;
				case 4:
					value.Load = load;
					goto IL_07c6;
				case 18:
					value = null;
					goto IL_0713;
				case 31:
					value.LoadType = loadType;
					goto IL_052b;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_PreBattleSystemUI)), ((b2)), ((b)));
					goto IL_0713;
				case 41:
					value._isUserDisabled = isUserDisabled;
					goto IL_0600;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&loadStatus)));
					if (b != 3)
					{
						num = 21;
						break;
					}
					goto IL_012f;
				case 27:
					value.ChangeType = changeType;
					goto IL_0881;
				case 5:
					num = ((value != null) ? 48 : 53);
					break;
				case 69:
					if (5 <= b)
					{
						num = 2;
						break;
					}
					goto IL_09fe;
				case 33:
					if (2 <= b)
					{
						num = 37;
						break;
					}
					goto IL_058f;
				case 63:
					return;
				case 59:
					value.Open = open;
					goto IL_07a0;
				case 47:
					if (7 <= b)
					{
						num = 59;
						break;
					}
					goto IL_07a0;
				case 54:
					value._isUserDisabled = isUserDisabled;
					goto IL_015d;
				case 24:
				{
					AT_PreBattleSystemUI? obj = value;
					if (obj == null)
					{
						aT_PreBattleSystemUI = obj;
						num = 63;
					}
					else
					{
						aT_PreBattleSystemUI = obj;
						num = 7;
					}
					break;
				}
				case 38:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 41;
						break;
					}
					goto IL_0600;
				case 62:
					if (7 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0b3c;
				case 12:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0881;
				case 7:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_PreBattleSystemUI)).OnAfterDeserialize();
						return;
					}
					IL_058f:
					num = 49;
					break;
					IL_0569:
					num = 25;
					break;
					IL_07a0:
					num = 26;
					break;
					IL_03c5:
					num = 40;
					break;
					IL_0881:
					num = 36;
					break;
					IL_0461:
					num = 10;
					break;
					IL_0600:
					num = 29;
					break;
					IL_09fe:
					num = 45;
					break;
					IL_015d:
					num = 33;
					break;
					IL_07c6:
					num = 30;
					break;
					IL_09cc:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 56 : 6);
						break;
					}
					goto IL_012f;
					IL_0b48:
					num = 1;
					break;
					IL_04ab:
					num = 62;
					break;
					IL_0b3c:
					num = 34;
					break;
					IL_0af9:
					num = 0;
					break;
					IL_0ae9:
					num = 47;
					break;
					IL_052b:
					num = 65;
					break;
					IL_0713:
					num = 24;
					break;
					IL_0acd:
					num = 12;
					break;
					IL_012f:
					num = 70;
					break;
					IL_07ba:
					num = 69;
					break;
				}
			}
		}
	}
}
