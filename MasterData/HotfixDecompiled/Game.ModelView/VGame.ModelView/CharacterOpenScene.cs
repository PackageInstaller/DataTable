namespace VGame.ModelView
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class CharacterOpenScene : IMemoryPackable<CharacterOpenScene>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CharacterOpenSceneFormatter : MemoryPackFormatter<CharacterOpenScene>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterOpenScene value)
			{
				CharacterOpenScene.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CharacterOpenScene value)
			{
				CharacterOpenScene.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		[fsSerializeAs("CharacterEnum")]
		[Game.Base.UniScript.CanvasCore.Design.Name("角色IP", 0)]
		public IPCharacterEnum characterIP;

		[fsSerializeAs("SceneID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("场景", 0)]
		[MemoryPackOrder(1)]
		public int sceneID;

		[fsSerializeAs("SceneStateIndex")]
		[Game.Base.UniScript.CanvasCore.Design.Name("场景状态索引", 0)]
		[MemoryPackOrder(2)]
		public int sceneStateId;

		static CharacterOpenScene()
		{
			CharacterOpenScene.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_938_default;
			__obf_state_938_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CharacterOpenScene[]>())
				{
					goto __obf_state_938_2;
				}
				goto IL_0063;
			__obf_state_938_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IPCharacterEnum>)(new UnmanagedFormatter<IPCharacterEnum>()));
				return;
			__obf_state_938_5:
				if (!MemoryPackFormatterProvider.IsRegistered<IPCharacterEnum>())
				{
					goto __obf_state_938_3;
				}
				return;
			__obf_state_938_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CharacterOpenScene>())
				{
					goto __obf_state_938_4;
				}
				goto IL_00a6;
			__obf_state_938_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CharacterOpenScene>)(new CharacterOpenSceneFormatter()));
				goto IL_00a6;
			__obf_state_938_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CharacterOpenScene[]>)(new ArrayFormatter<CharacterOpenScene>()));
					goto IL_0063;
				}
			IL_00a6:
				goto __obf_state_938_1;
			IL_0063:
				goto __obf_state_938_5;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterOpenScene? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.characterIP, in value.sceneID, in value.sceneStateId);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CharacterOpenScene? value)
		{
			int num = 16;
			int num2 = default;
			int num3 = default;
			byte b = default;
			IPCharacterEnum iPCharacterEnum = default;
			byte b2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 23:
					value.sceneStateId = num2;
					return;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_02cd;
				case 25:
					value.characterIP = iPCharacterEnum;
					value.sceneID = num3;
					value.sceneStateId = num2;
					return;
				case 5:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0476;
				case 3:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 6;
						break;
					}
					goto IL_03b5;
				case 8:
					value.characterIP = iPCharacterEnum;
					goto IL_02c1;
				case 17:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					return;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 3;
					goto IL_02cd;
				case 31:
					b2 = (byte)num4;
					num = ((b != b2) ? 14 : 13);
					break;
				case 9:
					iPCharacterEnum = (IPCharacterEnum)(0);
					num3 = 0;
					num2 = 0;
					goto IL_00a8;
				case 13:
					num = ((value == null) ? 10 : 24);
					break;
				case 30:
					value = null;
					return;
				case 4:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_04c6;
				case 24:
					iPCharacterEnum = value.characterIP;
					num3 = value.sceneID;
					num2 = value.sceneStateId;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&iPCharacterEnum)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_016e;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&iPCharacterEnum)));
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_02cd;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&iPCharacterEnum)));
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_02cd;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 3)
					{
					}
					goto IL_02cd;
				case 20:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_02c1;
				case 29:
					value.sceneID = num3;
					goto IL_04c6;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num4 = (MemoryPackSerializer.release ? 3 : 3);
						num = 31;
					}
					else
					{
						num = 30;
					}
					break;
				case 22:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 6:
					value.characterIP = iPCharacterEnum;
					goto IL_03b5;
				case 12:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CharacterOpenScene)), ((b2)), ((b)));
					return;
				case 19:
					value.sceneID = num3;
					goto IL_0476;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_02cd;
				case 18:
					iPCharacterEnum = value.characterIP;
					num3 = value.sceneID;
					num2 = value.sceneStateId;
					goto IL_00a8;
				case 27:
					num = ((value == null) ? 9 : 18);
					break;
				case 7:
					if (value != null)
					{
						goto IL_016e;
					}
					goto IL_02e5;
				case 15:
					value = new CharacterOpenScene();
					num = ((!MemoryPackSerializer.release) ? 20 : 3);
					break;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum, int, int>(out *(IPCharacterEnum*)((UIntPtr)(&iPCharacterEnum)), out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&num2)));
					goto IL_02e5;
				case 26:
					value.sceneStateId = num2;
					return;
				case 14:
					{
						num = ((b <= b2) ? 27 : 12);
						break;
					}
					IL_02e5:
					num = 15;
					break;
					IL_00a8:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 21 : 2);
						break;
					}
					goto IL_02cd;
					IL_03b5:
					num = 4;
					break;
					IL_02cd:
					num = 7;
					break;
					IL_0476:
					num = 22;
					break;
					IL_016e:
					num = 25;
					break;
					IL_02c1:
					num = 5;
					break;
					IL_04c6:
					num = 17;
					break;
				}
			}
		}
	}
}
