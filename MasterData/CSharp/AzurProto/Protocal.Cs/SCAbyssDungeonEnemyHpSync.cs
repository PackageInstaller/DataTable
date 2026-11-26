using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCAbyssDungeonEnemyHpSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "enemy_hp_list")]
	public List<AbyssDungeonMonsterHpNode> enemyHpLists { get; } = new List<AbyssDungeonMonsterHpNode>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (AbyssDungeonMonsterHpNode enemyHpList in enemyHpLists)
		{
			if (enemyHpList != null)
			{
				ProtoFactory.Recycle(enemyHpList);
			}
		}
		enemyHpLists.Clear();
	}
}
