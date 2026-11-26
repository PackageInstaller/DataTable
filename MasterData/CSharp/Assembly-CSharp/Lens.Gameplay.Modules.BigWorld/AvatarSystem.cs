using Azur.Gameplay.PlayerModule;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Managers.CostumeChangeManager;

namespace Lens.Gameplay.Modules.BigWorld;

public class AvatarSystem : ISystem, IClass
{
	private EntityHandle m_Entity;

	public AvatarController m_AvatarController;

	public string className { get; set; } = "AvatarSystem";

	public bool isUpdateFrameAble { get; } = true;

	uint IClass.objIndex { get; set; }

	int IClass.version { get; set; }

	async UniTask ISystem.Initialize(EntityHandle entity)
	{
		m_Entity = entity;
		m_AvatarController = m_Entity.GetEntity<HeroEntity>().data.avatarController;
		if (m_AvatarController != null)
		{
			BiologyAvatar avatar = m_Entity.GetEntity<HeroEntity>().model.Get<BiologyAvatar>();
			m_AvatarController.SetModel(avatar, refreshController: false);
		}
	}

	void IClass.OnReset()
	{
		if (m_AvatarController != null)
		{
			m_AvatarController.Clear();
			m_AvatarController = null;
		}
		m_Entity = null;
	}
}
