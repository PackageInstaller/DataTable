namespace VGame.UniScript.Impl
{
	public class CLIP_PlayAnimationView : IClipPlayAnimationView
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<BlendConfig> <>9__25_0;

			internal int <QueryBlend>b__25_0(BlendConfig a, BlendConfig b)
			{
				return b.priority.CompareTo(a.priority);
			}
		}

		private readonly CLIP_PlayAnimation clip;

		public bool entered;

		public readonly Dictionary<AnimBlendShapeClip, bool> blendShapeTriggeredStates = new Dictionary<AnimBlendShapeClip, bool>();

		public int cachedParentId;

		public SkinnedMeshRenderer[] cachedSkinRenderers;

		[NonSerialized]
		private CharacterAnimator _animation;

		[NonSerialized]
		private AnimationClip _animationClip;

		[NonSerialized]
		private AnimationClip _animationClip_enemy;

		public string FinalAnimationClipKey;

		public AnimationClip FinalAnimationClip;

		public int FinalAnimationClipConfigId;

		private Dictionary<AnimationClip, CAnimation> _animCfgCache;

		[NonSerialized]
		public AnimancerState _state;

		[NonSerialized]
		public AnimancerState _OldState;

		[NonSerialized]
		public bool bNeedResetWeight;

		[NonSerialized]
		public AnimatorCullingMode _originalCullingMode;

		[NonSerialized]
		private EventDispatcherComponent alignDispatcher;

		[NonSerialized]
		public Action AlignCallback;

		public CharacterAnimator animatorComponent;

		private byte[] _animationBytes;

		private byte[] _curveBytes;

		public bool IsValid => (RuntimeSettings.UseAnimStream ? 0 : 1) switch
		{
			0 => ((CLIP_PlayAnimationView)(this)).AnimationBytes != null, 
			_ => (UnityEngine.Object)(((CLIP_PlayAnimationView)(this)).AnimationClip) != (UnityEngine.Object)(null), 
		};

		public CharacterAnimator AnimationComponent
		{
			get
			{
				int num = 4;
				GameObject gameObject = default;
				int num2 = default;
				AnimancerComponent[] array = default;
				AnimancerComponent animancerComponent = default;
				Animator animator = default;
				while (true)
				{
					switch (num)
					{
					case 6:
						((CLIP_PlayAnimationView)(this)).InitBlendConfig();
						goto IL_009a;
					default:
						gameObject = ((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor)).GameObject();
						if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						return null;
					case 9:
						num = ((num2 >= array.Length) ? 8 : 5);
						break;
					case 11:
						num2 += 1;
						goto IL_025a;
					case 10:
						UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(animancerComponent));
						goto IL_00f6;
					case 1:
						animator = ((GameObject)(gameObject)).GetComponent<Animator>();
						num = ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null) ? 7 : 2);
						break;
					case 5:
						animancerComponent = array[num2];
						if ((UnityEngine.Object)(animancerComponent) != (UnityEngine.Object)(_animation))
						{
							num = 10;
							break;
						}
						goto IL_00f6;
					case 7:
						((CLIP_PlayAnimationView)(this)).LogFallbackAnimator((GameObject)(gameObject), (string)("skip-no-animator"));
						return null;
					case 2:
						((CLIP_PlayAnimationView)(this)).LogFallbackAnimator((GameObject)(gameObject), (string)("fallback AddComponent<CharacterAnimator>"));
						_animation = ((GameObject)(gameObject)).AddComponent<CharacterAnimator>();
						((AnimancerComponent)(_animation)).Animator = (Animator)(animator);
						((CharacterAnimator)(_animation)).BindAnimContext();
						((AnimancerComponent)(_animation)).ActionOnDisable = (AnimancerComponent.DisableAction)2;
						((UnityEngine.Object)(_animation)).hideFlags = (HideFlags)(ExprUtility.Add((582985239), (-582985187)));
						goto IL_005a;
					case 0:
					{
						AnimancerComponent[] array2 = ((GameObject)(gameObject)).GetComponentsInChildren<AnimancerComponent>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						_animation = ((IEnumerable<CharacterAnimator>)(((IEnumerable)(array2)).OfType<CharacterAnimator>())).FirstOrDefault();
						array = array2;
						num2 = 0;
						goto IL_025a;
					}
					case 8:
						if ((UnityEngine.Object)(_animation) == (UnityEngine.Object)(null))
						{
							num = 1;
							break;
						}
						goto IL_005a;
					case 3:
						if ((UnityEngine.Object)(_animation) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_009a;
					case 12:
						{
							return _animation;
						}
						IL_025a:
						num = 9;
						break;
						IL_005a:
						num = 6;
						break;
						IL_009a:
						num = 12;
						break;
						IL_00f6:
						num = 11;
						break;
					}
				}
			}
		}

		public AnimationClip AnimationClip_Enemy
		{
			get
			{
				int num = 8;
				AnimationClipInfo animationClipInfo = default;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((!(UnityEngine.Object)(_animationClip_enemy) != (UnityEngine.Object)(null)) ? 0 : 9);
						break;
					case 2:
						((CharacterAnimator)(animatorComponent)).TrySetAnimationClipKey((AnimationClip)(_animationClip_enemy), (((CLIP_PlayAnimation)(clip)).animationClipConfigId_enemy));
						goto IL_01cf;
					case 3:
					{
						CLIP_PlayAnimation cLIP_PlayAnimation3 = clip;
						TraceRt.ViewEnter((339692699));
						string text2 = ((CLIP_PlayAnimation)(cLIP_PlayAnimation3)).AnimationClipKey_enemy;
						TraceRt.ViewExit();
						_animationClip_enemy = ((CLIP_PlayAnimationView)(this)).tryGetAnimationClip((string)(text2));
						if ((UnityEngine.Object)(_animationClip_enemy) == (UnityEngine.Object)(null))
						{
							return null;
						}
						goto IL_022f;
					}
					case 4:
						_animationClip_enemy = animationClipInfo.clip;
						goto IL_022f;
					case 0:
						if (Threader.isMainThread)
						{
							num = 10;
							break;
						}
						goto IL_00f0;
					case 1:
						if ((UnityEngine.Object)(_animationClip_enemy) != (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_01cf;
					case 5:
						if ((UnityEngine.Object)(animatorComponent) != (UnityEngine.Object)(null))
						{
							num = 1;
							break;
						}
						goto IL_01cf;
					case 7:
					{
						AnimStreamDummyCache animStreamDummyCache = AnimStreamDummyCache.Instance;
						CLIP_PlayAnimation cLIP_PlayAnimation2 = clip;
						TraceRt.ViewEnter((ExprUtility.Add((-1888642536), (2117953767))));
						string text = ((CLIP_PlayAnimation)(cLIP_PlayAnimation2)).AnimationClipKey_enemy;
						TraceRt.ViewExit();
						animationClipInfo = ((AnimStreamDummyCache)(animStreamDummyCache)).GetAnimationClip((string)(text));
						if (animationClipInfo == null)
						{
							return null;
						}
						num = 4;
						break;
					}
					case 9:
						return _animationClip_enemy;
					case 10:
					{
						CLIP_PlayAnimation cLIP_PlayAnimation = clip;
						TraceRt.ViewEnter((157758663));
						string value = ((CLIP_PlayAnimation)(cLIP_PlayAnimation)).AnimationClipKey_enemy;
						TraceRt.ViewExit();
						if (!string.IsNullOrEmpty(value))
						{
							num = (RuntimeSettings.UseAnimStream ? 7 : 3);
							break;
						}
						goto IL_00f0;
					}
					case 6:
						{
							return _animationClip_enemy;
						}
						IL_01cf:
						num = 6;
						break;
						IL_00f0:
						return null;
						IL_022f:
						num = 5;
						break;
					}
				}
			}
		}

		public AnimationClip AnimationClip
		{
			get
			{
				int num = 4;
				AnimationClipInfo animationClipInfo = default;
				while (true)
				{
					switch (num)
					{
					case 8:
					{
						AnimStreamDummyCache animStreamDummyCache = AnimStreamDummyCache.Instance;
						CLIP_PlayAnimation cLIP_PlayAnimation3 = clip;
						TraceRt.ViewEnter((157378643));
						string text2 = ((CLIP_PlayAnimation)(cLIP_PlayAnimation3)).AnimationClipKey;
						TraceRt.ViewExit();
						animationClipInfo = ((AnimStreamDummyCache)(animStreamDummyCache)).GetAnimationClip((string)(text2));
						if (animationClipInfo != null)
						{
							num = 10;
							break;
						}
						return null;
					}
					default:
						num = ((UnityEngine.Object)(_animationClip) != (UnityEngine.Object)(null) ? 1 : 2);
						break;
					case 7:
						if ((UnityEngine.Object)(animatorComponent) != (UnityEngine.Object)(null))
						{
							num = 9;
							break;
						}
						goto IL_00fd;
					case 1:
						return _animationClip;
					case 2:
						if (Threader.isMainThread)
						{
							num = 0;
							break;
						}
						goto IL_00c7;
					case 6:
						((CharacterAnimator)(animatorComponent)).TrySetAnimationClipKey((AnimationClip)(_animationClip), (((CLIP_PlayAnimation)(clip)).animationClipConfigId));
						goto IL_00fd;
					case 0:
					{
						CLIP_PlayAnimation cLIP_PlayAnimation2 = clip;
						TraceRt.ViewEnter((374766964 ^ 0x17ED938F));
						string value = ((CLIP_PlayAnimation)(cLIP_PlayAnimation2)).AnimationClipKey;
						TraceRt.ViewExit();
						if (string.IsNullOrEmpty(value))
						{
							goto IL_00c7;
						}
						num = (RuntimeSettings.UseAnimStream ? 8 : 3);
						break;
					}
					case 9:
						if ((UnityEngine.Object)(_animationClip) != (UnityEngine.Object)(null))
						{
							num = 6;
							break;
						}
						goto IL_00fd;
					case 10:
						_animationClip = animationClipInfo.clip;
						goto IL_01b5;
					case 3:
					{
						CLIP_PlayAnimation cLIP_PlayAnimation = clip;
						TraceRt.ViewEnter((361622972));
						string text = ((CLIP_PlayAnimation)(cLIP_PlayAnimation)).AnimationClipKey;
						TraceRt.ViewExit();
						_animationClip = ((CLIP_PlayAnimationView)(this)).tryGetAnimationClip((string)(text));
						if ((UnityEngine.Object)(_animationClip) == (UnityEngine.Object)(null))
						{
							return null;
						}
						goto IL_01b5;
					}
					case 5:
						{
							return _animationClip;
						}
						IL_00c7:
						return null;
						IL_01b5:
						num = 7;
						break;
						IL_00fd:
						num = 5;
						break;
					}
				}
			}
		}

		public byte[] AnimationBytes
		{
			get
			{
				if (!RuntimeSettings.UseAnimStream)
				{
					return null;
				}
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						CLIP_PlayAnimation cLIP_PlayAnimation2 = clip;
						TraceRt.ViewEnter((ExprUtility.Add((598670310), (-151272105))));
						string value = ((CLIP_PlayAnimation)(cLIP_PlayAnimation2)).AnimationClipKey;
						TraceRt.ViewExit();
						if (!string.IsNullOrEmpty(value))
						{
							num = 2;
							break;
						}
						return null;
					}
					default:
						num = ((_animationBytes == null) ? 0 : 3);
						break;
					case 3:
						return _animationBytes;
					case 2:
					{
						AnimStreamDummyCache animStreamDummyCache = AnimStreamDummyCache.Instance;
						CLIP_PlayAnimation cLIP_PlayAnimation = clip;
						TraceRt.ViewEnter((431418966));
						string text = ((CLIP_PlayAnimation)(cLIP_PlayAnimation)).AnimationClipKey;
						TraceRt.ViewExit();
						_animationBytes = ((AnimStreamDummyCache)(animStreamDummyCache)).GetBoneBytes((string)(text));
						return _animationBytes;
					}
					}
				}
			}
		}

		public byte[] CurveBytes
		{
			get
			{
				if (RuntimeSettings.UseAnimStream)
				{
					int num = 2;
					while (true)
					{
						switch (num)
						{
						default:
							num = ((_curveBytes != null) ? 1 : 3);
							break;
						case 3:
						{
							CLIP_PlayAnimation cLIP_PlayAnimation2 = clip;
							TraceRt.ViewEnter((994298845 ^ 0x25092157));
							string value = ((CLIP_PlayAnimation)(cLIP_PlayAnimation2)).AnimationClipKey;
							TraceRt.ViewExit();
							if (!string.IsNullOrEmpty(value))
							{
								num = 0;
								break;
							}
							return null;
						}
						case 1:
							return _curveBytes;
						case 0:
						{
							AnimStreamDummyCache animStreamDummyCache = AnimStreamDummyCache.Instance;
							CLIP_PlayAnimation cLIP_PlayAnimation = clip;
							TraceRt.ViewEnter((6016336));
							string text = ((CLIP_PlayAnimation)(cLIP_PlayAnimation)).AnimationClipKey;
							TraceRt.ViewExit();
							_curveBytes = ((AnimStreamDummyCache)(animStreamDummyCache)).GetCurveBytes((string)(text));
							return _curveBytes;
						}
						}
					}
				}
				return null;
			}
		}

		public CLIP_PlayAnimationView(CLIP_PlayAnimation clip)
		{
			this.clip = clip;
		}

		private unsafe void LogFallbackAnimator(GameObject ga, string action)
		{
			switch (0)
			{
			default:
			{
				Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
				try
				{
					int num = 5;
					Animator animator2 = default;
					ref Utf16ValueStringBuilder reference3 = default;
					object obj28 = default;
					int num9 = default;
					string text8 = default;
					Animator animator = default;
					object obj17 = default;
					object obj19 = default;
					object obj21 = default;
					object obj23 = default;
					object obj25 = default;
					int num11 = default;
					object obj27 = default;
					string text4 = default;
					IActor actor = default;
					SerializableUnit serializableUnit2 = default;
					UnityEngine.Component[] array = default;
					int num7 = default;
					int num5 = default;
					int num12 = default;
					ref Utf16ValueStringBuilder reference2 = default;
					string text2 = default;
					object obj15 = default;
					object obj2 = default;
					object obj4 = default;
					object obj6 = default;
					object obj8 = default;
					object obj10 = default;
					int num3 = default;
					object obj12 = default;
					object obj14 = default;
					while (true)
					{
						string text9;
						object obj16;
						object obj18;
						object obj20;
						object obj22;
						object obj24;
						int num10;
						object obj26;
						string text7;
						int num8;
						ref Utf16ValueStringBuilder reference;
						string text6;
						switch (num)
						{
						case 3:
							text9 = ZString.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(animator2)).gameObject)).name), (string)("@"), (string)(VGame.Mono.TransformExtensions.GetHierarchyPath((Transform)(((GameObject)(((UnityEngine.Component)(animator2)).gameObject)).transform))));
							goto IL_03f3;
						case 11:
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)(44))));
							goto IL_018a;
						case 19:
							((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3)))->Append((string)(obj28));
							num9 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_01ce;
						case 14:
							text8 = utf16ValueStringBuilder.ToString();
							animator = ((GameObject)(ga)).GetComponent<Animator>();
							animator2 = ((GameObject)(ga)).GetComponentInChildren<Animator>((((byte)(1))) != 0);
							if (!(UnityEngine.Object)(animator2) == (UnityEngine.Object)(null))
							{
								num = 3;
								break;
							}
							text9 = "none";
							goto IL_03f3;
						case 4:
							obj16 = obj17;
							obj18 = obj19;
							obj20 = obj21;
							obj22 = obj23;
							obj24 = obj25;
							num10 = num11;
							obj26 = obj27;
							text7 = "yes";
							goto IL_0443;
						case 7:
							text4 = actor.GetType().Name;
							serializableUnit2 = actor as SerializableUnit;
							if (serializableUnit2 != null)
							{
								num = 12;
								break;
							}
							goto IL_0196;
						default:
							array = ((GameObject)(ga)).GetComponents<UnityEngine.Component>();
							num9 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_01ce;
						case 12:
						{
							SerializableUnit serializableUnit = serializableUnit2;
							TraceRt.ViewEnter((230237976));
							int num13 = ((SerializableUnit)(serializableUnit)).LogicId;
							TraceRt.ViewExit();
							num7 = num13;
							goto IL_0196;
						}
						case 1:
							num5 = num12;
							num7 = 0;
							text4 = "null";
							if (actor != null)
							{
								num = 7;
								break;
							}
							goto IL_0196;
						case 18:
						{
							string text10 = ((UnityEngine.Object)(ga)).name;
							string text11 = VGame.Mono.TransformExtensions.GetHierarchyPath((Transform)(((GameObject)(ga)).transform));
							UnityEngine.SceneManagement.Scene scene = ((GameObject)(ga)).scene;
							string text12 = ((UnityEngine.SceneManagement.Scene*)((nint)(&scene)))->name;
							bool flag = ((GameObject)(ga)).activeInHierarchy;
							string text13 = text8;
							if (!(UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
							{
								obj27 = text13;
								num11 = (flag ? 1 : 0);
								obj25 = text12;
								obj23 = text11;
								obj21 = text10;
								obj19 = action;
								obj17 = "[PlayAnimGuard] {0} ga={1} path={2} scene={3} active={4} comps=[{5}] rootAnimator={6} childAnimator={7} actor={8} actorCfg={9} actorLogic={10} clipKey={11} animId={12}";
								num = 6;
							}
							else
							{
								obj27 = text13;
								num11 = (flag ? 1 : 0);
								obj25 = text12;
								obj23 = text11;
								obj21 = text10;
								obj19 = action;
								obj17 = "[PlayAnimGuard] {0} ga={1} path={2} scene={3} active={4} comps=[{5}] rootAnimator={6} childAnimator={7} actor={8} actorCfg={9} actorLogic={10} clipKey={11} animId={12}";
								num = 4;
							}
							break;
						}
						case 0:
							num8 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0401;
						case 6:
							obj16 = obj17;
							obj18 = obj19;
							obj20 = obj21;
							obj22 = obj23;
							obj24 = obj25;
							num10 = num11;
							obj26 = obj27;
							text7 = "no";
							goto IL_0443;
						case 16:
							if (!(UnityEngine.Object)(array[num9]) == (UnityEngine.Object)(null))
							{
								reference2 = ref utf16ValueStringBuilder;
								num = 2;
							}
							else
							{
								reference2 = ref utf16ValueStringBuilder;
								num = 17;
							}
							break;
						case 17:
							reference = ref reference2;
							text6 = "null";
							goto IL_03e3;
						case 15:
							num = ((num9 >= array.Length) ? 14 : 8);
							break;
						case 8:
							if (num9 > 0)
							{
								num = 11;
								break;
							}
							goto IL_018a;
						case 2:
							reference = ref reference2;
							text6 = array[num9].GetType().Name;
							goto IL_03e3;
						case 9:
							num8 = ((IActor)(actor)).ConfigId;
							goto IL_0401;
						case 10:
							text2 = (string)obj15;
							actor = ((Game.Base.UniScript.TL.ActionClip)(clip)).actor;
							num = ((actor == null) ? 0 : 9);
							break;
						case 13:
							{
								object obj = obj2;
								object obj3 = obj4;
								object obj5 = obj6;
								object obj7 = obj8;
								object obj9 = obj10;
								int num2 = num3;
								object obj11 = obj12;
								object obj13 = obj14;
								string text = text2;
								string text3 = text4;
								int num4 = num5;
								int num6 = num7;
								CLIP_PlayAnimation cLIP_PlayAnimation = clip;
								TraceRt.ViewEnter((83015403));
								string text5 = ((CLIP_PlayAnimation)(cLIP_PlayAnimation)).AnimationClipKey;
								TraceRt.ViewExit();
								Log.Error((string)(ZString.Format((string)(obj), (string)(obj3), (string)(obj5), (string)(obj7), (string)(obj9), (((byte)num2)) != 0, (string)(obj11), (string)(obj13), (string)(text), (string)(text3), (num4), (num6), (string)(text5), (((CLIP_PlayAnimation)(clip)).animationClipConfigId))));
								return;
							}
							IL_018a:
							num = 16;
							break;
							IL_0196:
							num = 18;
							break;
							IL_0443:
							obj14 = text7;
							obj12 = obj26;
							num3 = num10;
							obj10 = obj24;
							obj8 = obj22;
							obj6 = obj20;
							obj4 = obj18;
							obj2 = obj16;
							num = 13;
							break;
							IL_03e3:
							obj28 = text6;
							reference3 = ref reference;
							num = 19;
							break;
							IL_03f3:
							obj15 = text9;
							num = 10;
							break;
							IL_0401:
							num12 = num8;
							num = 1;
							break;
							IL_01ce:
							num = 15;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)utf16ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private void InitBlendConfig()
		{
			BlendConfigList blendConfigList = default;
			object obj = default;
						goto __obf_state_780_default;
			__obf_state_780_0:
				((AnimancerGraph)(((AnimancerComponent)(_animation)).Graph)).BlendConfigMap = (BlendConfigMap)(new BlendConfigMap(blendConfigList));
				return;
			__obf_state_780_2:
				if (obj != null)
				{
					goto __obf_state_780_0;
				}
				return;
			__obf_state_780_1:
				blendConfigList = GameConfigCache.LoadAnimBlend<BlendConfigList>((string)(PathUtil.GetAnimBlendPath((string)(((CAnimationPrefix)(((CLIP_PlayAnimation)(clip)).animPrefixConf)).AddrPrefix))));
				obj = blendConfigList?.configs;
				goto __obf_state_780_2;
			__obf_state_780_3:
				if (((CLIP_PlayAnimation)(clip)).animPrefixConf == null)
				{
					return;
				}
				goto __obf_state_780_1;
			__obf_state_780_default:
				if (((AnimancerGraph)(((AnimancerComponent)(_animation)).Graph)).BlendConfigMap == null)
				{
					goto __obf_state_780_3;
				}
				return;


		}

		public CAnimation GetAnimCfg(AnimationClip anim)
		{
			object obj = default;
						goto __obf_state_781_default;
			__obf_state_781_5:
				_animCfgCache = new Dictionary<AnimationClip, CAnimation>();
				goto IL_0108;
			__obf_state_781_default:
				if (_animCfgCache == null)
				{
					goto __obf_state_781_5;
				}
				goto IL_0108;
			__obf_state_781_4:
				obj = ((AnimancerComponent)(((CLIP_PlayAnimationView)(this)).AnimationComponent)).GetKey((AnimationClip)(anim));
				if (obj is int)
				{
					goto __obf_state_781_2;
				}
				return null;
			__obf_state_781_3:
				if (!(UnityEngine.Object)(((CLIP_PlayAnimationView)(this)).AnimationComponent) == (UnityEngine.Object)(null))
				{
					goto __obf_state_781_4;
				}
				return null;
			__obf_state_781_2:
				{
					int num2 = (int)obj;
					CAnimation cAnimation = ((TbAnimation)(((Tables)(CfgManager.tables)).TbAnimation)).GetOrDefault((num2));
					_animCfgCache[anim] = cAnimation;
					return cAnimation;
				}
			__obf_state_781_0:
				{
					if (!_animCfgCache.TryGetValue(anim, out var value))
					{
						goto __obf_state_781_3;
					}
					return value;
				}
			IL_0108:
				goto __obf_state_781_0;


		}

		private string GetCfgStr(BlendConfig cfg)
		{
						goto __obf_state_782_default;
			__obf_state_782_default:
				if (Enum.IsDefined(typeof(EAnimTag), cfg.fromID))
				{
					goto __obf_state_782_0;
				}
				goto IL_001e;
			__obf_state_782_2:
				return ZString.Concat((EAnimTag)(cfg.fromID), (string)("->"), (EAnimTag)(cfg.toID));
			__obf_state_782_0:
				if (Enum.IsDefined(typeof(EAnimTag), cfg.toID))
				{
					goto __obf_state_782_2;
				}
				goto IL_001e;
			__obf_state_782_3:
				{
					return ZString.Concat((cfg.fromID), (string)("->"), (cfg.toID));
				}
			IL_001e:
				goto __obf_state_782_3;


		}

		public unsafe BlendConfig QueryBlend(CAnimation from, CAnimation to, FP fromTime, FP startCut)
		{
			int num = 0;
			BlendConfigMap blendConfigMap = default;
			CAnimationPrefix cAnimationPrefix2 = default;
			List<EAnimTag> list = default;
			List<EAnimTag> list2 = default;
			List<BlendConfig> list3 = default;
			BlendConfig blendConfig = default;
			AnimTag animTag = default;
			EAnimTag current2 = default;
			BlendConfig blendConfig2 = default;
			object obj = default;
			List<BlendConfig> list4 = default;
			BlendConfig blendConfig4 = default;
			Comparison<BlendConfig> comparison = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((CLIP_PlayAnimationView)(this)).AnimationComponent) == (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 2;
					break;
				case 2:
					blendConfigMap = ((AnimancerGraph)(((AnimancerComponent)(((CLIP_PlayAnimationView)(this)).AnimationComponent)).Graph)).BlendConfigMap;
					cAnimationPrefix2 = ((CLIP_PlayAnimation)(clip)).animPrefixConf;
					if (blendConfigMap != null && cAnimationPrefix2 != null && from != null && to != null)
					{
						num = 1;
						break;
					}
					return null;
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
									TraceRt.ViewEnter((0x24C527EC ^ 917275967));
									((CAnimationPrefix)(cAnimationPrefix)).GetActiveTagList((num2), (fromTime), ref *(List<EAnimTag>*)((UIntPtr)(&list)));
									TraceRt.ViewExit();
									CAnimationPrefix cAnimationPrefix3 = cAnimationPrefix2;
									int num3 = ((CAnimation)(to)).AnimId;
									TraceRt.ViewEnter((178249722));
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
																IL_02c7:
																num = 0;
																while (true)
																{
																	object obj2;
																	switch (num)
																	{
																	case 7:
																	{
																		BlendConfig blendConfig3 = blendConfig;
																		FP fP = (animTag.EndTime) - (startCut);
																		blendConfig3.blendTime = ((FP*)((nint)(&fP)))->AsFloat();
																		list3.Add(blendConfig);
																		break;
																	}
																	case 3:
																		if (((EAnimTag)((int)current2)).IsType((EAnimTagType)(72)))
																		{
																			num = 8;
																			continue;
																		}
																		goto IL_0292;
																	case 0:
																		if (!enumerator2.MoveNext())
																		{
																			goto end_IL_01d6;
																		}
																		num = 2;
																		continue;
																	case 10:
																		obj2 = ((BlendConfigMap)(blendConfigMap)).poseDefault;
																		goto IL_03f8;
																	case 1:
																		blendConfig2 = ((BlendConfigMap)(blendConfigMap)).GetConfig(((int)current), ((int)current2));
																		if (blendConfig2 != null)
																		{
																			num = 5;
																			continue;
																		}
																		break;
																	case 8:
																	{
																		CAnimationPrefix cAnimationPrefix5 = cAnimationPrefix2;
																		int num5 = ((CAnimation)(to)).AnimId;
																		EAnimTag eAnimTag2 = current2;
																		TraceRt.ViewEnter((368859816));
																		AnimTag animTag3 = ((CAnimationPrefix)(cAnimationPrefix5)).HasTagAtTime((num5), (startCut), (EAnimTag)((int)eAnimTag2));
																		TraceRt.ViewExit();
																		animTag = animTag3;
																		obj2 = ((BlendConfigMap)(blendConfigMap)).GetConfig(((int)current), ((int)current2));
																		if (obj2 == null)
																		{
																			obj = obj2;
																			num = 9;
																			continue;
																		}
																		goto IL_03f8;
																	}
																	case 5:
																	{
																		CAnimationPrefix cAnimationPrefix4 = cAnimationPrefix2;
																		int num4 = ((CAnimation)(to)).AnimId;
																		EAnimTag eAnimTag = current2;
																		TraceRt.ViewEnter((414583673));
																		AnimTag animTag2 = ((CAnimationPrefix)(cAnimationPrefix4)).HasTagAtTime((num4), (startCut), (EAnimTag)((int)eAnimTag));
																		TraceRt.ViewExit();
																		if (animTag2 != null)
																		{
																			num = 6;
																			continue;
																		}
																		break;
																	}
																	default:
																		current2 = enumerator2.Current;
																		if (((EAnimTag)((int)current)).IsType((EAnimTagType)(72)))
																		{
																			num = 3;
																			continue;
																		}
																		goto IL_0292;
																	case 6:
																		list3.Add(blendConfig2);
																		break;
																	case 9:
																		if (current == current2)
																		{
																			num = 10;
																			continue;
																		}
																		obj2 = null;
																		goto IL_03f8;
																	case 4:
																		{
																			blendConfig = (BlendConfig)obj;
																			if (blendConfig != null && animTag != null)
																			{
																				num = 7;
																				continue;
																			}
																			break;
																		}
																		IL_03f8:
																		obj = obj2;
																		num = 4;
																		continue;
																		IL_0292:
																		num = 1;
																		continue;
																	}
																	goto IL_02c7;
																	continue;
																	end_IL_01d6:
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
												case 1:
													list5 = list4;
													comparison2 = (<>c.<>9__25_0 = (BlendConfig a, BlendConfig b) => b.priority.CompareTo(a.priority));
													goto IL_0537;
												default:
													blendConfig4 = ((BlendConfigMap)(blendConfigMap)).GetConfig((((CAnimation)(from)).AnimId), (((CAnimation)(to)).AnimId));
													if (blendConfig4 != null)
													{
														num = 3;
														break;
													}
													goto IL_04b8;
												case 2:
													list5 = list3;
													comparison2 = <>c.<>9__25_0;
													if (comparison2 == null)
													{
														comparison = comparison2;
														list4 = list5;
														num = 1;
														break;
													}
													goto IL_0537;
												case 3:
													list3.Add(blendConfig4);
													goto IL_04b8;
												case 0:
													{
														list4.Sort(comparison);
														return ((IEnumerable<BlendConfig>)(list3)).FirstOrDefault();
													}
													IL_0537:
													comparison = comparison2;
													list4 = list5;
													num = 0;
													break;
													IL_04b8:
													num = 2;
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
			}
		}

		private AnimationClip tryGetAnimationClip(string key)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (Threader.applicationIsPlaying ? 2 : 0);
					continue;
				case 2:
					return AssetCache.GetCachedAssetAutoLoad<AnimationClip>((string)(key));
				case 0:
					return MonoUtil.LoadAnimationClip((string)(key));
				}
				if (string.IsNullOrEmpty(key))
				{
					return null;
				}
				num = 1;
			}
		}

		public void ReleaseCachedAnim()
		{
			_animationClip = null;
		}

		public unsafe void RegisterAlignAnimation()
		{
			ClipAlignRegistration.Register((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor), ref alignDispatcher, (Action)(AlignCallback));
		}

		public unsafe void UnregisterAlignAnimation()
		{
			ClipAlignRegistration.Unregister(ref alignDispatcher, (Action)(AlignCallback));
		}
	}
}
