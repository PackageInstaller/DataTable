namespace CriWare.CriTimeline.Mana
{
	[TrackColor(0.15f, 0.5f, 1f)]
	[TrackClipType(typeof(CriManaClipBase))]
	[TrackBindingType(typeof(CriManaMovieMaterialBase))]
	public class CriManaTrack : TrackAsset
	{
		public bool frameSync;

		public bool checkPosWithinClip = true;

		public readonly Guid guid = Guid.NewGuid();

		private static Dictionary<int, Guid> bindDict = new Dictionary<int, Guid>();

		public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
		{
			ScriptPlayable<CriManaMixerBehaviour> scriptPlayable = ScriptPlayable<CriManaMixerBehaviour>.Create(graph, inputCount);
			PlayableDirector component = go.GetComponent<PlayableDirector>();
			if (component != null)
			{
				CriManaMovieMaterialBase criManaMovieMaterialBase = component.GetGenericBinding(this) as CriManaMovieMaterialBase;
				CriManaMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
				behaviour.m_clips = GetClips() as TimelineClip[];
				if (behaviour.m_clips == null)
				{
					behaviour.m_clips = GetClips().ToArray();
				}
				behaviour.m_PlayableDirector = component;
				behaviour.m_frameSync = frameSync;
				TimelineClip[] array = behaviour.m_clips;
				foreach (TimelineClip timelineClip in array)
				{
					CriManaClipBase criManaClipBase = timelineClip.asset as CriManaClipBase;
					criManaClipBase.m_clip = timelineClip;
					timelineClip.displayName = criManaClipBase.MovieName;
				}
				if (criManaMovieMaterialBase != null)
				{
					int instanceID = criManaMovieMaterialBase.GetInstanceID();
					if (bindDict.ContainsKey(instanceID) && bindDict[instanceID] != guid)
					{
						component.SetGenericBinding(this, null);
						criManaMovieMaterialBase = null;
						UnityEngine.Debug.LogWarning("[CRIWARE] Binding the same movie controller to multiple tracks is not allowed. Operation has been cancelled.");
					}
					else
					{
						if (bindDict.ContainsKey(instanceID))
						{
							try
							{
								bindDict.Remove(instanceID);
							}
							catch
							{
								UnityEngine.Debug.LogError("[CRIWARE] Timeline / Mana: (Internal) Binding dictionary logic error");
							}
						}
						RemoveTrackFromBindDict(this);
						try
						{
							bindDict.Add(instanceID, guid);
						}
						catch
						{
							UnityEngine.Debug.LogError("[CRIWARE] Timeline / Mana: (Internal) Binding dictionary logic error");
						}
					}
				}
				else
				{
					RemoveTrackFromBindDict(this);
				}
				behaviour.m_boundMovieMaterial = criManaMovieMaterialBase;
				behaviour.m_CheckPosWithinClip = checkPosWithinClip;
			}
			return scriptPlayable;
		}

		private void OnDestroy()
		{
			RemoveTrackFromBindDict(this);
		}

		private static void RemoveTrackFromBindDict(CriManaTrack trackAsset)
		{
			List<int> list = new List<int>();
			foreach (KeyValuePair<int, Guid> item in bindDict)
			{
				if (item.Value == trackAsset.guid)
				{
					list.Add(item.Key);
				}
			}
			foreach (int item2 in list)
			{
				try
				{
					bindDict.Remove(item2);
				}
				catch
				{
					UnityEngine.Debug.LogError("[CRIWARE] Timeline / Mana: (Internal) Binding dictionary logic error");
				}
			}
			list.Clear();
		}
	}
}
