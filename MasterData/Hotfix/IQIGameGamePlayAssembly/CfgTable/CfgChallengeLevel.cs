using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgChallengeLevel
{
	private string _Icon_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public int Sorting { get; private set; }

	public int ChallengeType { get; private set; }

	public int Unlock { get; private set; }

	public int PreLevel { get; private set; }

	public string Icon { get; private set; }

	public int Cost { get; private set; }

	public IReadOnlyList<int> Reward { get; private set; }

	public int CombatPower { get; private set; }

	public int MonsterTeamGroup { get; private set; }

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/05_Images/Sprite/Icon_Challenge/" + Icon);

	private CfgChallengeLevel(ByteBuf _buf, _TbCommonChallengeLevel _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Sorting = _buf.ReadInt();
		ChallengeType = _buf.ReadInt();
		Unlock = _buf.ReadInt();
		PreLevel = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Icon = _commonData._field0.get_Item(index);
		Cost = _buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		Reward = _commonData._field1.get_Item(index2);
		CombatPower = _buf.ReadInt();
		MonsterTeamGroup = _buf.ReadInt();
	}

	internal static CfgChallengeLevel DeserializeCfgChallengeLevel(ByteBuf _buf, _TbCommonChallengeLevel _commonData)
	{
		return new CfgChallengeLevel(_buf, _commonData);
	}
}
