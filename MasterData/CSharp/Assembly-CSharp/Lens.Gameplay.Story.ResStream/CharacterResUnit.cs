using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Story.Identity;
using UnityEngine;

namespace Lens.Gameplay.Story.ResStream;

public class CharacterResUnit : StoryResUnit
{
	private StoryAvatar m_Avatar;

	protected override string LogTag => "【流式加载】角色";

	public CharacterResUnit(CharacterResEntry e)
		: base(e)
	{
	}

	protected override void OnMounted(Transform container)
	{
		InitAvatar();
	}

	public override void Unload(bool isRestoreStub, StoryObjectRegistry registry)
	{
		ClearAvatar();
		base.Unload(isRestoreStub, registry);
	}

	private void InitAvatar()
	{
		if (!(m_Instance == null))
		{
			BiologyAvatar componentInChildren = m_Instance.GetComponentInChildren<BiologyAvatar>(includeInactive: true);
			if (!(componentInChildren == null))
			{
				m_Avatar = new StoryAvatar();
				m_Avatar.Init(componentInChildren, null);
				m_Avatar.CheckLoaded(null);
			}
		}
	}

	private void ClearAvatar()
	{
		if (m_Avatar != null)
		{
			m_Avatar.Destroy();
			m_Avatar = null;
		}
	}
}
