namespace VGame.UniScript.Impl
{
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[Name("播放角色动画", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("动画")]
	[ExecuteInEdit]
	[MemoryPackable(GenerateType.Object)]
	[MovedFrom(true, "VGame.UniScript.Impl", "Game.ModelView", "CLIP_PlayAnimation")]
	public class CLIP_PlayAnimation : ActionClip, IResourceMapping, IMemoryPackable<CLIP_PlayAnimation>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_PlayAnimationFormatter : MemoryPackFormatter<CLIP_PlayAnimation>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_PlayAnimation value)
			{
				CLIP_PlayAnimation.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_PlayAnimation value)
			{
				CLIP_PlayAnimation.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		private string _animationClipKey;

		[NonSerialized]
		private string _animationClipKey_enemy;

		[NonSerialized]
		private Dictionary<string, AnimInfoData> _animInfoMap;

		[NonSerialized]
		private string _animInfoPath;

		[NonSerialized]
		[MemoryPackIgnore]
		private IClipPlayAnimationView view;

		public static Func<CLIP_PlayAnimation, IClipPlayAnimationView> ViewFactory;

		public static IClipPlayAnimationPresentation Presentation;

		public float ExitFade;

		[fsSerializeAs("ob")]
		[MemoryPackOrder(0)]
		public bool overrideBlend;

		[fsSerializeAs("blendIn")]
		[MemoryPackOrder(1)]
		public FP _blendIn = (FP)(-950000248);

		[fsSerializeAs("sf")]
		[MemoryPackOrder(2)]
		public int startCutFrame;

		[fsSerializeAs("ef")]
		[MemoryPackOrder(3)]
		public int endCutFrame;

		[fsSerializeAs("aid")]
		[MemoryPackOrder(4)]
		[MemoryPackInclude]
		private int _animationClipConfigId;

		[fsSerializeAs("aide")]
		[MemoryPackOrder(9)]
		[MemoryPackInclude]
		private int _animationClipConfigId_enemy;

		[fsSerializeAs("pe")]
		[MemoryPackOrder(5)]
		public bool playEffect = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[fsSerializeAs("astl")]
		[MemoryPackOrder(6)]
		public bool autoScaleTimeline;

		[fsSerializeAs("useSpecialModel")]
		[MemoryPackOrder(7)]
		public bool useSpecialModel;

		[fsSerializeAs("useCulling")]
		[MemoryPackOrder(8)]
		public bool useCulling = (byte)(1) != 0;

		[fsHideInInspector]
		public FP startPlayTime;

		[fsHideInInspector]
		public FP lastTime;

		[fsHideInInspector]
		public FP lastViewTime;

		[fsHideInInspector]
		public bool skipThisFrame;

		[NonSerialized]
		public string variantEffectKey;

		[NonSerialized]
		public readonly Dictionary<AnimSkillPoseRange, bool> skillPoseTriggeredStates = new Dictionary<AnimSkillPoseRange, bool>();

		[NonSerialized]
		public readonly Dictionary<AnimSetWarpTargetOffset, bool> motionWarpTriggeredStates = new Dictionary<AnimSetWarpTargetOffset, bool>();

		[NonSerialized]
		public readonly Dictionary<AnimSetAgainstOffset, bool> againstOffsetTriggeredStates = new Dictionary<AnimSetAgainstOffset, bool>();

		[NonSerialized]
		public Unit cachedUnit;

		[NonSerialized]
		public SkillComponent cachedSkillComp;

		[NonSerialized]
		public SimpleMoveComponent cachedMoveComp;

		[ResourceMapping(EResourceMappingType.Asset, 3)]
		public string AnimationClipKey
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0101;
				IL_0101:
				num = 6;
				goto IL_0008;
				IL_0008:
				string result = default;
				CAnimation cAnimation = default;
				CAnimationPrefix cAnimationPrefix = default;
				object obj = default;
				CLIP_PlayAnimation cLIP_PlayAnimation = default;
				while (true)
				{
					CLIP_PlayAnimation cLIP_PlayAnimation2;
					object obj2;
					switch (num)
					{
					case 7:
						return _animationClipKey;
					case 4:
						cLIP_PlayAnimation2 = this;
						obj2 = (result = ((CAnimation)(cAnimation)).GetAnimFinalKey((CAnimationPrefix)(cAnimationPrefix)));
						if (TraceRt.On)
						{
							obj = obj2;
							cLIP_PlayAnimation = cLIP_PlayAnimation2;
							num = 5;
							continue;
						}
						goto IL_014b;
					case 6:
						num = (string.IsNullOrEmpty(_animationClipKey) ? 0 : 7);
						continue;
					case 2:
						if (!string.IsNullOrEmpty(((CAnimation)(cAnimation)).AddressableKey))
						{
							num = 4;
							continue;
						}
						goto IL_015a;
					case 0:
						cAnimationPrefix = ((CLIP_PlayAnimation)(this)).animPrefixConf;
						cAnimation = ((CLIP_PlayAnimation)(this)).animConf;
						if (cAnimationPrefix != null && cAnimation != null)
						{
							num = 2;
							continue;
						}
						goto IL_015a;
					case 5:
						cLIP_PlayAnimation2 = cLIP_PlayAnimation;
						obj2 = obj;
						TraceRt.WO((obj2), (ExprUtility.Xor((1245316342), (1158628955))));
						goto IL_014b;
					case 3:
						{
							cLIP_PlayAnimation._animationClipKey = (string)obj;
							return result;
						}
						IL_014b:
						obj = obj2;
						cLIP_PlayAnimation = cLIP_PlayAnimation2;
						num = 3;
						continue;
						IL_015a:
						return "";
					}
					break;
				}
				TraceRt.E0((236100238));
				goto IL_0101;
			}
		}

		public string AnimationClipKey_enemy
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 4;
					goto IL_000b;
				}
				goto IL_00f5;
				IL_00f5:
				num = 7;
				goto IL_000b;
				IL_000b:
				CLIP_PlayAnimation cLIP_PlayAnimation = default;
				object obj = default;
				CAnimation cAnimation = default;
				string result = default;
				CAnimationPrefix cAnimationPrefix = default;
				while (true)
				{
					CLIP_PlayAnimation cLIP_PlayAnimation2;
					object obj2;
					switch (num)
					{
					case 0:
						cLIP_PlayAnimation2 = cLIP_PlayAnimation;
						obj2 = obj;
						TraceRt.WO((obj2), (119560849));
						goto IL_0139;
					case 5:
						if (!string.IsNullOrEmpty(((CAnimation)(cAnimation)).AddressableKey))
						{
							num = 6;
							continue;
						}
						goto IL_0148;
					case 6:
						cLIP_PlayAnimation2 = this;
						obj2 = (result = ((CAnimation)(cAnimation)).GetAnimFinalKey((CAnimationPrefix)(cAnimationPrefix)));
						if (TraceRt.On)
						{
							obj = obj2;
							cLIP_PlayAnimation = cLIP_PlayAnimation2;
							num = 0;
							continue;
						}
						goto IL_0139;
					case 2:
						return _animationClipKey_enemy;
					case 7:
						num = (string.IsNullOrEmpty(_animationClipKey_enemy) ? 1 : 2);
						continue;
					case 1:
						cAnimationPrefix = ((CLIP_PlayAnimation)(this)).animPrefixConf;
						cAnimation = ((CLIP_PlayAnimation)(this)).animConf_enemy;
						if (cAnimationPrefix != null && cAnimation != null)
						{
							num = 5;
							continue;
						}
						goto IL_0148;
					case 3:
						{
							cLIP_PlayAnimation._animationClipKey_enemy = (string)obj;
							return result;
						}
						IL_0139:
						obj = obj2;
						cLIP_PlayAnimation = cLIP_PlayAnimation2;
						num = 3;
						continue;
						IL_0148:
						return "";
					}
					break;
				}
				TraceRt.E0((349364097));
				goto IL_00f5;
			}
		}

		public override bool isValid
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0038;
				IL_0038:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return (string.IsNullOrEmpty(((CLIP_PlayAnimation)(this)).AnimationClipKey) ? 1 : 0) == 0;
				}
				TraceRt.E0((395876404));
				goto IL_0038;
			}
		}

		public override FP length
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_000b;
				}
				goto IL_00f2;
				IL_00f2:
				num = 3;
				goto IL_000b;
				IL_000b:
				while (true)
				{
					FP fP;
					switch (num)
					{
					case 2:
						fP = (((CLIP_PlayAnimation)(this)).originLength) - (((FP)(ExprUtility.Add((startCutFrame), (endCutFrame)))) * (EngineTime.fixedDeltaTime_Orignal));
						if ((fP) < ((FP)(0)))
						{
							num = 4;
							continue;
						}
						goto IL_0134;
					case 4:
						fP = (FP)(ExprUtility.Multiply((-1691519837), (0)));
						goto IL_0134;
					case 0:
						return (FP)(0);
					case 3:
						{
							num = (((ActionClip)(this)).isValid ? 2 : 0);
							continue;
						}
						IL_0134:
						return fP;
					}
					break;
				}
				TraceRt.E0((497612072));
				goto IL_00f2;
			}
		}

		private FP originLength
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0058;
				IL_0058:
				num = 2;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 2:
						num = (((ActionClip)(this)).isValid ? 1 : 0);
						continue;
					case 0:
						return (FP)(ExprUtility.Multiply((-1691519837), (0)));
					case 1:
						return ((FP)(TSMath.CeilToInt((((((CLIP_PlayAnimation)(this)).animationClipLength) - ((FP)(ExitFade))) / (EngineTime.fixedDeltaTime_Orignal))))) * (EngineTime.fixedDeltaTime_Orignal);
					}
					break;
				}
				TraceRt.E0((0x85FC28D ^ 84810839));
				goto IL_0058;
			}
		}

		private unsafe FP animationClipLength
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_004f;
				IL_004f:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
				{
					FP result = default;
					if (!((CLIP_PlayAnimation)(this)).TryGetAnimFPLength((string)(((CLIP_PlayAnimation)(this)).AnimationClipKey), out result))
					{
						return FP.Zero;
					}
					return result;
				}
				}
				TraceRt.E0((93193658));
				goto IL_004f;
			}
		}

		public override bool preSample => (byte)(0) != 0;

		public CAnimationPrefix animPrefixConf
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0046;
				IL_0046:
				num = 1;
				goto IL_0008;
				IL_0008:
				SerializableUnit serializableUnit = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						serializableUnit = ((ActionClip)(this)).actor as SerializableUnit;
						if (serializableUnit != null)
						{
							goto IL_0033;
						}
						return null;
					case 0:
						return ((TbAnimationPrefix)(((Tables)(CfgManager.tables)).TbAnimationPrefix)).GetOrDefault((((SerializableUnit)(serializableUnit)).ConfigId));
					}
					break;
					IL_0033:
					num = 0;
				}
				TraceRt.E0((159784185));
				goto IL_0046;
			}
		}

		public CAnimation animConf
		{
			get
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
					return ((TbAnimation)(((Tables)(CfgManager.tables)).TbAnimation)).GetOrDefault((((CLIP_PlayAnimation)(this)).animationClipConfigId));
				}
				TraceRt.E0((351515121));
				goto IL_0018;
			}
		}

		public CAnimation animConf_enemy
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0038;
				IL_0038:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return ((TbAnimation)(((Tables)(CfgManager.tables)).TbAnimation)).GetOrDefault((((CLIP_PlayAnimation)(this)).animationClipConfigId_enemy));
				}
				TraceRt.E0((374967326));
				goto IL_0038;
			}
		}

		public override FP blendIn => _blendIn;

		public int animationClipConfigId
		{
			get
			{
				return _animationClipConfigId;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0046;
				IL_0046:
				num = 2;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				CLIP_PlayAnimation cLIP_PlayAnimation = default;
				while (true)
				{
					CLIP_PlayAnimation cLIP_PlayAnimation2;
					int num3;
					switch (num)
					{
					case 2:
						cLIP_PlayAnimation2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							cLIP_PlayAnimation = cLIP_PlayAnimation2;
							num = 0;
							continue;
						}
						goto IL_007a;
					case 0:
						cLIP_PlayAnimation2 = cLIP_PlayAnimation;
						num3 = TraceRt.WI((num2), (532951128));
						goto IL_007a;
					case 1:
						{
							cLIP_PlayAnimation._animationClipConfigId = num2;
							return;
						}
						IL_007a:
						num2 = num3;
						cLIP_PlayAnimation = cLIP_PlayAnimation2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((99465862), (value));
				goto IL_0046;
			}
		}

		public int animationClipConfigId_enemy
		{
			get
			{
				return _animationClipConfigId_enemy;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 3;
				goto IL_0008;
				IL_0008:
				CLIP_PlayAnimation cLIP_PlayAnimation = default;
				int num2 = default;
				while (true)
				{
					CLIP_PlayAnimation cLIP_PlayAnimation2;
					int num3;
					switch (num)
					{
					case 2:
						cLIP_PlayAnimation2 = cLIP_PlayAnimation;
						num3 = TraceRt.WI((num2), (ExprUtility.Multiply((-75309465), (180145468))));
						goto IL_0083;
					case 3:
						cLIP_PlayAnimation2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							cLIP_PlayAnimation = cLIP_PlayAnimation2;
							num = 2;
							continue;
						}
						goto IL_0083;
					case 1:
						{
							cLIP_PlayAnimation._animationClipConfigId_enemy = num2;
							return;
						}
						IL_0083:
						num2 = num3;
						cLIP_PlayAnimation = cLIP_PlayAnimation2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((65867113), (value));
				goto IL_0020;
			}
		}

		[ResourceMapping(EResourceMappingType.Json, 0)]
		public string AnimInfoResourceMappingPath => PathUtil.GetAnimMetaPath((string)("AnimInfoDataMap"));

		[ResourceMapping(EResourceMappingType.Json, 0)]
		public string AnimMetaResourceMappingPath
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0065;
				IL_0065:
				num = 0;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 0:
						if (((CLIP_PlayAnimation)(this)).animPrefixConf != null)
						{
							goto IL_004d;
						}
						return string.Empty;
					case 1:
						return PathUtil.GetAnimMetaPath((string)(((CAnimationPrefix)(((CLIP_PlayAnimation)(this)).animPrefixConf)).AddrPrefix));
					}
					break;
					IL_004d:
					num = 1;
				}
				TraceRt.E0((ExprUtility.Multiply((932185315), (858793152))));
				goto IL_0065;
			}
		}

		public IClipPlayAnimationView GetView()
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_0008;
			}
			goto IL_00eb;
			IL_00eb:
			num = 7;
			goto IL_0008;
			IL_0008:
			CLIP_PlayAnimation cLIP_PlayAnimation3 = default;
			object obj2 = default;
			CLIP_PlayAnimation cLIP_PlayAnimation5 = default;
			object obj4 = default;
			CLIP_PlayAnimation cLIP_PlayAnimation = default;
			Func<CLIP_PlayAnimation, IClipPlayAnimationView> func = default;
			while (true)
			{
				CLIP_PlayAnimation cLIP_PlayAnimation4;
				object obj3;
				CLIP_PlayAnimation cLIP_PlayAnimation2;
				object obj;
				switch (num)
				{
				case 11:
					FlowNodeHandlerRegistry.GetAllFactories();
					goto IL_010b;
				case 2:
					cLIP_PlayAnimation4 = cLIP_PlayAnimation3;
					obj3 = obj2;
					TraceRt.WO((obj3), (348375013));
					goto IL_0181;
				case 7:
					num = ((!Threader.isMainThread) ? 9 : 1);
					continue;
				case 3:
					cLIP_PlayAnimation4 = cLIP_PlayAnimation5;
					obj3 = obj4;
					if (TraceRt.On)
					{
						obj2 = obj3;
						cLIP_PlayAnimation3 = cLIP_PlayAnimation4;
						num = 2;
						continue;
					}
					goto IL_0181;
				case 9:
					throw new InvalidOperationException("Animation presentation state is main-thread only.");
				case 10:
					cLIP_PlayAnimation2 = cLIP_PlayAnimation;
					obj = func(this);
					goto IL_0164;
				case 1:
					if (view != null)
					{
						goto IL_00d5;
					}
					if (ViewFactory == null)
					{
						num = 11;
						continue;
					}
					goto IL_010b;
				case 4:
					cLIP_PlayAnimation3.view = (IClipPlayAnimationView)obj2;
					goto IL_00d5;
				case 5:
					cLIP_PlayAnimation2 = cLIP_PlayAnimation;
					obj = null;
					goto IL_0164;
				case 6:
				{
					Func<CLIP_PlayAnimation, IClipPlayAnimationView> viewFactory = ViewFactory;
					if (viewFactory == null)
					{
						func = viewFactory;
						cLIP_PlayAnimation = this;
						num = 5;
					}
					else
					{
						func = viewFactory;
						cLIP_PlayAnimation = this;
						num = 10;
					}
					continue;
				}
				case 0:
					{
						return view;
					}
					IL_010b:
					num = 6;
					continue;
					IL_00d5:
					num = 0;
					continue;
					IL_0164:
					obj4 = obj;
					cLIP_PlayAnimation5 = cLIP_PlayAnimation2;
					num = 3;
					continue;
					IL_0181:
					obj2 = obj3;
					cLIP_PlayAnimation3 = cLIP_PlayAnimation4;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((313207166));
			goto IL_00eb;
		}

		public void InvalidateAnimationKey()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			CLIP_PlayAnimation cLIP_PlayAnimation = default;
			object obj = default;
			while (true)
			{
				CLIP_PlayAnimation cLIP_PlayAnimation2;
				object obj2;
				switch (num)
				{
				case 0:
					cLIP_PlayAnimation2 = cLIP_PlayAnimation;
					obj2 = obj;
					TraceRt.WO((obj2), (413586088));
					goto IL_0074;
				case 3:
					cLIP_PlayAnimation2 = this;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						cLIP_PlayAnimation = cLIP_PlayAnimation2;
						num = 0;
						continue;
					}
					goto IL_0074;
				case 1:
					{
						cLIP_PlayAnimation._animationClipKey = (string)obj;
						return;
					}
					IL_0074:
					obj = obj2;
					cLIP_PlayAnimation = cLIP_PlayAnimation2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((61920331));
			goto IL_0020;
		}

		public FP GetOriginLength()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((CLIP_PlayAnimation)(this)).originLength;
			}
			TraceRt.E0((ExprUtility.Xor((-1096314136), (-1249459321))));
			goto IL_0020;
		}

		private bool TryGetAnimFPLength(string key, out FP duration)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_018d;
			IL_018d:
			num = 2;
			goto IL_000b;
			IL_000b:
			Dictionary<string, AnimInfoData> animInfoMap = default;
			AnimInfoData value = default;
			CLIP_PlayAnimation cLIP_PlayAnimation3 = default;
			object obj2 = default;
			CLIP_PlayAnimation cLIP_PlayAnimation = default;
			Dictionary<string, AnimInfoData> dictionary = default;
			string text = default;
			while (true)
			{
				CLIP_PlayAnimation cLIP_PlayAnimation2;
				object obj;
				CLIP_PlayAnimation cLIP_PlayAnimation4;
				Dictionary<string, AnimInfoData> dictionary2;
				switch (num)
				{
				case 6:
					if (animInfoMap.TryGetValue(key, out value))
					{
						num = 9;
						continue;
					}
					goto IL_007f;
				case 9:
					duration = value.animClipLength;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 11:
					cLIP_PlayAnimation2 = cLIP_PlayAnimation3;
					obj = obj2;
					TraceRt.WO((obj), (88753406));
					goto IL_01e4;
				case 10:
					cLIP_PlayAnimation4 = cLIP_PlayAnimation;
					dictionary2 = dictionary;
					TraceRt.WO((dictionary2), (66602924));
					goto IL_01c6;
				case 3:
					if (!(_animInfoPath != text))
					{
						goto IL_0182;
					}
					goto IL_01ac;
				case 2:
					duration = FP.Zero;
					text = ((CLIP_PlayAnimation)(this)).AnimInfoResourceMappingPath;
					if (_animInfoMap != null)
					{
						num = 3;
						continue;
					}
					goto IL_01ac;
				case 8:
					cLIP_PlayAnimation4 = this;
					dictionary2 = GameCfgDataCache.Load<Dictionary<string, AnimInfoData>>((string)(text));
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						cLIP_PlayAnimation = cLIP_PlayAnimation4;
						num = 10;
						continue;
					}
					goto IL_01c6;
				case 0:
					cLIP_PlayAnimation3._animInfoPath = (string)obj2;
					goto IL_0182;
				case 7:
					animInfoMap = _animInfoMap;
					if (animInfoMap != null)
					{
						num = 6;
						continue;
					}
					goto IL_007f;
				case 5:
					cLIP_PlayAnimation._animInfoMap = dictionary;
					cLIP_PlayAnimation2 = this;
					obj = text;
					if (TraceRt.On)
					{
						obj2 = obj;
						cLIP_PlayAnimation3 = cLIP_PlayAnimation2;
						num = 11;
						continue;
					}
					goto IL_01e4;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_01e4:
					obj2 = obj;
					cLIP_PlayAnimation3 = cLIP_PlayAnimation2;
					num = 0;
					continue;
					IL_007f:
					num = 4;
					continue;
					IL_01ac:
					num = 8;
					continue;
					IL_0182:
					num = 7;
					continue;
					IL_01c6:
					dictionary = dictionary2;
					cLIP_PlayAnimation = cLIP_PlayAnimation4;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((824143217), (745747855))));
			goto IL_018d;
		}

		public unsafe FP GetAnimFPLength(string key)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_006a;
			IL_006a:
			num = 2;
			goto IL_0008;
			IL_0008:
			FP result = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!((CLIP_PlayAnimation)(this)).TryGetAnimFPLength((string)(key), out result))
					{
						goto IL_0058;
					}
					return result;
				case 0:
					Log.LogError((string)(ZString.Format((string)("GetAnimFPLength: animationClipKey not found: {0}"), (string)(key))));
					return FP.Zero;
				}
				break;
				IL_0058:
				num = 0;
			}
			TraceRt.E0((ExprUtility.Add((-452284625), (564107645))));
			goto IL_006a;
		}

		public void AutoScale()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_005e;
			IL_005e:
			num = 0;
			goto IL_0008;
			IL_0008:
			Timeline timeline = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Timeline)(timeline)).length = (((ActionClip)(this)).length);
					return;
				case 3:
					if (!Threader.applicationIsPlaying)
					{
						return;
					}
					num = 4;
					continue;
				case 0:
					if (!autoScaleTimeline)
					{
						return;
					}
					num = 3;
					continue;
				case 4:
					timeline = ((ActionClip)(this)).root as Timeline;
					if (timeline != null)
					{
						num = 2;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((136623828));
			goto IL_005e;
		}

		static CLIP_PlayAnimation()
		{
			CLIP_PlayAnimation.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2355_default;
			__obf_state_2355_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_PlayAnimation>)(new CLIP_PlayAnimationFormatter()));
				goto IL_002e;
			__obf_state_2355_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_PlayAnimation[]>())
				{
					goto __obf_state_2355_2;
				}
				return;
			__obf_state_2355_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_PlayAnimation>())
				{
					goto __obf_state_2355_0;
				}
				goto IL_002e;
			__obf_state_2355_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_PlayAnimation[]>)(new ArrayFormatter<CLIP_PlayAnimation>()));
					return;
				}
			IL_002e:
				goto __obf_state_2355_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_PlayAnimation? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (14) : (14));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value.overrideBlend, in value._blendIn, in value.startCutFrame, in value.endCutFrame, in value._animationClipConfigId, in value.playEffect, in value.autoScaleTimeline, in value.useSpecialModel, in value.useCulling, in value._animationClipConfigId_enemy);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_PlayAnimation? value)
		{
			int num = 98;
			bool flag4 = default;
			bool enable = default;
			byte b = default;
			int num5 = default;
			int uid = default;
			bool flag = default;
			int id = default;
			FP fP = default;
			bool flag3 = default;
			FP fP2 = default;
			int num3 = default;
			int num6 = default;
			bool flag2 = default;
			bool flag5 = default;
			int num2 = default;
			byte b2 = default;
			int num7 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 75:
					value.useSpecialModel = flag4;
					goto IL_0341;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 26;
						break;
					}
					goto IL_03fd;
				case 93:
					value.endCutFrame = num5;
					goto IL_0862;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 92;
						break;
					}
					goto IL_03fd;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 7;
						break;
					}
					goto IL_03fd;
				case 96:
					if (3 <= b)
					{
						num = 82;
						break;
					}
					goto IL_074b;
				case 39:
					id = 0;
					fP = default;
					enable = (byte)(0) != 0;
					uid = ExprUtility.Multiply((-1691519837), (0));
					flag3 = (byte)(0) != 0;
					fP2 = default;
					num3 = 0;
					num5 = 0;
					num6 = 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag2 = (byte)(0) != 0;
					flag4 = (byte)(0) != 0;
					flag5 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 0;
					goto IL_100a;
				case 91:
					value.autoScaleTimeline = flag2;
					goto IL_0b91;
				case 12:
					if ((12) <= b)
					{
						num = 28;
						break;
					}
					goto IL_0fda;
				case 77:
					value.playEffect = flag;
					goto IL_0cc8;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 50;
						break;
					}
					goto IL_03fd;
				case 99:
					if (3 <= b)
					{
						num = 83;
						break;
					}
					goto IL_0253;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num5);
					if (b != 8)
					{
						num = 71;
						break;
					}
					goto IL_03fd;
				case 14:
					if (6 <= b)
					{
						num = 25;
						break;
					}
					goto IL_037f;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 14;
					goto IL_03fd;
				case 66:
					if (11 <= b)
					{
						num = 80;
						break;
					}
					goto IL_0bb9;
				case 1:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 97;
						break;
					}
					goto IL_0a5f;
				case 80:
					value.autoScaleTimeline = flag2;
					goto IL_0bb9;
				case 82:
					value._enable = enable;
					goto IL_074b;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num5);
					if (b != 8)
					{
						num = 54;
						break;
					}
					goto IL_03fd;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_03fd;
				case 24:
					value.endCutFrame = num5;
					goto IL_0373;
				case 28:
					value.useSpecialModel = flag4;
					goto IL_0fda;
				case 78:
					value._startTime = fP;
					goto IL_0c7e;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 6)
					{
						num = 69;
						break;
					}
					goto IL_03fd;
				case 13:
					value._startTime = fP;
					goto IL_050b;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num6);
					if (b != 9)
					{
						num = 37;
						break;
					}
					goto IL_03fd;
				case 87:
					value.useCulling = flag5;
					goto IL_080d;
				case 19:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					flag3 = value.overrideBlend;
					fP2 = value._blendIn;
					num3 = value.startCutFrame;
					num5 = value.endCutFrame;
					num6 = value._animationClipConfigId;
					flag = value.playEffect;
					flag2 = value.autoScaleTimeline;
					flag4 = value.useSpecialModel;
					flag5 = value.useCulling;
					num2 = value._animationClipConfigId_enemy;
					goto IL_100a;
				case 51:
					if (8 <= b)
					{
						num = 93;
						break;
					}
					goto IL_0862;
				case 70:
					if (9 <= b)
					{
						num = 88;
						break;
					}
					goto IL_03af;
				case 38:
					if (14 <= b)
					{
						num = 42;
						break;
					}
					return;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 86;
						break;
					}
					goto IL_03fd;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 10)
					{
						num = 56;
						break;
					}
					goto IL_03fd;
				case 88:
					value._animationClipConfigId = num6;
					goto IL_03af;
				case 42:
					value._animationClipConfigId_enemy = num2;
					return;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
						num = 2;
						break;
					}
					goto IL_03fd;
				case 10:
					if (10 <= b)
					{
						num = 74;
						break;
					}
					goto IL_0613;
				case 79:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_03fd;
				case 45:
					value._blendIn = fP2;
					goto IL_043b;
				case 86:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 94;
						break;
					}
					goto IL_03fd;
				case 25:
					value._blendIn = fP2;
					goto IL_037f;
				case 9:
					value.overrideBlend = flag3;
					goto IL_0fa3;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != (12))
					{
						num = 33;
						break;
					}
					goto IL_03fd;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num6);
					if (b != 9)
					{
						num = 15;
						break;
					}
					goto IL_03fd;
				case 44:
					if (8 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0373;
				case 90:
					value._id = id;
					goto IL_0541;
				case 89:
					if (14 <= b)
					{
						num = 31;
						break;
					}
					return;
				case 32:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 5;
						break;
					}
					goto IL_08e5;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, bool, FP, int, int, int, bool, bool, bool, bool, int>(out id, out fP, out enable, out uid, out flag3, out fP2, out num3, out num5, out num6, out id0, out id1, out id2, out id3, out id4);
					goto IL_1043;
				case 46:
					if (7 <= b)
					{
						num = 76;
						break;
					}
					goto IL_10b4;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 5)
					{
						num = 55;
						break;
					}
					goto IL_03fd;
				case 92:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 5)
					{
						num = 3;
						break;
					}
					goto IL_03fd;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 57;
						break;
					}
					goto IL_03fd;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_03fd;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag5);
					if (b != 13)
					{
						num = 68;
						break;
					}
					goto IL_03fd;
				case 22:
					value.overrideBlend = flag3;
					goto IL_0ca2;
				case 34:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value.overrideBlend = flag3;
					value._blendIn = fP2;
					value.startCutFrame = num3;
					value.endCutFrame = num5;
					value._animationClipConfigId = num6;
					value.playEffect = flag;
					value.autoScaleTimeline = flag2;
					value.useSpecialModel = flag4;
					value.useCulling = flag5;
					value._animationClipConfigId_enemy = num2;
					return;
				case 53:
					if (6 <= b)
					{
						num = 45;
						break;
					}
					goto IL_043b;
				case 49:
					if (5 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0fa3;
				case 6:
					num = ((value == null) ? 73 : 62);
					break;
				case 16:
					num4 = 14;
					goto IL_117f;
				case 47:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0ca2;
				case 21:
					value._animationClipConfigId = num6;
					goto IL_0f0b;
				case 97:
					value._uid = uid;
					goto IL_0a5f;
				case 4:
					if (9 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0f0b;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 16 : 0);
					}
					else
					{
						num = 40;
					}
					break;
				case 5:
					value._id = id;
					goto IL_08e5;
				case 17:
					if (13 <= b)
					{
						num = 29;
						break;
					}
					goto IL_1104;
				case 94:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag5);
					if (b != 13)
					{
						num = 43;
						break;
					}
					goto IL_03fd;
				case 23:
					num = ((value != null) ? 19 : 39);
					break;
				case 29:
					value.useCulling = flag5;
					goto IL_1104;
				case 35:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 91;
						break;
					}
					goto IL_0b91;
				case 95:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_PlayAnimation)), ((b2)), ((b)));
					return;
				case 62:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					flag3 = value.overrideBlend;
					fP2 = value._blendIn;
					num3 = value.startCutFrame;
					num5 = value.endCutFrame;
					num6 = value._animationClipConfigId;
					flag = value.playEffect;
					flag2 = value.autoScaleTimeline;
					flag4 = value.useSpecialModel;
					flag5 = value.useCulling;
					num2 = value._animationClipConfigId_enemy;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num5);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num6);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag5);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0f8b;
				case 76:
					value.startCutFrame = num3;
					goto IL_10b4;
				case 48:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 67;
						break;
					}
					goto IL_0786;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 60;
						break;
					}
					goto IL_03fd;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 72;
						break;
					}
					goto IL_03fd;
				case 85:
					value = new CLIP_PlayAnimation();
					num = (MemoryPackSerializer.release ? 52 : 32);
					break;
				case 67:
					value._uid = uid;
					goto IL_0786;
				case 27:
					b2 = (byte)num7;
					num = ((b == b2) ? 6 : 65);
					break;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
						num = 11;
						break;
					}
					goto IL_03fd;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 30;
						break;
					}
					goto IL_03fd;
				case 58:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 77;
						break;
					}
					goto IL_0cc8;
				case 83:
					value._enable = enable;
					goto IL_0253;
				case 59:
					if (value != null)
					{
						goto IL_0f8b;
					}
					goto IL_1043;
				case 36:
					if ((12) <= b)
					{
						num = 75;
						break;
					}
					goto IL_0341;
				case 65:
					num = ((b <= b2) ? 23 : 95);
					break;
				case 52:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 90;
						break;
					}
					goto IL_0541;
				case 31:
					value._animationClipConfigId_enemy = num2;
					return;
				case 41:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_050b;
				case 0:
					num4 = 14;
					goto IL_117f;
				case 84:
					if (2 <= b)
					{
						num = 78;
						break;
					}
					goto IL_0c7e;
				case 64:
					value.startCutFrame = num3;
					goto IL_0bad;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 14)
					{
					}
					goto IL_03fd;
				case 40:
					value = null;
					return;
				case 63:
					if (13 <= b)
					{
						num = 87;
						break;
					}
					goto IL_080d;
				case 74:
					value.playEffect = flag;
					goto IL_0613;
				case 81:
					{
						if (7 <= b)
						{
							num = 64;
							break;
						}
						goto IL_0bad;
					}
					IL_0fda:
					num = 63;
					break;
					IL_0bad:
					num = 51;
					break;
					IL_0b91:
					num = 12;
					break;
					IL_03af:
					num = 58;
					break;
					IL_080d:
					num = 89;
					break;
					IL_100a:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 79 : 61);
						break;
					}
					goto IL_03fd;
					IL_050b:
					num = 99;
					break;
					IL_0786:
					num = 47;
					break;
					IL_0f8b:
					num = 34;
					break;
					IL_0c7e:
					num = 96;
					break;
					IL_0373:
					num = 70;
					break;
					IL_1104:
					num = 38;
					break;
					IL_0862:
					num = 4;
					break;
					IL_0f0b:
					num = 10;
					break;
					IL_117f:
					num7 = num4;
					num = 27;
					break;
					IL_0a5f:
					num = 49;
					break;
					IL_0341:
					num = 17;
					break;
					IL_0ca2:
					num = 14;
					break;
					IL_0bb9:
					num = 36;
					break;
					IL_074b:
					num = 48;
					break;
					IL_037f:
					num = 81;
					break;
					IL_10b4:
					num = 44;
					break;
					IL_1043:
					num = 85;
					break;
					IL_08e5:
					num = 41;
					break;
					IL_0541:
					num = 84;
					break;
					IL_03fd:
					num = 59;
					break;
					IL_0253:
					num = 1;
					break;
					IL_0fa3:
					num = 53;
					break;
					IL_043b:
					num = 46;
					break;
					IL_0cc8:
					num = 66;
					break;
					IL_0613:
					num = 35;
					break;
				}
			}
		}
	}
}
