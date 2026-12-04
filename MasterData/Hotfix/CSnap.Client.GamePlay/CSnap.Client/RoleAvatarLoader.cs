using CSnap.Core;
using CSnap.Execution;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class RoleAvatarLoader : BaseMeshLoader
{
	protected Animator m_PawnAnimator;

	protected LoadAvatarTag m_LoadAvatarTag;

	public LoadAvatarTag LoadAvatarTag => m_LoadAvatarTag;

	public RoleAvatarLoader(LoadAvatarTag loadAvatarTag, Entity entity, World world, string roleAvatarAsset, Transform parentTs, bool asyncLoad)
		: base(entity, world, roleAvatarAsset, parentTs, asyncLoad)
	{
		Priority = TaskPriority.TP;
		m_LoadAvatarTag = loadAvatarTag;
	}

	public override void Reset()
	{
		base.Reset();
	}

	protected override void OnAvatarLoadedComplete(string assetName, GameObject obj)
	{
		if (!(obj == null))
		{
			if (m_LoadAvatarTag == LoadAvatarTag.kTPAvatar)
			{
				obj.SetActive(value: true);
				m_PawnAnimator = obj.GetComponent<Animator>();
			}
			else
			{
				obj.SetActive(value: false);
			}
			base.OnAvatarLoadedComplete(assetName, obj);
		}
	}

	public Animator GetAnimator()
	{
		return m_PawnAnimator;
	}
}
