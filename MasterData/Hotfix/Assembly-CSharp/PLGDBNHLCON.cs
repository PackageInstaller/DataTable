using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class PLGDBNHLCON : JMJINBFIBLD
{
	[CompilerGenerated]
	private sealed class EFIJEDKJKOL
	{
		public HEMOFEBKPBA luaFunction;

		public EFIJEDKJKOL()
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

		internal void DBKKMCJONBL()
		{
			luaFunction.NBEIDALGGAH();
		}
	}

	public OIJFLKHENML HLBEMDFFEFE;

	public bool GNGGALCHNDI;

	public int NPDJFIGJMEE;

	public LDKHAAHFBEH KLABFOBOAAF;

	public GBCMAJFDKEH.DOMPOBKPHAB IIMFGFGJBCE;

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

	public PLGDBNHLCON(Transform DGDEAALIDFK)
		: base(DGDEAALIDFK)
	{
	}

	protected override void JANEGDDIMPC()
	{
		base.JANEGDDIMPC();
		BMDKKLKAFCI("mBtn_Exist", IIMFGFGJBCE.CLBPKIMNDPB && (KLABFOBOAAF == LDKHAAHFBEH.RepoEquip || KLABFOBOAAF == LDKHAAHFBEH.RepoItem));
		BMDKKLKAFCI("mBtn_Take", IIMFGFGJBCE.HCNMIFACBGL && (KLABFOBOAAF == LDKHAAHFBEH.RepoEquip || KLABFOBOAAF == LDKHAAHFBEH.RepoItem));
		BMDKKLKAFCI("mBtn_Equiped", KLABFOBOAAF == LDKHAAHFBEH.EquipEquipment && !IIMFGFGJBCE.NBLNDODHLNF);
		BMDKKLKAFCI("mBtn_Replace", KLABFOBOAAF == LDKHAAHFBEH.EquipReplacement);
		BMDKKLKAFCI("mBtn_Uninstall", KLABFOBOAAF == LDKHAAHFBEH.EquipUninstall);
		BMDKKLKAFCI("mTran_Equip", IIMFGFGJBCE.NBLNDODHLNF && KLABFOBOAAF == LDKHAAHFBEH.EquipEquipment);
	}

	protected override void LPGHBBNLIFA()
	{
		base.LPGHBBNLIFA();
		AOPCPKEKGIM();
		JANEGDDIMPC();
	}

	private void GKGEMKBODKM()
	{
		RectTransform rectTransform = AJFFIPEEMKH.GMJMHMBBCIG.JOKJKBCBJAG("mTrans_DZEquipSkill") as RectTransform;
		if (IIMFGFGJBCE.ANDAHPMGBCP == 0)
		{
			if (null != rectTransform)
			{
				rectTransform.gameObject.SetActive(value: false);
			}
		}
		else
		{
			JDFPPHDJHCE dataById = LKPKEOCIFAI.JPLPONMDCAC.GetDataById(IIMFGFGJBCE.ANDAHPMGBCP);
			rectTransform.gameObject.SetActive(value: true);
			(AJFFIPEEMKH.GMJMHMBBCIG.JOKJKBCBJAG("mText_DZEquipSuitName") as Text).text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
			(AJFFIPEEMKH.GMJMHMBBCIG.JOKJKBCBJAG("mText_DZSuitDescribe") as Text).text = JPKBLHJDOAI.MEKONCAOKFG(dataById.JNKJGPLPKNN);
		}
	}

	public override void PMBOCADMLKI(HEMOFEBKPBA AOEAIOEHIAF)
	{
		EFIJEDKJKOL CS_0024_003C_003E8__locals4 = new EFIJEDKJKOL();
		CS_0024_003C_003E8__locals4.luaFunction = AOEAIOEHIAF;
		base.PMBOCADMLKI(CS_0024_003C_003E8__locals4.luaFunction);
		if (CS_0024_003C_003E8__locals4.luaFunction != null)
		{
			AJFFIPEEMKH.GMJMHMBBCIG.JOKJKBCBJAG("mBtn_Access").gameObject.SetActive(value: true);
			AJFFIPEEMKH.GMJMHMBBCIG.JOKJKBCBJAG("mBtn_Access").transform.GetComponent<Button>().onClick.RemoveAllListeners();
			AJFFIPEEMKH.GMJMHMBBCIG.JOKJKBCBJAG("mBtn_Access").transform.GetComponent<Button>().onClick.AddListener(() =>
			{
				CS_0024_003C_003E8__locals4.luaFunction.NBEIDALGGAH();
			});
		}
	}

	private void HHGMPLDHINH()
	{
		GBHMOAJHAGD();
		GKGEMKBODKM();
	}

	private void GBHMOAJHAGD()
	{
		GBCMAJFDKEH.DOMPOBKPHAB iIMFGFGJBCE = IIMFGFGJBCE;
		List<KLKAEDIJJHO.ODKOAFFGHMC.OFIHFDJMFGE> list = new List<KLKAEDIJJHO.ODKOAFFGHMC.OFIHFDJMFGE>();
		(AJFFIPEEMKH.GMJMHMBBCIG.JOKJKBCBJAG("mText_EquipLightNum") as Text).text = iIMFGFGJBCE.GGONHDOHDDG.ToString();
		if (iIMFGFGJBCE.LAFACBHMNLE != null)
		{
			list.Add(iIMFGFGJBCE.LAFACBHMNLE);
		}
		if (iIMFGFGJBCE.EOKPMGMDBOD != null)
		{
			for (int i = 0; i < iIMFGFGJBCE.EOKPMGMDBOD.Count; i++)
			{
				list.Add(iIMFGFGJBCE.EOKPMGMDBOD.get_Item(i));
			}
		}
		if (list.Count > 0)
		{
			GameObject gameObject = null;
			ScrollListChild scrollListChild = AJFFIPEEMKH.GMJMHMBBCIG.JOKJKBCBJAG("mTrans_AttributeList") as ScrollListChild;
			for (int j = 0; j < scrollListChild.transform.childCount; j++)
			{
				scrollListChild.transform.GetChild(j).gameObject.SetActive(value: false);
			}
			for (int k = 0; k < list.Count; k++)
			{
				KLKAEDIJJHO.ODKOAFFGHMC.OFIHFDJMFGE oFIHFDJMFGE = list.get_Item(k);
				DOJMNCEFIOO fHMAHPLLGCK = HOMJKCMHFCE.JPIJOIMLAHE(LKPKEOCIFAI.BKGNMDKGFED.GetDataById(oFIHFDJMFGE.BJHIGAPDGBP).OEHBJHOIKDN);
				gameObject = ((k < scrollListChild.transform.childCount) ? scrollListChild.transform.GetChild(k).gameObject : GDEMGHFDLJF(scrollListChild).gameObject);
				gameObject.SetActive(value: true);
				LFMAAIOMGML(gameObject, fHMAHPLLGCK, oFIHFDJMFGE.DNKINNAGKKE, k % 2 == 0);
				gameObject.transform.Find("GrpContent/Trans_GrpLine/ImgLine").gameObject.SetActive(value: false);
			}
		}
	}

	public override void ENGADFKMDHK()
	{
		base.ENGADFKMDHK();
		if (null != AJFFIPEEMKH.GMJMHMBBCIG)
		{
			AJFFIPEEMKH.GMJMHMBBCIG.gameObject.SetActive(value: false);
		}
		if (null != AJFFIPEEMKH.GMJMHMBBCIG && null != AJFFIPEEMKH.GMJMHMBBCIG.JOKJKBCBJAG("mBtn_Access").gameObject)
		{
			AJFFIPEEMKH.GMJMHMBBCIG.JOKJKBCBJAG("mBtn_Access").gameObject.SetActive(value: false);
		}
	}

	protected override void NHIBLOGKJME()
	{
		base.NHIBLOGKJME();
		AJFFIPEEMKH.GMJMHMBBCIG.gameObject.SetActive(value: true);
	}

	private void AOPCPKEKGIM()
	{
		AJFFIPEEMKH.DCLHIBHKHKB.text = HLBEMDFFEFE.LOFOELMBDBM.EFBNCCHMFCE;
		AJFFIPEEMKH.POLLHGLNHMB.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(HLBEMDFFEFE.PAPJDGEPNMB).LOFOELMBDBM);
		AJFFIPEEMKH.OGPNECGCLGP.gameObject.SetActive(value: true);
		AJFFIPEEMKH.OGPNECGCLGP.color = HOMJKCMHFCE.BNKHNBLJLLJ(HLBEMDFFEFE.LLHOLOLDGHL);
		(AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mTrans_GrpSelNum") as RectTransform).gameObject.SetActive(value: true);
		(AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mImg_SellIcon") as Image).sprite = Singleton<JIHMNDGPNMF>.Instance.DJPIJMGCPPB("Icon/Item/" + LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(18L).GPCAEFFCAME);
		HHGMPLDHINH();
	}
}
