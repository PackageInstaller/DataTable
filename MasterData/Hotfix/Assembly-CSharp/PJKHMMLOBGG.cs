using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PJKHMMLOBGG
{
	private int LBOHEPAFEBM;

	private bool HJKKMHAPLAN;

	private FKIAFGDFLOC OFKAECKPDPN;

	private Transform JKGCGJEILDL;

	private List<Transform> DPIHLKPJEIH = new List<Transform>();

	private Text KPPJMBJHOID;

	private Text GMKLFPODBOC;

	private GFButton AFNJNIPIEIM;

	private ScrollListChild JJOBINFGDPI;

	private RectTransform OHNGNGEKBBJ;

	private Text HNEGOMCMIME;

	private Image EMAHJNDKHEK;

	private Transform BDPENFDOCPE;

	[CompilerGenerated]
	private void GCJPPBAHDAJ(int BPHHALPPCME)
	{
		FKIAFGDFLOC obj = Singleton<JIMGANIOJPP>.Instance.FHHFMHNMCJK.CJKLBOBIHGA[LBOHEPAFEBM];
		obj.OBNEMJPKHIE = Vector3.zero;
		obj.JGOGDMMLGCJ = false;
		obj.OKENPECFDMO = false;
		Singleton<FBMILMFLJFI>.Instance.PIOAAPKHDMI(LBOHEPAFEBM + 1);
	}

	public void JAMHLAANKKO()
	{
		FKIAFGDFLOC fKIAFGDFLOC = Singleton<JIMGANIOJPP>.Instance.FHHFMHNMCJK.CJKLBOBIHGA[LBOHEPAFEBM];
		if (fKIAFGDFLOC.CFEHFMMPMBK)
		{
			fKIAFGDFLOC.CFEHFMMPMBK = false;
			OHNGNGEKBBJ.gameObject.GetComponent<Animation>().Play();
		}
	}

	public void MHEEICBDOEE()
	{
		DPIHLKPJEIH.Clear();
		UnityEngine.Object.Destroy(JKGCGJEILDL.gameObject);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		BDPENFDOCPE = IIHMKDNGOAA;
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KPPJMBJHOID = component.GMBACJEEACH<Text>("mText_Title");
		GMKLFPODBOC = component.GMBACJEEACH<Text>("mText_Duration");
		AFNJNIPIEIM = component.GMBACJEEACH<GFButton>("mBtn_GravityJumpEnterItem");
		JJOBINFGDPI = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpProp");
		OHNGNGEKBBJ = component.GMBACJEEACH<RectTransform>("mTrans_Locked");
		HNEGOMCMIME = component.GMBACJEEACH<Text>("mText_CollectNum");
		EMAHJNDKHEK = component.GMBACJEEACH<Image>("mImg_Level");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		BDPENFDOCPE.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void EKDNEJBNODL()
	{
		FKIAFGDFLOC obj = Singleton<JIMGANIOJPP>.Instance.FHHFMHNMCJK.CJKLBOBIHGA[LBOHEPAFEBM];
		int count = obj.JPPDNPPODDH.Count;
		int oDCLEJNOGJF = obj.ODCLEJNOGJF;
		if (oDCLEJNOGJF <= 4)
		{
			HNEGOMCMIME.gameObject.SetActive(value: false);
			if (DPIHLKPJEIH.Count == 0)
			{
				for (int i = 0; i < oDCLEJNOGJF; i++)
				{
					Transform transform = JJOBINFGDPI.GHHMGPGKEBD();
					if (i < count)
					{
						transform.GetChild(2).gameObject.SetActive(value: true);
					}
					DPIHLKPJEIH.Add(transform);
				}
				return;
			}
			for (int j = 0; j < oDCLEJNOGJF; j++)
			{
				Transform transform2 = DPIHLKPJEIH.get_Item(j);
				if (j < count)
				{
					transform2.GetChild(2).gameObject.SetActive(value: true);
				}
				else
				{
					transform2.GetChild(2).gameObject.SetActive(value: false);
				}
			}
		}
		else
		{
			Transform transform3 = JJOBINFGDPI.GHHMGPGKEBD();
			transform3.GetChild(2).gameObject.SetActive(value: true);
			DPIHLKPJEIH.Add(transform3);
			HNEGOMCMIME.gameObject.SetActive(value: true);
			HNEGOMCMIME.text = count + "/" + oDCLEJNOGJF;
		}
	}

	public PJKHMMLOBGG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		JKGCGJEILDL = IIHMKDNGOAA;
	}

	private void IOEPIPMEMOF(GameObject PJIBLJBPEAO)
	{
		if (OFKAECKPDPN.OOCIJJKLLCI)
		{
			Singleton<DKLFMKBIOFE>.Instance.NMMFDNLAALK(Singleton<DKLFMKBIOFE>.Instance.IGBHLKKABBM().IHCHOJFOAAJ, (int BPHHALPPCME) =>
			{
				FKIAFGDFLOC obj = Singleton<JIMGANIOJPP>.Instance.FHHFMHNMCJK.CJKLBOBIHGA[LBOHEPAFEBM];
				obj.OBNEMJPKHIE = Vector3.zero;
				obj.JGOGDMMLGCJ = false;
				obj.OKENPECFDMO = false;
				Singleton<FBMILMFLJFI>.Instance.PIOAAPKHDMI(LBOHEPAFEBM + 1);
			});
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(3210033), OFKAECKPDPN.KNDDDNKCGNJ));
		}
	}

	public void LPGHBBNLIFA(int INBEPFFJIJG)
	{
		LBOHEPAFEBM = INBEPFFJIJG;
		OFKAECKPDPN = Singleton<JIMGANIOJPP>.Instance.FHHFMHNMCJK.CJKLBOBIHGA[INBEPFFJIJG];
		KPPJMBJHOID.text = OFKAECKPDPN.LEPCOFHGCIJ;
		Sprite sprite = null;
		if ((sprite = APCFNMEIDEM.HEGIACFHLNI(OFKAECKPDPN.MLDMCCADKOP)) != null)
		{
			EMAHJNDKHEK.sprite = sprite;
		}
		if (OFKAECKPDPN.FDHLMGEDCPL > 0f && OFKAECKPDPN.FDHLMGEDCPL < 99999f)
		{
			int num = Mathf.FloorToInt(OFKAECKPDPN.FDHLMGEDCPL);
			int cHBGFJICCJB = Mathf.FloorToInt((OFKAECKPDPN.FDHLMGEDCPL - (float)num) * 100f);
			GMKLFPODBOC.text = NFFHEBFHABD(num, cHBGFJICCJB);
		}
		else
		{
			GMKLFPODBOC.text = "00:00.00";
		}
		if (!OFKAECKPDPN.OOCIJJKLLCI)
		{
			OHNGNGEKBBJ.gameObject.SetActive(value: true);
			if (DPIHLKPJEIH.Count == 0)
			{
				Transform transform = JJOBINFGDPI.GHHMGPGKEBD();
				transform.GetChild(2).gameObject.SetActive(value: true);
				DPIHLKPJEIH.Add(transform);
			}
			HNEGOMCMIME.gameObject.SetActive(value: true);
			int num2 = Singleton<JIMGANIOJPP>.Instance.BPHMBIMBHDK();
			HNEGOMCMIME.text = num2 + "/" + OFKAECKPDPN.KNDDDNKCGNJ;
			GMKLFPODBOC.transform.parent.gameObject.SetActive(value: false);
		}
		else
		{
			GMKLFPODBOC.transform.parent.gameObject.SetActive(value: true);
			if (OFKAECKPDPN.CFEHFMMPMBK)
			{
				OHNGNGEKBBJ.gameObject.SetActive(value: true);
			}
			else
			{
				OHNGNGEKBBJ.gameObject.SetActive(value: false);
			}
			EKDNEJBNODL();
		}
		MHCKECCEIAH.DCCGIKDBLPO(AFNJNIPIEIM).onClick = IOEPIPMEMOF;
	}

	private string NFFHEBFHABD(int MKLGCENPBKL, int CHBGFJICCJB)
	{
		TimeSpan timeSpan = new TimeSpan(0, 0, MKLGCENPBKL);
		string text = "";
		if (timeSpan.Minutes > 0 || timeSpan.Hours > 0)
		{
			text = ((timeSpan.Hours * 60 + timeSpan.Minutes <= 99) ? ($"{Math.Min(99, timeSpan.Hours * 60 + timeSpan.Minutes):00}" + ":" + $"{timeSpan.Seconds:00}") : ($"{Math.Min(99, timeSpan.Hours * 60 + timeSpan.Minutes):00}" + ":" + $"{59:00}"));
		}
		if (timeSpan.Hours == 0 && timeSpan.Minutes == 0)
		{
			text = "00:" + $"{timeSpan.Seconds:00}";
		}
		if (timeSpan.Hours * 60 + timeSpan.Minutes > 99)
		{
			CHBGFJICCJB = 99;
		}
		return text + "." + $"{CHBGFJICCJB:00}";
	}
}
