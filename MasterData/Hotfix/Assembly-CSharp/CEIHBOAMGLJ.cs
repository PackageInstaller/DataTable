using CommonFrameWork;
using Lobby.World;
using LobbyEventManager;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CEIHBOAMGLJ
{
	private uint GLMHFKJLMDP;

	private GPDCPOHFKPD BNJHMPKLOAL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image JLAOPHIJGLJ;

	public void FBDPGDOINDK(uint FGGOFDJBDKM, BIEKJCNGBCH FDGJBKFAAHI, int JFDBEBMJNEE, int ACNCHPFIIJP)
	{
		if (FDGJBKFAAHI != null)
		{
			GPDCPOHFKPD gPDCPOHFKPD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.DEEDIMPHIBA(FDGJBKFAAHI.EOICOPLMKAL.OMPKIALFHKL);
			Vector3 NMKNAJPAIIM;
			Vector3 PCBCGFPMMGI;
			if (gPDCPOHFKPD != null && gPDCPOHFKPD.PPJGFEAOAKE != null && gPDCPOHFKPD.IDCDOBMGOKG == FGGOFDJBDKM)
			{
				BNJHMPKLOAL = gPDCPOHFKPD;
				Vector3 localPosition = ENFOKJHHGFG.CDJLIEIAHHN(gPDCPOHFKPD.PPJGFEAOAKE.position);
				IIOABMACGMK.gameObject.transform.localPosition = localPosition;
			}
			else if (LobbyHelper.LFOGANBBAFE(FGGOFDJBDKM))
			{
				Vector3 vector = new Vector3(-14.09252f, 18.455f, -82.71928f);
				float num = 3f;
				float num2 = vector.z + (float)(ACNCHPFIIJP - 1) * num * 0.5f;
				Vector3 localPosition2 = ENFOKJHHGFG.CDJLIEIAHHN(new Vector3(vector.x, vector.y, num2 - (float)JFDBEBMJNEE * num));
				IIOABMACGMK.gameObject.transform.localPosition = localPosition2;
			}
			else if (HJFIHDFHLNM.OBNDIEJOCPI(FDGJBKFAAHI.IEFEGJGGKMH, out NMKNAJPAIIM, out PCBCGFPMMGI))
			{
				Vector3 localPosition3 = ENFOKJHHGFG.CDJLIEIAHHN(NMKNAJPAIIM);
				IIOABMACGMK.gameObject.transform.localPosition = localPosition3;
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
	}

	public void MHEEICBDOEE()
	{
	}

	public void Update()
	{
		if (BNJHMPKLOAL != null && BNJHMPKLOAL.PPJGFEAOAKE != null)
		{
			Vector3 localPosition = ENFOKJHHGFG.CDJLIEIAHHN(BNJHMPKLOAL.PPJGFEAOAKE.position);
			IIOABMACGMK.gameObject.transform.localPosition = localPosition;
		}
	}

	public void FBDPGDOINDK(BaseLobbyEvent LHHJMBJIDEL)
	{
		Vector3 localPosition = ENFOKJHHGFG.CDJLIEIAHHN(LHHJMBJIDEL.PPJFPDCEGLL(GLMHFKJLMDP));
		IIOABMACGMK.gameObject.transform.localPosition = localPosition;
	}

	public void FMBIPNMEOEG(uint CLJKOPMDEHI)
	{
		FKMNILKEKEL dataById = LKPKEOCIFAI.EDNMADKKMCG.GetDataById(CLJKOPMDEHI);
		if (dataById != null)
		{
			JLAOPHIJGLJ.DMDCAAIMKDO(APCFNMEIDEM.MGDHICNJGFG("Avatar", dataById.KDOFGHLOOCC));
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public CEIHBOAMGLJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(uint GLMHFKJLMDP)
	{
		this.GLMHFKJLMDP = GLMHFKJLMDP;
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		if (dataById != null)
		{
			OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dataById.LOOJIMMPAKK);
			if (dataById2 != null)
			{
				JLAOPHIJGLJ.sprite = APCFNMEIDEM.MGDHICNJGFG("Avatar", dataById2.CLPIBAHMDDP);
			}
		}
	}
}
