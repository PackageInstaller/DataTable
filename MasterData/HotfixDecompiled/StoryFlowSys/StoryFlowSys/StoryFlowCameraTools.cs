namespace StoryFlowSys
{
	[ExecuteAlways]
	public static class StoryFlowCameraTools
	{
		public static string GetUniqueGameObjectName(string baseName, Transform parentTransform)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					goto IL_0070;
				case 1:
					num = ((UnityEngine.Object)(((Transform)(parentTransform)).Find((string)(StoryFlowStringUtility.Concat((string)(baseName), (string)(num2.ToString()))))) != (UnityEngine.Object)(null) ? 3 : 0);
					break;
				case 3:
					num2 += 1;
					goto IL_0070;
				case 0:
					{
						return StoryFlowStringUtility.Concat((string)(baseName), (string)(num2.ToString()));
					}
					IL_0070:
					num = 1;
					break;
				}
			}
		}

		public static string GetHangingStructuredName(HangingBindContext context, string customName, string offsetString, bool isDynamic)
		{
			int num = 1;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return StoryFlowStringUtility.Concat((string)(text), (string)("@dynamic"));
				case 0:
					return StoryFlowStringUtility.Concat((string)(text), (string)("@static"));
				}
				text = StoryFlowStringUtility.Concat((string)(context.hangingTargetType.ToString()), (string)("_"), (string)(context.targetIndex.ToString()), (string)("_"), (string)(customName), (string)("_"), (string)(offsetString));
				num = ((!isDynamic) ? 0 : 2);
			}
		}

		public static string GetHangingStructuredName(string baseHangingName, bool isDynamic)
		{
			int num = 3;
			string[] array = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return StoryFlowStringUtility.Concat((string)(baseHangingName), (string)("@dynamic"));
				case 4:
					return StoryFlowStringUtility.Concat((string)(array[0]), (string)("@static"));
				case 2:
					return StoryFlowStringUtility.Concat((string)(array[0]), (string)("@dynamic"));
				case 1:
					return StoryFlowStringUtility.Concat((string)(baseHangingName), (string)("@static"));
				}
				array = baseHangingName.Split("@", (StringSplitOptions)(0));
				if (array.Length <= (1))
				{
					num = (isDynamic ? 0 : 1);
				}
				else
				{
					num = (isDynamic ? 2 : 4);
				}
			}
		}

		public static bool AnalyzeWhetherIsDynamic(string hangingNmae)
		{
			int num = 3;
			string[] array = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				default:
					array = hangingNmae.Split("@", (StringSplitOptions)(0));
					num = ((array.Length > (1)) ? 1 : 2);
					break;
				case 1:
					num = ((array[ExprUtility.Xor((-2097817526), (-2097817525))] == "dynamic") ? 0 : 4);
					break;
				case 4:
					_ = array[1] == "static";
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public static bool HasRegularFollowHanging(CinemachineVirtualCamera vc)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((!(UnityEngine.Object)(vc) == (UnityEngine.Object)(null)) ? 6 : 3);
					break;
				case 5:
					return (byte)(0) != 0;
				case 6:
					num = ((!(UnityEngine.Object)(((CinemachineVirtualCameraBase)(vc)).Follow) == (UnityEngine.Object)(null)) ? 0 : 4);
					break;
				case 0:
					num = ((UnityEngine.Object)(((CinemachineVirtualCameraBase)(vc)).Follow) == (UnityEngine.Object)(((Transform)(((GameObject)(((UnityEngine.Component)(vc)).gameObject)).transform)).parent) ? 5 : 1);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				}
			}
		}

		public static bool HasRegularLookAtHanging(CinemachineVirtualCamera vc)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(vc) == (UnityEngine.Object)(null) ? 2 : 1);
					break;
				case 6:
					return (byte)(0) != 0;
				case 5:
					num = ((!(UnityEngine.Object)(((CinemachineVirtualCameraBase)(vc)).LookAt) == (UnityEngine.Object)(((Transform)(((GameObject)(((UnityEngine.Component)(vc)).gameObject)).transform)).parent)) ? 0 : 6);
					break;
				case 2:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 1:
					num = ((!(UnityEngine.Object)(((CinemachineVirtualCameraBase)(vc)).LookAt) == (UnityEngine.Object)(null)) ? 5 : 4);
					break;
				case 0:
					return (byte)(1) != 0;
				}
			}
		}

		public static HangingBindContext GetHangingBindContextByHangingName(string hangingName)
		{
			string[] array = hangingName.Split("_", (StringSplitOptions)(0));
			HangingTargetType hangingTargetType = (HangingTargetType)Enum.Parse(typeof(HangingTargetType), array[0], (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
			int targetIndex = Convert.ToInt32(array[1]);
			return new HangingBindContext
			{
				hangingTargetType = hangingTargetType,
				targetIndex = targetIndex
			};
		}

		public static bool HangingNameEqualsTargetHangingContext(string hangingName, HangingBindContext hangingBindContext)
		{
			HangingBindContext hangingBindContext2 = default;
					goto __obf_state_50_default;
			__obf_state_50_2:
				if (hangingBindContext2.targetIndex == hangingBindContext.targetIndex)
				{
					goto __obf_state_50_0;
				}
				goto IL_0066;
			__obf_state_50_default:
				hangingBindContext2 = StoryFlowCameraTools.GetHangingBindContextByHangingName((string)(hangingName));
				if (hangingBindContext2.hangingTargetType == hangingBindContext.hangingTargetType)
				{
					goto __obf_state_50_2;
				}
				goto IL_0066;
			__obf_state_50_0:
				return (byte)(1) != 0;
			__obf_state_50_3:
				{
					return (byte)(0) != 0;
				}
			IL_0066:
				goto __obf_state_50_3;


		}

		public static bool IsTargetGroup(string name)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!string.IsNullOrEmpty(name)) ? 3 : 2);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((name.Substring(0, 2) == "Gp") ? 1 : 4);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public static List<TargetGroupHangingInfoStringOffsetByName> AnalysisTargetGroupName(string name)
		{
			int num2 = default;
			List<TargetGroupHangingInfoStringOffsetByName> list = default;
			string[] array = default;
			string text = default;
					goto __obf_state_51_default;
			__obf_state_51_3:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_00f2;
			__obf_state_51_4:
				if (StoryFlowCameraTools.IsTargetGroup((string)(name)))
				{
					goto __obf_state_51_2;
				}
				return null;
			__obf_state_51_2:
				list = new List<TargetGroupHangingInfoStringOffsetByName>();
				array = name.Substring(2, name.Length - 2).Split(")", (StringSplitOptions)(0));
				num2 = 0;
				goto IL_00f2;
			__obf_state_51_0:
				text = array[num2];
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_51_6;
				}
				goto IL_010d;
			__obf_state_51_5:
				if (num2 < array.Length)
				{
					goto __obf_state_51_0;
				}
				return list;
			__obf_state_51_default:
				if (!string.IsNullOrEmpty(name))
				{
					goto __obf_state_51_4;
				}
				return null;
			__obf_state_51_6:
				{
					list.Add(new TargetGroupHangingInfoStringOffsetByName
					{
						baseObjName = text.Split("#", (StringSplitOptions)(0))[ExprUtility.Multiply((-1691519837), (0))],
						slotIndex = StorySceneToolsKit.GetSlotIndexByStringName((string)(text.Split("#", (StringSplitOptions)(0))[1].Split("(", (StringSplitOptions)(0))[0])),
						offset = text.Split("(", (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)))[1],
						type = (HangingType)ExprUtility.Multiply((-1691519837), (0))
					});
					goto IL_010d;
				}
			IL_010d:
				goto __obf_state_51_3;
			IL_00f2:
				goto __obf_state_51_5;


		}

		public static string TransToCloneCameraName(string baseName)
		{
			return StoryFlowStringUtility.Concat((string)(baseName), (string)("<Clone>"));
		}

		public static bool IsCloneCamera(string cameraName)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return cameraName.Split("<Clone>", (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0))).Length == 2;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((!string.IsNullOrEmpty(cameraName)) ? 2 : 0);
			}
		}

		public static bool IsNoFollowOrLookAtCam(CameraNameInfo cameraNameInfo)
		{
			int num;
			if (cameraNameInfo != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0093;
			IL_0093:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!string.IsNullOrEmpty(cameraNameInfo.baseCamInfo.lookAtHanging.baseObjName))
					{
						num = 4;
						continue;
					}
					goto IL_0046;
				default:
					if (!string.IsNullOrEmpty(cameraNameInfo.baseCamInfo.followHanging.baseObjName))
					{
						num = 1;
						continue;
					}
					goto IL_0046;
				case 5:
					return (byte)(1) != 0;
				case 1:
					if (!(cameraNameInfo.baseCamInfo.followHanging.baseObjName.ToLower() == "null"))
					{
						num = 2;
						continue;
					}
					goto IL_0046;
				case 4:
					if (!(cameraNameInfo.baseCamInfo.lookAtHanging.baseObjName.ToLower() == "null"))
					{
						break;
					}
					goto IL_0046;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0046:
					num = 5;
					continue;
				}
				break;
			}
			goto IL_0093;
		}

		public static string GetOriCamNameFromClone(string cameraName)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(cameraName))
					{
						break;
					}
					return null;
				case 1:
					return cameraName.Split("<Clone>", (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)))[0];
				}
				num = 1;
			}
		}

		public static bool IsCamera(string cameraName)
		{
			return ((cameraName == null) ? 0 : 1) switch
			{
				0 => (byte)(0) != 0, 
				_ => cameraName.StartsWith("Cam", (StringComparison)(4)), 
			};
		}

		public static void StandardizeCamera(GameObject camera)
		{
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
					goto __obf_state_52_default;
			__obf_state_52_2:
				((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Priority = (0);
				if ((UnityEngine.Object)(((GameObject)(camera)).GetComponent<CameraController>()) == (UnityEngine.Object)(null))
				{
					goto __obf_state_52_0;
				}
				return;
			__obf_state_52_0:
				((GameObject)(camera)).AddComponent<CameraController>();
				return;
			__obf_state_52_default:
				cinemachineVirtualCamera = ((GameObject)(camera)).GetComponent<CinemachineVirtualCamera>();
				if (!(UnityEngine.Object)(cinemachineVirtualCamera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_52_2;
				}
				return;


		}

		public static CameraControllerData MakeCameraControllerData(float FOVOffset, float screenRotateOffset, float screenHorizontalOffset, float screenVerticalOffset, float circleAngleOffset, float pitchOffset, float distanceOffset, CinemachineVirtualCameraBase.BlendHint blendHint, NoiseSettings camShakeType, float camShakeAmpli, float camShakeFreq, bool customLookAtTarget, float customLookATargetDistance, Vector3 cameraPositionOffset)
		{
			return new CameraControllerData
			{
				FOVOffset = FOVOffset,
				screenRotateOffset = screenRotateOffset,
				screenHorizontalOffset = screenHorizontalOffset,
				screenVerticalOffset = screenVerticalOffset,
				circleAngleOffset = circleAngleOffset,
				pitchOffset = pitchOffset,
				distanceOffset = distanceOffset,
				blendHint = blendHint,
				cameraPositionOffset = cameraPositionOffset,
				customLookAtTarget = customLookAtTarget,
				customLookATargetDistance = customLookATargetDistance,
				camShakeType = camShakeType,
				camShakeAmpli = camShakeAmpli,
				camShakeFreq = camShakeFreq
			};
		}

		public static CameraSwitchPerformConfig MakeCameraSwitchPerformConfig(CinemachineBlendDefinition.Style blendStyle, AnimationCurve custromBlendCurve, float blendTime)
		{
			return new CameraSwitchPerformConfig
			{
				blendStyle = blendStyle,
				custromBlendCurve = custromBlendCurve,
				blendTime = blendTime
			};
		}

		public static CameraAutoPerformConfig MakeCameraAutoPerformConfig(bool useAutoPatch, float minHeight, float maxHeight, float minPatchOffset, float maxPatchOffset)
		{
			return new CameraAutoPerformConfig
			{
				autoPatch = useAutoPatch,
				minHeight = minHeight,
				maxHeight = maxHeight,
				minPatchOffset = minPatchOffset,
				maxPatchOffset = maxPatchOffset
			};
		}

		public static CameraPerformConfig MakeCameraPerformConfig(CameraControllerData cameraControllerData, CameraSwitchPerformConfig cameraSwitchPerformConfig, CameraAutoPerformConfig cameraAutoPerformConfig, HangingPerformType followPerform, HangingPerformType lookAtPerform, Vector3 followHangingOffset, Vector3 lookAtHangingOffset, float blendListHoldOnTime, bool checkSimilar)
		{
			return new CameraPerformConfig
			{
				cameraControllerData = cameraControllerData,
				cameraSwitchPerform = cameraSwitchPerformConfig,
				autoPerform = cameraAutoPerformConfig,
				followPerform = followPerform,
				lookAtPerform = lookAtPerform,
				followHangingOffset = followHangingOffset,
				lookAtHangingOffset = lookAtHangingOffset,
				blendListHoldOnTime = blendListHoldOnTime,
				checkSimilar = checkSimilar
			};
		}

		public static CameraRefTransParam TransBlendListRefItemToCameraTransParam(BlendListItemRefPerform blendListItemPerform)
		{
			CameraControllerData cameraControllerData = StoryFlowCameraTools.MakeCameraControllerData((blendListItemPerform.FOVOffset), (blendListItemPerform.screenRotateOffset), (blendListItemPerform.screenHorizontalOffset), (blendListItemPerform.screenVerticalOffset), (blendListItemPerform.circleAngleOffset), (blendListItemPerform.pitchOffset), (blendListItemPerform.distanceOffset), (CinemachineVirtualCameraBase.BlendHint)((int)blendListItemPerform.blendHint), (NoiseSettings)(blendListItemPerform.camShakeType), (blendListItemPerform.camShakeAmpli), (blendListItemPerform.camShakeFreq), ((blendListItemPerform.customLookAtTarget ? ((byte)1) : ((byte)0))) != 0, (blendListItemPerform.customLookATargetDistance), (blendListItemPerform.cameraPositionOffset));
			CameraSwitchPerformConfig cameraSwitchPerformConfig = StoryFlowCameraTools.MakeCameraSwitchPerformConfig((CinemachineBlendDefinition.Style)((int)blendListItemPerform.blendStyle), (AnimationCurve)(blendListItemPerform.customBlendCurve), (blendListItemPerform.blendTime));
			CameraAutoPerformConfig cameraAutoPerformConfig = StoryFlowCameraTools.MakeCameraAutoPerformConfig(((blendListItemPerform.autoPatch ? ((byte)1) : ((byte)0))) != 0, (blendListItemPerform.minHeight), (blendListItemPerform.maxHeight), (blendListItemPerform.minPatchOffset), (blendListItemPerform.maxPatchOffset));
			CameraPerformConfig cameraPerformConfig = StoryFlowCameraTools.MakeCameraPerformConfig((CameraControllerData)(cameraControllerData), (CameraSwitchPerformConfig)(cameraSwitchPerformConfig), (CameraAutoPerformConfig)(cameraAutoPerformConfig), (HangingPerformType)((int)blendListItemPerform.followPerform), (HangingPerformType)((int)blendListItemPerform.lookAtPerform), (blendListItemPerform.cameraPositionOffset), (blendListItemPerform.cameraPositionOffset), (blendListItemPerform.houldOnTime), (((byte)(0))) != 0);
			return new CameraRefTransParam
			{
				cam = blendListItemPerform.cam,
				cameraPerformConfig = cameraPerformConfig
			};
		}

		public static CameraIDTransParam TransBlendListIDItemToCameraTransParam(BlendListItemIDPerform blendListItemPerform)
		{
			CameraControllerData cameraControllerData = StoryFlowCameraTools.MakeCameraControllerData((blendListItemPerform.FOVOffset), (blendListItemPerform.screenRotateOffset), (blendListItemPerform.screenHorizontalOffset), (blendListItemPerform.screenVerticalOffset), (blendListItemPerform.circleAngleOffset), (blendListItemPerform.pitchOffset), (blendListItemPerform.distanceOffset), (CinemachineVirtualCameraBase.BlendHint)((int)blendListItemPerform.blendHint), (NoiseSettings)(blendListItemPerform.camShakeType), (blendListItemPerform.camShakeAmpli), (blendListItemPerform.camShakeFreq), ((blendListItemPerform.customLookAtTarget ? ((byte)1) : ((byte)0))) != 0, (blendListItemPerform.customLookATargetDistance), (blendListItemPerform.cameraPositionOffset));
			CameraSwitchPerformConfig cameraSwitchPerformConfig = StoryFlowCameraTools.MakeCameraSwitchPerformConfig((CinemachineBlendDefinition.Style)((int)blendListItemPerform.blendStyle), (AnimationCurve)(blendListItemPerform.customBlendCurve), (blendListItemPerform.blendTime));
			CameraAutoPerformConfig cameraAutoPerformConfig = StoryFlowCameraTools.MakeCameraAutoPerformConfig(((blendListItemPerform.autoPatch ? ((byte)1) : ((byte)0))) != 0, (blendListItemPerform.minHeight), (blendListItemPerform.maxHeight), (blendListItemPerform.minPatchOffset), (blendListItemPerform.maxPatchOffset));
			CameraPerformConfig cameraPerformConfig = StoryFlowCameraTools.MakeCameraPerformConfig((CameraControllerData)(cameraControllerData), (CameraSwitchPerformConfig)(cameraSwitchPerformConfig), (CameraAutoPerformConfig)(cameraAutoPerformConfig), (HangingPerformType)((int)blendListItemPerform.followPerform), (HangingPerformType)((int)blendListItemPerform.lookAtPerform), (blendListItemPerform.cameraPositionOffset), (blendListItemPerform.cameraPositionOffset), (blendListItemPerform.houldOnTime), (((byte)(0))) != 0);
			return new CameraIDTransParam
			{
				camID = blendListItemPerform.camID,
				cameraPerformConfig = cameraPerformConfig
			};
		}

		public static List<CameraRefTransParam> TransBlendListItemRefListToCameraRefTransParamList(List<BlendListItemRefPerform> blendListItemPerform)
		{
			switch (0)
			{
			default:
			{
				List<CameraRefTransParam> list = new List<CameraRefTransParam>();
				List<BlendListItemRefPerform>.Enumerator enumerator = blendListItemPerform.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return list;
							}
							break;
						}
						BlendListItemRefPerform current = enumerator.Current;
						list.Add(StoryFlowCameraTools.TransBlendListRefItemToCameraTransParam((BlendListItemRefPerform)(current)));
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
			}
			}
		}

		public static List<CameraIDTransParam> TransBlendListItemIDListToCameraIDTransParamList(List<BlendListItemIDPerform> blendListItemPerform)
		{
			switch (0)
			{
			default:
			{
				List<CameraIDTransParam> list = new List<CameraIDTransParam>();
				List<BlendListItemIDPerform>.Enumerator enumerator = blendListItemPerform.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return list;
							}
							break;
						}
						BlendListItemIDPerform current = enumerator.Current;
						list.Add(StoryFlowCameraTools.TransBlendListIDItemToCameraTransParam((BlendListItemIDPerform)(current)));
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
			}
			}
		}

		public static CameraNameInfo AnalysisCameraInfoFromName(string cameraName)
		{
			int num = 11;
			uint num2 = default;
			string[] array = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 38:
					num = ((num2 == (uint)ExprUtility.Add((-1090141718), (-1441389641))) ? 40 : 49);
					continue;
				case 49:
					num = ((num2 != (uint)ExprUtility.Add((1179592471), (600621085))) ? 25 : 29);
					continue;
				case 3:
					if (array[2] == "Offset")
					{
						num = 50;
						continue;
					}
					goto IL_0a00;
				case 25:
					if (num2 != (uint)(1796991175))
					{
						break;
					}
					num = 14;
					continue;
				case 12:
					if (!(text == "Cam9"))
					{
						break;
					}
					num = 31;
					continue;
				case 24:
					if (num2 != (uint)(1662770223))
					{
						break;
					}
					num = 12;
					continue;
				case 46:
					return StoryFlowCameraTools.MultiPersonNameInfoAnalysis((array), (StoryFlowSys.CameraType)(6));
				case 42:
					if (!(text == "Cam4"))
					{
						break;
					}
					num = 1;
					continue;
				case 16:
					return StoryFlowCameraTools.MultiPersonNameInfoAnalysis((array), (StoryFlowSys.CameraType)(3));
				case 4:
					if (!(text == "Cam6"))
					{
						break;
					}
					num = 35;
					continue;
				case 1:
					if (array.Length != 9)
					{
						return null;
					}
					num = 22;
					continue;
				case 21:
					if (array.Length == 9)
					{
						num = 34;
						continue;
					}
					return null;
				case 10:
					array = cameraName.Split("_", (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
					text = array[0];
					num2 = <PrivateImplementationDetails>.ComputeStringHash((string)(text));
					num = ((num2 <= (uint)(1746658318)) ? 33 : 6);
					continue;
				case 43:
					if (!(text == "Cam5"))
					{
						break;
					}
					num = 15;
					continue;
				case 28:
					if (array.Length != 10)
					{
						num = 47;
						continue;
					}
					goto IL_0812;
				case 30:
					num = ((num2 == (uint)(1645992604)) ? 51 : 24);
					continue;
				case 36:
					if (array.Length != 9)
					{
						return null;
					}
					num = 20;
					continue;
				case 31:
					if (array.Length != 9)
					{
						return null;
					}
					num = 13;
					continue;
				case 35:
					if (array.Length != 9)
					{
						return null;
					}
					num = 32;
					continue;
				case 33:
					num = ((num2 <= (uint)ExprUtility.Xor((-949996120), (-1535383161))) ? 30 : 2);
					continue;
				case 2:
					num = ((num2 != (uint)ExprUtility.Multiply((1664507851), (357971384))) ? 27 : 42);
					continue;
				case 19:
					if (text == "Cam10")
					{
						num = 9;
						continue;
					}
					break;
				case 29:
					if (text == "Cam0")
					{
						num = 48;
						continue;
					}
					break;
				default:
					if (!StoryFlowCameraTools.IsCamera((string)(cameraName)))
					{
						return null;
					}
					num = 10;
					continue;
				case 44:
					if (num2 == (uint)(1746658318))
					{
						num = 4;
						continue;
					}
					break;
				case 51:
					if (text == "Cam8")
					{
						num = 36;
						continue;
					}
					break;
				case 34:
					return StoryFlowCameraTools.MultiPersonNameInfoAnalysis((array), (StoryFlowSys.CameraType)(8));
				case 37:
					if (array.Length == 9)
					{
						num = 16;
						continue;
					}
					return null;
				case 22:
					return StoryFlowCameraTools.MultiPersonNameInfoAnalysis((array), (StoryFlowSys.CameraType)(5));
				case 17:
					if (array.Length == 7)
					{
						num = 3;
						continue;
					}
					goto IL_0a00;
				case 0:
					if (array.Length != 9)
					{
						return null;
					}
					num = 7;
					continue;
				case 45:
					num = ((num2 == (uint)(1813768794)) ? 26 : 5);
					continue;
				case 32:
					return StoryFlowCameraTools.MultiPersonNameInfoAnalysis((array), (StoryFlowSys.CameraType)(7));
				case 40:
					if (!(text == "Cam7"))
					{
						break;
					}
					num = 21;
					continue;
				case 8:
				{
					BaseCameraInfo baseCameraInfo2 = new BaseCameraInfo();
					baseCameraInfo2.lensID = array[1];
					baseCameraInfo2.camAngle = (CameraAngleType)Enum.Parse(typeof(CameraAngleType), array[2]);
					baseCameraInfo2.camShootingScale = StoryFlowCameraTools.ConvertStringToShootingScaleType((string)(array[3]));
					baseCameraInfo2.FOV = Convert.ToSingle(array[4]);
					baseCameraInfo2.lookAtHanging = new HangingInfoStringOffsetByName
					{
						baseObjName = array[5],
						offset = array[6],
						type = (HangingType)ExprUtility.Multiply((-1691519837), (0))
					};
					baseCameraInfo2.followHanging = new HangingInfoStringOffsetByName
					{
						baseObjName = array[7],
						offset = array[8],
						type = (HangingType)(0)
					};
					baseCameraInfo2.slotOffset = "Null";
					return new CameraNameInfo
					{
						baseCamInfo = baseCameraInfo2,
						derivativeCamInfo = null,
						camType = (CameraType)ExprUtility.Xor((-2097817526), (-2097817525))
					};
				}
				case 39:
					if (num2 == (uint)(-1813005099))
					{
						num = 19;
						continue;
					}
					break;
				case 50:
				{
					DerivativeCameraInfo derivativeCameraInfo = new DerivativeCameraInfo();
					derivativeCameraInfo.baseCamLensID = array[1].Substring(0, array[1].Length - (1));
					derivativeCameraInfo.screenXOffset = Convert.ToSingle(array[4]);
					derivativeCameraInfo.followYOffset = Convert.ToSingle(array[5]);
					derivativeCameraInfo.dutch = Convert.ToSingle(array[6]);
					return new CameraNameInfo
					{
						derivativeCamInfo = derivativeCameraInfo,
						baseCamInfo = null,
						camType = (CameraType)2
					};
				}
				case 20:
					return StoryFlowCameraTools.MultiPersonNameInfoAnalysis((array), (StoryFlowSys.CameraType)(9));
				case 26:
					if (!(text == "Cam2"))
					{
						break;
					}
					num = 37;
					continue;
				case 13:
					return StoryFlowCameraTools.MultiPersonNameInfoAnalysis((array), (StoryFlowSys.CameraType)(10));
				case 9:
					if (array.Length != 9)
					{
						return null;
					}
					num = 41;
					continue;
				case 7:
					return StoryFlowCameraTools.MultiPersonNameInfoAnalysis((array), (StoryFlowSys.CameraType)(4));
				case 18:
				{
					BaseCameraInfo baseCameraInfo = new BaseCameraInfo();
					baseCameraInfo.lensID = array[1];
					baseCameraInfo.camAngle = (CameraAngleType)(12);
					baseCameraInfo.camShootingScale = (CameraShootingScale)(4);
					baseCameraInfo.FOV = Convert.ToSingle(array[ExprUtility.Add((2018297415), (-2018297411))]);
					baseCameraInfo.lookAtHanging = new HangingInfoStringOffsetByName
					{
						baseObjName = array[5],
						offset = array[6],
						type = (HangingType)(1)
					};
					baseCameraInfo.followHanging = new HangingInfoStringOffsetByName
					{
						baseObjName = array[7],
						offset = "0",
						type = (HangingType)2
					};
					baseCameraInfo.slotOffset = array[8];
					return new CameraNameInfo
					{
						baseCamInfo = baseCameraInfo,
						derivativeCamInfo = null,
						camType = (CameraType)(0)
					};
				}
				case 5:
					num = ((num2 != (uint)ExprUtility.Multiply((-501397193), (-485919237))) ? 39 : 23);
					continue;
				case 23:
					if (text == "Cam3")
					{
						num = 0;
						continue;
					}
					break;
				case 47:
					if (array.Length != 9)
					{
						return null;
					}
					goto IL_0812;
				case 27:
					num = ((num2 == (uint)1729880699) ? 43 : 44);
					continue;
				case 6:
					num = ((num2 > (uint)ExprUtility.Multiply((210830593), (1766327751))) ? 45 : 38);
					continue;
				case 14:
					if (text == "Cam1")
					{
						num = 17;
						continue;
					}
					break;
				case 41:
					return StoryFlowCameraTools.MultiPersonNameInfoAnalysis((array), (StoryFlowSys.CameraType)(ExprUtility.Multiply((-1698596379), (-1555418321))));
				case 15:
					if (array.Length == 9)
					{
						num = 46;
						continue;
					}
					return null;
				case 48:
					{
						if (array.Length != 9)
						{
							return null;
						}
						num = 18;
						continue;
					}
					IL_0812:
					num = 8;
					continue;
					IL_0a00:
					num = 28;
					continue;
				}
				break;
			}
			return null;
		}

		private static CameraShootingScale ConvertStringToShootingScaleType(string name)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((!(name == "X")) ? 2 : 7);
					break;
				case 1:
					if (!(name == "C"))
					{
						num = 8;
						break;
					}
					return (CameraShootingScale)2;
				case 4:
					return (CameraShootingScale)(0);
				default:
					num = ((name == "A") ? 4 : 0);
					break;
				case 7:
					return (CameraShootingScale)ExprUtility.Add((2018297415), (-2018297411));
				case 8:
					if (!(name == "D"))
					{
						num = 5;
						break;
					}
					return (CameraShootingScale)3;
				case 0:
					num = ((!(name == "B")) ? 1 : 3);
					break;
				case 3:
					return (CameraShootingScale)ExprUtility.Xor((-2097817526), (-2097817525));
				case 2:
					return (CameraShootingScale)(4);
				}
			}
		}

		private static CameraNameInfo MultiPersonNameInfoAnalysis(string[] nameSplitArray, CameraType cameraType)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (nameSplitArray.Length == 9)
					{
						break;
					}
					return null;
				case 1:
					return new CameraNameInfo
					{
						baseCamInfo = new BaseCameraInfo
						{
							lensID = nameSplitArray[ExprUtility.Xor((-2097817526), (-2097817525))],
							camAngle = (CameraAngleType)Enum.Parse(typeof(CameraAngleType), nameSplitArray[2]),
							camShootingScale = StoryFlowCameraTools.ConvertStringToShootingScaleType((string)(nameSplitArray[3])),
							FOV = Convert.ToSingle(nameSplitArray[4]),
							lookAtHanging = new HangingInfoStringOffsetByName
							{
								baseObjName = nameSplitArray[5],
								offset = nameSplitArray[6],
								type = (HangingType)(1)
							},
							followHanging = new HangingInfoStringOffsetByName
							{
								baseObjName = nameSplitArray[7],
								offset = "0",
								type = (HangingType)2
							},
							slotOffset = nameSplitArray[8]
						},
						derivativeCamInfo = null,
						camType = cameraType
					};
				}
				num = 1;
			}
		}

		public static CameraType AnalysisCameraTypeFromName(string cameraName)
		{
			int num = 46;
			uint num2 = default;
			string text = default;
			string[] array = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (num2 != (uint)(-1813005099))
					{
						goto IL_079c;
					}
					num = 40;
					break;
				case 22:
					return (CameraType)ExprUtility.Xor((-2121671537), (-2121671549));
				case 33:
					num = ((num2 == (uint)(1645992604)) ? 27 : 35);
					break;
				case 24:
					num = ((num2 != (uint)(1813768794)) ? 12 : 48);
					break;
				case 21:
					return (CameraType)ExprUtility.Add((2018297415), (-2018297411));
				case 16:
					return (CameraType)(12);
				case 43:
					if (num2 != (uint)(1796991175))
					{
						goto IL_079c;
					}
					num = 30;
					break;
				case 48:
					if (!(text == "Cam2"))
					{
						goto IL_079c;
					}
					num = 15;
					break;
				case 54:
					num = ((array.Length == 9) ? 21 : 7);
					break;
				case 34:
					if (!(text == "Cam5"))
					{
						goto IL_079c;
					}
					num = 0;
					break;
				case 30:
					if (!(text == "Cam1"))
					{
						goto IL_079c;
					}
					num = 38;
					break;
				case 36:
					if (!(text == "Cam6"))
					{
						goto IL_079c;
					}
					num = 53;
					break;
				case 41:
					num = ((num2 > (uint)(1796991175)) ? 24 : 26);
					break;
				case 39:
					if (array.Length != 9)
					{
						num = 23;
						break;
					}
					return (CameraType)5;
				case 23:
					return (CameraType)(12);
				case 37:
					if (!(text == "Cam0"))
					{
						goto IL_079c;
					}
					num = 42;
					break;
				case 27:
					if (!(text == "Cam8"))
					{
						goto IL_079c;
					}
					num = 17;
					break;
				case 29:
					if (array.Length == 9)
					{
						goto IL_04cc;
					}
					num = 16;
					break;
				case 47:
					if (array.Length != 9)
					{
						num = 20;
						break;
					}
					return (CameraType)5;
				case 17:
					if (array.Length == 9)
					{
						return (CameraType)5;
					}
					num = 5;
					break;
				case 52:
					return (CameraType)(12);
				case 14:
					return (CameraType)(12);
				case 32:
					if (num2 != (uint)(1746658318))
					{
						goto IL_079c;
					}
					num = 36;
					break;
				case 26:
					num = ((num2 != (uint)ExprUtility.Add((-1090141718), (-1441389641))) ? 45 : 8);
					break;
				case 10:
					if (text == "Cam3")
					{
						num = 54;
						break;
					}
					goto IL_079c;
				case 5:
					return (CameraType)(12);
				case 9:
					return (CameraType)(1);
				case 12:
					num = ((num2 == (uint)(1830546413)) ? 10 : 11);
					break;
				default:
					num = (StoryFlowCameraTools.IsCamera((string)(cameraName)) ? 28 : 52);
					break;
				case 13:
					if (text == "Cam9")
					{
						num = 51;
						break;
					}
					goto IL_079c;
				case 35:
					if (num2 != (uint)(1662770223))
					{
						goto IL_079c;
					}
					num = 13;
					break;
				case 4:
					if (!(text == "Cam4"))
					{
						goto IL_079c;
					}
					num = 39;
					break;
				case 6:
					if (array.Length == 9)
					{
						return (CameraType)5;
					}
					num = 3;
					break;
				case 2:
					return (CameraType)(12);
				case 53:
					if (array.Length == 9)
					{
						return (CameraType)5;
					}
					num = 14;
					break;
				case 28:
					array = cameraName.Split("_", (StringSplitOptions)(0));
					text = array[ExprUtility.Multiply((-1691519837), (0))];
					num2 = <PrivateImplementationDetails>.ComputeStringHash((string)(text));
					num = ((num2 <= (uint)ExprUtility.Multiply((-255597599), (-1947523634))) ? 55 : 41);
					break;
				case 18:
					if (array.Length != 10)
					{
						num = 29;
						break;
					}
					goto IL_04cc;
				case 0:
					if (array.Length != 9)
					{
						num = 22;
						break;
					}
					return (CameraType)5;
				case 38:
					if (array.Length == 7)
					{
						num = 1;
						break;
					}
					goto IL_074b;
				case 49:
					num = ((num2 != (uint)(1713103080)) ? 44 : 4);
					break;
				case 42:
					num = ((array.Length != 9) ? 2 : 25);
					break;
				case 51:
					if (array.Length != 9)
					{
						num = 31;
						break;
					}
					return (CameraType)5;
				case 31:
					return (CameraType)(12);
				case 45:
					num = ((num2 != (uint)(1780213556)) ? 43 : 37);
					break;
				case 20:
					return (CameraType)(12);
				case 40:
					if (!(text == "Cam10"))
					{
						goto IL_079c;
					}
					num = 47;
					break;
				case 8:
					if (text == "Cam7")
					{
						num = 6;
						break;
					}
					goto IL_079c;
				case 1:
					if (array[2] == "Offset")
					{
						return (CameraType)2;
					}
					goto IL_074b;
				case 7:
					return (CameraType)ExprUtility.Xor((-2121671537), (-2121671549));
				case 3:
					return (CameraType)ExprUtility.Xor((-2121671537), (-2121671549));
				case 44:
					num = ((num2 != (uint)1729880699) ? 32 : 34);
					break;
				case 50:
					return (CameraType)(12);
				case 25:
					return (CameraType)(0);
				case 55:
					num = ((num2 <= (uint)(1662770223)) ? 33 : 49);
					break;
				case 15:
					if (array.Length != 9)
					{
						num = 50;
						break;
					}
					return (CameraType)3;
				case 19:
					{
						return (CameraType)(12);
					}
					IL_074b:
					num = 18;
					break;
					IL_04cc:
					num = 9;
					break;
					IL_079c:
					num = 19;
					break;
				}
			}
		}

		public static int GetSlotCountByCameraType(CameraType type)
		{
			int num;
			switch (type)
			{
			case CameraType.ThreePerson:
				return 3;
			case CameraType.TwoPerson:
				return 2;
			case CameraType.FourPerson:
				num = 2;
				goto IL_000b;
			case CameraType.SingleDerivative:
				num = 3;
				goto IL_000b;
			case CameraType.FivePerson:
				return 5;
			case CameraType.Null:
				num = 0;
				goto IL_000b;
			case CameraType.TenPerson:
				num = 1;
				goto IL_000b;
			default:
				num = 4;
				goto IL_000b;
			case CameraType.Nobody:
				num = 5;
				goto IL_000b;
			case CameraType.SevenPerson:
				return 7;
			case CameraType.Single:
				num = 6;
				goto IL_000b;
			case CameraType.NinePerson:
				return 9;
			case CameraType.EightPerson:
				return 8;
			case CameraType.SixPerson:
				{
					return 6;
				}
				IL_000b:
				return num switch
				{
					6 => 1, 
					5 => 0, 
					3 => 1, 
					1 => 10, 
					2 => 4, 
					4 => 0, 
					_ => ExprUtility.Multiply((-1691519837), (0)), 
				};
			}
		}

		public static int GetSlotCountByCameraName(string camName)
		{
			return StoryFlowCameraTools.GetSlotCountByCameraType((StoryFlowSys.CameraType)((int)StoryFlowCameraTools.AnalysisCameraTypeFromName((string)(camName))));
		}

		public static CameraControllerData AnalysisCameraControllerConfigFromName(string cameraName)
		{
			if (cameraName == null)
			{
				return null;
			}
			int num = 8;
			CameraControllerData cameraControllerData = default;
			CameraNameInfo cameraNameInfo = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					cameraControllerData.FOVOffset = cameraNameInfo.baseCamInfo.FOV;
					return cameraControllerData;
				case 3:
					cameraControllerData.FOVOffset = cameraNameInfo.baseCamInfo.FOV;
					return cameraControllerData;
				case 1:
					cameraControllerData.screenRotateOffset = cameraNameInfo.derivativeCamInfo.dutch;
					cameraControllerData.screenHorizontalOffset = cameraNameInfo.derivativeCamInfo.screenXOffset;
					cameraControllerData.pitchOffset = cameraNameInfo.derivativeCamInfo.followYOffset;
					return cameraControllerData;
				case 10:
					cameraControllerData.FOVOffset = cameraNameInfo.baseCamInfo.FOV;
					return cameraControllerData;
				case 7:
					cameraControllerData.FOVOffset = cameraNameInfo.baseCamInfo.FOV;
					return cameraControllerData;
				case 12:
					cameraControllerData.FOVOffset = cameraNameInfo.baseCamInfo.FOV;
					return cameraControllerData;
				case 6:
					cameraControllerData.FOVOffset = cameraNameInfo.baseCamInfo.FOV;
					return cameraControllerData;
				case 11:
					cameraControllerData.FOVOffset = cameraNameInfo.baseCamInfo.FOV;
					return cameraControllerData;
				case 2:
					cameraControllerData.FOVOffset = cameraNameInfo.baseCamInfo.FOV;
					return cameraControllerData;
				case 9:
					cameraControllerData.FOVOffset = cameraNameInfo.baseCamInfo.FOV;
					return cameraControllerData;
				case 5:
					cameraControllerData.FOVOffset = cameraNameInfo.baseCamInfo.FOV;
					return cameraControllerData;
				case 4:
					cameraControllerData.FOVOffset = cameraNameInfo.baseCamInfo.FOV;
					return cameraControllerData;
				}
				cameraControllerData = new CameraControllerData();
				cameraNameInfo = StoryFlowCameraTools.AnalysisCameraInfoFromName((string)(cameraName));
				switch (cameraNameInfo.camType)
				{
				case CameraType.ThreePerson:
					num = 4;
					break;
				case CameraType.SevenPerson:
					num = 5;
					break;
				case CameraType.TwoPerson:
					num = 0;
					break;
				case CameraType.SixPerson:
					num = 2;
					break;
				case CameraType.SingleDerivative:
					num = 1;
					break;
				case CameraType.Nobody:
					num = 10;
					break;
				case CameraType.Single:
					num = 6;
					break;
				case CameraType.NinePerson:
					num = 12;
					break;
				case CameraType.EightPerson:
					num = 11;
					break;
				case CameraType.TenPerson:
					num = 3;
					break;
				case CameraType.FourPerson:
					num = 7;
					break;
				case CameraType.FivePerson:
					num = 9;
					break;
				default:
					return null;
				}
			}
		}

		public static string GetCameraLensID(string cameraName)
		{
			int num = 28;
			string text = default;
			string[] array = default;
			uint num2 = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					if (!(text == "Cam9"))
					{
						break;
					}
					num = 30;
					continue;
				case 26:
					if (array.Length == 9)
					{
						num = 14;
						continue;
					}
					return null;
				case 14:
					return array[1];
				case 47:
					return array[ExprUtility.Xor((-2097817526), (-2097817525))];
				case 48:
					num = ((num2 == (uint)(1780213556)) ? 35 : 36);
					continue;
				case 31:
					if (array.Length == 9)
					{
						num = 3;
						continue;
					}
					return null;
				case 22:
					if (num2 != (uint)(1746658318))
					{
						break;
					}
					num = 18;
					continue;
				case 24:
					if (array.Length == 9)
					{
						goto IL_014f;
					}
					return null;
				case 9:
					if (array[2] == "Offset")
					{
						num = 46;
						continue;
					}
					goto IL_04dd;
				case 12:
					if (array.Length == 9)
					{
						num = 6;
						continue;
					}
					return null;
				case 10:
					if (!(text == "Cam1"))
					{
						break;
					}
					num = 11;
					continue;
				case 36:
					if (num2 != (uint)(1796991175))
					{
						break;
					}
					num = 10;
					continue;
				case 3:
					return array[1];
				case 46:
					return array[1];
				case 1:
					return array[1];
				case 27:
					if (array.Length != 9)
					{
						return null;
					}
					num = 1;
					continue;
				case 5:
					if (text == "Cam2")
					{
						num = 29;
						continue;
					}
					break;
				case 49:
					if (num2 == (uint)(1662770223))
					{
						num = 17;
						continue;
					}
					break;
				case 19:
					if (!(text == "Cam4"))
					{
						break;
					}
					num = 27;
					continue;
				case 15:
					return array[1];
				case 23:
					return array[1];
				case 42:
					return array[1];
				case 0:
					array = cameraName.Split("_", (StringSplitOptions)(0));
					text = array[0];
					num2 = <PrivateImplementationDetails>.ComputeStringHash((string)(text));
					num = ((num2 > (uint)(1746658318)) ? 33 : 45);
					continue;
				case 8:
					return array[1];
				case 39:
					if (text == "Cam3")
					{
						num = 26;
						continue;
					}
					break;
				case 16:
					if (array.Length == 9)
					{
						num = 51;
						continue;
					}
					return null;
				case 50:
					if (!(text == "Cam7"))
					{
						break;
					}
					num = 12;
					continue;
				case 32:
					num = ((num2 != (uint)(1645992604)) ? 49 : 40);
					continue;
				case 45:
					num = ((num2 > (uint)ExprUtility.Xor((-949996120), (-1535383161))) ? 34 : 32);
					continue;
				case 37:
					num = ((num2 != (uint)ExprUtility.Multiply((-606377203), (1396397378))) ? 25 : 5);
					continue;
				case 2:
					return array[1];
				case 21:
					num = ((num2 == (uint)(1763435937)) ? 50 : 48);
					continue;
				case 51:
					return array[1];
				case 38:
					if (array.Length == 9)
					{
						num = 23;
						continue;
					}
					return null;
				case 43:
					if (text == "Cam5")
					{
						num = 4;
						continue;
					}
					break;
				case 41:
					if (array.Length != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 24;
						continue;
					}
					goto IL_014f;
				case 4:
					if (array.Length != 9)
					{
						return null;
					}
					num = 15;
					continue;
				case 44:
					if (num2 == (uint)(-1813005099))
					{
						num = 20;
						continue;
					}
					break;
				case 18:
					if (text == "Cam6")
					{
						num = 7;
						continue;
					}
					break;
				case 6:
					return array[ExprUtility.Xor((-2097817526), (-2097817525))];
				case 33:
					num = ((num2 <= (uint)(1796991175)) ? 21 : 37);
					continue;
				case 13:
					num = ((num2 != (uint)1729880699) ? 22 : 43);
					continue;
				case 29:
					if (array.Length == 9)
					{
						num = 42;
						continue;
					}
					return null;
				case 25:
					num = ((num2 == (uint)ExprUtility.Multiply((-501397193), (-485919237))) ? 39 : 44);
					continue;
				case 20:
					if (text == "Cam10")
					{
						num = 38;
						continue;
					}
					break;
				case 35:
					if (text == "Cam0")
					{
						num = 16;
						continue;
					}
					break;
				case 30:
					if (array.Length != 9)
					{
						return null;
					}
					num = 47;
					continue;
				case 40:
					if (!(text == "Cam8"))
					{
						break;
					}
					num = 31;
					continue;
				case 11:
					if (array.Length == 7)
					{
						num = 9;
						continue;
					}
					goto IL_04dd;
				case 34:
					num = ((num2 != (uint)(1713103080)) ? 13 : 19);
					continue;
				case 7:
					if (array.Length == 9)
					{
						num = 8;
						continue;
					}
					return null;
				default:
					{
						if (!StoryFlowCameraTools.IsCamera((string)(cameraName)))
						{
							return null;
						}
						num = 0;
						continue;
					}
					IL_04dd:
					num = 41;
					continue;
					IL_014f:
					num = 2;
					continue;
				}
				break;
			}
			return null;
		}

		public static CinemachineVirtualCamera GetLivedVirturalCamera(CinemachineBrain brain)
		{
			int num = 6;
			int num2 = default;
			CinemachineBlendListCamera.Instruction instruction = default;
			CinemachineBlendListCamera.Instruction[] instructions = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if ((UnityEngine.Object)(((GameObject)(((ICinemachineCamera)(((CinemachineBrain)(brain)).ActiveVirtualCamera)).VirtualCameraGameObject)).GetComponent<CinemachineBlendListCamera>()) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_023c;
				case 7:
					return ((GameObject)(((ICinemachineCamera)(((CinemachineBrain)(brain)).ActiveVirtualCamera)).VirtualCameraGameObject)).GetComponent<CinemachineVirtualCamera>();
				case 4:
					return ((GameObject)(((UnityEngine.Component)(instruction.m_VirtualCamera)).gameObject)).GetComponent<CinemachineVirtualCamera>();
				case 5:
					instructions = ((GameObject)(((ICinemachineCamera)(((CinemachineBrain)(brain)).ActiveVirtualCamera)).VirtualCameraGameObject)).GetComponent<CinemachineBlendListCamera>().m_Instructions;
					num2 = 0;
					goto IL_023c;
				case 2:
					if (((CinemachineBrain)(brain)).ActiveVirtualCamera != null)
					{
						num = 11;
						continue;
					}
					break;
				case 3:
					if ((UnityEngine.Object)(((GameObject)(((UnityEngine.Component)(instruction.m_VirtualCamera)).gameObject)).GetComponent<CinemachineVirtualCamera>()) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					goto IL_0252;
				case 11:
					num = ((UnityEngine.Object)(((GameObject)(((ICinemachineCamera)(((CinemachineBrain)(brain)).ActiveVirtualCamera)).VirtualCameraGameObject)).GetComponent<CinemachineVirtualCamera>()) != (UnityEngine.Object)(null) ? 7 : 10);
					continue;
				default:
					if ((UnityEngine.Object)(brain) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					if ((UnityEngine.Object)(((UnityEngine.Component)(instruction.m_VirtualCamera)).gameObject) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					goto IL_0252;
				case 8:
					instruction = instructions[num2];
					if (((CinemachineBrain)(brain)).IsLive((ICinemachineCamera)(instruction.m_VirtualCamera), (((byte)(1))) != 0))
					{
						num = 0;
						continue;
					}
					goto IL_0252;
				case 9:
					{
						if (num2 < instructions.Length)
						{
							num = 8;
							continue;
						}
						break;
					}
					IL_023c:
					num = 9;
					continue;
					IL_0252:
					num = 1;
					continue;
				}
				break;
			}
			return null;
		}
	}
}
