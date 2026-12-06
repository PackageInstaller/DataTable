using Cinemachine;
using UnityEngine;

public sealed class MEFCLCKPBAN : OGCPIJPJHII
{
	private GameObject IGAHMOGJDHJ;

	private CinemachineVirtualCamera HIMMNANLLNP;

	private MGAIGMMGKLA GDLEOKDBOJD;

	private EHCDILGKJDE LHEBNPAEMOH;

	private Vector3 LIFEOFFPOHK;

	private float DCBLFDOEMPP;

	private bool JOBNFBJPGFK;

	private bool PIMGFPMOGHM;

	private NIMGAKAGLBC BHDEHJKGHLH;

	private EDDBFAJMELK AGJGCDIDOIH;

	public bool FECCJGGOLLC => !JOBNFBJPGFK;

	public bool PLBOBPNMIIK => true;

	public EDDBFAJMELK BFNMHCFDELN => AGJGCDIDOIH;

	private static float MIGCICIAALL()
	{
		CinemachineCore instance = CinemachineCore.Instance;
		if (instance == null || instance.BrainCount <= 0)
		{
			return 0f;
		}
		CinemachineBrain activeBrain = instance.GetActiveBrain(0);
		if (!(activeBrain != null))
		{
			return 0f;
		}
		return activeBrain.m_DefaultBlend.m_Time;
	}

	private void FPLMPKGLEGL()
	{
		if (!(IGAHMOGJDHJ == null))
		{
			BHDEHJKGHLH.COAJIAIFHLN(LIFEOFFPOHK, 45f, 8f, 0f, out var OPADFCOKLIM, out var LLKOLAIIBDB);
			IGAHMOGJDHJ.transform.SetPositionAndRotation(OPADFCOKLIM, LLKOLAIIBDB);
		}
	}

