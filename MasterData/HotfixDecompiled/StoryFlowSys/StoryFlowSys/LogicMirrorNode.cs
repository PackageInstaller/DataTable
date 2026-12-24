namespace StoryFlowSys
{
	[ExecuteAlways]
	public class LogicMirrorNode : LogicAnimBaseNode
	{
		public AnimationScriptPlayable MirrorPlayable;

		private MirrorPoseJob _job;

		private readonly MirrorBoneSet _bones;

		private bool _isMirror;

		private bool _resolveWarned;

		public LogicMirrorNode(LogicAnimOutputNode outputNode, MirrorBoneSet bones)
		{
			OwnerOutput = outputNode;
			((LogicAnimBaseNode)(this)).Description = (NodeDescription)(new NodeDescription(LogicNodeType.AnimMirrorNode));
			Children = new List<LogicAnimBaseNode> { null };
			_bones = bones;
		}

		public void SetChildNode(LogicAnimBaseNode child)
		{
			((LogicAnimBaseNode)(this)).AddChild((LogicAnimBaseNode)(child), (0));
		}

		public unsafe void SetMirror(bool isMirror)
		{
			if (_isMirror != isMirror)
			{
				_isMirror = isMirror;
				_job.mirrorEnabled = isMirror;
				if ((MirrorPlayable).IsValid())
				{
					((AnimationScriptPlayable*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref MirrorPlayable)))->SetJobData((_job));
				}
				((LogicAnimBaseNode)(this)).MarkDirty();
			}
		}

		public bool GetMirror()
		{
			return _isMirror;
		}

		protected override void DoMove(float deltaTime)
		{
		}

		protected unsafe override bool DoBind(LogicAnimOutputNode outputNode)
		{
			PlayableGraph playableGraph = ((LogicAnimOutputNode)(outputNode)).Graph;
			if (!((PlayableGraph*)((nint)(&playableGraph)))->IsValid() || ((LogicAnimBaseNode)(this)).Description == null)
			{
				return false;
			}
			if (Parent == null)
			{
				return false;
			}
			_job = ((LogicMirrorNode)(this)).BuildJob((LogicAnimOutputNode)(outputNode));
			MirrorPlayable = StoryFlowAnimFuncManager.CreateMirrorNode((((LogicAnimOutputNode)(outputNode)).Graph), (_job));
			((LogicAnimBaseNode)(this)).RefreshNodeNameToOutput();
			switch (((LogicAnimBaseNode)(Parent)).Description.NodeType)
			{
			case LogicNodeType.OutputNode:
				if (!(Parent is LogicAnimOutputNode logicAnimOutputNode))
				{
					return false;
				}
				(((LogicAnimOutputNode)(logicAnimOutputNode)).Output).SetSourcePlayable((MirrorPlayable));
				break;
			case LogicNodeType.AnimLayerMixerNode:
				if (!(Parent is LogicAnimLayerMixerNode logicAnimLayerMixerNode) || !(logicAnimLayerMixerNode.LayerMixerPlayable).IsValid())
				{
					return false;
				}
				StoryFlowAnimFuncManager.ConnectMirrorNodeToLayerMixer((((LogicAnimOutputNode)(outputNode)).Graph), (logicAnimLayerMixerNode.LayerMixerPlayable), (MirrorPlayable), (((LogicAnimBaseNode)(this)).LayerIndex));
				StoryFlowAnimFuncManager.SetLayerMixerLayerAddictive((logicAnimLayerMixerNode.LayerMixerPlayable), (((LogicAnimBaseNode)(this)).LayerIndex), ((((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).IsAdditive ? ((byte)1) : ((byte)0))) != 0);
				if ((UnityEngine.Object)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Mask) != (UnityEngine.Object)(null))
				{
					StoryFlowAnimFuncManager.SetLayerMixerLayerAvatarMask((logicAnimLayerMixerNode.LayerMixerPlayable), (((LogicAnimBaseNode)(this)).LayerIndex), (AvatarMask)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Mask));
				}
				break;
			case LogicNodeType.AnimMixerNode:
				if (!(Parent is LogicAnimMixerNode logicAnimMixerNode) || !(logicAnimMixerNode.MixerPlayable).IsValid())
				{
					return false;
				}
				StoryFlowAnimFuncManager.ConnectMirrorNodeToMixer((((LogicAnimOutputNode)(outputNode)).Graph), (logicAnimMixerNode.MixerPlayable), (MirrorPlayable), (((LogicAnimBaseNode)(this)).LayerIndex));
				break;
			default:
				return false;
			}
			return true;
		}

		protected unsafe override bool DoUnBind(LogicAnimOutputNode outputNode)
		{
			PlayableGraph playableGraph = ((LogicAnimOutputNode)(outputNode)).Graph;
			if (!((PlayableGraph*)((nint)(&playableGraph)))->IsValid())
			{
				return false;
			}
			if (Parent == null)
			{
				return false;
			}
			switch (((LogicAnimBaseNode)(Parent)).Description.NodeType)
			{
			case LogicNodeType.AnimLayerMixerNode:
				if (!(Parent is LogicAnimLayerMixerNode logicAnimLayerMixerNode) || !(logicAnimLayerMixerNode.LayerMixerPlayable).IsValid())
				{
					return false;
				}
				StoryFlowAnimFuncManager.DisconnectLayerMixerLayer((((LogicAnimOutputNode)(outputNode)).Graph), (logicAnimLayerMixerNode.LayerMixerPlayable), (((LogicAnimBaseNode)(this)).LayerIndex));
				break;
			case LogicNodeType.AnimMixerNode:
				if (!(Parent is LogicAnimMixerNode logicAnimMixerNode) || !(logicAnimMixerNode.MixerPlayable).IsValid())
				{
					return false;
				}
				StoryFlowAnimFuncManager.DisconnectMixerLayer((((LogicAnimOutputNode)(outputNode)).Graph), (logicAnimMixerNode.MixerPlayable), (((LogicAnimBaseNode)(this)).LayerIndex));
				break;
			default:
				return false;
			case LogicNodeType.OutputNode:
				break;
			}
			if ((MirrorPlayable).IsValid())
			{
				((LogicAnimBaseNode)(this)).RemoveNodeNameFromOutput();
				StoryFlowAnimFuncManager.DestoryNode((((LogicAnimOutputNode)(outputNode)).Graph), ((Playable)(MirrorPlayable)));
			}
			((MirrorPoseJob*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _job)))->DisposeBuffers();
			return true;
		}

		protected override bool DoCast(LogicAnimOutputNode outputNode)
		{
			return true;
		}

		protected unsafe override void DoDestroy()
		{
			((LogicAnimBaseNode)(this)).DoDestroy();
			if ((MirrorPlayable).IsValid())
			{
				(MirrorPlayable).Destroy();
			}
			((MirrorPoseJob*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _job)))->DisposeBuffers();
		}

		protected unsafe override PlayableHandle GetPlayableHandleOrDefault()
		{
			if (!(MirrorPlayable).IsValid())
			{
				return default;
			}
			return ((AnimationScriptPlayable*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref MirrorPlayable)))->GetHandle();
		}

		public override bool IsValid()
		{
			if (((LogicAnimBaseNode)(this)).IsValid())
			{
				if (Children != null && Children.Count == 1 && Children[0] != null && ((LogicAnimBaseNode)(this)).LayerIndex >= 0)
				{
					return (MirrorPlayable).IsValid();
				}
				return false;
			}
			return false;
		}

		private unsafe MirrorPoseJob BuildJob(LogicAnimOutputNode outputNode)
		{
			((MirrorPoseJob*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _job)))->DisposeBuffers();
			AnimMirrorTable table = _bones.Table;
			IReadOnlyList<Transform> sources = _bones.Sources;
			IReadOnlyList<Transform> targets = _bones.Targets;
			MirrorPoseJob result = new MirrorPoseJob
			{
				mirrorEnabled = _isMirror,
				rootFlipAxis = (int)((UnityEngine.Object)(table) != (UnityEngine.Object)(null) ? table.rootMotionFlipAxis : MirrorFlipAxis.X)
			};
			if (sources.Count == 0)
			{
				if (!_resolveWarned && (UnityEngine.Object)(table) != (UnityEngine.Object)(null) && table.entries != null && table.entries.Count > 0)
				{
					_resolveWarned = true;
					StoryDebug.LogWarning((string)("[LogicMirrorNode] mirror table has entries but no bone resolved, mirror is passthrough"), ((0)) != 0);
				}
				return result;
			}
			Animator animator = ((LogicAnimOutputNode)(outputNode)).Animator;
			if ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
			{
				return result;
			}
			int count = sources.Count;
			NativeArray<TransformStreamHandle> sourceBones = new NativeArray<TransformStreamHandle>(count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			for (int i = 0; i < count; i++)
			{
				(*(NativeArray<TransformStreamHandle>*)((nint)(&sourceBones)))[(i)] = (((Animator)(animator)).BindStreamTransform((Transform)(sources[i])));
			}
			NativeArray<TransformStreamHandle> targetBones = new NativeArray<TransformStreamHandle>(targets.Count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			for (int j = 0; j < targets.Count; j++)
			{
				(*(NativeArray<TransformStreamHandle>*)((nint)(&targetBones)))[(j)] = (((Animator)(animator)).BindStreamTransform((Transform)(targets[j])));
			}
			result.sourceBones = sourceBones;
			result.targetBones = targetBones;
			result.rootBone = ((Animator)(animator)).BindStreamTransform((Transform)(((UnityEngine.Component)(animator)).transform));
			result.boneBasisCorrection = MirrorPoseUtility.GetBoneBasisCorrection((MirrorFlipAxis)((int)((UnityEngine.Object)(table) != (UnityEngine.Object)(null) ? table.boneReflectionAxis : MirrorFlipAxis.Z)));
			result.targetWriteOrder = LogicMirrorNode.BuildTargetWriteOrder((IReadOnlyList<Transform>)(targets));
			result.rotationBuffer = new NativeArray<Quaternion>(count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			result.positionBuffer = new NativeArray<Vector3>(count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			return result;
		}

		private unsafe static NativeArray<int> BuildTargetWriteOrder(IReadOnlyList<Transform> targetBones)
		{
			int[] array = new int[targetBones.Count];
			int[] depths = new int[targetBones.Count];
			for (int i = 0; i < targetBones.Count; i++)
			{
				array[i] = i;
				depths[i] = LogicMirrorNode.GetHierarchyDepth((Transform)(targetBones[i]));
			}
			Array.Sort(array, (int left, int right) =>
			{
				int num2 = depths[left].CompareTo(depths[right]);
				return (num2 == 0) ? left.CompareTo(right) : num2;
			});
			NativeArray<int> result = new NativeArray<int>(array.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			for (int num = 0; num < array.Length; num++)
			{
				(*(NativeArray<int>*)((nint)(&result)))[(num)] = (array[num]);
			}
			return result;
		}

		private static int GetHierarchyDepth(Transform bone)
		{
			int num = 0;
			Transform transform = ((Transform)(bone)).parent;
			while ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
			{
				num++;
				transform = ((Transform)(transform)).parent;
			}
			return num;
		}
	}
}
