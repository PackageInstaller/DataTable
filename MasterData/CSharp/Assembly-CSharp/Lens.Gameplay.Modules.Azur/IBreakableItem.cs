using Azur.Gameplay.World.BRG;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public interface IBreakableItem
{
	bool HasBreakItemBRGRenderer { get; }

	Vector3 BornPos { get; }

	bool Dynamic { get; }

	int SpawnerId { get; }

	BreakItemRenderer GetBreakItemBrgRenderer(int stepIndex = -1);

	void ChangeStepreakItemBrgRenderer(int curStepIndex);

	void SyncBreakableState(int step, WorldObjInteractType interactType, int toolTypeId, int toolCfgId, bool isBreak, ulong enemyBossUUid = 0uL);

	int GetInitStateStep();

	int GetInitBlood();
}
