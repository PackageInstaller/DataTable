using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class CatchRejectView : MonoBehaviour
{
	public GameObject rejectRoot;

	public GameObject kuangbao;

	public GameObject xiongshou;

	public GameObject juqing;

	public GameObject highLevel;

	public GameObject hpAboveThreshold;

	public GameObject mythicalBeastCountLimit;

	public void SetReason(PetCatchManager.ECatchRejectReason reason, MonsterData monsterData)
	{
		if (reason == PetCatchManager.ECatchRejectReason.None || monsterData == null)
		{
			Hide();
			return;
		}
		bool active = reason == PetCatchManager.ECatchRejectReason.SkillUncatchable;
		bool active2 = reason == PetCatchManager.ECatchRejectReason.LevelOverLimit;
		bool active3 = reason == PetCatchManager.ECatchRejectReason.HpAboveThreshold;
		bool active4 = reason == PetCatchManager.ECatchRejectReason.MythicalBeastCountLimit;
		bool active5 = false;
		bool active6 = false;
		if (reason == PetCatchManager.ECatchRejectReason.FierceOrStory)
		{
			switch (monsterData.CatchType)
			{
			case MonsterData.ECatchType.FierceMonster:
				active5 = true;
				break;
			case MonsterData.ECatchType.StoryEnemy:
				active6 = true;
				break;
			}
		}
		SetActiveSafe(kuangbao, active);
		SetActiveSafe(xiongshou, active5);
		SetActiveSafe(juqing, active6);
		SetActiveSafe(highLevel, active2);
		SetActiveSafe(hpAboveThreshold, active3);
		SetActiveSafe(mythicalBeastCountLimit, active4);
		SetActiveSafe(rejectRoot, active: true);
	}

	public void Hide()
	{
		SetActiveSafe(rejectRoot, active: false);
	}

	private static void SetActiveSafe(GameObject go, bool active)
	{
		if (go != null && go.activeSelf != active)
		{
			go.SetActive(active);
		}
	}
}
