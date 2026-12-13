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

	public GodDemonChangeJoinIntentData(int _1, Action _1 = null)
	{
		this = default;
		SlotId = _1;
		CharDataType = CharacterDetailDataType.Normal;
		EquipType = EquipSeparatorType.EquipSeparatorType_Unknow;
		OnClose = _1;
		OnJoinChang = null;
		FormationList = null;
		LayerPriority = 0;
	}

	public GodDemonChangeJoinIntentData(int _1, EquipSeparatorType _1, Action _1 = null)
	{
		this = default;
		SlotId = _1;
		EquipType = _1;
		CharDataType = ((_1 != EquipSeparatorType.EquipSeparatorType_Unknow) ? CharacterDetailDataType.EquipSeparator : CharacterDetailDataType.Normal);
		OnClose = _1;
		OnJoinChang = null;
		FormationList = null;
		LayerPriority = 0;
	}

	public GodDemonChangeJoinIntentData(int _1, EquipSeparatorType _1, CharacterDetailDataType _1, Action<int, int, int, int> _1, Action _1, List<int> _1 = null, int _1 = 0)
	{
		this = default;
		SlotId = _1;
		CharDataType = _1;
		EquipType = _1;
		OnClose = _1;
		OnJoinChang = _1;
		FormationList = _1;
		LayerPriority = _1;
	}
}
