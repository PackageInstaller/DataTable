using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Serialization;

namespace UnityEngine.Timeline;

[Serializable]
[IgnoreOnPlayableTrack]
public abstract class TrackAsset : PlayableAsset, ISerializationCallbackReceiver, IPropertyPreview, ICurvesOwner
{
	internal enum Versions
	{
		Initial,
		RotationAsEuler,
		RootMotionUpgrade,
		AnimatedTrackProperties
	}

	private static class TrackAssetUpgrade
	{
	}

	private struct TransientBuildData
	{
		public List<TrackAsset> trackList;

		public List<TimelineClip> clipList;

		public List<IMarker> markerList;

		public static TransientBuildData Create()
		{
			return new TransientBuildData
			{
				trackList = new List<TrackAsset>(20),
				clipList = new List<TimelineClip>(500),
				markerList = new List<IMarker>(100)
			};
		}

		public void Clear()
		{
			trackList.Clear();
			clipList.Clear();
			markerList.Clear();
		}
	}

	[CompilerGenerated]
	private sealed class _003Cget_outputs_003Ed__66 : IEnumerable<PlayableBinding>, IEnumerable, IEnumerator<PlayableBinding>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private PlayableBinding _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public TrackAsset _003C_003E4__this;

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
		public _003Cget_outputs_003Ed__66(int _003C_003E1__state)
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
			TrackAsset trackAsset = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				if (!s_TrackBindingTypeAttributeCache.TryGetValue(trackAsset.GetType(), out var value))
				{
					value = (TrackBindingTypeAttribute)Attribute.GetCustomAttribute(trackAsset.GetType(), typeof(TrackBindingTypeAttribute));
					s_TrackBindingTypeAttributeCache.Add(trackAsset.GetType(), value);
				}
				Type type = value?.type;
				_003C_003E2__current = ScriptPlayableBinding.Create(trackAsset.name, trackAsset, type);
				_003C_003E1__state = 1;
				return true;
			}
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
			_003Cget_outputs_003Ed__66 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003Cget_outputs_003Ed__66(0)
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

	private const int k_LatestVersion = 3;

	[SerializeField]
	[HideInInspector]
	private int m_Version;

	[Obsolete("Please use m_InfiniteClip (on AnimationTrack) instead.", false)]
	[SerializeField]
	[HideInInspector]
	[FormerlySerializedAs("m_animClip")]
	internal AnimationClip m_AnimClip;

	private static TransientBuildData s_BuildData = TransientBuildData.Create();

	internal const string kDefaultCurvesName = "Track Parameters";

	[SerializeField]
	[HideInInspector]
	private bool m_Locked;

	[SerializeField]
	[HideInInspector]
	private bool m_Muted;

	[SerializeField]
	[HideInInspector]
	private string m_CustomPlayableFullTypename = string.Empty;

	[SerializeField]
	[HideInInspector]
	private AnimationClip m_Curves;

	[SerializeField]
	[HideInInspector]
	private PlayableAsset m_Parent;

	[SerializeField]
	[HideInInspector]
	private List<ScriptableObject> m_Children;

	[NonSerialized]
	private int m_ItemsHash;

	[NonSerialized]
	private TimelineClip[] m_ClipsCache;

	private DiscreteTime m_Start;

	private DiscreteTime m_End;

	private bool m_CacheSorted;

	private bool? m_SupportsNotifications;

	private static TrackAsset[] s_EmptyCache = new TrackAsset[0];

	private IEnumerable<TrackAsset> m_ChildTrackCache;

	private static Dictionary<Type, TrackBindingTypeAttribute> s_TrackBindingTypeAttributeCache = new Dictionary<Type, TrackBindingTypeAttribute>();

	[SerializeField]
	[HideInInspector]
	protected internal List<TimelineClip> m_Clips = new List<TimelineClip>();

	[SerializeField]
	[HideInInspector]
	private MarkerList m_Markers = new MarkerList(0);

	public double start
	{
		get
		{
			UpdateDuration();
			return (double)m_Start;
		}
	}

	public double end
	{
		get
		{
			UpdateDuration();
			return (double)m_End;
		}
	}

	public sealed override double duration
	{
		get
		{
			UpdateDuration();
			return (double)(m_End - m_Start);
		}
	}

	public bool muted
	{
		get
		{
			return m_Muted;
		}
		set
		{
			m_Muted = value;
		}
	}

	public bool mutedInHierarchy
	{
		get
		{
			if (muted)
			{
				return true;
			}
			TrackAsset trackAsset = this;
			while (trackAsset.parent as TrackAsset != null)
			{
				trackAsset = (TrackAsset)trackAsset.parent;
				if (trackAsset as GroupTrack != null)
				{
					return trackAsset.mutedInHierarchy;
				}
			}
			return false;
		}
	}

	public TimelineAsset timelineAsset
	{
		get
		{
			TrackAsset trackAsset = this;
			while (trackAsset != null)
			{
				if (trackAsset.parent == null)
				{
					return null;
				}
				TimelineAsset timelineAsset = trackAsset.parent as TimelineAsset;
				if (timelineAsset != null)
				{
					return timelineAsset;
				}
				trackAsset = trackAsset.parent as TrackAsset;
			}
			return null;
		}
	}

	public PlayableAsset parent
	{
		get
		{
			return m_Parent;
		}
		internal set
		{
			m_Parent = value;
		}
	}

	internal TimelineClip[] clips
	{
		get
		{
			if (m_Clips == null)
			{
				m_Clips = new List<TimelineClip>();
			}
			if (m_ClipsCache == null)
			{
				m_CacheSorted = false;
				m_ClipsCache = m_Clips.ToArray();
			}
			return m_ClipsCache;
		}
	}

	public virtual bool isEmpty
	{
		get
		{
			if (!hasClips && !hasCurves)
			{
				return GetMarkerCount() == 0;
			}
			return false;
		}
	}

	public bool hasClips
	{
		get
		{
			if (m_Clips != null)
			{
				return m_Clips.Count != 0;
			}
			return false;
		}
	}

	public bool hasCurves
	{
		get
		{
			if (m_Curves != null)
			{
				return !m_Curves.empty;
			}
			return false;
		}
	}

	public bool isSubTrack
	{
		get
		{
			TrackAsset trackAsset = parent as TrackAsset;
			if (trackAsset != null)
			{
				return trackAsset.GetType() == GetType();
			}
			return false;
		}
	}

	public override IEnumerable<PlayableBinding> outputs
	{
		[IteratorStateMachine(typeof(_003Cget_outputs_003Ed__66))]
		get
		{
			//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
			return new _003Cget_outputs_003Ed__66(-2)
			{
				_003C_003E4__this = this
			};
		}
	}

	internal string customPlayableTypename
	{
		get
		{
			return m_CustomPlayableFullTypename;
		}
		set
		{
			m_CustomPlayableFullTypename = value;
		}
	}

	public AnimationClip curves
	{
		get
		{
			return m_Curves;
		}
		internal set
		{
			m_Curves = value;
		}
	}

	string ICurvesOwner.defaultCurvesName => "Track Parameters";

	Object ICurvesOwner.asset
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	Object ICurvesOwner.assetOwner => timelineAsset;

	TrackAsset ICurvesOwner.targetTrack
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	internal List<ScriptableObject> subTracksObjects => m_Children;

	public bool locked
	{
		get
		{
			return m_Locked;
		}
		set
		{
			m_Locked = value;
		}
	}

	public bool lockedInHierarchy
	{
		get
		{
			if (locked)
			{
				return true;
			}
			TrackAsset trackAsset = this;
			while (trackAsset.parent as TrackAsset != null)
			{
				trackAsset = (TrackAsset)trackAsset.parent;
				if (trackAsset as GroupTrack != null)
				{
					return trackAsset.lockedInHierarchy;
				}
			}
			return false;
		}
	}

	public bool supportsNotifications
	{
		get
		{
			if (!m_SupportsNotifications.HasValue)
			{
				m_SupportsNotifications = NotificationUtilities.TrackTypeSupportsNotifications(GetType());
			}
			return m_SupportsNotifications.Value;
		}
	}

	internal static event Action<TimelineClip, GameObject, Playable> OnClipPlayableCreate;

	internal static event Action<TrackAsset, GameObject, Playable> OnTrackAnimationPlayableCreate;

	protected virtual void OnBeforeTrackSerialize()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	protected virtual void OnAfterTrackDeserialize()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	internal virtual void OnUpgradeFromVersion(int oldVersion)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
		m_Version = 3;
		if (m_Children != null)
		{
			for (int num = m_Children.Count - 1; num >= 0; num--)
			{
				TrackAsset trackAsset = m_Children.get_Item(num) as TrackAsset;
				if (trackAsset != null && trackAsset.parent != this)
				{
					trackAsset.parent = this;
				}
			}
		}
		OnBeforeTrackSerialize();
	}

	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
		m_ClipsCache = null;
		Invalidate();
		if (m_Version < 3)
		{
			UpgradeToLatestVersion();
			OnUpgradeFromVersion(m_Version);
		}
		foreach (IMarker marker in GetMarkers())
		{
			marker.Initialize(this);
		}
		OnAfterTrackDeserialize();
	}

	private void UpgradeToLatestVersion()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public IEnumerable<TimelineClip> GetClips()
	{
		return clips;
	}

	public TimelineClip GetClips(int index)
	{
		if (index >= m_Clips.Count)
		{
			return null;
		}
		return m_Clips.get_Item(index);
	}

	public IEnumerable<TrackAsset> GetChildTracks()
	{
		UpdateChildTrackCache();
		return m_ChildTrackCache;
	}

	private void __internalAwake()
	{
		if (m_Clips == null)
		{
			m_Clips = new List<TimelineClip>();
		}
		m_ChildTrackCache = null;
		if (m_Children == null)
		{
			m_Children = new List<ScriptableObject>();
		}
	}

	public void CreateCurves(string curvesClipName)
	{
		if (!(m_Curves != null))
		{
			m_Curves = TimelineCreateUtilities.CreateAnimationClipForTrack(string.IsNullOrEmpty(curvesClipName) ? "Track Parameters" : curvesClipName, this, isLegacy: true);
		}
	}

	public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		return Playable.Create(graph, inputCount);
	}

	public sealed override Playable CreatePlayable(PlayableGraph graph, GameObject go)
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

	public TimelineClip CreateDefaultClip()
	{
		object[] customAttributes = GetType().GetCustomAttributes(typeof(TrackClipTypeAttribute), inherit: true);
		Type type = null;
		object[] array = customAttributes;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] is TrackClipTypeAttribute trackClipTypeAttribute && typeof(IPlayableAsset).IsAssignableFrom(trackClipTypeAttribute.inspectedType) && typeof(ScriptableObject).IsAssignableFrom(trackClipTypeAttribute.inspectedType))
			{
				type = trackClipTypeAttribute.inspectedType;
				break;
			}
		}
		if (type == null)
		{
			Debug.LogWarning("Cannot create a default clip for type " + GetType());
			return null;
		}
		return CreateAndAddNewClipOfType(type);
	}

	public TimelineClip CreateClip<T>() where T : ScriptableObject, IPlayableAsset
	{
		return CreateClip(typeof(T));
	}

	public bool DeleteClip(TimelineClip clip)
	{
		if (!m_Clips.Contains(clip))
		{
			throw new InvalidOperationException("Cannot delete clip since it is not a child of the TrackAsset.");
		}
		if (timelineAsset != null)
		{
			return timelineAsset.DeleteClip(clip);
		}
		return false;
	}

	public IMarker CreateMarker(Type type, double time)
	{
		return m_Markers.CreateMarker(type, time, this);
	}

	public T CreateMarker<T>(double time) where T : ScriptableObject, IMarker
	{
		return (T)CreateMarker(typeof(T), time);
	}

	public bool DeleteMarker(IMarker marker)
	{
		return m_Markers.Remove(marker);
	}

	public IEnumerable<IMarker> GetMarkers()
	{
		return m_Markers.GetMarkers();
	}

	public int GetMarkerCount()
	{
		return m_Markers.Count;
	}

	public IMarker GetMarker(int idx)
	{
		return m_Markers[idx];
	}

	internal TimelineClip CreateClip(Type requestedType)
	{
		if (ValidateClipType(requestedType))
		{
			return CreateAndAddNewClipOfType(requestedType);
		}
		throw new InvalidOperationException(string.Concat(new object[4]
		{
			"Clips of type ",
			requestedType,
			" are not permitted on tracks of type ",
			GetType()
		}));
	}

	internal TimelineClip CreateAndAddNewClipOfType(Type requestedType)
	{
		TimelineClip timelineClip = CreateClipOfType(requestedType);
		AddClip(timelineClip);
		return timelineClip;
	}

	internal TimelineClip CreateClipOfType(Type requestedType)
	{
		if (!ValidateClipType(requestedType))
		{
			throw new InvalidOperationException(string.Concat(new object[4]
			{
				"Clips of type ",
				requestedType,
				" are not permitted on tracks of type ",
				GetType()
			}));
		}
		ScriptableObject scriptableObject = ScriptableObject.CreateInstance(requestedType);
		if (scriptableObject == null)
		{
			throw new InvalidOperationException("Could not create an instance of the ScriptableObject type " + requestedType.Name);
		}
		scriptableObject.name = requestedType.Name;
		TimelineCreateUtilities.SaveAssetIntoObject(scriptableObject, this);
		return CreateClipFromAsset(scriptableObject);
	}

	internal TimelineClip CreateClipFromPlayableAsset(IPlayableAsset asset)
	{
		if (asset == null)
		{
			throw new ArgumentNullException("asset");
		}
		if (asset as ScriptableObject == null)
		{
			throw new ArgumentException("CreateClipFromPlayableAsset  only supports ScriptableObject-derived Types");
		}
		if (!ValidateClipType(asset.GetType()))
		{
			throw new InvalidOperationException(string.Concat(new object[4]
			{
				"Clips of type ",
				asset.GetType(),
				" are not permitted on tracks of type ",
				GetType()
			}));
		}
		return CreateClipFromAsset(asset as ScriptableObject);
	}

	private TimelineClip CreateClipFromAsset(ScriptableObject playableAsset)
	{
		TimelineClip timelineClip = CreateNewClipContainerInternal();
		timelineClip.displayName = playableAsset.name;
		timelineClip.asset = playableAsset;
		if (playableAsset is IPlayableAsset { duration: var num } && !double.IsInfinity(num) && num > 0.0)
		{
			timelineClip.duration = Math.Min(Math.Max(num, TimelineClip.kMinDuration), TimelineClip.kMaxTimeValue);
		}
		try
		{
			OnCreateClip(timelineClip);
			return timelineClip;
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message, playableAsset);
			return null;
		}
	}

	internal IEnumerable<ScriptableObject> GetMarkersRaw()
	{
		return m_Markers.GetRawMarkerList();
	}

	internal void ClearMarkers()
	{
		m_Markers.Clear();
	}

	internal void AddMarker(ScriptableObject e)
	{
		m_Markers.Add(e);
	}

	internal bool DeleteMarkerRaw(ScriptableObject marker)
	{
		return m_Markers.Remove(marker, timelineAsset, this);
	}

	private int GetTimeRangeHash()
	{
		double num = double.MaxValue;
		double num2 = double.MinValue;
		_ = m_Markers.Count;
		for (int i = 0; i < m_Markers.Count; i++)
		{
			IMarker marker = m_Markers[i];
			if (marker is INotification)
			{
				if (marker.time < num)
				{
					num = marker.time;
				}
				if (marker.time > num2)
				{
					num2 = marker.time;
				}
			}
		}
		return num.GetHashCode().CombineHash(num2.GetHashCode());
	}

	internal void AddClip(TimelineClip newClip)
	{
		if (!m_Clips.Contains(newClip))
		{
			m_Clips.Add(newClip);
			m_ClipsCache = null;
		}
	}

	private Playable CreateNotificationsPlayable(PlayableGraph graph, Playable mixerPlayable, GameObject go, Playable timelinePlayable)
	{
		s_BuildData.markerList.Clear();
		GatherNotifications(s_BuildData.markerList);
		DirectorWrapMode extrapolationMode = DirectorWrapMode.None;
		if (go.TryGetComponent<PlayableDirector>(out var component))
		{
			extrapolationMode = component.extrapolationMode;
		}
		double num = timelineAsset.duration;
		ScriptPlayable<TimeNotificationBehaviour> scriptPlayable = NotificationUtilities.CreateNotificationsPlayable(graph, s_BuildData.markerList, num, extrapolationMode);
		if (scriptPlayable.IsValid())
		{
			scriptPlayable.GetBehaviour().timeSource = timelinePlayable;
			if (mixerPlayable.IsValid())
			{
				scriptPlayable.SetInputCount(1);
				graph.Connect(mixerPlayable, 0, scriptPlayable, 0);
				scriptPlayable.SetInputWeight(mixerPlayable, 1f);
			}
		}
		return scriptPlayable;
	}

	internal Playable CreatePlayableGraph(PlayableGraph graph, GameObject go, IntervalTree<RuntimeElement> tree, Playable timelinePlayable)
	{
		UpdateDuration();
		Playable playable = Playable.Null;
		if (CanCreateMixerRecursive())
		{
			playable = CreateMixerPlayableGraph(graph, go, tree);
		}
		Playable playable2 = CreateNotificationsPlayable(graph, playable, go, timelinePlayable);
		s_BuildData.Clear();
		if (!playable2.IsValid() && !playable.IsValid())
		{
			Debug.LogErrorFormat("Track {0} of type {1} has no notifications and returns an invalid mixer Playable", name, GetType().FullName);
			return Playable.Create(graph);
		}
		if (!playable2.IsValid())
		{
			return playable;
		}
		return playable2;
	}

	internal virtual Playable CompileClips(PlayableGraph graph, GameObject go, IList<TimelineClip> timelineClips, IntervalTree<RuntimeElement> tree)
	{
		Playable playable = CreateTrackMixer(graph, go, timelineClips.Count);
		for (int i = 0; i < timelineClips.Count; i++)
		{
			Playable playable2 = CreatePlayable(graph, go, timelineClips.get_Item(i));
			if (playable2.IsValid())
			{
				playable2.SetDuration(timelineClips.get_Item(i).duration);
				RuntimeClip item = new RuntimeClip(timelineClips.get_Item(i), playable2, playable);
				tree.Add(item);
				graph.Connect(playable2, 0, playable, i);
				playable.SetInputWeight(i, 0f);
			}
		}
		ConfigureTrackAnimation(tree, go, playable);
		return playable;
	}

	private void GatherCompilableTracks(IList<TrackAsset> tracks)
	{
		if (!muted && CanCreateTrackMixer())
		{
			tracks.Add(this);
		}
		foreach (TrackAsset childTrack in GetChildTracks())
		{
			if (childTrack != null)
			{
				childTrack.GatherCompilableTracks(tracks);
			}
		}
	}

	private void GatherNotifications(List<IMarker> markers)
	{
		if (!muted && CanCompileNotifications())
		{
			markers.AddRange(GetMarkers());
		}
		foreach (TrackAsset childTrack in GetChildTracks())
		{
			if (childTrack != null)
			{
				childTrack.GatherNotifications(markers);
			}
		}
	}

	internal virtual Playable CreateMixerPlayableGraph(PlayableGraph graph, GameObject go, IntervalTree<RuntimeElement> tree)
	{
		if (tree == null)
		{
			throw new ArgumentException("IntervalTree argument cannot be null", "tree");
		}
		if (go == null)
		{
			throw new ArgumentException("GameObject argument cannot be null", "go");
		}
		s_BuildData.Clear();
		GatherCompilableTracks(s_BuildData.trackList);
		if (s_BuildData.trackList.Count == 0)
		{
			return Playable.Null;
		}
		Playable playable = Playable.Null;
		if (this is ILayerable layerable)
		{
			playable = layerable.CreateLayerMixer(graph, go, s_BuildData.trackList.Count);
		}
		if (playable.IsValid())
		{
			for (int i = 0; i < s_BuildData.trackList.Count; i++)
			{
				Playable playable2 = s_BuildData.trackList.get_Item(i).CompileClips(graph, go, s_BuildData.trackList.get_Item(i).clips, tree);
				if (playable2.IsValid())
				{
					graph.Connect(playable2, 0, playable, i);
					playable.SetInputWeight(i, 1f);
				}
			}
			return playable;
		}
		if (s_BuildData.trackList.Count == 1)
		{
			return s_BuildData.trackList.get_Item(0).CompileClips(graph, go, s_BuildData.trackList.get_Item(0).clips, tree);
		}
		for (int j = 0; j < s_BuildData.trackList.Count; j++)
		{
			s_BuildData.clipList.AddRange(s_BuildData.trackList.get_Item(j).clips);
		}
		return CompileClips(graph, go, s_BuildData.clipList, tree);
	}

	internal void ConfigureTrackAnimation(IntervalTree<RuntimeElement> tree, GameObject go, Playable blend)
	{
		if (hasCurves)
		{
			blend.SetAnimatedProperties(m_Curves);
			tree.Add(new InfiniteRuntimeClip(blend));
			if (OnTrackAnimationPlayableCreate != null)
			{
				OnTrackAnimationPlayableCreate(this, go, blend);
			}
		}
	}

	internal void SortClips()
	{
		_ = clips;
		if (m_CacheSorted)
		{
			return;
		}
		Array.Sort(clips, (TimelineClip clip1, TimelineClip clip2) =>
		{
			//IL_0003: Invalid comparison between Unknown and I4
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ != checked((int)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_000b: Stack underflow*/+ /*Error near IL_000b: Stack underflow*/;
			/*Error near IL_000b: Read out of bounds.*/;
		});
		m_CacheSorted = true;
	}

	internal void ClearClipsInternal()
	{
		m_Clips = new List<TimelineClip>();
		m_ClipsCache = null;
	}

	internal void ClearSubTracksInternal()
	{
		m_Children = new List<ScriptableObject>();
		Invalidate();
	}

	internal void OnClipMove()
	{
		m_CacheSorted = false;
	}

	internal TimelineClip CreateNewClipContainerInternal()
	{
		TimelineClip timelineClip = new TimelineClip(this);
		timelineClip.asset = null;
		double val = 0.0;
		for (int i = 0; i < m_Clips.Count - 1; i++)
		{
			double num = m_Clips.get_Item(i).duration;
			if (double.IsInfinity(num))
			{
				num = TimelineClip.kDefaultClipDurationInSeconds;
			}
			val = Math.Max(val, m_Clips.get_Item(i).start + num);
		}
		timelineClip.mixInCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
		timelineClip.mixOutCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
		timelineClip.start = val;
		timelineClip.duration = TimelineClip.kDefaultClipDurationInSeconds;
		timelineClip.displayName = "untitled";
		return timelineClip;
	}

	internal void AddChild(TrackAsset child)
	{
		if (!(child == null))
		{
			m_Children.Add(child);
			child.parent = this;
			Invalidate();
		}
	}

	internal void MoveLastTrackBefore(TrackAsset asset)
	{
		if (m_Children == null || m_Children.Count < 2 || asset == null)
		{
			return;
		}
		ScriptableObject scriptableObject = m_Children.get_Item(m_Children.Count - 1);
		if (scriptableObject == asset)
		{
			return;
		}
		for (int i = 0; i < m_Children.Count - 1; i++)
		{
			if (m_Children.get_Item(i) == asset)
			{
				for (int num = m_Children.Count - 1; num > i; num--)
				{
					m_Children.set_Item(num, m_Children.get_Item(num - 1));
				}
				m_Children.set_Item(i, scriptableObject);
				Invalidate();
				break;
			}
		}
	}

	internal bool RemoveSubTrack(TrackAsset child)
	{
		if (m_Children.Remove(child))
		{
			Invalidate();
			child.parent = null;
			return true;
		}
		return false;
	}

	internal void RemoveClip(TimelineClip clip)
	{
		m_Clips.Remove(clip);
		m_ClipsCache = null;
	}

	internal virtual void GetEvaluationTime(out double outStart, out double outDuration)
	{
		outStart = 0.0;
		outDuration = 1.0;
		outStart = double.PositiveInfinity;
		double num = double.NegativeInfinity;
		if (hasCurves)
		{
			outStart = 0.0;
			num = TimeUtility.GetAnimationClipLength(curves);
		}
		TimelineClip[] array = clips;
		foreach (TimelineClip timelineClip in array)
		{
			outStart = Math.Min(timelineClip.start, outStart);
			num = Math.Max(timelineClip.end, num);
		}
		if (HasNotifications())
		{
			double notificationDuration = GetNotificationDuration();
			outStart = Math.Min(notificationDuration, outStart);
			num = Math.Max(notificationDuration, num);
		}
		if (double.IsInfinity(outStart) || double.IsInfinity(num))
		{
			outStart = (outDuration = 0.0);
		}
		else
		{
			outDuration = num - outStart;
		}
	}

	internal virtual void GetSequenceTime(out double outStart, out double outDuration)
	{
		GetEvaluationTime(out outStart, out outDuration);
	}

	public virtual void GatherProperties(PlayableDirector director, IPropertyCollector driver)
	{
		GameObject gameObjectBinding = GetGameObjectBinding(director);
		if (gameObjectBinding != null)
		{
			driver.PushActiveGameObject(gameObjectBinding);
		}
		if (hasCurves)
		{
			driver.AddObjectProperties(this, m_Curves);
		}
		TimelineClip[] array = clips;
		foreach (TimelineClip timelineClip in array)
		{
			if (timelineClip.curves != null && timelineClip.asset != null)
			{
				driver.AddObjectProperties(timelineClip.asset, timelineClip.curves);
			}
			if (timelineClip.asset is IPropertyPreview propertyPreview)
			{
				propertyPreview.GatherProperties(director, driver);
			}
		}
		foreach (TrackAsset childTrack in GetChildTracks())
		{
			if (childTrack != null)
			{
				childTrack.GatherProperties(director, driver);
			}
		}
		if (gameObjectBinding != null)
		{
			driver.PopActiveGameObject();
		}
	}

	internal GameObject GetGameObjectBinding(PlayableDirector director)
	{
		if (director == null)
		{
			return null;
		}
		Object genericBinding = director.GetGenericBinding(this);
		GameObject gameObject = genericBinding as GameObject;
		if (gameObject != null)
		{
			return gameObject;
		}
		Component component = genericBinding as Component;
		if (component != null)
		{
			return component.gameObject;
		}
		return null;
	}

	internal bool ValidateClipType(Type clipType)
	{
		object[] customAttributes = GetType().GetCustomAttributes(typeof(TrackClipTypeAttribute), inherit: true);
		for (int i = 0; i < customAttributes.Length; i++)
		{
			if (((TrackClipTypeAttribute)customAttributes[i]).inspectedType.IsAssignableFrom(clipType))
			{
				return true;
			}
		}
		if (typeof(PlayableTrack).IsAssignableFrom(GetType()) && typeof(IPlayableAsset).IsAssignableFrom(clipType))
		{
			return typeof(ScriptableObject).IsAssignableFrom(clipType);
		}
		return false;
	}

	protected virtual void OnCreateClip(TimelineClip clip)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	private void UpdateDuration()
	{
		int num = CalculateItemsHash();
		if (num != m_ItemsHash)
		{
			m_ItemsHash = num;
			GetSequenceTime(out var outStart, out var outDuration);
			m_Start = (DiscreteTime)outStart;
			m_End = (DiscreteTime)(outStart + outDuration);
			this.CalculateExtrapolationTimes();
		}
	}

	protected internal virtual int CalculateItemsHash()
	{
		return HashUtility.CombineHash(GetClipsHash(), GetAnimationClipHash(m_Curves), GetTimeRangeHash());
	}

	protected virtual Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip)
	{
		if (!graph.IsValid())
		{
			throw new ArgumentException("graph must be a valid PlayableGraph");
		}
		if (clip == null)
		{
			throw new ArgumentNullException("clip");
		}
		if (clip.asset is IPlayableAsset playableAsset)
		{
			Playable playable = playableAsset.CreatePlayable(graph, gameObject);
			if (playable.IsValid())
			{
				playable.SetAnimatedProperties(clip.curves);
				playable.SetSpeed(clip.timeScale);
				if (OnClipPlayableCreate != null)
				{
					OnClipPlayableCreate(clip, gameObject, playable);
				}
			}
			return playable;
		}
		return Playable.Null;
	}

	internal void Invalidate()
	{
		m_ChildTrackCache = null;
		TimelineAsset timelineAsset = this.timelineAsset;
		if (timelineAsset != null)
		{
			timelineAsset.Invalidate();
		}
	}

	internal double GetNotificationDuration()
	{
		if (!supportsNotifications)
		{
			return 0.0;
		}
		double num = 0.0;
		int count = m_Markers.Count;
		for (int i = 0; i < count; i++)
		{
			IMarker marker = m_Markers[i];
			if (marker is INotification)
			{
				num = Math.Max(num, marker.time);
			}
		}
		return num;
	}

	internal virtual bool CanCompileClips()
	{
		if (!hasClips)
		{
			return hasCurves;
		}
		return true;
	}

	public virtual bool CanCreateTrackMixer()
	{
		return CanCompileClips();
	}

	internal bool IsCompilable()
	{
		if (typeof(GroupTrack).IsAssignableFrom(GetType()))
		{
			return false;
		}
		bool flag = !mutedInHierarchy && (CanCreateTrackMixer() || CanCompileNotifications());
		if (!flag)
		{
			foreach (TrackAsset childTrack in GetChildTracks())
			{
				if (childTrack.IsCompilable())
				{
					return true;
				}
			}
		}
		return flag;
	}

	private void UpdateChildTrackCache()
	{
		if (m_ChildTrackCache != null)
		{
			return;
		}
		if (m_Children == null || m_Children.Count == 0)
		{
			m_ChildTrackCache = s_EmptyCache;
			return;
		}
		List<TrackAsset> list = new List<TrackAsset>(m_Children.Count);
		for (int i = 0; i < m_Children.Count; i++)
		{
			TrackAsset trackAsset = m_Children.get_Item(i) as TrackAsset;
			if (trackAsset != null)
			{
				list.Add(trackAsset);
			}
		}
		m_ChildTrackCache = list;
	}

	internal virtual int Hash()
	{
		return clips.Length + (m_Markers.Count << 16);
	}

	private int GetClipsHash()
	{
		int num = 0;
		foreach (TimelineClip clip in m_Clips)
		{
			num = num.CombineHash(clip.Hash());
		}
		return num;
	}

	protected static int GetAnimationClipHash(AnimationClip clip)
	{
		int num = 0;
		if (clip != null && !clip.empty)
		{
			num = num.CombineHash(clip.frameRate.GetHashCode()).CombineHash(clip.length.GetHashCode());
		}
		return num;
	}

	private bool HasNotifications()
	{
		return m_Markers.HasNotifications();
	}

	private bool CanCompileNotifications()
	{
		if (supportsNotifications)
		{
			return m_Markers.HasNotifications();
		}
		return false;
	}

	private bool CanCreateMixerRecursive()
	{
		if (CanCreateTrackMixer())
		{
			return true;
		}
		foreach (TrackAsset childTrack in GetChildTracks())
		{
			if (childTrack.CanCreateMixerRecursive())
			{
				return true;
			}
		}
		return false;
	}
}
