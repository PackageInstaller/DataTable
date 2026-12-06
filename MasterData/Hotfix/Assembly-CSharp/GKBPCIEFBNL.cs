using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class GKBPCIEFBNL : JMJINBFIBLD
{
	public CCLIEPEBJPB GOOJKACKHMK;

	public bool DDDHGJFIEAF;

	private EJNIMGOPKGL OMBHOKNNIDP;

	protected override void LPGHBBNLIFA()
	{
		base.LPGHBBNLIFA();
		PFLFKMFFHJP();
		JANEGDDIMPC();
	}

	public GKBPCIEFBNL(Transform NMMILDIJDLE)
		: base(NMMILDIJDLE)
	{
	}

	private void EMMBAEOHFCG()
	{
		RectTransform rectTransform = AJFFIPEEMKH.EGBGKPPLNCH.JOKJKBCBJAG("mTrans_WeaponPartsEquipe") as RectTransform;
		for (int i = 0; i < rectTransform.transform.childCount; i++)
		{
			rectTransform.transform.GetChild(i).gameObject.SetActive(value: false);
		}
		for (int j = 0; j < OMBHOKNNIDP.CMNJFIHAGBM.Count; j++)
		{
			Transform child = (AJFFIPEEMKH.EGBGKPPLNCH.JOKJKBCBJAG("mTrans_WeaponPartsEquipe") as RectTransform).transform.GetChild(j);
			child.gameObject.SetActive(value: true);
			PACDLCIAFCK pACDLCIAFCK = GOOJKACKHMK.JLMDPNLJOCM(j);
			Image component = child.Find("Img_QualityColor").GetComponent<Image>();
			component.color = ((pACDLCIAFCK != null) ? HOMJKCMHFCE.BNKHNBLJLLJ((int)pACDLCIAFCK.LLHOLOLDGHL) : BJELBPNBMGF.JPDCCPKBBJJ("7A7C7F"));
			component.gameObject.SetActive(value: true);
		}
	}

	protected override void NHIBLOGKJME()
	{
		base.NHIBLOGKJME();
		AJFFIPEEMKH.EGBGKPPLNCH.gameObject.SetActive(value: true);
	}

	private void CIDLBFBHLJA()
	{
		RectTransform rectTransform = AJFFIPEEMKH.EGBGKPPLNCH.JOKJKBCBJAG("transUse") as RectTransform;
		Text text = AJFFIPEEMKH.EGBGKPPLNCH.JOKJKBCBJAG("txtGun") as Text;
		if (OMBHOKNNIDP.HFEHAIICHFN != 0)
		{
			CLHFHGJABNF dataById = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(OMBHOKNNIDP.HFEHAIICHFN);
			text.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(40039), dataById.LOFOELMBDBM.EFBNCCHMFCE);
			rectTransform.gameObject.SetActive(value: true);
		}
		else
		{
			rectTransform.gameObject.SetActive(value: false);
		}
	}

	protected override void JANEGDDIMPC()
	{
		base.JANEGDDIMPC();
		BMDKKLKAFCI("mTran_Equip", DDDHGJFIEAF);
	}

	protected override void PFOEHPGCBIO(bool JNFINIOCLBP)
	{
		Singleton<KOBBPNOHLFJ>.Instance.NAGGGFLLAGE(GOOJKACKHMK.IHCHOJFOAAJ, (int FBALCCPOKGO) =>
		{
			JFENADMJAHN.CIMHOIHFKAI?.Invoke(GOOJKACKHMK.IHCHOJFOAAJ, GOOJKACKHMK.OCPCPAPOHFG);
			MHLLFPIHDHF(GOOJKACKHMK.OCPCPAPOHFG);
		});
	}

	protected override void FCNJOPJOIBN()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > checked((int)((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/]))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void OOPDMIHAANC()
	{
		ScrollListChild scrollListChild = AJFFIPEEMKH.EGBGKPPLNCH.JOKJKBCBJAG("transStarList") as ScrollListChild;
		Transform childItem = scrollListChild.childItem;
		for (int i = 0; i < GOOJKACKHMK.IJFOLBMLCGD; i++)
		{
			GameObject gameObject = ((i < scrollListChild.transform.childCount) ? scrollListChild.transform.GetChild(i).gameObject : UnityEngine.Object.Instantiate(childItem.gameObject, scrollListChild.transform));
			Transform transform = gameObject.transform.Find("Trans_Off");
			Transform transform2 = gameObject.transform.Find("Trans_On");
			transform.gameObject.SetActive(value: true);
			transform2.gameObject.SetActive(value: false);
			if (i < GOOJKACKHMK.ABNCCEFKMDP)
			{
				transform2.gameObject.SetActive(value: true);
			}
		}
	}

	public override void ENGADFKMDHK()
	{
		base.ENGADFKMDHK();
		if (null != AJFFIPEEMKH.EGBGKPPLNCH)
		{
			AJFFIPEEMKH.EGBGKPPLNCH.gameObject.SetActive(value: false);
		}
		if (null != AJFFIPEEMKH.CHGDHFKLIFB && null != AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mTran_Equip").gameObject)
		{
			BMDKKLKAFCI("mTran_Equip", DOPNDNCHIAB: false);
		}
	}

	private void PFLFKMFFHJP()
	{
		OMBHOKNNIDP = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(GOOJKACKHMK.CMJCEJMNODO);
		EPNHOJCKGEP dataById = LKPKEOCIFAI.DDJCIOEBNLP.GetDataById(OMBHOKNNIDP.PAPJDGEPNMB);
		(AJFFIPEEMKH.EGBGKPPLNCH.JOKJKBCBJAG("txtLevel") as Text).text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), GOOJKACKHMK.CBLHHMLLKCE);
		AJFFIPEEMKH.DCLHIBHKHKB.text = OMBHOKNNIDP.LOFOELMBDBM.EFBNCCHMFCE;
		AJFFIPEEMKH.POLLHGLNHMB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		AJFFIPEEMKH.OGPNECGCLGP.color = HOMJKCMHFCE.BNKHNBLJLLJ(OMBHOKNNIDP.LLHOLOLDGHL);
		MHLLFPIHDHF(GOOJKACKHMK.OCPCPAPOHFG);
		OOPDMIHAANC();
		FKCAIBGDLBP();
		CIDLBFBHLJA();
		JIIMFJGCIKC();
		EMMBAEOHFCG();
	}

	private void FKCAIBGDLBP()
	{
		KeyValuePair<DOJMNCEFIOO, int> keyValuePair = default;
		List<KeyValuePair<DOJMNCEFIOO, int>> list = new List<KeyValuePair<DOJMNCEFIOO, int>>();
		List<DOJMNCEFIOO> list2 = HOMJKCMHFCE.PJINIDGHPHA();
		for (int i = 0; i < list2.Count; i++)
		{
			DOJMNCEFIOO dOJMNCEFIOO = list2.get_Item(i);
			if (dOJMNCEFIOO.PAPJDGEPNMB == 1)
			{
				int num = GOOJKACKHMK.DCAFDCDJAIG(dOJMNCEFIOO.MGAHHAMNLIM, (int)GOOJKACKHMK.CBLHHMLLKCE, (int)GOOJKACKHMK.ABNCCEFKMDP);
				if (num > 0)
				{
					keyValuePair = new KeyValuePair<DOJMNCEFIOO, int>(dOJMNCEFIOO, num);
					list.Add(keyValuePair);
				}
			}
		}
		list.Sort((KeyValuePair<DOJMNCEFIOO, int> aPair, KeyValuePair<DOJMNCEFIOO, int> bPair) => (aPair.Key.CJNEODFGAGP >= bPair.Key.CJNEODFGAGP) ? 1 : (-1));
		JDANNMKDDME();
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			GameObject gameObject = null;
			RectTransform rectTransform = AJFFIPEEMKH.EGBGKPPLNCH.JOKJKBCBJAG("transAttrList") as RectTransform;
			gameObject = ((num2 >= rectTransform.transform.childCount) ? GDEMGHFDLJF(rectTransform.transform.GetComponent<ScrollListChild>()).gameObject : rectTransform.transform.GetChild(num2).gameObject);
			gameObject.gameObject.SetActive(value: true);
			LFMAAIOMGML(gameObject.gameObject, list.get_Item(num2).Key, list.get_Item(num2).Value, num2 % 2 == 1);
			EOMBPJBPMFH(gameObject.gameObject, (list.get_Item(num2).Key.ONPPIBBFNDF == 2) ? BJELBPNBMGF.JPDCCPKBBJJ("F26C1C") : BJELBPNBMGF.JPDCCPKBBJJ("333333"));
		}
	}

	[CompilerGenerated]
	private void DGFAHPOPJHI(int FBALCCPOKGO)
	{
		JFENADMJAHN.CIMHOIHFKAI?.Invoke(GOOJKACKHMK.IHCHOJFOAAJ, GOOJKACKHMK.OCPCPAPOHFG);
		MHLLFPIHDHF(GOOJKACKHMK.OCPCPAPOHFG);
	}

	private void JIIMFJGCIKC()
	{
		RectTransform rectTransform = AJFFIPEEMKH.EGBGKPPLNCH.JOKJKBCBJAG("mTrans_WeaponSkill") as RectTransform;
		if (GOOJKACKHMK.AMOOGBFOCCJ == null)
		{
			rectTransform.gameObject.SetActive(value: false);
			return;
		}
		rectTransform.gameObject.SetActive(value: true);
		Image image = AJFFIPEEMKH.EGBGKPPLNCH.JOKJKBCBJAG("mImg_WeaponSkillIcon") as Image;
		Text text = AJFFIPEEMKH.EGBGKPPLNCH.JOKJKBCBJAG("mText_WeaponSkillName") as Text;
		Text obj = AJFFIPEEMKH.EGBGKPPLNCH.JOKJKBCBJAG("mText_WeaponSkillLv") as Text;
		TextFit obj2 = AJFFIPEEMKH.EGBGKPPLNCH.JOKJKBCBJAG("mTextFit_WeaponSkillDescribe") as TextFit;
		image.sprite = APCFNMEIDEM.IDCLFCHCJHK("Icon/Skill", GOOJKACKHMK.AMOOGBFOCCJ.HJANMMINPGN);
		text.text = GOOJKACKHMK.AMOOGBFOCCJ.LOFOELMBDBM.EFBNCCHMFCE;
		obj2.text = GOOJKACKHMK.AMOOGBFOCCJ.JNKJGPLPKNN.EFBNCCHMFCE;
		obj.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), GOOJKACKHMK.AMOOGBFOCCJ.JJDBINEHHEK);
	}
}
