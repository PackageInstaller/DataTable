using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class AKAGCPLNCCK : JMJINBFIBLD
{
	[CompilerGenerated]
	private sealed class LPCEDBPKBGJ
	{
		public HEMOFEBKPBA luaFunction;

		public LPCEDBPKBGJ()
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

	public bool JBJOMHEMPKN;

	public bool GNGGALCHNDI;

	public int NPDJFIGJMEE;

	public LDKHAAHFBEH KLABFOBOAAF;

	public GBCMAJFDKEH.DOMPOBKPHAB IIMFGFGJBCE;

	public int INBEPFFJIJG;

	private void AOPCPKEKGIM()
	{
		AJFFIPEEMKH.DCLHIBHKHKB.text = HLBEMDFFEFE.LOFOELMBDBM.EFBNCCHMFCE;
		AJFFIPEEMKH.POLLHGLNHMB.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(HLBEMDFFEFE.PAPJDGEPNMB).LOFOELMBDBM);
		AJFFIPEEMKH.OGPNECGCLGP.gameObject.SetActive(value: true);
		AJFFIPEEMKH.OGPNECGCLGP.color = APCFNMEIDEM.ONJGAEDNGAH(HLBEMDFFEFE.IILPPJKCLIO);
		if (!ECLFAMKPMJA)
		{
			(AJFFIPEEMKH.CLJMGNOMANF.JOKJKBCBJAG("mText_Desc") as Text).text = HLBEMDFFEFE.HPIFBBHAPHL.EFBNCCHMFCE;
			if (INBEPFFJIJG > 0)
			{
				(AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mText_Stock") as Text).text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(808), INBEPFFJIJG.ToString());
				AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mTrans_Stock").gameObject.SetActive(value: true);
			}
			return;
		}
		(AJFFIPEEMKH.CLJMGNOMANF.JOKJKBCBJAG("mText_Desc") as Text).text = IIMFGFGJBCE.HLBEMDFFEFE.BDMPMGPJDOH.EFBNCCHMFCE;
		if (INBEPFFJIJG > 0)
		{
			(AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mText_Stock") as Text).text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(808), IIMFGFGJBCE.LOIEMIPEFPI.ToString());
			AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mTrans_Stock").gameObject.SetActive(value: true);
		}
		(AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mTrans_GrpSelNum") as RectTransform).gameObject.SetActive(value: true);
		(AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mImg_SellIcon") as Image).sprite = Singleton<JIHMNDGPNMF>.Instance.DJPIJMGCPPB("Icon/Item/" + LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(18L).GPCAEFFCAME);
	}

	protected override void NHIBLOGKJME()
	{
		base.NHIBLOGKJME();
		AJFFIPEEMKH.CLJMGNOMANF.gameObject.SetActive(value: true);
	}

	public override void ENGADFKMDHK()
	{
		base.ENGADFKMDHK();
		if (null != AJFFIPEEMKH.CLJMGNOMANF)
		{
			AJFFIPEEMKH.CLJMGNOMANF.gameObject.SetActive(value: false);
		}
		if (null != AJFFIPEEMKH.CLJMGNOMANF && null != AJFFIPEEMKH.CLJMGNOMANF.JOKJKBCBJAG("mBtn_Access").gameObject)
		{
			AJFFIPEEMKH.CLJMGNOMANF.JOKJKBCBJAG("mBtn_Access").gameObject.SetActive(value: false);
		}
		AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mTrans_Stock").gameObject.SetActive(value: false);
		AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mTrans_BottomAction").gameObject.SetActive(value: false);
	}

	protected override void JANEGDDIMPC()
	{
		base.JANEGDDIMPC();
		BMDKKLKAFCI("mTrans_BottomAction", INBEPFFJIJG > 0);
		if (ECLFAMKPMJA)
		{
			BMDKKLKAFCI("mBtn_Exist", IIMFGFGJBCE.CLBPKIMNDPB && (KLABFOBOAAF == LDKHAAHFBEH.RepoEquip || KLABFOBOAAF == LDKHAAHFBEH.RepoItem));
			BMDKKLKAFCI("mBtn_Take", IIMFGFGJBCE.HCNMIFACBGL && (KLABFOBOAAF == LDKHAAHFBEH.RepoEquip || KLABFOBOAAF == LDKHAAHFBEH.RepoItem));
			BMDKKLKAFCI("mBtn_Equiped", KLABFOBOAAF == LDKHAAHFBEH.EquipEquipment && IIMFGFGJBCE.NBLNDODHLNF);
			BMDKKLKAFCI("mBtn_Replace", KLABFOBOAAF == LDKHAAHFBEH.EquipReplacement);
			BMDKKLKAFCI("mBtn_Uninstall", KLABFOBOAAF == LDKHAAHFBEH.EquipUninstall);
			BMDKKLKAFCI("mTran_Equip", IIMFGFGJBCE.NBLNDODHLNF && KLABFOBOAAF == LDKHAAHFBEH.EquipEquipment);
		}
	}

	protected override void FCNJOPJOIBN()
	{
		base.FCNJOPJOIBN();
		AJFFIPEEMKH.JCFPCFEECPN.transform.parent.gameObject.SetActive(JBJOMHEMPKN);
		AJFFIPEEMKH.JCFPCFEECPN.gameObject.SetActive(JBJOMHEMPKN);
	}

	public override void PMBOCADMLKI(HEMOFEBKPBA AOEAIOEHIAF)
	{
		LPCEDBPKBGJ CS_0024_003C_003E8__locals4 = new LPCEDBPKBGJ();
		CS_0024_003C_003E8__locals4.luaFunction = AOEAIOEHIAF;
		base.PMBOCADMLKI(CS_0024_003C_003E8__locals4.luaFunction);
		if (CS_0024_003C_003E8__locals4.luaFunction != null)
		{
			AJFFIPEEMKH.CLJMGNOMANF.JOKJKBCBJAG("mText_Access").transform.GetComponent<Text>().text = HOMJKCMHFCE.OEFJKLGKDEC(70021);
			AJFFIPEEMKH.CLJMGNOMANF.JOKJKBCBJAG("mBtn_Access").gameObject.SetActive(value: true);
			AJFFIPEEMKH.CLJMGNOMANF.JOKJKBCBJAG("mBtn_Access").transform.GetComponent<Button>().onClick.RemoveAllListeners();
			AJFFIPEEMKH.CLJMGNOMANF.JOKJKBCBJAG("mBtn_Access").transform.GetComponent<Button>().onClick.AddListener(() =>
			{
				CS_0024_003C_003E8__locals4.luaFunction.NBEIDALGGAH();
			});
		}
	}

	public AKAGCPLNCCK(Transform NMMILDIJDLE)
		: base(NMMILDIJDLE)
	{
	}

	protected override void LPGHBBNLIFA()
	{
		base.LPGHBBNLIFA();
		if (INBEPFFJIJG == 0)
		{
			INBEPFFJIJG = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(HLBEMDFFEFE.BJHIGAPDGBP, MDNIILLFDAD: false, 0L);
		}
		AOPCPKEKGIM();
		JANEGDDIMPC();
	}
}
