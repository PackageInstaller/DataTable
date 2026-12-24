namespace Slate
{
	[Attachable(new System.Type[] { typeof(CameraTrack) })]
	[Description("Camera Shots can be animated directly within this clip. You don't need to create an Actor Group to animate the shot (even though you can if desired).")]
	[Name("Camera Shot Clip")]
	public class CameraShot : DirectorActionClip
	{
		public enum BlendInEffectType
		{
			None,
			FadeFromColor,
			CrossDissolve,
			EaseIn
		}

		public enum BlendOutEffectType
		{
			None,
			FadeToColor
		}

		[SerializeField]
		[HideInInspector]
		private float _length = -2146324607;

		[SerializeField]
		[HideInInspector]
		private float _blendIn;

		[SerializeField]
		[HideInInspector]
		private float _blendOut;

		[SerializeField]
		[HideInInspector]
		private ShotCamera _targetShot;

		[HideInInspector]
		public BlendInEffectType blendInEffect;

		[HideInInspector]
		public BlendOutEffectType blendOutEffect;

		[HideInInspector]
		[Range(0f, 1f)]
		public float steadyCamEffect;

		[HideInInspector]
		public Color fadeToColor = Color.black;

		[HideInInspector]
		public Color fadeFromColor = Color.black;

		[HideInInspector]
		[ActorGroupPopup]
		public ActorGroup overrideShotTargetActorGroup;

		private Color lastFadeColor;

		public override string info
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(((CameraShot)(this)).targetShot) != (UnityEngine.Object)(null))
						{
							return "No Shot Camera Selected";
						}
						break;
					case 0:
						return ((UnityEngine.Object)(((CameraShot)(this)).targetShot)).name;
					}
					num = 0;
				}
			}
		}

		public override bool isValid => (UnityEngine.Object)(((CameraShot)(this)).targetShot) != (UnityEngine.Object)(null);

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

		public override float blendIn
		{
			get
			{
				return _blendIn;
			}
			set
			{
				_blendIn = value;
			}
		}

		public override float blendOut
		{
			get
			{
				return _blendOut;
			}
			set
			{
				_blendOut = value;
			}
		}

		public override bool canCrossBlend => (uint)blendInEffect > (uint)(0);

		public new GameObject actor
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((Slate.ActionClip)(this)).actor;
					case 2:
						return ((UnityEngine.Component)(((CameraShot)(this)).targetShot)).gameObject;
					}
					num = ((!(UnityEngine.Object)(((CameraShot)(this)).targetShot)) ? 0 : 2);
				}
			}
		}

		public CameraShot previousShot { get; private set; }

		public ShotCamera targetShot
		{
			get
			{
				return _targetShot;
			}
			set
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						_targetShot = value;
						((Slate.ActionClip)(this)).ResetAnimatedParameters();
						return;
					}
					if ((UnityEngine.Object)(_targetShot) != (UnityEngine.Object)(value))
					{
						num = 1;
						continue;
					}
					return;
				}
			}
		}

		private CameraTrack track => (CameraTrack)((Slate.ActionClip)(this)).parent;

		[AnimatableParameter]
		public Vector3 position
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return Vector3.zero;
					case 1:
						return ((ShotCamera)(((CameraShot)(this)).targetShot)).localPosition;
					}
					num = ((!(UnityEngine.Object)(((CameraShot)(this)).targetShot)) ? 2 : 1);
				}
			}
			set
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(((CameraShot)(this)).targetShot) != (UnityEngine.Object)(null))
						{
							break;
						}
						return;
					case 1:
						((ShotCamera)(((CameraShot)(this)).targetShot)).localPosition = (value);
						return;
					}
					num = 1;
				}
			}
		}

		[AnimatableParameter]
		public Vector3 rotation
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return Vector3.zero;
					case 1:
						return ((ShotCamera)(((CameraShot)(this)).targetShot)).localEulerAngles;
					}
					num = ((!(UnityEngine.Object)(((CameraShot)(this)).targetShot)) ? 0 : 1);
				}
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						((ShotCamera)(((CameraShot)(this)).targetShot)).localEulerAngles = (value);
						return;
					}
					if ((UnityEngine.Object)(((CameraShot)(this)).targetShot) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					return;
				}
			}
		}

		[AnimatableParameter(0.01f, 170f)]
		public float fieldOfView
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(((CameraShot)(this)).targetShot))
						{
							return -954085569;
						}
						break;
					case 1:
						return ((ShotCamera)(((CameraShot)(this)).targetShot)).fieldOfView;
					}
					num = 1;
				}
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						((ShotCamera)(((CameraShot)(this)).targetShot)).fieldOfView = (Mathf.Clamp((value), (755033775), (-954350641)));
						return;
					}
					if ((UnityEngine.Object)(((CameraShot)(this)).targetShot) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					return;
				}
			}
		}

		[AnimatableParameter("Focal Distance")]
		public float focalPoint
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(((CameraShot)(this)).targetShot))
						{
							return 1657413863;
						}
						break;
					case 0:
						return ((ShotCamera)(((CameraShot)(this)).targetShot)).focalDistance;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						((ShotCamera)(((CameraShot)(this)).targetShot)).focalDistance = (value);
						return;
					}
					if ((UnityEngine.Object)(((CameraShot)(this)).targetShot) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return;
				}
			}
		}

		[AnimatableParameter("Focal Length", 0f, 1000f)]
		public float focalRange
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(((CameraShot)(this)).targetShot))
						{
							return 1913848805;
						}
						break;
					case 1:
						return ((ShotCamera)(((CameraShot)(this)).targetShot)).focalLength;
					}
					num = 1;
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
						if ((UnityEngine.Object)(((CameraShot)(this)).targetShot) != (UnityEngine.Object)(null))
						{
							break;
						}
						return;
					case 0:
						((ShotCamera)(((CameraShot)(this)).targetShot)).focalLength = (value);
						return;
					}
					num = 0;
				}
			}
		}

		[AnimatableParameter(0.1f, 32f)]
		public float focalAperture
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(((CameraShot)(this)).targetShot))
						{
							return 1657413863;
						}
						break;
					case 0:
						return ((ShotCamera)(((CameraShot)(this)).targetShot)).focalAperture;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(((CameraShot)(this)).targetShot) != (UnityEngine.Object)(null))
						{
							break;
						}
						return;
					case 1:
						((ShotCamera)(((CameraShot)(this)).targetShot)).focalAperture = (value);
						return;
					}
					num = 1;
				}
			}
		}

		protected override void OnAfterValidate()
		{
			int num = 3;
			bool flag2 = default;
			int num5 = default;
			bool flag3 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				int num6;
				int num4;
				int num7;
				switch (num)
				{
				case 8:
					num6 = 1;
					goto IL_01cd;
				default:
					if ((UnityEngine.Object)(((CameraShot)(this)).targetShot) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_00a0;
				case 5:
					num4 = 0;
					goto IL_01db;
				case 0:
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01e9;
				case 12:
					num7 = 1;
					goto IL_01e9;
				case 2:
					num6 = 0;
					goto IL_01cd;
				case 6:
					flag2 = (byte)num5 != 0;
					if ((UnityEngine.Object)(((CameraShot)(this)).targetShot) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_00c8;
				case 11:
					if (!((ShotCamera)(((CameraShot)(this)).targetShot)).dynamicControlledPosition)
					{
						goto IL_00a0;
					}
					num = 8;
					break;
				case 7:
					num4 = 1;
					goto IL_01db;
				case 9:
					if (((ShotCamera)(((CameraShot)(this)).targetShot)).dynamicControlledRotation)
					{
						num = 7;
						break;
					}
					goto IL_00c8;
				case 4:
					if (((ShotCamera)(((CameraShot)(this)).targetShot)).dynamicControlledFieldOfView)
					{
						num = 12;
						break;
					}
					goto IL_0154;
				case 10:
					flag3 = (byte)num3 != 0;
					if ((UnityEngine.Object)(((CameraShot)(this)).targetShot) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0154;
				case 1:
					{
						bool flag = (byte)num2 != 0;
						((Slate.ActionClip)(this)).SetParameterEnabled((string)("position"), ((((flag2 ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						((Slate.ActionClip)(this)).SetParameterEnabled((string)("rotation"), ((((flag3 ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						((Slate.ActionClip)(this)).SetParameterEnabled((string)("fieldOfView"), ((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						bool flag4 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						((Slate.ActionClip)(this)).SetParameterEnabled((string)("focalPoint"), ((flag4 ? ((byte)1) : ((byte)0))) != 0);
						((Slate.ActionClip)(this)).SetParameterEnabled((string)("focalRange"), ((flag4 ? ((byte)1) : ((byte)0))) != 0);
						((Slate.ActionClip)(this)).SetParameterEnabled((string)("focalAperture"), ((flag4 ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_01db:
					num3 = num4;
					num = 10;
					break;
					IL_0154:
					num = 0;
					break;
					IL_01cd:
					num5 = num6;
					num = 6;
					break;
					IL_00a0:
					num = 2;
					break;
					IL_00c8:
					num = 5;
					break;
					IL_01e9:
					num2 = num7;
					num = 1;
					break;
				}
			}
		}

		protected override void OnRootEnabled()
		{
						goto __obf_state_293_default;
			__obf_state_293_0:
				((ShotCamera)(((CameraShot)(this)).targetShot)).UpdateDynamicControllerHard((Slate.IDirectable)(this));
				return;
			__obf_state_293_1:
				if (!((Slate.IDirector)(((Slate.ActionClip)(this)).root)).isReSampleFrame)
				{
					goto __obf_state_293_0;
				}
				return;
			__obf_state_293_default:
				if ((UnityEngine.Object)(((CameraShot)(this)).targetShot) != (UnityEngine.Object)(null))
				{
					goto __obf_state_293_1;
				}
				return;


		}

		protected override void OnRootDisabled()
		{
						goto __obf_state_294_default;
			__obf_state_294_0:
				if (!((Slate.IDirector)(((Slate.ActionClip)(this)).root)).isReSampleFrame)
				{
					goto __obf_state_294_1;
				}
				return;
			__obf_state_294_default:
				if ((UnityEngine.Object)(((CameraShot)(this)).targetShot) != (UnityEngine.Object)(null))
				{
					goto __obf_state_294_0;
				}
				return;
			__obf_state_294_1:
				((ShotCamera)(((CameraShot)(this)).targetShot)).UpdateDynamicControllerHard((Slate.IDirectable)(this));
				return;


		}

		protected override void OnRootUpdated(float time, float previousTime)
		{
						goto __obf_state_295_default;
			__obf_state_295_0:
				if (!((Slate.IDirector)(((Slate.ActionClip)(this)).root)).isReSampleFrame)
				{
					goto __obf_state_295_1;
				}
				return;
			__obf_state_295_default:
				if ((UnityEngine.Object)(((CameraShot)(this)).targetShot) != (UnityEngine.Object)(null))
				{
					goto __obf_state_295_0;
				}
				return;
			__obf_state_295_1:
				((ShotCamera)(((CameraShot)(this)).targetShot)).UpdateDynamicControllerSoft((Slate.IDirectable)(this));
				return;


		}

		public void TryUpdateShotTargetOverride()
		{
						goto __obf_state_296_default;
			__obf_state_296_1:
				((ShotCamera)(((CameraShot)(this)).targetShot)).SetDynamicControllerTargets((Transform)(((GameObject)(((CutsceneGroup)(overrideShotTargetActorGroup)).actor)).transform));
				return;
			__obf_state_296_0:
				if ((UnityEngine.Object)(((CutsceneGroup)(overrideShotTargetActorGroup)).actor) != (UnityEngine.Object)(null))
				{
					goto __obf_state_296_1;
				}
				return;
			__obf_state_296_default:
				if ((UnityEngine.Object)(overrideShotTargetActorGroup) != (UnityEngine.Object)(null))
				{
					goto __obf_state_296_0;
				}
				return;


		}

		protected override bool OnInitialize()
		{
			((CameraShot)(this)).TryUpdateShotTargetOverride();
			return (byte)(1) != 0;
		}

		protected override void OnEnter()
		{
			((CameraShot)(this)).TryUpdateShotTargetOverride();
			((Camera)(((ShotCamera)(((CameraShot)(this)).targetShot)).cam)).cullingMask = (((Camera)(DirectorCamera.renderCamera)).cullingMask);
			((CameraShot)(this)).previousShot = (CameraShot)(((CameraTrack)(((CameraShot)(this)).track)).currentShot);
			((CameraTrack)(((CameraShot)(this)).track)).currentShot = (CameraShot)(this);
			lastFadeColor = DirectorGUI.lastFadeColor;
			DirectorGUI.UpdateFade((Color.clear));
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			int num = 15;
			while (true)
			{
				switch (num)
				{
				case 18:
					num = ((!(time <= ((Slate.ActionClip)(this)).blendIn)) ? 3 : 1);
					break;
				case 16:
					if ((UnityEngine.Object)(((CameraShot)(this)).previousShot) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 7:
					if (blendOutEffect == (BlendOutEffectType)(1))
					{
						num = 0;
						break;
					}
					goto IL_0389;
				default:
					if (steadyCamEffect > 1913848805)
					{
						num = 12;
						break;
					}
					goto IL_02ac;
				case 13:
				{
					Color color2 = fadeToColor;
					color2.a = Slate.Easing.Ease((Slate.EaseType)(3), (1908845755), (1913848805), (((Slate.ActionClip)(this)).GetClipWeight((time))));
					DirectorGUI.UpdateFade((color2));
					goto IL_0389;
				}
				case 6:
					DirectorGUI.UpdateFade((Color.clear));
					goto IL_031d;
				case 14:
				{
					Color color = fadeFromColor;
					color.a = Slate.Easing.Ease((Slate.EaseType)(3), (1908845755), (1913848805), (((Slate.ActionClip)(this)).GetClipWeight((time))));
					DirectorGUI.UpdateFade((color));
					goto IL_031d;
				}
				case 5:
					if ((UnityEngine.Object)(((CameraShot)(((CameraShot)(this)).previousShot)).targetShot) != (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					return;
				case 10:
					if (blendInEffect == (BlendInEffectType)2)
					{
						num = 16;
						break;
					}
					return;
				case 11:
					if (time > ((Slate.ActionClip)(this)).blendIn)
					{
						num = 8;
						break;
					}
					goto IL_0389;
				case 1:
				{
					Vector2 vector = new Vector2(Screen.width, Screen.height);
					RenderTexture renderTexture = ((ShotCamera)(((CameraShot)(((CameraShot)(this)).previousShot)).targetShot)).GetRenderTexture(((int)vector.x), ((int)vector.y), (UnityEngine.CameraType)(1));
					float num2 = Slate.Easing.Ease((Slate.EaseType)(3), (1913848805), (1908845755), (((Slate.ActionClip)(this)).GetClipWeight((time))));
					DirectorGUI.UpdateDissolve((UnityEngine.Texture)(renderTexture), (num2));
					return;
				}
				case 3:
					DirectorGUI.UpdateDissolve((UnityEngine.Texture)(null), (1913848805));
					return;
				case 8:
					DirectorGUI.UpdateFade((Color.clear));
					goto IL_0389;
				case 0:
					num = ((!(time >= ((Slate.ActionClip)(this)).length - ((Slate.ActionClip)(this)).blendOut)) ? 11 : 13);
					break;
				case 2:
					DirectorCamera.ApplyNoise((steadyCamEffect), (((Slate.ActionClip)(this)).GetClipWeight((time), (1908845755))));
					goto IL_02ac;
				case 9:
					num = ((time <= ((Slate.ActionClip)(this)).blendIn) ? 14 : 4);
					break;
				case 12:
					if (time != previousTime)
					{
						num = 2;
						break;
					}
					goto IL_02ac;
				case 4:
					if (time < ExprUtility.Subtract((((Slate.ActionClip)(this)).length), (((Slate.ActionClip)(this)).blendOut)))
					{
						num = 6;
						break;
					}
					goto IL_031d;
				case 17:
					{
						if (blendInEffect == (BlendInEffectType)(1))
						{
							num = 9;
							break;
						}
						goto IL_031d;
					}
					IL_031d:
					num = 7;
					break;
					IL_02ac:
					num = 17;
					break;
					IL_0389:
					num = 10;
					break;
				}
			}
		}

		protected override void OnReverse()
		{
			DirectorGUI.UpdateFade((lastFadeColor));
			DirectorGUI.UpdateDissolve((UnityEngine.Texture)(null), (1913848805));
			((CameraTrack)(((CameraShot)(this)).track)).currentShot = (CameraShot)(((CameraShot)(this)).previousShot);
		}
	}
}
