namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(Game.Base.UniScript.TL.ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Name("分段预览动画", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("动画")]
	[ViewScript]
	[ExecuteInEdit]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_SegmentAnim : Game.Base.UniScript.TL.ActionClip, IResourceMapping, IMemoryPackable<CLIP_SegmentAnim>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_SegmentAnimFormatter : MemoryPackFormatter<CLIP_SegmentAnim>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_SegmentAnim value)
			{
				CLIP_SegmentAnim.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_SegmentAnim value)
			{
				CLIP_SegmentAnim.Deserialize(ref reader, ref value);
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<BlendConfig> <>9__73_0;

			internal int <QueryBlend>b__73_0(BlendConfig a, BlendConfig b)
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

		public bool isRootMotion;

		public Vector3 actorPostion { get; set; } = Vector3.zero;

		public Quaternion actorRotation { get; set; } = Quaternion.identity;

		public CharacterAnimator AnimationComponent
		{
			get
			{
				int num = 11;
				GameObject gameObject = default;
				AnimancerComponent animancerComponent = default;
				int num2 = default;
				AnimancerComponent[] array = default;
				while (true)
				{
					switch (num)
					{
					default:
						gameObject = ((IActor)(((Game.Base.UniScript.TL.ActionClip)(this)).actor)).GameObject();
						if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
						{
							return null;
						}
						num = 7;
						break;
					case 1:
						UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(animancerComponent));
						goto IL_00c2;
					case 7:
						if ((UnityEngine.Object)(_animation) == (UnityEngine.Object)(null))
						{
							num = 6;
							break;
						}
						goto IL_00b6;
					case 5:
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0111;
					case 3:
						((CharacterAnimator)(_animation)).BindAnimContext();
						((AnimancerComponent)(_animation)).ActionOnDisable = (AnimancerComponent.DisableAction)2;
						((UnityEngine.Object)(_animation)).hideFlags = (HideFlags)(52);
						goto IL_0188;
					case 10:
						if ((UnityEngine.Object)(_animation) == (UnityEngine.Object)(null))
						{
							num = 8;
							break;
						}
						goto IL_0188;
					case 8:
						_animation = ((GameObject)(gameObject)).AddComponent<CharacterAnimator>();
						if ((UnityEngine.Object)(_animation) != (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_0188;
					case 6:
					{
						AnimancerComponent[] array2 = ((GameObject)(gameObject)).GetComponentsInChildren<AnimancerComponent>((((byte)(1))) != 0);
						_animation = ((IEnumerable<CharacterAnimator>)(((IEnumerable)(array2)).OfType<CharacterAnimator>())).FirstOrDefault();
						array = array2;
						num2 = 0;
						goto IL_0111;
					}
					case 9:
						num = ((num2 >= array.Length) ? 10 : 4);
						break;
					case 4:
						animancerComponent = array[num2];
						if ((UnityEngine.Object)(animancerComponent) != (UnityEngine.Object)(_animation))
						{
							num = 1;
							break;
						}
						goto IL_00c2;
					case 2:
						((CLIP_SegmentAnim)(this)).InitBlendConfig();
						((CLIP_SegmentAnim)(this)).InitEmoteAnim();
						goto IL_00b6;
					case 0:
						{
							return _animation;
						}
						IL_00b6:
						num = 0;
						break;
						IL_00c2:
						num = 5;
						break;
						IL_0188:
						num = 2;
						break;
						IL_0111:
						num = 9;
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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 4:
						if (((CLIP_SegmentAnim)(this)).animPrefixConf != null)
						{
							num = 5;
							continue;
						}
						break;
					default:
						num = ((!string.IsNullOrEmpty(_AnimationClipKey)) ? 2 : 4);
						continue;
					case 2:
						return _AnimationClipKey;
					case 1:
						return _AnimationClipKey = ((CAnimation)(((CLIP_SegmentAnim)(this)).animConf)).GetAnimFinalKey((CAnimationPrefix)(((CLIP_SegmentAnim)(this)).animPrefixConf));
					case 5:
						if (((CLIP_SegmentAnim)(this)).animConf != null)
						{
							num = 0;
							continue;
						}
						break;
					case 0:
						if (!string.IsNullOrEmpty(((CAnimation)(((CLIP_SegmentAnim)(this)).animConf)).AddressableKey))
						{
							num = 1;
							continue;
						}
						break;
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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (string.IsNullOrEmpty(((CLIP_SegmentAnim)(this)).AnimationClipKey))
						{
							return null;
						}
						num = 1;
						break;
					default:
						num = ((UnityEngine.Object)(_animationClip) != (UnityEngine.Object)(null) ? 2 : 0);
						break;
					case 2:
						return _animationClip;
					case 1:
						_animationClip = ((CLIP_SegmentAnim)(this)).LoadAnimationClip((string)(((CLIP_SegmentAnim)(this)).AnimationClipKey));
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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return _animationBytes;
					default:
						num = ((_animationBytes == null) ? 3 : 0);
						break;
					case 3:
						if (string.IsNullOrEmpty(((CLIP_SegmentAnim)(this)).AnimationClipKey))
						{
							return null;
						}
						num = 2;
						break;
					case 2:
						_animationBytes = ((AnimStreamDummyCache)(AnimStreamDummyCache.Instance)).GetAnimationBytes((string)(((CLIP_SegmentAnim)(this)).AnimationClipKey));
						return _animationBytes;
					}
				}
			}
		}

		public override bool isValid => (UnityEngine.Object)(((CLIP_SegmentAnim)(this)).AnimationClip) != (UnityEngine.Object)(null);

		public override FP length
		{
			get
			{
				int num = 4;
				float num2 = default;
				FP fP3 = default;
				FP fP2 = default;
				FP fP;
				while (true)
				{
					switch (num)
					{
					default:
					{
						TraceRt.ViewEnter((513571355));
						bool flag = ((Game.Base.UniScript.TL.ActionClip)(this)).isValid;
						TraceRt.ViewExit();
						num = (flag ? 0 : 2);
						continue;
					}
					case 0:
						num2 = ((CLIP_SegmentAnim)(this)).animationClipLength;
						fP3 = ((FP)(((CLIP_SegmentAnim)(this)).startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal);
						num = ((((CLIP_SegmentAnim)(this)).endCutFrame <= 0) ? 5 : 7);
						continue;
					case 1:
						fP2 = (FP)(num2);
						goto IL_00e1;
					case 7:
						fP2 = ((FP)(((CLIP_SegmentAnim)(this)).endCutFrame)) * (EngineTime.fixedDeltaTime_Orignal);
						if ((fP2) > ((FP)(num2)))
						{
							num = 1;
							continue;
						}
						goto IL_00e1;
					case 2:
						return (FP)(0);
					case 5:
						fP2 = (FP)(num2);
						goto IL_00e1;
					case 3:
						fP = (FP)(0);
						break;
					case 6:
						{
							fP = (fP2) - (fP3);
							if ((fP) < ((FP)(0)))
							{
								num = 3;
								continue;
							}
							break;
						}
						IL_00e1:
						num = 6;
						continue;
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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (FP)(0);
					case 1:
						return ((FP)(TSMath.CeilToInt((((FP)(((CLIP_SegmentAnim)(this)).animationClipLength - ExitFade)) / (EngineTime.fixedDeltaTime_Orignal))))) * (EngineTime.fixedDeltaTime_Orignal);
					}
					TraceRt.ViewEnter((0x5AF1B6DC ^ 1493633535));
					bool flag = ((Game.Base.UniScript.TL.ActionClip)(this)).isValid;
					TraceRt.ViewExit();
					num = (flag ? 1 : 0);
				}
			}
		}

		private float animationClipLength
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((AnimationClip)(((CLIP_SegmentAnim)(this)).AnimationClip)).length;
					case 1:
						return _cachedAnimationClipLength;
					}
					num = ((_cachedAnimationClipLength > 1913848805) ? 1 : 0);
				}
			}
		}

		public override bool preSample => (byte)(0) != 0;

		public CAnimationPrefix animPrefixConf
		{
			get
			{
				int num = 1;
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
					case 0:
						return ((TbAnimationPrefix)(((Tables)(CfgManager.tables)).TbAnimationPrefix)).GetOrDefault((((SerializableUnit)(serializableUnit)).ConfigId));
					}
					num = 0;
				}
			}
		}

		public CAnimation animConf => ((TbAnimation)(((Tables)(CfgManager.tables)).TbAnimation)).GetOrDefault((((CLIP_SegmentAnim)(this)).animationClipConfigId));

		public override FP blendIn => _blendIn;

		public int startCutFrame { get; set; }

		public int endCutFrame { get; set; }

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
						goto __obf_state_801_default;
			__obf_state_801_1:
				if ((UnityEngine.Object)(((IActor)(((Game.Base.UniScript.TL.ActionClip)(this)).actor)).GameObject()) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_801_0;
			__obf_state_801_default:
				if (((Game.Base.UniScript.TL.ActionClip)(this)).actor != null)
				{
					goto __obf_state_801_1;
				}
				return;
			__obf_state_801_0:
				((Transform)(((GameObject)(((IActor)(((Game.Base.UniScript.TL.ActionClip)(this)).actor)).GameObject())).transform)).position = (((CLIP_SegmentAnim)(this)).actorPostion);
				((Transform)(((GameObject)(((IActor)(((Game.Base.UniScript.TL.ActionClip)(this)).actor)).GameObject())).transform)).rotation = (((CLIP_SegmentAnim)(this)).actorRotation);
				return;


		}

		private AnimationClip LoadAnimationClip(string fileName)
		{
			int num = 1;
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
				case 0:
					UnityEngine.Debug.LogWarning((ZString.Format((string)("无法找到动画文件: {0}"), (string)(fileName))));
					return null;
				}
				num = 0;
			}
		}

		public AnimationClip SetAnimationClipKey(string key)
		{
			_AnimationClipKey = key;
			((CLIP_SegmentAnim)(this)).OnAnimationKeyChange();
			return ((CLIP_SegmentAnim)(this)).AnimationClip;
		}

		private IEnumerable AnimationKeyConfig()
		{
						goto __obf_state_802_default;
			__obf_state_802_default:
				if (emoteAnimationList.Count <= 0)
				{
					goto __obf_state_802_2;
				}
				goto IL_0044;
			__obf_state_802_2:
				((CLIP_SegmentAnim)(this)).InitEmoteAnim();
				goto IL_0044;
			__obf_state_802_0:
				{
					return emoteAnimationList;
				}
			IL_0044:
				goto __obf_state_802_0;


		}

		private void InitEmoteAnim()
		{
			switch (0)
			{
			}
			emoteAnimationList.Clear();
			try
			{
				int num = 5;
				string fileNameWithoutExtension = default;
				string[] array2 = default;
				int num3 = default;
				string text = default;
				int num2 = default;
				string[] files = default;
				string[] array = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						emoteAnimationList.Add(fileNameWithoutExtension);
						goto IL_0124;
					default:
						array2 = emoteAnimPath;
						num3 = 0;
						goto IL_0148;
					case 3:
						text = array2[num3];
						num = (Directory.Exists(text) ? 8 : 6);
						break;
					case 2:
						num2 = ExprUtility.Add((num2), (1));
						goto IL_00e2;
					case 10:
						if (num3 < array2.Length)
						{
							num = 3;
							break;
						}
						goto end_IL_002f;
					case 7:
						UnityEngine.Debug.Log((ZString.Format((string)("在路径 {0} 中找到 {1} 个动画文件"), (string)(text), (files.Length))));
						goto IL_013c;
					case 9:
						num = ((num2 < array.Length) ? 11 : 7);
						break;
					case 4:
						if (!string.IsNullOrEmpty(fileNameWithoutExtension))
						{
							num = 1;
							break;
						}
						goto IL_0124;
					case 0:
						num3 = ExprUtility.Add((num3), (1));
						goto IL_0148;
					case 11:
					{
						string obj = array[num2];
						fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(obj);
						if (obj.EndsWith(".anim"))
						{
							num = 4;
							break;
						}
						goto IL_0124;
					}
					case 8:
						files = Directory.GetFiles(text, "*.anim", (SearchOption)(1));
						array = files;
						num2 = 0;
						goto IL_00e2;
					case 6:
						{
							UnityEngine.Debug.LogWarning((ZString.Format((string)("动画路径不存在: {0}"), (string)(text))));
							goto IL_013c;
						}
						IL_0124:
						num = 2;
						break;
						IL_013c:
						num = 0;
						break;
						IL_0148:
						num = 10;
						break;
						IL_00e2:
						num = 9;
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
						goto __obf_state_803_default;
			__obf_state_803_5:
				{
					FP fP = ((Game.Base.UniScript.TL.IDirector)(((Game.Base.UniScript.TL.ActionClip)(this)).root)).currentTime;
					TraceRt.ViewEnter((95618381));
					FP fP2 = ((Game.Base.UniScript.TL.ActionClip)(this)).endTime;
					TraceRt.ViewExit();
					if ((fP) <= (fP2))
					{
						goto __obf_state_803_1;
					}
					goto IL_00db;
				}
			__obf_state_803_default:
				{
					_animationClip = null;
					_animationBytes = null;
					_cachedAnimationClipLength = 943836882;
					_state = null;
					((CLIP_SegmentAnim)(this)).startCutFrame = (0);
					TraceRt.ViewEnter((34908715));
					bool flag = ((Game.Base.UniScript.TL.ActionClip)(this)).TryGetHandler(out *(AActionClipHandler*)((UIntPtr)(&aActionClipHandler2)));
					TraceRt.ViewExit();
					if (flag)
					{
						goto __obf_state_803_3;
					}
					goto IL_00db;
				}
			__obf_state_803_3:
				if ((((Game.Base.UniScript.TL.IDirector)(((Game.Base.UniScript.TL.ActionClip)(this)).root)).currentTime) >= (((Game.Base.UniScript.TL.ActionClip)(this)).startTime))
				{
					goto __obf_state_803_5;
				}
				goto IL_00db;
			__obf_state_803_4:
				animationClip = ((CLIP_SegmentAnim)(this)).LoadAnimationClip((string)(_AnimationClipKey));
				if (!(UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null))
				{
					goto __obf_state_803_2;
				}
				return;
			__obf_state_803_1:
				{
					AActionClipHandler aActionClipHandler = aActionClipHandler2;
					TraceRt.ViewEnter((240044790));
					((AActionClipHandler)(aActionClipHandler)).Enter((Game.Base.UniScript.TL.ActionClip)(this));
					TraceRt.ViewExit();
					goto IL_00db;
				}
			__obf_state_803_2:
				{
					_animationClip = animationClip;
					_cachedAnimationClipLength = ((AnimationClip)(animationClip)).length;
					return;
				}
			IL_00db:
				goto __obf_state_803_4;


		}

		private void InitBlendConfig()
		{
			object obj = default;
			BlendConfigList blendConfigList = default;
						goto __obf_state_804_default;
			__obf_state_804_1:
				if (obj != null)
				{
					goto __obf_state_804_4;
				}
				return;
			__obf_state_804_default:
				if (((AnimancerGraph)(((AnimancerComponent)(_animation)).Graph)).BlendConfigMap != null)
				{
					return;
				}
				goto __obf_state_804_2;
			__obf_state_804_2:
				if (((CLIP_SegmentAnim)(this)).animPrefixConf != null)
				{
					goto __obf_state_804_0;
				}
				return;
			__obf_state_804_4:
				((AnimancerGraph)(((AnimancerComponent)(_animation)).Graph)).BlendConfigMap = (BlendConfigMap)(new BlendConfigMap(blendConfigList));
				return;
			__obf_state_804_0:
				blendConfigList = GameConfigCache.LoadAnimBlend<BlendConfigList>((string)(PathUtil.GetAnimBlendPath((string)(((CAnimationPrefix)(((CLIP_SegmentAnim)(this)).animPrefixConf)).AddrPrefix))));
				obj = blendConfigList?.configs;
				goto __obf_state_804_1;


		}

		public CAnimation GetAnimCfg(AnimationClip anim)
		{
			object obj = default;
						goto __obf_state_805_default;
			__obf_state_805_2:
				obj = ((AnimancerComponent)(((CLIP_SegmentAnim)(this)).AnimationComponent)).GetKey((AnimationClip)(anim));
				if (obj is int)
				{
					goto __obf_state_805_0;
				}
				return null;
			__obf_state_805_default:
				{
					if (_animCfgCache.TryGetValue(anim, out var value))
					{
						return value;
					}
					goto __obf_state_805_2;
				}
			__obf_state_805_0:
				{
					int num2 = (int)obj;
					CAnimation cAnimation = ((TbAnimation)(((Tables)(CfgManager.tables)).TbAnimation)).GetOrDefault((num2));
					_animCfgCache[anim] = cAnimation;
					return cAnimation;
				}


		}

		private string GetCfgStr(BlendConfig cfg)
		{
						goto __obf_state_806_default;
			__obf_state_806_2:
				if (Enum.IsDefined(typeof(EAnimTag), cfg.toID))
				{
					goto __obf_state_806_1;
				}
				goto IL_0026;
			__obf_state_806_default:
				if (Enum.IsDefined(typeof(EAnimTag), cfg.fromID))
				{
					goto __obf_state_806_2;
				}
				goto IL_0026;
			__obf_state_806_1:
				return ZString.Concat((EAnimTag)(cfg.fromID), (string)("->"), (EAnimTag)(cfg.toID));
			__obf_state_806_0:
				{
					return ZString.Concat((cfg.fromID), (string)("->"), (cfg.toID));
				}
			IL_0026:
				goto __obf_state_806_0;


		}

		public unsafe BlendConfig QueryBlend(CAnimation from, CAnimation to, FP fromTime, FP startCut)
		{
			int num = 1;
			BlendConfigMap blendConfigMap = default;
			CAnimationPrefix cAnimationPrefix2 = default;
			List<EAnimTag> list = default;
			List<EAnimTag> list2 = default;
			List<BlendConfig> list3 = default;
			BlendConfig blendConfig2 = default;
			AnimTag animTag3 = default;
			EAnimTag current2 = default;
			object obj2 = default;
			BlendConfig blendConfig = default;
			BlendConfig blendConfig4 = default;
			Comparison<BlendConfig> comparison = default;
			List<BlendConfig> list4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					blendConfigMap = ((AnimancerGraph)(((AnimancerComponent)(((CLIP_SegmentAnim)(this)).AnimationComponent)).Graph)).BlendConfigMap;
					cAnimationPrefix2 = ((CLIP_SegmentAnim)(this)).animPrefixConf;
					if (blendConfigMap == null || cAnimationPrefix2 == null || from == null || to == null)
					{
						return null;
					}
					break;
				case 0:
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
									TraceRt.ViewEnter((117485376));
									((CAnimationPrefix)(cAnimationPrefix)).GetActiveTagList((num2), (fromTime), ref *(List<EAnimTag>*)((UIntPtr)(&list)));
									TraceRt.ViewExit();
									CAnimationPrefix cAnimationPrefix3 = cAnimationPrefix2;
									int num3 = ((CAnimation)(to)).AnimId;
									TraceRt.ViewEnter((246173263));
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
																IL_02db:
																num = 2;
																while (true)
																{
																	object obj;
																	switch (num)
																	{
																	case 5:
																	{
																		BlendConfig blendConfig3 = blendConfig2;
																		FP fP = (animTag3.EndTime) - (startCut);
																		blendConfig3.blendTime = ((FP*)((nint)(&fP)))->AsFloat();
																		list3.Add(blendConfig2);
																		break;
																	}
																	default:
																		current2 = enumerator2.Current;
																		if (((EAnimTag)((int)current)).IsType((EAnimTagType)(72)))
																		{
																			num = 1;
																			continue;
																		}
																		goto IL_02cf;
																	case 9:
																		if (current == current2)
																		{
																			num = 3;
																			continue;
																		}
																		obj = null;
																		goto IL_03ac;
																	case 10:
																	{
																		CAnimationPrefix cAnimationPrefix5 = cAnimationPrefix2;
																		int num5 = ((CAnimation)(to)).AnimId;
																		EAnimTag eAnimTag2 = current2;
																		TraceRt.ViewEnter((257147519));
																		AnimTag animTag2 = ((CAnimationPrefix)(cAnimationPrefix5)).HasTagAtTime((num5), (startCut), (EAnimTag)((int)eAnimTag2));
																		TraceRt.ViewExit();
																		animTag3 = animTag2;
																		obj = ((BlendConfigMap)(blendConfigMap)).GetConfig(((int)current), ((int)current2));
																		if (obj == null)
																		{
																			obj2 = obj;
																			num = 9;
																			continue;
																		}
																		goto IL_03ac;
																	}
																	case 1:
																		if (((EAnimTag)((int)current2)).IsType((EAnimTagType)(72)))
																		{
																			num = 10;
																			continue;
																		}
																		goto IL_02cf;
																	case 2:
																		if (enumerator2.MoveNext())
																		{
																			num = 7;
																			continue;
																		}
																		goto end_IL_019f;
																	case 3:
																		obj = ((BlendConfigMap)(blendConfigMap)).poseDefault;
																		goto IL_03ac;
																	case 0:
																		blendConfig2 = (BlendConfig)obj2;
																		if (blendConfig2 != null && animTag3 != null)
																		{
																			num = 5;
																			continue;
																		}
																		break;
																	case 6:
																		blendConfig = ((BlendConfigMap)(blendConfigMap)).GetConfig(((int)current), ((int)current2));
																		if (blendConfig != null)
																		{
																			num = 8;
																			continue;
																		}
																		break;
																	case 8:
																	{
																		CAnimationPrefix cAnimationPrefix4 = cAnimationPrefix2;
																		int num4 = ((CAnimation)(to)).AnimId;
																		EAnimTag eAnimTag = current2;
																		TraceRt.ViewEnter((470115097));
																		AnimTag animTag = ((CAnimationPrefix)(cAnimationPrefix4)).HasTagAtTime((num4), (startCut), (EAnimTag)((int)eAnimTag));
																		TraceRt.ViewExit();
																		if (animTag != null)
																		{
																			num = 4;
																			continue;
																		}
																		break;
																	}
																	case 4:
																		{
																			list3.Add(blendConfig);
																			break;
																		}
																		IL_03ac:
																		obj2 = obj;
																		num = 0;
																		continue;
																		IL_02cf:
																		num = 6;
																		continue;
																	}
																	goto IL_02db;
																	continue;
																	end_IL_019f:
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
											num = 4;
											while (true)
											{
												List<BlendConfig> list5;
												Comparison<BlendConfig> comparison2;
												switch (num)
												{
												case 2:
													list3.Add(blendConfig4);
													goto IL_04ac;
												case 0:
													list5 = list3;
													comparison2 = <>c.<>9__73_0;
													if (comparison2 == null)
													{
														comparison = comparison2;
														list4 = list5;
														num = 3;
														break;
													}
													goto IL_04ee;
												case 3:
													list5 = list4;
													comparison2 = (<>c.<>9__73_0 = (BlendConfig a, BlendConfig b) => b.priority.CompareTo(a.priority));
													goto IL_04ee;
												default:
													blendConfig4 = ((BlendConfigMap)(blendConfigMap)).GetConfig((((CAnimation)(from)).AnimId), (((CAnimation)(to)).AnimId));
													if (blendConfig4 != null)
													{
														num = 2;
														break;
													}
													goto IL_04ac;
												case 1:
													{
														list4.Sort(comparison);
														return ((IEnumerable<BlendConfig>)(list3)).FirstOrDefault();
													}
													IL_04ac:
													num = 0;
													break;
													IL_04ee:
													comparison = comparison2;
													list4 = list5;
													num = 1;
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
				num = 0;
			}
		}

		private AnimationClip tryGetAnimationClip(string key)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return AssetCache.GetCachedAsset<AnimationClip>((string)(key));
				case 2:
					return MonoUtil.LoadAnimationClip((string)(key));
				}
				num = (Application.isPlaying ? 0 : 2);
			}
		}

		public void AutoScale()
		{
			Timeline timeline2 = default;
						goto __obf_state_807_default;
			__obf_state_807_1:
				timeline2 = ((Game.Base.UniScript.TL.ActionClip)(this)).root as Timeline;
				if (timeline2 != null)
				{
					goto __obf_state_807_0;
				}
				return;
			__obf_state_807_0:
				{
					Timeline timeline = timeline2;
					TraceRt.ViewEnter((ExprUtility.Multiply((-1432725041), (1192945908))));
					FP fP = ((Game.Base.UniScript.TL.ActionClip)(this)).length;
					TraceRt.ViewExit();
					TraceRt.ViewEnter((66620972));
					((Timeline)(timeline)).length = (fP);
					TraceRt.ViewExit();
					return;
				}
			__obf_state_807_default:
				if (autoScaleTimeline)
				{
					goto __obf_state_807_3;
				}
				return;
			__obf_state_807_3:
				if (!Application.isPlaying)
				{
					return;
				}
				goto __obf_state_807_1;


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

		static CLIP_SegmentAnim()
		{
			CLIP_SegmentAnim.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_808_default;
			__obf_state_808_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_SegmentAnim[]>)(new ArrayFormatter<CLIP_SegmentAnim>()));
				return;
			__obf_state_808_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_SegmentAnim>)(new CLIP_SegmentAnimFormatter()));
				goto IL_0050;
			__obf_state_808_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_SegmentAnim[]>())
				{
					goto __obf_state_808_0;
				}
				return;
			__obf_state_808_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_SegmentAnim>())
					{
						goto __obf_state_808_2;
					}
					goto IL_0050;
				}
			IL_0050:
				goto __obf_state_808_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_SegmentAnim? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value.overrideBlend, in value._blendIn, in value._animationClipConfigId, in value.autoScaleTimeline, in value.useSpecialModel);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_SegmentAnim? value)
		{
			int num = 5;
			byte b = default;
			int id = default;
			FP fP2 = default;
			bool enable = default;
			int uid = default;
			bool flag = default;
			FP fP = default;
			int num2 = default;
			bool flag2 = default;
			bool flag3 = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 36:
					if (5 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0123;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, bool, FP, int, bool, bool>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP2)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)), out *(bool*)((UIntPtr)(&flag)), out *(FP*)((UIntPtr)(&fP)), out *(int*)((UIntPtr)(&num2)), out *(bool*)((UIntPtr)(&flag2)), out *(bool*)((UIntPtr)(&flag3)));
					goto IL_08b9;
				case 4:
					value._uid = uid;
					goto IL_0588;
				case 49:
					if (7 <= b)
					{
						num = 17;
						break;
					}
					goto IL_08c5;
				case 37:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					flag = value.overrideBlend;
					fP = value._blendIn;
					num2 = value._animationClipConfigId;
					flag2 = value.autoScaleTimeline;
					flag3 = value.useSpecialModel;
					goto IL_04d1;
				case 67:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					flag = value.overrideBlend;
					fP = value._blendIn;
					num2 = value._animationClipConfigId;
					flag2 = value.autoScaleTimeline;
					flag3 = value.useSpecialModel;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					goto IL_0943;
				case 24:
					value._startTime = fP2;
					goto IL_0762;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_0a3e;
				case 7:
					value._id = id;
					value._startTime = fP2;
					value._enable = enable;
					value._uid = uid;
					value.overrideBlend = flag;
					value._blendIn = fP;
					value._animationClipConfigId = num2;
					value.autoScaleTimeline = flag2;
					value.useSpecialModel = flag3;
					return;
				case 61:
					if (7 <= b)
					{
						num = 50;
						break;
					}
					goto IL_051d;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 10;
						break;
					}
					goto IL_0a3e;
				case 39:
					if ((1) <= b)
					{
						num = 62;
						break;
					}
					goto IL_03f9;
				case 53:
					if (9 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 23:
					value._blendIn = fP;
					goto IL_08a1;
				case 31:
					value.autoScaleTimeline = flag2;
					goto IL_0535;
				case 35:
					value._uid = uid;
					goto IL_01ff;
				case 48:
					value.autoScaleTimeline = flag2;
					goto IL_0b34;
				case 13:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					goto IL_04a9;
				case 50:
					value._animationClipConfigId = num2;
					goto IL_051d;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 2)
					{
						num = 64;
						break;
					}
					goto IL_0a3e;
				case 56:
					if (8 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0535;
				case 12:
					if (value == null)
					{
						goto IL_08b9;
					}
					goto IL_0943;
				case 34:
					value._enable = enable;
					goto IL_0529;
				case 33:
					if (4 <= b)
					{
						num = 35;
						break;
					}
					goto IL_01ff;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 9)
					{
					}
					goto IL_0a3e;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_0a3e;
				case 57:
					if (3 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0529;
				case 1:
					value._id = id;
					goto IL_038f;
				case 54:
					value._startTime = fP2;
					goto IL_03ce;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 5)
					{
						num = 43;
						break;
					}
					goto IL_0a3e;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_0a3e;
				case 66:
					if (8 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0b34;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 47;
						break;
					}
					goto IL_0a3e;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 11;
						break;
					}
					goto IL_0a3e;
				case 9:
					id = 0;
					fP2 = default;
					enable = (byte)(0) != 0;
					uid = 0;
					flag = (byte)(0) != 0;
					fP = default;
					num2 = 0;
					flag2 = (byte)(0) != 0;
					flag3 = (byte)(0) != 0;
					goto IL_04d1;
				case 60:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_038f;
				case 63:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0600;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_0a3e;
				case 42:
					value.useSpecialModel = flag3;
					return;
				case 41:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0762;
				case 28:
					value._enable = enable;
					goto IL_0600;
				case 30:
					value.overrideBlend = flag;
					goto IL_0123;
				case 15:
					value.useSpecialModel = flag3;
					return;
				case 21:
					if (6 <= b)
					{
						num = 23;
						break;
					}
					goto IL_08a1;
				case 32:
					num = ((b > b2) ? 26 : 40);
					break;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 6)
					{
						num = 6;
						break;
					}
					goto IL_0a3e;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					_ = 9;
					goto IL_0a3e;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 8)
					{
						num = 44;
						break;
					}
					goto IL_0a3e;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 65;
						break;
					}
					goto IL_0a3e;
				case 62:
					value._id = id;
					goto IL_03f9;
				case 26:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_SegmentAnim)), ((b2)), ((b)));
					return;
				case 27:
					if (5 <= b)
					{
						num = 25;
						break;
					}
					goto IL_05a0;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 55;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 9 : 9);
					num = 0;
					break;
				case 40:
					num = ((value == null) ? 9 : 37);
					break;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 58;
						break;
					}
					goto IL_0a3e;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_0a3e;
				case 52:
					if (4 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0588;
				case 55:
					value = null;
					return;
				case 59:
					if (2 <= b)
					{
						num = 54;
						break;
					}
					goto IL_03ce;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 5)
					{
						num = 38;
						break;
					}
					goto IL_0a3e;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 8)
					{
						num = 2;
						break;
					}
					goto IL_0a3e;
				case 25:
					value.overrideBlend = flag;
					goto IL_05a0;
				case 51:
					value = new CLIP_SegmentAnim();
					num = ((!MemoryPackSerializer.release) ? 39 : 60);
					break;
				case 0:
					b2 = (byte)num3;
					num = ((b != b2) ? 32 : 45);
					break;
				case 8:
					value._blendIn = fP;
					goto IL_04a9;
				case 45:
					num = ((value == null) ? 18 : 67);
					break;
				case 17:
					value._animationClipConfigId = num2;
					goto IL_08c5;
				case 19:
					{
						if (9 <= b)
						{
							num = 42;
							break;
						}
						return;
					}
					IL_0529:
					num = 52;
					break;
					IL_08b9:
					num = 51;
					break;
					IL_0a3e:
					num = 12;
					break;
					IL_04a9:
					num = 61;
					break;
					IL_0b34:
					num = 53;
					break;
					IL_01ff:
					num = 36;
					break;
					IL_0535:
					num = 19;
					break;
					IL_08a1:
					num = 49;
					break;
					IL_05a0:
					num = 21;
					break;
					IL_0123:
					num = 13;
					break;
					IL_03f9:
					num = 59;
					break;
					IL_08c5:
					num = 56;
					break;
					IL_051d:
					num = 66;
					break;
					IL_0600:
					num = 33;
					break;
					IL_0588:
					num = 27;
					break;
					IL_0762:
					num = 63;
					break;
					IL_0943:
					num = 7;
					break;
					IL_03ce:
					num = 57;
					break;
					IL_038f:
					num = 41;
					break;
					IL_04d1:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 46 : 20);
						break;
					}
					goto IL_0a3e;
				}
			}
		}

		public CLIP_SegmentAnim()
		{
			string[] array = new string[2];
			array[ExprUtility.Multiply((-1691519837), (0))] = "Assets/ArtRes/Characters/Emote/Ani";
			array[1] = "Assets/ArtRes/Characters/Emote_GamePlay/Ani";
			emoteAnimPath = array;
			emoteAnimationList = new List<string>();
			_animCfgCache = new Dictionary<AnimationClip, CAnimation>();
			base..ctor();
		}
	}
}
