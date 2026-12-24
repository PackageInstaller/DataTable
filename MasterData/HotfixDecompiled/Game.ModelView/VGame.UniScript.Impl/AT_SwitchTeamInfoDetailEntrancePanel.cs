namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("显示隐藏战斗队伍详情入口", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SwitchTeamInfoDetailEntrancePanel : SimpleTask, IMemoryPackable<AT_SwitchTeamInfoDetailEntrancePanel>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_SwitchTeamInfoDetailEntrancePanelFormatter : MemoryPackFormatter<AT_SwitchTeamInfoDetailEntrancePanel>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SwitchTeamInfoDetailEntrancePanel value)
			{
				AT_SwitchTeamInfoDetailEntrancePanel.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SwitchTeamInfoDetailEntrancePanel value)
			{
				AT_SwitchTeamInfoDetailEntrancePanel.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("bOpen")]
		[MemoryPackOrder(0)]
		public bool bOpen;

		static AT_SwitchTeamInfoDetailEntrancePanel()
		{
			AT_SwitchTeamInfoDetailEntrancePanel.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_763_default;
			__obf_state_763_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SwitchTeamInfoDetailEntrancePanel[]>)(new ArrayFormatter<AT_SwitchTeamInfoDetailEntrancePanel>()));
				return;
			__obf_state_763_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SwitchTeamInfoDetailEntrancePanel>)(new AT_SwitchTeamInfoDetailEntrancePanelFormatter()));
				goto IL_004e;
			__obf_state_763_1:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SwitchTeamInfoDetailEntrancePanel[]>())
				{
					goto __obf_state_763_2;
				}
				return;
			__obf_state_763_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_SwitchTeamInfoDetailEntrancePanel>())
					{
						goto __obf_state_763_3;
					}
					goto IL_004e;
				}
			IL_004e:
				goto __obf_state_763_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SwitchTeamInfoDetailEntrancePanel? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.bOpen);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SwitchTeamInfoDetailEntrancePanel? value)
		{
			int num = 12;
			bool isUserDisabled = default;
			bool flag = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			AT_SwitchTeamInfoDetailEntrancePanel aT_SwitchTeamInfoDetailEntrancePanel = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((value != null) ? 17 : 13);
					break;
				case 7:
					isUserDisabled = value._isUserDisabled;
					flag = value.bOpen;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_015b;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 16;
						break;
					}
					goto IL_02cb;
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SwitchTeamInfoDetailEntrancePanel)), ((b2)), ((b)));
					goto IL_0139;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
					}
					goto IL_02cb;
				case 25:
					if ((1) <= b)
					{
						num = 18;
						break;
					}
					goto IL_03a8;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					_ = 2;
					goto IL_02cb;
				case 18:
					value._isUserDisabled = isUserDisabled;
					goto IL_03a8;
				case 23:
					b2 = (byte)num2;
					num = ((b != b2) ? 22 : 14);
					break;
				case 8:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0139;
				case 28:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_01ed;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 23;
					}
					else
					{
						num = 9;
					}
					break;
				case 26:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0139;
				case 15:
				{
					AT_SwitchTeamInfoDetailEntrancePanel? obj = value;
					if (obj == null)
					{
						aT_SwitchTeamInfoDetailEntrancePanel = obj;
						num = 1;
					}
					else
					{
						aT_SwitchTeamInfoDetailEntrancePanel = obj;
						num = 5;
					}
					break;
				}
				case 6:
					if (value != null)
					{
						goto IL_015b;
					}
					goto IL_0368;
				case 1:
					return;
				case 4:
					value = new AT_SwitchTeamInfoDetailEntrancePanel();
					num = (MemoryPackSerializer.release ? 25 : 28);
					break;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_01ed;
				case 9:
					value = null;
					goto IL_0139;
				case 21:
					value.bOpen = flag;
					goto IL_0139;
				case 17:
					isUserDisabled = value._isUserDisabled;
					flag = value.bOpen;
					goto IL_0241;
				case 22:
					num = ((b <= b2) ? 3 : 20);
					break;
				case 13:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)(0) != 0;
					goto IL_0241;
				case 14:
					num = ((value != null) ? 7 : 10);
					break;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_02cb;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&flag)));
					goto IL_0368;
				case 27:
					value._isUserDisabled = isUserDisabled;
					value.bOpen = flag;
					goto IL_0139;
				case 2:
					value.bOpen = flag;
					goto IL_0139;
				case 5:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SwitchTeamInfoDetailEntrancePanel)).OnAfterDeserialize();
						return;
					}
					IL_0139:
					num = 15;
					break;
					IL_01ed:
					num = 26;
					break;
					IL_0241:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 19 : 24);
						break;
					}
					goto IL_02cb;
					IL_02cb:
					num = 6;
					break;
					IL_0368:
					num = 4;
					break;
					IL_015b:
					num = 27;
					break;
					IL_03a8:
					num = 8;
					break;
				}
			}
		}
	}
}
