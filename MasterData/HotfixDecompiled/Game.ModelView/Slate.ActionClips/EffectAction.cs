namespace Slate.ActionClips
{
	[Category("特效专用")]
	[Name("添加特效出现节点")]
	public class EffectAction : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length;

		private EffectController effectController;

		public bool isCameraEffect;

		public GameObject target;

		[HideInInspector]
		public bool isSelectActor = (byte)(1) != 0;

		private float effectTime = 943836882;

		private float _lastUpdateTime = 943836882;

		private Animator _animator;

		protected GameObject _effectRoot;

		protected GameObject _firstEffetRoot;

		private bool isIgnoreSampleAnimation;

		public override float length
		{
			get
			{
								goto __obf_state_475_default;
				__obf_state_475_default:
					if (_length == 1913848805)
					{
						goto __obf_state_475_2;
					}
					goto IL_0046;
				__obf_state_475_2:
					((EffectAction)(this)).TryGetLength();
					goto IL_0046;
				__obf_state_475_1:
					{
						return _length;
					}
				IL_0046:
					goto __obf_state_475_1;


			}
		}

		public override string info
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(target) != (UnityEngine.Object)(null))
						{
							break;
						}
						return "特效出现节点";
					case 1:
						return ((UnityEngine.Object)(((GameObject)(target)).gameObject)).name;
					}
					num = 1;
				}
			}
		}

		protected virtual GameObject effectRoot
		{
			get
			{
								goto __obf_state_476_default;
				__obf_state_476_default:
					if ((UnityEngine.Object)(_effectRoot) == (UnityEngine.Object)(null))
					{
						goto __obf_state_476_2;
					}
					goto IL_0056;
				__obf_state_476_2:
					_effectRoot = GameObject.Find((string)("EffectRoot"));
					goto IL_0056;
				__obf_state_476_1:
					{
						return _effectRoot;
					}
				IL_0056:
					goto __obf_state_476_1;


			}
		}

		protected GameObject firstEffetRoot
		{
			get
			{
				Transform transform = default;
								goto __obf_state_477_default;
				__obf_state_477_4:
					if ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) != (UnityEngine.Object)(null))
					{
						goto __obf_state_477_1;
					}
					goto IL_0093;
				__obf_state_477_default:
					if ((UnityEngine.Object)(_firstEffetRoot) == (UnityEngine.Object)(null))
					{
						goto __obf_state_477_4;
					}
					goto IL_0093;
				__obf_state_477_1:
					if (((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).childCount > 0)
					{
						goto __obf_state_477_2;
					}
					goto IL_0093;
				__obf_state_477_5:
					_firstEffetRoot = ((UnityEngine.Component)(transform)).gameObject;
					goto IL_0093;
				__obf_state_477_2:
					transform = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).GetChild((0));
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_477_5;
					}
					goto IL_0093;
				__obf_state_477_0:
					{
						return _firstEffetRoot;
					}
				IL_0093:
					goto __obf_state_477_0;


			}
		}

		private void TryGetLength()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					float num2 = ((EffectController)(effectController)).GetAnimationTime();
					effectTime = ((EffectController)(effectController)).GetEffectTime();
					_length = Mathf.Max((num2), (effectTime));
					return;
				}
				}
				((EffectAction)(this)).InitController((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				if ((UnityEngine.Object)(effectController) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		protected override void OnRootEnabled()
		{
						goto __obf_state_478_default;
			__obf_state_478_4:
				((EffectAction)(this)).AttachToVfxNode();
				((EffectAction)(this)).InitController((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				if ((UnityEngine.Object)(target) != (UnityEngine.Object)(null))
				{
					goto __obf_state_478_1;
				}
				return;
			__obf_state_478_default:
				if ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) != (UnityEngine.Object)(null))
				{
					goto __obf_state_478_0;
				}
				goto IL_007c;
			__obf_state_478_1:
				((GameObject)(((GameObject)(target)).gameObject)).SetActive((((byte)(0))) != 0);
				return;
			__obf_state_478_3:
				target = ((Slate.ActionClip)(this)).actor;
				goto IL_007c;
			__obf_state_478_0:
				{
					if (isSelectActor)
					{
						goto __obf_state_478_3;
					}
					goto IL_007c;
				}
			IL_007c:
				goto __obf_state_478_4;


		}

		protected override void OnEnter()
		{
			((EffectAction)(this)).AttachToVfxNode();
			((EffectAction)(this)).SetActive((((byte)(1))) != 0);
		}

		protected override void OnUpdate(float time, float previousTime)
		{
						goto __obf_state_479_default;
			__obf_state_479_default:
				if (Application.isPlaying)
				{
					goto __obf_state_479_4;
				}
				goto IL_004d;
			__obf_state_479_4:
				if (time.Equals(previousTime))
				{
					return;
				}
				goto IL_004d;
			__obf_state_479_2:
				((EffectController)(effectController)).MoveTime((time));
				return;
			__obf_state_479_1:
				if ((UnityEngine.Object)(effectController) != (UnityEngine.Object)(null))
				{
					goto __obf_state_479_2;
				}
				return;
			__obf_state_479_3:
				{
					((Slate.ActionClip)(this)).OnUpdate((time), (previousTime));
					if (Application.isPlaying)
					{
						goto __obf_state_479_1;
					}
					return;
				}
			IL_004d:
				goto __obf_state_479_3;


		}

		protected override void OnExit()
		{
						goto __obf_state_480_default;
			__obf_state_480_3:
				((GameObject)(((GameObject)(target)).gameObject)).SetActive((((byte)(0))) != 0);
				goto IL_006a;
			__obf_state_480_4:
				((EffectAction)(this)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_0087;
			__obf_state_480_default:
				if ((UnityEngine.Object)(effectController) != (UnityEngine.Object)(null))
				{
					goto __obf_state_480_4;
				}
				goto IL_0087;
			__obf_state_480_0:
				if ((UnityEngine.Object)(target) != (UnityEngine.Object)(null))
				{
					goto __obf_state_480_3;
				}
				goto IL_006a;
			__obf_state_480_2:
				{
					((EffectAction)(this)).LeaveVfxNode();
					return;
				}
			IL_006a:
				goto __obf_state_480_2;
			IL_0087:
				goto __obf_state_480_0;


		}

		protected override void OnReverseEnter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(effectController) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((EffectAction)(this)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((EffectController)(effectController)).Play();
					return;
				}
				num = 0;
			}
		}

		protected override void OnReverse()
		{
			((EffectAction)(this)).LeaveVfxNode();
		}

		protected override void OnRootDisabled()
		{
			((Slate.ActionClip)(this)).OnRootDisabled();
			((EffectAction)(this)).LeaveVfxNode();
			((Slate.ActionClip)(this)).OnExit();
		}

		private void InitController(bool showDialog = false)
		{
						goto __obf_state_481_default;
			__obf_state_481_0:
				effectController = ((GameObject)(target)).GetComponent<EffectController>();
				if ((UnityEngine.Object)(effectController) != (UnityEngine.Object)(null))
				{
					goto __obf_state_481_1;
				}
				return;
			__obf_state_481_1:
				((EffectController)(effectController)).DoAwake();
				return;
			__obf_state_481_default:
				if ((UnityEngine.Object)(target) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_481_0;


		}

		public void SetActive(bool b)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					((EffectController)(effectController)).Play();
					return;
				default:
					if ((UnityEngine.Object)(effectController) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 3:
					((EffectController)(effectController)).Stop();
					return;
				case 1:
					((GameObject)(((UnityEngine.Component)(effectController)).gameObject)).SetActive(((b ? ((byte)1) : ((byte)0))) != 0);
					((Behaviour)(effectController)).enabled = ((b ? ((byte)1) : ((byte)0))) != 0;
					if (!(UnityEngine.Object)(effectController) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = (b ? 2 : 3);
					break;
				case 0:
					if (((GameObject)(((UnityEngine.Component)(effectController)).gameObject)).activeSelf == b)
					{
						return;
					}
					num = 1;
					break;
				}
			}
		}

		private void UpdateAnimatorState()
		{
						goto __obf_state_482_default;
			__obf_state_482_1:
				if ((UnityEngine.Object)(_animator) == (UnityEngine.Object)(null))
				{
					goto __obf_state_482_4;
				}
				goto IL_00e6;
			__obf_state_482_4:
				if ((UnityEngine.Object)(((EffectAction)(this)).firstEffetRoot) != (UnityEngine.Object)(null))
				{
					goto __obf_state_482_3;
				}
				goto IL_00e6;
			__obf_state_482_2:
				if ((UnityEngine.Object)(_animator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_482_0;
				}
				return;
			__obf_state_482_0:
				((Behaviour)(_animator)).enabled = (((byte)(0))) != 0;
				return;
			__obf_state_482_default:
				if (Application.isPlaying)
				{
					goto __obf_state_482_1;
				}
				return;
			__obf_state_482_3:
				{
					_animator = ((GameObject)(((EffectAction)(this)).firstEffetRoot)).GetComponent<Animator>();
					goto IL_00e6;
				}
			IL_00e6:
				goto __obf_state_482_2;


		}

		protected virtual void AttachToVfxNode()
		{
			int num = 4;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(target) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 5:
					((EffectAction)(this)).SetParent((Transform)(((GameObject)(gameObject)).transform));
					return;
				case 0:
					gameObject = ((UnityEngine.Component)(((Slate.IDirector)(((Slate.ActionClip)(this)).root)).camera)).gameObject;
					goto IL_0059;
				case 2:
					gameObject = null;
					num = (isCameraEffect ? 0 : 1);
					break;
				case 1:
					gameObject = ((EffectAction)(this)).effectRoot;
					goto IL_0059;
				case 3:
					{
						if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
						{
							num = 5;
							break;
						}
						return;
					}
					IL_0059:
					num = 3;
					break;
				}
			}
		}

		protected virtual void LeaveVfxNode()
		{
						goto __obf_state_483_default;
			__obf_state_483_default:
				if ((UnityEngine.Object)(target) != (UnityEngine.Object)(null))
				{
					goto __obf_state_483_1;
				}
				return;
			__obf_state_483_2:
				if ((UnityEngine.Object)(((EffectAction)(this)).effectRoot) != (UnityEngine.Object)(null))
				{
					goto __obf_state_483_3;
				}
				return;
			__obf_state_483_1:
				if (isCameraEffect)
				{
					goto __obf_state_483_2;
				}
				return;
			__obf_state_483_3:
				((EffectAction)(this)).SetParent((Transform)(((GameObject)(((EffectAction)(this)).effectRoot)).transform));
				return;


		}

		public void SetParent(Transform parentTrans)
		{
						goto __obf_state_484_default;
			__obf_state_484_default:
				if ((UnityEngine.Object)(target) != (UnityEngine.Object)(null))
				{
					goto __obf_state_484_1;
				}
				return;
			__obf_state_484_2:
				((Transform)(((GameObject)(target)).transform)).SetParent((Transform)(parentTrans));
				((Transform)(((GameObject)(((GameObject)(target)).gameObject)).transform)).localPosition = (Vector3.zero);
				((Transform)(((GameObject)(((GameObject)(target)).gameObject)).transform)).localRotation = (Quaternion.identity);
				((Transform)(((GameObject)(((GameObject)(target)).gameObject)).transform)).localScale = (Vector3.one);
				return;
			__obf_state_484_1:
				if ((UnityEngine.Object)(parentTrans) != (UnityEngine.Object)(null))
				{
					goto __obf_state_484_2;
				}
				return;


		}

		public override GameObject GetSelectObject()
		{
			return null;
		}

		public override AnimationClip GetAnimationClip()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(effectController) != (UnityEngine.Object)(null))
					{
						break;
					}
					return null;
				case 1:
					return effectController.animationClip;
				}
				num = 1;
			}
		}

		public void SetIgnoreSampleAnimation(bool b)
		{
			isIgnoreSampleAnimation = b;
		}
	}
}
