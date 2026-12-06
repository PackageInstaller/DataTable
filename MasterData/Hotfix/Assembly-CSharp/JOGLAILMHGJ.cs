using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JOGLAILMHGJ : JMJINBFIBLD
{
	public PACDLCIAFCK PACDLCIAFCK;

	public bool IHPDCDILJMP;

	private CENFLCBEMEH MIBLFMDCFPJ;

	private BKJPKCHIDKA ALPCKEIJLBG;

	private BLLLPGMDOMP GIFHKIGKBGB;

	public LDKHAAHFBEH NCKJEFLCKJB;

	private void ILMLBPKHBME()
	{
		GameObject gameObject = null;
		RectTransform rectTransform = AJFFIPEEMKH.CNFFNONIHLH.JOKJKBCBJAG("transAttrList") as RectTransform;
		gameObject = ((rectTransform.transform.childCount <= 0) ? GDEMGHFDLJF(rectTransform.transform.GetComponent<ScrollListChild>()).gameObject : rectTransform.transform.GetChild(0).gameObject);
		gameObject.gameObject.SetActive(value: true);
		LFMAAIOMGML(gameObject.gameObject, PACDLCIAFCK.ELAINMHONIH, PACDLCIAFCK.GNEGDADBBGL);
		NJCFFAGIIIH();
	}

	[CompilerGenerated]
	private void HBMMIDJMJGI(int FBALCCPOKGO)
	{
		JFENADMJAHN.CIMHOIHFKAI?.Invoke(PACDLCIAFCK.IHCHOJFOAAJ, PACDLCIAFCK.OCPCPAPOHFG);
		MHLLFPIHDHF(PACDLCIAFCK.OCPCPAPOHFG);
	}

	private void GEIAACMAKFJ(uint INOOHKKLAAB, uint LCLEKFKEBPD)
	{
		if (GIFHKIGKBGB == null)
		{
			GIFHKIGKBGB = new BLLLPGMDOMP();
			RectTransform rectTransform = AJFFIPEEMKH.CNFFNONIHLH.JOKJKBCBJAG("transSkillList") as RectTransform;
			if (rectTransform.childCount == 0)
			{
				GIFHKIGKBGB.BIPHEMFGAFD(rectTransform);
			}
			else
			{
				GIFHKIGKBGB.BIPHEMFGAFD(rectTransform, rectTransform.GetChild(0));
			}
		}
		GIFHKIGKBGB.PKBKGFGNFBL((int)INOOHKKLAAB, LCLEKFKEBPD);
	}

	protected override void NHIBLOGKJME()
	{
		base.NHIBLOGKJME();
		AJFFIPEEMKH.CNFFNONIHLH.gameObject.SetActive(value: true);
	}

	public JOGLAILMHGJ(Transform NMMILDIJDLE)
		: base(NMMILDIJDLE)
	{
	}

	protected override void LPGHBBNLIFA()
	{
		NEOFFOAPECC();
		JANEGDDIMPC();
	}

	protected override void JANEGDDIMPC()
	{
		base.JANEGDDIMPC();
		BMDKKLKAFCI("mTran_Equip", IHPDCDILJMP);
		BMDKKLKAFCI("mBtn_Dis", NCKJEFLCKJB == LDKHAAHFBEH.EquipUninstall);
	}

	private void NEOFFOAPECC()
	{
		MIBLFMDCFPJ = LKPKEOCIFAI.BHEBNFEPJCF.GetDataById(PACDLCIAFCK.INOOHKKLAAB);
		ALPCKEIJLBG = LKPKEOCIFAI.MHDHLOHPKGO.GetDataById(PACDLCIAFCK.CCHKHABFNNM);
		JNMCHPJEOPN jPDDHGOBJKP = PACDLCIAFCK.JPDDHGOBJKP;
		(AJFFIPEEMKH.CNFFNONIHLH.JOKJKBCBJAG("txtLevel") as Text).text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), PACDLCIAFCK.JJDBINEHHEK) + "/" + PACDLCIAFCK.LOCPFFJHBNF;
		AJFFIPEEMKH.DCLHIBHKHKB.text = PACDLCIAFCK.LOFOELMBDBM;
		AJFFIPEEMKH.POLLHGLNHMB.text = jPDDHGOBJKP.LOFOELMBDBM.EFBNCCHMFCE;
		AJFFIPEEMKH.OGPNECGCLGP.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)PACDLCIAFCK.LLHOLOLDGHL);
		MHLLFPIHDHF(PACDLCIAFCK.OCPCPAPOHFG);
		ILMLBPKHBME();
	}

	private void NJCFFAGIIIH()
	{
		ScrollListChild scrollListChild = AJFFIPEEMKH.CNFFNONIHLH.JOKJKBCBJAG("mScrollListChild_Content") as ScrollListChild;
		_ = scrollListChild.childItem;
		for (int i = 1; i < scrollListChild.transform.childCount; i++)
		{
			scrollListChild.transform.GetChild(i).gameObject.SetActive(value: false);
		}
		GEIAACMAKFJ(PACDLCIAFCK.INOOHKKLAAB, PACDLCIAFCK.LCLEKFKEBPD);
	}

	protected override void PFOEHPGCBIO(bool JNFINIOCLBP)
	{
		if (((Toggle)AJFFIPEEMKH.IOMJAINHOIA.JOKJKBCBJAG("mToggle_ComLockItemV2")).isOn != PACDLCIAFCK.OCPCPAPOHFG)
		{
			Singleton<IDIKFEAIMIJ>.Instance.PIEHBJDEJFE(PACDLCIAFCK.IHCHOJFOAAJ, (int FBALCCPOKGO) =>
			{
				JFENADMJAHN.CIMHOIHFKAI?.Invoke(PACDLCIAFCK.IHCHOJFOAAJ, PACDLCIAFCK.OCPCPAPOHFG);
				MHLLFPIHDHF(PACDLCIAFCK.OCPCPAPOHFG);
			});
		}
	}

	protected override void FCNJOPJOIBN()
	{
		base.FCNJOPJOIBN();
		AJFFIPEEMKH.JCFPCFEECPN.transform.parent.gameObject.SetActive(value: true);
		AJFFIPEEMKH.JCFPCFEECPN.gameObject.SetActive(value: true);
	}

	private void FOMMFPLEMKA(Transform DCAJJALHFBJ, List<uint> OMIMAPFNPAL)
	{
		RectTransform rectTransform = DCAJJALHFBJ.GetComponent<LuaBindingNew>().JOKJKBCBJAG("mTrans_Quality") as RectTransform;
		List<Transform> list = new List<Transform>();
		for (int i = 0; i < rectTransform.childCount; i++)
		{
			Transform child = rectTransform.GetChild(i);
			list.Add(child);
			child.Find("Trans_On").gameObject.SetActive(value: false);
			child.Find("Trans_Off").gameObject.SetActive(value: true);
		}
		for (int j = 0; j < list.Count; j++)
		{
			Transform transform = list.get_Item(j);
			if (j < OMIMAPFNPAL.Count)
			{
				transform.Find("Trans_On").gameObject.SetActive(value: true);
				transform.Find("Trans_Off").gameObject.SetActive(value: false);
				uint lLHOLOLDGHL = OMIMAPFNPAL.get_Item(j);
				transform.Find("Trans_On").GetComponent<Image>().color = HOMJKCMHFCE.BNKHNBLJLLJ((int)lLHOLOLDGHL);
			}
		}
	}

	public override void ENGADFKMDHK()
	{
		base.ENGADFKMDHK();
		if (null != AJFFIPEEMKH.CNFFNONIHLH)
		{
			AJFFIPEEMKH.CNFFNONIHLH.gameObject.SetActive(value: false);
		}
		if (null != AJFFIPEEMKH.CHGDHFKLIFB && null != AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mTran_Equip").gameObject)
		{
			BMDKKLKAFCI("mTran_Equip", DOPNDNCHIAB: false);
		}
		if (null != AJFFIPEEMKH.KIOBOOIKMCE)
		{
			(AJFFIPEEMKH.KIOBOOIKMCE.GetComponent<LuaBindingNew>().JOKJKBCBJAG("mTrans_GrpContentBg") as RectTransform).gameObject.SetActive(value: true);
		}
	}

	private void JFKHCJIGLHD(Transform DCAJJALHFBJ, DOJMNCEFIOO LBGDIDCGFJF, int IMBDBDFDNLH)
	{
		LuaBindingNew component = DCAJJALHFBJ.GetComponent<LuaBindingNew>();
		Text text = component.JOKJKBCBJAG("mText_PartSubPropName") as Text;
		Text obj = component.JOKJKBCBJAG("mText_PartSubPropNum") as Text;
		string text2 = "+";
		text.text = LBGDIDCGFJF.JNBNDPLPCHO.EFBNCCHMFCE;
		float num = IMBDBDFDNLH;
		if (LBGDIDCGFJF.PEHPKKFOKGN == 2)
		{
			num = (float)IMBDBDFDNLH / 10f;
			num = Mathf.Floor(num * 10f + 0.5f) / 10f;
			text2 += $"{num}%";
		}
		else
		{
			text2 += $"{num}";
		}
		obj.text = text2;
	}
}