	private void DDPHLDBBLPI()
	{
		BHDEHJKGHLH = NIMGAKAGLBC.FMGMCEJGNEJ(NKKIJGDCLGA.NKAPEHMHMDB);
		HIMMNANLLNP.m_Lens.FieldOfView = (BHDEHJKGHLH.JENNNLEINPI ? BHDEHJKGHLH.DAMPHEOKIEN : 40f);
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		if (AGJGCDIDOIH == EDDBFAJMELK.Idle)
		{
			return;
		}
		if (!JOBNFBJPGFK && !PIMGFPMOGHM && IGAHMOGJDHJ != null && LHEBNPAEMOH.MIKILPPDFAO)
		{
			if (NCKMAJCNHLI.OOCBHGKDJBC(in LHEBNPAEMOH, out var PLBJLNMMDCI))
			{
				LIFEOFFPOHK = PLBJLNMMDCI;
				FPLMPKGLEGL();
			}
			else
			{
				PIMGFPMOGHM = true;
				ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] camera target lost in flight " + NAGEBALHOFD(in GDLEOKDBOJD) + "(镜头停在最后有效位置)");
			}
		}
		if (AGJGCDIDOIH != EDDBFAJMELK.Showing)
		{
			return;
		}
		DCBLFDOEMPP -= MDIJHOFAPFM;
		if (!(DCBLFDOEMPP > 0f))
		{
			AGJGCDIDOIH = EDDBFAJMELK.Finished;
			if (JOBNFBJPGFK)
			{
				CMFFJJCDHPH();
			}
		}
	}

	public MEFCLCKPBAN()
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

	private bool PLJCCMABACN(float PHCIAPNCCNL)
	{
		JOBNFBJPGFK = true;
		GDLEOKDBOJD = default;
		LHEBNPAEMOH = default;
		PIMGFPMOGHM = false;
		if (HIMMNANLLNP != null)
		{
			HIMMNANLLNP.Priority = -9999;
		}
		float a = ((PHCIAPNCCNL > 0f) ? PHCIAPNCCNL : 1f);
		DCBLFDOEMPP = Mathf.Max(a, MIGCICIAALL()) + 0.1f;
		AGJGCDIDOIH = EDDBFAJMELK.Showing;
		return true;
	}

	private static string NAGEBALHOFD(in MGAIGMMGKLA IEELGIJIDAL)
	{
		return $"kind={IEELGIJIDAL.HPJHGCMDJAB} anchor={IEELGIJIDAL.MDLNJHNCODL} instance={IEELGIJIDAL.DECAHODEMEC}";
	}

	public void BNMIMODLHDJ()
	{
		CMFFJJCDHPH();
		GDLEOKDBOJD = default;
		LHEBNPAEMOH = default;
		PIMGFPMOGHM = false;
		JOBNFBJPGFK = false;
		DCBLFDOEMPP = 0f;
		AGJGCDIDOIH = EDDBFAJMELK.Idle;
	}

	public bool FJCKNDEFDKB(PMIHJNFOGCN LBAGFFMFJLC, CNDEPAJMCDE FJOHFBDLKDH)
	{
		if (FJOHFBDLKDH is NMOIABPGLEK nMOIABPGLEK)
		{
			return PLJCCMABACN(nMOIABPGLEK.LGBDIGJNPOM);
		}
		if (FJOHFBDLKDH is IGDMFPHJDNP iGDMFPHJDNP)
		{
			return MLCBIPNBJLE(LBAGFFMFJLC, iGDMFPHJDNP.KKGEHCPMFDC, iGDMFPHJDNP.FHGFCABIMMN, iGDMFPHJDNP.GGIGKOANHFD, iGDMFPHJDNP.DJDMBFAGDKH);
		}
		if (!(FJOHFBDLKDH is FENKJAFELLH fENKJAFELLH))
		{
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		return MLCBIPNBJLE(LBAGFFMFJLC, MGAIGMMGKLA.HOBPOADFJMG(fENKJAFELLH.MDLNJHNCODL), fENKJAFELLH.FHGFCABIMMN, fENKJAFELLH.GGIGKOANHFD, fENKJAFELLH.DJDMBFAGDKH);
	}

	private void MDNKFPLIBDB()
	{
		if (IGAHMOGJDHJ != null)
		{
			if (!IGAHMOGJDHJ.activeSelf)
			{
				IGAHMOGJDHJ.SetActive(value: true);
			}
		}
		else
		{
			IGAHMOGJDHJ = new GameObject("DarKovGuideCameraRig");
			HIMMNANLLNP = IGAHMOGJDHJ.AddComponent<CinemachineVirtualCamera>();
			DDPHLDBBLPI();
		}
	}

	private void HFLLFKLFMJK()
	{
		if (HIMMNANLLNP == null)
		{
			return;
		}
		int num = 0;
		CinemachineCore instance = CinemachineCore.Instance;
		if (instance != null)
		{
			int virtualCameraCount = instance.VirtualCameraCount;
			for (int i = 0; i < virtualCameraCount; i++)
			{
				CinemachineVirtualCameraBase virtualCamera = instance.GetVirtualCamera(i);
				if (!(virtualCamera == null) && (object)virtualCamera != HIMMNANLLNP && virtualCamera.Priority > num)
				{
					num = virtualCamera.Priority;
				}
			}
		}
		HIMMNANLLNP.Priority = num + 50;
	}

	private bool MLCBIPNBJLE(PMIHJNFOGCN LBAGFFMFJLC, in MGAIGMMGKLA IEELGIJIDAL, float MKLGCENPBKL, bool NFIBDBDNOMG, Vector3 HHENFOPAKGD)
	{
		GDLEOKDBOJD = IEELGIJIDAL;
		PIMGFPMOGHM = false;
		JOBNFBJPGFK = false;
		if (!NCKMAJCNHLI.PDOAHGJJJAM(LBAGFFMFJLC, in IEELGIJIDAL, out LHEBNPAEMOH))
		{
			if (!NFIBDBDNOMG)
			{
				ICGIBJMKKJL.HCACLDKOOCC("[DarKovGuide] camera target lost " + NAGEBALHOFD(in IEELGIJIDAL));
				AGJGCDIDOIH = EDDBFAJMELK.Finished;
				return false;
			}
			ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] camera target lost " + NAGEBALHOFD(in IEELGIJIDAL) + "(改用兜底坐标)");
			LHEBNPAEMOH = EHCDILGKJDE.JKFGLOJIBDF(HHENFOPAKGD);
		}
		LIFEOFFPOHK = LHEBNPAEMOH.KCMEGAFMJGO;
		MDNKFPLIBDB();
		FPLMPKGLEGL();
		HFLLFKLFMJK();
		float num = ((MKLGCENPBKL > 0f) ? MKLGCENPBKL : 1f);
		DCBLFDOEMPP = num + 0.1f;
		AGJGCDIDOIH = EDDBFAJMELK.Showing;
		return true;
	}

	private void CMFFJJCDHPH()
	{
		if (!(IGAHMOGJDHJ == null))
		{
			GameObject iGAHMOGJDHJ = IGAHMOGJDHJ;
			IGAHMOGJDHJ = null;
			HIMMNANLLNP = null;
			Object.Destroy(iGAHMOGJDHJ);
		}
	}
}
