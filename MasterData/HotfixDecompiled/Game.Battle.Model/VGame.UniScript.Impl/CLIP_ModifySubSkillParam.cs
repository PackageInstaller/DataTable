namespace VGame.UniScript.Impl
{
	[Name("修改技能参数", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("战斗/技能参数")]
	[Attachable(new System.Type[] { typeof(ModifySubSkillParamTrack) })]
	[MemoryPackable(GenerateType.Object)]
	[Game.Base.UniScript.CanvasCore.Design.Description("修改技能参数区间不要重叠\n需要保证换人防御&格挡闪避攻击框在正确的修改技能参数区间内", "https://iwiki.woa.com/p/4017298874#%E4%BF%AE%E6%94%B9%E6%8A%80%E8%83%BD%E5%8F%82%E6%95%B0")]
	public class CLIP_ModifySubSkillParam : DurationActionClip, IfsSerializationCallbackReceiver, IMemoryPackable<CLIP_ModifySubSkillParam>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_ModifySubSkillParamFormatter : MemoryPackFormatter<CLIP_ModifySubSkillParam>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_ModifySubSkillParam value)
			{
				CLIP_ModifySubSkillParam.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_ModifySubSkillParam value)
			{
				CLIP_ModifySubSkillParam.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("clearAttackedTargets")]
		[MemoryPackOrder(1)]
		public bool clearAttackedTargets = (byte)(1) != 0;

		[fsSerializeAs("clearParryAttackedTargets")]
		[MemoryPackOrder(2)]
		public bool clearParryAttackedTargets = (byte)(1) != 0;

		[fsSerializeAs("clearFakeAttackedTargets")]
		[MemoryPackOrder(3)]
		public bool clearFakeAttackedTargets;

		[fsSerializeAs("param")]
		[MemoryPackOrder(0)]
		private CSubSkill serializedSubSkill;

		[NonSerialized]
		public CSubSkill subSkill;

		[NonSerialized]
		[fsHideInInspector]
		public CSubSkillOverride paramOverride;

		[fsSerializeAs("paramOverride")]
		[fsHideInInspector]
		[MemoryPackOrder(6)]
		private CSubSkillOverride serializedParamOverride;

		[fsSerializeAs("hc")]
		[MemoryPackOrder(5)]
		public bool useAtkCollider;

		[fsSerializeAs("hcnt")]
		[MemoryPackOrder(4)]
		public int hitCount = 1;

		[fsSerializeAs("sjt")]
		[MemoryPackOrder(7)]
		public bool enableSetJumpText;

		[fsSerializeAs("jtt")]
		[MemoryPackOrder(8)]
		public JumpTextDurationType JumpTextDurationType;

		[fsSerializeAs("jtd")]
		[MemoryPackOrder(9)]
		public FP jumpTextDuration = (FP)(1908845755);

		[fsSerializeAs("jts")]
		[MemoryPackOrder(10)]
		public FP jumpTextScale = (FP)(1);

		[fsSerializeAs("followTargetDuration")]
		[MemoryPackOrder(11)]
		public FP FollowTargetDuration = (FP)(0);

		[fsHideInInspector]
		public Dictionary<int, bool> hitTimeList;

		[fsHideInInspector]
		public ColliderInfo atkCollider;

		[fsHideInInspector]
		public CSubSkill oldSkill;

		[NonSerialized]
		[fsHideInInspector]
		public bool bEnter;

		public override string info
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 5;
					goto IL_000b;
				}
				goto IL_0057;
				IL_0057:
				num = 7;
				goto IL_000b;
				IL_000b:
				while (true)
				{
					switch (num)
					{
					case 1:
						return ZString.Format((string)("{0}[{1}段攻击]"), (string)(((ActionClip)(this)).info), (hitCount));
					case 4:
						num = (enableSetJumpText ? 3 : 6);
						continue;
					case 2:
						num = ((!enableSetJumpText) ? 1 : 0);
						continue;
					case 7:
						num = ((!useAtkCollider) ? 4 : 2);
						continue;
					case 6:
						return ((ActionClip)(this)).info;
					case 0:
						return ZString.Format((string)("{0}[{1}段攻击][跳字]"), (string)(((ActionClip)(this)).info), (hitCount));
					case 3:
						return ZString.Format((string)("{0}[跳字]"), (string)(((ActionClip)(this)).info));
					}
					break;
				}
				TraceRt.E0((444514151));
				goto IL_0057;
			}
		}

		public void EnsureRuntimeState()
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_017d;
			IL_017d:
			num = 10;
			goto IL_000b;
			IL_000b:
			CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam6 = default;
			ColliderInfo colliderInfo2 = default;
			CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam2 = default;
			Dictionary<int, bool> dictionary2 = default;
			CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam4 = default;
			CSubSkill cSubSkill2 = default;
			while (true)
			{
				CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam5;
				ColliderInfo colliderInfo;
				CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam3;
				CSubSkill cSubSkill;
				CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam;
				Dictionary<int, bool> dictionary;
				switch (num)
				{
				case 11:
					cLIP_ModifySubSkillParam5 = cLIP_ModifySubSkillParam6;
					colliderInfo = colliderInfo2;
					TraceRt.WO((colliderInfo), (ExprUtility.Add((-1479339141), (1765375869))));
					goto IL_01ed;
				case 1:
					cLIP_ModifySubSkillParam6.atkCollider = colliderInfo2;
					goto IL_0172;
				case 12:
					cLIP_ModifySubSkillParam2.hitTimeList = dictionary2;
					goto IL_00af;
				case 8:
					cLIP_ModifySubSkillParam4.oldSkill = cSubSkill2;
					goto IL_00c3;
				case 10:
					if (oldSkill == null)
					{
						num = 13;
						continue;
					}
					goto IL_00c3;
				case 13:
					cLIP_ModifySubSkillParam3 = this;
					cSubSkill = new CSubSkill();
					if (TraceRt.On)
					{
						cSubSkill2 = cSubSkill;
						cLIP_ModifySubSkillParam4 = cLIP_ModifySubSkillParam3;
						num = 0;
						continue;
					}
					goto IL_01b5;
				case 3:
					cLIP_ModifySubSkillParam = this;
					dictionary = new Dictionary<int, bool>();
					if (TraceRt.On)
					{
						dictionary2 = dictionary;
						cLIP_ModifySubSkillParam2 = cLIP_ModifySubSkillParam;
						num = 2;
						continue;
					}
					goto IL_01d0;
				case 4:
					if (hitTimeList == null)
					{
						num = 3;
						continue;
					}
					goto IL_00af;
				case 9:
					cLIP_ModifySubSkillParam5 = this;
					colliderInfo = new ColliderInfo();
					if (TraceRt.On)
					{
						colliderInfo2 = colliderInfo;
						cLIP_ModifySubSkillParam6 = cLIP_ModifySubSkillParam5;
						num = 11;
						continue;
					}
					goto IL_01ed;
				case 0:
					cLIP_ModifySubSkillParam3 = cLIP_ModifySubSkillParam4;
					cSubSkill = cSubSkill2;
					TraceRt.WO((cSubSkill), (ExprUtility.Add((-1387463231), (1722090797))));
					goto IL_01b5;
				case 6:
					if (atkCollider == null)
					{
						num = 9;
						continue;
					}
					goto IL_0172;
				case 2:
					cLIP_ModifySubSkillParam = cLIP_ModifySubSkillParam2;
					dictionary = dictionary2;
					TraceRt.WO((dictionary), (3773000));
					goto IL_01d0;
				case 7:
					{
						((ColliderInfo)(atkCollider)).Size = ((TSVector.one) * ((FP)(ExprUtility.Xor((1275490744), (1275590439)))));
						return;
					}
					IL_00af:
					num = 6;
					continue;
					IL_0172:
					num = 7;
					continue;
					IL_01d0:
					dictionary2 = dictionary;
					cLIP_ModifySubSkillParam2 = cLIP_ModifySubSkillParam;
					num = 12;
					continue;
					IL_01b5:
					cSubSkill2 = cSubSkill;
					cLIP_ModifySubSkillParam4 = cLIP_ModifySubSkillParam3;
					num = 8;
					continue;
					IL_01ed:
					colliderInfo2 = colliderInfo;
					cLIP_ModifySubSkillParam6 = cLIP_ModifySubSkillParam5;
					num = 1;
					continue;
					IL_00c3:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((289649430));
			goto IL_017d;
		}

		public void CalculateHitTime(Dictionary<int, bool> hit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_0186;
			IL_0186:
			num = 6;
			goto IL_000c;
			IL_000c:
			Dictionary<int, bool> dictionary = default;
			int num2 = default;
			int num3 = default;
			Dictionary<int, bool> dictionary2 = default;
			int num4 = default;
			FP fP = default;
			while (true)
			{
				Dictionary<int, bool> dictionary3;
				int num7;
				int num8;
				Dictionary<int, bool> dictionary4;
				switch (num)
				{
				case 7:
					dictionary3 = dictionary;
					num7 = num2;
					num8 = num3;
					TraceRt.WS((529360588));
					goto IL_0229;
				case 6:
					dictionary4 = hit;
					if (TraceRt.On)
					{
						dictionary2 = dictionary4;
						num = 2;
						continue;
					}
					goto IL_0209;
				case 2:
					dictionary4 = dictionary2;
					TraceRt.WS((409607927));
					goto IL_0209;
				case 3:
					if (num4 >= hitCount)
					{
						return;
					}
					num = 4;
					continue;
				case 4:
				{
					int num6 = TSMath.RoundToInt((((FP)(num4)) * (fP)));
					dictionary3 = hit;
					num7 = num6;
					num8 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num8;
						num2 = num7;
						dictionary = dictionary3;
						num = 7;
						continue;
					}
					goto IL_0229;
				}
				case 0:
				{
					dictionary2.Clear();
					int num5 = ((ActionClip)(this)).frames;
					fP = ((FP)(TSMath.Max((ExprUtility.Multiply((-1691519837), (0))), (num5 - ExprUtility.Xor((-2097817526), (-2097817525)))))) / ((FP)(TSMath.Max((ExprUtility.Xor((-2097817526), (-2097817525))), (hitCount - (1)))));
					num4 = 0;
					goto IL_0038;
				}
				case 5:
					{
						dictionary.TryAdd(num2, (byte)num3 != 0);
						num4 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0038;
					}
					IL_0038:
					num = 3;
					continue;
					IL_0209:
					dictionary2 = dictionary4;
					num = 0;
					continue;
					IL_0229:
					num3 = num8;
					num2 = num7;
					dictionary = dictionary3;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((492212673), (184344367))));
			goto IL_0186;
		}

		public CSubSkill GetEffectiveSubSkill()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				CSubSkill cSubSkill = new CSubSkill();
				((CLIP_ModifySubSkillParam)(this)).CopyEffectiveSubSkillTo((CSubSkill)(cSubSkill));
				return cSubSkill;
			}
			}
			TraceRt.E0((316225853));
			goto IL_0018;
		}

		public void CopyEffectiveSubSkillTo(CSubSkill target)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0061;
			IL_0061:
			num = 6;
			goto IL_000b;
			IL_000b:
			CSubSkill cSubSkill5 = default;
			ModifySubSkillParamTrack modifySubSkillParamTrack = default;
			CSubSkill cSubSkill = default;
			CSubSkillOverride cSubSkillOverride = default;
			CSubSkill cSubSkill2 = default;
			while (true)
			{
				CSubSkill cSubSkill3;
				CSubSkill cSubSkill4;
				switch (num)
				{
				case 6:
					if (target == null)
					{
						return;
					}
					num = 3;
					continue;
				case 0:
					cSubSkill5 = ((ModifySubSkillParamTrack)(modifySubSkillParamTrack)).GetBaseSubSkill();
					if (cSubSkill5 != null)
					{
						num = 9;
						continue;
					}
					goto IL_008c;
				case 1:
					cSubSkill3 = cSubSkill;
					cSubSkill4 = new CSubSkill();
					goto IL_015a;
				case 9:
				{
					((CSubSkill)(target)).Copy((CSubSkill)(cSubSkill5));
					CSubSkillOverride cSubSkillOverride2 = paramOverride;
					if (cSubSkillOverride2 == null)
					{
						cSubSkillOverride = cSubSkillOverride2;
						num = 7;
					}
					else
					{
						cSubSkillOverride = cSubSkillOverride2;
						num = 2;
					}
					continue;
				}
				case 8:
					cSubSkill3 = cSubSkill;
					cSubSkill4 = serializedSubSkill;
					if (cSubSkill4 == null)
					{
						cSubSkill2 = cSubSkill4;
						cSubSkill = cSubSkill3;
						num = 1;
						continue;
					}
					goto IL_015a;
				case 2:
					((CSubSkillOverride)(cSubSkillOverride)).ApplyTo((CSubSkill)(target));
					return;
				case 7:
					return;
				case 3:
					modifySubSkillParamTrack = ((ActionClip)(this)).parent as ModifySubSkillParamTrack;
					if (modifySubSkillParamTrack != null)
					{
						num = 0;
						continue;
					}
					goto IL_008c;
				case 4:
					cSubSkill3 = target;
					cSubSkill4 = subSkill;
					if (cSubSkill4 == null)
					{
						cSubSkill2 = cSubSkill4;
						cSubSkill = cSubSkill3;
						num = 8;
						continue;
					}
					goto IL_015a;
				case 10:
					{
						((CSubSkill)(cSubSkill)).Copy((CSubSkill)(cSubSkill2));
						return;
					}
					IL_015a:
					cSubSkill2 = cSubSkill4;
					cSubSkill = cSubSkill3;
					num = 10;
					continue;
					IL_008c:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((317310654));
			goto IL_0061;
		}

		private void SyncSerializedParamOverrideBeforeSerialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0054;
			IL_0054:
			num = 0;
			goto IL_0008;
			IL_0008:
			CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam = default;
			CSubSkillOverride cSubSkillOverride = default;
			while (true)
			{
				CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam2;
				CSubSkillOverride cSubSkillOverride2;
				switch (num)
				{
				case 2:
					cLIP_ModifySubSkillParam2 = cLIP_ModifySubSkillParam;
					cSubSkillOverride2 = cSubSkillOverride;
					TraceRt.WO((cSubSkillOverride2), (502678416));
					goto IL_0091;
				case 0:
					cLIP_ModifySubSkillParam2 = this;
					cSubSkillOverride2 = paramOverride;
					if (TraceRt.On)
					{
						cSubSkillOverride = cSubSkillOverride2;
						cLIP_ModifySubSkillParam = cLIP_ModifySubSkillParam2;
						num = 2;
						continue;
					}
					goto IL_0091;
				case 1:
					{
						cLIP_ModifySubSkillParam.serializedParamOverride = cSubSkillOverride;
						return;
					}
					IL_0091:
					cSubSkillOverride = cSubSkillOverride2;
					cLIP_ModifySubSkillParam = cLIP_ModifySubSkillParam2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-1872435717), (-1924807293))));
			goto IL_0054;
		}

		private void SyncSerializedParamOverrideAfterDeserialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0053;
			IL_0053:
			num = 0;
			goto IL_0008;
			IL_0008:
			CSubSkillOverride cSubSkillOverride = default;
			CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam = default;
			while (true)
			{
				CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam2;
				CSubSkillOverride cSubSkillOverride2;
				switch (num)
				{
				case 0:
					cLIP_ModifySubSkillParam2 = this;
					cSubSkillOverride2 = serializedParamOverride;
					if (TraceRt.On)
					{
						cSubSkillOverride = cSubSkillOverride2;
						cLIP_ModifySubSkillParam = cLIP_ModifySubSkillParam2;
						num = 1;
						continue;
					}
					goto IL_007f;
				case 1:
					cLIP_ModifySubSkillParam2 = cLIP_ModifySubSkillParam;
					cSubSkillOverride2 = cSubSkillOverride;
					TraceRt.WO((cSubSkillOverride2), (526387993));
					goto IL_007f;
				case 2:
					{
						cLIP_ModifySubSkillParam.paramOverride = cSubSkillOverride;
						return;
					}
					IL_007f:
					cSubSkillOverride = cSubSkillOverride2;
					cLIP_ModifySubSkillParam = cLIP_ModifySubSkillParam2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((86130042));
			goto IL_0053;
		}

		[MemoryPackOnSerializing]
		public void OnBeforeSerialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00cc;
			IL_00cc:
			num = 4;
			goto IL_000b;
			IL_000b:
			CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam = default;
			CSubSkill cSubSkill = default;
			CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam3 = default;
			object obj2 = default;
			int num3 = default;
			CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam5 = default;
			ModifySubSkillParamTrack modifySubSkillParamTrack = default;
			while (true)
			{
				CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam2;
				object obj;
				int num2;
				CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam4;
				object obj3;
				switch (num)
				{
				case 8:
					cLIP_ModifySubSkillParam2 = cLIP_ModifySubSkillParam;
					obj = cSubSkill;
					TraceRt.WO((obj), (62082948));
					goto IL_015c;
				case 6:
					cLIP_ModifySubSkillParam2 = cLIP_ModifySubSkillParam3;
					obj = obj2;
					if (TraceRt.On)
					{
						cSubSkill = (CSubSkill)obj;
						cLIP_ModifySubSkillParam = cLIP_ModifySubSkillParam2;
						num = 8;
						continue;
					}
					goto IL_015c;
				case 5:
					if (num3 == 0)
					{
						cLIP_ModifySubSkillParam5 = this;
						num = 9;
					}
					else
					{
						cLIP_ModifySubSkillParam5 = this;
						num = 3;
					}
					continue;
				case 1:
					num2 = ((((ModifySubSkillParamTrack)(modifySubSkillParamTrack)).GetBaseSubSkill() != null) ? 1 : 0);
					goto IL_0118;
				case 3:
					cLIP_ModifySubSkillParam4 = cLIP_ModifySubSkillParam5;
					obj3 = null;
					goto IL_013e;
				case 9:
					cLIP_ModifySubSkillParam4 = cLIP_ModifySubSkillParam5;
					obj3 = subSkill;
					goto IL_013e;
				case 4:
					((CLIP_ModifySubSkillParam)(this)).SyncSerializedParamOverrideBeforeSerialize();
					modifySubSkillParamTrack = ((ActionClip)(this)).parent as ModifySubSkillParamTrack;
					num = ((modifySubSkillParamTrack == null) ? 7 : 1);
					continue;
				case 7:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0118;
				case 2:
					{
						cLIP_ModifySubSkillParam.serializedSubSkill = cSubSkill;
						return;
					}
					IL_013e:
					obj2 = obj3;
					cLIP_ModifySubSkillParam3 = cLIP_ModifySubSkillParam4;
					num = 6;
					continue;
					IL_0118:
					num3 = num2;
					num = 5;
					continue;
					IL_015c:
					cSubSkill = (CSubSkill)obj;
					cLIP_ModifySubSkillParam = cLIP_ModifySubSkillParam2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((90353257));
			goto IL_00cc;
		}

		[MemoryPackOnDeserialized]
		public void OnAfterDeserialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0075;
			IL_0075:
			num = 3;
			goto IL_0008;
			IL_0008:
			CSubSkill cSubSkill = default;
			CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam = default;
			while (true)
			{
				CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam2;
				CSubSkill cSubSkill2;
				switch (num)
				{
				case 3:
					((CLIP_ModifySubSkillParam)(this)).SyncSerializedParamOverrideAfterDeserialize();
					cLIP_ModifySubSkillParam2 = this;
					cSubSkill2 = serializedSubSkill;
					if (TraceRt.On)
					{
						cSubSkill = cSubSkill2;
						cLIP_ModifySubSkillParam = cLIP_ModifySubSkillParam2;
						num = 0;
						continue;
					}
					goto IL_0093;
				case 0:
					cLIP_ModifySubSkillParam2 = cLIP_ModifySubSkillParam;
					cSubSkill2 = cSubSkill;
					TraceRt.WO((cSubSkill2), (380941767));
					goto IL_0093;
				case 1:
					{
						cLIP_ModifySubSkillParam.subSkill = cSubSkill;
						return;
					}
					IL_0093:
					cSubSkill = cSubSkill2;
					cLIP_ModifySubSkillParam = cLIP_ModifySubSkillParam2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((119190069));
			goto IL_0075;
		}

		static CLIP_ModifySubSkillParam()
		{
			CLIP_ModifySubSkillParam.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2341_default;
			__obf_state_2341_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_ModifySubSkillParam>)(new CLIP_ModifySubSkillParamFormatter()));
				goto IL_006e;
			__obf_state_2341_1:
				if (!MemoryPackFormatterProvider.IsRegistered<JumpTextDurationType>())
				{
					goto __obf_state_2341_5;
				}
				return;
			__obf_state_2341_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<JumpTextDurationType>)(new UnmanagedFormatter<JumpTextDurationType>()));
				return;
			__obf_state_2341_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_ModifySubSkillParam>())
				{
					goto __obf_state_2341_0;
				}
				goto IL_006e;
			__obf_state_2341_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_ModifySubSkillParam[]>())
				{
					goto __obf_state_2341_2;
				}
				goto IL_004d;
			__obf_state_2341_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_ModifySubSkillParam[]>)(new ArrayFormatter<CLIP_ModifySubSkillParam>()));
					goto IL_004d;
				}
			IL_006e:
				goto __obf_state_2341_3;
			IL_004d:
				goto __obf_state_2341_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_ModifySubSkillParam? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			CLIP_ModifySubSkillParam? obj = value;
			if (obj != null)
			{
				((CLIP_ModifySubSkillParam)(obj)).OnBeforeSerialize();
			}
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 17 : 17);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._length, in value._uid);
			writer.WritePackable(in value.serializedSubSkill);
			writer.WriteUnmanaged(in value.clearAttackedTargets, in value.clearParryAttackedTargets, in value.clearFakeAttackedTargets, in value.hitCount, in value.useAtkCollider);
			writer.WriteValue(in value.serializedParamOverride);
			writer.WriteUnmanaged(in value.enableSetJumpText, in value.JumpTextDurationType, in value.jumpTextDuration, in value.jumpTextScale, in value.FollowTargetDuration);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_ModifySubSkillParam? value)
		{
			int num = 42;
			byte b = default;
			FP fP4 = default;
			bool flag2 = default;
			bool enable = default;
			FP fP3 = default;
			int uid = default;
			FP fP = default;
			bool flag4 = default;
			int num3 = default;
			bool flag5 = default;
			bool flag3 = default;
			FP fP2 = default;
			int id = default;
			CSubSkill cSubSkill = default;
			CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam = default;
			byte b2 = default;
			int num2 = default;
			CSubSkillOverride cSubSkillOverride = default;
			bool flag = default;
			JumpTextDurationType jumpTextDurationType = default;
			FP followTargetDuration = default;
			while (true)
			{
				switch (num)
				{
				case 107:
					if (5 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0250;
				case 114:
					if ((12) <= b)
					{
						num = 21;
						break;
					}
					goto IL_08bd;
				case 51:
					value.jumpTextScale = fP4;
					goto IL_0cd3;
				case 9:
					value.clearAttackedTargets = flag2;
					goto IL_116d;
				case 68:
					value._enable = enable;
					goto IL_0e36;
				case 48:
					value._enable = enable;
					goto IL_1416;
				case 39:
					if (8 <= b)
					{
						num = 32;
						break;
					}
					goto IL_05f6;
				case 117:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 67;
						break;
					}
					goto IL_0b89;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 5)
					{
						num = 43;
						break;
					}
					goto IL_0b89;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_0b89;
				case 5:
					value._startTime = fP;
					goto IL_06f4;
				case 103:
					if (17 <= b)
					{
						num = 33;
						break;
					}
					goto IL_06a0;
				case 16:
					value._uid = uid;
					goto IL_0250;
				case 15:
					value.jumpTextDuration = fP3;
					goto IL_02ea;
				case 105:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != 9)
					{
						num = 34;
						break;
					}
					goto IL_0b89;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 23;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 17 : 17);
					num = 106;
					break;
				case 81:
					value.useAtkCollider = flag5;
					goto IL_0902;
				case 18:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 96;
						break;
					}
					goto IL_0ff5;
				case 111:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 38;
						break;
					}
					goto IL_0b89;
				case 100:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0467;
				case 65:
					if (13 <= b)
					{
						num = 29;
						break;
					}
					goto IL_057e;
				case 80:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 8)
					{
						num = 105;
						break;
					}
					goto IL_0b89;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 4)
					{
						num = 46;
						break;
					}
					goto IL_0b89;
				case 52:
					if ((1) <= b)
					{
						num = 86;
						break;
					}
					goto IL_070c;
				case 13:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_06f4;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP4);
					if (b != 16)
					{
						num = 49;
						break;
					}
					goto IL_0b89;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 7)
					{
						num = 80;
						break;
					}
					goto IL_0b89;
				case 36:
					value._id = id;
					goto IL_112b;
				case 0:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 92;
						break;
					}
					goto IL_0e12;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 8)
					{
						num = 73;
						break;
					}
					goto IL_0b89;
				case 92:
					value.jumpTextDuration = fP3;
					goto IL_0e12;
				case 37:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 36;
						break;
					}
					goto IL_112b;
				case 115:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 93;
						break;
					}
					goto IL_0b89;
				case 19:
					if (2 <= b)
					{
						num = 91;
						break;
					}
					goto IL_102d;
				case 63:
					value.serializedSubSkill = cSubSkill;
					goto IL_0473;
				case 40:
				{
					CLIP_ModifySubSkillParam? obj = value;
					if (obj == null)
					{
						cLIP_ModifySubSkillParam = obj;
						num = 4;
					}
					else
					{
						cLIP_ModifySubSkillParam = obj;
						num = 30;
					}
					break;
				}
				case 47:
					if ((12) <= b)
					{
						num = 97;
						break;
					}
					goto IL_10c6;
				case 25:
					if (7 <= b)
					{
						num = 9;
						break;
					}
					goto IL_116d;
				case 8:
					if (9 <= b)
					{
						num = 54;
						break;
					}
					goto IL_080c;
				case 31:
					num = ((b <= b2) ? 110 : 62);
					break;
				case 23:
					value = null;
					goto IL_06a0;
				case 2:
					value.clearFakeAttackedTargets = flag4;
					goto IL_0437;
				case 83:
					if (4 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0276;
				case 56:
					if (14 <= b)
					{
						num = 27;
						break;
					}
					goto IL_1039;
				case 99:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, FP, int>(out id, out fP, out enable, out fP2, out uid);
					cSubSkill = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<CSubSkill>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool, int, bool>(out flag2, out flag3, out flag4, out num2, out flag5);
					cSubSkillOverride = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<CSubSkillOverride>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, JumpTextDurationType, FP, FP, FP>(out flag, out jumpTextDurationType, out fP3, out fP4, out followTargetDuration);
					goto IL_04e0;
				case 74:
					value.clearParryAttackedTargets = flag3;
					goto IL_0fcf;
				case 113:
					value.serializedSubSkill = cSubSkill;
					goto IL_107f;
				case 29:
					value.enableSetJumpText = flag;
					goto IL_057e;
				case 87:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 71;
						break;
					}
					goto IL_0b6d;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag5);
					if (b != 11)
					{
						num = 45;
						break;
					}
					goto IL_0b89;
				case 17:
					if (14 <= b)
					{
						num = 88;
						break;
					}
					goto IL_0d87;
				case 75:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 115;
						break;
					}
					goto IL_0b89;
				case 77:
					if (13 <= b)
					{
						num = 76;
						break;
					}
					goto IL_1265;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != 9)
					{
						num = 78;
						break;
					}
					goto IL_0b89;
				case 91:
					value._startTime = fP;
					goto IL_102d;
				case 98:
					value = new CLIP_ModifySubSkillParam();
					num = (MemoryPackSerializer.release ? 52 : 37);
					break;
				case 62:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_ModifySubSkillParam)), ((b2)), ((b)));
					goto IL_06a0;
				case 118:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 15;
						break;
					}
					goto IL_02ea;
				case 11:
					if (16 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0cd3;
				case 112:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref cSubSkill);
					if (b != 6)
					{
						num = 22;
						break;
					}
					goto IL_0b89;
				case 95:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					fP2 = value._length;
					uid = value._uid;
					cSubSkill = value.serializedSubSkill;
					flag2 = value.clearAttackedTargets;
					flag3 = value.clearParryAttackedTargets;
					flag4 = value.clearFakeAttackedTargets;
					num2 = value.hitCount;
					flag5 = value.useAtkCollider;
					cSubSkillOverride = value.serializedParamOverride;
					flag = value.enableSetJumpText;
					jumpTextDurationType = value.JumpTextDurationType;
					fP3 = value.jumpTextDuration;
					fP4 = value.jumpTextScale;
					followTargetDuration = value.FollowTargetDuration;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref cSubSkill);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag5);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref cSubSkillOverride);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<JumpTextDurationType>(out jumpTextDurationType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP4);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out followTargetDuration);
					goto IL_1259;
				case 70:
					if (17 <= b)
					{
						num = 6;
						break;
					}
					goto IL_06a0;
				case 12:
					value.clearAttackedTargets = flag2;
					goto IL_0467;
				case 60:
					value._length = fP2;
					goto IL_0276;
				case 102:
					if (8 <= b)
					{
						num = 74;
						break;
					}
					goto IL_0fcf;
				case 28:
					if (16 <= b)
					{
						num = 82;
						break;
					}
					goto IL_119d;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 10)
					{
						num = 72;
						break;
					}
					goto IL_0b89;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref cSubSkillOverride);
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 84;
						break;
					}
					goto IL_0b89;
				case 97:
					value.serializedParamOverride = cSubSkillOverride;
					goto IL_10c6;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<JumpTextDurationType>(out jumpTextDurationType);
					if (b != 14)
					{
						num = 101;
						break;
					}
					goto IL_0b89;
				case 61:
					value._uid = uid;
					goto IL_0dfa;
				case 106:
					b2 = (byte)num3;
					num = ((b == b2) ? 55 : 31);
					break;
				case 33:
					value.FollowTargetDuration = followTargetDuration;
					goto IL_06a0;
				case 101:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 14;
						break;
					}
					goto IL_0b89;
				case 53:
					if (6 <= b)
					{
						num = 113;
						break;
					}
					goto IL_107f;
				case 32:
					value.clearParryAttackedTargets = flag3;
					goto IL_05f6;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out followTargetDuration);
					_ = 17;
					goto IL_0b89;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP4);
					if (b != 16)
					{
						num = 41;
						break;
					}
					goto IL_0b89;
				case 94:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 75;
						break;
					}
					goto IL_0b89;
				case 64:
					if (10 <= b)
					{
						num = 20;
						break;
					}
					goto IL_1244;
				case 93:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 5)
					{
						num = 112;
						break;
					}
					goto IL_0b89;
				case 54:
					value.clearFakeAttackedTargets = flag4;
					goto IL_080c;
				case 55:
					num = ((value == null) ? 99 : 95);
					break;
				case 89:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag5);
					if (b != 11)
					{
						num = 104;
						break;
					}
					goto IL_0b89;
				case 88:
					value.JumpTextDurationType = jumpTextDurationType;
					goto IL_0d87;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 13)
					{
						num = 69;
						break;
					}
					goto IL_0b89;
				case 86:
					value._id = id;
					goto IL_070c;
				case 57:
					if (3 <= b)
					{
						num = 48;
						break;
					}
					goto IL_1416;
				case 71:
					value._length = fP2;
					goto IL_0b6d;
				case 116:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					fP2 = value._length;
					uid = value._uid;
					cSubSkill = value.serializedSubSkill;
					flag2 = value.clearAttackedTargets;
					flag3 = value.clearParryAttackedTargets;
					flag4 = value.clearFakeAttackedTargets;
					num2 = value.hitCount;
					flag5 = value.useAtkCollider;
					cSubSkillOverride = value.serializedParamOverride;
					flag = value.enableSetJumpText;
					jumpTextDurationType = value.JumpTextDurationType;
					fP3 = value.jumpTextDuration;
					fP4 = value.jumpTextScale;
					followTargetDuration = value.FollowTargetDuration;
					goto IL_0818;
				case 108:
					if (9 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0437;
				case 4:
					return;
				case 85:
					if (10 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0555;
				case 104:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref cSubSkillOverride);
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 66;
						break;
					}
					goto IL_0b89;
				case 96:
					value.useAtkCollider = flag5;
					goto IL_0ff5;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<JumpTextDurationType>(out jumpTextDurationType);
					if (b != 14)
					{
						num = 117;
						break;
					}
					goto IL_0b89;
				case 27:
					value.JumpTextDurationType = jumpTextDurationType;
					goto IL_1039;
				case 110:
					num = ((value != null) ? 116 : 3);
					break;
				case 84:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 13)
					{
						num = 26;
						break;
					}
					goto IL_0b89;
				case 90:
					if (5 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0dfa;
				case 82:
					value.jumpTextScale = fP4;
					goto IL_119d;
				case 1:
					if (6 <= b)
					{
						num = 63;
						break;
					}
					goto IL_0473;
				case 21:
					value.serializedParamOverride = cSubSkillOverride;
					goto IL_08bd;
				case 20:
					value.hitCount = num2;
					goto IL_1244;
				case 50:
					if (11 <= b)
					{
						num = 81;
						break;
					}
					goto IL_0902;
				case 35:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._length = fP2;
					value._uid = uid;
					value.serializedSubSkill = cSubSkill;
					value.clearAttackedTargets = flag2;
					value.clearParryAttackedTargets = flag3;
					value.clearFakeAttackedTargets = flag4;
					value.hitCount = num2;
					value.useAtkCollider = flag5;
					value.serializedParamOverride = cSubSkillOverride;
					value.enableSetJumpText = flag;
					value.JumpTextDurationType = jumpTextDurationType;
					value.jumpTextDuration = fP3;
					value.jumpTextScale = fP4;
					value.FollowTargetDuration = followTargetDuration;
					goto IL_06a0;
				case 59:
					if (value == null)
					{
						goto IL_04e0;
					}
					goto IL_1259;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 94;
						break;
					}
					goto IL_0b89;
				case 24:
					value.hitCount = num2;
					goto IL_0555;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out followTargetDuration);
					if (b != 17)
					{
					}
					goto IL_0b89;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 10)
					{
						num = 89;
						break;
					}
					goto IL_0b89;
				case 3:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					fP2 = default;
					uid = 0;
					cSubSkill = null;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag3 = (byte)(0) != 0;
					flag4 = (byte)(0) != 0;
					num2 = 0;
					flag5 = (byte)(0) != 0;
					cSubSkillOverride = null;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					jumpTextDurationType = (JumpTextDurationType)(0);
					fP3 = default;
					fP4 = default;
					followTargetDuration = default;
					goto IL_0818;
				case 79:
					if (3 <= b)
					{
						num = 68;
						break;
					}
					goto IL_0e36;
				case 109:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 7)
					{
						num = 10;
						break;
					}
					goto IL_0b89;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref cSubSkill);
					if (b != 6)
					{
						num = 109;
						break;
					}
					goto IL_0b89;
				case 6:
					value.FollowTargetDuration = followTargetDuration;
					goto IL_06a0;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 111;
						break;
					}
					goto IL_0b89;
				case 76:
					value.enableSetJumpText = flag;
					goto IL_1265;
				case 30:
					{
						((CLIP_ModifySubSkillParam)(cLIP_ModifySubSkillParam)).OnAfterDeserialize();
						return;
					}
					IL_0473:
					num = 100;
					break;
					IL_0cd3:
					num = 103;
					break;
					IL_102d:
					num = 57;
					break;
					IL_06a0:
					num = 40;
					break;
					IL_06f4:
					num = 79;
					break;
					IL_0555:
					num = 18;
					break;
					IL_0818:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 7 : 58);
						break;
					}
					goto IL_0b89;
					IL_0e12:
					num = 28;
					break;
					IL_112b:
					num = 13;
					break;
					IL_0250:
					num = 1;
					break;
					IL_1244:
					num = 50;
					break;
					IL_070c:
					num = 19;
					break;
					IL_08bd:
					num = 65;
					break;
					IL_0dfa:
					num = 53;
					break;
					IL_0b89:
					num = 59;
					break;
					IL_057e:
					num = 56;
					break;
					IL_119d:
					num = 70;
					break;
					IL_1259:
					num = 35;
					break;
					IL_0467:
					num = 39;
					break;
					IL_05f6:
					num = 108;
					break;
					IL_0ff5:
					num = 114;
					break;
					IL_1265:
					num = 17;
					break;
					IL_0902:
					num = 47;
					break;
					IL_0d87:
					num = 0;
					break;
					IL_1416:
					num = 87;
					break;
					IL_0b6d:
					num = 107;
					break;
					IL_107f:
					num = 25;
					break;
					IL_0fcf:
					num = 8;
					break;
					IL_04e0:
					num = 98;
					break;
					IL_1039:
					num = 118;
					break;
					IL_116d:
					num = 102;
					break;
					IL_0276:
					num = 90;
					break;
					IL_0437:
					num = 85;
					break;
					IL_0e36:
					num = 83;
					break;
					IL_080c:
					num = 64;
					break;
					IL_02ea:
					num = 11;
					break;
					IL_10c6:
					num = 77;
					break;
				}
			}
		}
	}
}
