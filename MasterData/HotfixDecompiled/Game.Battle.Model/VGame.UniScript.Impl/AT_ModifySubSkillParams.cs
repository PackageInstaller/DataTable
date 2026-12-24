namespace VGame.UniScript.Impl
{
	[Name("修改技能参数", 0)]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class AT_ModifySubSkillParams : SimpleTask, IMemoryPackable<AT_ModifySubSkillParams>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_ModifySubSkillParamsFormatter : MemoryPackFormatter<AT_ModifySubSkillParams>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ModifySubSkillParams value)
			{
				AT_ModifySubSkillParams.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ModifySubSkillParams value)
			{
				AT_ModifySubSkillParams.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("isDefender")]
		[MemoryPackOrder(0)]
		public bool isDefender;

		[fsSerializeAs("modifyskillTag")]
		[MemoryPackOrder(1)]
		public bool modifyskillTag;

		[fsSerializeAs("SkillTag")]
		[MemoryPackOrder(2)]
		public cfg.skill.ESkillBindType SkillTag;

		[fsSerializeAs("modifyChangeDefTypes")]
		[MemoryPackOrder(3)]
		public bool modifyChangeDefTypes;

		[fsSerializeAs("ChangeDefTypes")]
		[MemoryPackOrder(4)]
		public int[] ChangeDefTypes = Array.Empty<int>();

		[fsSerializeAs("modifyDodgeTypes")]
		[MemoryPackOrder(5)]
		public bool modifyDodgeTypes;

		[fsSerializeAs("DodgeTypes")]
		[MemoryPackOrder(6)]
		public cfg.skill.EDodgeType[] DodgeTypes = Array.Empty<cfg.skill.EDodgeType>();

		[fsSerializeAs("modifyBreakParryTimes")]
		[MemoryPackOrder(7)]
		public bool modifyBreakParryTimes;

		[fsSerializeAs("BreakParryTimes")]
		[MemoryPackOrder(8)]
		public int BreakParryTimes;

		[fsSerializeAs("modifyMoveType")]
		[MemoryPackOrder(9)]
		public bool modifyMoveType;

		[fsSerializeAs("MoveType")]
		[MemoryPackOrder(10)]
		public cfg.skill.EMoveType MoveType;

		[fsSerializeAs("modifyEffectAngleX")]
		[MemoryPackOrder(11)]
		public bool modifyEffectAngleX;

		[fsSerializeAs("EffectAngleX")]
		[MemoryPackOrder(12)]
		public int EffectAngleX;

		[fsSerializeAs("modifyEffectAngleY")]
		[MemoryPackOrder(13)]
		public bool modifyEffectAngleY;

		[fsSerializeAs("EffectAngleY")]
		[MemoryPackOrder(14)]
		public int EffectAngleY;

		[fsSerializeAs("modifyEffectAngleZ")]
		[MemoryPackOrder(15)]
		public bool modifyEffectAngleZ;

		[fsSerializeAs("EffectAngleZ")]
		[MemoryPackOrder(16)]
		public int EffectAngleZ;

		[fsSerializeAs("modifyDmgType")]
		[MemoryPackOrder(88)]
		public bool modifyDmgType;

		[fsSerializeAs("DmgType")]
		[MemoryPackOrder(89)]
		public int DmgType;

		[fsSerializeAs("modifyDmgPerHit")]
		[MemoryPackOrder(17)]
		public bool modifyDmgPerHit;

		[fsSerializeAs("DmgPerHit")]
		[MemoryPackOrder(18)]
		public int DmgPerHit = 100;

		[fsSerializeAs("em1")]
		[MemoryPackOrder(19)]
		public bool enableModify0 = (byte)(1) != 0;

		[fsSerializeAs("modifySubSkillType")]
		[MemoryPackOrder(20)]
		public bool modifySubSkillType;

		[fsSerializeAs("SubSkillType")]
		[MemoryPackOrder(21)]
		public cfg.skill.ESubSkillType SubSkillType;

		[fsSerializeAs("modifyAttackType")]
		[MemoryPackOrder(22)]
		public bool modifyAttackType;

		[fsSerializeAs("AttackType")]
		[MemoryPackOrder(23)]
		public cfg.skill.EAttackType AttackType;

		[fsSerializeAs("modifyAttackDir")]
		[MemoryPackOrder(24)]
		public bool modifyAttackDir;

		[fsSerializeAs("AttackDir")]
		[MemoryPackOrder(25)]
		public cfg.skill.EAttackDirType AttackDir;

		[fsSerializeAs("modifyAttackPoint")]
		[MemoryPackOrder(26)]
		public bool modifyAttackPoint;

		[fsSerializeAs("AttackPoint")]
		[MemoryPackOrder(27)]
		public int AttackPoint;

		[fsSerializeAs("modifyPowerXz")]
		[MemoryPackOrder(28)]
		public bool modifyPowerXz;

		[fsSerializeAs("PowerXz")]
		[MemoryPackOrder(29)]
		public int PowerXz;

		[fsSerializeAs("modifyPowerY")]
		[MemoryPackOrder(30)]
		public bool modifyPowerY;

		[fsSerializeAs("PowerY")]
		[MemoryPackOrder(31)]
		public int PowerY;

		[fsSerializeAs("modifyAttackFreezeFrames")]
		[MemoryPackOrder(32)]
		public bool modifyAttackFreezeFrames;

		[fsSerializeAs("AttackFreezeFrames")]
		[MemoryPackOrder(33)]
		public int AttackFreezeFrames;

		[fsSerializeAs("modifyHurtFreezeFrames")]
		[MemoryPackOrder(34)]
		public bool modifyHurtFreezeFrames;

		[fsSerializeAs("HurtFreezeFrames")]
		[MemoryPackOrder(35)]
		public int HurtFreezeFrames;

		[fsSerializeAs("modifyDefenderFrictionAcceleration")]
		[MemoryPackOrder(36)]
		public bool modifyDefenderFrictionAcceleration;

		[fsSerializeAs("DefenderFrictionAcceleration")]
		[MemoryPackOrder(37)]
		public int DefenderFrictionAcceleration;

		[fsSerializeAs("modifyCameraShakeId")]
		[MemoryPackOrder(38)]
		public bool modifyCameraShakeId;

		[fsSerializeAs("CameraShakeId")]
		[MemoryPackOrder(39)]
		public int CameraShakeId;

		[fsSerializeAs("modifyHurtPosCorrect")]
		[MemoryPackOrder(40)]
		public bool modifyHurtPosCorrect;

		[fsSerializeAs("HurtPosCorrect")]
		[MemoryPackOrder(41)]
		public FP HurtPosCorrect;

		[fsSerializeAs("em2")]
		[MemoryPackOrder(42)]
		public bool enableModify1 = (byte)(1) != 0;

		[fsSerializeAs("modifySubSkillType2")]
		[MemoryPackOrder(43)]
		public bool modifySubSkillType2;

		[fsSerializeAs("SubSkillType2")]
		[MemoryPackOrder(44)]
		public cfg.skill.ESubSkillType SubSkillType2;

		[fsSerializeAs("modifyAttackType2")]
		[MemoryPackOrder(45)]
		public bool modifyAttackType2;

		[fsSerializeAs("AttackType2")]
		[MemoryPackOrder(46)]
		public cfg.skill.EAttackType AttackType2;

		[fsSerializeAs("modifyAttackDir2")]
		[MemoryPackOrder(47)]
		public bool modifyAttackDir2;

		[fsSerializeAs("AttackDir2")]
		[MemoryPackOrder(48)]
		public cfg.skill.EAttackDirType AttackDir2;

		[fsSerializeAs("modifyAttackPoint2")]
		[MemoryPackOrder(49)]
		public bool modifyAttackPoint2;

		[fsSerializeAs("AttackPoint2")]
		[MemoryPackOrder(50)]
		public int AttackPoint2;

		[fsSerializeAs("modifyPowerXz2")]
		[MemoryPackOrder(51)]
		public bool modifyPowerXz2;

		[fsSerializeAs("PowerXz2")]
		[MemoryPackOrder(52)]
		public int PowerXz2;

		[fsSerializeAs("modifyPowerY2")]
		[MemoryPackOrder(53)]
		public bool modifyPowerY2;

		[fsSerializeAs("PowerY2")]
		[MemoryPackOrder(54)]
		public int PowerY2;

		[fsSerializeAs("modifyAttackFreezeFrames2")]
		[MemoryPackOrder(55)]
		public bool modifyAttackFreezeFrames2;

		[fsSerializeAs("AttackFreezeFrames2")]
		[MemoryPackOrder(56)]
		public int AttackFreezeFrames2;

		[fsSerializeAs("modifyHurtFreezeFrames2")]
		[MemoryPackOrder(57)]
		public bool modifyHurtFreezeFrames2;

		[fsSerializeAs("HurtFreezeFrames2")]
		[MemoryPackOrder(58)]
		public int HurtFreezeFrames2;

		[fsSerializeAs("modifyDefenderFrictionAcceleration2")]
		[MemoryPackOrder(59)]
		public bool modifyDefenderFrictionAcceleration2;

		[fsSerializeAs("DefenderFrictionAcceleration2")]
		[MemoryPackOrder(60)]
		public int DefenderFrictionAcceleration2;

		[fsSerializeAs("modifyCameraShakeId2")]
		[MemoryPackOrder(61)]
		public bool modifyCameraShakeId2;

		[fsSerializeAs("CameraShakeId2")]
		[MemoryPackOrder(62)]
		public int CameraShakeId2;

		[fsSerializeAs("modifyHurtPosCorrect2")]
		[MemoryPackOrder(63)]
		public bool modifyHurtPosCorrect2;

		[fsSerializeAs("HurtPosCorrect2")]
		[MemoryPackOrder(64)]
		public FP HurtPosCorrect2;

		[fsSerializeAs("em3")]
		[MemoryPackOrder(65)]
		public bool enableModify2;

		[fsSerializeAs("modifySubSkillType3")]
		[MemoryPackOrder(66)]
		public bool modifySubSkillType3;

		[fsSerializeAs("SubSkillType3")]
		[MemoryPackOrder(67)]
		public cfg.skill.ESubSkillType SubSkillType3;

		[fsSerializeAs("modifyAttackType3")]
		[MemoryPackOrder(68)]
		public bool modifyAttackType3;

		[fsSerializeAs("AttackType3")]
		[MemoryPackOrder(69)]
		public cfg.skill.EAttackType AttackType3;

		[fsSerializeAs("modifyAttackDir3")]
		[MemoryPackOrder(70)]
		public bool modifyAttackDir3;

		[fsSerializeAs("AttackDir3")]
		[MemoryPackOrder(71)]
		public cfg.skill.EAttackDirType AttackDir3;

		[fsSerializeAs("modifyAttackPoint3")]
		[MemoryPackOrder(72)]
		public bool modifyAttackPoint3;

		[fsSerializeAs("AttackPoint3")]
		[MemoryPackOrder(73)]
		public int AttackPoint3;

		[fsSerializeAs("modifyPowerXz3")]
		[MemoryPackOrder(74)]
		public bool modifyPowerXz3;

		[fsSerializeAs("PowerXz3")]
		[MemoryPackOrder(75)]
		public int PowerXz3;

		[fsSerializeAs("modifyPowerY3")]
		[MemoryPackOrder(76)]
		public bool modifyPowerY3;

		[fsSerializeAs("PowerY3")]
		[MemoryPackOrder(77)]
		public int PowerY3;

		[fsSerializeAs("modifyAttackFreezeFrames3")]
		[MemoryPackOrder(78)]
		public bool modifyAttackFreezeFrames3;

		[fsSerializeAs("AttackFreezeFrames3")]
		[MemoryPackOrder(79)]
		public int AttackFreezeFrames3;

		[fsSerializeAs("modifyHurtFreezeFrames3")]
		[MemoryPackOrder(80)]
		public bool modifyHurtFreezeFrames3;

		[fsSerializeAs("HurtFreezeFrames3")]
		[MemoryPackOrder(81)]
		public int HurtFreezeFrames3;

		[fsSerializeAs("modifyDefenderFrictionAcceleration3")]
		[MemoryPackOrder(82)]
		public bool modifyDefenderFrictionAcceleration3;

		[fsSerializeAs("DefenderFrictionAcceleration3")]
		[MemoryPackOrder(83)]
		public int DefenderFrictionAcceleration3;

		[fsSerializeAs("modifyCameraShakeId3")]
		[MemoryPackOrder(84)]
		public bool modifyCameraShakeId3;

		[fsSerializeAs("CameraShakeId3")]
		[MemoryPackOrder(85)]
		public int CameraShakeId3;

		[fsSerializeAs("modifyHurtPosCorrect3")]
		[MemoryPackOrder(86)]
		public bool modifyHurtPosCorrect3;

		[fsSerializeAs("HurtPosCorrect3")]
		[MemoryPackOrder(87)]
		public FP HurtPosCorrect3;

		static AT_ModifySubSkillParams()
		{
			AT_ModifySubSkillParams.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2284_default;
			__obf_state_2284_7:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.skill.ESkillBindType>())
				{
					goto __obf_state_2284_19;
				}
				goto IL_012b;
			__obf_state_2284_17:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.skill.ESubSkillType>())
				{
					goto __obf_state_2284_14;
				}
				goto IL_00f0;
			__obf_state_2284_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ModifySubSkillParams[]>)(new ArrayFormatter<AT_ModifySubSkillParams>()));
				goto IL_0075;
			__obf_state_2284_13:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.skill.EAttackDirType>())
				{
					goto __obf_state_2284_2;
				}
				return;
			__obf_state_2284_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<int[]>)(new ArrayFormatter<int>()));
				goto IL_026e;
			__obf_state_2284_18:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.skill.EMoveType>)(new UnmanagedFormatter<cfg.skill.EMoveType>()));
				goto IL_01d1;
			__obf_state_2284_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ModifySubSkillParams>)(new AT_ModifySubSkillParamsFormatter()));
				goto IL_00e5;
			__obf_state_2284_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ModifySubSkillParams>())
				{
					goto __obf_state_2284_5;
				}
				goto IL_00e5;
			__obf_state_2284_0:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.skill.EDodgeType[]>())
				{
					goto __obf_state_2284_6;
				}
				goto IL_01f2;
			__obf_state_2284_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.skill.EDodgeType[]>)(new ArrayFormatter<cfg.skill.EDodgeType>()));
				goto IL_01f2;
			__obf_state_2284_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.skill.EAttackDirType>)(new UnmanagedFormatter<cfg.skill.EAttackDirType>()));
				return;
			__obf_state_2284_16:
				if (!MemoryPackFormatterProvider.IsRegistered<int[]>())
				{
					goto __obf_state_2284_3;
				}
				goto IL_026e;
			__obf_state_2284_11:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.skill.EAttackType>)(new UnmanagedFormatter<cfg.skill.EAttackType>()));
				goto IL_028d;
			__obf_state_2284_15:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.skill.EAttackType>())
				{
					goto __obf_state_2284_11;
				}
				goto IL_028d;
			__obf_state_2284_14:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.skill.ESubSkillType>)(new UnmanagedFormatter<cfg.skill.ESubSkillType>()));
				goto IL_00f0;
			__obf_state_2284_8:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.skill.EDodgeType>())
				{
					goto __obf_state_2284_1;
				}
				goto IL_01e7;
			__obf_state_2284_12:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ModifySubSkillParams[]>())
				{
					goto __obf_state_2284_9;
				}
				goto IL_0075;
			__obf_state_2284_10:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.skill.EMoveType>())
				{
					goto __obf_state_2284_18;
				}
				goto IL_01d1;
			__obf_state_2284_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.skill.EDodgeType>)(new UnmanagedFormatter<cfg.skill.EDodgeType>()));
				goto IL_01e7;
			__obf_state_2284_19:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.skill.ESkillBindType>)(new UnmanagedFormatter<cfg.skill.ESkillBindType>()));
					goto IL_012b;
				}
			IL_01e7:
				goto __obf_state_2284_10;
			IL_0075:
				goto __obf_state_2284_7;
			IL_028d:
				goto __obf_state_2284_13;
			IL_012b:
				goto __obf_state_2284_16;
			IL_01f2:
				goto __obf_state_2284_8;
			IL_00f0:
				goto __obf_state_2284_15;
			IL_00e5:
				goto __obf_state_2284_12;
			IL_01d1:
				goto __obf_state_2284_17;
			IL_026e:
				goto __obf_state_2284_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ModifySubSkillParams? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Multiply((1411663061), (-10385297)) : (91));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.isDefender, in value.modifyskillTag, in value.SkillTag, in value.modifyChangeDefTypes);
			writer.WriteUnmanagedArray(value.ChangeDefTypes);
			writer.WriteUnmanaged(in value.modifyDodgeTypes);
			writer.WriteUnmanagedArray(value.DodgeTypes);
			writer.WriteUnmanaged(in value.modifyBreakParryTimes, in value.BreakParryTimes, in value.modifyMoveType, in value.MoveType, in value.modifyEffectAngleX, in value.EffectAngleX, in value.modifyEffectAngleY, in value.EffectAngleY, in value.modifyEffectAngleZ, in value.EffectAngleZ, in value.modifyDmgPerHit, in value.DmgPerHit, in value.enableModify0, in value.modifySubSkillType, in value.SubSkillType);
			writer.WriteUnmanaged(in value.modifyAttackType, in value.AttackType, in value.modifyAttackDir, in value.AttackDir, in value.modifyAttackPoint, in value.AttackPoint, in value.modifyPowerXz, in value.PowerXz, in value.modifyPowerY, in value.PowerY, in value.modifyAttackFreezeFrames, in value.AttackFreezeFrames, in value.modifyHurtFreezeFrames, in value.HurtFreezeFrames, in value.modifyDefenderFrictionAcceleration);
			writer.WriteUnmanaged(in value.DefenderFrictionAcceleration, in value.modifyCameraShakeId, in value.CameraShakeId, in value.modifyHurtPosCorrect, in value.HurtPosCorrect, in value.enableModify1, in value.modifySubSkillType2, in value.SubSkillType2, in value.modifyAttackType2, in value.AttackType2, in value.modifyAttackDir2, in value.AttackDir2, in value.modifyAttackPoint2, in value.AttackPoint2, in value.modifyPowerXz2);
			writer.WriteUnmanaged(in value.PowerXz2, in value.modifyPowerY2, in value.PowerY2, in value.modifyAttackFreezeFrames2, in value.AttackFreezeFrames2, in value.modifyHurtFreezeFrames2, in value.HurtFreezeFrames2, in value.modifyDefenderFrictionAcceleration2, in value.DefenderFrictionAcceleration2, in value.modifyCameraShakeId2, in value.CameraShakeId2, in value.modifyHurtPosCorrect2, in value.HurtPosCorrect2, in value.enableModify2, in value.modifySubSkillType3);
			writer.WriteUnmanaged(in value.SubSkillType3, in value.modifyAttackType3, in value.AttackType3, in value.modifyAttackDir3, in value.AttackDir3, in value.modifyAttackPoint3, in value.AttackPoint3, in value.modifyPowerXz3, in value.PowerXz3, in value.modifyPowerY3, in value.PowerY3, in value.modifyAttackFreezeFrames3, in value.AttackFreezeFrames3, in value.modifyHurtFreezeFrames3, in value.HurtFreezeFrames3);
			writer.WriteUnmanaged(in value.modifyDefenderFrictionAcceleration3, in value.DefenderFrictionAcceleration3, in value.modifyCameraShakeId3, in value.CameraShakeId3, in value.modifyHurtPosCorrect3, in value.HurtPosCorrect3, in value.modifyDmgType, in value.DmgType);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ModifySubSkillParams? value)
		{
			int num = 43;
			int cameraShakeId2 = default;
			byte b = default;
			bool flag18 = default;
			bool flag28 = default;
			int powerXz2 = default;
			int defenderFrictionAcceleration2 = default;
			int attackPoint = default;
			cfg.skill.ESubSkillType subSkillType = default;
			bool flag9 = default;
			int hurtFreezeFrames = default;
			int attackFreezeFrames3 = default;
			bool flag20 = default;
			bool flag37 = default;
			bool flag17 = default;
			cfg.skill.EAttackDirType attackDir2 = default;
			bool flag25 = default;
			bool flag5 = default;
			bool flag29 = default;
			bool flag42 = default;
			bool flag7 = default;
			bool flag30 = default;
			int powerY = default;
			int attackFreezeFrames = default;
			int effectAngleY = default;
			bool flag32 = default;
			bool flag26 = default;
			bool flag40 = default;
			bool flag22 = default;
			bool flag10 = default;
			bool isUserDisabled = default;
			bool flag6 = default;
			cfg.skill.ESkillBindType skillTag = default;
			bool flag2 = default;
			int[] changeDefTypes = default;
			bool flag11 = default;
			cfg.skill.EDodgeType[] dodgeTypes = default;
			bool flag41 = default;
			int breakParryTimes = default;
			cfg.skill.EMoveType moveType = default;
			bool flag31 = default;
			int effectAngleX = default;
			bool flag36 = default;
			int effectAngleZ = default;
			bool flag15 = default;
			int dmgPerHit = default;
			bool flag8 = default;
			bool flag38 = default;
			cfg.skill.EAttackType attackType2 = default;
			bool flag39 = default;
			cfg.skill.EAttackDirType attackDir3 = default;
			int attackPoint3 = default;
			bool flag43 = default;
			int powerXz3 = default;
			int powerY3 = default;
			bool flag27 = default;
			int hurtFreezeFrames2 = default;
			bool flag16 = default;
			bool flag44 = default;
			bool flag12 = default;
			FP hurtPosCorrect = default;
			cfg.skill.ESubSkillType subSkillType2 = default;
			bool flag19 = default;
			cfg.skill.EAttackType attackType = default;
			bool flag35 = default;
			bool flag21 = default;
			int powerXz = default;
			bool flag14 = default;
			int attackFreezeFrames2 = default;
			bool flag = default;
			bool flag4 = default;
			int defenderFrictionAcceleration = default;
			bool flag45 = default;
			int cameraShakeId = default;
			FP hurtPosCorrect3 = default;
			bool flag33 = default;
			cfg.skill.ESubSkillType subSkillType3 = default;
			bool flag23 = default;
			cfg.skill.EAttackType attackType3 = default;
			cfg.skill.EAttackDirType attackDir = default;
			bool flag3 = default;
			int attackPoint2 = default;
			bool flag13 = default;
			bool flag24 = default;
			int powerY2 = default;
			bool flag46 = default;
			int hurtFreezeFrames3 = default;
			int defenderFrictionAcceleration3 = default;
			bool flag47 = default;
			int cameraShakeId3 = default;
			FP hurtPosCorrect2 = default;
			bool flag34 = default;
			int dmgType = default;
			AT_ModifySubSkillParams aT_ModifySubSkillParams = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 257:
					value.CameraShakeId = cameraShakeId2;
					goto IL_382c;
				case 418:
					if (56 <= b)
					{
						num = 340;
						break;
					}
					goto IL_5eb7;
				case 149:
					if ((1) <= b)
					{
						num = 527;
						break;
					}
					goto IL_3e6c;
				case 154:
					value.enableModify0 = flag18;
					goto IL_5e88;
				case 355:
					value.modifyDefenderFrictionAcceleration3 = flag28;
					goto IL_6842;
				case 251:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out powerXz2);
					if (b != 77)
					{
						num = 265;
						break;
					}
					goto IL_1c56;
				case 126:
					value.DefenderFrictionAcceleration = defenderFrictionAcceleration2;
					goto IL_35ce;
				case 482:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out attackPoint);
					if (b != ExprUtility.Add((582985239), (-582985187)))
					{
						num = 315;
						break;
					}
					goto IL_1c56;
				case 294:
					if (45 <= b)
					{
						num = 356;
						break;
					}
					goto IL_1f55;
				case 201:
					if (58 <= b)
					{
						num = 42;
						break;
					}
					goto IL_4938;
				case 502:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.ESubSkillType>(out subSkillType);
					if (b != 23)
					{
						num = 14;
						break;
					}
					goto IL_1c56;
				case 486:
					value.modifyHurtPosCorrect3 = flag9;
					goto IL_5d96;
				case 210:
					value.HurtFreezeFrames2 = hurtFreezeFrames;
					goto IL_69fc;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out attackFreezeFrames3);
					if (b != (0x7C58273A ^ 2086152043))
					{
						num = 0;
						break;
					}
					goto IL_1c56;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag20);
					if (b != 11)
					{
						num = 438;
						break;
					}
					goto IL_1c56;
				case 240:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag37);
					if (b != 72)
					{
						num = 80;
						break;
					}
					goto IL_1c56;
				case 261:
					if (7 <= b)
					{
						num = 279;
						break;
					}
					goto IL_30ba;
				case 485:
					value.modifyAttackFreezeFrames = flag17;
					goto IL_519f;
				case 532:
					value.AttackDir2 = attackDir2;
					goto IL_527f;
				case 420:
					if (69 <= b)
					{
						num = 303;
						break;
					}
					goto IL_6031;
				case 95:
					value.modifyAttackFreezeFrames3 = flag25;
					goto IL_35da;
				case 192:
					value.enableModify2 = flag5;
					goto IL_3356;
				case 280:
					if (28 <= b)
					{
						num = 179;
						break;
					}
					goto IL_3eed;
				case 466:
					if (55 <= b)
					{
						num = 195;
						break;
					}
					goto IL_36bb;
				case 417:
					if (69 <= b)
					{
						num = 173;
						break;
					}
					goto IL_30d2;
				case 12:
					value.modifyHurtPosCorrect3 = flag9;
					goto IL_2c99;
				case 151:
					value.modifyAttackPoint2 = flag29;
					goto IL_5d0a;
				case 531:
					if (90 <= b)
					{
						num = 500;
						break;
					}
					goto IL_1451;
				case 179:
					value.modifyAttackPoint = flag42;
					goto IL_3eed;
				case 246:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag42);
					if (b != 28)
					{
						num = 26;
						break;
					}
					goto IL_1c56;
				case 461:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag7);
					if (b != (44))
					{
						num = 159;
						break;
					}
					goto IL_1c56;
				case 333:
					if (ExprUtility.Multiply((-1623632489), (-1807565381)) <= b)
					{
						num = 3;
						break;
					}
					goto IL_669a;
				case 402:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag30);
					if (b != 32)
					{
						num = 182;
						break;
					}
					goto IL_1c56;
				case 340:
					value.PowerY2 = powerY;
					goto IL_5eb7;
				case 16:
					value.modifyAttackPoint = flag42;
					goto IL_1b7b;
				case 188:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out attackFreezeFrames);
					if (b != 35)
					{
						num = 67;
						break;
					}
					goto IL_1c56;
				case 553:
					if (51 <= b)
					{
						num = 151;
						break;
					}
					goto IL_5d0a;
				case 193:
					if (ExprUtility.Multiply((1411663061), (-10385297)) <= b)
					{
						num = 552;
						break;
					}
					goto IL_2dd3;
				case 357:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out effectAngleY);
					if (b != 16)
					{
						num = 212;
						break;
					}
					goto IL_1c56;
				case 117:
					value.modifyEffectAngleY = flag32;
					goto IL_1c8e;
				case 158:
					if (52 <= b)
					{
						num = 249;
						break;
					}
					goto IL_18c0;
				case 2:
					if (value != null)
					{
						goto IL_2a76;
					}
					goto IL_5c8f;
				case 447:
					if (28 <= b)
					{
						num = 16;
						break;
					}
					goto IL_1b7b;
				case 139:
					value.SubSkillType = subSkillType;
					goto IL_2276;
				case 218:
					if (60 <= b)
					{
						num = 210;
						break;
					}
					goto IL_69fc;
				case 399:
					if ((44) <= b)
					{
						num = 561;
						break;
					}
					goto IL_359c;
				case 535:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag26);
					if (b != 55)
					{
						num = 337;
						break;
					}
					goto IL_1c56;
				case 328:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag7);
					if (b != ExprUtility.Xor((-1719841873), (-1719841917)))
					{
						num = 409;
						break;
					}
					goto IL_1c56;
				case 155:
					if (ExprUtility.Xor((2086151994), (2086152043)) <= b)
					{
						num = 490;
						break;
					}
					goto IL_2b0e;
				case 562:
					if (11 <= b)
					{
						num = 394;
						break;
					}
					goto IL_45b4;
				case 366:
					if (ExprUtility.Add((982239153), (-982239091)) <= b)
					{
						num = 413;
						break;
					}
					goto IL_439d;
				case 130:
					if (18 <= b)
					{
						num = 494;
						break;
					}
					goto IL_2f8a;
				case 146:
					value.modifyskillTag = flag40;
					goto IL_0b8d;
				case 148:
					if (ExprUtility.Xor((-1379296056), (-1379296121)) <= b)
					{
						num = 72;
						break;
					}
					goto IL_0c51;
				case 317:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag22);
					if (b != 65)
					{
						num = 419;
						break;
					}
					goto IL_1c56;
				case 84:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackDirType>(out attackDir2);
					if (b != 50)
					{
						num = 564;
						break;
					}
					goto IL_1c56;
				case 356:
					value.modifySubSkillType2 = flag10;
					goto IL_1f55;
				case 341:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool, cfg.skill.ESkillBindType, bool>(out isUserDisabled, out flag6, out flag40, out skillTag, out flag2);
					changeDefTypes = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanagedArray<int>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag11);
					dodgeTypes = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanagedArray<cfg.skill.EDodgeType>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, bool, cfg.skill.EMoveType, bool, int, bool, int, bool, int, bool, int, bool, bool, cfg.skill.ESubSkillType>(out flag41, out breakParryTimes, out flag20, out moveType, out flag31, out effectAngleX, out flag32, out effectAngleY, out flag36, out flag410, out flag411, out flag412, out flag413, out flag414, out flag415);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, cfg.skill.EAttackType, bool, cfg.skill.EAttackDirType, bool, int, bool, int, bool, int, bool, int, bool, int, bool>(out flag38, out attackType2, out flag39, out attackDir3, out flag42, out attackPoint3, out flag43, out powerXz3, out flag30, out flag380, out flag381, out flag382, out flag383, out flag384, out flag385);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, int, bool, FP, bool, bool, cfg.skill.ESubSkillType, bool, cfg.skill.EAttackType, bool, cfg.skill.EAttackDirType, bool, int, bool>(out defenderFrictionAcceleration2, out flag44, out cameraShakeId2, out flag12, out hurtPosCorrect, out flag7, out flag10, out subSkillType2, out flag19, out defenderFrictionAcceleration20, out defenderFrictionAcceleration21, out defenderFrictionAcceleration22, out defenderFrictionAcceleration23, out defenderFrictionAcceleration24, out defenderFrictionAcceleration25);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, int, bool, int, bool, int, bool, int, bool, int, bool, FP, bool, bool>(out powerXz, out flag26, out powerY, out flag14, out attackFreezeFrames2, out flag, out hurtFreezeFrames, out flag4, out defenderFrictionAcceleration, out powerXz0, out powerXz1, out powerXz2, out powerXz3, out powerXz4, out powerXz5);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.ESubSkillType, bool, cfg.skill.EAttackType, bool, cfg.skill.EAttackDirType, bool, int, bool, int, bool, int, bool, int, bool, int>(out subSkillType3, out flag23, out attackType3, out flag37, out attackDir, out flag3, out attackPoint2, out flag13, out powerXz2, out subSkillType30, out subSkillType31, out subSkillType32, out subSkillType33, out subSkillType34, out subSkillType35);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, bool, int, bool, FP, bool, int>(out flag28, out defenderFrictionAcceleration3, out flag47, out cameraShakeId3, out flag9, out hurtPosCorrect2, out flag34, out dmgType);
					goto IL_5c8f;
				case 456:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag26);
					if (b != 55)
					{
						num = 411;
						break;
					}
					goto IL_1c56;
				case 561:
					value.enableModify1 = flag7;
					goto IL_359c;
				case 311:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out effectAngleY);
					if (b != 16)
					{
						num = 404;
						break;
					}
					goto IL_1c56;
				case 303:
					value.SubSkillType3 = subSkillType3;
					goto IL_6031;
				case 20:
					if (34 <= b)
					{
						num = 485;
						break;
					}
					goto IL_519f;
				case 463:
					if (90 <= b)
					{
						num = 177;
						break;
					}
					goto IL_1f61;
				case 230:
					if (37 <= b)
					{
						num = 253;
						break;
					}
					goto IL_3e37;
				case 459:
					if (32 <= b)
					{
						num = 215;
						break;
					}
					goto IL_660f;
				case 205:
					if (36 <= b)
					{
						num = 255;
						break;
					}
					goto IL_1fdf;
				case 195:
					value.modifyPowerY2 = flag26;
					goto IL_36bb;
				case 101:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag21);
					if (b != (53))
					{
						num = 256;
						break;
					}
					goto IL_1c56;
				case 270:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 5)
					{
						num = 40;
						break;
					}
					goto IL_1c56;
				case 401:
					if (19 <= b)
					{
						num = 556;
						break;
					}
					goto IL_65b7;
				case 295:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag47);
					if (b != 86)
					{
						num = 125;
						break;
					}
					goto IL_1c56;
				case 415:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out effectAngleZ);
					if (b != 18)
					{
						num = 94;
						break;
					}
					goto IL_1c56;
				case 164:
					value.CameraShakeId3 = cameraShakeId3;
					goto IL_1a00;
				case 54:
					if ((12) <= b)
					{
						num = 9;
						break;
					}
					goto IL_66d4;
				case 324:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out powerXz2);
					if (b != 77)
					{
						num = 472;
						break;
					}
					goto IL_1c56;
				case 455:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out hurtFreezeFrames3);
					if (b != 83)
					{
						num = 441;
						break;
					}
					goto IL_1c56;
				case 554:
					value.HurtFreezeFrames3 = hurtFreezeFrames3;
					goto IL_1b87;
				case 243:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag33);
					if (b != ExprUtility.Xor((-1372218489), (-1372218429)))
					{
						num = 523;
						break;
					}
					goto IL_1c56;
				case 555:
					if (23 <= b)
					{
						num = 36;
						break;
					}
					goto IL_1445;
				case 296:
					if (21 <= b)
					{
						num = 124;
						break;
					}
					goto IL_64bd;
				case 44:
					if ((61) <= b)
					{
						num = 131;
						break;
					}
					goto IL_0c1b;
				case 316:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag28);
					if (b != 84)
					{
						num = 389;
						break;
					}
					goto IL_1c56;
				case 386:
					if (23 <= b)
					{
						num = 139;
						break;
					}
					goto IL_2276;
				case 144:
					value.BreakParryTimes = breakParryTimes;
					goto IL_2a8e;
				case 10:
					value.modifyCameraShakeId = flag44;
					goto IL_3423;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out attackPoint3);
					if (b != ExprUtility.Xor((886044102), (886044123)))
					{
						num = 66;
						break;
					}
					goto IL_1c56;
				case 497:
					if ((54) <= b)
					{
						num = 167;
						break;
					}
					goto IL_66a6;
				case 76:
					if (17 <= b)
					{
						num = 122;
						break;
					}
					goto IL_61e6;
				case 60:
					return;
				case 520:
					if (14 <= b)
					{
						num = 549;
						break;
					}
					goto IL_3dfd;
				case 113:
					value.modifyHurtFreezeFrames2 = flag;
					goto IL_33b2;
				case 358:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out dmgType);
					if (b != 91)
					{
					}
					goto IL_1c56;
				case 132:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out breakParryTimes);
					if (b != 10)
					{
						num = 69;
						break;
					}
					goto IL_1c56;
				case 436:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag27);
					if (b != 36)
					{
						num = 381;
						break;
					}
					goto IL_1c56;
				case 159:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag10);
					if (b != 45)
					{
						num = 403;
						break;
					}
					goto IL_1c56;
				case 514:
					if (42 <= b)
					{
						num = 89;
						break;
					}
					goto IL_1342;
				case 346:
					value.modifyAttackType = flag38;
					goto IL_5db8;
				case 539:
					if ((0x23965891 ^ 597055631) <= b)
					{
						num = 33;
						break;
					}
					goto IL_5719;
				case 274:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.ESkillBindType>(out skillTag);
					if (b != 4)
					{
						num = 47;
						break;
					}
					goto IL_1c56;
				case 99:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out defenderFrictionAcceleration2);
					if (b != 39)
					{
						num = 134;
						break;
					}
					goto IL_1c56;
				case 368:
					value.modifyAttackFreezeFrames3 = flag25;
					goto IL_30c6;
				case 307:
					if (63 <= b)
					{
						num = 334;
						break;
					}
					goto IL_0a8e;
				case 233:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out cameraShakeId);
					if (b != 64)
					{
						num = 317;
						break;
					}
					goto IL_1c56;
				case 129:
					if (63 <= b)
					{
						num = 519;
						break;
					}
					goto IL_2225;
				case 537:
					value.DmgType = dmgType;
					goto IL_2dd3;
				case 422:
					if (57 <= b)
					{
						num = 297;
						break;
					}
					goto IL_62cf;
				case 529:
					if (85 <= b)
					{
						num = 536;
						break;
					}
					goto IL_209a;
				case 202:
					if (10 <= b)
					{
						num = 104;
						break;
					}
					goto IL_1bfa;
				case 93:
					if ((0x7D30D9B4 ^ 2100353423) <= b)
					{
						num = 113;
						break;
					}
					goto IL_33b2;
				case 82:
					value.modifyskillTag = flag40;
					goto IL_3655;
				case 232:
					value.modifyAttackPoint3 = flag3;
					goto IL_1d1e;
				case 496:
					if (21 <= b)
					{
						num = 154;
						break;
					}
					goto IL_5e88;
				case 115:
					if ((24) <= b)
					{
						num = 346;
						break;
					}
					goto IL_5db8;
				case 509:
					if (8 <= b)
					{
						num = 64;
						break;
					}
					goto IL_1256;
				case 287:
					value.PowerY3 = powerY2;
					goto IL_6759;
				case 104:
					value.BreakParryTimes = breakParryTimes;
					goto IL_1bfa;
				case 106:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out cameraShakeId2);
					if (b != 41)
					{
						num = 254;
						break;
					}
					goto IL_1c56;
				case 223:
					if (50 <= b)
					{
						num = 219;
						break;
					}
					goto IL_5c75;
				case 449:
					value.EffectAngleZ = effectAngleZ;
					goto IL_4203;
				case 533:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag23);
					if (b != ExprUtility.Add((2093228793), (-2093228723)))
					{
						num = 498;
						break;
					}
					goto IL_1c56;
				case 329:
					if (3 <= b)
					{
						num = 146;
						break;
					}
					goto IL_0b8d;
				case 362:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 117;
						break;
					}
					goto IL_1c8e;
				case 538:
					if ((25) <= b)
					{
						num = 245;
						break;
					}
					goto IL_5d35;
				case 489:
					value.DefenderFrictionAcceleration3 = defenderFrictionAcceleration3;
					goto IL_5d8a;
				case 175:
					value.HurtPosCorrect = hurtPosCorrect;
					goto IL_690d;
				case 185:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanagedArray(ref dodgeTypes);
					if (b != 8)
					{
						num = 435;
						break;
					}
					goto IL_1c56;
				case 339:
					value.modifyCameraShakeId3 = flag47;
					goto IL_4332;
				case 360:
					if (55 <= b)
					{
						num = 114;
						break;
					}
					goto IL_1ec8;
				case 404:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag36);
					if (b != 17)
					{
						num = 415;
						break;
					}
					goto IL_1c56;
				case 523:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.ESubSkillType>(out subSkillType3);
					if (b != 69)
					{
						num = 533;
						break;
					}
					goto IL_1c56;
				case 521:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag45);
					if (b != 63)
					{
						num = 128;
						break;
					}
					goto IL_1c56;
				case 258:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out hurtFreezeFrames);
					if (b != 60)
					{
						num = 321;
						break;
					}
					goto IL_1c56;
				case 326:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag31);
					if (b != 13)
					{
						num = 190;
						break;
					}
					goto IL_1c56;
				case 515:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag34);
					if (b != 90)
					{
						num = 425;
						break;
					}
					goto IL_1c56;
				case 4:
					if (83 <= b)
					{
						num = 209;
						break;
					}
					goto IL_2d7f;
				case 45:
					value.modifyAttackDir2 = flag35;
					goto IL_298f;
				case 458:
					if (ExprUtility.Xor((-246486711), (-246486657)) <= b)
					{
						num = 239;
						break;
					}
					goto IL_1a85;
				case 190:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out effectAngleX);
					if (b != 14)
					{
						num = 423;
						break;
					}
					goto IL_1c56;
				case 122:
					value.modifyEffectAngleZ = flag36;
					goto IL_61e6;
				case 464:
					if ((24) <= b)
					{
						num = 259;
						break;
					}
					goto IL_33da;
				case 454:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag33);
					if (b != (68))
					{
						num = 293;
						break;
					}
					goto IL_1c56;
				case 75:
					if ((61) <= b)
					{
						num = 526;
						break;
					}
					goto IL_3318;
				case 480:
					value.modifyEffectAngleZ = flag36;
					goto IL_220b;
				case 206:
					if (65 <= b)
					{
						num = 96;
						break;
					}
					goto IL_3838;
				case 500:
					value.modifyDmgType = flag34;
					goto IL_1451;
				case 542:
					value.modifySubSkillType3 = flag33;
					goto IL_1915;
				case 347:
					if (ExprUtility.Multiply((-1705688535), (-2088206810)) <= b)
					{
						num = 512;
						break;
					}
					goto IL_2ad2;
				case 441:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag28);
					if (b != ExprUtility.Multiply((968084791), (1396935756)))
					{
						num = 191;
						break;
					}
					goto IL_1c56;
				case 236:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != (0x7D30D9B4 ^ 2100353423))
					{
						num = 258;
						break;
					}
					goto IL_1c56;
				case 484:
					value.enableModify1 = flag7;
					goto IL_0bf5;
				case 271:
					value.modifyEffectAngleX = flag31;
					goto IL_2deb;
				case 385:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag30);
					if (b != 32)
					{
						num = 53;
						break;
					}
					goto IL_1c56;
				case 120:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 224;
						break;
					}
					goto IL_1c56;
				case 260:
					if (66 <= b)
					{
						num = 269;
						break;
					}
					goto IL_33a6;
				case 314:
					value.AttackFreezeFrames = attackFreezeFrames;
					goto IL_330c;
				case 252:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out powerXz3);
					if (b != 31)
					{
						num = 385;
						break;
					}
					goto IL_1c56;
				case 3:
					value.PowerXz3 = powerXz2;
					goto IL_669a;
				case 472:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag24);
					if (b != ExprUtility.Xor((-2046740191), (-2046740113)))
					{
						num = 133;
						break;
					}
					goto IL_1c56;
				case 546:
					value.modifyPowerXz2 = flag21;
					goto IL_32d8;
				case 124:
					value.enableModify0 = flag18;
					goto IL_64bd;
				case 433:
					value.modifyDefenderFrictionAcceleration = flag16;
					goto IL_0eb2;
				case 558:
					value.modifyAttackFreezeFrames2 = flag14;
					goto IL_1a69;
				case 279:
					value.modifyDodgeTypes = flag11;
					goto IL_30ba;
				case 55:
					value.modifySubSkillType2 = flag10;
					goto IL_1e96;
				case 50:
					value = new AT_ModifySubSkillParams();
					num = ((!MemoryPackSerializer.release) ? 292 : 149);
					break;
				case 220:
					if ((43) <= b)
					{
						num = 450;
						break;
					}
					goto IL_33ce;
				case 487:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out hurtFreezeFrames);
					if (b != 60)
					{
						num = 62;
						break;
					}
					goto IL_1c56;
				case 284:
					value.DodgeTypes = dodgeTypes;
					goto IL_60f6;
				case 469:
					if (22 <= b)
					{
						num = 272;
						break;
					}
					goto IL_6157;
				case 198:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out hurtPosCorrect);
					if (b != (43))
					{
						num = 461;
						break;
					}
					goto IL_1c56;
				case 263:
					value.AttackType2 = attackType;
					goto IL_5f70;
				case 543:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag8);
					if (b != ExprUtility.Multiply((-1705688535), (-2088206810)))
					{
						num = 109;
						break;
					}
					goto IL_1c56;
				case 241:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag42);
					if (b != 28)
					{
						num = 291;
						break;
					}
					goto IL_1c56;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag40);
					if (b != 3)
					{
						num = 274;
						break;
					}
					goto IL_1c56;
				case 513:
					if (ExprUtility.Multiply((-2142949513), (1299177083)) <= b)
					{
						num = 55;
						break;
					}
					goto IL_1e96;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.ESubSkillType>(out subSkillType2);
					if (b != (46))
					{
						num = 116;
						break;
					}
					goto IL_1c56;
				case 27:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 318;
						break;
					}
					goto IL_630b;
				case 249:
					value.AttackPoint2 = attackPoint;
					goto IL_18c0;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag38);
					if (b != (24))
					{
						num = 503;
						break;
					}
					goto IL_1c56;
				case 137:
					value.modifyAttackPoint3 = flag3;
					goto IL_6282;
				case 306:
					value.modifyAttackDir2 = flag35;
					goto IL_0e36;
				case 152:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag16);
					if (b != 38)
					{
						num = 406;
						break;
					}
					goto IL_1c56;
				case 207:
					value.modifyPowerY = flag30;
					goto IL_478e;
				case 421:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out effectAngleZ);
					if (b != 18)
					{
						num = 208;
						break;
					}
					goto IL_1c56;
				case 30:
					if (76 <= b)
					{
						num = 51;
						break;
					}
					goto IL_6477;
				case 440:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag34);
					if (b != 90)
					{
						num = 358;
						break;
					}
					goto IL_1c56;
				case 184:
					if ((78) <= b)
					{
						num = 108;
						break;
					}
					goto IL_0c35;
				case 321:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != (61))
					{
						num = 199;
						break;
					}
					goto IL_1c56;
				case 150:
					value.PowerXz = powerXz3;
					goto IL_09e7;
				case 221:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackType>(out attackType2);
					if (b != (25))
					{
						num = 319;
						break;
					}
					goto IL_1c56;
				case 530:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag6 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag40 = (byte)(0) != 0;
					skillTag = (cfg.skill.ESkillBindType)(0);
					flag2 = (byte)(0) != 0;
					changeDefTypes = null;
					flag11 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					dodgeTypes = null;
					flag41 = (byte)(0) != 0;
					breakParryTimes = ExprUtility.Multiply((-1691519837), (0));
					flag20 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					moveType = (cfg.skill.EMoveType)(0);
					flag31 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					effectAngleX = 0;
					flag32 = (byte)(0) != 0;
					effectAngleY = 0;
					flag36 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					effectAngleZ = 0;
					flag15 = (byte)(0) != 0;
					dmgPerHit = 0;
					flag18 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag8 = (byte)(0) != 0;
					subSkillType = (cfg.skill.ESubSkillType)(0);
					flag38 = (byte)(0) != 0;
					attackType2 = (cfg.skill.EAttackType)(0);
					flag39 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					attackDir3 = (cfg.skill.EAttackDirType)(0);
					flag42 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					attackPoint3 = 0;
					flag43 = (byte)(0) != 0;
					powerXz3 = 0;
					flag30 = (byte)(0) != 0;
					powerY3 = 0;
					flag17 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					attackFreezeFrames = ExprUtility.Multiply((-1691519837), (0));
					flag27 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					hurtFreezeFrames2 = ExprUtility.Multiply((-1691519837), (0));
					flag16 = (byte)(0) != 0;
					defenderFrictionAcceleration2 = 0;
					flag44 = (byte)(0) != 0;
					cameraShakeId2 = 0;
					flag12 = (byte)(0) != 0;
					hurtPosCorrect = default;
					flag7 = (byte)(0) != 0;
					flag10 = (byte)(0) != 0;
					subSkillType2 = (cfg.skill.ESubSkillType)ExprUtility.Multiply((-1691519837), (0));
					flag19 = (byte)(0) != 0;
					attackType = (cfg.skill.EAttackType)(0);
					flag35 = (byte)(0) != 0;
					attackDir2 = (cfg.skill.EAttackDirType)ExprUtility.Multiply((-1691519837), (0));
					flag29 = (byte)(0) != 0;
					attackPoint = 0;
					flag21 = (byte)(0) != 0;
					powerXz = 0;
					flag26 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					powerY = 0;
					flag14 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					attackFreezeFrames2 = ExprUtility.Multiply((-1691519837), (0));
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					hurtFreezeFrames = 0;
					flag4 = (byte)(0) != 0;
					defenderFrictionAcceleration = 0;
					flag45 = (byte)(0) != 0;
					cameraShakeId = ExprUtility.Multiply((-1691519837), (0));
					flag22 = (byte)(0) != 0;
					hurtPosCorrect3 = default;
					flag5 = (byte)(0) != 0;
					flag33 = (byte)(0) != 0;
					subSkillType3 = (cfg.skill.ESubSkillType)(0);
					flag23 = (byte)(0) != 0;
					attackType3 = (cfg.skill.EAttackType)(0);
					flag37 = (byte)(0) != 0;
					attackDir = (cfg.skill.EAttackDirType)(0);
					flag3 = (byte)(0) != 0;
					attackPoint2 = 0;
					flag13 = (byte)(0) != 0;
					powerXz2 = ExprUtility.Multiply((-1691519837), (0));
					flag24 = (byte)(0) != 0;
					powerY2 = 0;
					flag25 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					attackFreezeFrames3 = 0;
					flag46 = (byte)(0) != 0;
					hurtFreezeFrames3 = 0;
					flag28 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					defenderFrictionAcceleration3 = ExprUtility.Multiply((-1691519837), (0));
					flag47 = (byte)(0) != 0;
					cameraShakeId3 = ExprUtility.Multiply((-1691519837), (0));
					flag9 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					hurtPosCorrect2 = default;
					flag34 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					dmgType = 0;
					goto IL_4607;
				case 545:
					value.AttackType2 = attackType;
					goto IL_4628;
				case 234:
					value.modifyDefenderFrictionAcceleration = flag16;
					goto IL_231d;
				case 225:
					value.AttackType = attackType2;
					goto IL_5799;
				case 70:
					if (64 <= b)
					{
						num = 525;
						break;
					}
					goto IL_65d9;
				case 312:
					value.DefenderFrictionAcceleration = defenderFrictionAcceleration2;
					goto IL_1c4a;
				case 304:
					value.modifySubSkillType3 = flag33;
					goto IL_565a;
				case 116:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag19);
					if (b != 47)
					{
						num = 322;
						break;
					}
					goto IL_1c56;
				case 253:
					value.HurtFreezeFrames = hurtFreezeFrames2;
					goto IL_3e37;
				case 468:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag11);
					if (b != 7)
					{
						num = 185;
						break;
					}
					goto IL_1c56;
				case 387:
					if (88 <= b)
					{
						num = 12;
						break;
					}
					goto IL_2c99;
				case 559:
					value.AttackFreezeFrames = attackFreezeFrames;
					goto IL_3fca;
				case 547:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag41);
					if (b != 9)
					{
						num = 132;
						break;
					}
					goto IL_1c56;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag46);
					if (b != 82)
					{
						num = 455;
						break;
					}
					goto IL_1c56;
				case 22:
					if (83 <= b)
					{
						num = 554;
						break;
					}
					goto IL_1b87;
				case 134:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag44);
					if (b != ExprUtility.Add((878968331), (-878968291)))
					{
						num = 171;
						break;
					}
					goto IL_1c56;
				case 265:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag24);
					if (b != (78))
					{
						num = 493;
						break;
					}
					goto IL_1c56;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag9);
					if (b != ExprUtility.Add((-1630708005), (1630708093)))
					{
						num = 492;
						break;
					}
					goto IL_1c56;
				case 292:
					if ((1) <= b)
					{
						num = 353;
						break;
					}
					goto IL_2da3;
				case 476:
					if ((0x7D30D9B4 ^ 2100353423) <= b)
					{
						num = 363;
						break;
					}
					goto IL_17d9;
				case 393:
					value.AttackPoint3 = attackPoint2;
					goto IL_3e86;
				case 109:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.ESubSkillType>(out subSkillType);
					if (b != 23)
					{
						num = 501;
						break;
					}
					goto IL_1c56;
				case 268:
					value.AttackDir3 = attackDir;
					goto IL_140a;
				case 367:
					if ((0x7C58273A ^ 2086152043) <= b)
					{
						num = 281;
						break;
					}
					goto IL_1820;
				case 408:
					if (56 <= b)
					{
						num = 309;
						break;
					}
					goto IL_0e50;
				case 300:
					value.modifyPowerY3 = flag24;
					goto IL_614b;
				case 383:
					if (ExprUtility.Add((-883016648), (883016679)) <= b)
					{
						num = 32;
						break;
					}
					goto IL_2ec7;
				case 291:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out attackPoint3);
					if (b != (29))
					{
						num = 168;
						break;
					}
					goto IL_1c56;
				case 395:
					if (19 <= b)
					{
						num = 305;
						break;
					}
					goto IL_686b;
				case 310:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag25);
					if (b != 80)
					{
						num = 174;
						break;
					}
					goto IL_1c56;
				case 168:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag43);
					if (b != ExprUtility.Xor((597055633), (597055631)))
					{
						num = 252;
						break;
					}
					goto IL_1c56;
				case 525:
					value.CameraShakeId2 = cameraShakeId;
					goto IL_65d9;
				case 103:
					value.modifyAttackType3 = flag23;
					goto IL_3f8e;
				case 264:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag17);
					if (b != 34)
					{
						num = 282;
						break;
					}
					goto IL_1c56;
				case 119:
					value.modifyPowerXz = flag43;
					goto IL_5847;
				case 498:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackType>(out attackType3);
					if (b != 71)
					{
						num = 240;
						break;
					}
					goto IL_1c56;
				case 143:
					if (73 <= b)
					{
						num = 172;
						break;
					}
					goto IL_305f;
				case 228:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag18);
					if (b != 21)
					{
						num = 543;
						break;
					}
					goto IL_1c56;
				case 293:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.ESubSkillType>(out subSkillType3);
					if (b != 69)
					{
						num = 471;
						break;
					}
					goto IL_1c56;
				case 410:
					if (18 <= b)
					{
						num = 449;
						break;
					}
					goto IL_4203;
				case 331:
					if (64 <= b)
					{
						num = 506;
						break;
					}
					goto IL_2ce0;
				case 227:
					if (7 <= b)
					{
						num = 187;
						break;
					}
					goto IL_134e;
				case 156:
					if ((2107430259 ^ 0x7D9CD543) <= b)
					{
						num = 263;
						break;
					}
					goto IL_5f70;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 183 : 510);
					}
					else
					{
						num = 323;
					}
					break;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != ExprUtility.Xor((2100353460), (2100353423)))
					{
						num = 487;
						break;
					}
					goto IL_1c56;
				case 354:
					value.AttackDir = attackDir3;
					goto IL_0992;
				case 352:
					if (73 <= b)
					{
						num = 268;
						break;
					}
					goto IL_140a;
				case 373:
				{
					AT_ModifySubSkillParams? obj = value;
					if (obj == null)
					{
						aT_ModifySubSkillParams = obj;
						num = 60;
					}
					else
					{
						aT_ModifySubSkillParams = obj;
						num = 23;
					}
					break;
				}
				case 262:
					if ((53) <= b)
					{
						num = 534;
						break;
					}
					goto IL_3740;
				case 235:
					if (72 <= b)
					{
						num = 77;
						break;
					}
					goto IL_1909;
				case 128:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out cameraShakeId);
					if (b != 64)
					{
						num = 473;
						break;
					}
					goto IL_1c56;
				case 254:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag12);
					if (b != 42)
					{
						num = 198;
						break;
					}
					goto IL_1c56;
				case 276:
					value.modifyAttackType2 = flag19;
					goto IL_603d;
				case 9:
					value.MoveType = moveType;
					goto IL_66d4;
				case 244:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag6);
					if (b != 2)
					{
						num = 78;
						break;
					}
					goto IL_1c56;
				case 196:
					if (86 <= b)
					{
						num = 339;
						break;
					}
					goto IL_4332;
				case 540:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanagedArray(ref dodgeTypes);
					if (b != 8)
					{
						num = 547;
						break;
					}
					goto IL_1c56;
				case 503:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackType>(out attackType2);
					if (b != (25))
					{
						num = 397;
						break;
					}
					goto IL_1c56;
				case 556:
					value.modifyDmgPerHit = flag15;
					goto IL_65b7;
				case 406:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out defenderFrictionAcceleration2);
					if (b != 39)
					{
						num = 31;
						break;
					}
					goto IL_1c56;
				case 182:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out powerY3);
					if (b != 33)
					{
						num = 448;
						break;
					}
					goto IL_1c56;
				case 77:
					value.modifyAttackDir3 = flag37;
					goto IL_1909;
				case 212:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag36);
					if (b != 17)
					{
						num = 421;
						break;
					}
					goto IL_1c56;
				case 281:
					value.AttackFreezeFrames3 = attackFreezeFrames3;
					goto IL_1820;
				case 470:
					if (85 <= b)
					{
						num = 489;
						break;
					}
					goto IL_5d8a;
				case 25:
					value.modifyBreakParryTimes = flag41;
					goto IL_6185;
				case 435:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag41);
					if (b != 9)
					{
						num = 87;
						break;
					}
					goto IL_1c56;
				case 349:
					if (80 <= b)
					{
						num = 368;
						break;
					}
					goto IL_30c6;
				case 512:
					value.modifySubSkillType = flag8;
					goto IL_2ad2;
				case 90:
					value.AttackPoint = attackPoint3;
					goto IL_0e68;
				case 107:
					value.modifyBreakParryTimes = flag41;
					goto IL_2f96;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out powerY3);
					if (b != ExprUtility.Add((-1712765078), (1712765111)))
					{
						num = 264;
						break;
					}
					goto IL_1c56;
				case 361:
					if (37 <= b)
					{
						num = 375;
						break;
					}
					goto IL_2d97;
				case 97:
					value.isDefender = flag6;
					goto IL_3fd6;
				case 52:
					value.modifyHurtFreezeFrames = flag27;
					goto IL_1534;
				case 467:
					value.AttackDir = attackDir3;
					goto IL_14d8;
				case 541:
					value.EffectAngleY = effectAngleY;
					goto IL_3703;
				case 460:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag45);
					if (b != 63)
					{
						num = 233;
						break;
					}
					goto IL_1c56;
				case 327:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag19);
					if (b != 47)
					{
						num = 136;
						break;
					}
					goto IL_1c56;
				case 72:
					value.PowerY3 = powerY2;
					goto IL_0c51;
				case 216:
					if (66 <= b)
					{
						num = 5;
						break;
					}
					goto IL_69f0;
				case 177:
					value.modifyDmgType = flag34;
					goto IL_1f61;
				case 478:
					if (38 <= b)
					{
						num = 433;
						break;
					}
					goto IL_0eb2;
				case 42:
					value.AttackFreezeFrames2 = attackFreezeFrames2;
					goto IL_4938;
				case 493:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out powerY2);
					if (b != ExprUtility.Xor((-1379296056), (-1379296121)))
					{
						num = 376;
						break;
					}
					goto IL_1c56;
				case 488:
					value.modifyChangeDefTypes = flag2;
					goto IL_2ade;
				case 330:
					if (ExprUtility.Add((582985239), (-582985187)) <= b)
					{
						num = 98;
						break;
					}
					goto IL_5dfe;
				case 432:
					value.modifyCameraShakeId3 = flag47;
					goto IL_60ea;
				case 51:
					value.modifyPowerXz3 = flag13;
					goto IL_6477;
				case 161:
					value.PowerY = powerY3;
					goto IL_2337;
				case 136:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackType>(out attackType);
					if (b != (2107430259 ^ 0x7D9CD543))
					{
						num = 57;
						break;
					}
					goto IL_1c56;
				case 267:
					value.modifyHurtFreezeFrames3 = flag46;
					goto IL_464c;
				case 7:
					if (17 <= b)
					{
						num = 480;
						break;
					}
					goto IL_220b;
				case 434:
					value.PowerXz3 = powerXz2;
					goto IL_535d;
				case 153:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out hurtPosCorrect);
					if (b != (43))
					{
						num = 328;
						break;
					}
					goto IL_1c56;
				case 278:
					if (89 <= b)
					{
						num = 135;
						break;
					}
					goto IL_35f4;
				case 451:
					if ((29) <= b)
					{
						num = 90;
						break;
					}
					goto IL_0e68;
				case 374:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out hurtPosCorrect3);
					if (b != 66)
					{
						num = 365;
						break;
					}
					goto IL_1c56;
				case 127:
					if (35 <= b)
					{
						num = 314;
						break;
					}
					goto IL_330c;
				case 443:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag40);
					if (b != 3)
					{
						num = 275;
						break;
					}
					goto IL_1c56;
				case 494:
					value.EffectAngleZ = effectAngleZ;
					goto IL_2f8a;
				case 511:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out attackFreezeFrames2);
					if (b != 58)
					{
						num = 81;
						break;
					}
					goto IL_1c56;
				case 29:
					if (49 <= b)
					{
						num = 306;
						break;
					}
					goto IL_0e36;
				case 325:
					value.DmgPerHit = dmgPerHit;
					goto IL_1ea2;
				case 412:
					value.PowerY = powerY3;
					goto IL_5e7c;
				case 61:
					if (70 <= b)
					{
						num = 103;
						break;
					}
					goto IL_3f8e;
				case 142:
					if (40 <= b)
					{
						num = 10;
						break;
					}
					goto IL_3423;
				case 111:
					if (ExprUtility.Xor((-1372218489), (-1372218429)) <= b)
					{
						num = 542;
						break;
					}
					goto IL_1915;
				case 105:
					value.modifyEffectAngleX = flag31;
					goto IL_0dd2;
				case 73:
					isUserDisabled = value._isUserDisabled;
					flag6 = value.isDefender;
					flag40 = value.modifyskillTag;
					skillTag = value.SkillTag;
					flag2 = value.modifyChangeDefTypes;
					changeDefTypes = value.ChangeDefTypes;
					flag11 = value.modifyDodgeTypes;
					dodgeTypes = value.DodgeTypes;
					flag41 = value.modifyBreakParryTimes;
					breakParryTimes = value.BreakParryTimes;
					flag20 = value.modifyMoveType;
					moveType = value.MoveType;
					flag31 = value.modifyEffectAngleX;
					effectAngleX = value.EffectAngleX;
					flag32 = value.modifyEffectAngleY;
					effectAngleY = value.EffectAngleY;
					flag36 = value.modifyEffectAngleZ;
					effectAngleZ = value.EffectAngleZ;
					flag15 = value.modifyDmgPerHit;
					dmgPerHit = value.DmgPerHit;
					flag18 = value.enableModify0;
					flag8 = value.modifySubSkillType;
					subSkillType = value.SubSkillType;
					flag38 = value.modifyAttackType;
					attackType2 = value.AttackType;
					flag39 = value.modifyAttackDir;
					attackDir3 = value.AttackDir;
					flag42 = value.modifyAttackPoint;
					attackPoint3 = value.AttackPoint;
					flag43 = value.modifyPowerXz;
					powerXz3 = value.PowerXz;
					flag30 = value.modifyPowerY;
					powerY3 = value.PowerY;
					flag17 = value.modifyAttackFreezeFrames;
					attackFreezeFrames = value.AttackFreezeFrames;
					flag27 = value.modifyHurtFreezeFrames;
					hurtFreezeFrames2 = value.HurtFreezeFrames;
					flag16 = value.modifyDefenderFrictionAcceleration;
					defenderFrictionAcceleration2 = value.DefenderFrictionAcceleration;
					flag44 = value.modifyCameraShakeId;
					cameraShakeId2 = value.CameraShakeId;
					flag12 = value.modifyHurtPosCorrect;
					hurtPosCorrect = value.HurtPosCorrect;
					flag7 = value.enableModify1;
					flag10 = value.modifySubSkillType2;
					subSkillType2 = value.SubSkillType2;
					flag19 = value.modifyAttackType2;
					attackType = value.AttackType2;
					flag35 = value.modifyAttackDir2;
					attackDir2 = value.AttackDir2;
					flag29 = value.modifyAttackPoint2;
					attackPoint = value.AttackPoint2;
					flag21 = value.modifyPowerXz2;
					powerXz = value.PowerXz2;
					flag26 = value.modifyPowerY2;
					powerY = value.PowerY2;
					flag14 = value.modifyAttackFreezeFrames2;
					attackFreezeFrames2 = value.AttackFreezeFrames2;
					flag = value.modifyHurtFreezeFrames2;
					hurtFreezeFrames = value.HurtFreezeFrames2;
					flag4 = value.modifyDefenderFrictionAcceleration2;
					defenderFrictionAcceleration = value.DefenderFrictionAcceleration2;
					flag45 = value.modifyCameraShakeId2;
					cameraShakeId = value.CameraShakeId2;
					flag22 = value.modifyHurtPosCorrect2;
					hurtPosCorrect3 = value.HurtPosCorrect2;
					flag5 = value.enableModify2;
					flag33 = value.modifySubSkillType3;
					subSkillType3 = value.SubSkillType3;
					flag23 = value.modifyAttackType3;
					attackType3 = value.AttackType3;
					flag37 = value.modifyAttackDir3;
					attackDir = value.AttackDir3;
					flag3 = value.modifyAttackPoint3;
					attackPoint2 = value.AttackPoint3;
					flag13 = value.modifyPowerXz3;
					powerXz2 = value.PowerXz3;
					flag24 = value.modifyPowerY3;
					powerY2 = value.PowerY3;
					flag25 = value.modifyAttackFreezeFrames3;
					attackFreezeFrames3 = value.AttackFreezeFrames3;
					flag46 = value.modifyHurtFreezeFrames3;
					hurtFreezeFrames3 = value.HurtFreezeFrames3;
					flag28 = value.modifyDefenderFrictionAcceleration3;
					defenderFrictionAcceleration3 = value.DefenderFrictionAcceleration3;
					flag47 = value.modifyCameraShakeId3;
					cameraShakeId3 = value.CameraShakeId3;
					flag9 = value.modifyHurtPosCorrect3;
					hurtPosCorrect2 = value.HurtPosCorrect3;
					flag34 = value.modifyDmgType;
					dmgType = value.DmgType;
					goto IL_4607;
				case 332:
					value.modifyCameraShakeId = flag44;
					goto IL_1439;
				case 277:
					if (11 <= b)
					{
						num = 481;
						break;
					}
					goto IL_4260;
				case 138:
					if (32 <= b)
					{
						num = 207;
						break;
					}
					goto IL_478e;
				case 429:
					if (67 <= b)
					{
						num = 491;
						break;
					}
					goto IL_360c;
				case 425:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out dmgType);
					_ = 91;
					goto IL_1c56;
				case 256:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out powerXz);
					if (b != (54))
					{
						num = 456;
						break;
					}
					goto IL_1c56;
				case 423:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag32);
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 357;
						break;
					}
					goto IL_1c56;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag47);
					if (b != ExprUtility.Add((-935193495), (935193581)))
					{
						num = 465;
						break;
					}
					goto IL_1c56;
				case 71:
					if (70 <= b)
					{
						num = 283;
						break;
					}
					goto IL_0da9;
				case 384:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 544;
						break;
					}
					goto IL_0a39;
				case 465:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out cameraShakeId3);
					if (b != 87)
					{
						num = 68;
						break;
					}
					goto IL_1c56;
				case 167:
					value.PowerXz2 = powerXz;
					goto IL_66a6;
				case 431:
					if (2 <= b)
					{
						num = 97;
						break;
					}
					goto IL_3fd6;
				case 407:
					if (51 <= b)
					{
						num = 350;
						break;
					}
					goto IL_2366;
				case 171:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out cameraShakeId2);
					if (b != 41)
					{
						num = 390;
						break;
					}
					goto IL_1c56;
				case 169:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out hurtFreezeFrames2);
					if (b != 37)
					{
						num = 405;
						break;
					}
					goto IL_1c56;
				case 315:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag21);
					if (b != ExprUtility.Xor((-913963586), (-913963637)))
					{
						num = 288;
						break;
					}
					goto IL_1c56;
				case 157:
					value.SkillTag = skillTag;
					goto IL_35b4;
				case 112:
					value.DefenderFrictionAcceleration2 = defenderFrictionAcceleration;
					goto IL_62db;
				case 285:
					if (71 <= b)
					{
						num = 382;
						break;
					}
					goto IL_5cfe;
				case 549:
					value.EffectAngleX = effectAngleX;
					goto IL_3dfd;
				case 74:
					value.SkillTag = skillTag;
					goto IL_4674;
				case 255:
					value.modifyHurtFreezeFrames = flag27;
					goto IL_1fdf;
				case 108:
					value.modifyPowerY3 = flag24;
					goto IL_0c35;
				case 411:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out powerY);
					if (b != 56)
					{
						num = 197;
						break;
					}
					goto IL_1c56;
				case 382:
					value.AttackType3 = attackType3;
					goto IL_5cfe;
				case 250:
					value.AttackPoint3 = attackPoint2;
					goto IL_0d27;
				case 405:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag16);
					if (b != 38)
					{
						num = 99;
						break;
					}
					goto IL_1c56;
				case 231:
					if (ExprUtility.Add((1804370304), (-1804370233)) <= b)
					{
						num = 377;
						break;
					}
					goto IL_0cab;
				case 560:
					if (ExprUtility.Add((878968331), (-878968291)) <= b)
					{
						num = 332;
						break;
					}
					goto IL_1439;
				case 442:
					if (88 <= b)
					{
						num = 486;
						break;
					}
					goto IL_5d96;
				case 552:
					value.DmgType = dmgType;
					goto IL_2dd3;
				case 551:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanagedArray(ref changeDefTypes);
					if (b != 6)
					{
						num = 348;
						break;
					}
					goto IL_1c56;
				case 209:
					value.HurtFreezeFrames3 = hurtFreezeFrames3;
					goto IL_2d7f;
				case 397:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag39);
					if (b != 26)
					{
						num = 516;
						break;
					}
					goto IL_1c56;
				case 504:
					if (33 <= b)
					{
						num = 412;
						break;
					}
					goto IL_5e7c;
				case 318:
					value.EffectAngleX = effectAngleX;
					goto IL_630b;
				case 351:
					if (6 <= b)
					{
						num = 428;
						break;
					}
					goto IL_1c62;
				case 364:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag46);
					if (b != 82)
					{
						num = 378;
						break;
					}
					goto IL_1c56;
				case 319:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag39);
					if (b != 26)
					{
						num = 483;
						break;
					}
					goto IL_1c56;
				case 344:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag18);
					if (b != ExprUtility.Add((-225272162), (225272183)))
					{
						num = 186;
						break;
					}
					goto IL_1c56;
				case 65:
					if ((44) <= b)
					{
						num = 484;
						break;
					}
					goto IL_0bf5;
				case 147:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag35);
					if (b != 49)
					{
						num = 84;
						break;
					}
					goto IL_1c56;
				case 534:
					value.modifyPowerXz2 = flag21;
					goto IL_3740;
				case 378:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out hurtFreezeFrames3);
					if (b != 83)
					{
						num = 316;
						break;
					}
					goto IL_1c56;
				case 176:
					if (4 <= b)
					{
						num = 74;
						break;
					}
					goto IL_4674;
				case 286:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out attackPoint);
					if (b != ExprUtility.Add((582985239), (-582985187)))
					{
						num = 101;
						break;
					}
					goto IL_1c56;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag20);
					if (b != 11)
					{
						num = 505;
						break;
					}
					goto IL_1c56;
				case 135:
					value.HurtPosCorrect3 = hurtPosCorrect2;
					goto IL_35f4;
				case 19:
					if (76 <= b)
					{
						num = 457;
						break;
					}
					goto IL_090d;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 5)
					{
						num = 551;
						break;
					}
					goto IL_1c56;
				case 125:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out cameraShakeId3);
					if (b != 87)
					{
						num = 298;
						break;
					}
					goto IL_1c56;
				case 372:
					if (75 <= b)
					{
						num = 393;
						break;
					}
					goto IL_3e86;
				case 33:
					value.modifyPowerXz = flag43;
					goto IL_5719;
				case 229:
					if (62 <= b)
					{
						num = 112;
						break;
					}
					goto IL_62db;
				case 550:
					value.modifyAttackFreezeFrames = flag17;
					goto IL_678a;
				case 370:
					if (ExprUtility.Add((589979090), (-589979049)) <= b)
					{
						num = 308;
						break;
					}
					goto IL_36df;
				case 259:
					value.modifyAttackType = flag38;
					goto IL_33da;
				case 36:
					value.SubSkillType = subSkillType;
					goto IL_1445;
				case 348:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag11);
					if (b != 7)
					{
						num = 540;
						break;
					}
					goto IL_1c56;
				case 379:
					if ((0x663CB294 ^ 1715253903) <= b)
					{
						num = 467;
						break;
					}
					goto IL_14d8;
				case 519:
					value.modifyCameraShakeId2 = flag45;
					goto IL_2225;
				case 191:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out defenderFrictionAcceleration3);
					if (b != 85)
					{
						num = 58;
						break;
					}
					goto IL_1c56;
				case 174:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out attackFreezeFrames3);
					if (b != ExprUtility.Xor((2086151994), (2086152043)))
					{
						num = 364;
						break;
					}
					goto IL_1c56;
				case 445:
					if (72 <= b)
					{
						num = 37;
						break;
					}
					goto IL_5227;
				case 183:
					num3 = 91;
					goto IL_6a1c;
				case 85:
					num = ((b <= b2) ? 446 : 163);
					break;
				case 297:
					value.modifyAttackFreezeFrames2 = flag14;
					goto IL_62cf;
				case 48:
					if ((0x21E7AF9D ^ 568831959) <= b)
					{
						num = 137;
						break;
					}
					goto IL_6282;
				case 172:
					value.AttackDir3 = attackDir;
					goto IL_305f;
				case 170:
					if (6 <= b)
					{
						num = 242;
						break;
					}
					goto IL_223f;
				case 208:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag15);
					if (b != 19)
					{
						num = 517;
						break;
					}
					goto IL_1c56;
				case 39:
					if ((53) <= b)
					{
						num = 546;
						break;
					}
					goto IL_32d8;
				case 313:
					if (8 <= b)
					{
						num = 284;
						break;
					}
					goto IL_60f6;
				case 322:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackType>(out attackType);
					if (b != ExprUtility.Xor((2107430259), (2107430211)))
					{
						num = 147;
						break;
					}
					goto IL_1c56;
				case 499:
					if ((79) <= b)
					{
						num = 287;
						break;
					}
					goto IL_6759;
				case 301:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag29);
					if (b != 51)
					{
						num = 482;
						break;
					}
					goto IL_1c56;
				case 102:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out powerXz3);
					if (b != ExprUtility.Add((-883016648), (883016679)))
					{
						num = 402;
						break;
					}
					goto IL_1c56;
				case 430:
					value.HurtFreezeFrames2 = hurtFreezeFrames;
					goto IL_1838;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag44);
					if (b != 40)
					{
						num = 106;
						break;
					}
					goto IL_1c56;
				case 345:
					if (26 <= b)
					{
						num = 563;
						break;
					}
					goto IL_3053;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag43);
					if (b != ExprUtility.Xor((597055633), (597055631)))
					{
						num = 102;
						break;
					}
					goto IL_1c56;
				case 462:
					if (57 <= b)
					{
						num = 558;
						break;
					}
					goto IL_1a69;
				case 508:
					if (75 <= b)
					{
						num = 250;
						break;
					}
					goto IL_0d27;
				case 64:
					value.DodgeTypes = dodgeTypes;
					goto IL_1256;
				case 275:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.ESkillBindType>(out skillTag);
					if (b != 4)
					{
						num = 270;
						break;
					}
					goto IL_1c56;
				case 510:
					num3 = 91;
					goto IL_6a1c;
				case 94:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag15);
					if (b != 19)
					{
						num = 396;
						break;
					}
					goto IL_1c56;
				case 217:
					if (16 <= b)
					{
						num = 59;
						break;
					}
					goto IL_6741;
				case 5:
					value.HurtPosCorrect2 = hurtPosCorrect3;
					goto IL_69f0;
				case 522:
					if ((78) <= b)
					{
						num = 300;
						break;
					}
					goto IL_614b;
				case 338:
					value.modifyHurtFreezeFrames3 = flag46;
					goto IL_145d;
				case 215:
					value.modifyPowerY = flag30;
					goto IL_660f;
				case 28:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 157;
						break;
					}
					goto IL_35b4;
				case 564:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag29);
					if (b != 51)
					{
						num = 286;
						break;
					}
					goto IL_1c56;
				case 123:
					value.AttackPoint = attackPoint3;
					goto IL_58ac;
				case 516:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackDirType>(out attackDir3);
					if (b != (0x663CB294 ^ 1715253903))
					{
						num = 241;
						break;
					}
					goto IL_1c56;
				case 517:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out dmgPerHit);
					if (b != 20)
					{
						num = 344;
						break;
					}
					goto IL_1c56;
				case 495:
					isUserDisabled = value._isUserDisabled;
					flag6 = value.isDefender;
					flag40 = value.modifyskillTag;
					skillTag = value.SkillTag;
					flag2 = value.modifyChangeDefTypes;
					changeDefTypes = value.ChangeDefTypes;
					flag11 = value.modifyDodgeTypes;
					dodgeTypes = value.DodgeTypes;
					flag41 = value.modifyBreakParryTimes;
					breakParryTimes = value.BreakParryTimes;
					flag20 = value.modifyMoveType;
					moveType = value.MoveType;
					flag31 = value.modifyEffectAngleX;
					effectAngleX = value.EffectAngleX;
					flag32 = value.modifyEffectAngleY;
					effectAngleY = value.EffectAngleY;
					flag36 = value.modifyEffectAngleZ;
					effectAngleZ = value.EffectAngleZ;
					flag15 = value.modifyDmgPerHit;
					dmgPerHit = value.DmgPerHit;
					flag18 = value.enableModify0;
					flag8 = value.modifySubSkillType;
					subSkillType = value.SubSkillType;
					flag38 = value.modifyAttackType;
					attackType2 = value.AttackType;
					flag39 = value.modifyAttackDir;
					attackDir3 = value.AttackDir;
					flag42 = value.modifyAttackPoint;
					attackPoint3 = value.AttackPoint;
					flag43 = value.modifyPowerXz;
					powerXz3 = value.PowerXz;
					flag30 = value.modifyPowerY;
					powerY3 = value.PowerY;
					flag17 = value.modifyAttackFreezeFrames;
					attackFreezeFrames = value.AttackFreezeFrames;
					flag27 = value.modifyHurtFreezeFrames;
					hurtFreezeFrames2 = value.HurtFreezeFrames;
					flag16 = value.modifyDefenderFrictionAcceleration;
					defenderFrictionAcceleration2 = value.DefenderFrictionAcceleration;
					flag44 = value.modifyCameraShakeId;
					cameraShakeId2 = value.CameraShakeId;
					flag12 = value.modifyHurtPosCorrect;
					hurtPosCorrect = value.HurtPosCorrect;
					flag7 = value.enableModify1;
					flag10 = value.modifySubSkillType2;
					subSkillType2 = value.SubSkillType2;
					flag19 = value.modifyAttackType2;
					attackType = value.AttackType2;
					flag35 = value.modifyAttackDir2;
					attackDir2 = value.AttackDir2;
					flag29 = value.modifyAttackPoint2;
					attackPoint = value.AttackPoint2;
					flag21 = value.modifyPowerXz2;
					powerXz = value.PowerXz2;
					flag26 = value.modifyPowerY2;
					powerY = value.PowerY2;
					flag14 = value.modifyAttackFreezeFrames2;
					attackFreezeFrames2 = value.AttackFreezeFrames2;
					flag = value.modifyHurtFreezeFrames2;
					hurtFreezeFrames = value.HurtFreezeFrames2;
					flag4 = value.modifyDefenderFrictionAcceleration2;
					defenderFrictionAcceleration = value.DefenderFrictionAcceleration2;
					flag45 = value.modifyCameraShakeId2;
					cameraShakeId = value.CameraShakeId2;
					flag22 = value.modifyHurtPosCorrect2;
					hurtPosCorrect3 = value.HurtPosCorrect2;
					flag5 = value.enableModify2;
					flag33 = value.modifySubSkillType3;
					subSkillType3 = value.SubSkillType3;
					flag23 = value.modifyAttackType3;
					attackType3 = value.AttackType3;
					flag37 = value.modifyAttackDir3;
					attackDir = value.AttackDir3;
					flag3 = value.modifyAttackPoint3;
					attackPoint2 = value.AttackPoint3;
					flag13 = value.modifyPowerXz3;
					powerXz2 = value.PowerXz3;
					flag24 = value.modifyPowerY3;
					powerY2 = value.PowerY3;
					flag25 = value.modifyAttackFreezeFrames3;
					attackFreezeFrames3 = value.AttackFreezeFrames3;
					flag46 = value.modifyHurtFreezeFrames3;
					hurtFreezeFrames3 = value.HurtFreezeFrames3;
					flag28 = value.modifyDefenderFrictionAcceleration3;
					defenderFrictionAcceleration3 = value.DefenderFrictionAcceleration3;
					flag47 = value.modifyCameraShakeId3;
					cameraShakeId3 = value.CameraShakeId3;
					flag9 = value.modifyHurtPosCorrect3;
					hurtPosCorrect2 = value.HurtPosCorrect3;
					flag34 = value.modifyDmgType;
					dmgType = value.DmgType;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag6);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag40);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.ESkillBindType>(out skillTag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanagedArray(ref changeDefTypes);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag11);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanagedArray(ref dodgeTypes);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag41);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out breakParryTimes);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag20);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EMoveType>(out moveType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag31);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out effectAngleX);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag32);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out effectAngleY);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag36);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out effectAngleZ);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag15);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out dmgPerHit);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag18);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag8);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.ESubSkillType>(out subSkillType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag38);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackType>(out attackType2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag39);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackDirType>(out attackDir3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag42);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out attackPoint3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag43);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out powerXz3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag30);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out powerY3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag17);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out attackFreezeFrames);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag27);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out hurtFreezeFrames2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag16);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out defenderFrictionAcceleration2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag44);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out cameraShakeId2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag12);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out hurtPosCorrect);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag7);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag10);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.ESubSkillType>(out subSkillType2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag19);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackType>(out attackType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag35);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackDirType>(out attackDir2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag29);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out attackPoint);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag21);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out powerXz);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag26);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out powerY);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag14);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out attackFreezeFrames2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out hurtFreezeFrames);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out defenderFrictionAcceleration);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag45);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out cameraShakeId);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag22);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out hurtPosCorrect3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag5);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag33);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.ESubSkillType>(out subSkillType3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag23);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackType>(out attackType3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag37);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackDirType>(out attackDir);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out attackPoint2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag13);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out powerXz2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag24);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out powerY2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag25);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out attackFreezeFrames3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag46);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out hurtFreezeFrames3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag28);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out defenderFrictionAcceleration3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag47);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out cameraShakeId3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag9);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out hurtPosCorrect2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag34);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out dmgType);
					goto IL_2a76;
				case 224:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag6);
					if (b != 2)
					{
						num = 443;
						break;
					}
					goto IL_1c56;
				case 483:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackDirType>(out attackDir3);
					if (b != ExprUtility.Xor((1715253908), (1715253903)))
					{
						num = 246;
						break;
					}
					goto IL_1c56;
				case 490:
					value.AttackFreezeFrames3 = attackFreezeFrames3;
					goto IL_2b0e;
				case 238:
					if (3 <= b)
					{
						num = 82;
						break;
					}
					goto IL_3655;
				case 377:
					value.AttackType3 = attackType3;
					goto IL_0cab;
				case 197:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag14);
					if (b != 57)
					{
						num = 511;
						break;
					}
					goto IL_1c56;
				case 473:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag22);
					if (b != 65)
					{
						num = 374;
						break;
					}
					goto IL_1c56;
				case 87:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out breakParryTimes);
					if (b != 10)
					{
						num = 21;
						break;
					}
					goto IL_1c56;
				case 18:
					if ((0x23965891 ^ 597055631) <= b)
					{
						num = 119;
						break;
					}
					goto IL_5847;
				case 178:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag31);
					if (b != 13)
					{
						num = 289;
						break;
					}
					goto IL_1c56;
				case 248:
					if (36 <= b)
					{
						num = 52;
						break;
					}
					goto IL_1534;
				case 13:
					value.DmgPerHit = dmgPerHit;
					goto IL_4658;
				case 199:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out defenderFrictionAcceleration);
					if (b != 62)
					{
						num = 521;
						break;
					}
					goto IL_1c56;
				case 438:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EMoveType>(out moveType);
					if (b != (12))
					{
						num = 178;
						break;
					}
					goto IL_1c56;
				case 79:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackDirType>(out attackDir2);
					if (b != 50)
					{
						num = 301;
						break;
					}
					goto IL_1c56;
				case 308:
					value.CameraShakeId = cameraShakeId2;
					goto IL_36df;
				case 309:
					value.PowerY2 = powerY;
					goto IL_0e50;
				case 343:
					if (84 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0e84;
				case 211:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 244;
						break;
					}
					goto IL_1c56;
				case 334:
					value.modifyCameraShakeId2 = flag45;
					goto IL_0a8e;
				case 526:
					value.modifyDefenderFrictionAcceleration2 = flag4;
					goto IL_3318;
				case 336:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackType>(out attackType3);
					if (b != 71)
					{
						num = 145;
						break;
					}
					goto IL_1c56;
				case 335:
					if (5 <= b)
					{
						num = 488;
						break;
					}
					goto IL_2ade;
				case 145:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag37);
					if (b != 72)
					{
						num = 11;
						break;
					}
					goto IL_1c56;
				case 299:
					if ((2107430259 ^ 0x7D9CD543) <= b)
					{
						num = 545;
						break;
					}
					goto IL_4628;
				case 452:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag13);
					if (b != 76)
					{
						num = 251;
						break;
					}
					goto IL_1c56;
				case 369:
					value.MoveType = moveType;
					goto IL_29f6;
				case 100:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out attackPoint2);
					if (b != 75)
					{
						num = 452;
						break;
					}
					goto IL_1c56;
				case 92:
					if (47 <= b)
					{
						num = 38;
						break;
					}
					goto IL_4723;
				case 283:
					value.modifyAttackType3 = flag23;
					goto IL_0da9;
				case 389:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out defenderFrictionAcceleration3);
					if (b != 85)
					{
						num = 295;
						break;
					}
					goto IL_1c56;
				case 563:
					value.modifyAttackDir = flag39;
					goto IL_3053;
				case 186:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag8);
					if (b != ExprUtility.Multiply((-1705688535), (-2088206810)))
					{
						num = 502;
						break;
					}
					goto IL_1c56;
				case 424:
					value.HurtPosCorrect3 = hurtPosCorrect2;
					goto IL_5250;
				case 548:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != ExprUtility.Xor((568831901), (568831959)))
					{
						num = 160;
						break;
					}
					goto IL_1c56;
				case 41:
					if (34 <= b)
					{
						num = 550;
						break;
					}
					goto IL_678a;
				case 536:
					value.DefenderFrictionAcceleration3 = defenderFrictionAcceleration3;
					goto IL_209a;
				case 6:
					if (26 <= b)
					{
						num = 83;
						break;
					}
					goto IL_1807;
				case 380:
					if (82 <= b)
					{
						num = 338;
						break;
					}
					goto IL_145d;
				case 80:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackDirType>(out attackDir);
					if (b != 73)
					{
						num = 557;
						break;
					}
					goto IL_1c56;
				case 359:
					b2 = (byte)num2;
					num = ((b == b2) ? 194 : 85);
					break;
				case 426:
					if (31 <= b)
					{
						num = 150;
						break;
					}
					goto IL_09e7;
				case 427:
					if ((46) <= b)
					{
						num = 320;
						break;
					}
					goto IL_45fb;
				case 320:
					value.SubSkillType2 = subSkillType2;
					goto IL_45fb;
				case 88:
					if (58 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0e90;
				case 173:
					value.SubSkillType3 = subSkillType3;
					goto IL_30d2;
				case 507:
					if (ExprUtility.Xor((-1372218489), (-1372218429)) <= b)
					{
						num = 304;
						break;
					}
					goto IL_565a;
				case 544:
					value.modifyEffectAngleY = flag32;
					goto IL_0a39;
				case 273:
					if (2 <= b)
					{
						num = 180;
						break;
					}
					goto IL_1be2;
				case 428:
					value.ChangeDefTypes = changeDefTypes;
					goto IL_1c62;
				case 518:
					if ((46) <= b)
					{
						num = 392;
						break;
					}
					goto IL_3330;
				case 481:
					value.modifyMoveType = flag20;
					goto IL_4260;
				case 477:
					if (20 <= b)
					{
						num = 325;
						break;
					}
					goto IL_1ea2;
				case 414:
					if (80 <= b)
					{
						num = 95;
						break;
					}
					goto IL_35da;
				case 17:
					if (13 <= b)
					{
						num = 105;
						break;
					}
					goto IL_0dd2;
				case 222:
					if ((0x21E7AF9D ^ 568831959) <= b)
					{
						num = 232;
						break;
					}
					goto IL_1d1e;
				case 247:
					value.CameraShakeId3 = cameraShakeId3;
					goto IL_4427;
				case 353:
					value._isUserDisabled = isUserDisabled;
					goto IL_2da3;
				case 450:
					value.HurtPosCorrect = hurtPosCorrect;
					goto IL_33ce;
				case 56:
					value.AttackFreezeFrames2 = attackFreezeFrames2;
					goto IL_0e90;
				case 24:
					if (42 <= b)
					{
						num = 400;
						break;
					}
					goto IL_3100;
				case 114:
					value.modifyPowerY2 = flag26;
					goto IL_1ec8;
				case 479:
					value._isUserDisabled = isUserDisabled;
					value.isDefender = flag6;
					value.modifyskillTag = flag40;
					value.SkillTag = skillTag;
					value.modifyChangeDefTypes = flag2;
					value.ChangeDefTypes = changeDefTypes;
					value.modifyDodgeTypes = flag11;
					value.DodgeTypes = dodgeTypes;
					value.modifyBreakParryTimes = flag41;
					value.BreakParryTimes = breakParryTimes;
					value.modifyMoveType = flag20;
					value.MoveType = moveType;
					value.modifyEffectAngleX = flag31;
					value.EffectAngleX = effectAngleX;
					value.modifyEffectAngleY = flag32;
					value.EffectAngleY = effectAngleY;
					value.modifyEffectAngleZ = flag36;
					value.EffectAngleZ = effectAngleZ;
					value.modifyDmgPerHit = flag15;
					value.DmgPerHit = dmgPerHit;
					value.enableModify0 = flag18;
					value.modifySubSkillType = flag8;
					value.SubSkillType = subSkillType;
					value.modifyAttackType = flag38;
					value.AttackType = attackType2;
					value.modifyAttackDir = flag39;
					value.AttackDir = attackDir3;
					value.modifyAttackPoint = flag42;
					value.AttackPoint = attackPoint3;
					value.modifyPowerXz = flag43;
					value.PowerXz = powerXz3;
					value.modifyPowerY = flag30;
					value.PowerY = powerY3;
					value.modifyAttackFreezeFrames = flag17;
					value.AttackFreezeFrames = attackFreezeFrames;
					value.modifyHurtFreezeFrames = flag27;
					value.HurtFreezeFrames = hurtFreezeFrames2;
					value.modifyDefenderFrictionAcceleration = flag16;
					value.DefenderFrictionAcceleration = defenderFrictionAcceleration2;
					value.modifyCameraShakeId = flag44;
					value.CameraShakeId = cameraShakeId2;
					value.modifyHurtPosCorrect = flag12;
					value.HurtPosCorrect = hurtPosCorrect;
					value.enableModify1 = flag7;
					value.modifySubSkillType2 = flag10;
					value.SubSkillType2 = subSkillType2;
					value.modifyAttackType2 = flag19;
					value.AttackType2 = attackType;
					value.modifyAttackDir2 = flag35;
					value.AttackDir2 = attackDir2;
					value.modifyAttackPoint2 = flag29;
					value.AttackPoint2 = attackPoint;
					value.modifyPowerXz2 = flag21;
					value.PowerXz2 = powerXz;
					value.modifyPowerY2 = flag26;
					value.PowerY2 = powerY;
					value.modifyAttackFreezeFrames2 = flag14;
					value.AttackFreezeFrames2 = attackFreezeFrames2;
					value.modifyHurtFreezeFrames2 = flag;
					value.HurtFreezeFrames2 = hurtFreezeFrames;
					value.modifyDefenderFrictionAcceleration2 = flag4;
					value.DefenderFrictionAcceleration2 = defenderFrictionAcceleration;
					value.modifyCameraShakeId2 = flag45;
					value.CameraShakeId2 = cameraShakeId;
					value.modifyHurtPosCorrect2 = flag22;
					value.HurtPosCorrect2 = hurtPosCorrect3;
					value.enableModify2 = flag5;
					value.modifySubSkillType3 = flag33;
					value.SubSkillType3 = subSkillType3;
					value.modifyAttackType3 = flag23;
					value.AttackType3 = attackType3;
					value.modifyAttackDir3 = flag37;
					value.AttackDir3 = attackDir;
					value.modifyAttackPoint3 = flag3;
					value.AttackPoint3 = attackPoint2;
					value.modifyPowerXz3 = flag13;
					value.PowerXz3 = powerXz2;
					value.modifyPowerY3 = flag24;
					value.PowerY3 = powerY2;
					value.modifyAttackFreezeFrames3 = flag25;
					value.AttackFreezeFrames3 = attackFreezeFrames3;
					value.modifyHurtFreezeFrames3 = flag46;
					value.HurtFreezeFrames3 = hurtFreezeFrames3;
					value.modifyDefenderFrictionAcceleration3 = flag28;
					value.DefenderFrictionAcceleration3 = defenderFrictionAcceleration3;
					value.modifyCameraShakeId3 = flag47;
					value.CameraShakeId3 = cameraShakeId3;
					value.modifyHurtPosCorrect3 = flag9;
					value.HurtPosCorrect3 = hurtPosCorrect2;
					value.modifyDmgType = flag34;
					value.DmgType = dmgType;
					goto IL_2dd3;
				case 453:
					if (84 <= b)
					{
						num = 355;
						break;
					}
					goto IL_6842;
				case 165:
					if (47 <= b)
					{
						num = 276;
						break;
					}
					goto IL_603d;
				case 237:
					if ((12) <= b)
					{
						num = 369;
						break;
					}
					goto IL_29f6;
				case 89:
					value.modifyHurtPosCorrect = flag12;
					goto IL_1342;
				case 457:
					value.modifyPowerXz3 = flag13;
					goto IL_090d;
				case 269:
					value.HurtPosCorrect2 = hurtPosCorrect3;
					goto IL_33a6;
				case 392:
					value.SubSkillType2 = subSkillType2;
					goto IL_3330;
				case 83:
					value.modifyAttackDir = flag39;
					goto IL_1807;
				case 501:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag38);
					if (b != (24))
					{
						num = 221;
						break;
					}
					goto IL_1c56;
				case 226:
					value.modifyHurtPosCorrect2 = flag22;
					goto IL_53ee;
				case 204:
					if (91 <= b)
					{
						num = 537;
						break;
					}
					goto IL_2dd3;
				case 388:
					if (ExprUtility.Multiply((1701099547), (-457783901)) <= b)
					{
						num = 45;
						break;
					}
					goto IL_298f;
				case 474:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out defenderFrictionAcceleration);
					if (b != 62)
					{
						num = 460;
						break;
					}
					goto IL_1c56;
				case 32:
					value.PowerXz = powerXz3;
					goto IL_2ec7;
				case 141:
					if (39 <= b)
					{
						num = 312;
						break;
					}
					goto IL_1c4a;
				case 37:
					value.modifyAttackDir3 = flag37;
					goto IL_5227;
				case 403:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.ESubSkillType>(out subSkillType2);
					if (b != ExprUtility.Xor((-1358065151), (-1358065105)))
					{
						num = 327;
						break;
					}
					goto IL_1c56;
				case 528:
					if (ExprUtility.Multiply((-1623632489), (-1807565381)) <= b)
					{
						num = 434;
						break;
					}
					goto IL_535d;
				case 288:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out powerXz);
					if (b != (54))
					{
						num = 535;
						break;
					}
					goto IL_1c56;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag35);
					if (b != 49)
					{
						num = 79;
						break;
					}
					goto IL_1c56;
				case 133:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out powerY2);
					if (b != (79))
					{
						num = 310;
						break;
					}
					goto IL_1c56;
				case 213:
					if (5 <= b)
					{
						num = 181;
						break;
					}
					goto IL_2c2c;
				case 166:
					if (13 <= b)
					{
						num = 271;
						break;
					}
					goto IL_2deb;
				case 492:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out hurtPosCorrect2);
					if (b != ExprUtility.Add((-2053832094), (2053832183)))
					{
						num = 515;
						break;
					}
					goto IL_1c56;
				case 131:
					value.modifyDefenderFrictionAcceleration2 = flag4;
					goto IL_0c1b;
				case 203:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag32);
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 311;
						break;
					}
					goto IL_1c56;
				case 140:
					if (39 <= b)
					{
						num = 126;
						break;
					}
					goto IL_35ce;
				case 290:
					if (ExprUtility.Xor((-239410172), (-239410129)) <= b)
					{
						num = 175;
						break;
					}
					goto IL_690d;
				case 289:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out effectAngleX);
					if (b != 14)
					{
						num = 203;
						break;
					}
					goto IL_1c56;
				case 302:
					if ((25) <= b)
					{
						num = 225;
						break;
					}
					goto IL_5799;
				case 524:
					if (67 <= b)
					{
						num = 192;
						break;
					}
					goto IL_3356;
				case 110:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag14);
					if (b != 57)
					{
						num = 371;
						break;
					}
					goto IL_1c56;
				case 160:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out attackPoint2);
					if (b != 75)
					{
						num = 91;
						break;
					}
					goto IL_1c56;
				case 34:
					if (20 <= b)
					{
						num = 13;
						break;
					}
					goto IL_4658;
				case 409:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag10);
					if (b != 45)
					{
						num = 1;
						break;
					}
					goto IL_1c56;
				case 219:
					value.AttackDir2 = attackDir2;
					goto IL_5c75;
				case 371:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out attackFreezeFrames2);
					if (b != 58)
					{
						num = 236;
						break;
					}
					goto IL_1c56;
				case 444:
					if (10 <= b)
					{
						num = 144;
						break;
					}
					goto IL_2a8e;
				case 214:
					if (87 <= b)
					{
						num = 247;
						break;
					}
					goto IL_4427;
				case 419:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out hurtPosCorrect3);
					if (b != 66)
					{
						num = 439;
						break;
					}
					goto IL_1c56;
				case 350:
					value.modifyAttackPoint2 = flag29;
					goto IL_2366;
				case 506:
					value.CameraShakeId2 = cameraShakeId;
					goto IL_2ce0;
				case 49:
					value.modifyDefenderFrictionAcceleration3 = flag28;
					goto IL_0e84;
				case 242:
					value.ChangeDefTypes = changeDefTypes;
					goto IL_223f;
				case 266:
					if (87 <= b)
					{
						num = 164;
						break;
					}
					goto IL_1a00;
				case 342:
					if (16 <= b)
					{
						num = 541;
						break;
					}
					goto IL_3703;
				case 200:
					if (35 <= b)
					{
						num = 559;
						break;
					}
					goto IL_3fca;
				case 187:
					value.modifyDodgeTypes = flag11;
					goto IL_134e;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag27);
					if (b != 36)
					{
						num = 169;
						break;
					}
					goto IL_1c56;
				case 162:
					if (38 <= b)
					{
						num = 234;
						break;
					}
					goto IL_231d;
				case 245:
					value.AttackType = attackType2;
					goto IL_5d35;
				case 194:
					num = ((value == null) ? 341 : 495);
					break;
				case 439:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag5);
					if (b != 67)
					{
						num = 243;
						break;
					}
					goto IL_1c56;
				case 282:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out attackFreezeFrames);
					if (b != 35)
					{
						num = 436;
						break;
					}
					goto IL_1c56;
				case 390:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag12);
					if (b != ExprUtility.Add((-890109571), (890109613)))
					{
						num = 153;
						break;
					}
					goto IL_1c56;
				case 376:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag25);
					if (b != 80)
					{
						num = 63;
						break;
					}
					goto IL_1c56;
				case 471:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag23);
					if (b != 70)
					{
						num = 336;
						break;
					}
					goto IL_1c56;
				case 15:
					if (60 <= b)
					{
						num = 430;
						break;
					}
					goto IL_1838;
				case 527:
					value._isUserDisabled = isUserDisabled;
					goto IL_3e6c;
				case 96:
					value.modifyHurtPosCorrect2 = flag22;
					goto IL_3838;
				case 391:
					if (9 <= b)
					{
						num = 107;
						break;
					}
					goto IL_2f96;
				case 394:
					value.modifyMoveType = flag20;
					goto IL_45b4;
				case 38:
					value.modifyAttackType2 = flag19;
					goto IL_4723;
				case 448:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag17);
					if (b != 34)
					{
						num = 188;
						break;
					}
					goto IL_1c56;
				case 189:
					if (ExprUtility.Add((-2053832094), (2053832183)) <= b)
					{
						num = 424;
						break;
					}
					goto IL_5250;
				case 375:
					value.HurtFreezeFrames = hurtFreezeFrames2;
					goto IL_2d97;
				case 398:
					if (86 <= b)
					{
						num = 432;
						break;
					}
					goto IL_60ea;
				case 163:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ModifySubSkillParams)), ((b2)), ((b)));
					goto IL_2dd3;
				case 305:
					value.modifyDmgPerHit = flag15;
					goto IL_686b;
				case 413:
					value.DefenderFrictionAcceleration2 = defenderFrictionAcceleration;
					goto IL_439d;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanagedArray(ref changeDefTypes);
					if (b != 6)
					{
						num = 468;
						break;
					}
					goto IL_1c56;
				case 91:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag13);
					if (b != 76)
					{
						num = 324;
						break;
					}
					goto IL_1c56;
				case 400:
					value.modifyHurtPosCorrect = flag12;
					goto IL_3100;
				case 381:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out hurtFreezeFrames2);
					if (b != 37)
					{
						num = 152;
						break;
					}
					goto IL_1c56;
				case 8:
					if (41 <= b)
					{
						num = 257;
						break;
					}
					goto IL_382c;
				case 118:
					if (33 <= b)
					{
						num = 161;
						break;
					}
					goto IL_2337;
				case 239:
					value.PowerXz2 = powerXz;
					goto IL_1a85;
				case 298:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag9);
					if (b != 88)
					{
						num = 416;
						break;
					}
					goto IL_1c56;
				case 272:
					value.modifySubSkillType = flag8;
					goto IL_6157;
				case 446:
					num = ((value != null) ? 73 : 530);
					break;
				case 180:
					value.isDefender = flag6;
					goto IL_1be2;
				case 98:
					value.AttackPoint2 = attackPoint;
					goto IL_5dfe;
				case 491:
					value.enableModify2 = flag5;
					goto IL_360c;
				case 475:
					if (ExprUtility.Add((-253563510), (253563575)) <= b)
					{
						num = 226;
						break;
					}
					goto IL_53ee;
				case 46:
					if ((0x663CB294 ^ 1715253903) <= b)
					{
						num = 354;
						break;
					}
					goto IL_0992;
				case 416:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out hurtPosCorrect2);
					if (b != 89)
					{
						num = 440;
						break;
					}
					goto IL_1c56;
				case 396:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out dmgPerHit);
					if (b != ExprUtility.Multiply((-875938825), (1760768908)))
					{
						num = 228;
						break;
					}
					goto IL_1c56;
				case 337:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out powerY);
					if (b != 56)
					{
						num = 110;
						break;
					}
					goto IL_1c56;
				case 505:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EMoveType>(out moveType);
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 326;
						break;
					}
					goto IL_1c56;
				case 35:
					if (ExprUtility.Xor((886044102), (886044123)) <= b)
					{
						num = 123;
						break;
					}
					goto IL_58ac;
				case 365:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag5);
					if (b != 67)
					{
						num = 454;
						break;
					}
					goto IL_1c56;
				case 437:
					if (82 <= b)
					{
						num = 267;
						break;
					}
					goto IL_464c;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != (61))
					{
						num = 474;
						break;
					}
					goto IL_1c56;
				case 121:
					if (9 <= b)
					{
						num = 25;
						break;
					}
					goto IL_6185;
				case 557:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != (0x21E7AF9D ^ 568831959))
					{
						num = 100;
						break;
					}
					goto IL_1c56;
				case 181:
					value.modifyChangeDefTypes = flag2;
					goto IL_2c2c;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EAttackDirType>(out attackDir);
					if (b != 73)
					{
						num = 548;
						break;
					}
					goto IL_1c56;
				case 59:
					value.EffectAngleY = effectAngleY;
					goto IL_6741;
				case 86:
					if (50 <= b)
					{
						num = 532;
						break;
					}
					goto IL_527f;
				case 363:
					value.modifyHurtFreezeFrames2 = flag;
					goto IL_17d9;
				case 323:
					value = null;
					goto IL_2dd3;
				case 23:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ModifySubSkillParams)).OnAfterDeserialize();
						return;
					}
					IL_5f70:
					num = 388;
					break;
					IL_45b4:
					num = 237;
					break;
					IL_6157:
					num = 555;
					break;
					IL_60f6:
					num = 121;
					break;
					IL_2b0e:
					num = 437;
					break;
					IL_33ce:
					num = 65;
					break;
					IL_69fc:
					num = 44;
					break;
					IL_1e96:
					num = 518;
					break;
					IL_1a69:
					num = 88;
					break;
					IL_0eb2:
					num = 140;
					break;
					IL_32d8:
					num = 497;
					break;
					IL_330c:
					num = 205;
					break;
					IL_33a6:
					num = 524;
					break;
					IL_5d96:
					num = 189;
					break;
					IL_359c:
					num = 294;
					break;
					IL_2deb:
					num = 520;
					break;
					IL_0bf5:
					num = 513;
					break;
					IL_2ad2:
					num = 386;
					break;
					IL_1915:
					num = 417;
					break;
					IL_2c2c:
					num = 170;
					break;
					IL_2276:
					num = 464;
					break;
					IL_3838:
					num = 260;
					break;
					IL_220b:
					num = 130;
					break;
					IL_3318:
					num = 366;
					break;
					IL_53ee:
					num = 216;
					break;
					IL_33da:
					num = 538;
					break;
					IL_3100:
					num = 220;
					break;
					IL_4427:
					num = 387;
					break;
					IL_2a76:
					num = 479;
					break;
					IL_5c8f:
					num = 50;
					break;
					IL_1a85:
					num = 360;
					break;
					IL_3330:
					num = 165;
					break;
					IL_298f:
					num = 86;
					break;
					IL_1be2:
					num = 238;
					break;
					IL_0e90:
					num = 93;
					break;
					IL_2d7f:
					num = 453;
					break;
					IL_45fb:
					num = 92;
					break;
					IL_18c0:
					num = 39;
					break;
					IL_1807:
					num = 46;
					break;
					IL_1c8e:
					num = 342;
					break;
					IL_5250:
					num = 463;
					break;
					IL_4723:
					num = 299;
					break;
					IL_3e6c:
					num = 273;
					break;
					IL_29f6:
					num = 17;
					break;
					IL_1ec8:
					num = 418;
					break;
					IL_4332:
					num = 214;
					break;
					IL_4938:
					num = 476;
					break;
					IL_0e84:
					num = 529;
					break;
					IL_690d:
					num = 399;
					break;
					IL_4658:
					num = 496;
					break;
					IL_5d8a:
					num = 398;
					break;
					IL_2dd3:
					num = 373;
					break;
					IL_5d35:
					num = 6;
					break;
					IL_58ac:
					num = 539;
					break;
					IL_4203:
					num = 401;
					break;
					IL_145d:
					num = 22;
					break;
					IL_5c75:
					num = 407;
					break;
					IL_6741:
					num = 7;
					break;
					IL_6759:
					num = 414;
					break;
					IL_3053:
					num = 379;
					break;
					IL_1b7b:
					num = 35;
					break;
					IL_1838:
					num = 75;
					break;
					IL_1256:
					num = 391;
					break;
					IL_1d1e:
					num = 372;
					break;
					IL_223f:
					num = 261;
					break;
					IL_3655:
					num = 28;
					break;
					IL_1f55:
					num = 427;
					break;
					IL_6a1c:
					num2 = num3;
					num = 359;
					break;
					IL_5227:
					num = 352;
					break;
					IL_1bfa:
					num = 277;
					break;
					IL_209a:
					num = 196;
					break;
					IL_36df:
					num = 514;
					break;
					IL_678a:
					num = 200;
					break;
					IL_669a:
					num = 184;
					break;
					IL_62cf:
					num = 201;
					break;
					IL_090d:
					num = 528;
					break;
					IL_2225:
					num = 331;
					break;
					IL_382c:
					num = 24;
					break;
					IL_0a8e:
					num = 70;
					break;
					IL_30c6:
					num = 155;
					break;
					IL_1c62:
					num = 227;
					break;
					IL_5719:
					num = 383;
					break;
					IL_0cab:
					num = 445;
					break;
					IL_0d27:
					num = 19;
					break;
					IL_5db8:
					num = 302;
					break;
					IL_4674:
					num = 213;
					break;
					IL_5cfe:
					num = 235;
					break;
					IL_62db:
					num = 307;
					break;
					IL_35b4:
					num = 335;
					break;
					IL_35ce:
					num = 560;
					break;
					IL_1342:
					num = 290;
					break;
					IL_1451:
					num = 193;
					break;
					IL_2366:
					num = 330;
					break;
					IL_0a39:
					num = 217;
					break;
					IL_5d0a:
					num = 158;
					break;
					IL_0da9:
					num = 231;
					break;
					IL_33b2:
					num = 218;
					break;
					IL_360c:
					num = 507;
					break;
					IL_3dfd:
					num = 384;
					break;
					IL_4260:
					num = 54;
					break;
					IL_1439:
					num = 370;
					break;
					IL_0dd2:
					num = 27;
					break;
					IL_2c99:
					num = 278;
					break;
					IL_61e6:
					num = 410;
					break;
					IL_5e7c:
					num = 41;
					break;
					IL_1ea2:
					num = 296;
					break;
					IL_66a6:
					num = 466;
					break;
					IL_3423:
					num = 8;
					break;
					IL_35f4:
					num = 531;
					break;
					IL_535d:
					num = 522;
					break;
					IL_2a8e:
					num = 562;
					break;
					IL_464c:
					num = 4;
					break;
					IL_2337:
					num = 20;
					break;
					IL_60ea:
					num = 266;
					break;
					IL_30d2:
					num = 71;
					break;
					IL_5dfe:
					num = 262;
					break;
					IL_2ade:
					num = 351;
					break;
					IL_69f0:
					num = 429;
					break;
					IL_5eb7:
					num = 462;
					break;
					IL_0c1b:
					num = 229;
					break;
					IL_3703:
					num = 76;
					break;
					IL_14d8:
					num = 280;
					break;
					IL_1534:
					num = 230;
					break;
					IL_3fd6:
					num = 329;
					break;
					IL_2d97:
					num = 478;
					break;
					IL_36bb:
					num = 408;
					break;
					IL_2f96:
					num = 202;
					break;
					IL_0e68:
					num = 18;
					break;
					IL_64bd:
					num = 347;
					break;
					IL_6185:
					num = 444;
					break;
					IL_1445:
					num = 115;
					break;
					IL_1c56:
					num = 2;
					break;
					IL_1b87:
					num = 343;
					break;
					IL_3eed:
					num = 451;
					break;
					IL_603d:
					num = 156;
					break;
					IL_1909:
					num = 143;
					break;
					IL_3356:
					num = 111;
					break;
					IL_3740:
					num = 458;
					break;
					IL_66d4:
					num = 166;
					break;
					IL_1a00:
					num = 442;
					break;
					IL_0992:
					num = 447;
					break;
					IL_35da:
					num = 367;
					break;
					IL_65b7:
					num = 477;
					break;
					IL_134e:
					num = 509;
					break;
					IL_2ce0:
					num = 206;
					break;
					IL_6031:
					num = 61;
					break;
					IL_305f:
					num = 48;
					break;
					IL_5847:
					num = 426;
					break;
					IL_3f8e:
					num = 285;
					break;
					IL_1fdf:
					num = 361;
					break;
					IL_527f:
					num = 553;
					break;
					IL_686b:
					num = 34;
					break;
					IL_660f:
					num = 504;
					break;
					IL_2ec7:
					num = 138;
					break;
					IL_614b:
					num = 148;
					break;
					IL_0e50:
					num = 422;
					break;
					IL_3e37:
					num = 162;
					break;
					IL_1820:
					num = 380;
					break;
					IL_140a:
					num = 222;
					break;
					IL_3e86:
					num = 30;
					break;
					IL_519f:
					num = 127;
					break;
					IL_17d9:
					num = 15;
					break;
					IL_1f61:
					num = 204;
					break;
					IL_2da3:
					num = 431;
					break;
					IL_6842:
					num = 470;
					break;
					IL_3fca:
					num = 248;
					break;
					IL_30ba:
					num = 313;
					break;
					IL_565a:
					num = 420;
					break;
					IL_1c4a:
					num = 142;
					break;
					IL_65d9:
					num = 475;
					break;
					IL_5799:
					num = 345;
					break;
					IL_231d:
					num = 141;
					break;
					IL_4628:
					num = 29;
					break;
					IL_4607:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 211 : 120);
						break;
					}
					goto IL_1c56;
					IL_09e7:
					num = 459;
					break;
					IL_0c35:
					num = 499;
					break;
					IL_0c51:
					num = 349;
					break;
					IL_6477:
					num = 333;
					break;
					IL_0b8d:
					num = 176;
					break;
					IL_478e:
					num = 118;
					break;
					IL_0e36:
					num = 223;
					break;
					IL_6282:
					num = 508;
					break;
					IL_5e88:
					num = 469;
					break;
					IL_2f8a:
					num = 395;
					break;
					IL_630b:
					num = 362;
					break;
					IL_439d:
					num = 129;
					break;
				}
			}
		}
	}
}
