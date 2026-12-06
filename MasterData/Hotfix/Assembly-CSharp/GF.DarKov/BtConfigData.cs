using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GF2.FixedMath;
using UnityEngine;
using UnityEngine.AI;

namespace GF.DarKov;

[Serializable]
public class BtConfigData
{
	public struct LIPJCMKKEFL
	{
		public uint FJLPDJOIEAI;

		public Vector3 GLCMHPAENDH()
		{
			return DMAIBPDOCDD.DDIEJIKCEEN.EGBCBDMBDLM(FJLPDJOIEAI).COAJIAIFHLN.NNIKPDKALCI;
		}
	}

	public struct KKIFKALAJCH
	{
		public uint BDAFCMGAIPG;

		public uint LDMDEEFBIKO;

		public Vector3 GMFNHABFAJH;

		public Vector3 JACPAJCIEPK()
		{
			Vector3 gMFNHABFAJH = GMFNHABFAJH;
			uint bDAFCMGAIPG = BDAFCMGAIPG;
			uint lDMDEEFBIKO = LDMDEEFBIKO;
			for (int i = 0; i < 30; i++)
			{
				float f = UnityEngine.Random.Range(0f, 360f) * ((float)Math.PI / 180f);
				float num = Mathf.Sqrt(UnityEngine.Random.Range(bDAFCMGAIPG * bDAFCMGAIPG, lDMDEEFBIKO * lDMDEEFBIKO));
				if (NavMesh.SamplePosition(gMFNHABFAJH + new Vector3(Mathf.Cos(f) * num, 0f, Mathf.Sin(f) * num), out var hit, 1f, -1))
				{
					return hit.position;
				}
			}
			Debug.LogWarning($"[DKGetRandomPosInRangeAction] 在环形范围 [{bDAFCMGAIPG}, {lDMDEEFBIKO}] 内未找到有效的 NavMesh 位置，尝试次数：{30}");
			return Vector3.zero;
		}
	}

	public struct AGKDBFCPPFE
	{
		public float IOGPPMLPBDE;

		public Vector3 MHHJKBENFEF;

		public List<NOIBENINIII> PHNJKBIKCNP()
		{
			List<NOIBENINIII> PLDNADKNAIA = new List<NOIBENINIII>();
			DMAIBPDOCDD.DDIEJIKCEEN.LKOGPJGLDIF(GAOIAFMJJNA.InterationEntity, ref PLDNADKNAIA, new FPHGDKJCODL(MHHJKBENFEF, Vector3.zero, IOGPPMLPBDE));
			return PLDNADKNAIA;
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct DMNMMIFDDKH
	{
		public Vector3 KOCFLFCINPJ(NOIBENINIII DKCCIKDMMLJ)
		{
			if (DKCCIKDMMLJ.BLLNJPPEOKF.FFEMOGKDGLP().AJHLILKGHPP(out var IEELGIJIDAL))
			{
				return new Vector3(fix64.KPIDMNAKHIJ(IEELGIJIDAL.BMPKMJAHGJB.x), fix64.KPIDMNAKHIJ(IEELGIJIDAL.BMPKMJAHGJB.y), fix64.KPIDMNAKHIJ(IEELGIJIDAL.BMPKMJAHGJB.z));
			}
			return Vector3.zero;
		}
	}

	public LFOOMEJNAMO GetDataType;

	public uint SkillIDByLoot;

	public uint AttackTargetUid;

	public float DistToTargetUid;

	[HideInInspector]
	public int AttributeValue;

	[HideInInspector]
	public Vector3 RandomInRange;

	public int RandomMin;

	public int RandomMax;

	public BtConfigData()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
