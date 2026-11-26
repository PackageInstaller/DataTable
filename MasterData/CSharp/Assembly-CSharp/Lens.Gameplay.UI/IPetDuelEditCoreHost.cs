using System;
using System.Collections.Generic;
using Azur.Gameplay.SortFilter;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public interface IPetDuelEditCoreHost
{
	int LevelId { get; }

	PetDuelGameType GameMode { get; }

	int Mode { get; }

	KiBoDuelStore.KiboDuelLevelType LevelType { get; }

	bool IsFailureJumpFormationLocked { get; }

	bool IsPlayingAnimation { get; }

	bool IsFormationPage { get; }

	bool IsSubFormation { get; }

	bool IsBind { get; }

	bool IsPetEditActive { get; }

	Action<CellIconPetDuelEntranceNew> OnClickPrepareFormation { get; }

	Action<CellIconPetDuelEntranceNew> OnClickEditFormation { get; }

	Action<CellIconPetDuelEntranceNew> OnClickRemoveFromFormation { get; }

	Action<CellIconPetDuelEntranceNew> OnClickPoolSelect { get; }

	Action<CellIconPetDuelEntranceNew> OnClickPoolRemove { get; }

	bool HasArenaCostModule { get; }

	Animation CardListRootAnim { get; }

	RectTransform RectDrag { get; }

	RectTransform RectContent { get; }

	LGridView ScrollPetGrid { get; }

	CellIconPetDuelEntranceNew DragCardModule { get; }

	IModuleSortFilter SortFilterModule { get; }

	IPetDuelPetPropertyPanel PetPropertyPanel { get; }

	int RealIndex { get; }

	void AddTimerOnce(float delay, Action callback);

	int AddTimerRepeat(float interval, Action callback);

	void RemoveTimer(int timerId);

	void SetFormationEditListData(List<CellIconPetDuelEntranceNewData> items, bool forceRebuild);

	void SetFormationPrepareListData(List<CellIconPetDuelEntranceNewData> items, bool forceRebuild);

	void RefreshFormationEditCells();

	void SetPetPoolListData(List<CellIconPetDuelEntranceNewData> items);

	void SetPetPoolFocusIndex(int focusIndex1Based);

	void RefreshPetPoolCells();

	void RefreshPoolSelectFrames(int selectSlotId);

	CellIconPetDuelEntranceNew GetFormationEditCell(int index0Based);

	IEnumerable<CellIconPetDuelEntranceNew> EnumFormationEditCells();

	IEnumerable<CellIconPetDuelEntranceNew> EnumPoolCells();

	void SetArenaCostModuleActive(bool active);

	int GetArenaCostCurNum();

	void SetArenaCostCurNum(int num);

	void SetSaveButtonStateByCost(bool costExceeded, string tip);

	void SetCancelEditButtonActive(bool active);

	void SetFormationSwitchButtonsActive(bool active);

	void SetCurFormationName(string text);

	void SetFilterToggleOn(bool on);

	void SetPetGridSwitchButtonsActive(bool active);

	void SetPetPoolEmptyState(bool hasPets);

	void SetBlockClickWhenAnimation(bool active);

	void InitPetBoxFilterModule(Action<int> onSelectCallback);

	void PetBoxFilterChangeIndexOutside(int index);

	IPetDuelPetPropertyPanel EnsurePetPropertyPanel();

	void ResetPetPropertyPanel();

	void RefreshHeroShow(bool bSwitch);

	void OnEditFormation(bool isEdit, bool noSave);

	void RestoreTopBarCloseFunc();

	void SetSnapToItemIndex(int index);

	void ClearFilter();
}
