namespace StoryFlowSys
{
	[ExecuteAlways]
	public class LogicAnimMixerNode : LogicAnimBaseNode
	{
		public AnimationMixerPlayable MixerPlayable;

		public LogicAnimMixerNode(LogicAnimOutputNode outputNode, int layerNum, bool isDynamicMixer = false)
		{
			OwnerOutput = outputNode;
			((LogicAnimBaseNode)(this)).Description = (NodeDescription)(new NodeDescription(LogicNodeType.AnimMixerNode, layerNum, isDynamicMixer));
			Children = ((IEnumerable<LogicAnimBaseNode>)(Enumerable.Repeat((LogicAnimBaseNode)(null), (((MixerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).MixerCfg)).LayerNum)))).ToList();
		}

		public void AddLayerNode(LogicAnimBaseNode node, int layerIndex)
		{
			((LogicAnimBaseNode)(this)).AddChild((LogicAnimBaseNode)(node), (layerIndex));
		}

		public void SetInputWeight(int layerIndex, float weight)
		{
			if (Children != null && layerIndex >= 0 && layerIndex < ((MixerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).MixerCfg)).LayerNum && Children[layerIndex] != null)
			{
				((LogicAnimBaseNode)(Children[layerIndex])).Weight = (weight);
			}
		}

		public float GetInputWeight(int layerIndex)
		{
			if (Children == null || layerIndex < 0 || layerIndex >= ((MixerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).MixerCfg)).LayerNum)
			{
				return 0f;
			}
			if (Children[layerIndex] != null)
			{
				return ((LogicAnimBaseNode)(Children[layerIndex])).Weight;
			}
			return 0f;
		}

		protected override void DoMove(float deltaTime)
		{
		}

		protected unsafe override bool DoBind(LogicAnimOutputNode outputNode)
		{
			PlayableGraph playableGraph = ((LogicAnimOutputNode)(outputNode)).Graph;
			if (!((PlayableGraph*)((nint)(&playableGraph)))->IsValid() || ((LogicAnimBaseNode)(this)).Description == null || ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).MixerCfg == null)
			{
				return false;
			}
			if (Parent == null)
			{
				return false;
			}
			MixerPlayable = StoryFlowAnimFuncManager.CreateAnimMixerNode((((LogicAnimOutputNode)(outputNode)).Graph), (((MixerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).MixerCfg)).LayerNum));
			((LogicAnimBaseNode)(this)).RefreshNodeNameToOutput();
			switch (((LogicAnimBaseNode)(Parent)).Description.NodeType)
			{
			case LogicNodeType.OutputNode:
				if (!(Parent is LogicAnimOutputNode logicAnimOutputNode))
				{
					return false;
				}
				(((LogicAnimOutputNode)(logicAnimOutputNode)).Output).SetSourcePlayable((MixerPlayable));
				break;
			case LogicNodeType.AnimLayerMixerNode:
				if (!(Parent is LogicAnimLayerMixerNode logicAnimLayerMixerNode) || !(logicAnimLayerMixerNode.LayerMixerPlayable).IsValid())
				{
					return false;
				}
				StoryFlowAnimFuncManager.ConnectMixerToLayerMixer((((LogicAnimOutputNode)(outputNode)).Graph), (logicAnimLayerMixerNode.LayerMixerPlayable), (MixerPlayable), (((LogicAnimBaseNode)(this)).LayerIndex));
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
				StoryFlowAnimFuncManager.ConnectMixerToMixer((((LogicAnimOutputNode)(outputNode)).Graph), (logicAnimMixerNode.MixerPlayable), (MixerPlayable), (((LogicAnimBaseNode)(this)).LayerIndex));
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
			case LogicNodeType.AnimatorControllerNode:
				return false;
			case LogicNodeType.None:
				return false;
			default:
				return false;
			case LogicNodeType.OutputNode:
			case LogicNodeType.AnimPlayerNode:
				break;
			}
			if ((MixerPlayable).IsValid())
			{
				((LogicAnimBaseNode)(this)).RemoveNodeNameFromOutput();
				StoryFlowAnimFuncManager.DestoryNode((((LogicAnimOutputNode)(outputNode)).Graph), ((Playable)(MixerPlayable)));
			}
			return true;
		}

		protected unsafe override bool DoCast(LogicAnimOutputNode outputNode)
		{
			PlayableGraph playableGraph = ((LogicAnimOutputNode)(outputNode)).Graph;
			if (!((PlayableGraph*)((nint)(&playableGraph)))->IsValid() || Children == null)
			{
				return false;
			}
			foreach (LogicAnimBaseNode child in Children)
			{
				if (child != null && ((LogicAnimBaseNode)(child)).LayerIndex >= 0 && ((LogicAnimBaseNode)(child)).LayerIndex < ((MixerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).MixerCfg)).LayerNum)
				{
					StoryFlowAnimFuncManager.SetMixerLayerWeight((MixerPlayable), (((LogicAnimBaseNode)(child)).LayerIndex), (((LogicAnimBaseNode)(child)).Weight));
				}
			}
			return true;
		}

		protected override void DoDestroy()
		{
			((LogicAnimBaseNode)(this)).DoDestroy();
			if ((MixerPlayable).IsValid())
			{
				(MixerPlayable).Destroy();
			}
		}

		protected unsafe override PlayableHandle GetPlayableHandleOrDefault()
		{
			if (!(MixerPlayable).IsValid())
			{
				return default;
			}
			return ((AnimationMixerPlayable*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref MixerPlayable)))->GetHandle();
		}

		public override bool IsValid()
		{
			if (((LogicAnimBaseNode)(this)).IsValid())
			{
				if (Children != null && ((LogicAnimBaseNode)(this)).LayerIndex >= 0 && ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).MixerCfg != null && ((MixerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).MixerCfg)).LayerNum == ((IEnumerable<LogicAnimBaseNode>)(Children)).Count())
				{
					return (MixerPlayable).IsValid();
				}
				return false;
			}
			return false;
		}
	}
}
