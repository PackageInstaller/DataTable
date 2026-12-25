using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public struct GodDemonChangeJoinIntentData
{
	public int SlotId { get; private set; }

	public int LayerPriority { get; private set; }

	public List<int> FormationList { get; private set; }

	public CharacterDetailDataType CharDataType { get; private set; }

	public EquipSeparatorType EquipType { get; private set; }

	public Action OnClose { get; private set; }

	public Action<int, int, int, int> OnJoinChang { get; private set; }

	public GodDemonChangeJoinIntentData(int p1, Action p2 = null)
	{
		this = default;
		SlotId = p1;
		CharDataType = CharacterDetailDataType.Normal;
		EquipType = EquipSeparatorType.EquipSeparatorType_Unknow;
		OnClose = p2;
		OnJoinChang = null;
		FormationList = null;
		LayerPriority = 0;
	}

	public GodDemonChangeJoinIntentData(int p1, EquipSeparatorType p2, Action p3 = null)
	{
		this = default;
		SlotId = p1;
		EquipType = p2;
		CharDataType = ((p2 != EquipSeparatorType.EquipSeparatorType_Unknow) ? CharacterDetailDataType.EquipSeparator : CharacterDetailDataType.Normal);
		OnClose = p3;
		OnJoinChang = null;
		FormationList = null;
		LayerPriority = 0;
	}

	public GodDemonChangeJoinIntentData(int p1, EquipSeparatorType p2, CharacterDetailDataType p3, Action<int, int, int, int> p4, Action p5, List<int> p6 = null, int p7 = 0)
	{
		this = default;
		SlotId = p1;
		CharDataType = p3;
		EquipType = p2;
		OnClose = p5;
		OnJoinChang = p4;
		FormationList = p6;
		LayerPriority = p7;
	}
}
