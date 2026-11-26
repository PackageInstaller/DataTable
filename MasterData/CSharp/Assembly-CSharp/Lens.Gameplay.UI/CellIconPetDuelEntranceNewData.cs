using System;

namespace Lens.Gameplay.UI;

public struct CellIconPetDuelEntranceNewData
{
	public int petCfgId;

	public int petLv;

	public ulong petGuid;

	public PetDuelEntranceCellMode cellMode;

	public int slotId;

	public int selectSlotId;

	public bool isTrial;

	public bool isForbidden;

	public bool isTeachMode;

	public int trialPetCfgId;

	public int petSpecial;

	public string petName;

	public int catchItem;

	public Action<CellIconPetDuelEntranceNew> callback;

	public Action<CellIconPetDuelEntranceNew> callbackRemove;

	public Action<CellIconPetDuelEntranceNew> pointEnterCallback;

	public Action<CellIconPetDuelEntranceNew> pointExitCallback;
}
