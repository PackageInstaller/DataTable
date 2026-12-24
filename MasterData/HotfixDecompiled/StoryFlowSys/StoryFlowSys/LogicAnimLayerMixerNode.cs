namespace StoryFlowSys
{
	[ExecuteAlways]
	public class LogicAnimLayerMixerNode : LogicAnimBaseNode
	{
		public AnimationLayerMixerPlayable LayerMixerPlayable;

		public LogicAnimLayerMixerNode(LogicAnimOutputNode outputNode, int layerNum, bool isDynamicLayerMixer = false)
		{
			OwnerOutput = outputNode;
			((LogicAnimBaseNode)(this)).Description = (NodeDescription)(new NodeDescription(LogicNodeType.AnimLayerMixerNode, layerNum, isDynamicLayerMixer));
			Children = ((IEnumerable<LogicAnimBaseNode>)(Enumerable.Repeat((LogicAnimBaseNode)(null), (((MixerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).MixerCfg)).LayerNum)))).ToList();
		}

		public void AddLayerNode(LogicAnimBaseNode node, int layerIndex, bool isAddictive, AvatarMask mask = null)
		{
			((LogicAnimBaseNode)(this)).AddChild((LogicAnimBaseNode)(node), (layerIndex));
			((LogicAnimLayerMixerNode)(this)).SetLayerAdditive((layerIndex), ((isAddictive ? ((byte)1) : ((byte)0))) != 0);
			((LogicAnimLayerMixerNode)(this)).SetLayerAvatarMask((layerIndex), (AvatarMask)(mask));
		}

		public void SetLayerAdditive(int layerIndex, bool isAdditive)
		{
			if (Children != null && layerIndex >= 0 && layerIndex < ((MixerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).MixerCfg)).LayerNum)
			{
				LogicAnimBaseNode logicAnimBaseNode = Children[layerIndex];
				if (logicAnimBaseNode != null && ((NodeDescription)(((LogicAnimBaseNode)(logicAnimBaseNode)).Description)).IsAdditive != isAdditive)
				{
					((NodeDescription)(((LogicAnimBaseNode)(logicAnimBaseNode)).Description)).IsAdditive = ((isAdditive ? ((byte)1) : ((byte)0))) != 0;
					((LogicAnimBaseNode)(this)).MarkDirty();
				}
			}
		}

		public bool GetLayerAdditive(int layerIndex)
		{
			if (Children == null || layerIndex < 0 || layerIndex >= ((MixerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).MixerCfg)).LayerNum)
			{
				return false;
			}
			if (Children[layerIndex] != null)
			{
				return ((NodeDescription)(((LogicAnimBaseNode)(Children[layerIndex])).Description)).IsAdditive;
			}
			return false;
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

		public void SetLayerAvatarMask(int layerIndex, AvatarMask mask)
		{
			if (Children != null && layerIndex >= 0 && layerIndex < ((MixerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).MixerCfg)).LayerNum)
			{
				LogicAnimBaseNode logicAnimBaseNode = Children[layerIndex];
				if (logicAnimBaseNode != null && !(UnityEngine.Object)(((NodeDescription)(((LogicAnimBaseNode)(logicAnimBaseNode)).Description)).Mask) == (UnityEngine.Object)(mask))
				{
					((NodeDescription)(((LogicAnimBaseNode)(logicAnimBaseNode)).Description)).Mask = (AvatarMask)(mask);
					((LogicAnimBaseNode)(this)).MarkDirty();
				}
			}
		}

		public AvatarMask GetLayerAvatarMask(int layerIndex)
		{
			if (Children == null || layerIndex < 0 || layerIndex >= ((MixerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).MixerCfg)).LayerNum)
			{
				return null;
			}
			if (Children[layerIndex] != null)
			{
				return ((NodeDescription)(((LogicAnimBaseNode)(Children[layerIndex])).Description)).Mask;
			}
			return null;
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
			LayerMixerPlayable = StoryFlowAnimFuncManager.CreateLayerAnimMixerNode((((LogicAnimOutputNode)(outputNode)).Graph), (((MixerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).MixerCfg)).LayerNum));
			((LogicAnimBaseNode)(this)).RefreshNodeNameToOutput();
			switch (((LogicAnimBaseNode)(Parent)).Description.NodeType)
			{
			case LogicNodeType.OutputNode:
				if (!(Parent is LogicAnimOutputNode logicAnimOutputNode))
				{
					return false;
				}
				(((LogicAnimOutputNode)(logicAnimOutputNode)).Output).SetSourcePlayable((LayerMixerPlayable));
				break;
			case LogicNodeType.AnimLayerMixerNode:
				if (!(Parent is LogicAnimLayerMixerNode logicAnimLayerMixerNode) || !(logicAnimLayerMixerNode.LayerMixerPlayable).IsValid())
				{
					return false;
				}
				StoryFlowAnimFuncManager.ConnectLayerMixerToLayerMixer((((LogicAnimOutputNode)(outputNode)).Graph), (logicAnimLayerMixerNode.LayerMixerPlayable), (LayerMixerPlayable), (((LogicAnimBaseNode)(this)).LayerIndex));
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
				StoryFlowAnimFuncManager.ConnectLayerMixerToMixer((((LogicAnimOutputNode)(outputNode)).Graph), (logicAnimMixerNode.MixerPlayable), (LayerMixerPlayable), (((LogicAnimBaseNode)(this)).LayerIndex));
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
			if ((LayerMixerPlayable).IsValid())
			{
				((LogicAnimBaseNode)(this)).RemoveNodeNameFromOutput();
				StoryFlowAnimFuncManager.DestoryNode((((LogicAnimOutputNode)(outputNode)).Graph), ((Playable)(LayerMixerPlayable)));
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
					StoryFlowAnimFuncManager.SetLayerMixerLayerWeight((LayerMixerPlayable), (((LogicAnimBaseNode)(child)).LayerIndex), (((LogicAnimBaseNode)(child)).Weight));
				}
			}
			return true;
		}

		protected override void DoDestroy()
		{
			((LogicAnimBaseNode)(this)).DoDestroy();
			if ((LayerMixerPlayable).IsValid())
			{
				(LayerMixerPlayable).Destroy();
			}
		}

		protected unsafe override PlayableHandle GetPlayableHandleOrDefault()
		{
			if (!(LayerMixerPlayable).IsValid())
			{
				return default;
			}
			return ((AnimationLayerMixerPlayable*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref LayerMixerPlayable)))->GetHandle();
		}

		public override bool IsValid()
		{
			if (((LogicAnimBaseNode)(this)).IsValid())
			{
				if (Children != null && ((LogicAnimBaseNode)(this)).LayerIndex >= 0 && ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).MixerCfg != null && ((MixerConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).MixerCfg)).LayerNum == ((IEnumerable<LogicAnimBaseNode>)(Children)).Count())
				{
					return (LayerMixerPlayable).IsValid();
				}
				return false;
			}
			return false;
		}
	}
}
