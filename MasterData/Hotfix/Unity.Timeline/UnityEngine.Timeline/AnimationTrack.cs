using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Serialization;

namespace UnityEngine.Timeline;

[Serializable]
[TrackClipType(typeof(AnimationPlayableAsset), false)]
[TrackBindingType(typeof(Animator))]
[ExcludeFromPreset]
public class AnimationTrack : TrackAsset, ILayerable
{
	private static class AnimationTrackUpgrade
	{
		public static void ConvertRotationsToEuler(AnimationTrack track)
		{
			track.m_EulerAngles = track.m_Rotation.eulerAngles;
			track.m_InfiniteClipOffsetEulerAngles = track.m_OpenClipOffsetRotation.eulerAngles;
		}

		public static void ConvertRootMotion(AnimationTrack track)
		{
			track.m_TrackOffset = TrackOffset.Auto;
			if (!track.m_ApplyOffsets)
			{
				track.m_Position = Vector3.zero;
				track.m_EulerAngles = Vector3.zero;
			}
		}

		public static void ConvertInfiniteTrack(AnimationTrack track)
		{
			track.m_InfiniteClip = track.m_AnimClip;
			track.m_AnimClip = null;
		}
	}

	[CompilerGenerated]
	private sealed class _003Cget_outputs_003Ed__49 : IEnumerable<PlayableBinding>, IEnumerable, IEnumerator<PlayableBinding>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private PlayableBinding _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public AnimationTrack _003C_003E4__this;

