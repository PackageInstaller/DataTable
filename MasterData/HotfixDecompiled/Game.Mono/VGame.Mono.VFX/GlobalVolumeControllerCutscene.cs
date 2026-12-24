namespace VGame.Mono.VFX
{
	[ExecuteInEditMode]
	public class GlobalVolumeControllerCutscene : GlobalVolumeController
	{
		public Animator _animator;

		public AnimationClip _animationClip;

		public unsafe override void DoInit()
		{
			AnimatorClipInfo[] array = default;
						goto __obf_state_198_default;
			__obf_state_198_default:
				if ((UnityEngine.Object)(_animator) == (UnityEngine.Object)(null))
				{
					goto __obf_state_198_0;
				}
				goto IL_00a8;
			__obf_state_198_3:
				if ((UnityEngine.Object)(_animator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_198_2;
				}
				goto IL_0070;
			__obf_state_198_0:
				_animator = ((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).GetComponent<Animator>();
				if ((UnityEngine.Object)(_animator) == (UnityEngine.Object)(null))
				{
					goto __obf_state_198_7;
				}
				goto IL_00a8;
			__obf_state_198_5:
				_animationClip = ((AnimatorClipInfo*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref array[0])))->clip;
				goto IL_0070;
			__obf_state_198_7:
				{
					object[] array2 = new object[1];
					array2[ExprUtility.Multiply((-1691519837), (0))] = ((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name;
					UnityEngine.Debug.LogErrorFormat((string)("请为 {0} 添加 Animator 组件，并设定Animation"), (array2));
					goto IL_00a8;
				}
			__obf_state_198_2:
				if ((UnityEngine.Object)(_animationClip) == (UnityEngine.Object)(null))
				{
					goto __obf_state_198_1;
				}
				goto IL_0070;
			__obf_state_198_1:
				array = ((Animator)(_animator)).GetCurrentAnimatorClipInfo((0));
				if (array.Length != 0)
				{
					goto __obf_state_198_5;
				}
				goto IL_0070;
			__obf_state_198_4:
				{
					((VolumeControllerBase)(this)).DoInit();
					return;
				}
			IL_00a8:
				goto __obf_state_198_3;
			IL_0070:
				goto __obf_state_198_4;


		}

		public override void DoUpdate()
		{
			((VolumeControllerBase)(this)).DoUpdate();
		}

		public float GetAnimationTime()
		{
			int num = 0;
			float result;
			while (true)
			{
				switch (num)
				{
				default:
					result = 1913848805;
					if ((UnityEngine.Object)(_animationClip) != (UnityEngine.Object)(null))
					{
						goto IL_001e;
					}
					break;
				case 1:
					result = ((AnimationClip)(_animationClip)).length;
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return result;
		}

		public AnimationClip GetAnimationClip()
		{
			return _animationClip;
		}
	}
}
