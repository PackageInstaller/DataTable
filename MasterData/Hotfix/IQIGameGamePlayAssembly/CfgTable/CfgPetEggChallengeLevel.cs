using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgPetEggChallengeLevel
{
	private string _PetImage_fullPath;

	public int Id { get; private set; }

	public int Sorting { get; private set; }

	public int ChallengeType { get; private set; }

	public string PetName { get; private set; }

	public string PetImage { get; private set; }

	public IReadOnlyList<int> Reward { get; private set; }

	public int CombatPower { get; private set; }

	public int MonsterTeamGroup { get; private set; }

	public int Unlock { get; private set; }

	public string PetImage_fullPath => _PetImage_fullPath ?? (_PetImage_fullPath = "Res/05_Images/Sprite/Icon_BattleHead/" + PetImage);

	private CfgPetEggChallengeLevel(ByteBuf _buf, _TbCommonPetEggChallengeLevel _commonData)
	{
		Id = _buf.ReadInt();
		Sorting = _buf.ReadInt();
		ChallengeType = _buf.ReadInt();
		PetName = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		PetImage = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Reward = _commonData._field1.get_Item(index2);
		CombatPower = _buf.ReadInt();
		MonsterTeamGroup = _buf.ReadInt();
		Unlock = _buf.ReadInt();
	}

	internal static CfgPetEggChallengeLevel DeserializeCfgPetEggChallengeLevel(ByteBuf _buf, _TbCommonPetEggChallengeLevel _commonData)
	{
		return new CfgPetEggChallengeLevel(_buf, _commonData);
	}
}
