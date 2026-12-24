namespace Slate.ActionClips
{
	[Name("场景动画_C类逻辑")]
	public class SceneObjectAnimationClip : ActorActionClip, ICutscenePreload
	{
		private GameObject _targetGameObject;

		private Animator _animator;

		private SceneObjectPerformGraph _animationComponent;

		[NonSerialized]
		public AnimationClip animationClip;

		public string animationKey;

		[UnityEngine.Header("播放逻辑")]
		[SerializeField]
		public PlayingMode playingMode;

		[SerializeField]
		public new float startTime;

		[SerializeField]
		public float loopStartTime;

		[SerializeField]
		public new float endTime = 1840432228;

		[UnityEngine.Header("过渡逻辑")]
		[SerializeField]
		public float blendInTime;

		[SerializeField]
		public BlendType blendInType = (BlendType)(1);

		[SerializeField]
		public AnimationCurve blendInCustomCurve;

		[SerializeField]
		[Tooltip("尾帧混入曲线，用于肢体表现同步：与肢体 Clip 的混入类型一致，才与肢体同步收尾。")]
		public BlendType staticBlendInType = (BlendType)(4);

		[SerializeField]
		public AnimationCurve staticBlendInCustomCurve;

		[SerializeField]
		[Tooltip("结束前多长开始混入尾帧，用于肢体表现同步；0 为播到尾帧停下。")]
		public float staticBlendInDuration;

		[UnityEngine.Header("挂载到角色节点")]
		[SerializeField]
		public bool attachToCharacter;

		[ShowIf("attachToCharacter", 1, false)]
		[SerializeField]
		public int targetSlotID = ExprUtility.Xor((-2097817526), (-2097817525));

		[ShowIf("attachToCharacter", 1, false)]
		[SerializeField]
		public string attachBoneName = "";

		private Transform _originalParent;

		private Vector3 _originalLocalPosition;

		private Quaternion _originalLocalRotation;

		private Vector3 _originalLocalScale;

		private bool _isAttached;

		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		public override string info
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((Slate.ActionClip)(this)).info;
					case 0:
						return ((UnityEngine.Object)(animationClip)).name;
					}
					num = ((UnityEngine.Object)(animationClip) ? 0 : 2);
				}
			}
		}

		public override float length
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return blendInTime;
					case 0:
						return _length;
					}
					num = ((!(_length > blendInTime)) ? 1 : 0);
				}
			}
			set
			{
				_length = value;
			}
		}

		public override float blendIn
		{
			get
			{
				return blendInTime;
			}
			set
			{
			}
		}

		private void InitAnimator()
		{
						goto __obf_state_652_default;
			__obf_state_652_4:
				_animator = ((GameObject)(((Slate.ActionClip)(this)).actor)).AddComponent<Animator>();
				goto IL_0134;
			__obf_state_652_6:
				if ((UnityEngine.Object)(_animator) == (UnityEngine.Object)(null))
				{
					goto __obf_state_652_0;
				}
				goto IL_0134;
			__obf_state_652_default:
				if ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_652_6;
			__obf_state_652_5:
				((Behaviour)(_animator)).enabled = (((byte)(1))) != 0;
				goto IL_0193;
			__obf_state_652_7:
				if ((UnityEngine.Object)(_animationComponent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_652_9;
				}
				return;
			__obf_state_652_2:
				_animationComponent = ((GameObject)(((Slate.ActionClip)(this)).actor)).AddComponent<SceneObjectPerformGraph>();
				goto IL_0129;
			__obf_state_652_3:
				if ((UnityEngine.Object)(_animator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_652_5;
				}
				goto IL_0193;
			__obf_state_652_0:
				_animator = ((GameObject)(((Slate.ActionClip)(this)).actor)).GetComponent<Animator>();
				if ((UnityEngine.Object)(_animator) == (UnityEngine.Object)(null))
				{
					goto __obf_state_652_4;
				}
				goto IL_0134;
			__obf_state_652_9:
				((Behaviour)(_animationComponent)).enabled = (((byte)(1))) != 0;
				return;
			__obf_state_652_10:
				if ((UnityEngine.Object)(_animationComponent) == (UnityEngine.Object)(null))
				{
					goto __obf_state_652_8;
				}
				goto IL_0129;
			__obf_state_652_8:
				{
					_animationComponent = ((GameObject)(((Slate.ActionClip)(this)).actor)).GetComponent<SceneObjectPerformGraph>();
					if ((UnityEngine.Object)(_animationComponent) == (UnityEngine.Object)(null))
					{
						goto __obf_state_652_2;
					}
					goto IL_0129;
				}
			IL_0193:
				goto __obf_state_652_10;
			IL_0129:
				goto __obf_state_652_7;
			IL_0134:
				goto __obf_state_652_3;


		}

		protected override void OnRootEnabled()
		{
						goto __obf_state_653_default;
			__obf_state_653_default:
				((Slate.ActionClip)(this)).OnRootEnabled();
				if ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) != (UnityEngine.Object)(null))
				{
					goto __obf_state_653_0;
				}
				goto IL_0022;
			__obf_state_653_0:
				_targetGameObject = ((GameObject)(((Slate.ActionClip)(this)).actor)).gameObject;
				goto IL_0022;
			__obf_state_653_2:
				{
					((SceneObjectAnimationClip)(this)).InitAnimator();
					return;
				}
			IL_0022:
				goto __obf_state_653_2;


		}

		protected override void OnAfterValidate()
		{
			((Slate.ActionClip)(this)).OnAfterValidate();
		}

		protected override void OnEnter()
		{
						goto __obf_state_654_default;
			__obf_state_654_2:
				if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
				{
					goto __obf_state_654_3;
				}
				return;
			__obf_state_654_default:
				((Slate.ActionClip)(this)).OnEnter();
				StoryDebug.Log((string)(((UnityEngine.Object)(((Slate.ActionClip)(this)).actor)).name + "SceneObjectAnimationClip OnEnter"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((SceneObjectAnimationClip)(this)).ShowTargetObject();
				((SceneObjectAnimationClip)(this)).AttachToCharacterBone();
				((SceneObjectAnimationClip)(this)).InitAnimationClip();
				if ((UnityEngine.Object)(_animator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_654_1;
				}
				return;
			__obf_state_654_1:
				if ((UnityEngine.Object)(_animationComponent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_654_2;
				}
				return;
			__obf_state_654_3:
				{
					SimplePerformConfigMeta simplePerformConfigMeta = new SimplePerformConfigMeta();
					simplePerformConfigMeta.animationClip = animationClip;
					simplePerformConfigMeta.playingMode = playingMode;
					simplePerformConfigMeta.startCutTime = startTime;
					simplePerformConfigMeta.startThenLoopMidTime = loopStartTime;
					simplePerformConfigMeta.endCutTime = endTime;
					simplePerformConfigMeta.transABBlendType = blendInType;
					simplePerformConfigMeta.transABFullTime = blendInTime;
					simplePerformConfigMeta.transABCustomCurve = blendInCustomCurve;
					simplePerformConfigMeta.transStaticBlendType = staticBlendInType;
					simplePerformConfigMeta.transStaticFullTime = staticBlendInDuration;
					simplePerformConfigMeta.transStaticCustomCurve = staticBlendInCustomCurve;
					((SceneObjectPerformGraph)(_animationComponent)).TransSceneObjectAnim((Animator)(_animator), (SimplePerformConfigMeta)(simplePerformConfigMeta), (((byte)(1))) != 0);
					return;
				}


		}

		private void InitAnimationClip()
		{
						goto __obf_state_655_default;
			__obf_state_655_2:
				animationClip = DialogueUtil.GetPreloadedAsset<AnimationClip>((string)(animationKey));
				return;
			__obf_state_655_default:
				if ((UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null))
				{
					goto __obf_state_655_0;
				}
				return;
			__obf_state_655_0:
				if (!string.IsNullOrEmpty(animationKey))
				{
					goto __obf_state_655_2;
				}
				return;


		}

		public virtual void ShowTargetObject()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((GameObject)(_targetGameObject)).Active((((byte)(1))) != 0);
					return;
				}
				if ((UnityEngine.Object)(_targetGameObject) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void AttachToCharacterBone()
		{
			int num = 3;
			Cutscene cutscene = default;
			DialogueActorGroup dialogueActorGroup2 = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!(UnityEngine.Object)(((Slate.ActionClip)(this)).actor) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				default:
					if (attachToCharacter)
					{
						num = 4;
						break;
					}
					return;
				case 4:
					if (!string.IsNullOrEmpty(attachBoneName))
					{
						num = 1;
						break;
					}
					return;
				case 0:
					cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
					if ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 2:
				{
					DialogueActorGroup dialogueActorGroup = null;
					List<CutsceneGroup>.Enumerator enumerator = cutscene.groups.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0121:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (dialogueActorGroup2.SlotID == targetSlotID)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									dialogueActorGroup = dialogueActorGroup2;
									goto end_IL_00be;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									goto end_IL_00be;
								default:
									dialogueActorGroup2 = enumerator.Current as DialogueActorGroup;
									if ((object)dialogueActorGroup2 != null)
									{
										num = 0;
										continue;
									}
									break;
								}
								goto IL_0121;
								continue;
								end_IL_00be:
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
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					num = 1;
					while (true)
					{
						switch (num)
						{
						case 3:
							UnityEngine.Debug.LogWarning(($"[SceneObjectAnimationClip] 未找到SlotID={targetSlotID}的DialogueActorGroup或其角色为空"));
							return;
						case 4:
							if ((UnityEngine.Object)(((CutsceneGroup)(dialogueActorGroup)).actor) == (UnityEngine.Object)(null))
							{
								goto IL_01d0;
							}
							num = 5;
							break;
						default:
							if (!(UnityEngine.Object)(dialogueActorGroup) == (UnityEngine.Object)(null))
							{
								num = 4;
								break;
							}
							goto IL_01d0;
						case 0:
							UnityEngine.Debug.LogWarning(("[SceneObjectAnimationClip] 在角色 " + ((UnityEngine.Object)(((CutsceneGroup)(dialogueActorGroup)).actor)).name + " 上未找到骨骼节点: " + attachBoneName));
							return;
						case 5:
							transform = TransformFindHelper.FindDeepChild((GameObject)(((CutsceneGroup)(dialogueActorGroup)).actor), (string)(attachBoneName));
							num = ((!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null)) ? 2 : 0);
							break;
						case 2:
							{
								_originalParent = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).parent;
								_originalLocalPosition = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localPosition;
								_originalLocalRotation = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localRotation;
								_originalLocalScale = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localScale;
								((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).SetParent((Transform)(transform));
								((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localPosition = (Vector3.zero);
								((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localRotation = (Quaternion.identity);
								((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localScale = (Vector3.one);
								_isAttached = (byte)(1) != 0;
								string[] array = new string[7];
								array[0] = "[SceneObjectAnimationClip] 已将 ";
								array[1] = ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor)).name;
								array[2] = " 挂载到 ";
								array[3] = ((UnityEngine.Object)(((CutsceneGroup)(dialogueActorGroup)).actor)).name;
								array[4] = " 的 ";
								array[5] = attachBoneName;
								array[6] = " 节点下";
								StoryDebug.Log((string)(string.Concat(array)), (((byte)(0))) != 0);
								return;
							}
							IL_01d0:
							num = 3;
							break;
						}
					}
				}
				}
			}
		}

		private void DetachFromCharacterBone()
		{
						goto __obf_state_656_default;
			__obf_state_656_default:
				if (_isAttached)
				{
					goto __obf_state_656_0;
				}
				return;
			__obf_state_656_0:
				if (!(UnityEngine.Object)(((Slate.ActionClip)(this)).actor) == (UnityEngine.Object)(null))
				{
					goto __obf_state_656_1;
				}
				return;
			__obf_state_656_1:
				((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).SetParent((Transform)(_originalParent));
				((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localPosition = (_originalLocalPosition);
				((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localRotation = (_originalLocalRotation);
				((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localScale = (_originalLocalScale);
				_isAttached = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				return;


		}

		protected override void OnExit()
		{
			((Slate.ActionClip)(this)).OnExit();
			((SceneObjectAnimationClip)(this)).DetachFromCharacterBone();
		}

		protected override void OnRootDisabled()
		{
			((Slate.ActionClip)(this)).OnRootDisabled();
			((SceneObjectAnimationClip)(this)).DetachFromCharacterBone();
		}

		public void GetDependencies(List<string> lstRes)
		{
						goto __obf_state_657_default;
			__obf_state_657_1:
				if (lstRes.Contains(animationKey))
				{
					return;
				}
				goto __obf_state_657_0;
			__obf_state_657_default:
				if (!string.IsNullOrEmpty(animationKey))
				{
					goto __obf_state_657_1;
				}
				return;
			__obf_state_657_0:
				lstRes.Add(animationKey);
				return;


		}
	}
}
