using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

internal sealed class PJCEIEGFODM
{
	private const float JMEEHEKPAAA = 0.5f;

	private const float DKPFNDBFLJH = 20f;

	private readonly Transform IIHMKDNGOAA;

	private readonly GFButton IGFOELMFLOP;

	private readonly Text CBJFCPEKEPN;

	private MKFAADNDJKO IPGDKGJKDNO;

	private Action<MKFAADNDJKO> EOJDKAKHHMD;

	private Action<MKFAADNDJKO> NDKBIHCCFAG;

	private AJKNCHEJGEA AIJHBHHJEOM;

	private Vector3 AOCFDAEJEBL;

	private bool MJJMPCJFDGB;

	public void LMJEEKKJPBE(MKFAADNDJKO BEGJNPPJKJM, Action<MKFAADNDJKO> HJIHMPKANPF, Action<MKFAADNDJKO> OFBHJPMOMPB)
	{
		IPGDKGJKDNO = BEGJNPPJKJM;
		EOJDKAKHHMD = HJIHMPKANPF;
		NDKBIHCCFAG = OFBHJPMOMPB;
		CBJFCPEKEPN.text = BEGJNPPJKJM.MOLMKCBPIAH;
		IIHMKDNGOAA.gameObject.SetActive(value: true);
	}

	public void FJIIPFOOBHM()
	{
		if (IPGDKGJKDNO.NGIPKCINNBP != null && IPGDKGJKDNO.NGIPKCINNBP.NGDMOPIJLPG != null)
		{
			CBJFCPEKEPN.text = IPGDKGJKDNO.NGIPKCINNBP.PAHHECFAHGK();
		}
	}

	public void NHEEOCIMLBN(int JFDBEBMJNEE)
	{
		IIHMKDNGOAA.SetSiblingIndex(JFDBEBMJNEE);
	}

	private void GJCJBGAPCMC()
	{
		MGCGONJLHON();
		MJJMPCJFDGB = false;
		AOCFDAEJEBL = Input.mousePosition;
		AIJHBHHJEOM = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(0.5f, EJFFMNDLDOF);
	}

	private void MGCGONJLHON()
	{
		if (AIJHBHHJEOM != null)
		{
			AIJHBHHJEOM.OFCHJEBIIKP();
			AIJHBHHJEOM = null;
		}
	}

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		if (IIHMKDNGOAA.gameObject.activeSelf != ECACABAAFDJ)
		{
			IIHMKDNGOAA.gameObject.SetActive(ECACABAAFDJ);
		}
	}

	public void GCOIBHGFMOC()
	{
		MGCGONJLHON();
		IGFOELMFLOP.onClick.RemoveListener(LFOBCGNGCPB);
		IGFOELMFLOP.FEKHJKFFPAE.RemoveListener(GJCJBGAPCMC);
		IGFOELMFLOP.HGLPLLCIFCM.RemoveListener(MGCGONJLHON);
		IGFOELMFLOP.JMEGNLBOCJG.RemoveListener(MGCGONJLHON);
		UnityEngine.Object.DestroyImmediate(IIHMKDNGOAA.gameObject);
	}

	private void LFOBCGNGCPB()
	{
		if (MJJMPCJFDGB)
		{
			MJJMPCJFDGB = false;
		}
		else
		{
			EOJDKAKHHMD?.Invoke(IPGDKGJKDNO);
		}
	}

	private PJCEIEGFODM(Transform IIHMKDNGOAA)
	{
		this.IIHMKDNGOAA = IIHMKDNGOAA;
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CBJFCPEKEPN = component.GMBACJEEACH<Text>("mText_Text");
		IGFOELMFLOP = component.GMBACJEEACH<GFButton>("mBtn_ButtonTemplete");
		IGFOELMFLOP.onClick.AddListener(LFOBCGNGCPB);
		IGFOELMFLOP.FEKHJKFFPAE.AddListener(GJCJBGAPCMC);
		IGFOELMFLOP.HGLPLLCIFCM.AddListener(MGCGONJLHON);
		IGFOELMFLOP.JMEGNLBOCJG.AddListener(MGCGONJLHON);
	}

	private void EJFFMNDLDOF(object DMLAAAJAFLL)
	{
		AIJHBHHJEOM = null;
		if (!((Input.mousePosition - AOCFDAEJEBL).sqrMagnitude > 400f))
		{
			MJJMPCJFDGB = true;
			NDKBIHCCFAG?.Invoke(IPGDKGJKDNO);
		}
	}

	public static PJCEIEGFODM CPHAJOBJLKL(GameObject CHBEHMCJIID, Transform NMMILDIJDLE, MKFAADNDJKO IPGDKGJKDNO, Action<MKFAADNDJKO> EOJDKAKHHMD, Action<MKFAADNDJKO> NDKBIHCCFAG)
	{
		PJCEIEGFODM pJCEIEGFODM = new PJCEIEGFODM(UnityEngine.Object.Instantiate(CHBEHMCJIID, NMMILDIJDLE).transform);
		pJCEIEGFODM.LMJEEKKJPBE(IPGDKGJKDNO, EOJDKAKHHMD, NDKBIHCCFAG);
		return pJCEIEGFODM;
	}
}
