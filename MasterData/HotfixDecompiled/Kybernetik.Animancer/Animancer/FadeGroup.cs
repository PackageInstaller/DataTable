namespace Animancer
{
	public class FadeGroup : Updatable, ICloneable<FadeGroup>, ICopyable<FadeGroup>, IHasDescription
	{
		public class Pool : ObjectPool<FadeGroup>
		{
			public static Pool Instance = new Pool();

			protected override FadeGroup New()
			{
				return new FadeGroup();
			}
		}

		internal readonly List<NodeWeight> FadeOutInternal = new List<NodeWeight>();

		private Func<float, float> _Easing;

		private bool _AssertGraphNextFrame;

		public float NormalizedTime { get; set; }

		public float TargetWeight { get; set; }

		public float FadeSpeed { get; set; }

		public float FadeDuration
		{
			get
			{
				if (FadeSpeed == 0f)
				{
					return float.PositiveInfinity;
				}
				return 1f / FadeSpeed;
			}
			set
			{
				FadeSpeed = ((value != 0f) ? (1f / value) : float.PositiveInfinity);
			}
		}

		public float RemainingFadeDuration
		{
			get
			{
				if (FadeSpeed == 0f)
				{
					return float.PositiveInfinity;
				}
				return (1f - NormalizedTime) / FadeSpeed;
			}
			set
			{
				FadeSpeed = ((value != 0f) ? ((1f - NormalizedTime) / value) : float.PositiveInfinity);
			}
		}

		public AnimancerGraph Graph { get; private set; }

		public AnimancerNodeBase Parent { get; private set; }

		public Playable ParentPlayable { get; private set; }

		public bool KeepChildrenConnected { get; private set; }

		public NodeWeight FadeIn { get; private set; }

		public IReadOnlyList<NodeWeight> FadeOut => FadeOutInternal;

		public Func<float, float> Easing
		{
			get
			{
				return _Easing;
			}
			set
			{
				_Easing = value;
			}
		}

		public bool IsValid => FadeSpeed > 0f;

		public void SetNodes(AnimancerNode parent, AnimancerNode fadeIn, IReadOnlyList<AnimancerNode> fadeOut, bool keepChildrenConnected)
		{
			Parent = parent;
			Graph = parent.Graph;
			ParentPlayable = parent.Playable;
			KeepChildrenConnected = keepChildrenConnected;
			FadeIn = new NodeWeight(fadeIn);
			if (fadeIn.FadeGroup != this)
			{
				fadeIn.FadeGroup = this;
			}
			int count = fadeOut.Count;
			for (int i = 0; i < Math.Min(count, fadeOut.Count); i++)
			{
				AnimancerNode animancerNode = fadeOut[i];
				if (animancerNode != fadeIn)
				{
					FadeOutInternal.Add(new NodeWeight(animancerNode));
					if (animancerNode.FadeGroup != this)
					{
						animancerNode.FadeGroup = this;
					}
				}
			}
		}

		public void SetFadeIn(AnimancerNode fadeIn)
		{
			Parent = fadeIn.Parent;
			if (Parent != null)
			{
				Graph = fadeIn.Graph;
				ParentPlayable = Parent.Playable;
				KeepChildrenConnected = Parent.KeepChildrenConnected;
			}
			FadeIn = new NodeWeight(fadeIn);
			fadeIn.FadeGroup = this;
		}

		public void AddFadeOut(AnimancerNode fadeOut)
		{
			FadeOutInternal.Add(new NodeWeight(fadeOut));
			fadeOut.FadeGroup = this;
		}

		public void StartFade(float targetWeight, float fadeSpeed)
		{
			NormalizedTime = 0f;
			TargetWeight = targetWeight;
			FadeSpeed = fadeSpeed;
			StartFade();
		}

		public void StartFade()
		{
			Graph?.RequirePreUpdate(this);
			FadeIn.Node?.OnStartFade();
			for (int num = FadeOutInternal.Count - 1; num >= 0; num--)
			{
				FadeOutInternal[num].Node.OnStartFade();
			}
		}

		public bool Contains(AnimancerNode node)
		{
			if (FadeIn.Node == node)
			{
				return true;
			}
			for (int i = 0; i < FadeOutInternal.Count; i++)
			{
				if (FadeOutInternal[i].Node == node)
				{
					return true;
				}
			}
			return false;
		}

		public float GetTargetWeight(AnimancerNode node)
		{
			if (FadeIn.Node != node)
			{
				return 0f;
			}
			return TargetWeight;
		}

		public override void Update()
		{
			if (!IsValid)
			{
				Cancel();
				return;
			}
			AssertGraph();
			NormalizedTime += Math.Abs(AnimancerGraph.DeltaTime * Parent.EffectiveSpeed * FadeSpeed);
			if (NormalizedTime < 1f)
			{
				ApplyWeights();
			}
			else
			{
				Finish();
			}
		}

		private void Finish()
		{
			NormalizedTime = 1f;
			if (KeepChildrenConnected)
			{
				ApplyWeights(1f);
				for (int num = FadeOutInternal.Count - 1; num >= 0; num--)
				{
					FadeOutInternal[num].Node.StopWithoutWeight();
				}
				if (TargetWeight == 0f)
				{
					FadeIn.Node.StopWithoutWeight();
				}
			}
			else
			{
				for (int num2 = FadeOutInternal.Count - 1; num2 >= 0; num2--)
				{
					StopAndDisconnect(FadeOutInternal[num2].Node);
				}
				FadeOutInternal.Clear();
				if (TargetWeight > 0f)
				{
					ApplyWeight(FadeIn.Node, TargetWeight);
				}
				else
				{
					StopAndDisconnect(FadeIn.Node);
				}
			}
			Cancel();
		}

		public void ApplyWeights()
		{
			if (NormalizedTime < 1f)
			{
				float num = NormalizedTime;
				if (_Easing != null)
				{
					num = _Easing(num);
				}
				ApplyWeights(num);
			}
			else
			{
				Finish();
			}
		}

		private void ApplyWeights(float progress)
		{
			ApplyWeight(FadeIn.Node, Mathf.LerpUnclamped(FadeIn.StartingWeight, TargetWeight, progress));
			progress = 1f - progress;
			for (int num = FadeOutInternal.Count - 1; num >= 0; num--)
			{
				NodeWeight nodeWeight = FadeOutInternal[num];
				ApplyWeight(nodeWeight.Node, nodeWeight.StartingWeight * progress);
			}
		}

		private void ApplyWeight(AnimancerNode node, float weight)
		{
			if (node != null)
			{
				node._Weight = weight;
				ParentPlayable.ApplyChildWeight(node);
			}
		}

		private void StopAndDisconnect(AnimancerNode node)
		{
			node._FadeGroup = null;
			node.Stop();
		}

		private void Release()
		{
			FadeSpeed = 0f;
			_Easing = null;
			Graph = null;
			Parent = null;
			if (FadeIn.Node != null)
			{
				FadeIn.Node.InternalClearFade();
				FadeIn = default;
			}
			for (int num = FadeOutInternal.Count - 1; num >= 0; num--)
			{
				FadeOutInternal[num].Node.InternalClearFade();
			}
			FadeOutInternal.Clear();
			Pool.Instance.Release(this);
		}

		public void Cancel()
		{
			Graph.CancelPreUpdate(this);
			Release();
		}

		public bool Remove(AnimancerNode node)
		{
			if (FadeIn.Node == node)
			{
				FadeIn = default;
				if (FadeOutInternal.Count == 0)
				{
					FadeSpeed = 0f;
				}
				node.InternalClearFade();
				return true;
			}
			for (int num = FadeOutInternal.Count - 1; num >= 0; num--)
			{
				if (FadeOutInternal[num].Node == node)
				{
					FadeOutInternal.RemoveAt(num);
					if (FadeIn.Node == null && FadeOutInternal.Count == 0)
					{
						FadeSpeed = 0f;
					}
					node.InternalClearFade();
					return true;
				}
			}
			return false;
		}

		public virtual void AppendDescription(StringBuilder text, string separator = "\n")
		{
			text.Append(GetType().FullName);
			if (!IsValid)
			{
				text.Append("(Cancelled)");
				return;
			}
			if (!separator.StartsWithNewLine())
			{
				separator = "\n" + separator;
			}
			text.AppendField(separator, "NormalizedTime", NormalizedTime);
			text.AppendField(separator, "FadeSpeed", FadeSpeed);
			text.AppendField(separator, "Easing", _Easing?.ToStringDetailed());
			text.Append(separator).Append("FadeIn: ");
			FadeIn.AppendDescription(text, TargetWeight);
			text.AppendField(separator, "FadeOut", FadeOutInternal.Count);
			for (int i = 0; i < FadeOutInternal.Count; i++)
			{
				text.Append(separator).Append("    ");
				FadeOutInternal[i].AppendDescription(text, 0f);
			}
		}

		[Conditional("UNITY_ASSERTIONS")]
		public static void AssertNormalizedBounds(Func<float, float> easing, string name = "function")
		{
		}

		public virtual FadeGroup Clone(CloneContext context)
		{
			if (!IsValid)
			{
				return null;
			}
			FadeGroup fadeGroup = new FadeGroup();
			fadeGroup.CopyFrom(this, context);
			return fadeGroup;
		}

		public virtual void CopyFrom(FadeGroup copyFrom, CloneContext context)
		{
			CopyNodesFrom(copyFrom, context);
			AnimancerNode node = FadeIn.Node;
			if (node == null)
			{
				if (FadeOut.Count == 0)
				{
					return;
				}
				node = FadeOut[0].Node;
			}
			ChangeParent(node);
			CopyDetailsFrom(copyFrom);
		}

		private void CopyNodesFrom(FadeGroup copyFrom, CloneContext context)
		{
			FadeIn = new NodeWeight(copyFrom.FadeIn, context);
			FadeIn.Node.FadeGroup = this;
			FadeOutInternal.Clear();
			int count = copyFrom.FadeOutInternal.Count;
			for (int i = 0; i < count; i++)
			{
				NodeWeight item = new NodeWeight(copyFrom.FadeOutInternal[i], context);
				if (item.Node != null)
				{
					FadeOutInternal.Add(item);
					item.Node.FadeGroup = this;
				}
			}
		}

		internal void ChangeParent(AnimancerNode child)
		{
			AnimancerNodeBase parent = child.Parent;
			if (Parent != parent)
			{
				Parent = parent;
				if (Parent != null)
				{
					ParentPlayable = Parent.Playable;
					KeepChildrenConnected = Parent.KeepChildrenConnected;
					ChangeGraph(child.Graph);
					_AssertGraphNextFrame = true;
				}
			}
		}

		internal void ChangeGraph(AnimancerGraph graph)
		{
			if (Graph != graph)
			{
				Graph?.CancelPreUpdate(this);
				Graph = graph;
				Graph?.RequirePreUpdate(this);
				_AssertGraphNextFrame = true;
			}
		}

		private void AssertGraph()
		{
			if (!_AssertGraphNextFrame)
			{
				return;
			}
			_AssertGraphNextFrame = false;
			if (FadeIn.Node == null || AssertNode(FadeIn.Node))
			{
				for (int i = 0; i < FadeOutInternal.Count && AssertNode(FadeOutInternal[i].Node); i++)
				{
				}
			}
		}

		private bool AssertNode(AnimancerNode node)
		{
			string text;
			string text2;
			string text3;
			if (node.Graph == Graph)
			{
				if (node.Parent == Parent)
				{
					return true;
				}
				text = "Parent";
				text2 = AnimancerUtilities.ToStringOrNull(node.Parent);
				text3 = AnimancerUtilities.ToStringOrNull(Parent);
			}
			else
			{
				text = "Graph";
				text2 = AnimancerUtilities.ToStringOrNull(node.Graph);
				text3 = AnimancerUtilities.ToStringOrNull(Graph);
			}
			AnimancerGraph animancerGraph = Graph ?? node.Graph;
			UnityEngine.Debug.LogWarning("AnimancerNode." + text + " doesn't match FadeGroup." + text + ".\n• Node: " + node.GetPath() + "\n• Node." + text + ": " + text2 + "\n• This." + text + ": " + text3 + "\n• Graph: " + animancerGraph?.GetDescription("\n• "));
			return false;
		}

		private void CopyDetailsFrom(FadeGroup copyFrom)
		{
			NormalizedTime = copyFrom.NormalizedTime;
			FadeSpeed = copyFrom.FadeSpeed;
			TargetWeight = copyFrom.TargetWeight;
			_Easing = copyFrom._Easing;
		}

		public FadeGroup CloneForSingleTarget(AnimancerNode copyFrom, AnimancerNode copyTo)
		{
			if (!IsValid)
			{
				return null;
			}
			FadeGroup fadeGroup = Pool.Instance.Acquire();
			if (copyFrom == FadeIn.Node)
			{
				fadeGroup.FadeIn = new NodeWeight(copyTo, FadeIn.StartingWeight);
			}
			else
			{
				int num = 0;
				NodeWeight nodeWeight;
				while (true)
				{
					if (num < FadeOutInternal.Count)
					{
						nodeWeight = FadeOutInternal[num];
						if (nodeWeight.Node == copyFrom)
						{
							break;
						}
						num++;
						continue;
					}
					return null;
				}
				fadeGroup.FadeOutInternal.Add(new NodeWeight(copyTo, nodeWeight.StartingWeight));
			}
			fadeGroup.ChangeParent(copyTo);
			fadeGroup.CopyDetailsFrom(this);
			fadeGroup.StartFade();
			return fadeGroup;
		}
	}
}
