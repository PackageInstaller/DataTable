using System;
using System.Reflection;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryAUnLockLODClipBehaviour : PlayableBehaviour
{
	[NonSerialized]
	public TimelineClip clip;

	public string avatarPath;

	private static readonly MethodInfo s_RebindNoDefault = typeof(Animator).GetMethod("Rebind", BindingFlags.Instance | BindingFlags.NonPublic, null, new Type[1] { typeof(bool) }, null);

	private static readonly object[] s_RebindArgs = new object[1] { false };

	[NonSerialized]
	private BiologyAvatar m_Avatar;

	private bool m_Applied;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (m_Applied)
		{
			return;
		}
		if (playerData is BiologyAvatar avatar)
		{
			m_Avatar = avatar;
			ApplyLod();
		}
		else if (m_Avatar == null && !string.IsNullOrEmpty(avatarPath))
		{
			PlayableDirector playableDirector = playable.GetGraph().GetResolver() as PlayableDirector;
			if (playableDirector != null)
			{
				m_Avatar = playableDirector.transform.Find(avatarPath)?.GetComponent<BiologyAvatar>();
			}
			if (m_Avatar != null)
			{
				ApplyLod();
			}
		}
	}

	private void ApplyLod()
	{
		if (!(m_Avatar == null))
		{
			m_Applied = true;
			UnlockLod();
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if (!(m_Avatar == null))
		{
			PlayableDirector playableDirector = playable.GetGraph().GetResolver() as PlayableDirector;
			if (playableDirector != null && clip != null && clip.end < playableDirector.duration && playableDirector.time >= clip.end)
			{
				LockLod_Extra();
			}
		}
	}

	private void LockLod_Extra()
	{
		if (!(m_Avatar == null))
		{
			ChangeBiologyAvatarLod(m_Avatar, PartAsset.LodLv.extra, lockLod: true);
		}
	}

	private void UnlockLod()
	{
		if (!(m_Avatar == null))
		{
			ChangeBiologyAvatarLod(m_Avatar);
		}
	}

	public void ChangeBiologyAvatarLod(BiologyAvatar biology, PartAsset.LodLv lodLv = PartAsset.LodLv.extra, bool lockLod = false, Action callback = null)
	{
		if (biology == null)
		{
			callback?.Invoke();
			return;
		}
		biology.isSync = true;
		if (!AppConfigManager.IsEditor && AppConfigManager.IsPcPlatform)
		{
			biology.UsePreviewLevel(lodLv);
		}
		else if (lockLod)
		{
			biology.UsePreviewLevel(lodLv);
		}
		else
		{
			biology.CancelPreviewLevel();
			biology.lod.lockLod = false;
			biology.SetLodAfterOffset(-1);
		}
		biology.SetUpdateWhenOffscreen(val: true, EUpdateWhenOffscreenLayer.Timeline);
		biology.Init();
		Animator component = biology.GetComponent<Animator>();
		if ((bool)component && component.isActiveAndEnabled)
		{
			s_RebindNoDefault?.Invoke(component, s_RebindArgs);
		}
		callback?.Invoke();
	}
}
