namespace StoryFlowSys
{
	public class LogicAnimOutputNode : LogicAnimBaseNode
	{
		private float _deltaTime;

		private readonly Dictionary<PlayableHandle, string> _nodeExtraLabelTable = new Dictionary<PlayableHandle, string>();

		public PlayableGraph Graph { get; set; }

		public PlayableOutput Output { get; set; }

		public Animator Animator { get; private set; }

		public LogicAnimBaseNode RootNode { get; set; }

		public bool IsDirty { get; internal set; } = true;

		internal bool BindingDirty { get; set; } = true;

		public IReadOnlyDictionary<PlayableHandle, string> GetNodeExtraLabelTable()
		{
			return _nodeExtraLabelTable;
		}

		public unsafe void SetNodeExtraLabel(PlayableHandle handle, string label)
		{
			if (!((PlayableHandle*)((nint)(&handle)))->Equals((default)) && !string.IsNullOrEmpty(label))
			{
				_nodeExtraLabelTable[handle] = label;
			}
		}

		public unsafe void RemoveNodeExtraLabel(PlayableHandle handle)
		{
			if (!((PlayableHandle*)((nint)(&handle)))->Equals((default)))
			{
				_nodeExtraLabelTable.Remove(handle);
			}
		}

		public unsafe LogicAnimOutputNode(string name, Animator animator, DirectorUpdateMode updateMode)
		{
			OwnerOutput = this;
			if (!(UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
			{
				((LogicAnimOutputNode)(this)).Animator = (Animator)(animator);
				((LogicAnimBaseNode)(this)).Description = (NodeDescription)(new NodeDescription(LogicNodeType.OutputNode, ((LogicAnimOutputNode)(this)).Output));
				Children = ((IEnumerable<LogicAnimBaseNode>)(Enumerable.Repeat((LogicAnimBaseNode)(null), (1)))).ToList();
				((LogicAnimOutputNode)(this)).Graph = (PlayableGraph.Create((string)(name)));
				PlayableGraph playableGraph = ((LogicAnimOutputNode)(this)).Graph;
				((PlayableGraph*)((nint)(&playableGraph)))->SetTimeUpdateMode((DirectorUpdateMode)((int)updateMode));
				((LogicAnimOutputNode)(this)).Output = ((PlayableOutput)(AnimationPlayableOutput.Create((((LogicAnimOutputNode)(this)).Graph), (string)("Animation"), (Animator)(animator))));
			}
		}

		public unsafe void SetOutputTarget(Animator animator)
		{
			PlayableGraph playableGraph = ((LogicAnimOutputNode)(this)).Graph;
			if (((PlayableGraph*)((nint)(&playableGraph)))->IsValid())
			{
				AnimationPlayableOutput animationPlayableOutput = (AnimationPlayableOutput)(((LogicAnimOutputNode)(this)).Output);
				((AnimationPlayableOutput*)((nint)(&animationPlayableOutput)))->SetTarget((Animator)(animator));
			}
		}

		public void SetRootNode(LogicAnimBaseNode rootNode)
		{
			if (rootNode != null && ((LogicAnimBaseNode)(rootNode)).Description != null && ((LogicAnimBaseNode)(rootNode)).Description.NodeType != LogicNodeType.None && ((LogicAnimBaseNode)(rootNode)).Description.NodeType != LogicNodeType.OutputNode)
			{
				((LogicAnimBaseNode)(this)).AddChild((LogicAnimBaseNode)(rootNode), (0));
				((LogicAnimOutputNode)(this)).RootNode = (LogicAnimBaseNode)(rootNode);
			}
		}

		public void RemoveRootNode()
		{
			((LogicAnimBaseNode)(this)).RemoveChild((0));
		}

		protected override void DoMove(float deltaTime)
		{
			_deltaTime = deltaTime;
		}

		protected unsafe override bool DoBind(LogicAnimOutputNode outputNode)
		{
			if (((LogicAnimOutputNode)(this)).RootNode != null && Children != null)
			{
				PlayableGraph playableGraph = ((LogicAnimOutputNode)(this)).Graph;
				if (((PlayableGraph*)((nint)(&playableGraph)))->IsValid())
				{
					playableGraph = ((LogicAnimOutputNode)(this)).Graph;
					((PlayableGraph*)((nint)(&playableGraph)))->Play();
					return true;
				}
			}
			return false;
		}

		protected unsafe override bool DoUnBind(LogicAnimOutputNode outputNode)
		{
			if (((LogicAnimOutputNode)(this)).RootNode != null && Children != null)
			{
				PlayableGraph playableGraph = ((LogicAnimOutputNode)(this)).Graph;
				if (((PlayableGraph*)((nint)(&playableGraph)))->IsValid())
				{
					playableGraph = ((LogicAnimOutputNode)(this)).Graph;
					((PlayableGraph*)((nint)(&playableGraph)))->Stop();
					return true;
				}
			}
			return false;
		}

		protected unsafe override bool DoCast(LogicAnimOutputNode outputNode)
		{
			((LogicAnimOutputNode)(this)).IsDirty = ((0)) != 0;
			PlayableGraph playableGraph = ((LogicAnimOutputNode)(this)).Graph;
			if (!((PlayableGraph*)((nint)(&playableGraph)))->IsValid() || ((LogicAnimOutputNode)(this)).RootNode == null)
			{
				return false;
			}
			playableGraph = ((LogicAnimOutputNode)(this)).Graph;
			if (!((PlayableGraph*)((nint)(&playableGraph)))->IsPlaying())
			{
				playableGraph = ((LogicAnimOutputNode)(this)).Graph;
				((PlayableGraph*)((nint)(&playableGraph)))->Play();
			}
			playableGraph = ((LogicAnimOutputNode)(this)).Graph;
			if (((PlayableGraph*)((nint)(&playableGraph)))->GetTimeUpdateMode() == DirectorUpdateMode.Manual)
			{
				playableGraph = ((LogicAnimOutputNode)(this)).Graph;
				((PlayableGraph*)((nint)(&playableGraph)))->Evaluate((_deltaTime));
			}
			return true;
		}

		public unsafe void Suspend()
		{
			PlayableGraph playableGraph = ((LogicAnimOutputNode)(this)).Graph;
			if (((PlayableGraph*)((nint)(&playableGraph)))->IsValid())
			{
				playableGraph = ((LogicAnimOutputNode)(this)).Graph;
				if (((PlayableGraph*)((nint)(&playableGraph)))->IsPlaying())
				{
					playableGraph = ((LogicAnimOutputNode)(this)).Graph;
					((PlayableGraph*)((nint)(&playableGraph)))->Stop();
				}
			}
		}

		public unsafe bool Evaluate(float deltaTime = 0f)
		{
			PlayableGraph playableGraph = ((LogicAnimOutputNode)(this)).Graph;
			if (!((PlayableGraph*)((nint)(&playableGraph)))->IsValid() || ((LogicAnimOutputNode)(this)).RootNode == null)
			{
				return false;
			}
			playableGraph = ((LogicAnimOutputNode)(this)).Graph;
			if (!((PlayableGraph*)((nint)(&playableGraph)))->IsPlaying())
			{
				playableGraph = ((LogicAnimOutputNode)(this)).Graph;
				((PlayableGraph*)((nint)(&playableGraph)))->Play();
			}
			((LogicAnimBaseNode)(this)).Move((LogicAnimOutputNode)(this), (deltaTime));
			playableGraph = ((LogicAnimOutputNode)(this)).Graph;
			if (((PlayableGraph*)((nint)(&playableGraph)))->GetTimeUpdateMode() != DirectorUpdateMode.Manual)
			{
				playableGraph = ((LogicAnimOutputNode)(this)).Graph;
				((PlayableGraph*)((nint)(&playableGraph)))->Evaluate((deltaTime));
			}
			return true;
		}

		protected unsafe override void DoDestroy()
		{
			((LogicAnimBaseNode)(this)).DoDestroy();
			PlayableGraph playableGraph = ((LogicAnimOutputNode)(this)).Graph;
			if (((PlayableGraph*)((nint)(&playableGraph)))->IsValid())
			{
				playableGraph = ((LogicAnimOutputNode)(this)).Graph;
				((PlayableGraph*)((nint)(&playableGraph)))->DestroyOutput((((LogicAnimOutputNode)(this)).Output));
				playableGraph = ((LogicAnimOutputNode)(this)).Graph;
				((PlayableGraph*)((nint)(&playableGraph)))->Destroy();
			}
			playableGraph = default;
			((LogicAnimOutputNode)(this)).Graph = (playableGraph);
			((LogicAnimOutputNode)(this)).RootNode = (LogicAnimBaseNode)(null);
			_nodeExtraLabelTable.Clear();
		}

		public unsafe override bool IsValid()
		{
			if (((LogicAnimBaseNode)(this)).IsValid())
			{
				if (Children != null && ((IEnumerable<LogicAnimBaseNode>)(Children)).Count() == 1 && ((LogicAnimOutputNode)(this)).RootNode != null)
				{
					PlayableGraph playableGraph = ((LogicAnimOutputNode)(this)).Graph;
					return ((PlayableGraph*)((nint)(&playableGraph)))->IsValid();
				}
				return false;
			}
			return false;
		}

		public void Destroy()
		{
			((LogicAnimBaseNode)(this)).DestroyUnderTree();
		}
	}
}
