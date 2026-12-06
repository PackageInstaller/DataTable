using System;
using CommonFrameWork;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using WXB;

public class CIHGFAEIEGA : Singleton<CIHGFAEIEGA>
{
	private GameObject JBLHPLNIPJE;

	private Image CHKPMHCEEPP;

	private SymbolText IEOOPLPIGKL;

	private IDisposable BEBMPBPCIFA;

	private Action OAOGDPFIIHN;

	public GameObject LBBOPFLCDCC
	{
		get
		{
			if (null == JBLHPLNIPJE)
			{
				GameObject original = Singleton<JIHMNDGPNMF>.Instance.AIENFCKDMCG("SymbolTextBG_Mail.prefab");
				JBLHPLNIPJE = UnityEngine.Object.Instantiate(original);
				AJLKBBEGDIH();
			}
			return JBLHPLNIPJE;
		}
	}

	public Image MAEOAGANJCJ
	{
		get
		{
			if (null == CHKPMHCEEPP)
			{
				CHKPMHCEEPP = LBBOPFLCDCC.GetComponent<Image>();
			}
			return CHKPMHCEEPP;
		}
	}

	public Action HGOGABNMONM => OAOGDPFIIHN;

	public void GDEJLDJCEEE(Action DLJKPNMCPLJ)
	{
		OAOGDPFIIHN = DLJKPNMCPLJ;
	}

	public void CGNKKJKGCNG(SymbolText HKPNBHMCGCC, Rect ODKMBEEDKME)
	{
		if (null == HKPNBHMCGCC)
		{
			return;
		}
		IEOOPLPIGKL = HKPNBHMCGCC;
		Transform transform = HKPNBHMCGCC.transform;
		if (!(null == transform))
		{
			if (LBBOPFLCDCC.transform.parent != transform)
			{
				int siblingIndex = HKPNBHMCGCC.transform.GetSiblingIndex();
				LBBOPFLCDCC.transform.SetParent(transform);
				LBBOPFLCDCC.transform.SetSiblingIndex(siblingIndex);
			}
			RectTransform component = HKPNBHMCGCC.GetComponent<RectTransform>();
			NPMJGPFFMCM(component, ODKMBEEDKME);
			BEBMPBPCIFA?.Dispose();
			BEBMPBPCIFA = Observable.Empty<int>().TakeUntilDestroy(HKPNBHMCGCC.gameObject).Subscribe(AJLKBBEGDIH);
		}
	}

	private void NPMJGPFFMCM(RectTransform EHCDOFJGPGF, Rect ODKMBEEDKME)
	{
		if (!(default(Rect) == ODKMBEEDKME))
		{
			MAEOAGANJCJ.rectTransform.sizeDelta = ODKMBEEDKME.size;
			Vector2 anchoredPosition = new Vector2(ODKMBEEDKME.x, EHCDOFJGPGF.rect.height / 2f - ODKMBEEDKME.y);
			MAEOAGANJCJ.rectTransform.anchoredPosition = anchoredPosition;
			MAEOAGANJCJ.rectTransform.eulerAngles = Vector3.zero;
			MAEOAGANJCJ.rectTransform.localScale = Vector3.one;
		}
	}

	public void AJLKBBEGDIH(int NFAKFEOMEID = 0)
	{
		KOOODOBOGBA.CEPFGOGEGON cEPFGOGEGON = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.HyperTextRoot);
		if (cEPFGOGEGON != null)
		{
			LBBOPFLCDCC.transform.SetParent(cEPFGOGEGON.FCAFBHNFJAB.transform, worldPositionStays: false);
			MAEOAGANJCJ.rectTransform.anchoredPosition = new Vector2(-1000f, -1000f);
		}
	}
}
