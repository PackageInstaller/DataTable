namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(Game.Base.UniScript.TL.ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Name("预览动画", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("动画")]
	[ViewScript]
	[ExecuteInEdit]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_PreviewAnim : Game.Base.UniScript.TL.ActionClip, IResourceMapping, IMemoryPackable<CLIP_PreviewAnim>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_PreviewAnimFormatter : MemoryPackFormatter<CLIP_PreviewAnim>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_PreviewAnim value)
			{
				CLIP_PreviewAnim.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_PreviewAnim value)
			{
				CLIP_PreviewAnim.Deserialize(ref reader, ref value);
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<BlendConfig> <>9__67_0;

			internal int <QueryBlend>b__67_0(BlendConfig a, BlendConfig b)
			{
				return b.priority.CompareTo(a.priority);
			}
		}

		[NonSerialized]
		private CharacterAnimator _animation;

		[NonSerialized]
		protected AnimationClip _animationClip;

		[NonSerialized]
		private byte[] _animationBytes;

		public float ExitFade;

		private float _cachedAnimationClipLength = 943836882;

		[fsSerializeAs("ob")]
		[MemoryPackOrder(0)]
		[HideInInspector]
		public bool overrideBlend;

		[fsSerializeAs("blendIn")]
		[MemoryPackOrder(1)]
		public FP _blendIn = (FP)(CharacterAnimator.DefaultFadeDuration);

		[fsSerializeAs("sf")]
		[MemoryPackOrder(2)]
		[HideInInspector]
		public int startCutFrame;

		[fsSerializeAs("ef")]
		[MemoryPackOrder(3)]
		[HideInInspector]
		public int endCutFrame;

		[fsSerializeAs("aid")]
		[MemoryPackOrder(4)]
		[MemoryPackInclude]
		private int _animationClipConfigId;

		private string _AnimationClipKey;

		[HideInInspector]
		[fsSerializeAs("astl")]
		[MemoryPackOrder(6)]
		public bool autoScaleTimeline;

		[HideInInspector]
		[fsSerializeAs("useSpecialModel")]
		[MemoryPackOrder(7)]
		public bool useSpecialModel;

		[fsHideInInspector]
		public FP startPlayTime;

		[fsHideInInspector]
		public FP lastTime;

		[fsHideInInspector]
		public bool skipThisFrame;

		private string[] emoteAnimPath;

		private List<string> emoteAnimationList;

		private Dictionary<AnimationClip, CAnimation> _animCfgCache;

		[NonSerialized]
		public AnimancerState _state;

		[NonSerialized]
		public AnimancerState _OldState;

		[NonSerialized]
		public bool bNeedResetWeight;

		[NonSerialized]
		private EventDispatcherComponent alignDispatcher;

		[NonSerialized]
		public Action AlignCallback;

		public CharacterAnimator animatorComponent;

		public Vector3 actorPostion { get; set; } = Vector3.zero;

		public Quaternion actorRotation { get; set; } = Quaternion.identity;

		public CharacterAnimator AnimationComponent
		{
			get
			{
				int num = 6;
				GameObject gameObject = default;
				AnimancerComponent[] array = default;
				int num2 = default;
				AnimancerComponent animancerComponent = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						((CharacterAnimator)(_animation)).BindAnimContext();
						((AnimancerComponent)(_animation)).ActionOnDisable = (AnimancerComponent.DisableAction)2;
						((UnityEngine.Object)(_animation)).hideFlags = (HideFlags)(52);
						goto IL_01a4;
					case 5:
					{
						AnimancerComponent[] array2 = ((GameObject)(gameObject)).GetComponentsInChildren<AnimancerComponent>((((byte)(1))) != 0);
						_animation = ((IEnumerable<CharacterAnimator>)(((IEnumerable)(array2)).OfType<CharacterAnimator>())).FirstOrDefault();
						array = array2;
						num2 = 0;
						goto IL_0167;
					}
					case 8:
						_animation = ((GameObject)(gameObject)).AddComponent<CharacterAnimator>();
						if ((UnityEngine.Object)(_animation) != (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_01a4;
					case 7:
						num = ((num2 < array.Length) ? 4 : 11);
						break;
					case 11:
						if ((UnityEngine.Object)(_animation) == (UnityEngine.Object)(null))
						{
							num = 8;
							break;
						}
						goto IL_01a4;
					case 4:
						animancerComponent = array[num2];
						if ((UnityEngine.Object)(animancerComponent) != (UnityEngine.Object)(_animation))
						{
							num = 2;
							break;
						}
						goto IL_011c;
					case 10:
						num2 = ExprUtility.Add((num2), (1));
						goto IL_0167;
					case 9:
						if ((UnityEngine.Object)(_animation) == (UnityEngine.Object)(null))
						{
							num = 5;
							break;
						}
						goto IL_0241;
					default:
						gameObject = ((IActor)(((Game.Base.UniScript.TL.ActionClip)(this)).actor)).GameObject();
						if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
						{
							num = 9;
							break;
						}
						return null;
					case 2:
						UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(animancerComponent));
						goto IL_011c;
					case 0:
						((CLIP_PreviewAnim)(this)).InitBlendConfig();
						((CLIP_PreviewAnim)(this)).InitEmoteAnim();
						goto IL_0241;
					case 1:
						{
							return _animation;
						}
						IL_0167:
						num = 7;
						break;
						IL_0241:
						num = 1;
						break;
						IL_01a4:
						num = 0;
						break;
						IL_011c:
						num = 10;
						break;
					}
				}
			}
		}

		[ResourceMapping(EResourceMappingType.Asset, 3)]
		public string AnimationClipKey
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (((CLIP_PreviewAnim)(this)).animConf != null)
						{
							num = 4;
							continue;
						}
						break;
					case 2:
						return _AnimationClipKey = ((CAnimation)(((CLIP_PreviewAnim)(this)).animConf)).GetAnimFinalKey((CAnimationPrefix)(((CLIP_PreviewAnim)(this)).animPrefixConf));
					default:
						num = ((!string.IsNullOrEmpty(_AnimationClipKey)) ? 3 : 5);
						continue;
					case 5:
						if (((CLIP_PreviewAnim)(this)).animPrefixConf != null)
						{
							num = 1;
							continue;
						}
						break;
					case 4:
						if (!string.IsNullOrEmpty(((CAnimation)(((CLIP_PreviewAnim)(this)).animConf)).AddressableKey))
						{
							num = 2;
							continue;
						}
						break;
					case 3:
						return _AnimationClipKey;
					}
					break;
				}
				return "";
			}
		}

		public AnimationClip AnimationClip
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						if (!string.IsNullOrEmpty(((CLIP_PreviewAnim)(this)).AnimationClipKey))
						{
							num = 1;
							break;
						}
						return null;
					case 3:
						return _animationClip;
					default:
						num = ((UnityEngine.Object)(_animationClip) != (UnityEngine.Object)(null) ? 3 : 2);
						break;
					case 1:
						_animationClip = ((CLIP_PreviewAnim)(this)).LoadAnimationClip((string)(((CLIP_PreviewAnim)(this)).AnimationClipKey));
						_cachedAnimationClipLength = ((AnimationClip)(_animationClip)).length;
						return _animationClip;
					}
				}
			}
		}

		public byte[] AnimationBytes
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (!string.IsNullOrEmpty(((CLIP_PreviewAnim)(this)).AnimationClipKey))
						{
							num = 3;
							break;
						}
						return null;
					case 2:
						return _animationBytes;
					default:
						num = ((_animationBytes != null) ? 2 : 1);
						break;
					case 3:
						_animationBytes = ((AnimStreamDummyCache)(AnimStreamDummyCache.Instance)).GetAnimationBytes((string)(((CLIP_PreviewAnim)(this)).AnimationClipKey));
						return _animationBytes;
					}
				}
			}
		}

		public override bool isValid => (UnityEngine.Object)(((CLIP_PreviewAnim)(this)).AnimationClip) != (UnityEngine.Object)(null);

		public override FP length
		{
			get
			{
				int num = 2;
				FP fP;
				while (true)
				{
					switch (num)
					{
					case 0:
						fP = (((CLIP_PreviewAnim)(this)).originLength) - (((FP)(ExprUtility.Add((startCutFrame), (endCutFrame)))) * (EngineTime.fixedDeltaTime_Orignal));
						if ((fP) < ((FP)(0)))
						{
							num = 3;
							continue;
						}
						break;
					case 1:
						return (FP)(0);
					case 3:
						fP = (FP)(0);
						break;
					default:
					{
						TraceRt.ViewEnter((ExprUtility.Xor((2134138801), (1898739599))));
						bool flag = ((Game.Base.UniScript.TL.ActionClip)(this)).isValid;
						TraceRt.ViewExit();
						num = ((!flag) ? 1 : 0);
						continue;
					}
					}
					break;
				}
				return fP;
			}
		}

		private FP originLength
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (FP)(0);
					case 1:
						return ((FP)(TSMath.CeilToInt((((FP)(((CLIP_PreviewAnim)(this)).animationClipLength - ExitFade)) / (EngineTime.fixedDeltaTime_Orignal))))) * (EngineTime.fixedDeltaTime_Orignal);
					}
					TraceRt.ViewEnter((527108846));
					bool flag = ((Game.Base.UniScript.TL.ActionClip)(this)).isValid;
					TraceRt.ViewExit();
					num = ((!flag) ? 2 : 1);
				}
			}
		}

		private float animationClipLength
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((AnimationClip)(((CLIP_PreviewAnim)(this)).AnimationClip)).length;
					case 2:
						return _cachedAnimationClipLength;
					}
					num = ((!(_cachedAnimationClipLength > 1913848805)) ? 1 : 2);
				}
			}
		}

		public override bool preSample => (byte)(0) != 0;

		public CAnimationPrefix animPrefixConf
		{
			get
			{
				int num = 0;
				SerializableUnit serializableUnit = default;
				while (true)
				{
					switch (num)
					{
					default:
						serializableUnit = ((Game.Base.UniScript.TL.ActionClip)(this)).actor as SerializableUnit;
						if (serializableUnit == null)
						{
							return null;
						}
						break;
					case 1:
						return ((TbAnimationPrefix)(((Tables)(CfgManager.tables)).TbAnimationPrefix)).GetOrDefault((((SerializableUnit)(serializableUnit)).ConfigId));
					}
					num = 1;
				}
			}
		}

		public CAnimation animConf => ((TbAnimation)(((Tables)(CfgManager.tables)).TbAnimation)).GetOrDefault((((CLIP_PreviewAnim)(this)).animationClipConfigId));

		public override FP blendIn => _blendIn;

		public int animationClipConfigId
		{
			get
			{
				return _animationClipConfigId;
			}
			set
			{
				_animationClipConfigId = value;
			}
		}

		public int storyIndex { get; set; }

		public void UpdateActorTransform()
		{
						goto __obf_state_789_default;
			__obf_state_789_2:
				if ((UnityEngine.Object)(((IActor)(((Game.Base.UniScript.TL.ActionClip)(this)).actor)).GameObject()) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_789_0;
			__obf_state_789_default:
				if (((Game.Base.UniScript.TL.ActionClip)(this)).actor == null)
				{
					return;
				}
				goto __obf_state_789_2;
			__obf_state_789_0:
				((Transform)(((GameObject)(((IActor)(((Game.Base.UniScript.TL.ActionClip)(this)).actor)).GameObject())).transform)).position = (((CLIP_PreviewAnim)(this)).actorPostion);
				((Transform)(((GameObject)(((IActor)(((Game.Base.UniScript.TL.ActionClip)(this)).actor)).GameObject())).transform)).rotation = (((CLIP_PreviewAnim)(this)).actorRotation);
				return;


		}

		private AnimationClip LoadAnimationClip(string fileName)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					AnimationClip animationClip = Resources.Load<AnimationClip>((string)(fileName));
					if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						return animationClip;
					}
					break;
				}
				case 1:
					UnityEngine.Debug.LogWarning((ZString.Format((string)("无法找到动画文件: {0}"), (string)(fileName))));
					return null;
				}
				num = 1;
			}
		}

		public AnimationClip SetAnimationClipKey(string key)
		{
			_AnimationClipKey = key;
			((CLIP_PreviewAnim)(this)).OnAnimationKeyChange();
			return ((CLIP_PreviewAnim)(this)).AnimationClip;
		}

		private IEnumerable AnimationKeyConfig()
		{
						goto __obf_state_790_default;
			__obf_state_790_default:
				if (emoteAnimationList.Count <= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_790_1;
				}
				goto IL_004a;
			__obf_state_790_1:
				((CLIP_PreviewAnim)(this)).InitEmoteAnim();
				goto IL_004a;
			__obf_state_790_2:
				{
					return emoteAnimationList;
				}
			IL_004a:
				goto __obf_state_790_2;


		}

		private void InitEmoteAnim()
		{
			switch (0)
			{
			}
			emoteAnimationList.Clear();
			try
			{
				int num = 10;
				string fileNameWithoutExtension = default;
				int num3 = default;
				string text = default;
				string[] array2 = default;
				int num2 = default;
				string[] array = default;
				string[] files = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (!string.IsNullOrEmpty(fileNameWithoutExtension))
						{
							num = 2;
							break;
						}
						goto IL_0068;
					case 4:
						num3 = ExprUtility.Add((num3), (1));
						goto IL_0071;
					case 5:
						text = array2[num3];
						num = (Directory.Exists(text) ? 9 : 1);
						break;
					default:
						array2 = emoteAnimPath;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0071;
					case 2:
						emoteAnimationList.Add(fileNameWithoutExtension);
						goto IL_0068;
					case 7:
						num = ((num2 < array.Length) ? 0 : 8);
						break;
					case 1:
						UnityEngine.Debug.LogWarning((ZString.Format((string)("动画路径不存在: {0}"), (string)(text))));
						goto IL_00ca;
					case 0:
					{
						string obj = array[num2];
						fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(obj);
						if (obj.EndsWith(".anim"))
						{
							num = 3;
							break;
						}
						goto IL_0068;
					}
					case 8:
						UnityEngine.Debug.Log((ZString.Format((string)("在路径 {0} 中找到 {1} 个动画文件"), (string)(text), (files.Length))));
						goto IL_00ca;
					case 6:
						if (num3 < array2.Length)
						{
							num = 5;
							break;
						}
						goto end_IL_002f;
					case 11:
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_00f7;
					case 9:
						{
							files = Directory.GetFiles(text, "*.anim", (SearchOption)(1));
							array = files;
							num2 = 0;
							goto IL_00f7;
						}
						IL_00f7:
						num = 7;
						break;
						IL_0068:
						num = 11;
						break;
						IL_00ca:
						num = 4;
						break;
						IL_0071:
						num = 6;
						break;
					}
					continue;
					end_IL_002f:
					break;
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					UnityEngine.Debug.LogError((ZString.Format((string)("读取动画路径时出错: {0}"), (string)(ex2.Message))));
					break;
				}
				}
			}
			switch (0)
			{
			}
			emoteAnimationList.Sort();
			UnityEngine.Debug.Log((ZString.Format((string)("总共加载了 {0} 个表情动画文件"), (emoteAnimationList.Count))));
		}

		public unsafe void OnAnimationKeyChange()
		{
			AActionClipHandler aActionClipHandler2 = default;
			AnimationClip animationClip = default;
						goto __obf_state_791_default;
			__obf_state_791_3:
				{
					FP fP = ((Game.Base.UniScript.TL.IDirector)(((Game.Base.UniScript.TL.ActionClip)(this)).root)).currentTime;
					TraceRt.ViewEnter((ExprUtility.Add((409483211), (-209465059))));
					FP fP2 = ((Game.Base.UniScript.TL.ActionClip)(this)).endTime;
					TraceRt.ViewExit();
					if ((fP) <= (fP2))
					{
						goto __obf_state_791_4;
					}
					goto IL_0149;
				}
			__obf_state_791_4:
				{
					AActionClipHandler aActionClipHandler = aActionClipHandler2;
					TraceRt.ViewEnter((80568212));
					((AActionClipHandler)(aActionClipHandler)).Enter((Game.Base.UniScript.TL.ActionClip)(this));
					TraceRt.ViewExit();
					goto IL_0149;
				}
			__obf_state_791_default:
				{
					_animationClip = null;
					_animationBytes = null;
					_cachedAnimationClipLength = 943836882;
					_state = null;
					startCutFrame = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((1446479943 ^ 0x539E2243));
					bool flag = ((Game.Base.UniScript.TL.ActionClip)(this)).TryGetHandler(out *(AActionClipHandler*)((UIntPtr)(&aActionClipHandler2)));
					TraceRt.ViewExit();
					if (flag)
					{
						goto __obf_state_791_5;
					}
					goto IL_0149;
				}
			__obf_state_791_1:
				animationClip = ((CLIP_PreviewAnim)(this)).LoadAnimationClip((string)(_AnimationClipKey));
				if ((UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_791_0;
			__obf_state_791_5:
				if ((((Game.Base.UniScript.TL.IDirector)(((Game.Base.UniScript.TL.ActionClip)(this)).root)).currentTime) >= (((Game.Base.UniScript.TL.ActionClip)(this)).startTime))
				{
					goto __obf_state_791_3;
				}
				goto IL_0149;
			__obf_state_791_0:
				{
					_animationClip = animationClip;
					_cachedAnimationClipLength = ((AnimationClip)(animationClip)).length;
					return;
				}
			IL_0149:
				goto __obf_state_791_1;


		}

		private void InitBlendConfig()
		{
			BlendConfigList blendConfigList = default;
			object obj = default;
						goto __obf_state_792_default;
			__obf_state_792_3:
				if (((CLIP_PreviewAnim)(this)).animPrefixConf == null)
				{
					return;
				}
				goto __obf_state_792_2;
			__obf_state_792_default:
				if (((AnimancerGraph)(((AnimancerComponent)(_animation)).Graph)).BlendConfigMap != null)
				{
					return;
				}
				goto __obf_state_792_3;
			__obf_state_792_1:
				((AnimancerGraph)(((AnimancerComponent)(_animation)).Graph)).BlendConfigMap = (BlendConfigMap)(new BlendConfigMap(blendConfigList));
				return;
			__obf_state_792_4:
				if (obj != null)
				{
					goto __obf_state_792_1;
				}
				return;
			__obf_state_792_2:
				blendConfigList = GameConfigCache.LoadAnimBlend<BlendConfigList>((string)(PathUtil.GetAnimBlendPath((string)(((CAnimationPrefix)(((CLIP_PreviewAnim)(this)).animPrefixConf)).AddrPrefix))));
				obj = blendConfigList?.configs;
				goto __obf_state_792_4;


		}

		public CAnimation GetAnimCfg(AnimationClip anim)
		{
			object obj = default;
						goto __obf_state_793_default;
			__obf_state_793_2:
				obj = ((AnimancerComponent)(((CLIP_PreviewAnim)(this)).AnimationComponent)).GetKey((AnimationClip)(anim));
				if (obj is int)
				{
					goto __obf_state_793_1;
				}
				return null;
			__obf_state_793_default:
				{
					if (!_animCfgCache.TryGetValue(anim, out var value))
					{
						goto __obf_state_793_2;
					}
					return value;
				}
			__obf_state_793_1:
				{
					int num2 = (int)obj;
					CAnimation cAnimation = ((TbAnimation)(((Tables)(CfgManager.tables)).TbAnimation)).GetOrDefault((num2));
					_animCfgCache[anim] = cAnimation;
					return cAnimation;
				}


		}

		private string GetCfgStr(BlendConfig cfg)
		{
						goto __obf_state_794_default;
			__obf_state_794_0:
				return ZString.Concat((EAnimTag)(cfg.fromID), (string)("->"), (EAnimTag)(cfg.toID));
			__obf_state_794_default:
				if (Enum.IsDefined(typeof(EAnimTag), cfg.fromID))
				{
					goto __obf_state_794_2;
				}
				goto IL_0086;
			__obf_state_794_2:
				if (Enum.IsDefined(typeof(EAnimTag), cfg.toID))
				{
					goto __obf_state_794_0;
				}
				goto IL_0086;
			__obf_state_794_3:
				{
					return ZString.Concat((cfg.fromID), (string)("->"), (cfg.toID));
				}
			IL_0086:
				goto __obf_state_794_3;


		}

		public unsafe BlendConfig QueryBlend(CAnimation from, CAnimation to, FP fromTime, FP startCut)
		{
			int num = 0;
			BlendConfigMap blendConfigMap = default;
			CAnimationPrefix cAnimationPrefix2 = default;
			List<EAnimTag> list = default;
			List<EAnimTag> list2 = default;
			List<BlendConfig> list3 = default;
			EAnimTag current2 = default;
			AnimTag animTag3 = default;
			object obj2 = default;
			BlendConfig blendConfig2 = default;
			BlendConfig blendConfig = default;
			BlendConfig blendConfig4 = default;
			List<BlendConfig> list4 = default;
			Comparison<BlendConfig> comparison = default;
			while (true)
			{
				switch (num)
				{
				default:
					blendConfigMap = ((AnimancerGraph)(((AnimancerComponent)(((CLIP_PreviewAnim)(this)).AnimationComponent)).Graph)).BlendConfigMap;
					cAnimationPrefix2 = ((CLIP_PreviewAnim)(this)).animPrefixConf;
					if (blendConfigMap == null || cAnimationPrefix2 == null || from == null || to == null)
					{
						return null;
					}
					break;
				case 1:
				{
					VGame.Core.Pool.PooledObject<List<EAnimTag>> pooledObject = VGame.Core.Pool.ListPool<EAnimTag>.Get(out *(List<EAnimTag>*)((UIntPtr)(&list)));
					try
					{
						switch (0)
						{
						default:
						{
							VGame.Core.Pool.PooledObject<List<EAnimTag>> pooledObject2 = VGame.Core.Pool.ListPool<EAnimTag>.Get(out *(List<EAnimTag>*)((UIntPtr)(&list2)));
							try
							{
								switch (0)
								{
								default:
								{
									CAnimationPrefix cAnimationPrefix = cAnimationPrefix2;
									int num2 = ((CAnimation)(from)).AnimId;
									TraceRt.ViewEnter((336726664));
									((CAnimationPrefix)(cAnimationPrefix)).GetActiveTagList((num2), (fromTime), ref *(List<EAnimTag>*)((UIntPtr)(&list)));
									TraceRt.ViewExit();
									CAnimationPrefix cAnimationPrefix3 = cAnimationPrefix2;
									int num3 = ((CAnimation)(to)).AnimId;
									TraceRt.ViewEnter((ExprUtility.Add((117121738), (295795383))));
									((CAnimationPrefix)(cAnimationPrefix3)).GetAllTag((num3), ref *(List<EAnimTag>*)((UIntPtr)(&list2)));
									TraceRt.ViewExit();
									VGame.Core.Pool.PooledObject<List<BlendConfig>> pooledObject3 = VGame.Core.Pool.ListPool<BlendConfig>.Get(out *(List<BlendConfig>*)((UIntPtr)(&list3)));
									try
									{
										switch (0)
										{
										default:
										{
											List<EAnimTag>.Enumerator enumerator = list.GetEnumerator();
											try
											{
												while (true)
												{
													switch (0)
													{
													default:
													{
														if (!enumerator.MoveNext())
														{
															break;
														}
														switch (0)
														{
														}
														EAnimTag current = enumerator.Current;
														List<EAnimTag>.Enumerator enumerator2 = list2.GetEnumerator();
														try
														{
															while (true)
															{
																IL_0395:
																num = 10;
																while (true)
																{
																	object obj;
																	switch (num)
																	{
																	case 3:
																	{
																		CAnimationPrefix cAnimationPrefix5 = cAnimationPrefix2;
																		int num5 = ((CAnimation)(to)).AnimId;
																		EAnimTag eAnimTag2 = current2;
																		TraceRt.ViewEnter((359084696));
																		AnimTag animTag2 = ((CAnimationPrefix)(cAnimationPrefix5)).HasTagAtTime((num5), (startCut), (EAnimTag)((int)eAnimTag2));
																		TraceRt.ViewExit();
																		animTag3 = animTag2;
																		obj = ((BlendConfigMap)(blendConfigMap)).GetConfig(((int)current), ((int)current2));
																		if (obj == null)
																		{
																			obj2 = obj;
																			num = 8;
																			continue;
																		}
																		goto IL_03b5;
																	}
																	case 9:
																	{
																		BlendConfig blendConfig3 = blendConfig2;
																		FP fP = (animTag3.EndTime) - (startCut);
																		blendConfig3.blendTime = ((FP*)((nint)(&fP)))->AsFloat();
																		list3.Add(blendConfig2);
																		break;
																	}
																	case 6:
																		obj = ((BlendConfigMap)(blendConfigMap)).poseDefault;
																		goto IL_03b5;
																	case 0:
																		list3.Add(blendConfig);
																		break;
																	case 10:
																		if (!enumerator2.MoveNext())
																		{
																			goto end_IL_01a8;
																		}
																		num = 1;
																		continue;
																	default:
																		current2 = enumerator2.Current;
																		if (((EAnimTag)((int)current)).IsType((EAnimTagType)(72)))
																		{
																			num = 4;
																			continue;
																		}
																		goto IL_0298;
																	case 4:
																		if (((EAnimTag)((int)current2)).IsType((EAnimTagType)(72)))
																		{
																			num = 3;
																			continue;
																		}
																		goto IL_0298;
																	case 8:
																		if (current == current2)
																		{
																			num = 6;
																			continue;
																		}
																		obj = null;
																		goto IL_03b5;
																	case 7:
																		blendConfig2 = (BlendConfig)obj2;
																		if (blendConfig2 != null && animTag3 != null)
																		{
																			num = 9;
																			continue;
																		}
																		break;
																	case 2:
																		blendConfig = ((BlendConfigMap)(blendConfigMap)).GetConfig(((int)current), ((int)current2));
																		if (blendConfig != null)
																		{
																			num = 5;
																			continue;
																		}
																		break;
																	case 5:
																		{
																			CAnimationPrefix cAnimationPrefix4 = cAnimationPrefix2;
																			int num4 = ((CAnimation)(to)).AnimId;
																			EAnimTag eAnimTag = current2;
																			TraceRt.ViewEnter((423918996));
																			AnimTag animTag = ((CAnimationPrefix)(cAnimationPrefix4)).HasTagAtTime((num4), (startCut), (EAnimTag)((int)eAnimTag));
																			TraceRt.ViewExit();
																			if (animTag != null)
																			{
																				num = 0;
																				continue;
																			}
																			break;
																		}
																		IL_0298:
																		num = 2;
																		continue;
																		IL_03b5:
																		obj2 = obj;
																		num = 7;
																		continue;
																	}
																	goto IL_0395;
																	continue;
																	end_IL_01a8:
																	break;
																}
																break;
															}
														}
														finally
														{
															switch (0)
															{
															default:
																((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
																break;
															}
														}
														continue;
													}
													}
													break;
												}
											}
											finally
											{
												switch (0)
												{
												default:
													((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
													break;
												}
											}
											num = 3;
											while (true)
											{
												List<BlendConfig> list5;
												Comparison<BlendConfig> comparison2;
												switch (num)
												{
												default:
													blendConfig4 = ((BlendConfigMap)(blendConfigMap)).GetConfig((((CAnimation)(from)).AnimId), (((CAnimation)(to)).AnimId));
													if (blendConfig4 != null)
													{
														num = 1;
														break;
													}
													goto IL_049e;
												case 1:
													list3.Add(blendConfig4);
													goto IL_049e;
												case 4:
													list5 = list4;
													comparison2 = (<>c.<>9__67_0 = (BlendConfig a, BlendConfig b) => b.priority.CompareTo(a.priority));
													goto IL_04f4;
												case 2:
													list5 = list3;
													comparison2 = <>c.<>9__67_0;
													if (comparison2 == null)
													{
														comparison = comparison2;
														list4 = list5;
														num = 4;
														break;
													}
													goto IL_04f4;
												case 0:
													{
														list4.Sort(comparison);
														return ((IEnumerable<BlendConfig>)(list3)).FirstOrDefault();
													}
													IL_049e:
													num = 2;
													break;
													IL_04f4:
													comparison = comparison2;
													list4 = list5;
													num = 0;
													break;
												}
											}
										}
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)pooledObject3/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
								}
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		private AnimationClip tryGetAnimationClip(string key)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return AssetCache.GetCachedAsset<AnimationClip>((string)(key));
				case 2:
					return MonoUtil.LoadAnimationClip((string)(key));
				}
				num = ((!Application.isPlaying) ? 2 : 1);
			}
		}

		public void AutoScale()
		{
			Timeline timeline2 = default;
						goto __obf_state_795_default;
			__obf_state_795_3:
				timeline2 = ((Game.Base.UniScript.TL.ActionClip)(this)).root as Timeline;
				if (timeline2 != null)
				{
					goto __obf_state_795_1;
				}
				return;
			__obf_state_795_default:
				if (!autoScaleTimeline)
				{
					return;
				}
				goto __obf_state_795_2;
			__obf_state_795_2:
				if (!Application.isPlaying)
				{
					return;
				}
				goto __obf_state_795_3;
			__obf_state_795_1:
				{
					Timeline timeline = timeline2;
					TraceRt.ViewEnter((243751500));
					FP fP = ((Game.Base.UniScript.TL.ActionClip)(this)).length;
					TraceRt.ViewExit();
					TraceRt.ViewEnter((148863276));
					((Timeline)(timeline)).length = (fP);
					TraceRt.ViewExit();
					return;
				}


		}

		public void SetAnimationClip(AnimationClip clip)
		{
			_animationClip = clip;
		}

		public unsafe void RegisterAlignAnimation()
		{
			ClipAlignRegistration.Register((IActor)(((Game.Base.UniScript.TL.ActionClip)(this)).actor), ref alignDispatcher, (Action)(AlignCallback));
		}

		public unsafe void UnregisterAlignAnimation()
		{
			ClipAlignRegistration.Unregister(ref alignDispatcher, (Action)(AlignCallback));
		}

		static CLIP_PreviewAnim()
		{
			CLIP_PreviewAnim.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_796_default;
			__obf_state_796_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_PreviewAnim[]>())
				{
					goto __obf_state_796_3;
				}
				return;
			__obf_state_796_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_PreviewAnim>())
				{
					goto __obf_state_796_1;
				}
				goto IL_0042;
			__obf_state_796_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_PreviewAnim>)(new CLIP_PreviewAnimFormatter()));
				goto IL_0042;
			__obf_state_796_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_PreviewAnim[]>)(new ArrayFormatter<CLIP_PreviewAnim>()));
					return;
				}
			IL_0042:
				goto __obf_state_796_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_PreviewAnim? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (11) : ExprUtility.Multiply((-1698596379), (-1555418321)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value.overrideBlend, in value._blendIn, in value.startCutFrame, in value.endCutFrame, in value._animationClipConfigId, in value.autoScaleTimeline, in value.useSpecialModel);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_PreviewAnim? value)
		{
			int num = 16;
			bool flag2 = default;
			byte b = default;
			bool enable = default;
			int num5 = default;
			int num3 = default;
			FP fP2 = default;
			byte b2 = default;
			int id = default;
			bool flag3 = default;
			int uid = default;
			FP fP = default;
			int num4 = default;
			bool flag = default;
			int num6 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 11)
					{
					}
					goto IL_0ab1;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_0ab1;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != 9)
					{
						num = 57;
						break;
					}
					goto IL_0ab1;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 7)
					{
						num = 66;
						break;
					}
					goto IL_0ab1;
				case 81:
					if (8 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0513;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != 9)
					{
						num = 65;
						break;
					}
					goto IL_0ab1;
				case 46:
					value._enable = enable;
					goto IL_0919;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_0ab1;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_PreviewAnim)), ((b2)), ((b)));
					return;
				case 4:
					value.startCutFrame = num3;
					goto IL_061b;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 30;
						break;
					}
					goto IL_0ab1;
				case 0:
					if (value == null)
					{
						goto IL_04d7;
					}
					goto IL_0b7b;
				case 43:
					if ((1) <= b)
					{
						num = 56;
						break;
					}
					goto IL_0931;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 48;
						break;
					}
					goto IL_0ab1;
				case 13:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_059f;
				case 2:
					if (7 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0d1d;
				case 53:
					if (10 <= b)
					{
						num = 18;
						break;
					}
					goto IL_05f5;
				case 29:
					value.overrideBlend = flag3;
					goto IL_09ae;
				case 14:
					if (6 <= b)
					{
						num = 75;
						break;
					}
					goto IL_08bd;
				case 76:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					_ = 11;
					goto IL_0ab1;
				case 42:
					value = new CLIP_PreviewAnim();
					num = (MemoryPackSerializer.release ? 43 : 69);
					break;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 5)
					{
						num = 61;
						break;
					}
					goto IL_0ab1;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, bool, FP, int, int, int, bool, bool>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP2)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)), out *(bool*)((UIntPtr)(&flag3)), out *(FP*)((UIntPtr)(&fP)), out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&num4)), out *(int*)((UIntPtr)(&num5)), out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag2)));
					goto IL_04d7;
				case 6:
					value._uid = uid;
					goto IL_0173;
				case 58:
					value = null;
					return;
				case 80:
					value.overrideBlend = flag3;
					goto IL_0325;
				case 64:
					num2 = 11;
					goto IL_0dda;
				case 40:
					value._enable = enable;
					goto IL_07bf;
				case 3:
					if (4 <= b)
					{
						num = 68;
						break;
					}
					goto IL_0b93;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 5)
					{
						num = 79;
						break;
					}
					goto IL_0ab1;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 64 : 67);
					}
					else
					{
						num = 58;
					}
					break;
				case 75:
					value._blendIn = fP;
					goto IL_08bd;
				case 19:
					if (8 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0a99;
				case 62:
					if (11 <= b)
					{
						num = 24;
						break;
					}
					return;
				case 63:
					num = ((value != null) ? 77 : 54);
					break;
				case 47:
					value._id = id;
					goto IL_0b87;
				case 67:
					num2 = 11;
					goto IL_0dda;
				case 5:
					value._animationClipConfigId = num5;
					goto IL_0ca0;
				case 18:
					value.autoScaleTimeline = flag;
					goto IL_05f5;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 6)
					{
						num = 70;
						break;
					}
					goto IL_0ab1;
				case 33:
					value.endCutFrame = num4;
					goto IL_0a99;
				case 45:
					value._id = id;
					value._startTime = fP2;
					value._enable = enable;
					value._uid = uid;
					value.overrideBlend = flag3;
					value._blendIn = fP;
					value.startCutFrame = num3;
					value.endCutFrame = num4;
					value._animationClipConfigId = num5;
					value.autoScaleTimeline = flag;
					value.useSpecialModel = flag2;
					return;
				case 12:
					if (7 <= b)
					{
						num = 4;
						break;
					}
					goto IL_061b;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 8)
					{
						num = 38;
						break;
					}
					goto IL_0ab1;
				case 69:
					if ((1) <= b)
					{
						num = 47;
						break;
					}
					goto IL_0b87;
				case 20:
					if (5 <= b)
					{
						num = 80;
						break;
					}
					goto IL_0325;
				case 50:
					value.endCutFrame = num4;
					goto IL_0513;
				case 59:
					if (4 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0173;
				case 15:
					if (9 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0601;
				case 9:
					value.useSpecialModel = flag2;
					return;
				case 60:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_07f1;
				case 23:
					if (3 <= b)
					{
						num = 40;
						break;
					}
					goto IL_07bf;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_0ab1;
				case 54:
					id = 0;
					fP2 = default;
					enable = (byte)(0) != 0;
					uid = ExprUtility.Multiply((-1691519837), (0));
					flag3 = (byte)(0) != 0;
					fP = default;
					num3 = 0;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					num5 = 0;
					flag = (byte)(0) != 0;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0215;
				case 52:
					if (10 <= b)
					{
						num = 78;
						break;
					}
					goto IL_04ef;
				case 74:
					num = ((value == null) ? 35 : 72);
					break;
				case 73:
					num = ((b <= b2) ? 63 : 8);
					break;
				case 68:
					value._uid = uid;
					goto IL_0b93;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 39;
						break;
					}
					goto IL_0ab1;
				case 36:
					value.startCutFrame = num3;
					goto IL_0d1d;
				case 25:
					value._startTime = fP2;
					goto IL_059f;
				case 32:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0368;
				case 55:
					value._animationClipConfigId = num5;
					goto IL_0601;
				case 34:
					if (11 <= b)
					{
						num = 9;
						break;
					}
					return;
				case 51:
					if (9 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0ca0;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 8)
					{
						num = 41;
						break;
					}
					goto IL_0ab1;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 10)
					{
						num = 76;
						break;
					}
					goto IL_0ab1;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 7;
						break;
					}
					goto IL_0ab1;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 44;
						break;
					}
					goto IL_0ab1;
				case 31:
					if (3 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0919;
				case 1:
					b2 = (byte)num6;
					num = ((b != b2) ? 73 : 74);
					break;
				case 17:
					value._blendIn = fP;
					goto IL_0368;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 28;
						break;
					}
					goto IL_0ab1;
				case 11:
					value._startTime = fP2;
					goto IL_07f1;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 7)
					{
						num = 71;
						break;
					}
					goto IL_0ab1;
				case 72:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					flag3 = value.overrideBlend;
					fP = value._blendIn;
					num3 = value.startCutFrame;
					num4 = value.endCutFrame;
					num5 = value._animationClipConfigId;
					flag = value.autoScaleTimeline;
					flag2 = value.useSpecialModel;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					goto IL_0b7b;
				case 56:
					value._id = id;
					goto IL_0931;
				case 77:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					flag3 = value.overrideBlend;
					fP = value._blendIn;
					num3 = value.startCutFrame;
					num4 = value.endCutFrame;
					num5 = value._animationClipConfigId;
					flag = value.autoScaleTimeline;
					flag2 = value.useSpecialModel;
					goto IL_0215;
				case 24:
					value.useSpecialModel = flag2;
					return;
				case 78:
					value.autoScaleTimeline = flag;
					goto IL_04ef;
				case 22:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_09ae;
				case 79:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
						if (b != 6)
						{
							num = 21;
							break;
						}
						goto IL_0ab1;
					}
					IL_07bf:
					num = 3;
					break;
					IL_0dda:
					num6 = num2;
					num = 1;
					break;
					IL_0325:
					num = 32;
					break;
					IL_0173:
					num = 20;
					break;
					IL_0919:
					num = 59;
					break;
					IL_0368:
					num = 2;
					break;
					IL_08bd:
					num = 12;
					break;
					IL_09ae:
					num = 14;
					break;
					IL_04ef:
					num = 34;
					break;
					IL_0215:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 37 : 27);
						break;
					}
					goto IL_0ab1;
					IL_05f5:
					num = 62;
					break;
					IL_0d1d:
					num = 81;
					break;
					IL_07f1:
					num = 31;
					break;
					IL_0601:
					num = 53;
					break;
					IL_059f:
					num = 23;
					break;
					IL_0513:
					num = 51;
					break;
					IL_0ca0:
					num = 52;
					break;
					IL_0b87:
					num = 13;
					break;
					IL_0931:
					num = 60;
					break;
					IL_0b7b:
					num = 45;
					break;
					IL_04d7:
					num = 42;
					break;
					IL_0a99:
					num = 15;
					break;
					IL_0ab1:
					num = 0;
					break;
					IL_061b:
					num = 19;
					break;
					IL_0b93:
					num = 22;
					break;
				}
			}
		}

		public CLIP_PreviewAnim()
		{
			string[] array = new string[2];
			array[0] = "Assets/ArtRes/Characters/Emote/Ani";
			array[1] = "Assets/ArtRes/Characters/Emote_GamePlay/Ani";
			emoteAnimPath = array;
			emoteAnimationList = new List<string>();
			_animCfgCache = new Dictionary<AnimationClip, CAnimation>();
			base..ctor();
		}
	}
}
