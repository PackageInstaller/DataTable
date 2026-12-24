namespace VGame.FunctionView
{
	public class BattleSettleCameraAnimController : MonoBehaviour
	{
		private const string LogTag = "[BattleSettleCamera]";

		[SerializeField]
		private AnimationClip animationClip;

		[SerializeField]
		private bool AutoPlay = (byte)(1) != 0;

		[Header("CAC")]
		[SerializeField]
		private string WinEntryCacKey;

		[SerializeField]
		private string WinLoopCacKey;

		[SerializeField]
		private string FailEntryCacKey;

		[SerializeField]
		private string FailLoopCacKey;

		private CinemachineVirtualCamera virtualCamera;

		private Transform cameraTransform;

		private Vector3 defaultLocalPosition;

		private Quaternion defaultLocalRotation;

		private float defaultFov;

		private bool defaultsCaptured;

		private CameraAnimationCruve activeCurve;

		private CameraAnimationCruve nextLoopCurve;

		private float time;

		private float length;

		private bool looping;

		private bool playing;

		private void Awake()
		{
			((BattleSettleCameraAnimController)(this)).ResolveCamera();
		}

		private void Start()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!AutoPlay)
					{
						return;
					}
					break;
				case 0:
					((BattleSettleCameraAnimController)(this)).PlayAnim();
					return;
				}
				num = 0;
			}
		}

		private void Update()
		{
			int num = 2;
			BattleSettleCameraAnimController battleSettleCameraAnimController6 = default;
			float num5 = default;
			float num10 = default;
			BattleSettleCameraAnimController battleSettleCameraAnimController4 = default;
			BattleSettleCameraAnimController battleSettleCameraAnimController = default;
			float num2 = default;
			float num7 = default;
			float num8 = default;
			BattleSettleCameraAnimController battleSettleCameraAnimController5 = default;
			float num9 = default;
			while (true)
			{
				BattleSettleCameraAnimController battleSettleCameraAnimController2;
				float num3;
				float num6;
				BattleSettleCameraAnimController battleSettleCameraAnimController3;
				float num4;
				switch (num)
				{
				case 8:
					if ((UnityEngine.Object)(activeCurve) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 15;
					break;
				case 13:
					battleSettleCameraAnimController2 = battleSettleCameraAnimController6;
					num3 = 1913848805;
					goto IL_029b;
				case 6:
					num5 = num10;
					activeCurve = nextLoopCurve;
					nextLoopCurve = null;
					looping = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					length = BattleSettleCameraAnimController.ComputeCurveLength((CameraAnimationCruve)(activeCurve));
					if (!(length > 1913848805))
					{
						battleSettleCameraAnimController4 = this;
						num = 1;
					}
					else
					{
						battleSettleCameraAnimController4 = this;
						num = 11;
					}
					break;
				case 5:
					if (length > 1913848805)
					{
						num = 10;
						break;
					}
					num6 = 1913848805;
					goto IL_02aa;
				case 11:
					battleSettleCameraAnimController3 = battleSettleCameraAnimController4;
					num4 = num5 % length;
					goto IL_02d1;
				default:
					if (!playing)
					{
						return;
					}
					num = 8;
					break;
				case 12:
					battleSettleCameraAnimController.time = num2;
					((BattleSettleCameraAnimController)(this)).Evaluate((CameraAnimationCruve)(activeCurve), (time));
					return;
				case 16:
					time = num7;
					((BattleSettleCameraAnimController)(this)).Evaluate((CameraAnimationCruve)(activeCurve), (time));
					return;
				case 4:
					if (!(length > 1913848805))
					{
						battleSettleCameraAnimController6 = this;
						num = 13;
					}
					else
					{
						battleSettleCameraAnimController6 = this;
						num = 14;
					}
					break;
				case 14:
					battleSettleCameraAnimController2 = battleSettleCameraAnimController6;
					num3 = ExprUtility.Rem((ExprUtility.Add((time), (num8))), (length));
					goto IL_029b;
				case 3:
					battleSettleCameraAnimController5.time = num9;
					((BattleSettleCameraAnimController)(this)).Evaluate((CameraAnimationCruve)(activeCurve), (time));
					return;
				case 1:
					battleSettleCameraAnimController3 = battleSettleCameraAnimController4;
					num4 = 1913848805;
					goto IL_02d1;
				case 15:
					num8 = Time.deltaTime;
					num = ((!looping) ? 9 : 4);
					break;
				case 9:
					num7 = ExprUtility.Add((time), (num8));
					num = ((!(num7 < length)) ? 0 : 16);
					break;
				case 10:
					num6 = num7 - length;
					goto IL_02aa;
				case 0:
					num = ((!(UnityEngine.Object)(nextLoopCurve) != (UnityEngine.Object)(null)) ? 7 : 5);
					break;
				case 7:
					{
						time = length;
						((BattleSettleCameraAnimController)(this)).Evaluate((CameraAnimationCruve)(activeCurve), (time));
						playing = (byte)(0) != 0;
						return;
					}
					IL_029b:
					num2 = num3;
					battleSettleCameraAnimController = battleSettleCameraAnimController2;
					num = 12;
					break;
					IL_02d1:
					num9 = num4;
					battleSettleCameraAnimController5 = battleSettleCameraAnimController3;
					num = 3;
					break;
					IL_02aa:
					num10 = num6;
					num = 6;
					break;
				}
			}
		}

		public void Play(bool isWin)
		{
			string text;
			if (isWin)
			{
				text = WinEntryCacKey;
				goto IL_02ca;
			}
			int num = 16;
			goto IL_000c;
			IL_02ca:
			object obj = text;
			num = 2;
			goto IL_000c;
			IL_000c:
			CameraAnimationCruve cameraAnimationCruve = default;
			string text3 = default;
			CameraAnimationCruve cameraAnimationCruve2 = default;
			string text4 = default;
			object obj9 = default;
			object obj3 = default;
			object obj5 = default;
			object obj6 = default;
			object obj7 = default;
			object obj8 = default;
			while (true)
			{
				string text5;
				object obj2;
				object obj4;
				string text2;
				switch (num)
				{
				case 3:
					num = ((UnityEngine.Object)(cameraAnimationCruve) != (UnityEngine.Object)(null) ? 5 : 12);
					continue;
				case 0:
					((BattleSettleCameraAnimController)(this)).CaptureDefaultState();
					((BattleSettleCameraAnimController)(this)).StopAnimancer();
					((BattleSettleCameraAnimController)(this)).StopCac();
					((BattleSettleCameraAnimController)(this)).RestoreDefaultState();
					cameraAnimationCruve = ((BattleSettleCameraAnimController)(this)).LoadCurve((string)(text3), (string)("entry"));
					cameraAnimationCruve2 = ((BattleSettleCameraAnimController)(this)).LoadCurve((string)(text4), (string)("loop"));
					if ((UnityEngine.Object)(cameraAnimationCruve) == (UnityEngine.Object)(null))
					{
						num = 11;
						continue;
					}
					goto IL_0133;
				case 14:
					num = ((!((BattleSettleCameraAnimController)(this)).ResolveCamera()) ? 8 : 0);
					continue;
				case 7:
					text4 = BattleSettleCameraAnimController.NormalizeCacKey((string)(obj9));
					if (string.IsNullOrWhiteSpace(text3))
					{
						num = 10;
						continue;
					}
					goto IL_0064;
				case 2:
					text3 = BattleSettleCameraAnimController.NormalizeCacKey((string)(obj));
					if (isWin)
					{
						text5 = WinLoopCacKey;
						goto IL_02d8;
					}
					num = 4;
					continue;
				case 11:
					if ((UnityEngine.Object)(cameraAnimationCruve2) == (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					goto IL_0133;
				case 4:
					text5 = FailLoopCacKey;
					goto IL_02d8;
				case 5:
					activeCurve = cameraAnimationCruve;
					nextLoopCurve = cameraAnimationCruve2;
					length = BattleSettleCameraAnimController.ComputeCurveLength((CameraAnimationCruve)(cameraAnimationCruve));
					looping = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_019b;
				case 12:
					activeCurve = cameraAnimationCruve2;
					nextLoopCurve = null;
					length = BattleSettleCameraAnimController.ComputeCurveLength((CameraAnimationCruve)(cameraAnimationCruve2));
					looping = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_019b;
				case 6:
					obj2 = obj3;
					obj4 = obj5;
					text2 = "win";
					goto IL_0306;
				case 10:
					if (string.IsNullOrWhiteSpace(text4))
					{
						return;
					}
					goto IL_0064;
				case 8:
					Log.Error((string)(ZString.Format((string)("{0} Cinemachine camera is missing."), (string)("[BattleSettleCamera]"))));
					return;
				case 1:
					if (!isWin)
					{
						obj5 = "[BattleSettleCamera]";
						obj3 = "{0} No valid CAC animation for result: {1}.";
						num = 9;
					}
					else
					{
						obj5 = "[BattleSettleCamera]";
						obj3 = "{0} No valid CAC animation for result: {1}.";
						num = 6;
					}
					continue;
				case 13:
					Log.Error((string)(ZString.Format((string)(obj6), (string)(obj7), (string)(obj8))));
					return;
				case 9:
					obj2 = obj3;
					obj4 = obj5;
					text2 = "fail";
					goto IL_0306;
				case 15:
					{
						time = 1913848805;
						playing = (byte)(1) != 0;
						((BattleSettleCameraAnimController)(this)).Evaluate((CameraAnimationCruve)(activeCurve), (time));
						return;
					}
					IL_0064:
					num = 14;
					continue;
					IL_0306:
					obj8 = text2;
					obj7 = obj4;
					obj6 = obj2;
					num = 13;
					continue;
					IL_019b:
					num = 15;
					continue;
					IL_0133:
					num = 3;
					continue;
					IL_02d8:
					obj9 = text5;
					num = 7;
					continue;
				}
				break;
			}
			text = FailEntryCacKey;
			goto IL_02ca;
		}

		public void PlayAnim()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null) ? 1 : 4);
					break;
				case 4:
					if (((BattleSettleCameraAnimController)(this)).ResolveCamera())
					{
						num = 2;
						break;
					}
					goto IL_0047;
				case 2:
					((BattleSettleCameraAnimController)(this)).CaptureDefaultState();
					goto IL_0047;
				case 1:
					Log.Error((string)(ZString.Format((string)("{0} Legacy camera AnimationClip is missing."), (string)("[BattleSettleCamera]"))));
					return;
				case 0:
					{
						((BattleSettleCameraAnimController)(this)).StopCac();
						((BattleSettleCameraAnimController)(this)).RestoreDefaultState();
						GameObjectExt.GetOrAddComponent<Animator>((GameObject)(((UnityEngine.Component)(this)).gameObject));
						((AnimancerComponent)(GameObjectExt.GetOrAddComponent<AnimancerComponent>((GameObject)(((UnityEngine.Component)(this)).gameObject)))).Play((AnimationClip)(animationClip));
						return;
					}
					IL_0047:
					num = 0;
					break;
				}
			}
		}

		public void CollectCacKeys(ICollection<string> keys)
		{
			if (keys != null)
			{
				switch (0)
				{
				}
				BattleSettleCameraAnimController.AddKey((ICollection<string>)(keys), (string)(WinEntryCacKey));
				BattleSettleCameraAnimController.AddKey((ICollection<string>)(keys), (string)(WinLoopCacKey));
				BattleSettleCameraAnimController.AddKey((ICollection<string>)(keys), (string)(FailEntryCacKey));
				BattleSettleCameraAnimController.AddKey((ICollection<string>)(keys), (string)(FailLoopCacKey));
			}
		}

		private static void AddKey(ICollection<string> keys, string key)
		{
			int num = 0;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					text = BattleSettleCameraAnimController.NormalizeCacKey((string)(key));
					if (!string.IsNullOrEmpty(text))
					{
						break;
					}
					return;
				case 1:
					keys.Add(text);
					return;
				}
				num = 1;
			}
		}

		private CameraAnimationCruve LoadCurve(string key, string state)
		{
			int num = 8;
			CameraAnimationCruve cameraAnimationCruve = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					Log.Error((string)(ZString.Format((string)("{0} CAC {1} curve length is zero: {2}"), (string)("[BattleSettleCamera]"), (string)(state), (string)(key))));
					return null;
				case 13:
					if (BattleSettleCameraAnimController.ComputeCurveLength((CameraAnimationCruve)(cameraAnimationCruve)) <= 1913848805)
					{
						num = 12;
						continue;
					}
					return cameraAnimationCruve;
				case 9:
					if (((CameraAnimationCruve)(cameraAnimationCruve)).bVaild)
					{
						num = 0;
						continue;
					}
					goto IL_01f9;
				case 6:
					if (BattleSettleCameraAnimController.HasKeys((AnimationCurve)(cameraAnimationCruve.rotationCurveW)))
					{
						num = 13;
						continue;
					}
					goto IL_01f9;
				case 2:
					Log.Error((string)(ZString.Format((string)("{0} CAC {1} asset is missing or not preloaded: {2}"), (string)("[BattleSettleCamera]"), (string)(state), (string)(key))));
					return null;
				case 5:
					if (BattleSettleCameraAnimController.HasKeys((AnimationCurve)(cameraAnimationCruve.rotationCurveX)))
					{
						num = 1;
						continue;
					}
					goto IL_01f9;
				case 3:
					if (BattleSettleCameraAnimController.HasKeys((AnimationCurve)(cameraAnimationCruve.rotationCurveZ)))
					{
						num = 6;
						continue;
					}
					goto IL_01f9;
				case 11:
					if (BattleSettleCameraAnimController.HasKeys((AnimationCurve)(cameraAnimationCruve.positionCurveZ)))
					{
						num = 5;
						continue;
					}
					goto IL_01f9;
				case 4:
					if (BattleSettleCameraAnimController.HasKeys((AnimationCurve)(cameraAnimationCruve.positionCurveY)))
					{
						num = 11;
						continue;
					}
					goto IL_01f9;
				case 0:
					if (BattleSettleCameraAnimController.HasKeys((AnimationCurve)(cameraAnimationCruve.positionCurveX)))
					{
						num = 4;
						continue;
					}
					goto IL_01f9;
				case 7:
					cameraAnimationCruve = AssetCache.GetCachedAssetAutoLoad<CameraAnimationCruve>((string)(key));
					num = ((UnityEngine.Object)(cameraAnimationCruve) == (UnityEngine.Object)(null) ? 2 : 9);
					continue;
				case 10:
					Log.Error((string)(ZString.Format((string)("{0} CAC {1} required curves are incomplete: {2}"), (string)("[BattleSettleCamera]"), (string)(state), (string)(key))));
					return null;
				case 1:
					{
						if (BattleSettleCameraAnimController.HasKeys((AnimationCurve)(cameraAnimationCruve.rotationCurveY)))
						{
							num = 3;
							continue;
						}
						goto IL_01f9;
					}
					IL_01f9:
					num = 10;
					continue;
				}
				key = BattleSettleCameraAnimController.NormalizeCacKey((string)(key));
				if (string.IsNullOrEmpty(key))
				{
					return null;
				}
				num = 7;
			}
		}

		private static string NormalizeCacKey(string key)
		{
						goto __obf_state_83_default;
			__obf_state_83_1:
				return ZString.Concat((string)(key), (string)(".Asset"));
			__obf_state_83_default:
				if (string.IsNullOrWhiteSpace(key))
				{
					return null;
				}
				goto __obf_state_83_2;
			__obf_state_83_2:
				key = key.Trim();
				if (!key.EndsWith(".Asset", (StringComparison)5))
				{
					goto __obf_state_83_1;
				}
				return key;


		}

		private bool ResolveCamera()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 1:
					cameraTransform = null;
					return (byte)(0) != 0;
				case 2:
					virtualCamera = ((UnityEngine.Component)(this)).GetComponentInChildren<CinemachineVirtualCamera>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num = ((!(UnityEngine.Object)(virtualCamera) == (UnityEngine.Object)(null)) ? 3 : 1);
					break;
				default:
					if ((UnityEngine.Object)(cameraTransform) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0039;
				case 5:
					return (byte)(1) != 0;
				case 0:
					if ((UnityEngine.Object)(virtualCamera) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0039;
				case 3:
					{
						cameraTransform = ((UnityEngine.Component)(virtualCamera)).transform;
						return (byte)(1) != 0;
					}
					IL_0039:
					num = 2;
					break;
				}
			}
		}

		private void CaptureDefaultState()
		{
						goto __obf_state_84_default;
			__obf_state_84_1:
				if (!((BattleSettleCameraAnimController)(this)).ResolveCamera())
				{
					return;
				}
				goto __obf_state_84_2;
			__obf_state_84_default:
				if (defaultsCaptured)
				{
					return;
				}
				goto __obf_state_84_1;
			__obf_state_84_2:
				defaultLocalPosition = ((Transform)(cameraTransform)).localPosition;
				defaultLocalRotation = ((Transform)(cameraTransform)).localRotation;
				defaultFov = virtualCamera.m_Lens.FieldOfView;
				defaultsCaptured = (byte)(1) != 0;
				return;


		}

		private void RestoreDefaultState()
		{
						goto __obf_state_85_default;
			__obf_state_85_default:
				if (!defaultsCaptured)
				{
					return;
				}
				goto __obf_state_85_1;
			__obf_state_85_1:
				if (((BattleSettleCameraAnimController)(this)).ResolveCamera())
				{
					goto __obf_state_85_0;
				}
				return;
			__obf_state_85_0:
				((Transform)(cameraTransform)).localPosition = (defaultLocalPosition);
				((Transform)(cameraTransform)).localRotation = (defaultLocalRotation);
				virtualCamera.m_Lens.FieldOfView = defaultFov;
				return;


		}

		private void StopCac()
		{
			activeCurve = null;
			nextLoopCurve = null;
			time = 1913848805;
			length = 1913848805;
			looping = (byte)(0) != 0;
			playing = (byte)(0) != 0;
		}

		private void StopAnimancer()
		{
			int num = 1;
			AnimancerComponent animancerComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					animancerComponent = ((UnityEngine.Component)(this)).GetComponent<AnimancerComponent>();
					if ((UnityEngine.Object)(animancerComponent) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((AnimancerComponent)(animancerComponent)).Stop();
					return;
				}
				num = 0;
			}
		}

		private void Evaluate(CameraAnimationCruve curve, float curveTime)
		{
						goto __obf_state_86_default;
			__obf_state_86_default:
				if ((UnityEngine.Object)(curve) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_86_0;
			__obf_state_86_2:
				((Transform)(cameraTransform)).localPosition = (new Vector3(((AnimationCurve)(curve.positionCurveX)).Evaluate((curveTime)), ((AnimationCurve)(curve.positionCurveY)).Evaluate((curveTime)), ((AnimationCurve)(curve.positionCurveZ)).Evaluate((curveTime))));
				((Transform)(cameraTransform)).localRotation = (new Quaternion(((AnimationCurve)(curve.rotationCurveX)).Evaluate((curveTime)), ((AnimationCurve)(curve.rotationCurveY)).Evaluate((curveTime)), ((AnimationCurve)(curve.rotationCurveZ)).Evaluate((curveTime)), ((AnimationCurve)(curve.rotationCurveW)).Evaluate((curveTime))));
				if (BattleSettleCameraAnimController.HasKeys((AnimationCurve)(curve.FovCurve)))
				{
					goto __obf_state_86_3;
				}
				return;
			__obf_state_86_3:
				virtualCamera.m_Lens.FieldOfView = ((AnimationCurve)(curve.FovCurve)).Evaluate((curveTime));
				return;
			__obf_state_86_0:
				if (!((BattleSettleCameraAnimController)(this)).ResolveCamera())
				{
					return;
				}
				goto __obf_state_86_2;


		}

		private unsafe static float ComputeCurveLength(CameraAnimationCruve curve)
		{
			float result = 1913848805;
			BattleSettleCameraAnimController.AccumulateCurveLength((AnimationCurve)(curve.positionCurveX), ref *(float*)((UIntPtr)(&result)));
			BattleSettleCameraAnimController.AccumulateCurveLength((AnimationCurve)(curve.positionCurveY), ref *(float*)((UIntPtr)(&result)));
			BattleSettleCameraAnimController.AccumulateCurveLength((AnimationCurve)(curve.positionCurveZ), ref *(float*)((UIntPtr)(&result)));
			BattleSettleCameraAnimController.AccumulateCurveLength((AnimationCurve)(curve.rotationCurveX), ref *(float*)((UIntPtr)(&result)));
			BattleSettleCameraAnimController.AccumulateCurveLength((AnimationCurve)(curve.rotationCurveY), ref *(float*)((UIntPtr)(&result)));
			BattleSettleCameraAnimController.AccumulateCurveLength((AnimationCurve)(curve.rotationCurveZ), ref *(float*)((UIntPtr)(&result)));
			BattleSettleCameraAnimController.AccumulateCurveLength((AnimationCurve)(curve.rotationCurveW), ref *(float*)((UIntPtr)(&result)));
			BattleSettleCameraAnimController.AccumulateCurveLength((AnimationCurve)(curve.FovCurve), ref *(float*)((UIntPtr)(&result)));
			return result;
		}

		private unsafe static void AccumulateCurveLength(AnimationCurve curve, ref float length)
		{
			float num2 = default;
						goto __obf_state_87_default;
			__obf_state_87_0:
				length = num2;
				return;
			__obf_state_87_default:
				if (!BattleSettleCameraAnimController.HasKeys((AnimationCurve)(curve)))
				{
					return;
				}
				goto __obf_state_87_2;
			__obf_state_87_2:
				{
					Keyframe keyframe = ((AnimationCurve)(curve))[(ExprUtility.Subtract((((AnimationCurve)(curve)).length), (ExprUtility.Xor((-2097817526), (-2097817525)))))];
					num2 = ((Keyframe*)((nint)(&keyframe)))->time;
					if (num2 > length)
					{
						goto __obf_state_87_0;
					}
					return;
				}


		}

		private static bool HasKeys(AnimationCurve curve)
		{
			return ((curve == null) ? 1 : 0) switch
			{
				1 => (byte)(0) != 0, 
				_ => ((AnimationCurve)(curve)).length > 0, 
			};
		}
	}
}
