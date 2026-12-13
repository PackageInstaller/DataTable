using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public interface ICharacterSkillHelper
{
	int GetCharacterId();

	Dictionary<InnerPowerBranch, int> GetBranch2Level();

	int GetWeaponId();

	int GetWeaponCurGrade();

	IEnumerable<int> GetInnerForceArcaneSkills(bool _1);

	bool IsInnerForcePointReachMax();
}
