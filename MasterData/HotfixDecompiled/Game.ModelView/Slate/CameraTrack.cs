namespace Slate
{
	[UniqueElement]
	[Attachable(new System.Type[] { typeof(DirectorGroup) })]
	[Description("The Camera Track is the track within wich you create your camera shots and moves. Once the Camera Track becomes active, the Director Camera will be enabled. You can control when the Director Camera takes effect by setting the 'Active Time Offset', while the Blend In/Out parameters control the ammount of blending there will be from the game camera to the first and the last shot of the track.\nIf you don't want a cinematic letterbox effect, you can set CineBox Fade Time to 0.\nIf you don't want to use Slate Camera features, you can simply disable or delete this track.")]
	[Icon(typeof(Camera))]
	public class CameraTrack : CutsceneTrack
	{
		private static CameraTrack activeCameraTrack;

		[SerializeField]
		[HideInInspector]
		private float _startTimeOffset;

		[SerializeField]
		[HideInInspector]
		private float _endTimeOffset;

		[HideInInspector]
		[Min(0f)]
		public float _blendIn;

		[HideInInspector]
		[Min(0f)]
		public float _blendOut;

		[HideInInspector]
		public EaseType interpolation = (EaseType)6;

		[HideInInspector]
		[Range(0f, 1f)]
		public float cineBoxFadeTime = 1671585825;

		[HideInInspector]
		public float appliedSmoothing;

		[HideInInspector]
		public Camera exitCameraOverride;

		private GameCamera entryCamera;

		public CameraShot firstShot { get; private set; }

		public CameraShot lastShot { get; private set; }

		public CameraShot currentShot { get; set; }

		public override string info => $"Game Blend In {_blendIn.ToString()} / Out {_blendOut.ToString()}";

		public override float startTime
		{
			get
			{
				return _startTimeOffset;
			}
			set
			{
				_startTimeOffset = Mathf.Clamp((value), (1913848805), (((Slate.IDirectable)(((CutsceneTrack)(this)).parent)).endTime / -1492999995));
			}
		}

		public override float endTime
		{
			get
			{
				return ((Slate.IDirectable)(((CutsceneTrack)(this)).parent)).endTime - _endTimeOffset;
			}
			set
			{
				_endTimeOffset = Mathf.Clamp((ExprUtility.Subtract((((Slate.IDirectable)(((CutsceneTrack)(this)).parent)).endTime), (value))), (1913848805), (ExprUtility.Divide((((Slate.IDirectable)(((CutsceneTrack)(this)).parent)).endTime), (-1492999995))));
			}
		}

		public override float blendIn
		{
			get
			{
								goto __obf_state_318_default;
				__obf_state_318_1:
					if ((UnityEngine.Object)(((CameraTrack)(this)).firstShot) == (UnityEngine.Object)(null))
					{
						goto IL_004b;
					}
					goto __obf_state_318_2;
				__obf_state_318_default:
					if (_blendIn != 1913848805)
					{
						goto __obf_state_318_1;
					}
					goto IL_004b;
				__obf_state_318_2:
					{
						return ExprUtility.Subtract((((Slate.ActionClip)(((CameraTrack)(this)).firstShot)).startTime), (((CutsceneTrack)(this)).startTime)) + _blendIn;
					}
				IL_004b:
					return 1913848805;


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
								goto __obf_state_319_default;
				__obf_state_319_0:
					if ((UnityEngine.Object)(((CameraTrack)(this)).lastShot) == (UnityEngine.Object)(null))
					{
						goto IL_001a;
					}
					goto __obf_state_319_1;
				__obf_state_319_default:
					if (_blendOut != 1913848805)
					{
						goto __obf_state_319_0;
					}
					goto IL_001a;
				__obf_state_319_1:
					{
						return ((CutsceneTrack)(this)).endTime - ((Slate.ActionClip)(((CameraTrack)(this)).lastShot)).endTime + _blendOut;
					}
				IL_001a:
					return 1913848805;


			}
			set
			{
				_blendOut = value;
			}
		}

		protected override void OnEnter()
		{
			ActionClip current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(activeCameraTrack) != (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
				{
					activeCameraTrack = this;
					CameraShot cameraShot = null;
					List<ActionClip>.Enumerator enumerator = ((CutsceneTrack)(this)).clips.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0099:
							num = 5;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (((Slate.ActionClip)(current)).endTime <= ((CutsceneTrack)(this)).endTime)
									{
										num = 3;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if ((UnityEngine.Object)(cameraShot) == (UnityEngine.Object)(null))
									{
										num = 1;
										continue;
									}
									goto IL_010d;
								case 1:
									if (((Slate.ActionClip)(current)).startTime >= ((CutsceneTrack)(this)).startTime)
									{
										num = 0;
										continue;
									}
									goto IL_010d;
								case 0:
									cameraShot = (CameraShot)current;
									goto IL_010d;
								case 3:
									_ = (CameraShot)current;
									break;
								case 5:
									{
										if (enumerator.MoveNext())
										{
											num = 4;
											continue;
										}
										goto end_IL_005f;
									}
									IL_010d:
									num = 2;
									continue;
								}
								goto IL_0099;
								continue;
								end_IL_005f:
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
					num = 2;
										goto __obf_state_320_1;
					__obf_state_320_3:
						if (((GameObject)(((UnityEngine.Component)(exitCameraOverride)).gameObject)).activeSelf)
						{
							goto __obf_state_320_0;
						}
						goto IL_016e;
					__obf_state_320_default:
						((CameraTrack)(this)).currentShot = (CameraShot)(cameraShot);
						if ((UnityEngine.Object)(exitCameraOverride) != (UnityEngine.Object)(null))
						{
							goto __obf_state_320_3;
						}
						goto IL_016e;
					__obf_state_320_0:
						((GameObject)(((UnityEngine.Component)(exitCameraOverride)).gameObject)).SetActive((((byte)(0))) != 0);
						goto IL_016e;
					__obf_state_320_1:
						{
							DirectorCamera.Enable();
							return;
						}
					IL_016e:
						goto __obf_state_320_1;


				}
				}
				num = 0;
			}
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			IDirectableCamera directableCamera = default;
			float num2 = default;
			IDirectableCamera directableCamera2 = default;
						goto __obf_state_321_default;
			__obf_state_321_7:
				if ((UnityEngine.Object)(entryCamera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_321_16;
				}
				goto IL_023a;
			__obf_state_321_default:
				if ((UnityEngine.Object)(activeCameraTrack) != (UnityEngine.Object)(this))
				{
					return;
				}
				goto __obf_state_321_0;
			__obf_state_321_12:
				if (time <= ExprUtility.Add((((Slate.ActionClip)(((CameraTrack)(this)).currentShot)).startTime), (((Slate.ActionClip)(((CameraTrack)(this)).currentShot)).blendIn)))
				{
					goto __obf_state_321_10;
				}
				goto IL_009f;
			__obf_state_321_2:
				DirectorGUI.UpdateLetterbox((((CutsceneTrack)(this)).GetTrackWeight((time), (cineBoxFadeTime))));
				goto IL_022f;
			__obf_state_321_0:
				if (cineBoxFadeTime > 1913848805)
				{
					goto __obf_state_321_2;
				}
				goto IL_022f;
			__obf_state_321_14:
				if ((UnityEngine.Object)(exitCameraOverride) != (UnityEngine.Object)(null))
				{
					goto __obf_state_321_5;
				}
				goto IL_005a;
			__obf_state_321_9:
				if (time <= ((CutsceneTrack)(this)).blendIn)
				{
					goto __obf_state_321_11;
				}
				goto IL_005a;
			__obf_state_321_11:
				if ((UnityEngine.Object)(entryCamera) != (UnityEngine.Object)(null))
				{
					goto __obf_state_321_8;
				}
				goto IL_005a;
			__obf_state_321_10:
				directableCamera = ((CameraShot)(((CameraShot)(((CameraTrack)(this)).currentShot)).previousShot)).targetShot;
				num2 *= ((Slate.ActionClip)(((CameraTrack)(this)).currentShot)).GetClipWeight((time + ((CutsceneTrack)(this)).startTime - ((Slate.ActionClip)(((CameraTrack)(this)).currentShot)).startTime));
				goto IL_009f;
			__obf_state_321_3:
				directableCamera2 = ((CameraShot)(((CameraTrack)(this)).currentShot)).targetShot;
				if (((CameraTrack)(this)).currentShot.blendInEffect == (CameraShot.BlendInEffectType)3)
				{
					goto __obf_state_321_6;
				}
				goto IL_009f;
			__obf_state_321_5:
				if (time > ((CutsceneTrack)(this)).blendIn)
				{
					goto __obf_state_321_7;
				}
				goto IL_023a;
			__obf_state_321_4:
				if ((UnityEngine.Object)(((CameraShot)(((CameraTrack)(this)).currentShot)).targetShot) != (UnityEngine.Object)(null))
				{
					goto __obf_state_321_3;
				}
				goto IL_009f;
			__obf_state_321_8:
				DirectorCamera.gameCamera = (GameCamera)(entryCamera);
				entryCamera = null;
				goto IL_005a;
			__obf_state_321_6:
				if ((UnityEngine.Object)(((CameraTrack)(this)).currentShot) != (UnityEngine.Object)(((CameraTrack)(this)).firstShot))
				{
					goto __obf_state_321_12;
				}
				goto IL_009f;
			__obf_state_321_15:
				num2 = ((CutsceneTrack)(this)).GetTrackWeight((time));
				directableCamera = null;
				directableCamera2 = null;
				if ((UnityEngine.Object)(((CameraTrack)(this)).currentShot) != (UnityEngine.Object)(null))
				{
					goto __obf_state_321_4;
				}
				goto IL_009f;
			__obf_state_321_16:
				entryCamera = DirectorCamera.gameCamera;
				DirectorCamera.gameCamera = (GameCamera)(Slate.UnityObjectUtility.GetAddComponent<GameCamera>((UnityEngine.Component)(exitCameraOverride)));
				goto IL_023a;
			__obf_state_321_13:
				{
					DirectorCamera.Update((IDirectableCamera)(directableCamera), (IDirectableCamera)(directableCamera2), (Slate.EaseType)((int)interpolation), (num2), (appliedSmoothing));
					return;
				}
			IL_023a:
				goto __obf_state_321_9;
			IL_022f:
				goto __obf_state_321_14;
			IL_009f:
				goto __obf_state_321_13;
			IL_005a:
				goto __obf_state_321_15;


		}

		protected override void OnExit()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					activeCameraTrack = null;
					DirectorCamera.Disable();
					return;
				}
				if ((UnityEngine.Object)(activeCameraTrack) == (UnityEngine.Object)(this))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		protected override void OnReverseEnter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(activeCameraTrack) == (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					activeCameraTrack = this;
					DirectorCamera.Enable();
					return;
				}
				num = 0;
			}
		}

		protected override void OnReverse()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(activeCameraTrack) == (UnityEngine.Object)(this))
					{
						break;
					}
					return;
				case 0:
					activeCameraTrack = null;
					DirectorCamera.Disable();
					return;
				}
				num = 0;
			}
		}
	}
}
