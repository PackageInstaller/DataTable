using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ELJIFAIEHJM : LAFHHMMEIFI
{
	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text PDBODOOLDOD;

	private UICountdown PCLDJIPGNJB;

	private Button CLGCPGOHAND;

	private Button MFOACPGPPMN;

	private ScrollListChild FAALMOIFKAC;

	private ScrollRect LEOHCLKBGBB;

	private RectTransform BIKDNDBOLHC;

	private RectTransform CFHHCJPAGIG;

	private UIReplaceSkin OOHGBMAODPJ;

	private Text JLANDIPLNBF;

	private GFButton KFAEDOGGEPL;

	private GFButton GCFHPAEKCDB;

	private ScrollListChild JANNAICKDJP;

	private Text BALMAJBKJNN;

	private Text CCFFFGCLBDH;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	private void DPPLMCHMJPC()
	{
		NGNELAMHJKP dataById = LKPKEOCIFAI.BCAJBIIPMDP.GetDataById(FNGJOOCFPDL);
		OIIOOCMHDAO.AMFGFCBLEDG(12u, FNGJOOCFPDL, dataById.LEEOJJADBJO);
		Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)dataById.LEEOJJADBJO);
	}

	private void JMGIKGPMNPE()
	{
		NGNELAMHJKP dataById = LKPKEOCIFAI.BCAJBIIPMDP.GetDataById(FNGJOOCFPDL);
		Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)dataById.EPJJCFKGLDB);
	}

	[CompilerGenerated]
	private void EHOONKBJBDF(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			if (!(IIOABMACGMK == null))
			{
				PPLLHILLAJP();
			}
		}
	}

	public void MHEEICBDOEE()
	{
		FFOIIHJFIBC();
	}

	public ELJIFAIEHJM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FAGHHFMMNLH();
	}

	private void OJCCDAKGFGH()
	{
		MNNJGKKOFCP mNNJGKKOFCP = new MNNJGKKOFCP();
		mNNJGKKOFCP.KPHCPDGPJBC = FNGJOOCFPDL;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mNNJGKKOFCP, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				if (!(IIOABMACGMK == null))
				{
					PPLLHILLAJP();
				}
			}
		});
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		PPLLHILLAJP();
		Singleton<MessageSystemEx>.Instance.AddListener(42060u, OCICJHHLMIN);
	}

	private void PPLLHILLAJP()
	{
		if (IIOABMACGMK == null)
		{
			return;
		}
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		PDBODOOLDOD.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		JLANDIPLNBF.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		PCLDJIPGNJB.KJKHOEOBEPE(JLDANEKNAAH: true);
		PCLDJIPGNJB.GMBABDPHHIL(DFENLGALDEA);
		AKMLCAIGNKN dataById2 = LKPKEOCIFAI.DHBBCODCMMP.GetDataById(FNGJOOCFPDL);
		if (dataById2 != null)
		{
			if (dataById2.BJHIGAPDGBP.Count > 9)
			{
				FCPPJNHBKLF dataById3 = LKPKEOCIFAI.GMGAAHGEBEN.GetDataById(dataById2.BJHIGAPDGBP[9]);
				if (dataById3 != null)
				{
					BALMAJBKJNN.text = dataById3.EIMFKKINHMG.EFBNCCHMFCE;
				}
			}
			if (dataById2.BJHIGAPDGBP.Count > 10)
			{
				FCPPJNHBKLF dataById4 = LKPKEOCIFAI.GMGAAHGEBEN.GetDataById(dataById2.BJHIGAPDGBP[10]);
				if (dataById4 != null)
				{
					CCFFFGCLBDH.text = dataById4.EIMFKKINHMG.EFBNCCHMFCE;
				}
			}
		}
		FFOIIHJFIBC();
		DDFMAFFBGJH();
		bool flag = Singleton<CAJOFAFDGAI>.Instance.LEKBHNNPMCO(FNGJOOCFPDL);
		MapField<uint, uint> mapField = LKPKEOCIFAI.BCAJBIIPMDP.GetDataById(FNGJOOCFPDL).NLDIEBOKMDP;
		if (mapField == null)
		{
			return;
		}
		int num = 0;
		foreach (KeyValuePair<uint, uint> item in mapField)
		{
			MJHJCPICCOD mJHJCPICCOD;
			if (num < JHDGFPINPLC.Count)
			{
				mJHJCPICCOD = JHDGFPINPLC.get_Item(num);
				mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.JBJILGPFMHJ());
				JHDGFPINPLC.Add(mJHJCPICCOD);
			}
			OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(item.Key);
			if (flag)
			{
				mJHJCPICCOD.AGBIEHDPONB(oEDJAIAEONJ, (int)item.Value, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, OJCCDAKGFGH, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
				mJHJCPICCOD.OEHACFHOMIH(CEBFNMDHFAA: false);
				mJHJCPICCOD.LIECKMJFODD(flag);
			}
			else
			{
				mJHJCPICCOD.AGBIEHDPONB(oEDJAIAEONJ, (int)item.Value, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
				mJHJCPICCOD.OEHACFHOMIH(CEBFNMDHFAA: true);
				mJHJCPICCOD.LIECKMJFODD(JMIBAFKJDJF: false);
			}
			num++;
		}
		for (num = mapField.Count; num < JHDGFPINPLC.Count; num++)
		{
			JHDGFPINPLC.get_Item(num).FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
	}

	[CompilerGenerated]
	private void CMJHBAFOFHF()
	{
		JMGIKGPMNPE();
	}

	public override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CPCHHGOFGPK.JPPFKIJODAG(MFOACPGPPMN.gameObject, () =>
		{
			DPPLMCHMJPC();
		});
		CPCHHGOFGPK.JPPFKIJODAG(GCFHPAEKCDB.gameObject, () =>
		{
			JMGIKGPMNPE();
		});
		CPCHHGOFGPK.JPPFKIJODAG(KFAEDOGGEPL.gameObject, () =>
		{
			DOGIMGPAMGA();
		});
	}

	public override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		Singleton<MessageSystemEx>.Instance.RemoveListener(42060u, OCICJHHLMIN);
	}

	private void DDFMAFFBGJH()
	{
		if (!(KFAEDOGGEPL.transform == null))
		{
			Transform transform = KFAEDOGGEPL.transform.Find("Root/Trans_RedPoint");
			if (transform != null)
			{
				transform.gameObject.KLCJCELOAKB(Singleton<CAJOFAFDGAI>.Instance.JIHAELOFCEK() != 0);
			}
		}
	}

	[CompilerGenerated]
	private void KCMFHKOFPDI()
	{
		DOGIMGPAMGA();
	}

	public override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		FFOIIHJFIBC();
	}

	private void DOGIMGPAMGA()
	{
		FEHJNMGAJGE.GPBADDLIAAJ lCHDHKPOFMB = new FEHJNMGAJGE.GPBADDLIAAJ(FNGJOOCFPDL, DFENLGALDEA);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAutumnChrGivePanel, lCHDHKPOFMB);
	}

	private void FFOIIHJFIBC()
	{
		for (int num = JHDGFPINPLC.Count - 1; num >= 0; num--)
		{
			JHDGFPINPLC.get_Item(num).MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PDBODOOLDOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextName");
		PCLDJIPGNJB = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mUICountdown_Time");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		LEOHCLKBGBB = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpRewardList");
		BIKDNDBOLHC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAvatar");
		CFHHCJPAGIG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Detail");
		OOHGBMAODPJ = EBPOFLJGDIC.GMBACJEEACH<UIReplaceSkin>("mUIReplaceSkin_WorldBossEndItem");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		KFAEDOGGEPL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Task");
		GCFHPAEKCDB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GiftPack");
		JANNAICKDJP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScroll_Reward");
		BALMAJBKJNN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Task");
		CCFFFGCLBDH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GiftPack");
	}

	private void OCICJHHLMIN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		DDFMAFFBGJH();
	}

	[CompilerGenerated]
	private void HGIAEHNKAIA()
	{
		DPPLMCHMJPC();
	}
}
