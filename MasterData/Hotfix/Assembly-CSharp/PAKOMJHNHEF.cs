using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PAKOMJHNHEF
{
	private List<AFHIGMNHNDJ> DNHIMLLBBDN = new List<AFHIGMNHNDJ>();

	private int JGCBEFALNHG;

	private string FLFCPNLMLHG;

	private int HDFCFPPIEMC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton OMFMGBIJFIM;

	private Button LMHIFFOBONK;

	private Button MDJJAJDGMKP;

	private Button DFJBECNPPLD;

	private Button NMNBACBDJJG;

	private Button DOJKKHJHCAB;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform FJEAONFIMDO;

	private InputField MNJNEDFMCBG;

	private RectTransform JEGFCCPIFPD;

	private Text KHEKGHMKFKL;

	private Image GCLAMIDCKEG;

	private Text MNFLIIIAABK;

	private Text JLANDIPLNBF;

	private RectTransform ONAHKCACMHK;

	private RectTransform OIPBBKAMALJ;

	private RectTransform EJGGFKJKHPB;

	private RectTransform NCFPHBGPKFN;

	private Image EGMJHKAAIDG;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void NCLHPLOJOOO(GameObject PJIBLJBPEAO)
	{
		LKPKEOCIFAI.CGELICDEEND.ForcePreLoadAll();
		List<MBODMMLLPAP> list = new List<MBODMMLLPAP>();
		List<MBODMMLLPAP> list2 = LKPKEOCIFAI.CGELICDEEND.GetList();
		for (int i = 0; i < list2.Count; i++)
		{
			list.Add(list2.get_Item(i));
		}
		list.Sort(IGOJHMDJLLK);
		bool flag = false;
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		for (int j = 0; j < list.Count - 1; j++)
		{
			if (list2.get_Item(j).OLFFCCHBKAN < num && list2.get_Item(j).MHCFGCNKIPD > num)
			{
				flag = true;
				break;
			}
		}
		OAHHBHPLKLK oAHHBHPLKLK = new OAHHBHPLKLK();
		oAHHBHPLKLK.GOLAOIABNFD = HOMJKCMHFCE.OEFJKLGKDEC(390299);
		if (flag)
		{
			oAHHBHPLKLK.NGKDJOAJPGD = HOMJKCMHFCE.OEFJKLGKDEC(390297);
		}
		else
		{
			oAHHBHPLKLK.NGKDJOAJPGD = HOMJKCMHFCE.OEFJKLGKDEC(390298);
		}
		oAHHBHPLKLK.JNGLEAMMPGM = TextAnchor.UpperLeft;
		oAHHBHPLKLK.OFLMODLFFIJ = KJELJPCCFOA;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildMemberUpDialog, oAHHBHPLKLK);
	}

	public void ALOHINJCNFG()
	{
		if (Singleton<BGOLELMCJCK>.Instance.JELENGLBMPD.Count > 0)
		{
			DMOOOICKJAH(HDFCFPPIEMC);
		}
	}

	private int IGOJHMDJLLK(MBODMMLLPAP MDLJCPCEJCM, MBODMMLLPAP JNMGEKPDOCF)
	{
		return MDLJCPCEJCM.BJHIGAPDGBP.CompareTo(JNMGEKPDOCF.BJHIGAPDGBP);
	}

	private ulong AEADFNCEFKD(string EFBNCCHMFCE)
	{
		if (EFBNCCHMFCE != null && Regex.IsMatch(EFBNCCHMFCE, "^\\d+$"))
		{
			return ulong.Parse(EFBNCCHMFCE);
		}
		return 0uL;
	}

	private void DMOOOICKJAH(int JFDBEBMJNEE)
	{
		HDFCFPPIEMC = JFDBEBMJNEE;
		for (int i = 0; i < DNHIMLLBBDN.Count; i++)
		{
			DNHIMLLBBDN.get_Item(i).GHFBIPNAGJM(i != JFDBEBMJNEE);
		}
		IFLHMBPNEPO iFLHMBPNEPO = Singleton<BGOLELMCJCK>.Instance.JELENGLBMPD[JFDBEBMJNEE];
		KHEKGHMKFKL.text = iFLHMBPNEPO.MOLMKCBPIAH;
		HGIADDBBDLJ dataById = LKPKEOCIFAI.OGOFGJOCOOO.GetDataById(iFLHMBPNEPO.IEPCNPBNCON);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.OBCOFMDHLHD(dataById.AECBKAOPHBA);
		GALFFKMCEGB dataById2 = LKPKEOCIFAI.EFIEACJNFND.GetDataById(iFLHMBPNEPO.FBNJHONFMOB);
		EGMJHKAAIDG.sprite = APCFNMEIDEM.OBCOFMDHLHD(dataById2.AECBKAOPHBA);
		FAKAOGGEFPN fAKAOGGEFPN = AccountNetCmdHandler.MBOFIKPHPBM(iFLHMBPNEPO.NJPHIOHJBJJ);
		if (fAKAOGGEFPN != null)
		{
			MNFLIIIAABK.text = fAKAOGGEFPN.MOLMKCBPIAH;
		}
		string text = "";
		if (iFLHMBPNEPO.JJOCFLFDMEB != null)
		{
			text = Regex.Replace(iFLHMBPNEPO.JJOCFLFDMEB, "<quad[^>]*", " ");
		}
		JLANDIPLNBF.text = ((text.Length > 0) ? text : HOMJKCMHFCE.OEFJKLGKDEC(390246));
		EJGGFKJKHPB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		NCFPHBGPKFN.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		DOJKKHJHCAB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		if (iFLHMBPNEPO.MJFKFDBMJDM >= Singleton<BGOLELMCJCK>.Instance.MBNCCCIJAPH(iFLHMBPNEPO.CBLHHMLLKCE))
		{
			EJGGFKJKHPB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			return;
		}
		bool flag = false;
		for (int j = 0; j < Singleton<BGOLELMCJCK>.Instance.POCHODNCIHH.Count; j++)
		{
			if (Singleton<BGOLELMCJCK>.Instance.POCHODNCIHH[j].JKGLMHDDPKA == iFLHMBPNEPO.BJHIGAPDGBP)
			{
				flag = true;
			}
		}
		if (flag)
		{
			NCFPHBGPKFN.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
		else
		{
			DOJKKHJHCAB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
	}

	private void PFHLPNPBLIA(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildJoinRecordDialog);
	}

	private void NOHIGANIOPF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DONHCJOKFBJ();
	}

	[CompilerGenerated]
	private void MPEINBGEOLC(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP != HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
		{
			return;
		}
		Singleton<BGOLELMCJCK>.Instance.CLPMCMLGEHO(checked((int DNKLMJLIBHG) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				_ = (ulong)(byte)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0004: Unknown opcode: 0xC9*/;
			}
			/*Error near IL_0014: Unknown opcode: 0xCC*/;
		}));
	}

	public void GNFJLAOAEMN()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(2004u, NOHIGANIOPF);
	}

	public void MHEEICBDOEE()
	{
	}

	[CompilerGenerated]
	private void CEJDAFNAICE(object BPNAMLNEDMJ)
	{
		JGCBEFALNHG--;
		if (JGCBEFALNHG > 0)
		{
			MLBAOCBMMKG();
		}
	}

	[CompilerGenerated]
	private void EGDPPBLJLPH(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
		{
			DONHCJOKFBJ();
			JGCBEFALNHG = (int)LKPKEOCIFAI.LLICJMKAENC.NJFKGFNACOG / 1000;
			MLBAOCBMMKG();
		}
	}

	private void ICEFLCIGJBO(GameObject PJIBLJBPEAO)
	{
		if (JGCBEFALNHG > 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390012), JGCBEFALNHG));
			return;
		}
		Singleton<BGOLELMCJCK>.Instance.LFJOCEEHONO((int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				DONHCJOKFBJ();
				JGCBEFALNHG = (int)LKPKEOCIFAI.LLICJMKAENC.NJFKGFNACOG / 1000;
				MLBAOCBMMKG();
			}
		});
	}

	private void DONHCJOKFBJ()
	{
		RepeatedField<IFLHMBPNEPO> jELENGLBMPD = Singleton<BGOLELMCJCK>.Instance.JELENGLBMPD;
		FJEAONFIMDO.gameObject.JMHGAPHAOEO(jELENGLBMPD.Count <= 0);
		FAALMOIFKAC.gameObject.JMHGAPHAOEO(jELENGLBMPD.Count > 0);
		JEGFCCPIFPD.gameObject.JMHGAPHAOEO(jELENGLBMPD.Count <= 0);
		ONAHKCACMHK.gameObject.JMHGAPHAOEO(jELENGLBMPD.Count > 0);
		OIPBBKAMALJ.gameObject.JMHGAPHAOEO(jELENGLBMPD.Count > 0);
		for (int i = 0; i < DNHIMLLBBDN.Count; i++)
		{
			DNHIMLLBBDN.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int j = 0; j < jELENGLBMPD.Count; j++)
		{
			AFHIGMNHNDJ aFHIGMNHNDJ;
			if (DNHIMLLBBDN.Count <= j)
			{
				aFHIGMNHNDJ = new AFHIGMNHNDJ(FAALMOIFKAC.GHHMGPGKEBD());
				DNHIMLLBBDN.Add(aFHIGMNHNDJ);
			}
			else
			{
				aFHIGMNHNDJ = DNHIMLLBBDN.get_Item(j);
			}
			aFHIGMNHNDJ.AGHHMENBCAK(IDJOLHPECMD: true);
			aFHIGMNHNDJ.PKBKGFGNFBL(j, jELENGLBMPD[j]);
			aFHIGMNHNDJ.PPCLPDHBEPJ(DMOOOICKJAH);
		}
		FAALMOIFKAC.GetComponent<AutoScrollFade>().JIIOAIEHLDE();
		if (jELENGLBMPD.Count > 0)
		{
			DMOOOICKJAH(HDFCFPPIEMC);
		}
	}

	private void FGPHLLABNMF(string EFBNCCHMFCE)
	{
		OMFMGBIJFIM.gameObject.JMHGAPHAOEO(EFBNCCHMFCE.Length > 0);
		FLFCPNLMLHG = EFBNCCHMFCE;
	}

	[CompilerGenerated]
	private void KJECNCFJJOE(int DNKLMJLIBHG)
	{
		checked
		{
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				_ = (ulong)(byte)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0004: Unknown opcode: 0xC9*/;
			}
			/*Error near IL_0014: Unknown opcode: 0xCC*/;
		}
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
	{
		MNJNEDFMCBG.text = "";
		Singleton<BGOLELMCJCK>.Instance.LFJOCEEHONO(checked((int CLPIBAHMDDP) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				_ = (ulong)(byte)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0004: Unknown opcode: 0xC9*/;
			}
			/*Error near IL_0014: Unknown opcode: 0xCC*/;
		}));
	}

	private void DDNHBNGCJJF(GameObject PJIBLJBPEAO)
	{
		if (MNJNEDFMCBG.text.Length <= 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(390277));
			return;
		}
		ulong fJLPDJOIEAI = AEADFNCEFKD(MNJNEDFMCBG.text);
		Singleton<BGOLELMCJCK>.Instance.LACEFHMNJCE(fJLPDJOIEAI, MNJNEDFMCBG.text);
	}

	private void JJDHOMPBJFE(GameObject PJIBLJBPEAO)
	{
		IFLHMBPNEPO iFLHMBPNEPO = Singleton<BGOLELMCJCK>.Instance.JELENGLBMPD[HDFCFPPIEMC];
		Singleton<BGOLELMCJCK>.Instance.EHOBNDIKCIG(iFLHMBPNEPO.BJHIGAPDGBP, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				Singleton<BGOLELMCJCK>.Instance.CLPMCMLGEHO(checked((int DNKLMJLIBHG) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
					{
						_ = (ulong)(byte)/*Error near IL_0003: Stack underflow*/;
						/*Error near IL_0004: Unknown opcode: 0xC9*/;
					}
					/*Error near IL_0014: Unknown opcode: 0xCC*/;
				}));
			}
		});
	}

	private void KJELJPCCFOA()
	{
		Singleton<BGOLELMCJCK>.Instance.EHOBNDIKCIG(0uL, (int code) =>
		{
			HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success);
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OMFMGBIJFIM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnClose");
		LMHIFFOBONK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReload");
		MDJJAJDGMKP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnSearch");
		DFJBECNPPLD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnRecord");
		NMNBACBDJJG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnQuickJoin");
		DOJKKHJHCAB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnJoinIn");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		FJEAONFIMDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mText_None");
		MNJNEDFMCBG = EBPOFLJGDIC.GMBACJEEACH<InputField>("mInput_Search");
		JEGFCCPIFPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mText_None_Right");
		KHEKGHMKFKL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GuildName");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		MNFLIIIAABK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LeaderName");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		ONAHKCACMHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Info");
		OIPBBKAMALJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpAction");
		EJGGFKJKHPB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Max");
		NCFPHBGPKFN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Applied");
		EGMJHKAAIDG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconBg");
	}

	private void LPGHBBNLIFA()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMFMGBIJFIM).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(LMHIFFOBONK).onClick = ICEFLCIGJBO;
		MHCKECCEIAH.DCCGIKDBLPO(MDJJAJDGMKP).onClick = DDNHBNGCJJF;
		MHCKECCEIAH.DCCGIKDBLPO(NMNBACBDJJG).onClick = NCLHPLOJOOO;
		MHCKECCEIAH.DCCGIKDBLPO(DOJKKHJHCAB).onClick = JJDHOMPBJFE;
		MHCKECCEIAH.DCCGIKDBLPO(DFJBECNPPLD).onClick = PFHLPNPBLIA;
		MNJNEDFMCBG.onValueChanged.AddListener(FGPHLLABNMF);
		JGCBEFALNHG = 0;
		DONHCJOKFBJ();
		Singleton<MessageSystemEx>.Instance.AddListener(2004u, NOHIGANIOPF);
	}

	public PAKOMJHNHEF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LPGHBBNLIFA();
	}

	private void MLBAOCBMMKG()
	{
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPNAMLNEDMJ) =>
		{
			JGCBEFALNHG--;
			if (JGCBEFALNHG > 0)
			{
				MLBAOCBMMKG();
			}
		});
	}

	[CompilerGenerated]
	private void DACIFLCFAEK(int CLPIBAHMDDP)
	{
		checked
		{
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				_ = (ulong)(byte)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0004: Unknown opcode: 0xC9*/;
			}
			/*Error near IL_0014: Unknown opcode: 0xCC*/;
		}
	}
}
