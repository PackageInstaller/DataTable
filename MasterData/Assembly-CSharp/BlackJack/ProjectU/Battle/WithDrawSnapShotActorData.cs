using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Battle;

[Serializable]
public class WithDrawSnapShotActorData
{
	public bool IsBoss;

	public int CharacterShowConfigId;

	public int CharacterId;

	public int MaxHp;

	public int CurrentHp;

	public List<int> PassiveSkillIdList;

	public List<int> PassiveSkillCDList;

	public List<int> PositiveSkillIdList;

	public List<int> PositiveSkillCDList;

	public int TalentId;

	public int TalentCD;
}
