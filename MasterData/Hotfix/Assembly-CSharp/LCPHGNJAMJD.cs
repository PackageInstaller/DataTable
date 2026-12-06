using System.Runtime.CompilerServices;
using GF.DarKov.ECS;
using UnityEngine;

public class LCPHGNJAMJD : BOKNLBMHDEO, KHGLMFEDMKD, JCMIIHNGEBA, ALEJIAOFHDN, KCGNJLPELGI
{
	private class BHHLCOJMIGO : GBKHGKCNLLH.MOPJFGBPHHK
	{
		[CompilerGenerated]
		private readonly NOIBENINIII JHOJJMHEFCC__BackingField;

		[CompilerGenerated]
		private readonly DarKovMonoWeaknessBox HOALKEPOMGC__BackingField;

		public int DECAHODEMEC => EGPOKHLBGIN?.DIMLPEDMIBI?.PECNJHLPLBO?.GetInstanceID() ?? (-1);

		public NOIBENINIII EGPOKHLBGIN
		{
			[CompilerGenerated]
			get
			{
				return JHOJJMHEFCC__BackingField;
			}
		}

		public Vector3 BMPKMJAHGJB => MOAOKKHEJPD?.transform.TransformPoint(MOAOKKHEJPD.center) ?? EGPOKHLBGIN.DIMLPEDMIBI.FMFKPIGFEJD.position;

		public DarKovMonoWeaknessBox MOAOKKHEJPD
		{
			[CompilerGenerated]
			get
			{
				return HOALKEPOMGC__BackingField;
			}
		}

		public BHHLCOJMIGO(NOIBENINIII DKCCIKDMMLJ, DarKovMonoWeaknessBox COPGJEIFAPA)
		{
			JHOJJMHEFCC__BackingField = DKCCIKDMMLJ;
			HOALKEPOMGC__BackingField = COPGJEIFAPA;
		}
	}

	private GBKHGKCNLLH.DDMOFGMNPKJ[] ALGMNMHCECK;

	private BHHLCOJMIGO[] IJKDPPCDPMP;

	private DarKovMonoMeshMap KKOJBHEIBLD;

	public void FGEMEAAKNNJ(float PHLIBECGKMO)
	{
		if (ALGMNMHCECK != null && IJKDPPCDPMP != null)
		{
			for (int i = 0; i < ALGMNMHCECK.Length; i++)
			{
				ALGMNMHCECK[i].BMPKMJAHGJB = IJKDPPCDPMP[i].MOAOKKHEJPD.transform.position;
				ALGMNMHCECK[i].MBBACMGANGM = IJKDPPCDPMP[i].MOAOKKHEJPD.transform.rotation;
				ALGMNMHCECK[i].AJDDJIHICGJ = true;
			}
		}
	}

	private void PKGJIBFDIKK()
	{
		if (ALGMNMHCECK != null && IJKDPPCDPMP != null)
		{
			FGEMEAAKNNJ(0f);
			bool jHPBPHNNDNB = DNCPDCJEAIG?.MAOHHLJACDI != null && !DNCPDCJEAIG.MAOHHLJACDI.OOKDOHDEFMC;
			GBKHGKCNLLH.DDMOFGMNPKJ[] aLGMNMHCECK = ALGMNMHCECK;
			for (int i = 0; i < aLGMNMHCECK.Length; i++)
			{
				aLGMNMHCECK[i].JHPBPHNNDNB = jHPBPHNNDNB;
			}
		}
	}

	public void HKNEPIEJNNK(KLEJAKJNEKA IMKMEEMFBJP)
	{
		DarKovMonoWeaknessBox[] componentsInChildren = IMKMEEMFBJP.PECNJHLPLBO.GetComponentsInChildren<DarKovMonoWeaknessBox>();
		if (componentsInChildren != null && DNCPDCJEAIG.MAOHHLJACDI.DIJDNBIMFDD != null)
		{
			IJKDPPCDPMP = new BHHLCOJMIGO[componentsInChildren.Length];
			ALGMNMHCECK = new GBKHGKCNLLH.DDMOFGMNPKJ[componentsInChildren.Length];
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				IJKDPPCDPMP[i] = new BHHLCOJMIGO(DNCPDCJEAIG.MAOHHLJACDI, componentsInChildren[i]);
				ALGMNMHCECK[i] = DNCPDCJEAIG.MAOHHLJACDI.DIJDNBIMFDD.HBNAIMODKPK((componentsInChildren[i].shape != DarKovMonoWeaknessBox.OMHMBKKEDDH.Cube) ? JJHIGFGHGMP.Sphere : JJHIGFGHGMP.Cube, componentsInChildren[i].center, componentsInChildren[i].size, 8u, null, null, DEPMOMBNFMD: false);
				ALGMNMHCECK[i].GIHKAGKCKEL = IJKDPPCDPMP[i];
				ALGMNMHCECK[i].BMPKMJAHGJB = componentsInChildren[i].transform.position;
				ALGMNMHCECK[i].MBBACMGANGM = componentsInChildren[i].transform.rotation;
				ALGMNMHCECK[i].AJDDJIHICGJ = true;
			}
		}
		KKOJBHEIBLD = IMKMEEMFBJP.PECNJHLPLBO.GetComponentInChildren<DarKovMonoMeshMap>();
		PKGJIBFDIKK();
	}

	public void LBDLCCAFBDM(KLEJAKJNEKA IMKMEEMFBJP)
	{
		IJKDPPCDPMP = null;
		if (ALGMNMHCECK != null)
		{
			GBKHGKCNLLH.DDMOFGMNPKJ[] aLGMNMHCECK = ALGMNMHCECK;
			foreach (GBKHGKCNLLH.DDMOFGMNPKJ dDMOFGMNPKJ in aLGMNMHCECK)
			{
				DNCPDCJEAIG.MAOHHLJACDI.DIJDNBIMFDD.LKOJFDABECN(dDMOFGMNPKJ.BJHIGAPDGBP);
			}
			ALGMNMHCECK = null;
		}
		KKOJBHEIBLD = null;
	}

	public void ENNLADGPKPG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCE*/;
	}

	public Renderer[] JFBCAEAKBII(DarKovMonoMeshMap.DGNJPJKICDJ PAPJDGEPNMB)
	{
		if (KKOJBHEIBLD != null)
		{
			DarKovMonoMeshMap.MeshConfig[] meshList = KKOJBHEIBLD.MeshList;
			for (int i = 0; i < meshList.Length; i++)
			{
				DarKovMonoMeshMap.MeshConfig meshConfig = meshList[i];
				if (meshConfig.Type == PAPJDGEPNMB)
				{
					return meshConfig.Meshes;
				}
			}
		}
		return null;
	}

	public void OKGJPLHBPJC(KLEJAKJNEKA IMKMEEMFBJP)
	{
	}

	public void PNLGPGHKBDG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCE*/;
	}
}
