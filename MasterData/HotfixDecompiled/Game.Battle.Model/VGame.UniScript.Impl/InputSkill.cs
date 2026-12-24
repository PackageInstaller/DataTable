namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Utility")]
	[MemoryPackable(GenerateType.Object)]
	public class InputSkill : ActionTask, IMemoryPackable<InputSkill>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class InputSkillFormatter : MemoryPackFormatter<InputSkill>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref InputSkill value)
			{
				InputSkill.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref InputSkill value)
			{
				InputSkill.Deserialize(ref reader, ref value);
			}
		}

		public bool bAttackStart;

		public bool bInputing;

		public bool bNeedAttackEnd;

		public Unit SkillOwner;

		public string AttackInput = "";

		public TeamEntity team;

		public EInputKey curKey;

		public BattleScriptComponent battleSpt;

		public List<int> ChangeList;

		public cfg.Perform.EInputType inputType;

		public ESkillInputRole role;

		public InputDelayInfo curDelayInfo;

		public bool bCanInput;

		protected override string info => "Input : Skill.";

		static InputSkill()
		{
			InputSkill.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2317_default;
			__obf_state_2317_2:
				if (!MemoryPackFormatterProvider.IsRegistered<InputSkill[]>())
				{
					goto __obf_state_2317_1;
				}
				return;
			__obf_state_2317_default:
				if (!MemoryPackFormatterProvider.IsRegistered<InputSkill>())
				{
					goto __obf_state_2317_0;
				}
				goto IL_002c;
			__obf_state_2317_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<InputSkill[]>)(new ArrayFormatter<InputSkill>()));
				return;
			__obf_state_2317_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<InputSkill>)(new InputSkillFormatter()));
					goto IL_002c;
				}
			IL_002c:
				goto __obf_state_2317_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref InputSkill? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref InputSkill? value)
		{
			int num = 13;
			byte b2 = default;
			int num3 = default;
			byte b = default;
			bool isUserDisabled = default;
			InputSkill inputSkill = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 19:
					num = ((value == null) ? 9 : 20);
					break;
				case 12:
					b2 = (byte)num3;
					num = ((b == b2) ? 19 : 18);
					break;
				case 3:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(InputSkill)), ((b2)), ((b)));
					goto IL_0204;
				case 21:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_032a;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					_ = 1;
					goto IL_02cc;
				case 15:
					num = ((value == null) ? 8 : 2);
					break;
				case 1:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 17;
						break;
					}
					goto IL_0204;
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_0204;
				case 2:
					isUserDisabled = value._isUserDisabled;
					goto IL_02e2;
				case 18:
					num = ((b <= b2) ? 15 : 3);
					break;
				case 22:
					num2 = 1;
					goto IL_032a;
				case 4:
				{
					InputSkill? obj = value;
					if (obj == null)
					{
						inputSkill = obj;
						num = 23;
					}
					else
					{
						inputSkill = obj;
						num = 7;
					}
					break;
				}
				case 20:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_02d7;
				case 23:
					return;
				case 6:
					value._isUserDisabled = isUserDisabled;
					goto IL_0204;
				case 0:
					value = new InputSkill();
					num = (MemoryPackSerializer.release ? 1 : 16);
					break;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_02ea;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
					}
					goto IL_02cc;
				case 16:
					if ((1) <= b)
					{
						num = 14;
						break;
					}
					goto IL_0204;
				case 5:
					value = null;
					goto IL_0204;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 22 : 21);
					}
					else
					{
						num = 5;
					}
					break;
				case 8:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_02e2;
				case 24:
					if (value != null)
					{
						goto IL_02d7;
					}
					goto IL_02ea;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_0204;
				case 7:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(inputSkill)).OnAfterDeserialize();
						return;
					}
					IL_032a:
					num3 = num2;
					num = 12;
					break;
					IL_02ea:
					num = 0;
					break;
					IL_0204:
					num = 4;
					break;
					IL_02d7:
					num = 6;
					break;
					IL_02cc:
					num = 24;
					break;
					IL_02e2:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 11 : 10);
						break;
					}
					goto IL_02cc;
				}
			}
		}
	}
}
