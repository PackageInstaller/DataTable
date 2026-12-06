using System.Collections.Generic;
using GF2.Physics;
using LogEngine;
using UnityEngine;

public sealed class HGGFJMJPJKF : PHGABEONBPO
{
	protected RagdollMonitor LGFANGAJIEK;

	protected void HINKBCCJHKM(Transform DOLEHBJCPFJ, Vector3 MAFGBGEHLBJ, float HNELGNMLLDC)
	{
		if (null == LGFANGAJIEK)
		{
			LoggerHelper.Error("not find ragdoll system");
			return;
		}
		if (null == DOLEHBJCPFJ)
		{
			LoggerHelper.Error("传入的受击点 为 null");
			return;
		}
		List<RagdollMonitor.BoneBind> hitableBoneBind = LGFANGAJIEK.HitableBoneBind;
		if (hitableBoneBind.Count <= 0)
		{
			Debug.LogError(NMMOCLDOLIG.MOLMKCBPIAH + "上的RagdollMonitor里的可受击骨骼数为0，无法造成任何受击效果，请检查一下。");
			return;
		}
		int index = Random.Range(0, hitableBoneBind.Count);
		Transform boneTrans = hitableBoneBind.get_Item(index).boneTrans;
		LGFANGAJIEK.BGIEPPBKOFO(boneTrans, MAFGBGEHLBJ, BDMJAHKAFJH: false, HNELGNMLLDC);
	}

	protected override void FHCEJPHMDIK()
	{
	}

	public unsafe HGGFJMJPJKF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(short*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xFE37*/;
	}

	public float AEIPNKKBFGE(Transform DOLEHBJCPFJ, Vector3 MAFGBGEHLBJ, float HNELGNMLLDC)
	{
		if (null == LGFANGAJIEK)
		{
			LoggerHelper.Error("not find ragdoll system");
			return 0f;
		}
		if (null == DOLEHBJCPFJ)
		{
			LoggerHelper.Error("传入的受击点 为 null");
			return 0f;
		}
		List<RagdollMonitor.BoneBind> hitableBoneBind = LGFANGAJIEK.HitableBoneBind;
		if (hitableBoneBind.Count <= 0)
		{
			Debug.LogError(NMMOCLDOLIG.MOLMKCBPIAH + "上的RagdollMonitor里的可受击骨骼数为0，无法造成任何受击效果，请检查一下。");
			return 0f;
		}
		int num = Random.Range(0, hitableBoneBind.Count);
		Transform boneTrans = hitableBoneBind.get_Item(num).boneTrans;
		if (null == boneTrans)
		{
			ICGIBJMKKJL.JDBICMFCDPD("HurtAni Error DzUnit Name = {0} RagdollMonitor.BoneBind hitPoint is null index = {1}", NMMOCLDOLIG.MOLMKCBPIAH, num);
			return 0f;
		}
		LGFANGAJIEK.BGIEPPBKOFO(boneTrans, MAFGBGEHLBJ, BDMJAHKAFJH: false, HNELGNMLLDC);
		return 0f;
	}

	public float IADKACKLPGM(Transform HNECBOIFOCO)
	{
		Vector3 mAFGBGEHLBJ = NMMOCLDOLIG.LLJMDMEOLKJ.transform.InverseTransformPoint(HNECBOIFOCO.position);
		return AEIPNKKBFGE(HNECBOIFOCO, mAFGBGEHLBJ, 1f);
	}

	protected override bool ENJOHBDDLGM()
	{
		LGFANGAJIEK = NMMOCLDOLIG.HFDJAMHIMAA<RagdollMonitor>(GFAMPEJGMOO: true);
		if (LGFANGAJIEK == null)
		{
			return false;
		}
		LGFANGAJIEK.PEBIPKBIGMG(KBEBLHEANKM.HICMEDNOCNN);
		return true;
	}
}
