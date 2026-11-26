using System;
using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public class TimelinePreloaderControlTrackPrefab : TimelinePreloaderBase, ITimelinePreloaderDirector
{
	public int trackIndex;

	public int clipIndex;

	public string prefabPath;

	public ExposedReference<GameObject> targetGameObject;

	private PlayableDirector m_Director;

	private GameObject m_PrefabInstantiate;

	private GameObject m_TargetGo;

	public void SetDirector(PlayableDirector director)
	{
		m_Director = director;
	}

	public override void Dispose()
	{
		base.Dispose();
		if (m_PrefabInstantiate != null)
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(m_PrefabInstantiate);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(m_PrefabInstantiate);
			}
			m_PrefabInstantiate = null;
		}
		if (m_Director != null && m_TargetGo != null)
		{
			m_Director.SetReferenceValue(targetGameObject.exposedName, m_TargetGo);
		}
		m_Director = null;
		m_TargetGo = null;
	}

	protected override void StartPreload()
	{
		if (!(m_Director == null) && !string.IsNullOrEmpty(prefabPath))
		{
			PreloadAsset<GameObject>(prefabPath);
		}
	}

	protected override void OnPreloadDone()
	{
		if (m_Director == null)
		{
			return;
		}
		m_TargetGo = targetGameObject.Resolve(m_Director);
		if (m_TargetGo == null)
		{
			return;
		}
		TimelineAsset timelineAsset = m_Director.playableAsset as TimelineAsset;
		if (timelineAsset == null)
		{
			return;
		}
		int num = -1;
		foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
		{
			num++;
			if (num > trackIndex)
			{
				break;
			}
			if (num != trackIndex || !(outputTrack is ControlTrack))
			{
				continue;
			}
			int num2 = -1;
			foreach (TimelineClip clip in outputTrack.GetClips())
			{
				num2++;
				if (num2 > clipIndex)
				{
					break;
				}
				if (num2 == clipIndex && clip != null && !(clip.asset == null) && clip.asset is ControlPlayableAsset)
				{
					m_PrefabInstantiate = GetPrefabInstantiate();
					if (!(m_PrefabInstantiate == null))
					{
						m_PrefabInstantiate.name = name;
						m_PrefabInstantiate.transform.SetParent(m_TargetGo.transform.parent);
						m_PrefabInstantiate.transform.SetSiblingIndex(m_TargetGo.transform.GetSiblingIndex());
						m_Director.SetReferenceValue(targetGameObject.exposedName, m_PrefabInstantiate);
					}
				}
			}
		}
	}

	private GameObject GetPrefabInstantiate()
	{
		if (string.IsNullOrEmpty(prefabPath))
		{
			return null;
		}
		GameObject gameObject = null;
		if (0 == 0)
		{
			AssetOperation item = AssetManager.Instance.LoadAssetSync<GameObject>(prefabPath, EAssetOperationModule.Preloader);
			m_Operations.Add(item);
			gameObject = item.GetAsset<GameObject>();
		}
		if (gameObject != null)
		{
			return UnityEngine.Object.Instantiate(gameObject);
		}
		return null;
	}
}
