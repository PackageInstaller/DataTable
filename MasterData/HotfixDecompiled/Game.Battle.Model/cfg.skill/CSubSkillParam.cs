namespace cfg.skill
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public sealed class CSubSkillParam : BeanBase, IMemoryPackable<CSubSkillParam>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CSubSkillParamFormatter : MemoryPackFormatter<CSubSkillParam>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CSubSkillParam value)
			{
				CSubSkillParam.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CSubSkillParam value)
			{
				CSubSkillParam.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(1)]
		[fsSerializeAs("sub_skill_type")]
		[LubanName("sub_skill_type")]
		private ESubSkillType __sub_skill_type;

		[MemoryPackOrder(2)]
		[fsSerializeAs("attack_type")]
		[LubanName("attack_type")]
		private EAttackType __attack_type;

		[MemoryPackOrder(3)]
		[fsSerializeAs("attack_dir")]
		[LubanName("attack_dir")]
		private EAttackDirType __attack_dir;

		[MemoryPackOrder(4)]
		[fsSerializeAs("attack_point")]
		[LubanName("attack_point")]
		private int __attack_point;

		[UnityEngine.Header("力度")]
		[MemoryPackOrder(5)]
		[fsSerializeAs("power_xz")]
		[LubanName("power_xz")]
		private FP __power_xz;

		[MemoryPackOrder(6)]
		[fsSerializeAs("power_y")]
		[LubanName("power_y")]
		private FP __power_y;

		[MemoryPackOrder(7)]
		[fsSerializeAs("defender_friction_acceleration")]
		[LubanName("defender_friction_acceleration")]
		private FP __defender_friction_acceleration;

		[MemoryPackOrder(8)]
		[fsSerializeAs("hurt_pos_correct")]
		[LubanName("hurt_pos_correct")]
		private FP __hurt_pos_correct;

		[UnityEngine.Header("冻结")]
		[MemoryPackOrder(9)]
		[fsSerializeAs("attack_freeze_frames")]
		[LubanName("attack_freeze_frames")]
		private int __attack_freeze_frames;

		[MemoryPackOrder(10)]
		[fsSerializeAs("hurt_freeze_frames")]
		[LubanName("hurt_freeze_frames")]
		private int __hurt_freeze_frames;

		[MemoryPackOrder(11)]
		[fsSerializeAs("stiff_rate")]
		[LubanName("stiff_rate")]
		private FP __stiff_rate;

		[MemoryPackOrder(12)]
		[fsSerializeAs("camera_shake_id")]
		[LubanName("camera_shake_id")]
		private int __camera_shake_id;

		public const int __ID__ = -982832938;

		public ESubSkillType SubSkillType
		{
			get
			{
				return __sub_skill_type;
			}
			set
			{
				__sub_skill_type = value;
			}
		}

		public EAttackType AttackType
		{
			get
			{
				return __attack_type;
			}
			set
			{
				__attack_type = value;
			}
		}

		public EAttackDirType AttackDir
		{
			get
			{
				return __attack_dir;
			}
			set
			{
				__attack_dir = value;
			}
		}

		public int AttackPoint
		{
			get
			{
				return __attack_point;
			}
			set
			{
				__attack_point = value;
			}
		}

		public FP PowerXz
		{
			get
			{
				return __power_xz;
			}
			set
			{
				__power_xz = value;
			}
		}

		public FP PowerY
		{
			get
			{
				return __power_y;
			}
			set
			{
				__power_y = value;
			}
		}

		public FP DefenderFrictionAcceleration
		{
			get
			{
				return __defender_friction_acceleration;
			}
			set
			{
				__defender_friction_acceleration = value;
			}
		}

		public FP HurtPosCorrect
		{
			get
			{
				return __hurt_pos_correct;
			}
			set
			{
				__hurt_pos_correct = value;
			}
		}

		public int AttackFreezeFrames
		{
			get
			{
				return __attack_freeze_frames;
			}
			set
			{
				__attack_freeze_frames = value;
			}
		}

		public int HurtFreezeFrames
		{
			get
			{
				return __hurt_freeze_frames;
			}
			set
			{
				__hurt_freeze_frames = value;
			}
		}

		public FP StiffRate
		{
			get
			{
				return __stiff_rate;
			}
			set
			{
				__stiff_rate = value;
			}
		}

		public int CameraShakeId
		{
			get
			{
				return __camera_shake_id;
			}
			set
			{
				__camera_shake_id = value;
			}
		}

		[MemoryPackConstructor]
		public CSubSkillParam()
		{
		}

		public int GetCrushFreeze(int old)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 1:
					return old + (4);
				case 3:
					num = ((old < ExprUtility.Add((-201418147), (201418157))) ? 0 : 2);
					break;
				default:
					num = ((old >= 5) ? 3 : 1);
					break;
				case 0:
					return ExprUtility.Add((old), (3));
				case 2:
					return ExprUtility.Add((old), (2));
				}
			}
		}

		public int FinalAttackFreezeFrames(cfg.action.EActionType hurtAction)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((CSubSkillParam)(this)).AttackFreezeFrames;
				case 1:
					return ((CSubSkillParam)(this)).GetCrushFreeze((((CSubSkillParam)(this)).AttackFreezeFrames));
				}
				num = ((hurtAction == (cfg.action.EActionType)23) ? 1 : 0);
			}
		}

		public int FinalHurtFreezeFrames(cfg.action.EActionType hurtAction)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((CSubSkillParam)(this)).HurtFreezeFrames;
				case 0:
					return ((CSubSkillParam)(this)).GetCrushFreeze((((CSubSkillParam)(this)).HurtFreezeFrames));
				}
				num = ((hurtAction != (cfg.action.EActionType)23) ? 1 : 0);
			}
		}

		public CSubSkillParam(ByteBuf _buf)
		{
			((CSubSkillParam)(this)).SubSkillType = (cfg.skill.ESubSkillType)(((ByteBuf)(_buf)).ReadInt());
			((CSubSkillParam)(this)).AttackType = (cfg.skill.EAttackType)(((ByteBuf)(_buf)).ReadInt());
			((CSubSkillParam)(this)).AttackDir = (cfg.skill.EAttackDirType)(((ByteBuf)(_buf)).ReadInt());
			((CSubSkillParam)(this)).AttackPoint = (((ByteBuf)(_buf)).ReadInt());
			((CSubSkillParam)(this)).PowerXz = (((ByteBuf)(_buf)).ReadFP64());
			((CSubSkillParam)(this)).PowerY = (((ByteBuf)(_buf)).ReadFP64());
			((CSubSkillParam)(this)).DefenderFrictionAcceleration = (((ByteBuf)(_buf)).ReadFP64());
			((CSubSkillParam)(this)).HurtPosCorrect = (((ByteBuf)(_buf)).ReadFP64());
			((CSubSkillParam)(this)).AttackFreezeFrames = (((ByteBuf)(_buf)).ReadInt());
			((CSubSkillParam)(this)).HurtFreezeFrames = (((ByteBuf)(_buf)).ReadInt());
			((CSubSkillParam)(this)).StiffRate = (((ByteBuf)(_buf)).ReadFP64());
			((CSubSkillParam)(this)).CameraShakeId = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CSubSkillParam)(this)).SubSkillType = (cfg.skill.ESubSkillType)(((ByteBuf)(_buf)).ReadInt());
			((CSubSkillParam)(this)).AttackType = (cfg.skill.EAttackType)(((ByteBuf)(_buf)).ReadInt());
			((CSubSkillParam)(this)).AttackDir = (cfg.skill.EAttackDirType)(((ByteBuf)(_buf)).ReadInt());
			((CSubSkillParam)(this)).AttackPoint = (((ByteBuf)(_buf)).ReadInt());
			((CSubSkillParam)(this)).PowerXz = (((ByteBuf)(_buf)).ReadFP64());
			((CSubSkillParam)(this)).PowerY = (((ByteBuf)(_buf)).ReadFP64());
			((CSubSkillParam)(this)).DefenderFrictionAcceleration = (((ByteBuf)(_buf)).ReadFP64());
			((CSubSkillParam)(this)).HurtPosCorrect = (((ByteBuf)(_buf)).ReadFP64());
			((CSubSkillParam)(this)).AttackFreezeFrames = (((ByteBuf)(_buf)).ReadInt());
			((CSubSkillParam)(this)).HurtFreezeFrames = (((ByteBuf)(_buf)).ReadInt());
			((CSubSkillParam)(this)).StiffRate = (((ByteBuf)(_buf)).ReadFP64());
			((CSubSkillParam)(this)).CameraShakeId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CSubSkillParam DeserializeCSubSkillParam(ByteBuf _buf)
		{
			return new CSubSkillParam(_buf);
		}

		public override int GetTypeId()
		{
			return -1695130647 ^ 0x5F9D733F;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Xor((1470916642), (1470916667))];
			array[0] = "{ SubSkillType:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CSubSkillParam)(this)).SubSkillType.ToString();
			array[2] = ",AttackType:";
			array[3] = ((CSubSkillParam)(this)).AttackType.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",AttackDir:";
			array[5] = ((CSubSkillParam)(this)).AttackDir.ToString();
			array[6] = ",AttackPoint:";
			array[7] = ((CSubSkillParam)(this)).AttackPoint.ToString();
			array[8] = ",PowerXz:";
			array[9] = ((CSubSkillParam)(this)).PowerXz.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",PowerY:";
			array[11] = ((CSubSkillParam)(this)).PowerY.ToString();
			array[12] = ",DefenderFrictionAcceleration:";
			array[13] = ((CSubSkillParam)(this)).DefenderFrictionAcceleration.ToString();
			array[14] = ",HurtPosCorrect:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((CSubSkillParam)(this)).HurtPosCorrect.ToString();
			array[16] = ",AttackFreezeFrames:";
			array[17] = ((CSubSkillParam)(this)).AttackFreezeFrames.ToString();
			array[18] = ",HurtFreezeFrames:";
			array[19] = ((CSubSkillParam)(this)).HurtFreezeFrames.ToString();
			array[20] = ",StiffRate:";
			array[21] = ((CSubSkillParam)(this)).StiffRate.ToString();
			array[22] = ",CameraShakeId:";
			array[23] = ((CSubSkillParam)(this)).CameraShakeId.ToString();
			array[24] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}

		static CSubSkillParam()
		{
			CSubSkillParam.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1838_default;
			__obf_state_1838_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CSubSkillParam>)(new CSubSkillParamFormatter()));
				goto IL_00f6;
			__obf_state_1838_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CSubSkillParam>())
				{
					goto __obf_state_1838_8;
				}
				goto IL_00f6;
			__obf_state_1838_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CSubSkillParam[]>)(new ArrayFormatter<CSubSkillParam>()));
				goto IL_00dd;
			__obf_state_1838_1:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.skill.ESubSkillType>())
				{
					goto __obf_state_1838_6;
				}
				goto IL_0126;
			__obf_state_1838_9:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.skill.EAttackType>())
				{
					goto __obf_state_1838_5;
				}
				goto IL_0052;
			__obf_state_1838_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.skill.ESubSkillType>)(new UnmanagedFormatter<ESubSkillType>()));
				goto IL_0126;
			__obf_state_1838_0:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.skill.EAttackDirType>())
				{
					goto __obf_state_1838_7;
				}
				return;
			__obf_state_1838_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.skill.EAttackType>)(new UnmanagedFormatter<EAttackType>()));
				goto IL_0052;
			__obf_state_1838_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.skill.EAttackDirType>)(new UnmanagedFormatter<EAttackDirType>()));
				return;
			__obf_state_1838_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CSubSkillParam[]>())
					{
						goto __obf_state_1838_3;
					}
					goto IL_00dd;
				}
			IL_00dd:
				goto __obf_state_1838_1;
			IL_00f6:
				goto __obf_state_1838_4;
			IL_0052:
				goto __obf_state_1838_0;
			IL_0126:
				goto __obf_state_1838_9;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CSubSkillParam? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((-2121671537), (-2121671549)) : (12));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.__sub_skill_type, in value.__attack_type, in value.__attack_dir, in value.__attack_point, in value.__power_xz, in value.__power_y, in value.__defender_friction_acceleration, in value.__hurt_pos_correct, in value.__attack_freeze_frames, in value.__hurt_freeze_frames, in value.__stiff_rate, in value.__camera_shake_id);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CSubSkillParam? value)
		{
			int num = 84;
			byte b = default;
			FP _defender_friction_acceleration = default;
			int _attack_freeze_frames = default;
			FP _stiff_rate = default;
			FP _hurt_pos_correct = default;
			EAttackType _attack_type = default;
			ESubSkillType _sub_skill_type = default;
			EAttackDirType _attack_dir = default;
			int _attack_point = default;
			FP _power_xz = default;
			FP _power_y = default;
			int _hurt_freeze_frames = default;
			int _camera_shake_id = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 69:
					if (8 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0664;
				case 7:
					value.__defender_friction_acceleration = _defender_friction_acceleration;
					goto IL_05b5;
				case 38:
					value.__attack_freeze_frames = _attack_freeze_frames;
					goto IL_03aa;
				case 50:
					value.__stiff_rate = _stiff_rate;
					goto IL_0680;
				case 60:
					value.__hurt_pos_correct = _hurt_pos_correct;
					goto IL_0664;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackType>(out _attack_type);
					if (b != 2)
					{
						num = 59;
						break;
					}
					goto IL_0451;
				case 27:
					_sub_skill_type = value.__sub_skill_type;
					_attack_type = value.__attack_type;
					_attack_dir = value.__attack_dir;
					_attack_point = value.__attack_point;
					_power_xz = value.__power_xz;
					_power_y = value.__power_y;
					_defender_friction_acceleration = value.__defender_friction_acceleration;
					_hurt_pos_correct = value.__hurt_pos_correct;
					_attack_freeze_frames = value.__attack_freeze_frames;
					_hurt_freeze_frames = value.__hurt_freeze_frames;
					_stiff_rate = value.__stiff_rate;
					_camera_shake_id = value.__camera_shake_id;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.ESubSkillType>(out _sub_skill_type);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackType>(out _attack_type);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackDirType>(out _attack_dir);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _attack_point);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _power_xz);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _power_y);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _defender_friction_acceleration);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _hurt_pos_correct);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _attack_freeze_frames);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _hurt_freeze_frames);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _stiff_rate);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _camera_shake_id);
					goto IL_090f;
				case 37:
					if (3 <= b)
					{
						num = 70;
						break;
					}
					goto IL_095e;
				case 51:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CSubSkillParam)), ((b2)), ((b)));
					return;
				case 34:
					value = new CSubSkillParam();
					num = ((!MemoryPackSerializer.release) ? 20 : 64);
					break;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _attack_freeze_frames);
					if (b != 9)
					{
						num = 28;
						break;
					}
					goto IL_0451;
				case 1:
					value.__attack_type = _attack_type;
					goto IL_07b0;
				case 42:
					if (value != null)
					{
						goto IL_090f;
					}
					goto IL_0e8b;
				case 25:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 0;
						break;
					}
					return;
				case 62:
					if (9 <= b)
					{
						num = 38;
						break;
					}
					goto IL_03aa;
				case 48:
					value.__attack_freeze_frames = _attack_freeze_frames;
					goto IL_0391;
				case 71:
					value.__sub_skill_type = _sub_skill_type;
					goto IL_0a02;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _power_xz);
					if (b != 5)
					{
						num = 72;
						break;
					}
					goto IL_0451;
				case 70:
					value.__attack_dir = _attack_dir;
					goto IL_095e;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _attack_point);
					if (b != 4)
					{
						num = 55;
						break;
					}
					goto IL_0451;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _hurt_freeze_frames);
					if (b != 10)
					{
						num = 17;
						break;
					}
					goto IL_0451;
				case 22:
					if (10 <= b)
					{
						num = 54;
						break;
					}
					goto IL_04ef;
				case 18:
					value.__sub_skill_type = _sub_skill_type;
					value.__attack_type = _attack_type;
					value.__attack_dir = _attack_dir;
					value.__attack_point = _attack_point;
					value.__power_xz = _power_xz;
					value.__power_y = _power_y;
					value.__defender_friction_acceleration = _defender_friction_acceleration;
					value.__hurt_pos_correct = _hurt_pos_correct;
					value.__attack_freeze_frames = _attack_freeze_frames;
					value.__hurt_freeze_frames = _hurt_freeze_frames;
					value.__stiff_rate = _stiff_rate;
					value.__camera_shake_id = _camera_shake_id;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 77 : 75);
					}
					else
					{
						num = 8;
					}
					break;
				case 49:
					if (11 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0bdc;
				case 80:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _attack_freeze_frames);
					if (b != 9)
					{
						num = 19;
						break;
					}
					goto IL_0451;
				case 6:
					num = ((value != null) ? 27 : 81);
					break;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackDirType>(out _attack_dir);
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_0451;
				case 29:
					if (6 <= b)
					{
						num = 76;
						break;
					}
					goto IL_0773;
				case 26:
					if (11 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0680;
				case 40:
					b2 = (byte)num3;
					num = ((b != b2) ? 83 : 6);
					break;
				case 11:
					num = ((value == null) ? 52 : 87);
					break;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackType>(out _attack_type);
					if (b != 2)
					{
						num = 61;
						break;
					}
					goto IL_0451;
				case 85:
					if (4 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0cb0;
				case 8:
					value = null;
					return;
				case 33:
					value.__attack_type = _attack_type;
					goto IL_0d83;
				case 47:
					value.__attack_dir = _attack_dir;
					goto IL_0e16;
				case 77:
					num2 = ExprUtility.Xor((-2121671537), (-2121671549));
					goto IL_0f0a;
				case 9:
					value.__hurt_freeze_frames = _hurt_freeze_frames;
					goto IL_0b7b;
				case 82:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 10;
						break;
					}
					goto IL_091b;
				case 54:
					value.__hurt_freeze_frames = _hurt_freeze_frames;
					goto IL_04ef;
				case 52:
					_sub_skill_type = (ESubSkillType)(0);
					_attack_type = (EAttackType)(0);
					_attack_dir = (EAttackDirType)(0);
					_attack_point = ExprUtility.Multiply((-1691519837), (0));
					_power_xz = default;
					_power_y = default;
					_defender_friction_acceleration = default;
					_hurt_pos_correct = default;
					_attack_freeze_frames = 0;
					_hurt_freeze_frames = 0;
					_stiff_rate = default;
					_camera_shake_id = 0;
					goto IL_064d;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _defender_friction_acceleration);
					if (b != 7)
					{
						num = 4;
						break;
					}
					goto IL_0451;
				case 57:
					if (3 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0e16;
				case 14:
					if (5 <= b)
					{
						num = 68;
						break;
					}
					goto IL_0db1;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackDirType>(out _attack_dir);
					if (b != 3)
					{
						num = 21;
						break;
					}
					goto IL_0451;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.ESubSkillType>(out _sub_skill_type);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 63;
						break;
					}
					goto IL_0451;
				case 10:
					value.__attack_point = _attack_point;
					goto IL_091b;
				case 87:
					_sub_skill_type = value.__sub_skill_type;
					_attack_type = value.__attack_type;
					_attack_dir = value.__attack_dir;
					_attack_point = value.__attack_point;
					_power_xz = value.__power_xz;
					_power_y = value.__power_y;
					_defender_friction_acceleration = value.__defender_friction_acceleration;
					_hurt_pos_correct = value.__hurt_pos_correct;
					_attack_freeze_frames = value.__attack_freeze_frames;
					_hurt_freeze_frames = value.__hurt_freeze_frames;
					_stiff_rate = value.__stiff_rate;
					_camera_shake_id = value.__camera_shake_id;
					goto IL_064d;
				case 56:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_07b0;
				case 15:
					value.__defender_friction_acceleration = _defender_friction_acceleration;
					goto IL_0411;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _hurt_pos_correct);
					if (b != 8)
					{
						num = 80;
						break;
					}
					goto IL_0451;
				case 68:
					value.__power_xz = _power_xz;
					goto IL_0db1;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _stiff_rate);
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 53;
						break;
					}
					goto IL_0451;
				case 31:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0411;
				case 86:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _power_y);
					if (b != 6)
					{
						num = 12;
						break;
					}
					goto IL_0451;
				case 74:
					if ((12) <= b)
					{
						num = 65;
						break;
					}
					return;
				case 45:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0641;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _camera_shake_id);
					if (b != (12))
					{
					}
					goto IL_0451;
				case 75:
					num2 = 12;
					goto IL_0f0a;
				case 76:
					value.__power_y = _power_y;
					goto IL_0773;
				case 66:
					value.__power_y = _power_y;
					goto IL_0b87;
				case 43:
					value.__stiff_rate = _stiff_rate;
					goto IL_0bdc;
				case 16:
					if (6 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0b87;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _power_xz);
					if (b != 5)
					{
						num = 86;
						break;
					}
					goto IL_0451;
				case 2:
					value.__sub_skill_type = _sub_skill_type;
					goto IL_0a0e;
				case 0:
					value.__camera_shake_id = _camera_shake_id;
					return;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _attack_point);
					if (b != 4)
					{
						num = 5;
						break;
					}
					goto IL_0451;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _defender_friction_acceleration);
					if (b != 7)
					{
						num = 46;
						break;
					}
					goto IL_0451;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _stiff_rate);
					if (b != 11)
					{
						num = 44;
						break;
					}
					goto IL_0451;
				case 35:
					value.__power_xz = _power_xz;
					goto IL_0641;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.ESubSkillType, cfg.skill.EAttackType, cfg.skill.EAttackDirType, int, FP, FP, FP, FP, int, int, FP, int>(out _sub_skill_type, out _attack_type, out _attack_dir, out _attack_point, out _power_xz, out _power_y, out _defender_friction_acceleration, out _hurt_pos_correct, out _attack_freeze_frames, out _sub_skill_type0, out _sub_skill_type1, out _sub_skill_type2);
					goto IL_0e8b;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.ESubSkillType>(out _sub_skill_type);
					if (b != (1))
					{
						num = 78;
						break;
					}
					goto IL_0451;
				case 20:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 71;
						break;
					}
					goto IL_0a02;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _camera_shake_id);
					_ = 12;
					goto IL_0451;
				case 83:
					num = ((b > b2) ? 51 : 11);
					break;
				case 65:
					value.__camera_shake_id = _camera_shake_id;
					return;
				case 64:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0a0e;
				case 3:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					goto IL_05b5;
				case 36:
					if (8 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0d8f;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _power_y);
					if (b != 6)
					{
						num = 30;
						break;
					}
					goto IL_0451;
				case 79:
					if (9 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0391;
				case 24:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0d83;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _hurt_pos_correct);
					if (b != 8)
					{
						num = 67;
						break;
					}
					goto IL_0451;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _hurt_freeze_frames);
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 23;
						break;
					}
					goto IL_0451;
				case 41:
					value.__attack_point = _attack_point;
					goto IL_0cb0;
				case 58:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_0b7b;
				case 13:
					{
						value.__hurt_pos_correct = _hurt_pos_correct;
						goto IL_0d8f;
					}
					IL_0773:
					num = 31;
					break;
					IL_05b5:
					num = 69;
					break;
					IL_0d8f:
					num = 79;
					break;
					IL_0bdc:
					num = 74;
					break;
					IL_095e:
					num = 82;
					break;
					IL_090f:
					num = 18;
					break;
					IL_0a0e:
					num = 24;
					break;
					IL_0b87:
					num = 3;
					break;
					IL_0664:
					num = 62;
					break;
					IL_0641:
					num = 16;
					break;
					IL_04ef:
					num = 49;
					break;
					IL_0451:
					num = 42;
					break;
					IL_0411:
					num = 36;
					break;
					IL_0db1:
					num = 29;
					break;
					IL_0a02:
					num = 56;
					break;
					IL_064d:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 73 : 39);
						break;
					}
					goto IL_0451;
					IL_0391:
					num = 58;
					break;
					IL_0680:
					num = 25;
					break;
					IL_091b:
					num = 45;
					break;
					IL_0b7b:
					num = 26;
					break;
					IL_0f0a:
					num3 = num2;
					num = 40;
					break;
					IL_0e16:
					num = 85;
					break;
					IL_0d83:
					num = 57;
					break;
					IL_0cb0:
					num = 14;
					break;
					IL_0e8b:
					num = 34;
					break;
					IL_07b0:
					num = 37;
					break;
					IL_03aa:
					num = 22;
					break;
				}
			}
		}

		public void Copy(CSubSkillParam other)
		{
			((CSubSkillParam)(this)).SubSkillType = (cfg.skill.ESubSkillType)((int)((CSubSkillParam)(other)).SubSkillType);
			((CSubSkillParam)(this)).AttackType = (cfg.skill.EAttackType)((int)((CSubSkillParam)(other)).AttackType);
			((CSubSkillParam)(this)).AttackDir = (cfg.skill.EAttackDirType)((int)((CSubSkillParam)(other)).AttackDir);
			((CSubSkillParam)(this)).AttackPoint = (((CSubSkillParam)(other)).AttackPoint);
			((CSubSkillParam)(this)).PowerXz = (((CSubSkillParam)(other)).PowerXz);
			((CSubSkillParam)(this)).PowerY = (((CSubSkillParam)(other)).PowerY);
			((CSubSkillParam)(this)).DefenderFrictionAcceleration = (((CSubSkillParam)(other)).DefenderFrictionAcceleration);
			((CSubSkillParam)(this)).HurtPosCorrect = (((CSubSkillParam)(other)).HurtPosCorrect);
			((CSubSkillParam)(this)).AttackFreezeFrames = (((CSubSkillParam)(other)).AttackFreezeFrames);
			((CSubSkillParam)(this)).HurtFreezeFrames = (((CSubSkillParam)(other)).HurtFreezeFrames);
			((CSubSkillParam)(this)).StiffRate = (((CSubSkillParam)(other)).StiffRate);
			((CSubSkillParam)(this)).CameraShakeId = (((CSubSkillParam)(other)).CameraShakeId);
		}

		public void SetSubSkillType(ESubSkillType value)
		{
			((CSubSkillParam)(this)).SubSkillType = (cfg.skill.ESubSkillType)((int)value);
		}

		public void SetAttackType(EAttackType value)
		{
			((CSubSkillParam)(this)).AttackType = (cfg.skill.EAttackType)((int)value);
		}

		public void SetAttackDir(EAttackDirType value)
		{
			((CSubSkillParam)(this)).AttackDir = (cfg.skill.EAttackDirType)((int)value);
		}

		public void SetAttackPoint(int value)
		{
			((CSubSkillParam)(this)).AttackPoint = (value);
		}

		public void SetPowerXz(FP value)
		{
			((CSubSkillParam)(this)).PowerXz = (value);
		}

		public void SetPowerY(FP value)
		{
			((CSubSkillParam)(this)).PowerY = (value);
		}

		public void SetDefenderFrictionAcceleration(FP value)
		{
			((CSubSkillParam)(this)).DefenderFrictionAcceleration = (value);
		}

		public void SetHurtPosCorrect(FP value)
		{
			((CSubSkillParam)(this)).HurtPosCorrect = (value);
		}

		public void SetAttackFreezeFrames(int value)
		{
			((CSubSkillParam)(this)).AttackFreezeFrames = (value);
		}

		public void SetHurtFreezeFrames(int value)
		{
			((CSubSkillParam)(this)).HurtFreezeFrames = (value);
		}

		public void SetStiffRate(FP value)
		{
			((CSubSkillParam)(this)).StiffRate = (value);
		}

		public void SetCameraShakeId(int value)
		{
			((CSubSkillParam)(this)).CameraShakeId = (value);
		}
	}
}
