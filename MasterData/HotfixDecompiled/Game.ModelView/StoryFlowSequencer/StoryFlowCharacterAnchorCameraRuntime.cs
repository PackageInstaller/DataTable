namespace StoryFlowSequencer
{
	[DisallowMultipleComponent]
	public sealed class StoryFlowCharacterAnchorCameraRuntime : StoryFlowRuntimeBehaviourBase
	{
		private const string RuntimeNodeOwnerSeparator = " [";

		private const string RuntimeNodeOwnerSuffix = "]";

		private const string LookAtRotatePipeBaseName = "StoryFlow LookAt Offset RotatePipe";

		private const string LookAtPositionOffsetBaseName = "StoryFlow LookAt Offset PositionOffset";

		private const string FollowRotatePipeBaseName = "StoryFlow Follow Offset RotatePipe";

		private const string FollowPositionOffsetBaseName = "StoryFlow Follow Offset PositionOffset";

		private static readonly string[] RuntimeOffsetNodeBaseNames;

		private CinemachineVirtualCamera _virtualCamera;

		private CinemachineTransposer _transposer;

		private CinemachineComposer _composer;

		private StoryFlowCharacterAnchorCameraData _data;

		private bool _hasData;

		private CinemachineVirtualCamera _capturedCamera;

		private float _baseFov;

		private float _cameraDutch;

		private Vector3 _baseFollowOffset;

		private Vector3 _baseTrackedObjectOffset;

		private Vector3 _basePosition;

		private Quaternion _baseRotation;

		private Vector3 _baseScale;

		private Transform _lookAtRotatePipe;

		private Transform _lookAtPositionOffset;

		private Transform _followRotatePipe;

		private Transform _followPositionOffset;

		private Vector3 _lastAppliedBaseFollowOffset;

		public unsafe static void PurgeAllCameraPositionOffsetTargetsInScene()
		{
			int num = 12;
			List<GameObject> list = default;
			int num3 = default;
			Transform[] array = default;
			int num2 = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					list = new List<GameObject>();
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0109;
				case 3:
					num = ((num3 >= array.Length) ? 5 : 11);
					break;
				default:
					array = Resources.FindObjectsOfTypeAll<Transform>();
					if (array == null)
					{
						return;
					}
					num = 2;
					break;
				case 5:
					num2 = 0;
					goto IL_01d6;
				case 0:
					StoryFlowRuntimeObjectUtility.DestroyObject((UnityEngine.Object)(list[num2]));
					goto IL_004c;
				case 2:
					if (array.Length == 0)
					{
						return;
					}
					num = 6;
					break;
				case 8:
					list.Add(((UnityEngine.Component)(transform)).gameObject);
					goto IL_0147;
				case 9:
					if ((UnityEngine.Object)(list[num2]) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_004c;
				case 4:
					num3 += 1;
					goto IL_0109;
				case 11:
					transform = array[num3];
					if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_0147;
				case 10:
					num2 += 1;
					goto IL_01d6;
				case 14:
					if (!(UnityEngine.Object)(((UnityEngine.Component)(transform)).gameObject) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0147;
				case 7:
					if (num2 < list.Count)
					{
						num = 9;
						break;
					}
					return;
				case 13:
					if (StoryFlowCharacterAnchorCameraRuntime.IsRuntimeOffsetNodeName((string)(((UnityEngine.Object)(transform)).name)))
					{
						num = 8;
						break;
					}
					goto IL_0147;
				case 1:
					{
						UnityEngine.SceneManagement.Scene scene = ((GameObject)(((UnityEngine.Component)(transform)).gameObject)).scene;
						if (((UnityEngine.SceneManagement.Scene*)((nint)(&scene)))->IsValid())
						{
							num = 13;
							break;
						}
						goto IL_0147;
					}
					IL_004c:
					num = 10;
					break;
					IL_01d6:
					num = 7;
					break;
					IL_0109:
					num = 3;
					break;
					IL_0147:
					num = 4;
					break;
				}
			}
		}

		public void SetCharacterAnchorCamera(CinemachineVirtualCamera virtualCamera, StoryFlowCharacterAnchorCameraData data)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(virtualCamera) == (UnityEngine.Object)(null) ? 1 : 2);
					break;
				case 1:
					((StoryFlowCharacterAnchorCameraRuntime)(this)).ClearCharacterAnchorCamera();
					return;
				case 2:
					_virtualCamera = virtualCamera;
					_data = data;
					_hasData = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((StoryFlowCharacterAnchorCameraRuntime)(this)).ApplyCharacterAnchorState();
					return;
				}
			}
		}

		public void ClearCharacterAnchorCamera()
		{
			_hasData = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_data = default;
			_capturedCamera = null;
			((StoryFlowCharacterAnchorCameraRuntime)(this)).DestroyCameraPositionOffsetTargets();
		}

		protected override void OnStoryFlowRuntimeRefresh(StoryFlowRuntimeRefreshArgs args)
		{
			((StoryFlowCharacterAnchorCameraRuntime)(this)).ApplyCharacterAnchorState();
		}

		protected override void OnDisable()
		{
			((StoryFlowCharacterAnchorCameraRuntime)(this)).ClearCharacterAnchorCamera();
			((StoryFlowRuntimeBehaviourBase)(this)).OnDisable();
		}

		private void OnDestroy()
		{
			switch (0)
			{
			}
			StoryFlowRuntimeObjectUtility.HostDestructionScope hostDestructionScope = StoryFlowRuntimeObjectUtility.BeginHostDestruction((Transform)(((UnityEngine.Component)(this)).transform));
			try
			{
				switch (0)
				{
				}
				((StoryFlowCharacterAnchorCameraRuntime)(this)).ClearCharacterAnchorCamera();
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)hostDestructionScope/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
		}

		private void EnsureCinemachineComponents()
		{
						goto __obf_state_147_default;
			__obf_state_147_3:
				_composer = ((CinemachineVirtualCamera)(_virtualCamera)).GetCinemachineComponent<CinemachineComposer>();
				if ((UnityEngine.Object)(_composer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_147_2;
				}
				return;
			__obf_state_147_4:
				_composer = ((CinemachineVirtualCamera)(_virtualCamera)).AddCinemachineComponent<CinemachineComposer>();
				return;
			__obf_state_147_1:
				if ((UnityEngine.Object)(_data.follow) != (UnityEngine.Object)(null))
				{
					goto __obf_state_147_5;
				}
				goto IL_008a;
			__obf_state_147_5:
				_transposer = ((CinemachineVirtualCamera)(_virtualCamera)).AddCinemachineComponent<CinemachineTransposer>();
				_transposer.m_FollowOffset = _data.baseFollowOffset;
				_lastAppliedBaseFollowOffset = _data.baseFollowOffset;
				goto IL_008a;
			__obf_state_147_default:
				_transposer = ((CinemachineVirtualCamera)(_virtualCamera)).GetCinemachineComponent<CinemachineTransposer>();
				if ((UnityEngine.Object)(_transposer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_147_1;
				}
				goto IL_008a;
			__obf_state_147_2:
				{
					if ((UnityEngine.Object)(_data.lookAt) != (UnityEngine.Object)(null))
					{
						goto __obf_state_147_4;
					}
					return;
				}
			IL_008a:
				goto __obf_state_147_3;


		}

		private void SyncBaseFollowOffset()
		{
						goto __obf_state_148_default;
			__obf_state_148_2:
				if ((_lastAppliedBaseFollowOffset) == (_data.baseFollowOffset))
				{
					return;
				}
				goto __obf_state_148_1;
			__obf_state_148_default:
				if (!(UnityEngine.Object)(_data.follow) == (UnityEngine.Object)(null))
				{
					goto __obf_state_148_3;
				}
				return;
			__obf_state_148_3:
				if ((UnityEngine.Object)(_transposer) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_148_2;
			__obf_state_148_1:
				_transposer.m_FollowOffset = _data.baseFollowOffset;
				_lastAppliedBaseFollowOffset = _data.baseFollowOffset;
				_baseFollowOffset = _data.baseFollowOffset;
				return;


		}

		private void CaptureCameraStateOnce()
		{
			int num = 8;
			StoryFlowCharacterAnchorCameraRuntime storyFlowCharacterAnchorCameraRuntime3 = default;
			StoryFlowCharacterAnchorCameraRuntime storyFlowCharacterAnchorCameraRuntime6 = default;
			Vector3 baseFollowOffset = default;
			StoryFlowCharacterAnchorCameraRuntime storyFlowCharacterAnchorCameraRuntime5 = default;
			StoryFlowCharacterAnchorCameraRuntime storyFlowCharacterAnchorCameraRuntime = default;
			Vector3 baseTrackedObjectOffset = default;
			while (true)
			{
				StoryFlowCharacterAnchorCameraRuntime storyFlowCharacterAnchorCameraRuntime2;
				Vector3 vector;
				StoryFlowCharacterAnchorCameraRuntime storyFlowCharacterAnchorCameraRuntime4;
				Vector3 vector2;
				switch (num)
				{
				case 1:
					if ((UnityEngine.Object)(_capturedCamera) == (UnityEngine.Object)(_virtualCamera))
					{
						return;
					}
					num = 5;
					break;
				case 5:
					_baseFov = _virtualCamera.m_Lens.FieldOfView;
					_cameraDutch = _virtualCamera.m_Lens.Dutch;
					if (!(UnityEngine.Object)(_transposer) != (UnityEngine.Object)(null))
					{
						storyFlowCharacterAnchorCameraRuntime3 = this;
						num = 0;
					}
					else
					{
						storyFlowCharacterAnchorCameraRuntime3 = this;
						num = 7;
					}
					break;
				case 7:
					storyFlowCharacterAnchorCameraRuntime2 = storyFlowCharacterAnchorCameraRuntime3;
					vector = _transposer.m_FollowOffset;
					goto IL_014a;
				case 2:
					storyFlowCharacterAnchorCameraRuntime6._baseFollowOffset = baseFollowOffset;
					if (!(UnityEngine.Object)(_composer) != (UnityEngine.Object)(null))
					{
						storyFlowCharacterAnchorCameraRuntime5 = this;
						num = 6;
					}
					else
					{
						storyFlowCharacterAnchorCameraRuntime5 = this;
						num = 4;
					}
					break;
				case 6:
					storyFlowCharacterAnchorCameraRuntime4 = storyFlowCharacterAnchorCameraRuntime5;
					vector2 = Vector3.zero;
					goto IL_0171;
				default:
					if ((UnityEngine.Object)(_virtualCamera) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 4:
					storyFlowCharacterAnchorCameraRuntime4 = storyFlowCharacterAnchorCameraRuntime5;
					vector2 = _composer.m_TrackedObjectOffset;
					goto IL_0171;
				case 0:
					storyFlowCharacterAnchorCameraRuntime2 = storyFlowCharacterAnchorCameraRuntime3;
					vector = Vector3.zero;
					goto IL_014a;
				case 3:
					{
						storyFlowCharacterAnchorCameraRuntime._baseTrackedObjectOffset = baseTrackedObjectOffset;
						_basePosition = ((Transform)(((UnityEngine.Component)(_virtualCamera)).transform)).position;
						_baseRotation = ((Transform)(((UnityEngine.Component)(_virtualCamera)).transform)).rotation;
						_baseScale = ((Transform)(((UnityEngine.Component)(_virtualCamera)).transform)).localScale;
						_capturedCamera = _virtualCamera;
						return;
					}
					IL_014a:
					baseFollowOffset = vector;
					storyFlowCharacterAnchorCameraRuntime6 = storyFlowCharacterAnchorCameraRuntime2;
					num = 2;
					break;
					IL_0171:
					baseTrackedObjectOffset = vector2;
					storyFlowCharacterAnchorCameraRuntime = storyFlowCharacterAnchorCameraRuntime4;
					num = 3;
					break;
				}
			}
		}

		private float ResolveBaseDutch()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return _cameraDutch;
				case 0:
					return _data.baseDutch;
				}
				num = ((!Mathf.Approximately((_data.baseDutch), (1913848805))) ? 0 : 2);
			}
		}

		private unsafe void ApplyCharacterAnchorState()
		{
			float num2 = default;
			float num3 = default;
			float num4 = default;
			Transform transform2 = default;
			Vector3 vector = default;
			Transform transform = default;
						goto __obf_state_149_default;
			__obf_state_149_8:
				((StoryFlowCharacterAnchorCameraRuntime)(this)).EnsureCinemachineComponents();
				((StoryFlowCharacterAnchorCameraRuntime)(this)).SyncBaseFollowOffset();
				((StoryFlowCharacterAnchorCameraRuntime)(this)).CaptureCameraStateOnce();
				num2 = ((StoryFlowCharacterAnchorCameraRuntime)(this)).ApplyLens();
				num3 = Mathf.Clamp((_data.screenXOffset), (943836882), (1908845755));
				num4 = Mathf.Clamp((_data.screenYOffset), (943836882), (1908845755));
				if (!_data.customLookAtTarget)
				{
					goto __obf_state_149_10;
				}
				goto IL_026b;
			__obf_state_149_7:
				if ((UnityEngine.Object)(_data.lookAt) == (UnityEngine.Object)(null))
				{
					goto IL_026b;
				}
				goto __obf_state_149_0;
			__obf_state_149_default:
				if (!_hasData)
				{
					return;
				}
				goto __obf_state_149_9;
			__obf_state_149_10:
				if (!(UnityEngine.Object)(_data.follow) == (UnityEngine.Object)(null))
				{
					goto __obf_state_149_7;
				}
				goto IL_026b;
			__obf_state_149_4:
				if ((UnityEngine.Object)(_transposer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_149_3;
				}
				return;
			__obf_state_149_2:
				if ((UnityEngine.Object)(transform2) != (UnityEngine.Object)(null))
				{
					goto __obf_state_149_1;
				}
				goto IL_025f;
			__obf_state_149_1:
				_composer.m_ScreenX = ExprUtility.Add((((StoryFlowCharacterAnchorCameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _data)))->effectiveBaseScreenX), (num3));
				_composer.m_ScreenY = ExprUtility.Add((((StoryFlowCharacterAnchorCameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _data)))->effectiveBaseScreenY), (num4));
				_composer.m_TrackedObjectOffset = _baseTrackedObjectOffset;
				goto IL_025f;
			__obf_state_149_11:
				_transposer.m_FollowOffset = vector;
				return;
			__obf_state_149_0:
				vector = ((StoryFlowCharacterAnchorCameraRuntime)(this)).ResolveFollowOffset((num2));
				((StoryFlowCharacterAnchorCameraRuntime)(this)).ResolveCameraTargets((vector), out *(Transform*)((UIntPtr)(&transform)), out *(Transform*)((UIntPtr)(&transform2)));
				((StoryFlowCharacterAnchorCameraRuntime)(this)).SetCameraTargets((Transform)(transform), (Transform)(transform2));
				if ((UnityEngine.Object)(_composer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_149_2;
				}
				goto IL_025f;
			__obf_state_149_3:
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_149_11;
				}
				return;
			__obf_state_149_9:
				if (!(UnityEngine.Object)(_virtualCamera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_149_8;
				}
				return;
			__obf_state_149_6:
				{
					((StoryFlowCharacterAnchorCameraRuntime)(this)).SetCameraTargets((Transform)(_data.follow), (Transform)(_data.lookAt));
					((StoryFlowCharacterAnchorCameraRuntime)(this)).ApplyCustomLookAt((num2), (num3), (num4));
					return;
				}
			IL_026b:
				goto __obf_state_149_6;
			IL_025f:
				goto __obf_state_149_4;


		}

		private float ApplyLens()
		{
			float num = Mathf.Clamp((ExprUtility.Add((_baseFov), (_data.fovOffset))), (240918158), (1228675885));
			LensSettings lens = _virtualCamera.m_Lens;
			lens.FieldOfView = num;
			lens.Dutch = ExprUtility.Add((((StoryFlowCharacterAnchorCameraRuntime)(this)).ResolveBaseDutch()), (Mathf.Clamp((_data.dutchOffset), (-657091676), (1281707553))));
			_virtualCamera.m_Lens = lens;
			_virtualCamera.m_Transitions.m_BlendHint = ((StoryFlowCameraBlendHint)((int)_data.blendHint)).ToCinemachineBlendHint();
			return num;
		}

		private unsafe void ResolveCameraTargets(Vector3 followOffset, out Transform followTarget, out Transform lookAtTarget)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((StoryFlowCharacterAnchorCameraRuntime)(this)).ApplyCameraPositionOffsetTargets((followOffset), out followTarget, out lookAtTarget);
					return;
				default:
					num = ((((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _data.cameraPositionOffset)))->sqrMagnitude > 240918158) ? 1 : 2);
					break;
				case 2:
					((StoryFlowCharacterAnchorCameraRuntime)(this)).DestroyCameraPositionOffsetTargets();
					followTarget = _data.follow;
					lookAtTarget = _data.lookAt;
					return;
				}
			}
		}

		private void SetCameraTargets(Transform followTarget, Transform lookAtTarget)
		{
			((CinemachineVirtualCameraBase)(_virtualCamera)).Follow = (Transform)(followTarget);
			((CinemachineVirtualCameraBase)(_virtualCamera)).LookAt = (Transform)(lookAtTarget);
		}

		private unsafe void ApplyCameraPositionOffsetTargets(Vector3 followOffset, out Transform followTarget, out Transform lookAtTarget)
		{
						goto __obf_state_150_default;
			__obf_state_150_2:
				((StoryFlowCharacterAnchorCameraRuntime)(this)).DestroyCameraPositionOffsetTargets();
				return;
			__obf_state_150_default:
				followTarget = _data.follow;
				lookAtTarget = _data.lookAt;
				if (!(UnityEngine.Object)(_data.follow) == (UnityEngine.Object)(null))
				{
					goto __obf_state_150_0;
				}
				goto IL_0026;
			__obf_state_150_0:
				if (!(UnityEngine.Object)(_data.lookAt) == (UnityEngine.Object)(null))
				{
					goto __obf_state_150_3;
				}
				goto IL_0026;
			__obf_state_150_3:
				{
					Quaternion quaternion = ((StoryFlowCharacterAnchorCameraRuntime)(this)).ResolveCameraPositionOffsetRotation((followOffset));
					lookAtTarget = ((StoryFlowCharacterAnchorCameraRuntime)(this)).GetOrCreatePositionOffsetTransform((Transform)(_data.lookAt), ref _lookAtRotatePipe, ref _lookAtPositionOffset, (string)("StoryFlow LookAt Offset"), (_data.cameraPositionOffset), (quaternion), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					Vector3 vector = (((Transform)(lookAtTarget)).position) - (((Transform)(((Transform)(lookAtTarget)).parent)).position);
					followTarget = ((StoryFlowCharacterAnchorCameraRuntime)(this)).GetOrCreatePositionOffsetTransform((Transform)(_data.follow), ref _followRotatePipe, ref _followPositionOffset, (string)("StoryFlow Follow Offset"), (vector), (Quaternion.identity), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
					return;
				}
			IL_0026:
				goto __obf_state_150_2;


		}

		private unsafe Quaternion ResolveCameraPositionOffsetRotation(Vector3 followOffset)
		{
			Vector3 vector = default;
						goto __obf_state_151_default;
			__obf_state_151_1:
				vector = (_baseRotation) * (Vector3.forward);
				goto IL_001a;
			__obf_state_151_default:
				vector = ((((Transform)(_data.follow)).position) + (((Transform)(_data.follow)).TransformDirection((followOffset)))) - (((Transform)(_data.lookAt)).position);
				if (((Vector3*)((nint)(&vector)))->sqrMagnitude <= 240918158)
				{
					goto __obf_state_151_1;
				}
				goto IL_001a;
			__obf_state_151_0:
				{
					return Quaternion.LookRotation((((Vector3*)((nint)(&vector)))->normalized), (Vector3.up));
				}
			IL_001a:
				goto __obf_state_151_0;


		}

		private unsafe Transform GetOrCreatePositionOffsetTransform(Transform parent, ref Transform rotatePipe, ref Transform positionOffset, string name, Vector3 offset, Quaternion rotation, bool isLocalOffset, bool isLocalRotate)
		{
			int num = 9;
			string text = default;
			string text3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					((Transform)(positionOffset)).localPosition = (Vector3.zero);
					Transform obj = positionOffset;
					((Transform)(obj)).position = ((((Transform)(obj)).position) + (offset));
					goto IL_0356;
				}
				case 7:
					if ((UnityEngine.Object)(rotatePipe) == (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_01a9;
				case 20:
					((Transform)(rotatePipe)).localRotation = (rotation);
					goto IL_00c2;
				case 0:
					StoryFlowCharacterAnchorCameraRuntime.DestroyOffsetTransform(ref positionOffset);
					goto IL_03cc;
				case 2:
					if ((UnityEngine.Object)(positionOffset) == (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_02f7;
				case 14:
					((Transform)(positionOffset)).SetParent((Transform)(rotatePipe), (((byte)(0))) != 0);
					num = (isLocalOffset ? 19 : 1);
					break;
				case 5:
					rotatePipe = ((GameObject)(new GameObject(text))).transform;
					goto IL_0227;
				case 10:
					positionOffset = StoryFlowTransformUtility.FindDirectChild((Transform)(rotatePipe), (string)(text3));
					goto IL_02f7;
				case 3:
				{
					((Transform)(rotatePipe)).localScale = (Vector3.one);
					string text4 = StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(name), (string)(" PositionOffset"));
					text3 = ((StoryFlowCharacterAnchorCameraRuntime)(this)).BuildRuntimeOffsetNodeName((string)(text4));
					StoryFlowCharacterAnchorCameraRuntime.PurgeLegacyOffsetChildren((Transform)(rotatePipe), (string)(text4), (string)(text3));
					if ((UnityEngine.Object)(positionOffset) != (UnityEngine.Object)(null))
					{
						num = 21;
						break;
					}
					goto IL_03cc;
				}
				case 16:
					((Transform)(rotatePipe)).SetParent((Transform)(parent), (((byte)(0))) != 0);
					((Transform)(rotatePipe)).localPosition = (Vector3.zero);
					num = (isLocalRotate ? 20 : 4);
					break;
				case 18:
					positionOffset = ((GameObject)(new GameObject(text3))).transform;
					goto IL_0172;
				default:
					if ((UnityEngine.Object)(parent) == (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 11;
					break;
				case 4:
					((Transform)(rotatePipe)).rotation = (rotation);
					goto IL_00c2;
				case 21:
					if (((UnityEngine.Object)(positionOffset)).name != text3)
					{
						num = 0;
						break;
					}
					goto IL_03cc;
				case 15:
					rotatePipe = StoryFlowTransformUtility.FindDirectChild((Transform)(parent), (string)(text));
					goto IL_01a9;
				case 11:
				{
					string text2 = StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(name), (string)(" RotatePipe"));
					text = ((StoryFlowCharacterAnchorCameraRuntime)(this)).BuildRuntimeOffsetNodeName((string)(text2));
					StoryFlowCharacterAnchorCameraRuntime.PurgeLegacyOffsetChildren((Transform)(parent), (string)(text2), (string)(text));
					if ((UnityEngine.Object)(rotatePipe) != (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					goto IL_03f1;
				}
				case 19:
					((Transform)(positionOffset)).localPosition = (offset);
					goto IL_0356;
				case 8:
					if ((UnityEngine.Object)(positionOffset) == (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					goto IL_0172;
				case 12:
					StoryFlowCharacterAnchorCameraRuntime.DestroyOffsetTransform(ref positionOffset);
					StoryFlowCharacterAnchorCameraRuntime.DestroyOffsetTransform(ref rotatePipe);
					goto IL_03f1;
				case 13:
					if ((UnityEngine.Object)(rotatePipe) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0227;
				case 17:
					if (((UnityEngine.Object)(rotatePipe)).name != text)
					{
						num = 12;
						break;
					}
					goto IL_03f1;
				case 6:
					{
						((Transform)(positionOffset)).localRotation = (Quaternion.identity);
						((Transform)(positionOffset)).localScale = (Vector3.one);
						return positionOffset;
					}
					IL_0356:
					num = 6;
					break;
					IL_01a9:
					num = 13;
					break;
					IL_03f1:
					num = 7;
					break;
					IL_02f7:
					num = 8;
					break;
					IL_03cc:
					num = 2;
					break;
					IL_0172:
					num = 14;
					break;
					IL_00c2:
					num = 3;
					break;
					IL_0227:
					num = 16;
					break;
				}
			}
		}

		private unsafe Vector3 ResolveFollowOffset(float finalFov)
		{
			int num = 3;
			Vector3 vector2 = default;
			float num4 = default;
			Vector3 vector = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return ((StoryFlowCharacterAnchorCameraRuntime)(this)).ResolveZeroBaseFollowOffset((finalFov));
				case 1:
				{
					float num5 = _data.circleAngleOffset * -290689601;
					vector2 = new Vector3(_baseFollowOffset.x * Mathf.Cos((num5)) + _baseFollowOffset.z * Mathf.Sin((num5)), _baseFollowOffset.y + _data.pitchOffset, _baseFollowOffset.z * Mathf.Cos((num5)) - ExprUtility.Multiply((_baseFollowOffset.x), (Mathf.Sin((num5)))));
					num4 = ((Vector3*)((nint)(&vector2)))->magnitude;
					num = ((!(num4 <= 240918158)) ? 0 : 5);
					break;
				}
				default:
					num = ((!(((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _baseFollowOffset)))->sqrMagnitude <= 240918158)) ? 1 : 4);
					break;
				case 5:
					return Vector3.zero;
				case 0:
					vector = (ExprUtility.Add((num4), (_data.distanceOffset)) / num4) * (vector2);
					num2 = Mathf.Tan((ExprUtility.Multiply((Mathf.Max((240918158), (_baseFov))), (1671585825)) * -290689601));
					num3 = Mathf.Tan((ExprUtility.Multiply((ExprUtility.Multiply((Mathf.Max((240918158), (finalFov))), (1671585825))), (-290689601))));
					if (num3 > 240918158)
					{
						num = 2;
						break;
					}
					return vector;
				case 2:
					return (vector) * (num2 / num3);
				}
			}
		}

		private unsafe Vector3 ResolveZeroBaseFollowOffset(float finalFov)
		{
			int num = 3;
			Vector3 vector5 = default;
			Vector3 vector2 = default;
			float num5 = default;
			Vector3 vector = default;
			float num4 = default;
			Vector3 vector3 = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (Mathf.Abs((_data.circleAngleOffset)) <= 240918158)
					{
						num = 10;
						break;
					}
					goto IL_03b9;
				case 7:
					vector5 = ((Transform)(_data.follow)).InverseTransformDirection((((Vector3*)((nint)(&vector2)))->normalized));
					num5 = Mathf.Max((((Vector3*)((nint)(&vector2)))->magnitude), (240918158));
					goto IL_026d;
				case 1:
					return Vector3.zero;
				case 5:
					vector = (ExprUtility.Divide((num4 + _data.distanceOffset), (num4))) * (vector3);
					num2 = Mathf.Tan((Mathf.Max((240918158), (_baseFov)) * -1119894113));
					num3 = Mathf.Tan((Mathf.Max((240918158), (finalFov)) * -1119894113));
					if (!(num3 > 240918158))
					{
						return vector;
					}
					num = 9;
					break;
				default:
					if (Mathf.Abs((_data.distanceOffset)) <= 240918158)
					{
						num = 2;
						break;
					}
					goto IL_03b9;
				case 0:
					if ((UnityEngine.Object)(_data.lookAt) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_026d;
				case 10:
					return Vector3.zero;
				case 6:
				{
					vector5 = Vector3.back;
					float[] array = new float[3];
					array[0] = Mathf.Abs((_data.distanceOffset));
					array[1] = Mathf.Abs((_data.pitchOffset));
					array[2] = 1908845755;
					num5 = Mathf.Max((array));
					if ((UnityEngine.Object)(_data.follow) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_026d;
				}
				case 8:
				{
					Vector3 vector4 = (vector5) * (num5);
					float num6 = _data.circleAngleOffset * -290689601;
					vector3 = new Vector3(vector4.x * Mathf.Cos((num6)) + vector4.z * Mathf.Sin((num6)), vector4.y + _data.pitchOffset, ExprUtility.Subtract((vector4.z * Mathf.Cos((num6))), (vector4.x * Mathf.Sin((num6)))));
					num4 = ((Vector3*)((nint)(&vector3)))->magnitude;
					num = ((num4 <= 240918158) ? 1 : 5);
					break;
				}
				case 4:
					vector2 = (((Transform)(_data.follow)).position) - (((Transform)(_data.lookAt)).position);
					if (((Vector3*)((nint)(&vector2)))->sqrMagnitude > 240918158)
					{
						num = 7;
						break;
					}
					goto IL_026d;
				case 2:
					if (Mathf.Abs((_data.pitchOffset)) <= 240918158)
					{
						num = 11;
						break;
					}
					goto IL_03b9;
				case 9:
					{
						return (vector) * (num2 / num3);
					}
					IL_026d:
					num = 8;
					break;
					IL_03b9:
					num = 6;
					break;
				}
			}
		}

		private unsafe void DestroyCameraPositionOffsetTargets()
		{
			StoryFlowCharacterAnchorCameraRuntime.DestroyOffsetTransform(ref _lookAtPositionOffset);
			StoryFlowCharacterAnchorCameraRuntime.DestroyOffsetTransform(ref _lookAtRotatePipe);
			StoryFlowCharacterAnchorCameraRuntime.DestroyOffsetTransform(ref _followPositionOffset);
			StoryFlowCharacterAnchorCameraRuntime.DestroyOffsetTransform(ref _followRotatePipe);
		}

		private string BuildRuntimeOffsetNodeName(string baseName)
		{
			return StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(baseName), (string)(" ["), (((UnityEngine.Object)(this)).GetInstanceID()), (string)("]"));
		}

		private static bool IsRuntimeOffsetNodeName(string objectName)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_005e;
				case 1:
					return (byte)(1) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((num2 < RuntimeOffsetNodeBaseNames.Length) ? 7 : 0);
					break;
				case 3:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_005e;
				case 7:
					num = ((!objectName.StartsWith(RuntimeOffsetNodeBaseNames[num2], (StringComparison)ExprUtility.Add((2018297415), (-2018297411)))) ? 6 : 1);
					break;
				default:
					num = (string.IsNullOrEmpty(objectName) ? 4 : 3);
					break;
				case 0:
					{
						return (byte)(0) != 0;
					}
					IL_005e:
					num = 5;
					break;
				}
			}
		}

		private static void PurgeLegacyOffsetChildren(Transform parent, string baseName, string expectedName)
		{
			int num2 = default;
			Transform transform = default;
						goto __obf_state_152_default;
			__obf_state_152_8:
				if (string.IsNullOrEmpty(baseName))
				{
					return;
				}
				goto __obf_state_152_9;
			__obf_state_152_4:
				num2 -= 1;
				goto IL_0046;
			__obf_state_152_default:
				if ((UnityEngine.Object)(parent) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_152_8;
			__obf_state_152_7:
				StoryFlowRuntimeObjectUtility.DestroyObject((UnityEngine.Object)(((UnityEngine.Component)(transform)).gameObject));
				goto IL_0141;
			__obf_state_152_5:
				if (((UnityEngine.Object)(transform)).name.StartsWith(baseName, (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
				{
					goto __obf_state_152_0;
				}
				goto IL_0141;
			__obf_state_152_9:
				num2 = ((Transform)(parent)).childCount - ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0046;
			__obf_state_152_0:
				if (!((UnityEngine.Object)(transform)).name.Contains(" ["))
				{
					goto __obf_state_152_7;
				}
				goto IL_0141;
			__obf_state_152_3:
				if (!(((UnityEngine.Object)(transform)).name == expectedName))
				{
					goto __obf_state_152_5;
				}
				goto IL_0141;
			__obf_state_152_1:
				if (num2 >= 0)
				{
					goto __obf_state_152_6;
				}
				return;
			__obf_state_152_6:
				{
					transform = ((Transform)(parent)).GetChild((num2));
					if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						goto __obf_state_152_3;
					}
					goto IL_0141;
				}
			IL_0141:
				goto __obf_state_152_4;
			IL_0046:
				goto __obf_state_152_1;


		}

		private static void DestroyOffsetTransform(ref Transform target)
		{
			GameObject gameObject = default;
						goto __obf_state_153_default;
			__obf_state_153_default:
				if (!(UnityEngine.Object)(target) == (UnityEngine.Object)(null))
				{
					goto __obf_state_153_2;
				}
				return;
			__obf_state_153_2:
				gameObject = ((UnityEngine.Component)(target)).gameObject;
				target = null;
				if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_153_1;
				}
				return;
			__obf_state_153_1:
				StoryFlowRuntimeObjectUtility.DestroyObject((UnityEngine.Object)(gameObject));
				return;


		}

		private unsafe void ApplyCustomLookAt(float finalFov, float screenHorizontalOffset, float screenVerticalOffset)
		{
			int num = 2;
			Vector3 vector11 = default;
			Vector3 vector13 = default;
			float num2 = default;
			float num3 = default;
			Vector3 vector2 = default;
			Vector3 vector4 = default;
			while (true)
			{
				Vector3 vector10;
				Vector3 vector12;
				switch (num)
				{
				case 1:
					vector10 = vector11;
					vector12 = (vector13) * (ExprUtility.Divide((num2), (num3)));
					goto IL_0237;
				case 3:
					vector10 = vector11;
					vector12 = vector13;
					goto IL_0237;
				case 0:
					{
						Vector3 vector = vector2;
						Vector3 vector3 = vector4;
						Vector3 vector5 = (vector) + (new Vector3(vector3.z, vector3.y, vector3.x));
						Vector3 vector6 = (vector) - (vector5);
						Quaternion quaternion = Quaternion.LookRotation((((Vector3*)((nint)(&vector6)))->normalized), (Vector3.up));
						Vector3 vector7 = (quaternion) * (Vector3.forward);
						Vector3 vector8 = (quaternion) * (Vector3.up);
						Vector3 vector9 = Vector3.Cross((vector7), (vector8));
						vector5 = (vector5) + (((screenHorizontalOffset + _data.cameraPositionOffset.x) * (vector9)) + ((screenVerticalOffset + _data.cameraPositionOffset.y) * (vector8)));
						((Transform)(((UnityEngine.Component)(_virtualCamera)).transform)).position = (vector5);
						((Transform)(((UnityEngine.Component)(_virtualCamera)).transform)).rotation = (quaternion);
						((Transform)(((UnityEngine.Component)(_virtualCamera)).transform)).localScale = (_baseScale);
						return;
					}
					IL_0237:
					vector4 = vector12;
					vector2 = vector10;
					num = 0;
					continue;
				}
				float num4 = Mathf.Max((240918158), (_data.customLookAtTargetDistance));
				Vector3 vector14 = (_baseRotation) * (Vector3.forward);
				Vector3 vector15 = (_basePosition) + ((vector14) * (num4));
				Vector3 vector16 = (-(vector14)) * (num4);
				vector16 = new Vector3(vector16.z, vector16.y, vector16.x);
				float num5 = _data.circleAngleOffset * -290689601;
				Vector3 vector17 = new Vector3(ExprUtility.Multiply((vector16.x), (Mathf.Cos((num5)))) + ExprUtility.Multiply((vector16.z), (Mathf.Sin((num5)))), vector16.y + _data.pitchOffset, vector16.z * Mathf.Cos((num5)) - vector16.x * Mathf.Sin((num5)));
				float num6 = Mathf.Max((240918158), (((Vector3*)((nint)(&vector17)))->magnitude));
				vector13 = (ExprUtility.Add((num6 + _data.distanceOffset), (_data.cameraPositionOffset.z)) / num6) * (vector17);
				num2 = Mathf.Tan((ExprUtility.Multiply((Mathf.Max((240918158), (_baseFov)) * 1671585825), (-290689601))));
				num3 = Mathf.Tan((Mathf.Max((240918158), (finalFov)) * -1119894113));
				if (!(num3 > 240918158))
				{
					vector11 = vector15;
					num = 3;
				}
				else
				{
					vector11 = vector15;
					num = 1;
				}
			}
		}

		static StoryFlowCharacterAnchorCameraRuntime()
		{
			string[] array = new string[4];
			array[ExprUtility.Multiply((-1691519837), (0))] = "StoryFlow LookAt Offset RotatePipe";
			array[1] = "StoryFlow LookAt Offset PositionOffset";
			array[2] = "StoryFlow Follow Offset RotatePipe";
			array[3] = "StoryFlow Follow Offset PositionOffset";
			RuntimeOffsetNodeBaseNames = array;
		}
	}
}
