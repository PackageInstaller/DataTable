using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public interface IHeroDetailInfo
{
	string HpLevel { get; }

	int HpBaseValue { get; }

	int HpAddValue { get; }

	string MgLevel { get; }

	int MgBaseValue { get; }

	int MgAddValue { get; }

	string AtLevel { get; }

	int AtBaseValue { get; }

	int AtAddValue { get; }

	string MdLevel { get; }

	int MdBaseValue { get; }

	int MdAddValue { get; }

	string DfLevel { get; }

	int DfBaseValue { get; }

	int DfAddValue { get; }

	string CrLevel { get; }

	int CrBaseValue { get; }

	int CrAddValue { get; }

	Sprite TalentIcon { get; }

	string TalentName { get; }

	string TalentDes { get; }

	string AttackType { get; }

	string AttackRangeValue { get; }

	int MoveValue { get; }

	int BaseMoveValue { get; }

	string Job { get; }

	Sprite JobIcon { get; }

	IEnumerable<int> SelectedSkillIds { get; }

	IEnumerable<int> SelectedPassiveSkillIds { get; }
}
