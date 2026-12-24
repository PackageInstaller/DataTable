namespace StoryFlowSys
{
	[ExecuteAlways]
	public class LogicOverWriteAnimControllerNode : LogicAnimBaseNode
	{
		public AnimatorControllerPlayable ControllerPlayable;

		public LogicOverWriteAnimControllerNode(LogicAnimOutputNode outputNode, RuntimeAnimatorController baseController)
		{
			OwnerOutput = outputNode;
			((LogicAnimBaseNode)(this)).Description = (NodeDescription)(new NodeDescription(LogicNodeType.AnimatorControllerNode, baseController));
			Children = null;
		}

		protected override void DoMove(float deltaTime)
		{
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
			ControllerPlayable = StoryFlowAnimFuncManager.CreateRuntimeAnimatorControllerPlayerNode((((LogicAnimOutputNode)(outputNode)).Graph), (RuntimeAnimatorController)(((ControllerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg)).BaseController));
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
				if (Children == null && ((LogicAnimBaseNode)(this)).LayerIndex >= 0 && ((LogicAnimBaseNode)(this)).Description != null && ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg != null && (UnityEngine.Object)(((ControllerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).ControllerCfg)).OverrideController) != (UnityEngine.Object)(null))
				{
					return (ControllerPlayable).IsValid();
				}
				return false;
			}
			return false;
		}
	}
}
