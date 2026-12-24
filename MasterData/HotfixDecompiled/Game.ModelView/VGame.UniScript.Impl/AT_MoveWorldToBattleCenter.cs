namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("移动主场景到战斗中心", 0)]
	[ViewScript]
	[ReplayAfterCatchUp]
	[MemoryPackable(GenerateType.Object)]
	public class AT_MoveWorldToBattleCenter : SimpleTask, IMemoryPackable<AT_MoveWorldToBattleCenter>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_MoveWorldToBattleCenterFormatter : MemoryPackFormatter<AT_MoveWorldToBattleCenter>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_MoveWorldToBattleCenter value)
			{
				AT_MoveWorldToBattleCenter.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_MoveWorldToBattleCenter value)
			{
				AT_MoveWorldToBattleCenter.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("useSkillOwnerAsCenter")]
		[MemoryPackOrder(0)]
		public bool useSkillOwnerAsCenter;

		static AT_MoveWorldToBattleCenter()
		{
			AT_MoveWorldToBattleCenter.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_731_default;
			__obf_state_731_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_MoveWorldToBattleCenter[]>)(new ArrayFormatter<AT_MoveWorldToBattleCenter>()));
				return;
			__obf_state_731_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_MoveWorldToBattleCenter>())
				{
					goto __obf_state_731_2;
				}
				goto IL_001e;
			__obf_state_731_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_MoveWorldToBattleCenter[]>())
				{
					goto __obf_state_731_1;
				}
				return;
			__obf_state_731_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_MoveWorldToBattleCenter>)(new AT_MoveWorldToBattleCenterFormatter()));
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_731_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_MoveWorldToBattleCenter? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.useSkillOwnerAsCenter);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_MoveWorldToBattleCenter? value)
		{
			int num = 20;
			byte b = default;
			byte b2 = default;
			bool flag = default;
			int num2 = default;
			bool isUserDisabled = default;
			AT_MoveWorldToBattleCenter aT_MoveWorldToBattleCenter = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					num = ((b > b2) ? 23 : 13);
					break;
				case 15:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_02cc;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					_ = 2;
					goto IL_03ff;
				case 24:
					b2 = (byte)num2;
					num = ((b != b2) ? 14 : 0);
					break;
				case 6:
					isUserDisabled = value._isUserDisabled;
					flag = value.useSkillOwnerAsCenter;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_037a;
				case 4:
					value._isUserDisabled = isUserDisabled;
					goto IL_010c;
				case 11:
					if ((1) <= b)
					{
						num = 4;
						break;
					}
					goto IL_010c;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 12;
						break;
					}
					goto IL_03ff;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
					}
					goto IL_03ff;
				case 3:
					isUserDisabled = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					goto IL_01ab;
				case 0:
					num = ((value == null) ? 9 : 6);
					break;
				case 10:
					value._isUserDisabled = isUserDisabled;
					goto IL_0225;
				case 27:
					value.useSkillOwnerAsCenter = flag;
					goto IL_02cc;
				case 28:
					value._isUserDisabled = isUserDisabled;
					value.useSkillOwnerAsCenter = flag;
					goto IL_02cc;
				case 23:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_MoveWorldToBattleCenter)), ((b2)), ((b)));
					goto IL_02cc;
				case 22:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 10;
						break;
					}
					goto IL_0225;
				case 7:
					isUserDisabled = value._isUserDisabled;
					flag = value.useSkillOwnerAsCenter;
					goto IL_01ab;
				case 1:
					value.useSkillOwnerAsCenter = flag;
					goto IL_02cc;
				case 19:
				{
					AT_MoveWorldToBattleCenter? obj = value;
					if (obj == null)
					{
						aT_MoveWorldToBattleCenter = obj;
						num = 25;
					}
					else
					{
						aT_MoveWorldToBattleCenter = obj;
						num = 21;
					}
					break;
				}
				case 13:
					num = ((value == null) ? 3 : 7);
					break;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 2;
						break;
					}
					goto IL_03ff;
				case 25:
					return;
				case 16:
					value = new AT_MoveWorldToBattleCenter();
					num = (MemoryPackSerializer.release ? 11 : 22);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 24;
					}
					else
					{
						num = 5;
					}
					break;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&flag)));
					goto IL_030b;
				case 8:
					if (value == null)
					{
						goto IL_030b;
					}
					goto IL_037a;
				case 5:
					value = null;
					goto IL_02cc;
				case 26:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_02cc;
				case 21:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_MoveWorldToBattleCenter)).OnAfterDeserialize();
						return;
					}
					IL_030b:
					num = 16;
					break;
					IL_01ab:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 18 : 17);
						break;
					}
					goto IL_03ff;
					IL_02cc:
					num = 19;
					break;
					IL_03ff:
					num = 8;
					break;
					IL_010c:
					num = 15;
					break;
					IL_0225:
					num = 26;
					break;
					IL_037a:
					num = 28;
					break;
				}
			}
		}
	}
}
