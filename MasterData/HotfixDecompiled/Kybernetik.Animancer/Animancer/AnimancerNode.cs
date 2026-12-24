namespace Animancer
{
	public abstract class AnimancerNode : AnimancerNodeBase, ICopyable<AnimancerNode>, IEnumerable<AnimancerState>, IEnumerable, IEnumerator, IHasDescription
	{
		internal float _Weight;

		internal FadeGroup _FadeGroup;

		public int Index { get; internal set; } = int.MinValue;

		object IEnumerator.Current => null;

		public float Weight
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return _Weight;
			}
			set
			{
				FadeGroup = null;
				SetWeight(value);
			}
		}

		protected internal override float BaseWeight => Weight;

		public float EffectiveWeight
		{
			get
			{
				float num = Weight;
				for (AnimancerNodeBase parent = Parent; parent != null; parent = parent.Parent)
				{
					num *= parent.BaseWeight;
				}
				return num;
			}
		}

		public FadeGroup FadeGroup
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return _FadeGroup;
			}
			internal set
			{
				_FadeGroup?.Remove(this);
				_FadeGroup = value;
			}
		}

		public float TargetWeight
		{
			get
			{
				if (FadeGroup == null)
				{
					return Weight;
				}
				return FadeGroup.GetTargetWeight(this);
			}
		}

		public float FadeSpeed
		{
			get
			{
				if (FadeGroup == null)
				{
					return 0f;
				}
				return FadeGroup.FadeSpeed;
			}
		}

		public static bool ApplyParentAnimatorIK { get; set; } = true;

		public static bool ApplyParentFootIK { get; set; } = true;

		public override bool ApplyAnimatorIK
		{
			get
			{
				for (int num = ChildCount - 1; num >= 0; num--)
				{
					if (GetChild(num).ApplyAnimatorIK)
					{
						return true;
					}
				}
				return false;
			}
			set
			{
				for (int num = ChildCount - 1; num >= 0; num--)
				{
					GetChild(num).ApplyAnimatorIK = value;
				}
			}
		}

		public override bool ApplyFootIK
		{
			get
			{
				for (int num = ChildCount - 1; num >= 0; num--)
				{
					if (GetChild(num).ApplyFootIK)
					{
						return true;
					}
				}
				return false;
			}
			set
			{
				for (int num = ChildCount - 1; num >= 0; num--)
				{
					GetChild(num).ApplyFootIK = value;
				}
			}
		}

		protected virtual void CreatePlayable()
		{
			CreatePlayable(out _Playable);
			if (Speed != 1f)
			{
				_Playable.SetSpeed(Speed);
			}
		}

		protected abstract void CreatePlayable(out Playable playable);

		public void DestroyPlayable()
		{
			if (_Playable.IsValid())
			{
				Graph._PlayableGraph.DestroyPlayable(_Playable);
			}
		}

		public virtual void RecreatePlayable()
		{
			DestroyPlayable();
			CreatePlayable();
		}

		public void RecreatePlayableRecursive()
		{
			RecreatePlayable();
			for (int num = ChildCount - 1; num >= 0; num--)
			{
				GetChild(num)?.RecreatePlayableRecursive();
			}
		}

		public virtual void CopyFrom(AnimancerNode copyFrom, CloneContext context)
		{
			SetWeight(copyFrom._Weight);
			FadeGroup = (context.WillCloneUpdatables ? null : copyFrom.FadeGroup?.CloneForSingleTarget(copyFrom, this));
			Speed = copyFrom.Speed;
			CopyIKFlags(copyFrom);
		}

		protected internal void ConnectChildUnsafe(int index, AnimancerNode child)
		{
			Graph._PlayableGraph.Connect(_Playable, child._Playable, index, child._Weight);
		}

		protected void DisconnectChildSafe(int index)
		{
			if (_Playable.GetInput(index).IsValid())
			{
				Graph._PlayableGraph.Disconnect(_Playable, index);
			}
		}

		public abstract bool IsPlayingAndNotEnding();

		bool IEnumerator.MoveNext()
		{
			return IsPlayingAndNotEnding();
		}

		void IEnumerator.Reset()
		{
		}

		protected internal override AnimancerNode GetChildNode(int index)
		{
			return GetChild(index);
		}

		public virtual AnimancerState GetChild(int index)
		{
			throw new NotSupportedException(this?.ToString() + " can't have children.");
		}

		protected internal virtual void OnAddChild(AnimancerState state)
		{
			state.SetParentInternal(null);
			throw new NotSupportedException(this?.ToString() + " can't have children.");
		}

		public virtual FastEnumerator<AnimancerState> GetEnumerator()
		{
			return default;
		}

		IEnumerator<AnimancerState> IEnumerable<AnimancerState>.GetEnumerator()
		{
			return GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public virtual void SetWeight(float value)
		{
			SetWeightInternal(value);
		}

		[MethodImpl((MethodImplOptions)256)]
		private void SetWeightInternal(float value)
		{
			if (_Weight != value)
			{
				_Weight = value;
				if (Graph != null)
				{
					Parent?.Playable.ApplyChildWeight(this);
				}
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public void StartFade(float targetWeight)
		{
			StartFade(targetWeight, AnimancerGraph.DefaultFadeDuration);
		}

		public void StartFade(float targetWeight, float fadeDuration)
		{
			if (Weight == targetWeight && FadeGroup == null)
			{
				OnStartFade();
			}
			else if (fadeDuration > 0f)
			{
				float fadeSpeed = Math.Abs(targetWeight - Weight) / fadeDuration;
				FadeGroup fadeGroup = FadeGroup.Pool.Instance.Acquire();
				fadeGroup.SetFadeIn(this);
				fadeGroup.StartFade(targetWeight, fadeSpeed);
			}
			else
			{
				Weight = targetWeight;
			}
		}

		protected internal abstract void OnStartFade();

		public void CancelFade()
		{
			_FadeGroup?.Remove(this);
		}

		protected internal virtual void InternalClearFade()
		{
			_FadeGroup = null;
		}

		public void Stop()
		{
			FadeGroup = null;
			SetWeightInternal(0f);
			StopWithoutWeight();
		}

		protected internal virtual void StopWithoutWeight()
		{
		}

		public virtual void CopyIKFlags(AnimancerNodeBase copyFrom)
		{
			if (Graph != null)
			{
				if (ApplyParentAnimatorIK)
				{
					ApplyAnimatorIK = copyFrom.ApplyAnimatorIK;
				}
				if (ApplyParentFootIK)
				{
					ApplyFootIK = copyFrom.ApplyFootIK;
				}
			}
		}

		[Conditional("UNITY_ASSERTIONS")]
		public void SetDebugName(object name)
		{
		}

		public override string ToString()
		{
			return base.ToString();
		}

		public void AppendDescription(StringBuilder text, string separator = "\n")
		{
			text.Append(ToString());
			AppendDetails(text, separator);
			if (ChildCount <= 0)
			{
				return;
			}
			text.AppendField(separator, "ChildCount", ChildCount);
			string separator2 = separator + "    ";
			int num = 0;
			using FastEnumerator<AnimancerState> fastEnumerator = GetEnumerator();
			while (fastEnumerator.MoveNext())
			{
				AnimancerState current = fastEnumerator.Current;
				text.Append(separator).Append('[').Append(num++)
					.Append("] ")
					.AppendDescription(current, separator2, fullNodeDescription: true);
			}
		}

		protected virtual void AppendDetails(StringBuilder text, string separator)
		{
			text.AppendField(separator, "Playable", _Playable.IsValid() ? _Playable.GetPlayableType().ToString() : "Invalid");
			bool value = Parent?.Playable.GetInput(Index).IsValid() ?? false;
			text.AppendField(separator, "Connected", value);
			text.AppendField(separator, "Index", Index);
			if (Index < 0)
			{
				text.Append(" (No Parent)");
			}
			text.AppendField(separator, "Speed", Speed);
			double num = (_Playable.IsValid() ? _Playable.GetSpeed() : ((double)Speed));
			if (num != (double)Speed)
			{
				text.Append(" (Real ").Append(num).Append(')');
			}
			text.AppendField(separator, "Weight", Weight);
			if (Weight != TargetWeight)
			{
				text.AppendField(separator, "TargetWeight", TargetWeight);
				text.AppendField(separator, "FadeSpeed", FadeSpeed);
			}
			AppendIKDetails(text, separator, this);
		}

		public static void AppendIKDetails(StringBuilder text, string separator, AnimancerNodeBase node)
		{
			if (!node.Playable.IsValid())
			{
				return;
			}
			text.Append(separator).Append("InverseKinematics: ");
			if (node.ApplyAnimatorIK)
			{
				text.Append("OnAnimatorIK");
				if (node.ApplyFootIK)
				{
					text.Append(", FootIK");
				}
			}
			else if (node.ApplyFootIK)
			{
				text.Append("FootIK");
			}
			else
			{
				text.Append("None");
			}
		}

		public string GetPath()
		{
			StringBuilder stringBuilder = StringBuilderPool.Instance.Acquire();
			if (Parent is AnimancerNode parent)
			{
				AppendPath(stringBuilder, parent);
				AppendPortAndType(stringBuilder);
			}
			else
			{
				AppendPortAndType(stringBuilder);
			}
			return stringBuilder.ReleaseToString();
		}

		private static void AppendPath(StringBuilder path, AnimancerNode parent)
		{
			if (parent != null)
			{
				if (!(parent.Parent is AnimancerNode parent2))
				{
					if (parent.Layer != null)
					{
						path.Append("Layers[").Append(parent.Layer.Index).Append("].States");
					}
					else
					{
						path.Append("NoLayer -> ").Append(parent.ToString());
					}
					return;
				}
				AppendPath(path, parent2);
			}
			if (parent is AnimancerState animancerState)
			{
				animancerState.AppendPortAndType(path);
			}
			else
			{
				path.Append(" -> ").Append(parent.GetType());
			}
		}

		private void AppendPortAndType(StringBuilder path)
		{
			path.Append('[').Append(Index).Append("] -> ")
				.Append(ToString());
		}
	}
}
