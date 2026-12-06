using System.Collections.Generic;

public class BattleSkillEvtParam : IParam
{
	public int CasterDynamicId;

	public int SkillId;

	public List<int> VictimDynamicIdList;
}
