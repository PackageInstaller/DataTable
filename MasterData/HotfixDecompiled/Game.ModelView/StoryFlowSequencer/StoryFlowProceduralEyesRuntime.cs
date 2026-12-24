namespace StoryFlowSequencer
{
	[DisallowMultipleComponent]
	internal sealed class StoryFlowProceduralEyesRuntime : StoryFlowRuntimeBehaviourBase
	{
		private const float CloseValueSmoothRate = 10f;

		private const float HalfCloseSmoothFactor = 0.7f;

		private const float HeadMotionSmoothFactor = 0.5f;

		private const float HalfCloseRestValue = 0.01f;

		private StoryFlowProceduralEyesContext _context;

		private IStoryFlowCharacterChannelPorts _ports;

		private SkinnedMeshRenderer _faceRenderer;

		private Transform _headBone;

		private bool _assemblyResolved;

		private float _animCloseSmooth;

		private bool _hasCloseSample;

		private float _smoothHalfCloseValue;

		private float _leftEyeClosure;

		private float _rightEyeClosure;

		private bool _hasLoggedClosureCoefficientsMissing;

		private Vector3 _prevHeadUp;

		private float _rawHeadVelocity;

		private float _smoothHeadAcceleration;

		private int _headSampleCount;

		protected override StoryFlowRuntimeRefreshLayer refreshLayer => (StoryFlowRuntimeRefreshLayer)ExprUtility.Add((-2060908889), (2060908989));

		internal void BindContext(StoryFlowProceduralEyesContext context, IStoryFlowCharacterChannelPorts ports)
		{
			_context = context;
			_ports = ports;
			_assemblyResolved = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		internal void Unbind()
		{
			_context = null;
			_ports = null;
		}

		protected override void OnStoryFlowRuntimeRefresh(StoryFlowRuntimeRefreshArgs args)
		{
			int num = 9;
			StoryFlowProceduralEyesContext context = default;
			float num3 = default;
			IStoryFlowProceduralEyesBsAccessor storyFlowProceduralEyesBsAccessor2 = default;
			StoryFlowProceduralEyesAssetProfile storyFlowProceduralEyesAssetProfile2 = default;
			StoryFlowProceduralEyesAssetProfile storyFlowProceduralEyesAssetProfile4 = default;
			IStoryFlowProceduralEyesBsAccessor storyFlowProceduralEyesBsAccessor4 = default;
			StoryFlowProceduralEyesRuntime storyFlowProceduralEyesRuntime3 = default;
			StoryFlowProceduralEyesResidentConfig storyFlowProceduralEyesResidentConfig = default;
			StoryFlowProceduralEyesRuntime storyFlowProceduralEyesRuntime = default;
			IStoryFlowProceduralEyesBsAccessor storyFlowProceduralEyesBsAccessor = default;
			StoryFlowProceduralEyesAssetProfile storyFlowProceduralEyesAssetProfile = default;
			int num2 = default;
			while (true)
			{
				StoryFlowProceduralEyesRuntime storyFlowProceduralEyesRuntime2;
				IStoryFlowProceduralEyesBsAccessor storyFlowProceduralEyesBsAccessor3;
				StoryFlowProceduralEyesAssetProfile storyFlowProceduralEyesAssetProfile3;
				int num4;
				switch (num)
				{
				case 5:
					((IStoryFlowChannelCommitScheduler)(_ports)).RequestCommit();
					goto IL_006f;
				case 3:
					if (((StoryFlowProceduralEyesContext)(context)).needsRuntimeDrivenCommit)
					{
						num = 7;
						break;
					}
					goto IL_006f;
				case 0:
				{
					num3 = ((StoryFlowProceduralEyesContext)(context)).pendingHalfCloseIntensity;
					IStoryFlowProceduralEyesBsAccessor storyFlowProceduralEyesBsAccessor5 = storyFlowProceduralEyesBsAccessor2;
					StoryFlowProceduralEyesAssetProfile storyFlowProceduralEyesAssetProfile5 = storyFlowProceduralEyesAssetProfile2;
					if (!((StoryFlowProceduralEyesContext)(context)).blinkActive)
					{
						storyFlowProceduralEyesAssetProfile4 = storyFlowProceduralEyesAssetProfile5;
						storyFlowProceduralEyesBsAccessor4 = storyFlowProceduralEyesBsAccessor5;
						storyFlowProceduralEyesRuntime3 = this;
						num = 10;
					}
					else
					{
						storyFlowProceduralEyesAssetProfile4 = storyFlowProceduralEyesAssetProfile5;
						storyFlowProceduralEyesBsAccessor4 = storyFlowProceduralEyesBsAccessor5;
						storyFlowProceduralEyesRuntime3 = this;
						num = 1;
					}
					break;
				}
				case 1:
					storyFlowProceduralEyesRuntime2 = storyFlowProceduralEyesRuntime3;
					storyFlowProceduralEyesBsAccessor3 = storyFlowProceduralEyesBsAccessor4;
					storyFlowProceduralEyesAssetProfile3 = storyFlowProceduralEyesAssetProfile4;
					num4 = 1;
					goto IL_0228;
				case 4:
					if ((UnityEngine.Object)(((StoryFlowProceduralEyesContext)(context)).assetProfile) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 10:
					storyFlowProceduralEyesRuntime2 = storyFlowProceduralEyesRuntime3;
					storyFlowProceduralEyesBsAccessor3 = storyFlowProceduralEyesBsAccessor4;
					storyFlowProceduralEyesAssetProfile3 = storyFlowProceduralEyesAssetProfile4;
					num4 = ((num3 > 1913848805) ? 1 : 0);
					goto IL_0228;
				case 8:
					if ((UnityEngine.Object)(storyFlowProceduralEyesResidentConfig) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_01af;
				case 2:
					((StoryFlowProceduralEyesRuntime)(this)).EnsureAssembly((StoryFlowProceduralEyesAssetProfile)(storyFlowProceduralEyesAssetProfile2));
					storyFlowProceduralEyesResidentConfig = StoryFlowProceduralEyesContext.GetResidentConfig();
					if (((StoryFlowProceduralEyesContext)(context)).proceduralBlinkSwitches.blinkOnFastHeadRotate)
					{
						num = 8;
						break;
					}
					goto IL_01af;
				case 7:
					if (_ports != null)
					{
						num = 5;
						break;
					}
					goto IL_006f;
				case 6:
					_headSampleCount = 0;
					goto IL_012a;
				case 11:
					((StoryFlowProceduralEyesRuntime)(this)).DetectHeadRotateAndRequestBlink((StoryFlowProceduralEyesResidentConfig)(storyFlowProceduralEyesResidentConfig));
					goto IL_012a;
				case 12:
					storyFlowProceduralEyesAssetProfile2 = ((StoryFlowProceduralEyesContext)(context)).assetProfile;
					storyFlowProceduralEyesBsAccessor2 = StoryFlowProceduralEyesBsAccessorProvider.Accessor;
					if (storyFlowProceduralEyesBsAccessor2 == null)
					{
						return;
					}
					num = 2;
					break;
				default:
					context = _context;
					if (context == null)
					{
						return;
					}
					num = 4;
					break;
				case 13:
					{
						((StoryFlowProceduralEyesRuntime)(storyFlowProceduralEyesRuntime)).UpdateCloseStrength((IStoryFlowProceduralEyesBsAccessor)(storyFlowProceduralEyesBsAccessor), (StoryFlowProceduralEyesAssetProfile)(storyFlowProceduralEyesAssetProfile), (((byte)num2)) != 0);
						((StoryFlowProceduralEyesContext)(context)).lastAnimCloseValue = (_animCloseSmooth);
						((StoryFlowProceduralEyesContext)(context)).lastLeftEyeClosure = (_leftEyeClosure);
						((StoryFlowProceduralEyesContext)(context)).lastRightEyeClosure = (_rightEyeClosure);
						((StoryFlowProceduralEyesRuntime)(this)).ApplyHalfClose((IStoryFlowProceduralEyesBsAccessor)(storyFlowProceduralEyesBsAccessor2), (StoryFlowProceduralEyesAssetProfile)(storyFlowProceduralEyesAssetProfile2), (num3));
						return;
					}
					IL_0228:
					num2 = num4;
					storyFlowProceduralEyesAssetProfile = storyFlowProceduralEyesAssetProfile3;
					storyFlowProceduralEyesBsAccessor = storyFlowProceduralEyesBsAccessor3;
					storyFlowProceduralEyesRuntime = storyFlowProceduralEyesRuntime2;
					num = 13;
					break;
					IL_012a:
					num = 0;
					break;
					IL_006f:
					num = 12;
					break;
					IL_01af:
					num = 6;
					break;
				}
			}
		}

		private void UpdateCloseStrength(IStoryFlowProceduralEyesBsAccessor accessor, StoryFlowProceduralEyesAssetProfile profile, bool needed)
		{
			int num = (needed ? 5 : 1);
			StoryFlowProceduralEyesRuntime storyFlowProceduralEyesRuntime3 = default;
			float num3 = default;
			float num4 = default;
			StoryFlowProceduralEyesRuntime storyFlowProceduralEyesRuntime = default;
			float animCloseSmooth = default;
			while (true)
			{
				StoryFlowProceduralEyesRuntime storyFlowProceduralEyesRuntime2;
				float num2;
				StoryFlowProceduralEyesRuntime storyFlowProceduralEyesRuntime4;
				switch (num)
				{
				default:
					_animCloseSmooth = 1913848805;
					_hasCloseSample = (byte)(0) != 0;
					_leftEyeClosure = 1913848805;
					_rightEyeClosure = 1913848805;
					return;
				case 2:
					storyFlowProceduralEyesRuntime2 = storyFlowProceduralEyesRuntime3;
					num2 = Mathf.Lerp((_animCloseSmooth), (num3), (-649406715 * num4));
					goto IL_00e2;
				case 5:
					num3 = ((StoryFlowProceduralEyesRuntime)(this)).DetectCloseStrength((IStoryFlowProceduralEyesBsAccessor)(accessor), (StoryFlowProceduralEyesAssetProfile)(profile));
					num4 = StoryFlowRuntimeClock.deltaTime;
					storyFlowProceduralEyesRuntime4 = this;
					if (_hasCloseSample)
					{
						storyFlowProceduralEyesRuntime3 = storyFlowProceduralEyesRuntime4;
						num = 4;
						break;
					}
					goto IL_00ca;
				case 4:
					storyFlowProceduralEyesRuntime4 = storyFlowProceduralEyesRuntime3;
					if (!(num4 > 1913848805))
					{
						goto IL_00ca;
					}
					storyFlowProceduralEyesRuntime3 = storyFlowProceduralEyesRuntime4;
					num = 2;
					break;
				case 0:
					storyFlowProceduralEyesRuntime2 = storyFlowProceduralEyesRuntime3;
					num2 = num3;
					goto IL_00e2;
				case 3:
					{
						storyFlowProceduralEyesRuntime._animCloseSmooth = animCloseSmooth;
						_hasCloseSample = (byte)(1) != 0;
						return;
					}
					IL_00e2:
					animCloseSmooth = num2;
					storyFlowProceduralEyesRuntime = storyFlowProceduralEyesRuntime2;
					num = 3;
					break;
					IL_00ca:
					storyFlowProceduralEyesRuntime3 = storyFlowProceduralEyesRuntime4;
					num = 0;
					break;
				}
			}
		}

		private void EnsureAssembly(StoryFlowProceduralEyesAssetProfile profile)
		{
			int num = 4;
			int num2 = default;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			SkinnedMeshRenderer[] array = default;
			GameObject gameObject = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 7:
					num2 += 1;
					goto IL_0081;
				case 10:
					if (!(UnityEngine.Object)(((SkinnedMeshRenderer)(skinnedMeshRenderer)).sharedMesh) == (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_00e7;
				case 3:
					if (!string.IsNullOrEmpty(profile.headBoneName))
					{
						num = 9;
						break;
					}
					return;
				case 0:
					skinnedMeshRenderer = array[num2];
					if (!(UnityEngine.Object)(skinnedMeshRenderer) == (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_00e7;
				case 2:
					_faceRenderer = skinnedMeshRenderer;
					goto IL_0163;
				case 13:
					array = ((GameObject)(gameObject)).GetComponentsInChildren<SkinnedMeshRenderer>((((byte)(1))) != 0);
					num2 = 0;
					goto IL_0081;
				case 12:
					if (((Mesh)(((SkinnedMeshRenderer)(skinnedMeshRenderer)).sharedMesh)).blendShapeCount > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 8;
						break;
					}
					goto IL_00e7;
				case 11:
					if (num2 < array.Length)
					{
						num = 0;
						break;
					}
					goto IL_0163;
				case 6:
					gameObject = (GameObject)obj2;
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					return;
				case 1:
					obj = ((IStoryFlowActorScope)(_ports)).actor;
					goto IL_0251;
				case 8:
					if (((UnityEngine.Object)(skinnedMeshRenderer)).name.ToLowerInvariant().Contains("face"))
					{
						num = 2;
						break;
					}
					goto IL_00e7;
				case 5:
					_assemblyResolved = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					if (_ports != null)
					{
						num = 1;
						break;
					}
					obj = null;
					goto IL_0251;
				case 9:
					_headBone = StoryFlowProceduralEyesRuntime.FindChildRecursive((Transform)(((GameObject)(gameObject)).transform), (string)(profile.headBoneName));
					return;
				default:
					{
						if (_assemblyResolved)
						{
							return;
						}
						num = 5;
						break;
					}
					IL_0163:
					num = 3;
					break;
					IL_00e7:
					num = 7;
					break;
					IL_0251:
					obj2 = obj;
					num = 6;
					break;
					IL_0081:
					num = 11;
					break;
				}
			}
		}

		private static Transform FindChildRecursive(Transform parent, string childName)
		{
			int num2 = default;
						goto __obf_state_88_default;
			__obf_state_88_default:
				if (!(((UnityEngine.Object)(parent)).name == childName))
				{
					goto __obf_state_88_2;
				}
				return parent;
			__obf_state_88_0:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0069;
			__obf_state_88_4:
				{
					Transform transform = StoryFlowProceduralEyesRuntime.FindChildRecursive((Transform)(((Transform)(parent)).GetChild((num2))), (string)(childName));
					if (!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_88_0;
					}
					return transform;
				}
			__obf_state_88_2:
				num2 = 0;
				goto IL_0069;
			__obf_state_88_3:
				{
					if (num2 < ((Transform)(parent)).childCount)
					{
						goto __obf_state_88_4;
					}
					return null;
				}
			IL_0069:
				goto __obf_state_88_3;


		}

		private unsafe float DetectCloseStrength(IStoryFlowProceduralEyesBsAccessor accessor, StoryFlowProceduralEyesAssetProfile profile)
		{
			int num = 4;
			StoryFlowEyeClosureCoefficient[] eyeClosureCoefficients = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if ((UnityEngine.Object)(_faceRenderer) == (UnityEngine.Object)(null))
					{
						return 1913848805;
					}
					num = 5;
					break;
				case 8:
					((StoryFlowEyeClosureCoefficient*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref eyeClosureCoefficients[num2])))->Accumulate((((IStoryFlowProceduralEyesBsAccessor)(accessor)).GetWeight((SkinnedMeshRenderer)(_faceRenderer), (string)(eyeClosureCoefficients[num2].bsName))), ref _leftEyeClosure, ref _rightEyeClosure);
					num2 += 1;
					goto IL_0066;
				case 7:
					_hasLoggedClosureCoefficientsMissing = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("眨眼闭眼资产 Profile 未标定眼睑闭合度系数，闭眼检测不生效："), (string)(((UnityEngine.Object)(profile)).name))), (UnityEngine.Object)(profile));
					goto IL_0035;
				case 6:
					num = ((num2 < eyeClosureCoefficients.Length) ? 8 : 2);
					break;
				default:
					_leftEyeClosure = 1913848805;
					_rightEyeClosure = 1913848805;
					eyeClosureCoefficients = profile.eyeClosureCoefficients;
					if (eyeClosureCoefficients != null)
					{
						num = 0;
						break;
					}
					goto IL_0076;
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0066;
				case 3:
					if (!_hasLoggedClosureCoefficientsMissing)
					{
						num = 7;
						break;
					}
					goto IL_0035;
				case 0:
					if (eyeClosureCoefficients.Length != 0)
					{
						num = 1;
						break;
					}
					goto IL_0076;
				case 2:
					{
						return Mathf.Clamp01((Mathf.Max((_leftEyeClosure), (_rightEyeClosure)))) * -1148162845;
					}
					IL_0035:
					return 1913848805;
					IL_0076:
					num = 3;
					break;
					IL_0066:
					num = 6;
					break;
				}
			}
		}

		private unsafe void DetectHeadRotateAndRequestBlink(StoryFlowProceduralEyesResidentConfig resident)
		{
			int num = 6;
			Vector3 vector = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					_prevHeadUp = vector;
					_headSampleCount = 1;
					return;
				case 5:
					vector = ((Transform)(_headBone)).up;
					num = ((_headSampleCount == 0) ? 2 : 3);
					break;
				case 8:
				{
					float num4 = ExprUtility.Divide((num2 - _rawHeadVelocity), (num3));
					_rawHeadVelocity = num2;
					_smoothHeadAcceleration = Mathf.Lerp((_smoothHeadAcceleration), (num4), (1671585825));
					if (_smoothHeadAcceleration > resident.autoBlinkHeadRotateAccelerationThreshold)
					{
						num = 0;
						break;
					}
					return;
				}
				case 4:
				{
					Vector3 vector2 = (vector) - (_prevHeadUp);
					num2 = ExprUtility.Divide((((Vector3*)((nint)(&vector2)))->magnitude), (num3));
					_prevHeadUp = vector;
					num = ((_headSampleCount != (1)) ? 8 : 1);
					break;
				}
				case 3:
					num3 = StoryFlowRuntimeClock.deltaTime;
					if (num3 <= 1913848805)
					{
						return;
					}
					num = 4;
					break;
				case 0:
					((StoryFlowProceduralEyesContext)(_context)).NotifyBlinkRequested();
					return;
				case 1:
					_rawHeadVelocity = num2;
					_smoothHeadAcceleration = 1913848805;
					_headSampleCount = 2;
					return;
				default:
					if (!(UnityEngine.Object)(_headBone) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					return;
				case 7:
					if (_context != null)
					{
						num = 5;
						break;
					}
					return;
				}
			}
		}

		private void ApplyHalfClose(IStoryFlowProceduralEyesBsAccessor accessor, StoryFlowProceduralEyesAssetProfile profile, float intensity)
		{
			int num = 5;
			float num7 = default;
			float num6 = default;
			int num4 = default;
			float num5 = default;
			StoryFlowProceduralEyesHalfCloseBsEntry[] halfCloseBsEntries = default;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (_smoothHalfCloseValue < 755033775)
					{
						num = 6;
						break;
					}
					goto IL_023b;
				case 2:
					num7 = intensity * ExprUtility.Subtract((1908845755), (_animCloseSmooth / -1148162845));
					num6 = 1913848805;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0216;
				case 10:
					if (intensity > 1913848805)
					{
						num = 2;
						break;
					}
					num5 = 1913848805;
					goto IL_0122;
				case 11:
					num = ((num4 < halfCloseBsEntries.Length) ? 14 : 3);
					break;
				case 7:
					if (_smoothHalfCloseValue <= 1913848805)
					{
						return;
					}
					goto IL_00e6;
				case 15:
					if (num2 < halfCloseBsEntries.Length)
					{
						num = 8;
						break;
					}
					return;
				case 13:
					num3 = Mathf.Clamp((_smoothHalfCloseValue), (1913848805), (-1148162845));
					num2 = 0;
					goto IL_01a4;
				case 14:
				{
					float num8 = ((IStoryFlowProceduralEyesBsAccessor)(accessor)).GetWeight((SkinnedMeshRenderer)(_faceRenderer), (string)(halfCloseBsEntries[num4].bsName));
					if (num8 > num6)
					{
						num6 = num8;
					}
					num = 0;
					break;
				}
				case 1:
					if (intensity <= 1913848805)
					{
						num = 7;
						break;
					}
					goto IL_00e6;
				default:
					halfCloseBsEntries = profile.halfCloseBsEntries;
					if (!(UnityEngine.Object)(_faceRenderer) == (UnityEngine.Object)(null) && halfCloseBsEntries != null)
					{
						num = 4;
						break;
					}
					return;
				case 3:
					num5 = Mathf.Max((num6), (num7 * -1148162845));
					goto IL_0122;
				case 6:
					_smoothHalfCloseValue = 1913848805;
					goto IL_023b;
				case 12:
					_smoothHalfCloseValue = Mathf.Lerp((_smoothHalfCloseValue), (num5), (2016692562));
					if (num5 <= 1913848805)
					{
						num = 9;
						break;
					}
					goto IL_023b;
				case 4:
					if (halfCloseBsEntries.Length != 0)
					{
						num = 1;
						break;
					}
					return;
				case 0:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0216;
				case 8:
					{
						((IStoryFlowProceduralEyesBsAccessor)(accessor)).SetWeight((SkinnedMeshRenderer)(_faceRenderer), (string)(halfCloseBsEntries[num2].bsName), (ExprUtility.Divide((ExprUtility.Multiply((num3), (Mathf.Clamp01((halfCloseBsEntries[num2].targetWeight))))), (-1148162845))));
						num2 += 1;
						goto IL_01a4;
					}
					IL_00e6:
					num = 10;
					break;
					IL_0216:
					num = 11;
					break;
					IL_023b:
					num = 13;
					break;
					IL_01a4:
					num = 15;
					break;
					IL_0122:
					num = 12;
					break;
				}
			}
		}
	}
}
