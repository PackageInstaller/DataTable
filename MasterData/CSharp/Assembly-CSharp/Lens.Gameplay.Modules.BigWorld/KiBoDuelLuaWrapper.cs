using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoDuelLuaWrapper
{
	public struct KiBoEntityData
	{
		public Transform entityTrans;

		public ECampType campType;

		public EEntityType entityType;
	}

	public static void SetCurrentLevel(int level)
	{
		KiboDuelAPI.SetCurrentLevel(level);
	}

	public static bool IsInKiBoDuel()
	{
		return KiboDuelAPI.IsInKiBoDuel();
	}

	public static bool IsSummonPosValid()
	{
		return KiboDuelAPI.IsSummonPosValid();
	}

	public static void SetCurrentLevelBuff(List<int> buffList)
	{
		KiboDuelAPI.SetCurrentLevelBuff(buffList);
	}

	public static void KiBoSummonStart(ulong guid)
	{
		KiboDuelAPI.KiBoSummonStart(guid);
	}

	public static void KiBoDragSummonStart(ulong guid, int pointerId = 0)
	{
		KiboDuelAPI.KiBoDragSummonStart(guid, pointerId);
	}

	public static void KiBoSummonCancel()
	{
		KiboDuelAPI.KiBoSummonCancel();
	}

	public static void KiBoSummonConfirm()
	{
		KiboDuelAPI.KiBoSummonConfirm();
	}

	public static void RingKiboFirstDebugSummon()
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		TDKiboDuelMap mapTd = KiboDuelSimulatorManager.instance.kiboDuelTeam.GetMapTd();
		Vector3 vector = mapTd.GetNpcPos();
		TDWorldPosPath data = TDWorldPosPathTable.GetData(mapTd.prefabID, mapTd.summonPos2.get_Item(1), mapTd.summonPos2.get_Item(2));
		if (data != null)
		{
			vector = data.posPoint.ToVec3();
		}
		KiboDuelSimulatorManager.instance.redKiBoRingSimulatorCardGroup.SummonKiBo(0, vector, Quaternion.LookRotation(controllingHeroEntity.entity.data.transform.position - vector), null);
	}

	public static KiBoDuelData GetDuelData()
	{
		return KiboDuelAPI.GetDuelData();
	}

	public static void RestartDuel()
	{
		KiboDuelAPI.RestartDuel();
	}

	public static List<KiBoEntityData> GetAllEntityData()
	{
		return KiboDuelAPI.GetAllEntityData();
	}

	public static void EnterKiBoVersusCommonSkill(int slotId)
	{
		KiboDuelAPI.EnterKiBoVersusCommonSkill(slotId);
	}

	public static void OutKiBoVersusCommonSkill()
	{
		KiboDuelAPI.OutKiBoVersusCommonSkill();
	}

	public static void DoKiBoVersusCommonSkill1()
	{
		KiboDuelAPI.DoKiBoVersusCommonSkill1();
	}

	public static void DoKiBoVersusCommonSkill2()
	{
		KiboDuelAPI.DoKiBoVersusCommonSkill2();
	}

	public static bool CanSummon()
	{
		return KiboDuelAPI.CanSummon();
	}

	public static bool CanSkill()
	{
		return KiboDuelAPI.CanSkill();
	}

	public static void EndKiboDuel(bool flag)
	{
		KiboDuelAPI.EndKiboDuel(flag);
	}

	public static void SwitchBirdView()
	{
		KiboDuelAPI.SwitchBirdView();
	}

	public static void ResumeKiboDuel(bool flag)
	{
		KiboDuelAPI.ResumeKiboDuel(flag);
	}

	public static void ToNextAreaLevelUp()
	{
		StoreManager.GetStore<KiBoDuelStore>().ToNextAreaLevelUp();
	}
}
