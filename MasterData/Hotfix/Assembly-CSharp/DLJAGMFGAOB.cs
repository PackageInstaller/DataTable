using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

internal sealed class DLJAGMFGAOB : IDisposable
{
	private readonly Button GKALHOKINIG;

	private readonly Animator IOLNINABNNA;

	private readonly Text BLHKFOPIGOA;

	private readonly Image NAMNFKHFALK;

	private readonly CanvasGroup IKDCKHKFJJH;

	private readonly CanvasGroup EBJMGBNOIJE;

	private readonly Transform OFLOFBJCOBK;

	private readonly RectTransform ONLGMNMPAPF;

	private readonly List<RectTransform> PKNJDBHANHA = new List<RectTransform>();

	private readonly List<Image> EFAMEJEJLMG = new List<Image>();

	private readonly List<Text> OKJDIPKFAOJ = new List<Text>();

	private readonly Action<GAOOFLGBMEG> DKKEBJIJCBM;

	private GAOOFLGBMEG JDAAOINBPKK;

	public AHLHMLDPFNL KNPNPCECFFF => JDAAOINBPKK?.KNPNPCECFFF ?? default(AHLHMLDPFNL);

	public void Dispose()
	{
		GKALHOKINIG.onClick.RemoveListener(LFOBCGNGCPB);
		IKDCKHKFJJH.gameObject.SetActive(value: false);
		AIKLLLOGGOI.KPIOLAAEAEJ(IKDCKHKFJJH.gameObject);
		EBJMGBNOIJE.gameObject.SetActive(value: true);
		for (int i = 1; i < PKNJDBHANHA.Count; i++)
		{
			AIKLLLOGGOI.KPIOLAAEAEJ(PKNJDBHANHA.get_Item(i).gameObject);
		}
	}

	public DLJAGMFGAOB(Transform IIHMKDNGOAA, Action<GAOOFLGBMEG> IGPMOLLBNLE)
	{
		GKALHOKINIG = AIKLLLOGGOI.JHALEJIMINO<Button>(IIHMKDNGOAA, "");
		IOLNINABNNA = AIKLLLOGGOI.JHALEJIMINO<Animator>(IIHMKDNGOAA, "");
		BLHKFOPIGOA = AIKLLLOGGOI.JHALEJIMINO<Text>(IIHMKDNGOAA, "Root/Text_Name");
		NAMNFKHFALK = AIKLLLOGGOI.JHALEJIMINO<Image>(IIHMKDNGOAA, "Root/GrpMapIcon/Img_MapIcon");
		EBJMGBNOIJE = AIKLLLOGGOI.JHALEJIMINO<CanvasGroup>(IIHMKDNGOAA, "Root/ImgSel");
		IKDCKHKFJJH = UnityEngine.Object.Instantiate(EBJMGBNOIJE, EBJMGBNOIJE.transform.parent);
		IKDCKHKFJJH.name = "OutsideSelection";
		IKDCKHKFJJH.transform.SetSiblingIndex(EBJMGBNOIJE.transform.GetSiblingIndex() + 1);
		EBJMGBNOIJE.gameObject.SetActive(value: false);
		OFLOFBJCOBK = AIKLLLOGGOI.JHALEJIMINO<RectTransform>(IIHMKDNGOAA, "Root/Trans_New");
		ONLGMNMPAPF = AIKLLLOGGOI.JHALEJIMINO<RectTransform>(IIHMKDNGOAA, "Root/Trans_Num");
		DAGFDNHNEAF(ONLGMNMPAPF);
		DKKEBJIJCBM = IGPMOLLBNLE;
		GKALHOKINIG.onClick.AddListener(LFOBCGNGCPB);
	}

	private void DAGFDNHNEAF(RectTransform IIHMKDNGOAA)
	{
		PKNJDBHANHA.Add(IIHMKDNGOAA);
		EFAMEJEJLMG.Add(AIKLLLOGGOI.JHALEJIMINO<Image>(IIHMKDNGOAA, "GrpIcon/Img_Icon"));
		OKJDIPKFAOJ.Add(AIKLLLOGGOI.JHALEJIMINO<Text>(IIHMKDNGOAA, "Text_Num"));
	}

	private void LFOBCGNGCPB()
	{
		DKKEBJIJCBM(JDAAOINBPKK);
	}

	public void OOBMAFNFHCM(GAOOFLGBMEG GMIPMGAEFIL, bool AEGBDPPNNHC, bool OAONPMIMEJA, Sprite GLOLBBINHGM)
	{
		JDAAOINBPKK = GMIPMGAEFIL;
		BLHKFOPIGOA.text = GMIPMGAEFIL.MOLMKCBPIAH;
		NAMNFKHFALK.sprite = GLOLBBINHGM;
		NAMNFKHFALK.enabled = GLOLBBINHGM != null;
		GKALHOKINIG.interactable = (!GMIPMGAEFIL.PCPFALMGEFF || !AEGBDPPNNHC) | OAONPMIMEJA;
		IOLNINABNNA.SetBool("Lock", !GMIPMGAEFIL.PCPFALMGEFF);
		IKDCKHKFJJH.alpha = (AEGBDPPNNHC ? 1 : 0);
		IKDCKHKFJJH.blocksRaycasts = false;
		OFLOFBJCOBK.gameObject.SetActive(OAONPMIMEJA);
		for (int i = 0; i < GMIPMGAEFIL.IBBMHJNHDDI.Count; i++)
		{
			if (i >= PKNJDBHANHA.Count)
			{
				RectTransform rectTransform = UnityEngine.Object.Instantiate(ONLGMNMPAPF, ONLGMNMPAPF.parent);
				rectTransform.name = "OutsideCost_" + i;
				rectTransform.anchoredPosition = ONLGMNMPAPF.anchoredPosition + Vector2.left * (120 * i);
				DAGFDNHNEAF(rectTransform);
			}
			JGIJGAGPOJD jGIJGAGPOJD = GMIPMGAEFIL.IBBMHJNHDDI.get_Item(i);
			PKNJDBHANHA.get_Item(i).gameObject.SetActive(value: true);
			EFAMEJEJLMG.get_Item(i).sprite = APCFNMEIDEM.NKNPPPJIJLH(jGIJGAGPOJD.HFECNFHCGGM);
			OKJDIPKFAOJ.get_Item(i).text = ((jGIJGAGPOJD.BMAEFCPJNLL < jGIJGAGPOJD.LNDEJGCIDDN) ? $"<color=#FA5C40>{jGIJGAGPOJD.BMAEFCPJNLL}</color>/{jGIJGAGPOJD.LNDEJGCIDDN}" : $"{jGIJGAGPOJD.BMAEFCPJNLL}/{jGIJGAGPOJD.LNDEJGCIDDN}");
		}
		for (int j = GMIPMGAEFIL.IBBMHJNHDDI.Count; j < PKNJDBHANHA.Count; j++)
		{
			PKNJDBHANHA.get_Item(j).gameObject.SetActive(value: false);
		}
	}
}
