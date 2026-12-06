using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.SDK;
using Google.Protobuf.Collections;
using MICASDK;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class UIAlvaLotteryItem : LAFHHMMEIFI
{
	public IONLBPFBHCB DDBKPCHLJDC;

	public LOLAFOALBFK HILLFCGNOEG;

	public Dictionary<uint, HCIDPMCDHPK> JLPPDEJNPLD = new Dictionary<uint, HCIDPMCDHPK>();

	public uint CFPDINLKEEA = 27u;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Button NDHIFOCIDBK;

	private UICountdown AEAEMNGPIFA;

	private Button NBKCOCLKFHG;

	private Text FOMBDHEJGCP;

	private Image EBIBMCMKBMB;

	private Text GKJLGDPLPNL;

	private Button PJDHBHFJKEF;

	private Button HEGBMBMNOME;

	private Text PLFDGKIEGMD;

	private RectTransform AJBKMMBIBIE;

	private RectTransform PPGLILIDGIG;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		NDHIFOCIDBK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Help");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		NBKCOCLKFHG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Quest");
		FOMBDHEJGCP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ScoreNum");
		EBIBMCMKBMB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ScoreProgress");
		GKJLGDPLPNL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TicketNum");
		PJDHBHFJKEF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Ticket");
		HEGBMBMNOME = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GoTo");
		PLFDGKIEGMD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ScoreDesc");
		AJBKMMBIBIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Guest");
		PPGLILIDGIG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GoTip");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public UIAlvaLotteryItem(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(NDHIFOCIDBK).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MessageBox.GDIJNFPJOMH(HOMJKCMHFCE.OEFJKLGKDEC(260220), DDBKPCHLJDC.ENJJKNKAPML.EFBNCCHMFCE);
		};
		ButtonEventTriggerListener.GMBACJEEACH(NBKCOCLKFHG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAlvaLotteryQuestDialog, HILLFCGNOEG.OLJNLKIMMFB);
		};
		ButtonEventTriggerListener.GMBACJEEACH(PJDHBHFJKEF).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAlvaLotteryTicketDialog, FNGJOOCFPDL);
		};
		Singleton<MessageSystemEx>.Instance.AddListener(6009u, GICBJJFNKFH);
		Singleton<MessageSystemEx>.Instance.AddListener(6005u, GICBJJFNKFH);
		Singleton<MessageSystemEx>.Instance.AddListener(PFPGICKPKGL.OnUpdate, GICBJJFNKFH);
		ButtonEventTriggerListener.GMBACJEEACH(HEGBMBMNOME).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<AGGGDPHMFMI>.Instance.CBIOEBBOBEL(FNGJOOCFPDL, 2);
			HEGBMBMNOME.GetComponent<LuaBindingNew>().GMBACJEEACH<RectTransform>("mTran_RedPoint").KJKHOEOBEPE(JLDANEKNAAH: false);
			string platformUrl = ClientConfig.GetPlatformUrl("lottery_h5_web_url");
			if (platformUrl == null)
			{
				ClientConfig.TryRequireOssResUrl();
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(279019));
			}
			else
			{
				platformUrl = platformUrl + "?token=" + LOPMFJMEELF.PMPPMDLOMOA(Singlet<PlatformLoginManager>.Instance.Token);
				if (!Singlet<PlatformLoginManager>.Instance.OpenApplicationURL(platformUrl))
				{
					HELGKFALMAF.FJCKNDEFDKB(platformUrl, DBCBNIIACHO.OutSourceURL);
				}
				Singleton<AGGGDPHMFMI>.Instance.DDAHJKGDEJH(FNGJOOCFPDL);
			}
		};
	}

	public void MHEEICBDOEE()
	{
	}

	private void GICBJJFNKFH(DNJBEJGCEKM DKMPBDOFJNA = null)
	{
		CFPDINLKEEA = Singleton<DPOEAGPDNJG>.Instance.CFPDINLKEEA;
		HCIDPMCDHPK hCIDPMCDHPK = null;
		for (uint num = 0u; num < JLPPDEJNPLD.Count; num++)
		{
			HCIDPMCDHPK hCIDPMCDHPK2 = JLPPDEJNPLD.get_Item(num + 1);
			if (CFPDINLKEEA < hCIDPMCDHPK2.CFPDINLKEEA)
			{
				hCIDPMCDHPK = hCIDPMCDHPK2;
				break;
			}
		}
		if (hCIDPMCDHPK == null)
		{
			hCIDPMCDHPK = JLPPDEJNPLD.get_Item((uint)JLPPDEJNPLD.Count);
			CFPDINLKEEA = hCIDPMCDHPK.CFPDINLKEEA;
			PLFDGKIEGMD.text = HOMJKCMHFCE.OEFJKLGKDEC(260384);
		}
		else
		{
			PLFDGKIEGMD.text = HOMJKCMHFCE.OEFJKLGKDEC(260383);
		}
		FOMBDHEJGCP.text = CFPDINLKEEA + "/" + hCIDPMCDHPK.CFPDINLKEEA;
		EBIBMCMKBMB.fillAmount = (float)CFPDINLKEEA / (float)hCIDPMCDHPK.CFPDINLKEEA;
		int num2 = 0;
		int num3 = 0;
		foreach (KeyValuePair<uint, HCIDPMCDHPK> item in JLPPDEJNPLD)
		{
			if (Singleton<JIOGEJPBIEP>.Instance.CLLAIBHOJJE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Lottery, item.Value.IHCHOJFOAAJ))
			{
				num2++;
			}
			if (item.Value.CFPDINLKEEA <= CFPDINLKEEA)
			{
				num3++;
			}
		}
		GKJLGDPLPNL.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260369), num2);
		RepeatedField<uint> repeatedField = DDBKPCHLJDC.FJOHFBDLKDH;
		long num4 = NILKLGIPNMI + repeatedField[1] * 3600;
		long num5 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		bool flag = NILKLGIPNMI + repeatedField[0] * 3600 > num5;
		HEGBMBMNOME.KJKHOEOBEPE(num4 <= num5);
		PPGLILIDGIG.KJKHOEOBEPE(num4 > num5);
		AJBKMMBIBIE.KJKHOEOBEPE(flag);
		bool flag2 = (num3 > num2) & flag;
		LuaBindingNew component = PJDHBHFJKEF.GetComponent<LuaBindingNew>();
		component.GMBACJEEACH<Text>("mText_Name").text = HOMJKCMHFCE.OEFJKLGKDEC(flag2 ? 260370 : 260368);
		component.GMBACJEEACH<RectTransform>("mTrans_RedPoint").KJKHOEOBEPE(flag2);
		bool flag3 = Singleton<AGGGDPHMFMI>.Instance.PHLDKILCHMB(FNGJOOCFPDL, 2);
		HEGBMBMNOME.GetComponent<LuaBindingNew>().GMBACJEEACH<RectTransform>("mTran_RedPoint").KJKHOEOBEPE(!flag3);
	}

	[CompilerGenerated]
	private void OLCMCEFKCLL(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAlvaLotteryQuestDialog, HILLFCGNOEG.OLJNLKIMMFB);
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	[CompilerGenerated]
	private void IOBAFBIPNGG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAlvaLotteryTicketDialog, FNGJOOCFPDL);
	}

	[CompilerGenerated]
	private void BHDBNGBKDLM(GameObject PJIBLJBPEAO)
	{
		MessageBox.GDIJNFPJOMH(HOMJKCMHFCE.OEFJKLGKDEC(260220), DDBKPCHLJDC.ENJJKNKAPML.EFBNCCHMFCE);
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		Singleton<AGGGDPHMFMI>.Instance.CBIOEBBOBEL(FNGJOOCFPDL, 1);
		Singleton<AGGGDPHMFMI>.Instance.DDAHJKGDEJH(FNGJOOCFPDL);
		DDBKPCHLJDC = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		HILLFCGNOEG = LKPKEOCIFAI.IPOKMJDIJDK.GetDataById(FNGJOOCFPDL);
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.OLIINJIEKCA.GetDataById(HILLFCGNOEG.CBOOLGJMJEO).BJHIGAPDGBP;
		JLPPDEJNPLD.Clear();
		foreach (uint item in repeatedField)
		{
			HCIDPMCDHPK dataById = LKPKEOCIFAI.HHFIFAJDILM.GetDataById(item);
			JLPPDEJNPLD.Add(dataById.GEGHENLENEF, dataById);
		}
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(DDBKPCHLJDC.LOFOELMBDBM);
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		GICBJJFNKFH();
		Singleton<DPOEAGPDNJG>.Instance.FCJANODCMOJ();
	}

	public override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(6009u, GICBJJFNKFH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6005u, GICBJJFNKFH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(PFPGICKPKGL.OnUpdate, GICBJJFNKFH);
	}

	[CompilerGenerated]
	private void OBLADJOIHHH(GameObject PJIBLJBPEAO)
	{
		Singleton<AGGGDPHMFMI>.Instance.CBIOEBBOBEL(FNGJOOCFPDL, 2);
		HEGBMBMNOME.GetComponent<LuaBindingNew>().GMBACJEEACH<RectTransform>("mTran_RedPoint").KJKHOEOBEPE(JLDANEKNAAH: false);
		string platformUrl = ClientConfig.GetPlatformUrl("lottery_h5_web_url");
		if (platformUrl == null)
		{
			ClientConfig.TryRequireOssResUrl();
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(279019));
			return;
		}
		platformUrl = platformUrl + "?token=" + LOPMFJMEELF.PMPPMDLOMOA(Singlet<PlatformLoginManager>.Instance.Token);
		if (!Singlet<PlatformLoginManager>.Instance.OpenApplicationURL(platformUrl))
		{
			HELGKFALMAF.FJCKNDEFDKB(platformUrl, DBCBNIIACHO.OutSourceURL);
		}
		Singleton<AGGGDPHMFMI>.Instance.DDAHJKGDEJH(FNGJOOCFPDL);
	}
}
