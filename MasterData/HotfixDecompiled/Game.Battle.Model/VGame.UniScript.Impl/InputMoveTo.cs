namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Utility")]
	[MemoryPackable(GenerateType.Object)]
	public class InputMoveTo : ActionTask, IMemoryPackable<InputMoveTo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class InputMoveToFormatter : MemoryPackFormatter<InputMoveTo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref InputMoveTo value)
			{
				InputMoveTo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref InputMoveTo value)
			{
				InputMoveTo.Deserialize(ref reader, ref value);
			}
		}

		public bool bAttacker;

		public BattleScriptComponent battleSpt;

		public bool bInMoveSkill;

		public bool bInputMove;

		public bool bInputMoveSkill;

		public EInputKey curSkillKey;

		public EInputKey spIdleKey;

		public TeamEntity target;

		public TeamEntity team;

		public Unit moveSkillOwner;

		protected override string info => "Input : Move To Target.";

		static InputMoveTo()
		{
			InputMoveTo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2316_default;
			__obf_state_2316_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<InputMoveTo[]>)(new ArrayFormatter<InputMoveTo>()));
				return;
			__obf_state_2316_2:
				if (!MemoryPackFormatterProvider.IsRegistered<InputMoveTo[]>())
				{
					goto __obf_state_2316_3;
				}
				return;
			__obf_state_2316_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<InputMoveTo>)(new InputMoveToFormatter()));
				goto IL_0064;
			__obf_state_2316_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<InputMoveTo>())
					{
						goto __obf_state_2316_1;
					}
					goto IL_0064;
				}
			IL_0064:
				goto __obf_state_2316_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref InputMoveTo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((-2097817526), (-2097817525)) : (1));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref InputMoveTo? value)
		{
			int num = 20;
			bool isUserDisabled = default;
			byte b2 = default;
			byte b = default;
			InputMoveTo inputMoveTo = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					isUserDisabled = value._isUserDisabled;
					goto IL_008a;
				case 11:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(InputMoveTo)), ((b2)), ((b)));
					goto IL_0307;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_0307;
				case 0:
				{
					InputMoveTo? obj = value;
					if (obj == null)
					{
						inputMoveTo = obj;
						num = 10;
					}
					else
					{
						inputMoveTo = obj;
						num = 17;
					}
					break;
				}
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
					}
					goto IL_0125;
				case 3:
					isUserDisabled = (byte)(0) != 0;
					goto IL_008a;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 8 : 23);
					}
					else
					{
						num = 16;
					}
					break;
				case 4:
					b2 = (byte)num3;
					num = ((b != b2) ? 6 : 13);
					break;
				case 16:
					value = null;
					goto IL_0307;
				case 13:
					num = ((value != null) ? 12 : 18);
					break;
				case 12:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_0189;
				case 7:
					if ((1) <= b)
					{
						num = 14;
						break;
					}
					goto IL_0307;
				case 6:
					num = ((b <= b2) ? 5 : 11);
					break;
				case 9:
					value._isUserDisabled = isUserDisabled;
					goto IL_0307;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					_ = 1;
					goto IL_0125;
				case 8:
					num2 = 1;
					goto IL_0312;
				case 19:
					value._isUserDisabled = isUserDisabled;
					goto IL_0307;
				case 5:
					num = ((value == null) ? 3 : 1);
					break;
				case 23:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0312;
				case 10:
					return;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_00af;
				case 15:
					if (value == null)
					{
						goto IL_00af;
					}
					goto IL_0189;
				case 22:
					value = new InputMoveTo();
					num = ((!MemoryPackSerializer.release) ? 24 : 7);
					break;
				case 24:
					if ((1) <= b)
					{
						num = 9;
						break;
					}
					goto IL_0307;
				case 17:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(inputMoveTo)).OnAfterDeserialize();
						return;
					}
					IL_008a:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 21 : 2);
						break;
					}
					goto IL_0125;
					IL_0125:
					num = 15;
					break;
					IL_00af:
					num = 22;
					break;
					IL_0312:
					num3 = num2;
					num = 4;
					break;
					IL_0307:
					num = 0;
					break;
					IL_0189:
					num = 19;
					break;
				}
			}
		}
	}
}
