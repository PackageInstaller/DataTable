#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace Model;

public class ModelSwitchBattleRole : ModelBase
{
	private World m_world;

	private List<uint> m_listRoleId;

	public bool bInit { get; private set; }

	public List<uint> ListRoleId => m_listRoleId;

	public void OnInit(World world)
	{
		if (world == null)
		{
			return;
		}
		if (bInit)
		{
			OnReset();
		}
		m_world = world;
		Entity entity = PawnUtil.LocalPlayerEntity(m_world);
		if (entity == null)
		{
			return;
		}
		PlayerCurrentRoleComponent component = entity.GetComponent<PlayerCurrentRoleComponent, Game>();
		PlayerPropertyAvartarComponent component2 = entity.GetComponent<PlayerPropertyAvartarComponent>();
		Entity entity2 = m_world.GetEntity(component.CurrentRoleEntityId);
		if (entity2 == null)
		{
			Log.Error("curRoleEntity Null");
			return;
		}
		m_listRoleId = CollectionPool<List<uint>, uint>.Get();
		RoleAvatarInfoComponent component3 = entity2.GetComponent<RoleAvatarInfoComponent, Game>();
		int i = 0;
		for (int count = component2.m_RoleIDs.Count; i < count; i++)
		{
			uint num = component2.m_RoleIDs.get_Item(i);
			if (num != component3?.m_PlayerRoleId && num != 0)
			{
				m_listRoleId.Add(num);
			}
		}
		bInit = true;
	}

	public void OnCharacterChangeNotify(uint oldEntityId, uint newEntityId)
	{
		if (m_listRoleId == null)
		{
			Log.Error("m_listRoleId Null");
			return;
		}
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		RoleAvatarInfoComponent roleAvatarInfoComponent = world.GetEntity(oldEntityId)?.GetComponent<RoleAvatarInfoComponent, Game>();
		RoleAvatarInfoComponent roleAvatarInfoComponent2 = world.GetEntity(newEntityId)?.GetComponent<RoleAvatarInfoComponent, Game>();
		if (roleAvatarInfoComponent == null || roleAvatarInfoComponent2 == null)
		{
			return;
		}
		int i = 0;
		for (int count = m_listRoleId.Count; i < count; i++)
		{
			if (m_listRoleId.get_Item(i) == roleAvatarInfoComponent2.m_PlayerRoleId)
			{
				m_listRoleId.set_Item(i, roleAvatarInfoComponent.m_PlayerRoleId);
			}
		}
	}

	protected override void Dtor()
	{
		m_world = null;
		bInit = false;
		if (m_listRoleId != null)
		{
			CollectionPool<List<uint>, uint>.Release(m_listRoleId);
			m_listRoleId = null;
		}
	}

	protected override void OnReset()
	{
	}
}
