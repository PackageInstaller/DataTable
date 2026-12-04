using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;

namespace CSnap.Client;

public class AttackerDetailInfo : IRecycle
{
	public EDamageEntityType entityType;

	public uint roleEntityId;

	public uint AttackRoleMonsterID;

	public float totalDamage;

	public Dictionary<int, DamegeInfo> damageMap;

	public void OnGet()
	{
		entityType = EDamageEntityType.None;
		totalDamage = 0f;
		roleEntityId = 0u;
		AttackRoleMonsterID = 0u;
		damageMap = CollectionPool<Dictionary<int, DamegeInfo>, KeyValuePair<int, DamegeInfo>>.Get();
	}

	public void OnRelease()
	{
		entityType = EDamageEntityType.None;
		totalDamage = 0f;
		roleEntityId = 0u;
		AttackRoleMonsterID = 0u;
		if (damageMap != null)
		{
			CollectionPool<Dictionary<int, DamegeInfo>, KeyValuePair<int, DamegeInfo>>.Release(damageMap);
		}
	}

	public void OnDestroy()
	{
	}
}
