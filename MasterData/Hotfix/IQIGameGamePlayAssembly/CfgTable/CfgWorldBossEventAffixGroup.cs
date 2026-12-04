using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgWorldBossEventAffixGroup
{
	public int Id { get; private set; }

	public int BossId { get; private set; }

	public int Order { get; private set; }

	public IReadOnlyList<int> AffixLv { get; private set; }

	public IReadOnlyList<int> AffixSkill { get; private set; }

	private CfgWorldBossEventAffixGroup(ByteBuf _buf, _TbCommonWorldBossEventAffixGroup _commonData)
	{
		Id = _buf.ReadInt();
		BossId = _buf.ReadInt();
		Order = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		AffixLv = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		AffixSkill = _commonData._field1.get_Item(index2);
	}

	internal static CfgWorldBossEventAffixGroup DeserializeCfgWorldBossEventAffixGroup(ByteBuf _buf, _TbCommonWorldBossEventAffixGroup _commonData)
	{
		return new CfgWorldBossEventAffixGroup(_buf, _commonData);
	}
}
