using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Framework.Avatar;

public class EntityBevAgent : IBevAgent, IAvatarAgent, IClass
{
	public IAvatar avatar { get; set; }

	public int entityId { get; set; }

	public EEntityType entityType { get; set; }

	public bool isRefreshLayerMask
	{
		get
		{
			if (entityType != EEntityType.Monster && entityType != EEntityType.Pet && entityType != EEntityType.KiBo)
			{
				return entityType == EEntityType.KiBoMonster;
			}
			return true;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnInit(IAvatar avatar)
	{
		this.avatar = avatar;
	}

	public void OnReset()
	{
		entityId = 0;
		entityType = EEntityType.None;
	}
}
