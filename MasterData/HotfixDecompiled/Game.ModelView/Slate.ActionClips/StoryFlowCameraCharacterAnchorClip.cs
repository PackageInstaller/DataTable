namespace Slate.ActionClips
{
	[Name("StoryFlow 角色挂点镜头Clip")]
	[Description("通过角色 Follow/LookAt 挂点和偏移参数驱动 Cinemachine 虚拟镜头，可与其它镜头重叠混合；支持六型运镜（双态混合推进）与多人组镜头（LookAt 挂点组 + Follow 场景固定点）。")]
	[Attachable(new System.Type[] { typeof(StoryFlowCameraTrack) })]
	[Category("StoryFlow 序列器")]
	public sealed class StoryFlowCameraCharacterAnchorClip : StoryFlowCameraOffsetClipBase
	{
		[UnityEngine.Header("挂点配置")]
		[Tooltip("单人镜头：Follow/LookAt 各一个角色挂点。多人组镜头（旧 Cam2-10）：LookAt 为挂点成员组（聚合 TargetGroup），Follow 为场景固定点。切换只切换视图与求值分支，两侧配置数据均保留。")]
		public StoryFlowCameraAnchorClipMode cameraMode;

		[InspectorName("Follow 挂点")]
		public StoryFlowCameraAnchorData followAnchor;

		[InspectorName("LookAt 挂点")]
		public StoryFlowCameraAnchorData lookAtAnchor;

		[Tooltip("多人组镜头的 LookAt 成员（每个成员即一个角色挂点；旧版 Gp{挂点}#{槽位}({偏移}) 串的成员）")]
		public List<StoryFlowCameraAnchorData> lookAtMembers = new List<StoryFlowCameraAnchorData>();

		[Tooltip("多人组镜头的 Follow 固定点（场景挂点空间局部位姿，运行时按站位 Clip 声明的场景挂点换算）")]
		public StoryFlowCameraFixedPointData followFixedPoint = StoryFlowCameraFixedPointData.Default;

		[Tooltip("基础 Follow 偏移（旧镜头 prefab 的 Transposer.m_FollowOffset；环绕/俯仰/距离以此为基准）")]
		[InspectorName("基础 Follow 偏移")]
		public Vector3 baseFollowOffset;

		[Tooltip("基础 Dutch（旧镜头 prefab 的 m_Lens.Dutch；0 = 沿用托管 VCam 值）")]
		[InspectorName("基础 Dutch")]
		public float baseDutch;

		[Tooltip("基础屏幕水平基准（旧镜头 prefab 的 Composer.m_ScreenX）")]
		[InspectorName("基础屏幕水平基准")]
		public float baseScreenX = 1671585825;

		[Tooltip("基础屏幕垂直基准（旧镜头 prefab 的 Composer.m_ScreenY）")]
		[InspectorName("基础屏幕垂直基准")]
		public float baseScreenY = 1671585825;

		[HideInInspector]
		public bool customLookAtTarget;

		[UnityEngine.Header("运镜")]
		public bool useCamMove;

		public StoryFlowCameraMoveBlendStyle camMoveBlendStyle = (StoryFlowCameraMoveBlendStyle)3;

		public AnimationCurve camMoveCustomBlendCurve;

		[Min(0.0001f)]
		public float camMoveTime = 1908845755;

		public bool camMoveReverse;

		public StoryFlowCameraMoveType camMoveType;

		public float camMoveZoomDistance;

		public float camMovePanHorizontal;

		public float camMovePanVertical;

		public float camMovePanRoll;

		public float camMoveTrackHorizontal;

		public float camMoveTrackVertical;

		public float camMoveCircleAngle;

		public float camHitchcock;

		[UnityEngine.Header("自动化俯仰")]
		public bool autoPatch;

		public float minHeight = 290790375;

		public float maxHeight = 960791609;

		public float minPatchOffset;

		public float maxPatchOffset = 1657413863;

		public override string info
		{
			get
			{
				object obj = default;
				string text = default;
								goto __obf_state_670_default;
				__obf_state_670_default:
					obj = ((cameraMode != (StoryFlowCameraAnchorClipMode)(1)) ? "角色挂点镜头" : "角色挂点镜头（组）");
					goto __obf_state_670_1;
				__obf_state_670_1:
					text = (string)obj;
					if (!useCamMove)
					{
						return text;
					}
					goto __obf_state_670_0;
				__obf_state_670_0:
					return StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(text), (string)("（运镜）"));


			}
		}

		public override bool isValid
		{
			get
			{
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 2:
						num = ((cameraMode != (StoryFlowCameraAnchorClipMode)ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 0);
						break;
					case 1:
						return (byte)(0) != 0;
					default:
						num = ((((Slate.ActionClip)(this)).root == null) ? 1 : 2);
						break;
					case 0:
						num = ((lookAtMembers != null) ? 4 : 6);
						break;
					case 6:
						return (byte)(0) != 0;
					case 4:
						return lookAtMembers.Count > 0;
					case 3:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
				}
			}
		}

		public override StoryFlowCameraClipState CreateCameraState(float localTime, float weight, float blendDuration, int order)
		{
			int num = 2;
			ref StoryFlowCharacterAnchorCameraData reference3 = default;
			StoryFlowCharacterAnchorCameraData characterAnchorData = default;
			ref StoryFlowCharacterAnchorCameraData reference = default;
			object lookAtGroupMembers = default;
			while (true)
			{
				ref StoryFlowCharacterAnchorCameraData reference4;
				ref StoryFlowCharacterAnchorCameraData reference2;
				object obj;
				switch (num)
				{
				case 6:
					if (useCamMove)
					{
						num = 5;
						break;
					}
					goto IL_0136;
				case 1:
					reference4 = ref reference3;
					if (lookAtMembers.Count <= 0)
					{
						goto IL_0191;
					}
					reference3 = ref reference4;
					num = 7;
					break;
				case 8:
					characterAnchorData.lookAtTargetMode = (StoryFlowCameraTargetMode)ExprUtility.Xor((-2097817526), (-2097817525));
					characterAnchorData.followTargetMode = (StoryFlowCameraTargetMode)2;
					reference4 = ref characterAnchorData;
					if (lookAtMembers != null)
					{
						reference3 = ref reference4;
						num = 1;
						break;
					}
					goto IL_0191;
				default:
					characterAnchorData = ((StoryFlowCameraOffsetClipBase)(this)).CreateCharacterAnchorCameraData((followAnchor), (lookAtAnchor), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					characterAnchorData.baseFollowOffset = baseFollowOffset;
					characterAnchorData.baseDutch = baseDutch;
					characterAnchorData.baseScreenX = baseScreenX;
					characterAnchorData.baseScreenY = baseScreenY;
					if (cameraMode == (StoryFlowCameraAnchorClipMode)(1))
					{
						num = 8;
						break;
					}
					goto IL_011c;
				case 0:
					reference2 = ref reference3;
					obj = null;
					goto IL_01a9;
				case 5:
					characterAnchorData.move = ((StoryFlowCameraCharacterAnchorClip)(this)).BuildMoveData();
					goto IL_0136;
				case 7:
					reference2 = ref reference3;
					obj = lookAtMembers.ToArray();
					goto IL_01a9;
				case 4:
					reference.lookAtGroupMembers = (StoryFlowCameraAnchorData[])lookAtGroupMembers;
					characterAnchorData.followFixedPoint = followFixedPoint;
					goto IL_011c;
				case 3:
					{
						return new StoryFlowCameraClipState(((StoryFlowBlendableDirectorActionClip)(this)).CreateClipIdentity(), ((Slate.ActionClip)(this)).info, (StoryFlowCameraClipKind)3, weight, order, localTime, blendDuration, ((StoryFlowCameraClipBase)(this)).IsBlendInActive((localTime)), null, StoryFlowCameraPoseData.Default, characterAnchorData, nearClipPlane, farClipPlane);
					}
					IL_01a9:
					lookAtGroupMembers = obj;
					reference = ref reference2;
					num = 4;
					break;
					IL_0136:
					num = 3;
					break;
					IL_011c:
					num = 6;
					break;
					IL_0191:
					reference3 = ref reference4;
					num = 0;
					break;
				}
			}
		}

		private StoryFlowCameraMoveData BuildMoveData()
		{
			int num = 3;
			ref StoryFlowCameraMoveData reference3 = default;
			StoryFlowCameraOffsetSet storyFlowCameraOffsetSet3 = default;
			ref StoryFlowCameraMoveData reference4 = default;
			StoryFlowCameraOffsetSet baseOffsets = default;
			bool flag = default;
			ref StoryFlowCameraMoveData reference6 = default;
			StoryFlowCameraMoveData result = default;
			StoryFlowCameraOffsetSet storyFlowCameraOffsetSet2 = default;
			ref StoryFlowCameraMoveData reference = default;
			StoryFlowCameraOffsetSet toOffsets = default;
			while (true)
			{
				ref StoryFlowCameraMoveData reference2;
				StoryFlowCameraOffsetSet storyFlowCameraOffsetSet;
				ref StoryFlowCameraMoveData reference5;
				StoryFlowCameraOffsetSet storyFlowCameraOffsetSet4;
				switch (num)
				{
				case 4:
					reference2 = ref reference3;
					storyFlowCameraOffsetSet = storyFlowCameraOffsetSet3;
					goto IL_0107;
				case 6:
					reference4.baseOffsets = baseOffsets;
					if (!flag)
					{
						reference6 = ref result;
						num = 1;
					}
					else
					{
						reference6 = ref result;
						num = 0;
					}
					continue;
				case 1:
					reference5 = ref reference6;
					storyFlowCameraOffsetSet4 = storyFlowCameraOffsetSet2;
					goto IL_0133;
				case 0:
					reference5 = ref reference6;
					storyFlowCameraOffsetSet4 = storyFlowCameraOffsetSet3;
					goto IL_0133;
				case 5:
					reference2 = ref reference3;
					storyFlowCameraOffsetSet = storyFlowCameraOffsetSet2;
					goto IL_0107;
				case 2:
					{
						reference.toOffsets = toOffsets;
						return result;
					}
					IL_0107:
					baseOffsets = storyFlowCameraOffsetSet;
					reference4 = ref reference2;
					num = 6;
					continue;
					IL_0133:
					toOffsets = storyFlowCameraOffsetSet4;
					reference = ref reference5;
					num = 2;
					continue;
				}
				storyFlowCameraOffsetSet3 = ((StoryFlowCameraCharacterAnchorClip)(this)).CaptureOffsetSet();
				storyFlowCameraOffsetSet2 = ((StoryFlowCameraCharacterAnchorClip)(this)).ApplyMoveToOffsetSet((storyFlowCameraOffsetSet3));
				flag = camMoveReverse;
				result = new StoryFlowCameraMoveData
				{
					enabled = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
					duration = Mathf.Max((240918158), (camMoveTime)),
					weightCurve = StoryFlowCameraBlendCurveUtility.BuildCurve((StoryFlowCameraMoveBlendStyle)((int)camMoveBlendStyle), (AnimationCurve)(camMoveCustomBlendCurve))
				};
				if (!flag)
				{
					reference3 = ref result;
					num = 4;
				}
				else
				{
					reference3 = ref result;
					num = 5;
				}
			}
		}

		private StoryFlowCameraOffsetSet CaptureOffsetSet()
		{
			return new StoryFlowCameraOffsetSet
			{
				fovOffset = fovOffset,
				dutchOffset = dutchOffset,
				screenXOffset = screenXOffset,
				screenYOffset = screenYOffset,
				circleAngleOffset = circleAngleOffset,
				pitchOffset = pitchOffset,
				distanceOffset = distanceOffset,
				cameraPositionOffset = cameraPositionOffset,
				blendHint = blendHint
			};
		}

		private StoryFlowCameraOffsetSet ApplyMoveToOffsetSet(StoryFlowCameraOffsetSet source)
		{
			int num = 4;
			StoryFlowCameraOffsetSet result = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					result.screenXOffset += camMovePanHorizontal;
					ref float reference2 = ref result.screenYOffset;
					reference2 = ExprUtility.Add((reference2), (camMovePanVertical));
					result.dutchOffset += camMovePanRoll;
					break;
				}
				case 3:
					result.cameraPositionOffset.x += camMoveTrackHorizontal;
					result.cameraPositionOffset.y += camMoveTrackVertical;
					break;
				case 1:
					result.distanceOffset += camMoveZoomDistance;
					break;
				default:
					result = source;
					switch (camMoveType)
					{
					case StoryFlowCameraMoveType.Track:
						num = 3;
						continue;
					case StoryFlowCameraMoveType.Circle:
						num = 6;
						continue;
					case StoryFlowCameraMoveType.ZoomOut:
						num = 1;
						continue;
					case StoryFlowCameraMoveType.Pan:
						num = 0;
						continue;
					case StoryFlowCameraMoveType.Hitchcock:
						num = 2;
						continue;
					case StoryFlowCameraMoveType.ZoomIn:
						num = 5;
						continue;
					}
					break;
				case 2:
					result.fovOffset += camHitchcock;
					break;
				case 6:
					result.circleAngleOffset += camMoveCircleAngle;
					result.blendHint = (StoryFlowCameraBlendHint)2;
					break;
				case 5:
				{
					ref float reference = ref result.distanceOffset;
					reference = ExprUtility.Subtract((reference), (camMoveZoomDistance));
					break;
				}
				}
				break;
			}
			return result;
		}
	}
}
