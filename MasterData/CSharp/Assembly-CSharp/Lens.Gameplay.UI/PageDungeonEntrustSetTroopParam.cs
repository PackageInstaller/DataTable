using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class PageDungeonEntrustSetTroopParam : UIOptions
{
	public Action UpdateSlotSelectCall;

	public Action UpdateCall;

	public Action<bool> RequestCloseCall;

	public Action<bool> KeyDeletePetCall;

	public DungeonEntrustSetTroop.EEditType EditType;

	public DungeonEntrustSetTroop.HeroCardInfo CardInfo;

	public List<DungeonEntrustSetTroop.HeroCardInfo> list;

	public bool isEditChange;

	public uint SetTeamType;

	public uint SetTeamIndex;

	public bool hideDetailBtn;

	public Action<GameObject, ulong> OnDragStart;

	public Action<GameObject, ulong> OnDragEnd;

	public override void OnReset()
	{
		base.OnReset();
		UpdateCall = null;
		RequestCloseCall = null;
		KeyDeletePetCall = null;
		EditType = DungeonEntrustSetTroop.EEditType.None;
		CardInfo = null;
		list = null;
		isEditChange = false;
		SetTeamIndex = 0u;
		SetTeamType = 0u;
		OnDragStart = null;
		OnDragEnd = null;
	}

	public void Update()
	{
		UpdateCall();
	}

	public void SelectCard(int index)
	{
		CardInfo = list.get_Item(index);
		UpdateSlotSelectCall();
	}
}
