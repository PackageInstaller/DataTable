namespace StoryFlowSys
{
	[ExecuteAlways]
	public class LogicAnimControllerNode : LogicAnimBaseNode
	{
		public AnimatorControllerPlayable ControllerPlayable;

		private float _playTime;

		public float ClipPlayTime { get; private set; }

		public bool IsPause { get; private set; }

		public LogicAnimControllerNode(LogicAnimOutputNode outputNode, RuntimeAnimatorController baseController, string controllerStateName = "Base Layer.Clip", int controllerLayer = 0, string controllerTempClipName = "TempClip", string controllerTimeParamName = "MotionTime", string controllerMirrorParamName = "Mirror")
		{
			OwnerOutput = outputNode;
			((LogicAnimBaseNode)(this)).Description = (NodeDescription)(new NodeDescription(LogicNodeType.AnimatorControllerNode, baseController, controllerStateName, controllerLayer, controllerTempClipName, controllerTimeParamName, controllerMirrorParamName, null));
			Children = null;
		}

		public void SetAnimationClip(AnimationClip clip)
		{
			if (!(UnityEngine.Object)(clip) == (UnityEngine.Object)(null) && ((LogicAnimBaseNode)(this)).Description != null && ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg != null)
			{
				((ControllerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg)).SetAnimationClip((AnimationClip)(clip));
				((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.StartTime = 0f;
				((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.EndTime = ((AnimationClip)(clip)).length;
				((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.IsLoop = false;
				((LogicAnimControllerNode)(this)).SetMirror(((0)) != 0);
				_playTime = 0f;
				((LogicAnimBaseNode)(this)).MarkDirty();
			}
		}

		public void SetAnimationClip(AnimationClip clip, float startTime, float endTime)
		{
			if (!(UnityEngine.Object)(clip) == (UnityEngine.Object)(null) && ((LogicAnimBaseNode)(this)).Description != null && ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg != null)
			{
				((ControllerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg)).SetAnimationClip((AnimationClip)(clip));
				((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.StartTime = Mathf.Clamp((startTime), (0f), (((AnimationClip)(clip)).length));
				((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.EndTime = Mathf.Clamp((endTime), (((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.StartTime), (((AnimationClip)(clip)).length));
				((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.IsLoop = false;
				((LogicAnimControllerNode)(this)).SetMirror(((0)) != 0);
				_playTime = 0f;
				((LogicAnimBaseNode)(this)).MarkDirty();
			}
		}

		public void SetAnimationClip(AnimationClip clip, float startTime, float endTime, bool isLoop, bool isMirror)
		{
			if (!(UnityEngine.Object)(clip) == (UnityEngine.Object)(null) && ((LogicAnimBaseNode)(this)).Description != null && ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg != null)
			{
				((ControllerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg)).SetAnimationClip((AnimationClip)(clip));
				((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.StartTime = Mathf.Clamp((startTime), (0f), (((AnimationClip)(clip)).length));
				((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.EndTime = Mathf.Clamp((endTime), (((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.StartTime), (((AnimationClip)(clip)).length));
				((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.IsLoop = isLoop;
				((LogicAnimControllerNode)(this)).SetMirror(((isMirror ? ((byte)1) : ((byte)0))) != 0);
				_playTime = 0f;
				((LogicAnimBaseNode)(this)).MarkDirty();
			}
		}

		public AnimationClip GetAnimationClip()
		{
			if (((LogicAnimBaseNode)(this)).Description == null || ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg == null)
			{
				return null;
			}
			return ((ControllerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg)).AnimationClip;
		}

		public float GetTime()
		{
			return ((LogicAnimControllerNode)(this)).ClipPlayTime;
		}

		public void SetLoop(bool isLoop)
		{
			if (((LogicAnimBaseNode)(this)).Description != null && ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg != null && ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.IsLoop != isLoop)
			{
				((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.IsLoop = isLoop;
				((LogicAnimBaseNode)(this)).MarkDirty();
			}
		}

		public bool GetLoop()
		{
			if (((LogicAnimBaseNode)(this)).Description == null || ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg == null)
			{
				return false;
			}
			return ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.IsLoop;
		}

		public void SetMirror(bool isMirror)
		{
			if (((LogicAnimBaseNode)(this)).Description != null && ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg != null && ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.IsMirror != isMirror)
			{
				((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.IsMirror = isMirror;
				((LogicAnimBaseNode)(this)).MarkDirty();
			}
		}

		public bool GetMirror()
		{
			if (((LogicAnimBaseNode)(this)).Description == null || ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg == null)
			{
				return false;
			}
			return ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.IsMirror;
		}

		public void SetTime(float time)
		{
			float num = Mathf.Clamp((time), (((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.StartTime), (((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.EndTime));
			float num2 = num - ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.StartTime;
			if (_playTime != num2 || ((LogicAnimControllerNode)(this)).ClipPlayTime != num)
			{
				_playTime = num2;
				((LogicAnimControllerNode)(this)).ClipPlayTime = (num);
				((LogicAnimBaseNode)(this)).MarkDirty();
			}
		}

		public void Pause()
		{
			if (!((LogicAnimControllerNode)(this)).IsPause || ((ControllerPlayable).IsValid() && (ControllerPlayable).GetPlayState() != PlayState.Paused))
			{
				((LogicAnimControllerNode)(this)).IsPause = ((1)) != 0;
				if ((ControllerPlayable).IsValid())
				{
					(ControllerPlayable).Pause();
				}
				((LogicAnimBaseNode)(this)).MarkDirty();
			}
		}

		public void Play()
		{
			if (((LogicAnimControllerNode)(this)).IsPause || ((ControllerPlayable).IsValid() && (ControllerPlayable).GetPlayState() != PlayState.Playing))
			{
				((LogicAnimControllerNode)(this)).IsPause = ((0)) != 0;
				if ((ControllerPlayable).IsValid())
				{
					(ControllerPlayable).Play();
				}
				((LogicAnimBaseNode)(this)).MarkDirty();
			}
		}

		protected override void DoMove(float deltaTime)
		{
			if (((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg != null && !(UnityEngine.Object)(((ControllerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg)).AnimationClip) == (UnityEngine.Object)(null))
			{
				if (!((LogicAnimControllerNode)(this)).IsPause)
				{
					_playTime += deltaTime;
				}
				if (((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.IsLoop)
				{
					int num = Mathf.FloorToInt((_playTime / ((AnimationClip)(((ControllerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg)).AnimationClip)).length));
					((LogicAnimControllerNode)(this)).ClipPlayTime = (_playTime - (float)num * ((AnimationClip)(((ControllerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg)).AnimationClip)).length);
				}
				else
				{
					((LogicAnimControllerNode)(this)).ClipPlayTime = (Mathf.Clamp((_playTime + ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.StartTime), (((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.StartTime), (((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.EndTime)));
				}
			}
		}

		protected unsafe override bool DoBind(LogicAnimOutputNode outputNode)
		{
			PlayableGraph playableGraph = ((LogicAnimOutputNode)(outputNode)).Graph;
			if (!((PlayableGraph*)((nint)(&playableGraph)))->IsValid() || ((LogicAnimBaseNode)(this)).Description == null || ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg == null)
			{
				return false;
			}
			if (Parent == null)
			{
				return false;
			}
			ControllerPlayable = StoryFlowAnimFuncManager.CreateRuntimeAnimatorControllerPlayerNode((((LogicAnimOutputNode)(outputNode)).Graph), (RuntimeAnimatorController)(((ControllerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg)).OverrideController));
			((AnimatorControllerPlayable*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ControllerPlayable)))->SetBool((string)(((ControllerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg)).OverrideControllerMirrorParamName), ((((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.IsMirror ? ((byte)1) : ((byte)0))) != 0);
			if (((LogicAnimControllerNode)(this)).IsPause)
			{
				(ControllerPlayable).Pause();
			}
			((LogicAnimBaseNode)(this)).RefreshNodeNameToOutput();
			switch (((LogicAnimBaseNode)(Parent)).Description.NodeType)
			{
			case LogicNodeType.OutputNode:
				if (!(Parent is LogicAnimOutputNode logicAnimOutputNode))
				{
					return false;
				}
				(((LogicAnimOutputNode)(logicAnimOutputNode)).Output).SetSourcePlayable((ControllerPlayable));
				break;
			case LogicNodeType.AnimLayerMixerNode:
				if (!(Parent is LogicAnimLayerMixerNode logicAnimLayerMixerNode) || !(logicAnimLayerMixerNode.LayerMixerPlayable).IsValid())
				{
					return false;
				}
				StoryFlowAnimFuncManager.ConnectControllerToLayerMixer((((LogicAnimOutputNode)(outputNode)).Graph), (logicAnimLayerMixerNode.LayerMixerPlayable), (ControllerPlayable), (((LogicAnimBaseNode)(this)).LayerIndex));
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
				StoryFlowAnimFuncManager.ConnectControllerToMixer((((LogicAnimOutputNode)(outputNode)).Graph), (logicAnimMixerNode.MixerPlayable), (ControllerPlayable), (((LogicAnimBaseNode)(this)).LayerIndex));
				break;
			case LogicNodeType.AnimPlayerNode:
				return false;
			case LogicNodeType.AnimatorControllerNode:
				return false;
			case LogicNodeType.None:
				return false;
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
			case LogicNodeType.AnimPlayerNode:
				return false;
			case LogicNodeType.AnimatorControllerNode:
				return false;
			case LogicNodeType.None:
				return false;
			default:
				return false;
			case LogicNodeType.OutputNode:
				break;
			}
			_playTime = 0f;
			((LogicAnimControllerNode)(this)).ClipPlayTime = (0f);
			if ((ControllerPlayable).IsValid())
			{
				((LogicAnimBaseNode)(this)).RemoveNodeNameFromOutput();
				StoryFlowAnimFuncManager.DestoryNode((((LogicAnimOutputNode)(outputNode)).Graph), ((Playable)(ControllerPlayable)));
			}
			return true;
		}

		protected unsafe override bool DoCast(LogicAnimOutputNode outputNode)
		{
			PlayableGraph playableGraph = ((LogicAnimOutputNode)(outputNode)).Graph;
			if (!((PlayableGraph*)((nint)(&playableGraph)))->IsValid() || !((LogicAnimBaseNode)(this)).IsValid())
			{
				return false;
			}
			float num = Mathf.Clamp((((LogicAnimControllerNode)(this)).ClipPlayTime / ((AnimationClip)(((ControllerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg)).AnimationClip)).length), (0f), (0.999999f));
			if (((Motion)(((ControllerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg)).AnimationClip)).isLooping)
			{
				num = (((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg.IsMirror ? (num - 0.5f) : num);
			}
			if ((ControllerPlayable).IsValid())
			{
				((AnimatorControllerPlayable*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ControllerPlayable)))->PlayInFixedTime((string)(((ControllerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg)).OverrideControllerStateName), (((ControllerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg)).OverrideControllerClipLayer), (num * ((AnimationClip)(((ControllerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg)).AnimationClip)).length));
			}
			return true;
		}

		protected override void DoDestroy()
		{
			((LogicAnimBaseNode)(this)).DoDestroy();
			if ((ControllerPlayable).IsValid())
			{
				(ControllerPlayable).Destroy();
			}
		}

		protected unsafe override PlayableHandle GetPlayableHandleOrDefault()
		{
			if (!(ControllerPlayable).IsValid())
			{
				return default;
			}
			return ((AnimatorControllerPlayable*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ControllerPlayable)))->GetHandle();
		}

		public override bool IsValid()
		{
			if (((LogicAnimBaseNode)(this)).IsValid())
			{
				if (Children == null && ((LogicAnimBaseNode)(this)).LayerIndex >= 0 && ((LogicAnimBaseNode)(this)).Description != null && ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg != null && (UnityEngine.Object)(((ControllerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg)).OverrideController) != (UnityEngine.Object)(null) && (UnityEngine.Object)(((ControllerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg)).AnimationClip) != (UnityEngine.Object)(null))
				{
					return (ControllerPlayable).IsValid();
				}
				return false;
			}
			return false;
		}
	}
}
