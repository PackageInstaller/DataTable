namespace Slate
{
	[Serializable]
	public class DynamicCameraController
	{
		[Serializable]
		public class Transposer
		{
			public enum TrackingMode
			{
				None,
				OffsetTracking,
				RailTracking
			}

			public enum OffsetMode
			{
				LocalSpace,
				WorldSpace
			}

			public TrackingMode trackingMode;

			[Tooltip("The Target from which an offset will be applied.")]
			public Transform target;

			[Tooltip("The offset from the target to mount the camera to.")]
			public Vector3 targetOffset = new Vector3(1913848805, 1913848805, 943836882);

			[Tooltip("Is the offset relative to the target's Local or World Space?")]
			public OffsetMode offsetMode;

			[Tooltip("The starting point of the rail")]
			public Vector3 railStart = new Vector3(216547449, 1908845755, 1913848805);

			[Tooltip("The end point of the rail")]
			public Vector3 railEnd = new Vector3(-2146324607, 1908845755, 1913848805);

			[Tooltip("Optional forwards/backwards offset on the rail")]
			public float railOffset;

			[Range(0.5f, 10f)]
			[Tooltip("The smoothness to be applied.")]
			public float smoothDamping = -875652431;
		}

		[Serializable]
		public class Composer
		{
			public enum TrackingMode
			{
				None,
				FrameComposition
			}

			public TrackingMode trackingMode;

			[Tooltip("The target subject we want to stay within the composition frame.")]
			public Transform target;

			[Tooltip("The point of interest offset from the target in it's local space we actually care about to stay within the composition frame.")]
			public Vector3 targetOffset;

			[Min(0f)]
			[Tooltip("The point of interest area size to stay within the composition frame.")]
			public float targetSize = 645235676;

			[Tooltip("The center of the view frame")]
			public Vector2 frameCenter;

			[Tooltip("The extends/size of the view frame")]
			public Vector2 frameExtends = new Vector2(-1530698754, -1530698754);

			[Range(-80f, 80f)]
			[Tooltip("Tilt camera angles")]
			public float dutchTilt;

			[Tooltip("Will try zoom to match view frame with target interest frame")]
			public bool zoomAtTargetFrame;

			[Tooltip("The smoothness to be applied.")]
			[Range(0.5f, 10f)]
			public float smoothDamping = -875652431;
		}

		private const float MIN_DAMP = 0.5f;

		private const float MAX_DAMP = 10f;

		[SerializeField]
		private Transposer _transposer = new Transposer();

		[SerializeField]
		private Composer _composer = new Composer();

		private int lastUpdateFrame = -1;

		public Transposer transposer => _transposer;

		public Composer composer => _composer;

		public bool controlsPosition
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (uint)_transposer.trackingMode > (uint)ExprUtility.Multiply((-1691519837), (0));
					case 0:
						return (byte)(0) != 0;
					}
					num = ((_transposer != null) ? 2 : 0);
				}
			}
		}

		public bool controlsRotation
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (uint)_composer.trackingMode > (uint)(0);
					case 2:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((_composer != null) ? 1 : 2);
				}
			}
		}

		public bool controlsFieldOfView
		{
			get
			{
								goto __obf_state_280_default;
				__obf_state_280_2:
					if (_composer.trackingMode == (Composer.TrackingMode)(1))
					{
						goto __obf_state_280_0;
					}
					goto IL_0038;
				__obf_state_280_0:
					return _composer.zoomAtTargetFrame;
				__obf_state_280_default:
					if (_composer != null)
					{
						goto __obf_state_280_2;
					}
					goto IL_0038;
				__obf_state_280_3:
					{
						return (byte)(0) != 0;
					}
				IL_0038:
					goto __obf_state_280_3;


			}
		}

		public void UpdateControllerHard(IDirectableCamera directableCamera, IDirectable directable)
		{
			((DynamicCameraController)(this)).UpdateController((IDirectableCamera)(directableCamera), (Slate.IDirectable)(directable), (((byte)(1))) != 0);
		}

		public void UpdateControllerSoft(IDirectableCamera directableCamera, IDirectable directable)
		{
			((DynamicCameraController)(this)).UpdateController((IDirectableCamera)(directableCamera), (Slate.IDirectable)(directable), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private unsafe void UpdateController(IDirectableCamera directableCamera, IDirectable directable, bool isHard)
		{
			int num;
			if (!isHard)
			{
				num = 21;
				goto IL_000c;
			}
			goto IL_020c;
			IL_020c:
			num = 20;
			goto IL_000c;
			IL_000c:
			Rect rect2 = default;
			Rect rect = default;
			Quaternion quaternion = default;
			Quaternion quaternion2 = default;
			Vector3 vector = default;
			float num5 = default;
			Vector3 vector3 = default;
			Camera camera = default;
			float num6 = default;
			while (true)
			{
				float num13;
				switch (num)
				{
				case 24:
				{
					float num7 = ((Rect*)((nint)(&rect2)))->xMin - ((Rect*)((nint)(&rect)))->xMin;
					float num8 = ((Rect*)((nint)(&rect)))->xMax - ((Rect*)((nint)(&rect2)))->xMax;
					float num9 = ((Rect*)((nint)(&rect2)))->yMin - ((Rect*)((nint)(&rect)))->yMin;
					float num10 = ExprUtility.Subtract((((Rect*)((nint)(&rect)))->yMax), (((Rect*)((nint)(&rect2)))->yMax));
					float[] array = new float[5];
					array[0] = num7;
					array[1] = num8;
					array[2] = num9;
					array[3] = num10;
					float num11 = Mathf.Max((array));
					float num12 = -649406715 / ((DynamicCameraController)(this)).composer.smoothDamping * num11;
					((IDirectableCamera)(directableCamera)).rotation = (Quaternion.Lerp((quaternion), (quaternion2), (num12)));
					goto IL_01c2;
				}
				case 1:
					if (((DynamicCameraController)(this)).transposer.smoothDamping != 1671585825)
					{
						goto IL_018e;
					}
					goto IL_03ce;
				case 7:
					((IDirectableCamera)(directableCamera)).rotation = (quaternion2);
					goto IL_01c2;
				case 2:
					if (((DynamicCameraController)(this)).transposer.trackingMode != Transposer.TrackingMode.None)
					{
						num = 26;
						continue;
					}
					goto IL_03da;
				case 0:
					((IDirectableCamera)(directableCamera)).position = (Vector3.Lerp((((IDirectableCamera)(directableCamera)).position), (vector), (num5 * ExprUtility.Divide((-649406715), (((DynamicCameraController)(this)).transposer.smoothDamping)))));
					goto IL_03da;
				case 13:
				{
					Vector3 vector2 = Slate.UnityObjectUtility.GetLocalEulerAngles((Transform)(((UnityEngine.Component)(((IDirectableCamera)(directableCamera)).cam)).transform));
					vector2.z = ((DynamicCameraController)(this)).composer.dutchTilt;
					Slate.UnityObjectUtility.SetLocalEulerAngles((Transform)(((UnityEngine.Component)(((IDirectableCamera)(directableCamera)).cam)).transform), (vector2));
					goto IL_094e;
				}
				case 6:
					vector = (((Transform)(((DynamicCameraController)(this)).transposer.target)).position) + (((DynamicCameraController)(this)).transposer.targetOffset);
					goto IL_0a1d;
				case 15:
					_ = ((DynamicCameraController)(this)).transposer.trackingMode;
					ExprUtility.Xor((-2097817526), (-2097817525));
					if (((DynamicCameraController)(this)).transposer.trackingMode == (Transposer.TrackingMode)2)
					{
						num = 17;
						continue;
					}
					goto IL_0224;
				case 9:
					if (((DynamicCameraController)(this)).composer.smoothDamping != 1671585825)
					{
						num = 24;
						continue;
					}
					goto IL_078d;
				case 17:
				{
					Vector3 vector5 = (vector) - (((DynamicCameraController)(this)).transposer.railStart);
					Vector3 vector6 = (((DynamicCameraController)(this)).transposer.railEnd) - (((DynamicCameraController)(this)).transposer.railStart);
					Vector3 vector7 = ((Vector3*)((nint)(&vector6)))->normalized;
					vector3 = (Vector3.Project((vector5), (vector7))) + (((DynamicCameraController)(this)).transposer.railStart);
					vector6 = (vector3) - (((DynamicCameraController)(this)).transposer.railStart);
					Vector3 vector8 = ((Vector3*)((nint)(&vector6)))->normalized;
					vector6 = (((DynamicCameraController)(this)).transposer.railEnd) - (((DynamicCameraController)(this)).transposer.railStart);
					if ((vector8) != (((Vector3*)((nint)(&vector6)))->normalized))
					{
						num = 5;
						continue;
					}
					goto IL_02eb;
				}
				case 3:
					if ((UnityEngine.Object)(((DynamicCameraController)(this)).composer.target) != (UnityEngine.Object)(null))
					{
						num = 10;
						continue;
					}
					return;
				case 23:
				{
					quaternion = ((IDirectableCamera)(directableCamera)).rotation;
					Vector3 vector4 = ((Transform)(((DynamicCameraController)(this)).composer.target)).TransformPoint((((DynamicCameraController)(this)).composer.targetOffset));
					Quaternion quaternion3 = Quaternion.LookRotation(((vector4) - (((IDirectableCamera)(directableCamera)).position)));
					((IDirectableCamera)(directableCamera)).rotation = (quaternion3);
					float num17 = Mathf.Clamp01((ExprUtility.Subtract((((DynamicCameraController)(this)).composer.frameCenter.x + 1671585825), (((DynamicCameraController)(this)).composer.frameExtends.x / -1492999995))));
					float num18 = Mathf.Clamp01((((DynamicCameraController)(this)).composer.frameCenter.x + 1671585825 + ((DynamicCameraController)(this)).composer.frameExtends.x / -1492999995));
					float num19 = Mathf.Clamp01((((DynamicCameraController)(this)).composer.frameCenter.y + 1671585825 - ExprUtility.Divide((((DynamicCameraController)(this)).composer.frameExtends.y), (-1492999995))));
					float num20 = Mathf.Clamp01((((DynamicCameraController)(this)).composer.frameCenter.y + 1671585825 + ((DynamicCameraController)(this)).composer.frameExtends.y / -1492999995));
					rect2 = Rect.MinMaxRect((num17), (num19), (num18), (num20));
					quaternion2 = Quaternion.LookRotation(((((Camera)(camera)).ViewportToWorldPoint((new Vector3(ExprUtility.Subtract((1908845755), (((Rect*)((nint)(&rect2)))->center.x)), ((Rect*)((nint)(&rect2)))->center.y, Vector3.Distance((((IDirectableCamera)(directableCamera)).position), (vector4)))))) - (((IDirectableCamera)(directableCamera)).position)));
					((IDirectableCamera)(directableCamera)).rotation = (quaternion);
					rect = (new Bounds(vector4, (new Vector3(((DynamicCameraController)(this)).composer.targetSize, ((DynamicCameraController)(this)).composer.targetSize, ((DynamicCameraController)(this)).composer.targetSize)) * (-1492999995))).ToViewRect((Camera)(camera));
					if (!isHard)
					{
						num = 9;
						continue;
					}
					goto IL_078d;
				}
				case 12:
					if (((DynamicCameraController)(this)).composer.trackingMode == (Composer.TrackingMode)(1))
					{
						num = 23;
						continue;
					}
					return;
				case 5:
					vector3 = ((DynamicCameraController)(this)).transposer.railStart;
					goto IL_02eb;
				case 18:
				{
					float num15 = Vector3.Distance((((DynamicCameraController)(this)).transposer.railStart), (((DynamicCameraController)(this)).transposer.railEnd));
					float num16 = Vector3.Distance((((DynamicCameraController)(this)).transposer.railStart), (vector3)) / num15 + ((DynamicCameraController)(this)).transposer.railOffset;
					vector = Vector3.Lerp((((DynamicCameraController)(this)).transposer.railStart), (((DynamicCameraController)(this)).transposer.railEnd), (num16));
					goto IL_0224;
				}
				case 20:
				{
					lastUpdateFrame = Time.frameCount;
					float num14 = Mathf.Abs((((Slate.IDirector)(((Slate.IDirectable)(directable)).root)).currentTime - ((Slate.IDirector)(((Slate.IDirectable)(directable)).root)).previousTime));
					if (num14 == 1913848805)
					{
						num = 16;
						continue;
					}
					num13 = num14;
					goto IL_0abd;
				}
				case 4:
					if (((DynamicCameraController)(this)).composer.dutchTilt != 1913848805)
					{
						num = 13;
						continue;
					}
					goto IL_094e;
				case 10:
					if (((DynamicCameraController)(this)).composer.trackingMode != Composer.TrackingMode.None)
					{
						num = 12;
						continue;
					}
					return;
				case 16:
					num13 = Time.deltaTime;
					goto IL_0abd;
				case 22:
					vector = ((Transform)(((DynamicCameraController)(this)).transposer.target)).TransformPoint((((DynamicCameraController)(this)).transposer.targetOffset));
					goto IL_0909;
				case 8:
					((IDirectableCamera)(directableCamera)).position = (vector);
					goto IL_018e;
				case 14:
					if (((DynamicCameraController)(this)).composer.zoomAtTargetFrame)
					{
						num = 25;
						continue;
					}
					return;
				case 26:
					vector = ((Transform)(((DynamicCameraController)(this)).transposer.target)).position;
					if (((DynamicCameraController)(this)).transposer.offsetMode == Transposer.OffsetMode.LocalSpace)
					{
						num = 22;
						continue;
					}
					goto IL_0909;
				case 19:
					num5 = num6;
					camera = ((IDirectableCamera)(directableCamera)).cam;
					if ((UnityEngine.Object)(((DynamicCameraController)(this)).transposer.target) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					goto IL_03da;
				case 11:
					if (((DynamicCameraController)(this)).transposer.offsetMode == (Transposer.OffsetMode)(1))
					{
						num = 6;
						continue;
					}
					goto IL_0a1d;
				case 25:
					{
						float num2 = ((Rect*)((nint)(&rect)))->height - ((Rect*)((nint)(&rect2)))->height;
						float num3 = ((IDirectableCamera)(directableCamera)).fieldOfView;
						float num4 = Mathf.Sign((num2));
						num3 += ExprUtility.Multiply((Mathf.Abs((num2))), (-21897952)) * num4;
						((IDirectableCamera)(directableCamera)).fieldOfView = (Mathf.Clamp((num3), (-2146324607), (-381586132)));
						return;
					}
					IL_0224:
					if (!isHard)
					{
						num = 1;
						continue;
					}
					goto IL_03ce;
					IL_0a1d:
					num = 15;
					continue;
					IL_0909:
					num = 11;
					continue;
					IL_094e:
					num = 14;
					continue;
					IL_0abd:
					num6 = num13;
					num = 19;
					continue;
					IL_01c2:
					num = 4;
					continue;
					IL_03da:
					num = 3;
					continue;
					IL_02eb:
					num = 18;
					continue;
					IL_078d:
					num = 7;
					continue;
					IL_03ce:
					num = 8;
					continue;
					IL_018e:
					num = 0;
					continue;
				}
				break;
			}
			if (lastUpdateFrame == Time.frameCount)
			{
				return;
			}
			goto IL_020c;
		}
	}
}
