using System.Collections.Generic;
using GF.DarKov;
using GF2.Physics;
using LogEngine;
using UnityEngine;

public sealed class EDHKKBONHBB : KAPHADNMBFM
{
	protected RagdollMonitor LGFANGAJIEK;

	private BoneHitReactionCtrl LMNMFJPFGDB;

	public RagdollMonitor LIIODIEJAMP => LGFANGAJIEK;

	public BoneHitReactionCtrl AGANNIFOIFF => LMNMFJPFGDB;

	private void MIJMBCHEDMP()
	{
		GameObject gameObject = NMMOCLDOLIG.LLJMDMEOLKJ;
		if (!(gameObject == null))
		{
			LMNMFJPFGDB = gameObject.GetComponent<BoneHitReactionCtrl>();
			if (LMNMFJPFGDB == null)
			{
				LMNMFJPFGDB = gameObject.AddComponent<BoneHitReactionCtrl>();
			}
			LMNMFJPFGDB.ragdollMonitor = LGFANGAJIEK;
			LMNMFJPFGDB.CLHHOKBPBPL();
		}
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
		MIJMBCHEDMP();
		return true;
	}

	public float IADKACKLPGM(Vector3 MAFGBGEHLBJ, float KOIOGLNOFPH = 1f)
	{
		int num = Random.Range(0, 3);
		GBNCEDLEFGF kCHNFGCFAOM = GBNCEDLEFGF.spine;
		switch (num)
		{
		case 1:
			kCHNFGCFAOM = GBNCEDLEFGF.leftUpperArm;
			break;
		case 2:
			kCHNFGCFAOM = GBNCEDLEFGF.rightUpperArm;
			break;
		}
		Transform transform = LGFANGAJIEK.JMBCBDLONIN(kCHNFGCFAOM);
		if (transform == null)
		{
			return 0f;
		}
		return AEIPNKKBFGE(transform, MAFGBGEHLBJ, KOIOGLNOFPH, BELBFACBIAH: false);
	}

	public EDHKKBONHBB()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ >= checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public float AEIPNKKBFGE(Transform DOLEHBJCPFJ, Vector3 MAFGBGEHLBJ, float HNELGNMLLDC, bool BELBFACBIAH = true)
	{
		if (null == LGFANGAJIEK)
		{
			LoggerHelper.Error("not find ragdoll system");
			return 0f;
		}
		Transform transform = null;
		if (BELBFACBIAH)
		{
			List<RagdollMonitor.BoneBind> hitableBoneBind = LGFANGAJIEK.HitableBoneBind;
			if (hitableBoneBind.Count <= 0)
			{
				Debug.LogError(NMMOCLDOLIG.MOLMKCBPIAH + "上的RagdollMonitor里的可受击骨骼数为0，无法造成任何受击效果，请检查一下。");
				return 0f;
			}
			int num = Random.Range(0, hitableBoneBind.Count);
			transform = hitableBoneBind.get_Item(num).boneTrans;
			if (null == transform)
			{
				ICGIBJMKKJL.JDBICMFCDPD("HurtAni Error DzUnit Name = {0} RagdollMonitor.BoneBind hitPoint is null index = {1}", NMMOCLDOLIG.MOLMKCBPIAH, num);
				return 0f;
			}
		}
		else
		{
			if (null == DOLEHBJCPFJ)
			{
				LoggerHelper.Error("传入的受击点 为 null");
				return 0f;
			}
			if (!LGFANGAJIEK.IFJABGMAMOB(DOLEHBJCPFJ))
			{
				return 0f;
			}
			transform = DOLEHBJCPFJ;
		}
		LMNMFJPFGDB.KDFOAAKEKDA(DOLEHBJCPFJ, MAFGBGEHLBJ, HNELGNMLLDC);
		return 0f;
	}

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
		LGFANGAJIEK.RagdollManager.hitReactionForceThreshold = 0.1f;
		LGFANGAJIEK.BGIEPPBKOFO(boneTrans, MAFGBGEHLBJ, BDMJAHKAFJH: false, HNELGNMLLDC);
	}

	protected override void FHCEJPHMDIK()
	{
		if (LMNMFJPFGDB != null)
		{
			Object.Destroy(LMNMFJPFGDB);
			LMNMFJPFGDB = null;
		}
	}
}
