using System;
using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public class TimelinePreloaderAvatarAnimPlayable : TimelinePreloaderBase, ITimelinePreloaderDirector, ITimelinePreloaderTimelineType
{
	public bool isMainPlayer;

	public int trackIndex;

	public int clipIndex;

	public string[] clipAnimPaths;

	public string[] baseAnimPaths;

	public string[] faceAnimPaths;

	public ExposedReference<GameObject> targetGameObject;

	private PlayableDirector m_Director;

	private TimelineType m_TimelineType;

	private UnityEngine.Object m_BindObj;

	private List<string> m_MainPlayerClipAnimPaths;

	public override void Dispose()
	{
		base.Dispose();
		m_Director = null;
		m_BindObj = null;
		m_MainPlayerClipAnimPaths?.Clear();
		m_MainPlayerClipAnimPaths = null;
	}

	public void SetDirector(PlayableDirector director)
	{
		m_Director = director;
	}

	public void SetTimelineType(TimelineType type)
	{
		m_TimelineType = type;
	}

	protected override void StartPreload()
	{
		if (m_Director == null)
		{
			return;
		}
		if (isMainPlayer)
		{
			PlayableDirector playableDirector = targetGameObject.Resolve(m_Director)?.GetComponent<PlayableDirector>();
			if (playableDirector != null && playableDirector.playableAsset != null)
			{
				TimelineAsset obj = playableDirector.playableAsset as TimelineAsset;
				int num = -1;
				foreach (TrackAsset outputTrack in obj.GetOutputTracks())
				{
					num++;
					if (num > trackIndex)
					{
						break;
					}
					if (num == trackIndex && outputTrack is AvatarAnimationTrack)
					{
						m_BindObj = playableDirector.GetGenericBinding(outputTrack);
						break;
					}
				}
			}
			BiologyAvatar biologyAvatar = null;
			if (m_BindObj != null)
			{
				if (m_BindObj is Component component)
				{
					biologyAvatar = component.gameObject.GetComponent<BiologyAvatar>();
				}
				else if (m_BindObj is GameObject gameObject)
				{
					biologyAvatar = gameObject.GetComponent<BiologyAvatar>();
				}
			}
			m_MainPlayerClipAnimPaths = new List<string>();
			if (m_TimelineType == TimelineType.Story)
			{
				StartPreloadMainPlayerStory(biologyAvatar);
				return;
			}
		}
		if (clipAnimPaths != null)
		{
			for (int i = 0; i < clipAnimPaths.Length; i++)
			{
				if (!string.IsNullOrEmpty(clipAnimPaths[i]))
				{
					PreloadAsset<AnimationClip>(clipAnimPaths[i]);
				}
			}
		}
		if (baseAnimPaths != null)
		{
			for (int j = 0; j < baseAnimPaths.Length; j++)
			{
				if (!string.IsNullOrEmpty(baseAnimPaths[j]))
				{
					PreloadAsset<AnimationClip>(baseAnimPaths[j]);
				}
			}
		}
		if (faceAnimPaths == null)
		{
			return;
		}
		for (int k = 0; k < faceAnimPaths.Length; k++)
		{
			if (!string.IsNullOrEmpty(faceAnimPaths[k]))
			{
				PreloadAsset<AnimationClip>(faceAnimPaths[k]);
			}
		}
	}

	private void StartPreloadMainPlayerStory(BiologyAvatar biologyAvatar)
	{
		if (!isMainPlayer || m_TimelineType != TimelineType.Story || biologyAvatar == null || clipAnimPaths == null || clipAnimPaths.Length == 0)
		{
			return;
		}
		bool isMale = !Application.isPlaying || AzurWorld.StoryMgr.IsMale;
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(clipAnimPaths[0]);
		string aniClipPath = StoryRuntimeHelper.GetAniClipPath(isMale, biologyAvatar.raceType, fileNameWithoutExtension, StoryRuntimeHelper.AniType.Base);
		if (!string.IsNullOrEmpty(aniClipPath))
		{
			m_MainPlayerClipAnimPaths.Add(aniClipPath);
		}
		foreach (string key in biologyAvatar.part.avatarPartMap.Keys)
		{
			aniClipPath = StoryRuntimeHelper.GetAniClipPath(isMale, key, fileNameWithoutExtension, StoryRuntimeHelper.AniType.Part);
			if (!string.IsNullOrEmpty(aniClipPath))
			{
				m_MainPlayerClipAnimPaths.Add(aniClipPath);
			}
		}
		for (int i = 0; i < m_MainPlayerClipAnimPaths.Count; i++)
		{
			PreloadAsset<AnimationClip>(m_MainPlayerClipAnimPaths.get_Item(i));
		}
	}

	private void OnPreloadDoneMainPlayerStory(AvatarAnimPlayable avatarAnimPlayable)
	{
		if (isMainPlayer && m_TimelineType == TimelineType.Story)
		{
			List<AnimationClip> list = new List<AnimationClip>();
			AddAnimationClip(m_MainPlayerClipAnimPaths, list);
			avatarAnimPlayable.clips = list.ToArray();
		}
	}

	protected override void OnPreloadDone()
	{
		if (m_Director == null)
		{
			return;
		}
		PlayableDirector playableDirector = targetGameObject.Resolve(m_Director)?.GetComponent<PlayableDirector>();
		if (playableDirector == null || playableDirector.playableAsset == null)
		{
			return;
		}
		TimelineAsset obj = playableDirector.playableAsset as TimelineAsset;
		int num = -1;
		foreach (TrackAsset outputTrack in obj.GetOutputTracks())
		{
			num++;
			if (num > trackIndex)
			{
				break;
			}
			if (num != trackIndex || !(outputTrack is AvatarAnimationTrack))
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
				if (num2 != clipIndex || clip == null || clip.asset == null || !(clip.asset is AvatarAnimPlayable avatarAnimPlayable))
				{
					continue;
				}
				if (isMainPlayer && m_TimelineType == TimelineType.Story)
				{
					OnPreloadDoneMainPlayerStory(avatarAnimPlayable);
					continue;
				}
				List<AnimationClip> list = new List<AnimationClip>();
				if (clipAnimPaths != null)
				{
					AddAnimationClip(clipAnimPaths, list);
				}
				avatarAnimPlayable.clips = list.ToArray();
				if (avatarAnimPlayable.baseClips == null)
				{
					avatarAnimPlayable.baseClips = new List<AnimationClip>();
				}
				else
				{
					avatarAnimPlayable.baseClips.Clear();
				}
				if (baseAnimPaths != null)
				{
					AddAnimationClip(baseAnimPaths, avatarAnimPlayable.baseClips);
				}
				if (avatarAnimPlayable.faceClips == null)
				{
					avatarAnimPlayable.faceClips = new List<AnimationClip>();
				}
				else
				{
					avatarAnimPlayable.faceClips.Clear();
				}
				if (faceAnimPaths != null)
				{
					AddAnimationClip(faceAnimPaths, avatarAnimPlayable.faceClips);
				}
			}
		}
	}

	private void AddAnimationClip(IList<string> paths, List<AnimationClip> clips)
	{
		if (paths == null || clips == null)
		{
			return;
		}
		for (int i = 0; i < paths.Count; i++)
		{
			if (!string.IsNullOrEmpty(paths.get_Item(i)))
			{
				AnimationClip animationClip = null;
				if (0 == 0)
				{
					AssetOperation item = AssetManager.Instance.LoadAssetSync<AnimationClip>(paths.get_Item(i), EAssetOperationModule.Preloader);
					m_Operations.Add(item);
					animationClip = item.GetAsset<AnimationClip>();
				}
				if (animationClip != null)
				{
					clips.Add(animationClip);
				}
			}
		}
	}
}
