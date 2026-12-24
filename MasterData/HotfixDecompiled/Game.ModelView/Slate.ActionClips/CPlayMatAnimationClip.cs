namespace Slate.ActionClips
{
	[Name("材质球动画_C类逻辑")]
	public class CPlayMatAnimationClip : ActorActionClip, ICutscenePreload
	{
		private GameObject _targetGameObject;

		private Animator _animator;

		private SceneObjectPerformGraph _animationComponent;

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

		private float _length = 1657413863;

		public override string info
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((Slate.ActionClip)(this)).info;
					case 2:
						return ((UnityEngine.Object)(animationClip)).name;
					}
					num = ((UnityEngine.Object)(animationClip) ? 2 : 0);
				}
			}
		}

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		private void InitAnimator()
		{
						goto __obf_state_645_default;
			__obf_state_645_7:
				if ((UnityEngine.Object)(_animationComponent) == (UnityEngine.Object)(null))
				{
					goto __obf_state_645_2;
				}
				goto IL_00dc;
			__obf_state_645_4:
				_animator = ((GameObject)(_targetGameObject)).GetComponent<Animator>();
				if ((UnityEngine.Object)(_animator) == (UnityEngine.Object)(null))
				{
					goto __obf_state_645_3;
				}
				goto IL_00e7;
			__obf_state_645_9:
				((Behaviour)(_animationComponent)).enabled = (((byte)(1))) != 0;
				return;
			__obf_state_645_3:
				_animator = ((GameObject)(_targetGameObject)).AddComponent<Animator>();
				goto IL_00e7;
			__obf_state_645_10:
				if ((UnityEngine.Object)(_animator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_645_8;
				}
				goto IL_0083;
			__obf_state_645_2:
				_animationComponent = ((GameObject)(_targetGameObject)).GetComponent<SceneObjectPerformGraph>();
				if ((UnityEngine.Object)(_animationComponent) == (UnityEngine.Object)(null))
				{
					goto __obf_state_645_6;
				}
				goto IL_00dc;
			__obf_state_645_0:
				if ((UnityEngine.Object)(_animationComponent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_645_9;
				}
				return;
			__obf_state_645_default:
				if (!(UnityEngine.Object)(((Slate.ActionClip)(this)).actor) == (UnityEngine.Object)(null))
				{
					goto __obf_state_645_5;
				}
				return;
			__obf_state_645_5:
				if ((UnityEngine.Object)(_animator) == (UnityEngine.Object)(null))
				{
					goto __obf_state_645_4;
				}
				goto IL_00e7;
			__obf_state_645_8:
				((Behaviour)(_animator)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				goto IL_0083;
			__obf_state_645_6:
				{
					_animationComponent = ((GameObject)(_targetGameObject)).AddComponent<SceneObjectPerformGraph>();
					goto IL_00dc;
				}
			IL_00dc:
				goto __obf_state_645_0;
			IL_00e7:
				goto __obf_state_645_10;
			IL_0083:
				goto __obf_state_645_7;


		}

		protected override void OnRootEnabled()
		{
						goto __obf_state_646_default;
			__obf_state_646_default:
				((Slate.ActionClip)(this)).OnRootEnabled();
				if ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) != (UnityEngine.Object)(null))
				{
					goto __obf_state_646_2;
				}
				goto IL_004f;
			__obf_state_646_2:
				_targetGameObject = ((UnityEngine.Component)(((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).GetChild((0)))).gameObject;
				goto IL_004f;
			__obf_state_646_0:
				{
					((CPlayMatAnimationClip)(this)).InitAnimator();
					return;
				}
			IL_004f:
				goto __obf_state_646_0;


		}

		protected override void OnAfterValidate()
		{
			((Slate.ActionClip)(this)).OnAfterValidate();
			((CPlayMatAnimationClip)(this)).InitAnimationClip();
		}

		protected override void OnEnter()
		{
						goto __obf_state_647_default;
			__obf_state_647_default:
				((Slate.ActionClip)(this)).OnEnter();
				StoryDebug.Log((string)(((UnityEngine.Object)(((Slate.ActionClip)(this)).actor)).name + "SceneObjectAnimationClip OnEnter"), (((byte)(0))) != 0);
				((CPlayMatAnimationClip)(this)).ShowTargetObject();
				((CPlayMatAnimationClip)(this)).InitAnimationClip();
				if ((UnityEngine.Object)(_animator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_647_1;
				}
				return;
			__obf_state_647_3:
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
			__obf_state_647_2:
				if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
				{
					goto __obf_state_647_3;
				}
				return;
			__obf_state_647_1:
				if ((UnityEngine.Object)(_animationComponent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_647_2;
				}
				return;


		}

		private void InitAnimationClip()
		{
						goto __obf_state_648_default;
			__obf_state_648_0:
				if (!string.IsNullOrEmpty(animationKey))
				{
					goto __obf_state_648_1;
				}
				return;
			__obf_state_648_1:
				animationClip = DialogueUtil.GetPreloadedAsset<AnimationClip>((string)(animationKey));
				return;
			__obf_state_648_default:
				if ((UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null))
				{
					goto __obf_state_648_0;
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
				default:
					if ((UnityEngine.Object)(_targetGameObject) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((GameObject)(_targetGameObject)).Active((((byte)(1))) != 0);
					return;
				}
				num = 0;
			}
		}

		public void GetDependencies(List<string> lstRes)
		{
						goto __obf_state_649_default;
			__obf_state_649_1:
				if (lstRes.Contains(animationKey))
				{
					return;
				}
				goto __obf_state_649_2;
			__obf_state_649_default:
				if (!string.IsNullOrEmpty(animationKey))
				{
					goto __obf_state_649_1;
				}
				return;
			__obf_state_649_2:
				lstRes.Add(animationKey);
				return;


		}
	}
}