		PlayableBinding IEnumerator<PlayableBinding>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003Cget_outputs_003Ed__49(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			AnimationTrack animationTrack = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = AnimationPlayableBinding.Create(animationTrack.name, animationTrack);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<PlayableBinding> IEnumerable<PlayableBinding>.GetEnumerator()
		{
			_003Cget_outputs_003Ed__49 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003Cget_outputs_003Ed__49(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			return result;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<PlayableBinding>)this).GetEnumerator();
		}
	}

	private const string k_DefaultInfiniteClipName = "Recorded";

	private const string k_DefaultRecordableClipName = "Recorded";

	[SerializeField]
	[FormerlySerializedAs("m_OpenClipPreExtrapolation")]
	private TimelineClip.ClipExtrapolation m_InfiniteClipPreExtrapolation;

	[SerializeField]
	[FormerlySerializedAs("m_OpenClipPostExtrapolation")]
	private TimelineClip.ClipExtrapolation m_InfiniteClipPostExtrapolation;

	[SerializeField]
	[FormerlySerializedAs("m_OpenClipOffsetPosition")]
	private Vector3 m_InfiniteClipOffsetPosition = Vector3.zero;

	[SerializeField]
	[FormerlySerializedAs("m_OpenClipOffsetEulerAngles")]
	private Vector3 m_InfiniteClipOffsetEulerAngles = Vector3.zero;

	[SerializeField]
	[FormerlySerializedAs("m_OpenClipTimeOffset")]
	private double m_InfiniteClipTimeOffset;

	[SerializeField]
	[FormerlySerializedAs("m_OpenClipRemoveOffset")]
	private bool m_InfiniteClipRemoveOffset;

	[SerializeField]
	private bool m_InfiniteClipApplyFootIK = true;

	[SerializeField]
	[HideInInspector]
	private AnimationPlayableAsset.LoopMode mInfiniteClipLoop;

	[SerializeField]
	private MatchTargetFields m_MatchTargetFields = MatchTargetFieldConstants.All;

	[SerializeField]
	private Vector3 m_Position = Vector3.zero;

	[SerializeField]
	private Vector3 m_EulerAngles = Vector3.zero;

	[SerializeField]
	private AvatarMask m_AvatarMask;

	[SerializeField]
	private bool m_ApplyAvatarMask = true;

	[SerializeField]
	private TrackOffset m_TrackOffset;

	[SerializeField]
	[HideInInspector]
	private AnimationClip m_InfiniteClip;

	private static readonly Queue<Transform> s_CachedQueue = new Queue<Transform>(100);

	[SerializeField]
	[Obsolete("Use m_InfiniteClipOffsetEulerAngles Instead", false)]
	[HideInInspector]
	private Quaternion m_OpenClipOffsetRotation = Quaternion.identity;

	[SerializeField]
	[Obsolete("Use m_RotationEuler Instead", false)]
	[HideInInspector]
	private Quaternion m_Rotation = Quaternion.identity;

	[SerializeField]
	[Obsolete("Use m_RootTransformOffsetMode", false)]
	[HideInInspector]
	private bool m_ApplyOffsets;

	public Vector3 position
	{
		get
		{
			return m_Position;
		}
		set
		{
			m_Position = value;
		}
	}

	public Quaternion rotation
	{
		get
		{
			return Quaternion.Euler(m_EulerAngles);
		}
		set
		{
			m_EulerAngles = value.eulerAngles;
		}
	}

	public Vector3 eulerAngles
	{
		get
		{
			return m_EulerAngles;
		}
		set
		{
			m_EulerAngles = value;
		}
	}

	[Obsolete("applyOffset is deprecated. Use trackOffset instead", true)]
	public bool applyOffsets
	{
		get
		{
			return false;
		}
		set
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}
	}

	public TrackOffset trackOffset
	{
		get
		{
			return m_TrackOffset;
		}
		set
		{
			m_TrackOffset = value;
		}
	}

	public MatchTargetFields matchTargetFields
	{
		get
		{
			return m_MatchTargetFields;
		}
		set
		{
			m_MatchTargetFields = value & MatchTargetFieldConstants.All;
		}
	}

	public AnimationClip infiniteClip
	{
		get
		{
			return m_InfiniteClip;
		}
		internal set
		{
			m_InfiniteClip = value;
		}
	}

	internal bool infiniteClipRemoveOffset
	{
		get
		{
			return m_InfiniteClipRemoveOffset;
		}
		set
		{
			m_InfiniteClipRemoveOffset = value;
		}
	}

	public AvatarMask avatarMask
	{
		get
		{
			return m_AvatarMask;
		}
		set
		{
			m_AvatarMask = value;
		}
	}

	public bool applyAvatarMask
	{
		get
		{
			return m_ApplyAvatarMask;
		}
		set
		{
			m_ApplyAvatarMask = value;
		}
	}

	public override IEnumerable<PlayableBinding> outputs
	{
		[IteratorStateMachine(typeof(_003Cget_outputs_003Ed__49))]
		get
		{
			//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
			return new _003Cget_outputs_003Ed__49(-2)
			{
				_003C_003E4__this = this
			};
		}
	}

	public bool inClipMode
	{
		get
		{
			if (clips != null)
			{
				return clips.Length != 0;
			}
			return false;
		}
	}

	public Vector3 infiniteClipOffsetPosition
	{
		get
		{
			return m_InfiniteClipOffsetPosition;
		}
		set
		{
			m_InfiniteClipOffsetPosition = value;
		}
	}

	public Quaternion infiniteClipOffsetRotation
	{
		get
		{
			return Quaternion.Euler(m_InfiniteClipOffsetEulerAngles);
		}
		set
		{
			m_InfiniteClipOffsetEulerAngles = value.eulerAngles;
		}
	}

	public Vector3 infiniteClipOffsetEulerAngles
	{
		get
		{
			return m_InfiniteClipOffsetEulerAngles;
		}
		set
		{
			m_InfiniteClipOffsetEulerAngles = value;
		}
	}

	internal bool infiniteClipApplyFootIK
	{
		get
		{
			return m_InfiniteClipApplyFootIK;
		}
		set
		{
			m_InfiniteClipApplyFootIK = value;
		}
	}

	internal double infiniteClipTimeOffset
	{
		get
		{
			return m_InfiniteClipTimeOffset;
		}
		set
		{
			m_InfiniteClipTimeOffset = value;
		}
	}

	public TimelineClip.ClipExtrapolation infiniteClipPreExtrapolation
	{
		get
		{
			return m_InfiniteClipPreExtrapolation;
		}
		set
		{
			m_InfiniteClipPreExtrapolation = value;
		}
	}

	public TimelineClip.ClipExtrapolation infiniteClipPostExtrapolation
	{
		get
		{
			return m_InfiniteClipPostExtrapolation;
		}
		set
		{
			m_InfiniteClipPostExtrapolation = value;
		}
	}

	internal AnimationPlayableAsset.LoopMode infiniteClipLoop
	{
		get
		{
			return mInfiniteClipLoop;
		}
		set
		{
			mInfiniteClipLoop = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("openClipOffsetPosition has been deprecated. Use infiniteClipOffsetPosition instead. (UnityUpgradable) -> infiniteClipOffsetPosition", true)]
	public Vector3 openClipOffsetPosition
	{
		get
		{
			return infiniteClipOffsetPosition;
		}
		set
		{
			infiniteClipOffsetPosition = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("openClipOffsetRotation has been deprecated. Use infiniteClipOffsetRotation instead. (UnityUpgradable) -> infiniteClipOffsetRotation", true)]
	public Quaternion openClipOffsetRotation
	{
		get
		{
			return infiniteClipOffsetRotation;
		}
		set
		{
			infiniteClipOffsetRotation = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("openClipOffsetEulerAngles has been deprecated. Use infiniteClipOffsetEulerAngles instead. (UnityUpgradable) -> infiniteClipOffsetEulerAngles", true)]
	public Vector3 openClipOffsetEulerAngles
	{
		get
		{
			return infiniteClipOffsetEulerAngles;
		}
		set
		{
			infiniteClipOffsetEulerAngles = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("openClipPreExtrapolation has been deprecated. Use infiniteClipPreExtrapolation instead. (UnityUpgradable) -> infiniteClipPreExtrapolation", true)]
	public TimelineClip.ClipExtrapolation openClipPreExtrapolation
	{
		get
		{
			return infiniteClipPreExtrapolation;
		}
		set
		{
			infiniteClipPreExtrapolation = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("openClipPostExtrapolation has been deprecated. Use infiniteClipPostExtrapolation instead. (UnityUpgradable) -> infiniteClipPostExtrapolation", true)]
	public TimelineClip.ClipExtrapolation openClipPostExtrapolation
	{
		get
		{
			return infiniteClipPostExtrapolation;
		}
		set
		{
			infiniteClipPostExtrapolation = value;
		}
	}

	internal override bool CanCompileClips()
	{
		if (!muted)
		{
			if (m_Clips.Count <= 0)
			{
				if (m_InfiniteClip != null)
				{
					return !m_InfiniteClip.empty;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	[ContextMenu("Reset Offsets")]
	private void ResetOffsets()
	{
		m_Position = Vector3.zero;
		m_EulerAngles = Vector3.zero;
		UpdateClipOffsets();
	}

	public TimelineClip CreateClip(AnimationClip clip)
	{
		if (clip == null)
		{
			return null;
		}
		TimelineClip timelineClip = CreateClip<AnimationPlayableAsset>();
		AssignAnimationClip(timelineClip, clip);
		return timelineClip;
	}

	public void CreateInfiniteClip(string infiniteClipName)
	{
		if (inClipMode)
		{
			Debug.LogWarning("CreateInfiniteClip cannot create an infinite clip for an AnimationTrack that contains one or more Timeline Clips.");
		}
		else if (!(m_InfiniteClip != null))
		{
			m_InfiniteClip = TimelineCreateUtilities.CreateAnimationClipForTrack(string.IsNullOrEmpty(infiniteClipName) ? "Recorded" : infiniteClipName, this, isLegacy: false);
		}
	}

	public TimelineClip CreateRecordableClip(string animClipName)
	{
		AnimationClip clip = TimelineCreateUtilities.CreateAnimationClipForTrack(string.IsNullOrEmpty(animClipName) ? "Recorded" : animClipName, this, isLegacy: false);
		TimelineClip timelineClip = CreateClip(clip);
		timelineClip.displayName = animClipName;
		timelineClip.recordable = true;
		timelineClip.start = 0.0;
		timelineClip.duration = 1.0;
		AnimationPlayableAsset animationPlayableAsset = timelineClip.asset as AnimationPlayableAsset;
		if (animationPlayableAsset != null)
		{
			animationPlayableAsset.removeStartOffset = false;
		}
		return timelineClip;
	}

	protected override void OnCreateClip(TimelineClip clip)
	{
		TimelineClip.ClipExtrapolation clipExtrapolation = TimelineClip.ClipExtrapolation.None;
		if (!isSubTrack)
		{
			clipExtrapolation = TimelineClip.ClipExtrapolation.Hold;
		}
		clip.preExtrapolationMode = clipExtrapolation;
		clip.postExtrapolationMode = clipExtrapolation;
	}

	protected internal override int CalculateItemsHash()
	{
		return TrackAsset.GetAnimationClipHash(m_InfiniteClip).CombineHash(base.CalculateItemsHash());
	}

	internal void UpdateClipOffsets()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	private Playable CompileTrackPlayable(PlayableGraph graph, AnimationTrack track, GameObject go, IntervalTree<RuntimeElement> tree, AppliedOffsetMode mode)
	{
		AnimationMixerPlayable animationMixerPlayable = AnimationMixerPlayable.Create(graph, track.clips.Length);
		for (int i = 0; i < track.clips.Length; i++)
		{
			TimelineClip timelineClip = track.clips[i];
			PlayableAsset playableAsset = timelineClip.asset as PlayableAsset;
			if (!(playableAsset == null))
			{
				AnimationPlayableAsset animationPlayableAsset = playableAsset as AnimationPlayableAsset;
				if (animationPlayableAsset != null)
				{
					animationPlayableAsset.appliedOffsetMode = mode;
				}
				Playable playable = playableAsset.CreatePlayable(graph, go);
				if (playable.IsValid())
				{
					RuntimeClip item = new RuntimeClip(timelineClip, playable, animationMixerPlayable);
					tree.Add(item);
					graph.Connect(playable, 0, animationMixerPlayable, i);
					animationMixerPlayable.SetInputWeight(i, 0f);
				}
			}
		}
		if (!track.AnimatesRootTransform())
		{
			return animationMixerPlayable;
		}
		return ApplyTrackOffset(graph, animationMixerPlayable, go, mode);
	}

	Playable ILayerable.CreateLayerMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/<< 3)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Read out of bounds.*/;
	}

	internal override Playable CreateMixerPlayableGraph(PlayableGraph graph, GameObject go, IntervalTree<RuntimeElement> tree)
	{
		if (isSubTrack)
		{
			throw new InvalidOperationException("Nested animation tracks should never be asked to create a graph directly");
		}
		List<AnimationTrack> list = new List<AnimationTrack>();
		if (CanCompileClips())
		{
			list.Add(this);
		}
		Transform genericRootNode = GetGenericRootNode(go);
		bool flag = AnimatesRootTransform();
		bool flag2 = flag && !IsRootTransformDisabledByMask(go, genericRootNode);
		foreach (TrackAsset childTrack in GetChildTracks())
		{
			AnimationTrack animationTrack = childTrack as AnimationTrack;
			if (animationTrack != null && animationTrack.CanCompileClips())
			{
				bool flag3 = animationTrack.AnimatesRootTransform();
				flag |= animationTrack.AnimatesRootTransform();
				flag2 |= flag3 && !animationTrack.IsRootTransformDisabledByMask(go, genericRootNode);
				list.Add(animationTrack);
			}
		}
		AppliedOffsetMode offsetMode = GetOffsetMode(go, flag2);
		int defaultBlendCount = GetDefaultBlendCount();
		AnimationLayerMixerPlayable animationLayerMixerPlayable = CreateGroupMixer(graph, go, list.Count + defaultBlendCount);
		for (int i = 0; i < list.Count; i++)
		{
			int num = i + defaultBlendCount;
			AppliedOffsetMode mode = offsetMode;
			if (offsetMode != AppliedOffsetMode.NoRootTransform && list.get_Item(i).IsRootTransformDisabledByMask(go, genericRootNode))
			{
				mode = AppliedOffsetMode.NoRootTransform;
			}
			Playable source = (list.get_Item(i).inClipMode ? CompileTrackPlayable(graph, list.get_Item(i), go, tree, mode) : list.get_Item(i).CreateInfiniteTrackPlayable(graph, go, tree, mode));
			graph.Connect(source, 0, animationLayerMixerPlayable, num);
			animationLayerMixerPlayable.SetInputWeight(num, (!list.get_Item(i).inClipMode) ? 1 : 0);
			if (list.get_Item(i).applyAvatarMask && list.get_Item(i).avatarMask != null)
			{
				animationLayerMixerPlayable.SetLayerMaskFromAvatarMask((uint)num, list.get_Item(i).avatarMask);
			}
		}
		bool flag4 = RequiresMotionXPlayable(offsetMode, go);
		flag4 |= defaultBlendCount > 0 && RequiresMotionXPlayable(GetOffsetMode(go, flag), go);
		AttachDefaultBlend(graph, animationLayerMixerPlayable, flag4);
		Playable playable = animationLayerMixerPlayable;
		if (flag4)
		{
			UnityEngine.Animations.AnimationMotionXToDeltaPlayable animationMotionXToDeltaPlayable = UnityEngine.Animations.AnimationMotionXToDeltaPlayable.Create(graph);
			graph.Connect(playable, 0, animationMotionXToDeltaPlayable, 0);
			animationMotionXToDeltaPlayable.SetInputWeight(0, 1f);
			animationMotionXToDeltaPlayable.SetAbsoluteMotion(UsesAbsoluteMotion(offsetMode));
			playable = animationMotionXToDeltaPlayable;
		}
		return playable;
	}

	private int GetDefaultBlendCount()
	{
		return 0;
	}

	private void AttachDefaultBlend(PlayableGraph graph, AnimationLayerMixerPlayable mixer, bool requireOffset)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	private Playable AttachOffsetPlayable(PlayableGraph graph, Playable playable, Vector3 pos, Quaternion rot)
	{
		UnityEngine.Animations.AnimationOffsetPlayable animationOffsetPlayable = UnityEngine.Animations.AnimationOffsetPlayable.Create(graph, pos, rot, 1);
		animationOffsetPlayable.SetInputWeight(0, 1f);
		graph.Connect(playable, 0, animationOffsetPlayable, 0);
		return animationOffsetPlayable;
	}

	private bool RequiresMotionXPlayable(AppliedOffsetMode mode, GameObject gameObject)
	{
		switch (mode)
		{
		case AppliedOffsetMode.NoRootTransform:
			return false;
		case AppliedOffsetMode.SceneOffsetLegacy:
		{
			Animator binding = GetBinding((gameObject != null) ? gameObject.GetComponent<PlayableDirector>() : null);
			if (binding != null)
			{
				return binding.hasRootMotion;
			}
			return false;
		}
		default:
			return true;
		}
	}

	private static bool UsesAbsoluteMotion(AppliedOffsetMode mode)
	{
		if (mode != AppliedOffsetMode.SceneOffset)
		{
			return mode != AppliedOffsetMode.SceneOffsetLegacy;
		}
		return false;
	}

	private bool HasController(GameObject gameObject)
	{
		Animator binding = GetBinding((gameObject != null) ? gameObject.GetComponent<PlayableDirector>() : null);
		if (binding != null)
		{
			return binding.runtimeAnimatorController != null;
		}
		return false;
	}

	internal Animator GetBinding(PlayableDirector director)
	{
		if (director == null)
		{
			return null;
		}
		Object key = this;
		if (isSubTrack)
		{
			key = parent;
		}
		Object obj = null;
		if (director != null)
		{
			obj = director.GetGenericBinding(key);
		}
		Animator animator = null;
		if (obj != null)
		{
			animator = obj as Animator;
			GameObject gameObject = obj as GameObject;
			if (animator == null && gameObject != null)
			{
				animator = gameObject.GetComponent<Animator>();
			}
		}
		return animator;
	}

	private static AnimationLayerMixerPlayable CreateGroupMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		return AnimationLayerMixerPlayable.Create(graph, inputCount);
	}

	private Playable CreateInfiniteTrackPlayable(PlayableGraph graph, GameObject go, IntervalTree<RuntimeElement> tree, AppliedOffsetMode mode)
	{
		if (m_InfiniteClip == null)
		{
			return Playable.Null;
		}
		AnimationMixerPlayable animationMixerPlayable = AnimationMixerPlayable.Create(graph, 1);
		Playable playable = AnimationPlayableAsset.CreatePlayable(graph, m_InfiniteClip, m_InfiniteClipOffsetPosition, m_InfiniteClipOffsetEulerAngles, removeStartOffset: false, mode, infiniteClipApplyFootIK, AnimationPlayableAsset.LoopMode.Off);
		if (playable.IsValid())
		{
			tree.Add(new InfiniteRuntimeClip(playable));
			graph.Connect(playable, 0, animationMixerPlayable, 0);
			animationMixerPlayable.SetInputWeight(0, 1f);
		}
		if (!AnimatesRootTransform())
		{
			return animationMixerPlayable;
		}
		return (isSubTrack ? ((AnimationTrack)parent) : this).ApplyTrackOffset(graph, animationMixerPlayable, go, mode);
	}

	private Playable ApplyTrackOffset(PlayableGraph graph, Playable root, GameObject go, AppliedOffsetMode mode)
	{
		if (mode == AppliedOffsetMode.SceneOffsetLegacy || mode == AppliedOffsetMode.SceneOffset || mode == AppliedOffsetMode.NoRootTransform)
		{
			return root;
		}
		Vector3 vector = position;
		Quaternion quaternion = rotation;
		UnityEngine.Animations.AnimationOffsetPlayable animationOffsetPlayable = UnityEngine.Animations.AnimationOffsetPlayable.Create(graph, vector, quaternion, 1);
		graph.Connect(root, 0, animationOffsetPlayable, 0);
		animationOffsetPlayable.SetInputWeight(0, 1f);
		return animationOffsetPlayable;
	}

	internal override void GetEvaluationTime(out double outStart, out double outDuration)
	{
		if (inClipMode)
		{
			base.GetEvaluationTime(out outStart, out outDuration);
			return;
		}
		outStart = 0.0;
		outDuration = TimelineClip.kMaxTimeValue;
	}

	internal override void GetSequenceTime(out double outStart, out double outDuration)
	{
		if (inClipMode)
		{
			base.GetSequenceTime(out outStart, out outDuration);
			return;
		}
		outStart = 0.0;
		outDuration = Math.Max(GetNotificationDuration(), TimeUtility.GetAnimationClipLength(m_InfiniteClip));
	}

	private void AssignAnimationClip(TimelineClip clip, AnimationClip animClip)
	{
		if (clip == null || animClip == null)
		{
			return;
		}
		if (animClip.legacy)
		{
			throw new InvalidOperationException("Legacy Animation Clips are not supported");
		}
		AnimationPlayableAsset animationPlayableAsset = clip.asset as AnimationPlayableAsset;
		if (animationPlayableAsset != null)
		{
			animationPlayableAsset.clip = animClip;
			animationPlayableAsset.name = animClip.name;
			double num = animationPlayableAsset.duration;
			if (!double.IsInfinity(num) && num >= TimelineClip.kMinDuration && num < TimelineClip.kMaxTimeValue)
			{
				clip.duration = num;
			}
		}
		clip.displayName = animClip.name;
	}

	public override void GatherProperties(PlayableDirector director, IPropertyCollector driver)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	private void GetAnimationClips(List<AnimationClip> animClips)
	{
		TimelineClip[] array = clips;
		for (int i = 0; i < array.Length; i++)
		{
			AnimationPlayableAsset animationPlayableAsset = array[i].asset as AnimationPlayableAsset;
			if (animationPlayableAsset != null && animationPlayableAsset.clip != null)
			{
				animClips.Add(animationPlayableAsset.clip);
			}
		}
		if (m_InfiniteClip != null)
		{
			animClips.Add(m_InfiniteClip);
		}
		foreach (TrackAsset childTrack in GetChildTracks())
		{
			AnimationTrack animationTrack = childTrack as AnimationTrack;
			if (animationTrack != null)
			{
				animationTrack.GetAnimationClips(animClips);
			}
		}
	}

	private AppliedOffsetMode GetOffsetMode(GameObject go, bool animatesRootTransform)
	{
		if (!animatesRootTransform)
		{
			return AppliedOffsetMode.NoRootTransform;
		}
		if (m_TrackOffset == TrackOffset.ApplyTransformOffsets)
		{
			return AppliedOffsetMode.TransformOffset;
		}
		if (m_TrackOffset == TrackOffset.ApplySceneOffsets)
		{
			if (!Application.isPlaying)
			{
				return AppliedOffsetMode.SceneOffsetEditor;
			}
			return AppliedOffsetMode.SceneOffset;
		}
		if (HasController(go))
		{
			if (!Application.isPlaying)
			{
				return AppliedOffsetMode.SceneOffsetLegacyEditor;
			}
			return AppliedOffsetMode.SceneOffsetLegacy;
		}
		return AppliedOffsetMode.TransformOffsetLegacy;
	}

	private bool IsRootTransformDisabledByMask(GameObject gameObject, Transform genericRootNode)
	{
		if (avatarMask == null || !applyAvatarMask)
		{
			return false;
		}
		Animator binding = GetBinding((gameObject != null) ? gameObject.GetComponent<PlayableDirector>() : null);
		if (binding == null)
		{
			return false;
		}
		if (binding.isHuman)
		{
			return !avatarMask.GetHumanoidBodyPartActive(AvatarMaskBodyPart.Root);
		}
		if (avatarMask.transformCount == 0)
		{
			return false;
		}
		if (genericRootNode == null)
		{
			if (string.IsNullOrEmpty(avatarMask.GetTransformPath(0)))
			{
				return !avatarMask.GetTransformActive(0);
			}
			return false;
		}
		for (int i = 0; i < avatarMask.transformCount; i++)
		{
			if (genericRootNode == binding.transform.Find(avatarMask.GetTransformPath(i)))
			{
				return !avatarMask.GetTransformActive(i);
			}
		}
		return false;
	}

	private Transform GetGenericRootNode(GameObject gameObject)
	{
		Animator binding = GetBinding((gameObject != null) ? gameObject.GetComponent<PlayableDirector>() : null);
		if (binding == null)
		{
			return null;
		}
		if (binding.isHuman)
		{
			return null;
		}
		if (binding.avatar == null)
		{
			return null;
		}
		string rootMotionBoneName = binding.avatar.humanDescription.m_RootMotionBoneName;
		if (rootMotionBoneName == binding.name || string.IsNullOrEmpty(rootMotionBoneName))
		{
			return null;
		}
		return FindInHierarchyBreadthFirst(binding.transform, rootMotionBoneName);
	}

	internal bool AnimatesRootTransform()
	{
		if (AnimationPlayableAsset.HasRootTransforms(m_InfiniteClip))
		{
			return true;
		}
		foreach (TimelineClip clip in GetClips())
		{
			AnimationPlayableAsset animationPlayableAsset = clip.asset as AnimationPlayableAsset;
			if (animationPlayableAsset != null && animationPlayableAsset.hasRootTransforms)
			{
				return true;
			}
		}
		return false;
	}

	private static Transform FindInHierarchyBreadthFirst(Transform t, string name)
	{
		s_CachedQueue.Clear();
		s_CachedQueue.Enqueue(t);
		while (s_CachedQueue.Count > 0)
		{
			Transform transform = s_CachedQueue.Dequeue();
			if (transform.name == name)
			{
				return transform;
			}
			for (int i = 0; i < transform.childCount; i++)
			{
				s_CachedQueue.Enqueue(transform.GetChild(i));
			}
		}
		return null;
	}

	internal override void OnUpgradeFromVersion(int oldVersion)
	{
		if (oldVersion < 1)
		{
			AnimationTrackUpgrade.ConvertRotationsToEuler(this);
		}
		if (oldVersion < 2)
		{
			AnimationTrackUpgrade.ConvertRootMotion(this);
		}
		if (oldVersion < 3)
		{
			AnimationTrackUpgrade.ConvertInfiniteTrack(this);
		}
	}
}
