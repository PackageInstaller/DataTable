namespace StoryFlowSys
{
	public abstract class LogicAnimBaseNode
	{
		public List<LogicAnimBaseNode> Children;

		public LogicAnimBaseNode Parent;

		protected LogicAnimOutputNode OwnerOutput;

		private bool _canBind = true;

		private bool _canUnbind;

		private float _weight = 1f;

		public NodeDescription Description { get; set; }

		public bool IsUsing { get; private set; }

		public string NodeName { get; set; }

		public int LayerIndex { get; set; } = -1;

		public float Weight
		{
			get
			{
				if (((LogicAnimBaseNode)(this)).Description != null && ((LogicAnimBaseNode)(this)).Description.NodeType == LogicNodeType.OutputNode)
				{
					return 1f;
				}
				return _weight;
			}
			set
			{
				float num = Mathf.Clamp((value), (0f), (1f));
				if (_weight != num)
				{
					_weight = num;
					((LogicAnimBaseNode)(this)).MarkDirty();
				}
			}
		}

		public bool ShowDebug { get; set; }

		protected void MarkDirty()
		{
			if (OwnerOutput != null)
			{
				((LogicAnimOutputNode)(OwnerOutput)).IsDirty = ((1)) != 0;
			}
		}

		private void MarkBindingDirty()
		{
			if (OwnerOutput != null)
			{
				((LogicAnimOutputNode)(OwnerOutput)).BindingDirty = ((1)) != 0;
			}
		}

		public LogicAnimBaseNode SetNodeName(string name)
		{
			((LogicAnimBaseNode)(this)).NodeName = (string)(name);
			((LogicAnimBaseNode)(this)).RefreshNodeNameToOutput();
			return this;
		}

		protected unsafe void RefreshNodeNameToOutput()
		{
			LogicAnimOutputNode logicAnimOutputNode = ((LogicAnimBaseNode)(this)).FindOutputNode();
			if (logicAnimOutputNode == null)
			{
				return;
			}
			PlayableHandle playableHandle = ((LogicAnimBaseNode)(this)).GetPlayableHandleOrDefault();
			if (!((PlayableHandle*)((nint)(&playableHandle)))->Equals((default)))
			{
				if (string.IsNullOrEmpty(((LogicAnimBaseNode)(this)).NodeName))
				{
					((LogicAnimOutputNode)(logicAnimOutputNode)).RemoveNodeExtraLabel((playableHandle));
				}
				else
				{
					((LogicAnimOutputNode)(logicAnimOutputNode)).SetNodeExtraLabel((playableHandle), (string)(((LogicAnimBaseNode)(this)).NodeName));
				}
			}
		}

		protected unsafe void RemoveNodeNameFromOutput()
		{
			LogicAnimOutputNode logicAnimOutputNode = ((LogicAnimBaseNode)(this)).FindOutputNode();
			if (logicAnimOutputNode != null)
			{
				PlayableHandle playableHandle = ((LogicAnimBaseNode)(this)).GetPlayableHandleOrDefault();
				if (!((PlayableHandle*)((nint)(&playableHandle)))->Equals((default)))
				{
					((LogicAnimOutputNode)(logicAnimOutputNode)).RemoveNodeExtraLabel((playableHandle));
				}
			}
		}

		protected virtual PlayableHandle GetPlayableHandleOrDefault()
		{
			return default;
		}

		protected LogicAnimOutputNode FindOutputNode()
		{
			for (LogicAnimBaseNode logicAnimBaseNode = this; logicAnimBaseNode != null; logicAnimBaseNode = logicAnimBaseNode.Parent)
			{
				if (logicAnimBaseNode is LogicAnimOutputNode result)
				{
					return result;
				}
			}
			return null;
		}

		protected void AddParent(LogicAnimBaseNode parent)
		{
			Parent = parent;
		}

		protected void AddChild(LogicAnimBaseNode child, int layerIndex)
		{
			if (((LogicAnimBaseNode)(this)).Description != null && Children != null && child != null && layerIndex >= 0 && layerIndex < Children.Count && ((LogicAnimBaseNode)(this)).Description.NodeType != LogicNodeType.None && ((LogicAnimBaseNode)(this)).Description.NodeType != LogicNodeType.AnimPlayerNode)
			{
				((LogicAnimBaseNode)(child)).LayerIndex = (layerIndex);
				Children[layerIndex] = child;
				((LogicAnimBaseNode)(child)).AddParent((LogicAnimBaseNode)(this));
				((LogicAnimBaseNode)(this)).MarkDirty();
				((LogicAnimBaseNode)(this)).MarkBindingDirty();
			}
		}

		protected void RemoveParent()
		{
			if (Parent != null && Parent.Children != null)
			{
				((LogicAnimBaseNode)(Parent)).RemoveChild((LogicAnimBaseNode)(this));
				Parent = null;
			}
		}

		protected void RemoveChild(LogicAnimBaseNode child)
		{
			if (Children != null && child != null && ((LogicAnimBaseNode)(child)).LayerIndex >= 0 && ((LogicAnimBaseNode)(child)).LayerIndex < Children.Count && Children[((LogicAnimBaseNode)(child)).LayerIndex] != null)
			{
				((LogicAnimBaseNode)(Children[((LogicAnimBaseNode)(child)).LayerIndex])).LayerIndex = (-1);
				Children[((LogicAnimBaseNode)(child)).LayerIndex].Parent = null;
				Children[((LogicAnimBaseNode)(child)).LayerIndex] = null;
				((LogicAnimBaseNode)(this)).MarkDirty();
				((LogicAnimBaseNode)(this)).MarkBindingDirty();
			}
		}

		protected void RemoveChild(int childLayerIndex)
		{
			if (Children != null && childLayerIndex < Children.Count)
			{
				((LogicAnimBaseNode)(Children[childLayerIndex])).LayerIndex = (-1);
				Children[childLayerIndex].Parent = null;
				Children[childLayerIndex] = null;
				((LogicAnimBaseNode)(this)).MarkDirty();
				((LogicAnimBaseNode)(this)).MarkBindingDirty();
			}
		}

		public unsafe void Move(LogicAnimOutputNode outputNode, float deltaTime)
		{
			bool flag = false;
			bool flag2 = Parent != null && ((LogicAnimBaseNode)(this)).CheckNodeIsUsingByWeight((LogicAnimBaseNode)(Parent));
			((LogicAnimBaseNode)(this)).UpdateUnderTreeState(((flag2 ? ((byte)1) : ((byte)0))) != 0, ref *(bool*)((UIntPtr)(&flag)));
			if (flag || (outputNode != null && ((LogicAnimOutputNode)(outputNode)).BindingDirty))
			{
				((LogicAnimBaseNode)(this)).UnbindUnderTree((LogicAnimOutputNode)(outputNode));
				((LogicAnimBaseNode)(this)).BindUnderTree((LogicAnimOutputNode)(outputNode));
				if (outputNode != null)
				{
					((LogicAnimOutputNode)(outputNode)).BindingDirty = ((0)) != 0;
				}
			}
			((LogicAnimBaseNode)(this)).MoveAndCastUnderTree((LogicAnimOutputNode)(outputNode), (deltaTime));
		}

		private bool MoveAndCast(LogicAnimOutputNode outputNode, float deltaTime)
		{
			if (!((LogicAnimBaseNode)(this)).IsUsing)
			{
				return false;
			}
			((LogicAnimBaseNode)(this)).DoMove((deltaTime));
			((LogicAnimBaseNode)(this)).DoCast((LogicAnimOutputNode)(outputNode));
			return true;
		}

		private bool Bind(LogicAnimOutputNode outputNode)
		{
			if (!((LogicAnimBaseNode)(this)).IsUsing)
			{
				return false;
			}
			if (_canBind)
			{
				((LogicAnimBaseNode)(this)).DoBind((LogicAnimOutputNode)(outputNode));
				_canBind = false;
			}
			return true;
		}

		private bool UnBind(LogicAnimOutputNode outputNode)
		{
			if (((LogicAnimBaseNode)(this)).IsUsing)
			{
				return false;
			}
			if (_canUnbind)
			{
				((LogicAnimBaseNode)(this)).DoUnBind((LogicAnimOutputNode)(outputNode));
				_canUnbind = false;
			}
			return true;
		}

		private unsafe void UpdateUnderTreeState(bool parentUsing, ref bool bindingChanged)
		{
			bool flag = ((LogicAnimBaseNode)(this)).IsUsingByWeight(((parentUsing ? ((byte)1) : ((byte)0))) != 0);
			if (flag != ((LogicAnimBaseNode)(this)).IsUsing)
			{
				((LogicAnimBaseNode)(this)).IsUsing = ((flag ? ((byte)1) : ((byte)0))) != 0;
				if (flag)
				{
					_canUnbind = true;
				}
				else
				{
					_canBind = true;
				}
				bindingChanged = true;
			}
			if (Children == null)
			{
				return;
			}
			for (int i = 0; i < Children.Count; i++)
			{
				LogicAnimBaseNode logicAnimBaseNode = Children[i];
				if (logicAnimBaseNode != null)
				{
					((LogicAnimBaseNode)(logicAnimBaseNode)).UpdateUnderTreeState(((flag ? ((byte)1) : ((byte)0))) != 0, ref bindingChanged);
				}
			}
		}

		private bool IsUsingByWeight(bool parentUsing)
		{
			if (((LogicAnimBaseNode)(this)).Description == null || ((LogicAnimBaseNode)(this)).Description.NodeType == LogicNodeType.None)
			{
				return false;
			}
			if (((LogicAnimBaseNode)(this)).Description.NodeType == LogicNodeType.OutputNode)
			{
				return true;
			}
			return (_weight != 0f) & parentUsing;
		}

		private void MoveAndCastUnderTree(LogicAnimOutputNode outputNode, float deltaTime)
		{
			if (((LogicAnimBaseNode)(this)).Description == null || ((LogicAnimBaseNode)(this)).Description.NodeType == LogicNodeType.None)
			{
				return;
			}
			if (Children != null)
			{
				foreach (LogicAnimBaseNode child in Children)
				{
					if (child != null)
					{
						((LogicAnimBaseNode)(child)).MoveAndCastUnderTree((LogicAnimOutputNode)(outputNode), (deltaTime));
					}
				}
			}
			((LogicAnimBaseNode)(this)).MoveAndCast((LogicAnimOutputNode)(outputNode), (deltaTime));
		}

		public void UnbindUnderTree(LogicAnimOutputNode outputNode)
		{
			if (((LogicAnimBaseNode)(this)).Description == null || ((LogicAnimBaseNode)(this)).Description.NodeType == LogicNodeType.None)
			{
				return;
			}
			if (Children != null)
			{
				foreach (LogicAnimBaseNode child in Children)
				{
					if (child != null)
					{
						((LogicAnimBaseNode)(child)).UnbindUnderTree((LogicAnimOutputNode)(outputNode));
					}
				}
			}
			((LogicAnimBaseNode)(this)).UnBind((LogicAnimOutputNode)(outputNode));
		}

		public void BindUnderTree(LogicAnimOutputNode outputNode)
		{
			if (((LogicAnimBaseNode)(this)).Description == null || ((LogicAnimBaseNode)(this)).Description.NodeType == LogicNodeType.None)
			{
				return;
			}
			((LogicAnimBaseNode)(this)).Bind((LogicAnimOutputNode)(outputNode));
			if (Children == null)
			{
				return;
			}
			foreach (LogicAnimBaseNode child in Children)
			{
				if (child != null)
				{
					((LogicAnimBaseNode)(child)).BindUnderTree((LogicAnimOutputNode)(outputNode));
				}
			}
		}

		public virtual void ResetSessionState()
		{
			if (Children == null)
			{
				return;
			}
			foreach (LogicAnimBaseNode child in Children)
			{
				if (child != null)
				{
					((LogicAnimBaseNode)(child)).ResetSessionState();
				}
			}
		}

		protected void ResetBindingState()
		{
			((LogicAnimBaseNode)(this)).IsUsing = ((0)) != 0;
			_canBind = true;
			_canUnbind = false;
			((LogicAnimBaseNode)(this)).MarkDirty();
			((LogicAnimBaseNode)(this)).MarkBindingDirty();
		}

		public void DestroyUnderTree()
		{
			if (Children != null)
			{
				foreach (LogicAnimBaseNode child in Children)
				{
					if (child != null)
					{
						((LogicAnimBaseNode)(child)).DestroyUnderTree();
					}
				}
			}
			((LogicAnimBaseNode)(this)).DoDestroy();
		}

		protected abstract void DoMove(float deltaTime);

		protected abstract bool DoCast(LogicAnimOutputNode outputNode);

		protected abstract bool DoBind(LogicAnimOutputNode outputNode);

		protected abstract bool DoUnBind(LogicAnimOutputNode outputNode);

		protected virtual void DoDestroy()
		{
			((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Destroy();
			Children = null;
			Parent = null;
		}

		public virtual bool IsValid()
		{
			if (((LogicAnimBaseNode)(this)).Description == null)
			{
				return false;
			}
			if (((LogicAnimBaseNode)(this)).Description.NodeType == LogicNodeType.None)
			{
				return false;
			}
			return ((LogicAnimBaseNode)(this)).IsUsing;
		}

		private bool CheckNodeIsUsingByWeight(LogicAnimBaseNode node)
		{
			if (node == null || ((LogicAnimBaseNode)(node)).Description == null || ((LogicAnimBaseNode)(node)).Description.NodeType == LogicNodeType.None)
			{
				return false;
			}
			if (((LogicAnimBaseNode)(node)).Description.NodeType == LogicNodeType.OutputNode)
			{
				return true;
			}
			if (((LogicAnimBaseNode)(node)).Weight == 0f)
			{
				return false;
			}
			if (node.Parent != null)
			{
				return ((LogicAnimBaseNode)(this)).CheckNodeIsUsingByWeight((LogicAnimBaseNode)(node.Parent));
			}
			return false;
		}
	}
}
