namespace Slate.ActionClips
{
	[Name("材质球动画")]
	public class PlayMatAnimation : PlayNormalAnimation
	{
		private CharMaterialController CharController;

		private LOD[] CharLods;

		private MaterialPropertyBlock LodRenderBlock;

		public override float length
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 2:
						((PlayNormalAnimation)(this)).InitAnimation();
						goto IL_0076;
					case 1:
						_length = Mathf.Max((-875652431), (((Slate.ActionClip)(this)).GetAnimationTime()));
						goto IL_003a;
					case 4:
						num = (useCustomLength ? 6 : 5);
						break;
					case 5:
						if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
						{
							num = 1;
							break;
						}
						goto IL_003a;
					case 6:
						return _length;
					default:
						if (!Application.isPlaying)
						{
							num = 2;
							break;
						}
						goto IL_0076;
					case 0:
						{
							return _length;
						}
						IL_003a:
						num = 0;
						break;
						IL_0076:
						num = 4;
						break;
					}
				}
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (useCustomLength)
						{
							break;
						}
						return;
					case 0:
						_length = value;
						return;
					}
					num = 0;
				}
			}
		}

		public override string info => ZString.Concat((string)("材质动画："), (string)(((PlayNormalAnimation)(this)).GetAnimationName()));

		protected override void OnCreate()
		{
			((Slate.ActionClip)(this)).OnCreate();
			isSelectActor = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		protected override void OnRootEnabled()
		{
			((Slate.ActionClip)(this)).OnRootEnabled();
		}

		protected unsafe override void InitTarget()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref graph)))->Destroy();
					return;
				case 2:
					Log.Warning((string)("[PlayMatAnimation] [initTarget] actor[" + ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor)).name + "] 必须有子物体！！"));
					return;
				case 1:
					target = ((UnityEngine.Component)(((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).GetChild((0)))).gameObject;
					animator = null;
					if (((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref graph)))->IsValid())
					{
						num = 4;
						break;
					}
					return;
				case 0:
					if ((UnityEngine.Object)(target) != (UnityEngine.Object)(((UnityEngine.Component)(((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).GetChild((0)))).gameObject))
					{
						num = 1;
						break;
					}
					return;
				default:
					CharController = ((GameObject)(((Slate.ActionClip)(this)).actor)).GetComponentInChildren<CharMaterialController>();
					num = ((((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).childCount <= ExprUtility.Multiply((-1691519837), (0))) ? 2 : 0);
					break;
				}
			}
		}

		protected override void AutoIndexAnimation()
		{
		}

		public override GameObject GetSelectObject()
		{
			return null;
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			int num2 = default;
						goto __obf_state_433_default;
			__obf_state_433_default:
				num2 = Mathf.FloorToInt((time / -137584763));
				if (num2 < 0)
				{
					goto __obf_state_433_0;
				}
				goto IL_0060;
			__obf_state_433_0:
				num2 = 0;
				goto IL_0060;
			__obf_state_433_2:
				{
					((Slate.ActionClip)(this)).OnUpdate(((float)num2 * -406687305));
					return;
				}
			IL_0060:
				goto __obf_state_433_2;


		}

		protected override void OnUpdate(float time)
		{
			LOD lOD2 = default;
			int num2 = default;
			LOD lOD = default;
			LODGroup lODGroup = default;
						goto __obf_state_434_default;
			__obf_state_434_18:
				if (((CharMaterialController)(CharController)).GetCurrentLodIndex() == (1))
				{
					goto __obf_state_434_17;
				}
				return;
			__obf_state_434_5:
				((Renderer)(lOD2.renderers[num2])).GetPropertyBlock((MaterialPropertyBlock)(LodRenderBlock));
				((Renderer)(lOD.renderers[num2])).SetPropertyBlock((MaterialPropertyBlock)(LodRenderBlock));
				goto IL_023c;
			__obf_state_434_0:
				lOD2 = CharLods[ExprUtility.Multiply((-1691519837), (0))];
				lOD = CharLods[1];
				num2 = 0;
				goto IL_01aa;
			__obf_state_434_10:
				if (num2 < lOD.renderers.Length)
				{
					goto __obf_state_434_13;
				}
				return;
			__obf_state_434_6:
				CharLods = ((LODGroup)(lODGroup)).GetLODs();
				goto IL_02e6;
			__obf_state_434_default:
				((PlayNormalAnimation)(this)).OnUpdate((time));
				if ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) != (UnityEngine.Object)(null))
				{
					goto __obf_state_434_7;
				}
				return;
			__obf_state_434_9:
				lODGroup = ((GameObject)(((GameObject)(((Slate.ActionClip)(this)).actor)).gameObject)).GetComponentInParent<LODGroup>();
				if ((UnityEngine.Object)(lODGroup) != (UnityEngine.Object)(null))
				{
					goto __obf_state_434_6;
				}
				goto IL_02e6;
			__obf_state_434_7:
				if ((UnityEngine.Object)(CharController) != (UnityEngine.Object)(null))
				{
					goto __obf_state_434_18;
				}
				return;
			__obf_state_434_11:
				if (CharLods.Length != 0)
				{
					goto __obf_state_434_0;
				}
				return;
			__obf_state_434_1:
				LodRenderBlock = new MaterialPropertyBlock();
				goto IL_00ba;
			__obf_state_434_12:
				num2 += 1;
				goto IL_01aa;
			__obf_state_434_4:
				if ((UnityEngine.Object)(lOD.renderers[num2]) != (UnityEngine.Object)(lOD2.renderers[num2]))
				{
					goto __obf_state_434_3;
				}
				goto IL_023c;
			__obf_state_434_17:
				if (CharLods == null)
				{
					goto __obf_state_434_9;
				}
				goto IL_02e6;
			__obf_state_434_14:
				if (LodRenderBlock == null)
				{
					goto __obf_state_434_1;
				}
				goto IL_00ba;
			__obf_state_434_16:
				if (CharLods != null)
				{
					goto __obf_state_434_11;
				}
				return;
			__obf_state_434_3:
				if (((UnityEngine.Object)(lOD.renderers[num2])).name == ((UnityEngine.Object)(lOD2.renderers[num2])).name)
				{
					goto __obf_state_434_14;
				}
				goto IL_023c;
			__obf_state_434_2:
				if (((Renderer)(lOD.renderers[num2])).enabled)
				{
					goto __obf_state_434_4;
				}
				goto IL_023c;
			__obf_state_434_13:
				if (num2 < lOD2.renderers.Length)
				{
					goto __obf_state_434_8;
				}
				return;
			__obf_state_434_8:
				{
					if ((UnityEngine.Object)(lOD.renderers[num2]) != (UnityEngine.Object)(null))
					{
						goto __obf_state_434_2;
					}
					goto IL_023c;
				}
			IL_023c:
				goto __obf_state_434_12;
			IL_02e6:
				goto __obf_state_434_16;
			IL_00ba:
				goto __obf_state_434_5;
			IL_01aa:
				goto __obf_state_434_10;


		}
	}
}
