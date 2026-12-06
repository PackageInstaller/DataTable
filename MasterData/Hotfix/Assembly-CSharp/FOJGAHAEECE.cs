using System;
using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class FOJGAHAEECE : BLEAJLDFPDF
{
	private HIKBIPGBMCJ EEEDHAJELCN;

	private string OJNEGKGBKCL = "CMTopViewCamera";

	private bool IOBAKOBHALE = true;

	private bool GHJIEOGOEMJ;

	private Vector3 BKPPENPHHLK;

	private float LLJCMJBBLHL;

	private Action AMIDGIMEFDA;

	private bool ECMGDEIGOKF(global::HNKLHDJFJJL<EJGDHNKAFLA> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		EMMGFGBEHCB();
		IOBAKOBHALE = true;
		return true;
	}

	private bool CNIJNEJIPJE(global::HNKLHDJFJJL<EJGDHNKAFLA> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		FNBGNHGODND(KADMGCKFHND);
		return true;
	}

	private void EMMGFGBEHCB()
	{
		BDBNOABOLEK.Follow = null;
	}

	private bool APOJJPILAAK(global::HNKLHDJFJJL<EJGDHNKAFLA> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		if (!BKALHKIEALP())
		{
			return true;
		}
		if (!IOBAKOBHALE)
		{
			return true;
		}
		IHHDJLKCOIG.DPCEDMOEMNE dPCEDMOEMNE = new IHHDJLKCOIG.DPCEDMOEMNE();
		dPCEDMOEMNE.JGGMFFIODPC = (Vector2)KLEKEKBHFIK;
		if (BDBNOABOLEK.Follow != null)
		{
			dPCEDMOEMNE.AFEANGCIHIP = BDBNOABOLEK.Follow.position;
		}
		else
		{
			dPCEDMOEMNE.AFEANGCIHIP = Singleton<HAPJHGJPHMA>.Instance.PJOPLFMLOPC(0u).DIGBPALPCIE();
		}
		FFFGAJGEOLP.OBOONDNMPED<IHHDJLKCOIG>(dPCEDMOEMNE);
		return true;
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<EJGDHNKAFLA> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		GEMNPCKGAIA(OJNEGKGBKCL);
		POKNMPLHGLK(LNMNGHLKAMN.InputCameraMoveBegin, APOJJPILAAK);
		POKNMPLHGLK(LNMNGHLKAMN.SwitchCameraFollow, CNIJNEJIPJE);
		POKNMPLHGLK(LNMNGHLKAMN.CancelCameraFollow, ECMGDEIGOKF);
	}

	private void IBFNBMNJBAC(HIKBIPGBMCJ HLENOEFFOKD, float FFEENLBCEIF = 0f)
	{
		if (HLENOEFFOKD != null)
		{
			EEEDHAJELCN = HLENOEFFOKD;
		}
		if (EEEDHAJELCN == null)
		{
			BDBNOABOLEK.Follow = null;
			GHJIEOGOEMJ = false;
			return;
		}
		BDBNOABOLEK.Follow = EEEDHAJELCN.HEBKNOICEHN.GBNCDMBLKMC().transform;
		BDBNOABOLEK.GetCinemachineComponent<CinemachineFramingTransposer>().m_TrackedObjectOffset.y = FFEENLBCEIF;
		GHJIEOGOEMJ = true;
		BKPPENPHHLK = Vector3.zero;
		LLJCMJBBLHL = 0f;
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<EJGDHNKAFLA> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		CFKGNJFCCFB(MKJAGHBNNEC(OJNEGKGBKCL, AHKOGPKFJLF.LIHLPJEPNBA + OJNEGKGBKCL, 0));
		FNBGNHGODND(LCHDHKPOFMB);
	}

	private void OMMAAOKJNHM(EKKKHKMDFCI JCMPGFFGENB, float FFEENLBCEIF = 0f)
	{
		if (JCMPGFFGENB == null)
		{
			BDBNOABOLEK.Follow = null;
			GHJIEOGOEMJ = false;
			return;
		}
		BDBNOABOLEK.Follow = JCMPGFFGENB.GOOKFMAHKFF.transform;
		BDBNOABOLEK.GetCinemachineComponent<CinemachineFramingTransposer>().m_TrackedObjectOffset.y = FFEENLBCEIF;
		GHJIEOGOEMJ = true;
		BKPPENPHHLK = Vector3.zero;
		LLJCMJBBLHL = 0f;
	}

	private void FNBGNHGODND(object LCHDHKPOFMB)
	{
		object obj = LCHDHKPOFMB;
		if (LCHDHKPOFMB is DNJBEJGCEKM dNJBEJGCEKM)
		{
			obj = dNJBEJGCEKM.NGKDJOAJPGD;
		}
		if (!(obj is LJPGJDCBBJL lJPGJDCBBJL))
		{
			JPEAOPCAEDK.MLMGJKIELBH("摄像机参数异常");
			return;
		}
		IOBAKOBHALE = lJPGJDCBBJL.MIKODJNIDJE;
		AMIDGIMEFDA = lJPGJDCBBJL.EMPFAKAJIFH;
		if (lJPGJDCBBJL.CCLJEOGLOGC != null)
		{
			IBFNBMNJBAC(lJPGJDCBBJL.CCLJEOGLOGC, lJPGJDCBBJL.FFEENLBCEIF);
		}
		else
		{
			OMMAAOKJNHM(lJPGJDCBBJL.PPMAAOMNFGP, lJPGJDCBBJL.FFEENLBCEIF);
		}
	}

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<EJGDHNKAFLA> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		if (!GHJIEOGOEMJ)
		{
			return;
		}
		float time = Time.time;
		if (time - LLJCMJBBLHL < 0.5f)
		{
			return;
		}
		LLJCMJBBLHL = time;
		Vector3 position = BDBNOABOLEK.transform.position;
		if ((double)(position - BKPPENPHHLK).sqrMagnitude <= 0.0001)
		{
			GHJIEOGOEMJ = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.CameraFollowFinish, null, null);
			if (AMIDGIMEFDA != null)
			{
				AMIDGIMEFDA.OIGDDKFNLFK();
				AMIDGIMEFDA = null;
			}
		}
		else
		{
			BKPPENPHHLK = position;
		}
	}
}
