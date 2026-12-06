using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.UI;
using LogEngine;
using MiniGames.TpsShoot;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FANDOJJEJKF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class BJNDKNKPHAM
	{
		public uint DJNFMGONDPM;

		public uint KDABBICNPDJ;

		public BJNDKNKPHAM(uint ALGICAGLJKD, uint DNFIFPEJNHB)
		{
			DJNFMGONDPM = ALGICAGLJKD;
			KDABBICNPDJ = DNFIFPEJNHB;
		}
	}

	[CompilerGenerated]
	private sealed class ANKPMOAFDJM
	{
		public List<uint> newUnlockChar;

		public List<uint> newUnlockGun;

		public List<uint> newUnlockSkill;

		public ANKPMOAFDJM()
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

		internal void KKMFNJLMGMB(object obj)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UITpsShootTips, new JCDCFMOLHGL.BLDKMGCFCHL(newUnlockChar, newUnlockGun, newUnlockSkill));
		}
	}

	[CompilerGenerated]
	private sealed class BKDGMKLNGKD
	{
		public FANDOJJEJKF _003C_003E4__this;

		public int selIndex;

		public BKDGMKLNGKD()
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

		internal void CNIHACPELDF()
		{
			_003C_003E4__this.CMKMNMPAKDE.GDHKJHHKLAN(selIndex);
		}
	}

	[CompilerGenerated]
	private sealed class HGACIHLPNMA
	{
		public JNMBHAFBECB view;

		public FANDOJJEJKF _003C_003E4__this;

		public int index;

		public uint levelId;

		internal void BICOMKGPMGH()
		{
			if (view.AEMBKGEGPNE && view.KPEGDNEHICJ)
			{
				_003C_003E4__this.FHPCJAPEFHA(index, levelId);
				_003C_003E4__this.AHEMMGNCEFL(view);
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(view.DOENJMFOPIF);
			}
		}

		public HGACIHLPNMA()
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
	}

	[CompilerGenerated]
	private sealed class EFDLJGHCLPE
	{
		public BJNDKNKPHAM param;

		public Action _003C_003E9__1;

		internal void GCKBFHPHDEF(Action action, bool isSkip)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.5f, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UITpsShootLevelListPanel, param, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f);
				});
			}, Ease.Linear, EECHJBEKAJE: false);
		}

		internal void CNJGOOJFMDH()
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UITpsShootLevelListPanel, param, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f);
			});
		}

		public EFDLJGHCLPE()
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
	}

	private uint DJNFMGONDPM;

	private uint KDABBICNPDJ;

	private KCGABDGICPG EJHHACEDMEB;

	private uint JGCHJNDCACB;

	private HABJNDEDFKO LFEJAICLDNI;

	private List<uint> ODOFBGJCOIF = new List<uint>();

	private uint JDEJGEBKFBD;

	private JNMBHAFBECB NKBCKFJKFLG;

	private FIDEKIAFMFJ NKLOIHCAJOG;

	private bool EEFINGNHPMO;

	private bool NFHPAGIPMBA;

	private bool NGGCEAGEANB;

	private float BILAIJGNGMJ;

	private FIIHKPPPKLA HODCKBLKPNL;

	private bool FFKFONAMEED;

	private List<OBFJLFIHCGJ> MFHOJJIEAGN = new List<OBFJLFIHCGJ>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text JDHONFBEKIM;

	private Text MBDILMMLNHD;

	private Text DDMNFKHGCPJ;

	private Text EHGFKIENAKF;

	private Text EMPLIKMJILL;

	private GFButton DLENNNCHBKF;

	private GFButton ODMAPHHAGMC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private RectTransform HDNOCBKKKCH;

	private ScrollListChild CAGOOGALKNF;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Text PDBODOOLDOD;

	private Image GBFOHBFDIOM;

	private RectTransform FGKEJBJMIIK;

	private Text IFAJHKBKGHB;

	private RectTransform EEDPJMLANOP;

	private Text GBLGNMJPFJA;

	private GFButton DBGJKIFKAFD;

	private Text AEAEMNGPIFA;

	private Text HNPOOLFOFLJ;

	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	private Text JLANDIPLNBF;

	private ScrollListChild MGNGNHKPHDN;

	private GFButton FFMKONOGMHJ;

	private RectTransform FOCFJHAFIMD;

	private ScrollListChild BAMBFKHDJBE;

	private RectTransform LPAOCGMMMPE;

	private void ADHPEKGCBJA()
	{
		ANKPMOAFDJM CS_0024_003C_003E8__locals12 = new ANKPMOAFDJM();
		CS_0024_003C_003E8__locals12.newUnlockChar = Singleton<JEJFJPOIEMN>.Instance.LEMNFDIBBBH();
		CS_0024_003C_003E8__locals12.newUnlockGun = Singleton<JEJFJPOIEMN>.Instance.DPADONIHPJJ();
		CS_0024_003C_003E8__locals12.newUnlockSkill = Singleton<JEJFJPOIEMN>.Instance.CNNAMJAPEIC();
		bool flag = CS_0024_003C_003E8__locals12.newUnlockChar != null && CS_0024_003C_003E8__locals12.newUnlockChar.Count > 0;
		bool flag2 = CS_0024_003C_003E8__locals12.newUnlockGun != null && CS_0024_003C_003E8__locals12.newUnlockGun.Count > 0;
		bool flag3 = CS_0024_003C_003E8__locals12.newUnlockSkill != null && CS_0024_003C_003E8__locals12.newUnlockSkill.Count > 0;
		if (flag | flag2 | flag3)
		{
			JMNKAHAFJKC(0.5f, (object obj) =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UITpsShootTips, new JCDCFMOLHGL.BLDKMGCFCHL(CS_0024_003C_003E8__locals12.newUnlockChar, CS_0024_003C_003E8__locals12.newUnlockGun, CS_0024_003C_003E8__locals12.newUnlockSkill));
			});
			int oMDNLCPDFAB = 0;
			if (flag)
			{
				oMDNLCPDFAB = 1;
			}
			else if (flag2)
			{
				oMDNLCPDFAB = 2;
			}
			else if (flag3)
			{
				oMDNLCPDFAB = 3;
			}
			Singleton<JEJFJPOIEMN>.Instance.GDDCGCJNKML(oMDNLCPDFAB);
		}
		Singleton<JEJFJPOIEMN>.Instance.ODNCMCPINML();
		Singleton<JEJFJPOIEMN>.Instance.ENOCFDDPMIC();
		Singleton<JEJFJPOIEMN>.Instance.LHKOMFLIKBP();
		int num = Singleton<JEJFJPOIEMN>.Instance.CHJIFOGNFDH();
		if (num > 0)
		{
			EEDPJMLANOP.KJKHOEOBEPE(JLDANEKNAAH: true);
			switch (num)
			{
			case 1:
				GBLGNMJPFJA.text = HOMJKCMHFCE.OEFJKLGKDEC(410053);
				break;
			case 2:
				GBLGNMJPFJA.text = HOMJKCMHFCE.OEFJKLGKDEC(410054);
				break;
			case 3:
				GBLGNMJPFJA.text = HOMJKCMHFCE.OEFJKLGKDEC(596024);
				break;
			}
		}
		else
		{
			EEDPJMLANOP.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void GJNAKFKEFJK()
	{
		BKDGMKLNGKD CS_0024_003C_003E8__locals8 = new BKDGMKLNGKD();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		if (ODOFBGJCOIF.Count == 0)
		{
			return;
		}
		CS_0024_003C_003E8__locals8.selIndex = 0;
		for (int i = 0; i < ODOFBGJCOIF.Count; i++)
		{
			uint num = ODOFBGJCOIF.get_Item(i);
			ECBFEHIABAI dataById = LKPKEOCIFAI.DJGPGMNNKOB.GetDataById(num);
			if (dataById == null)
			{
				continue;
			}
			uint num2 = dataById.AONOBFFFPFK * 60;
			long num3 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - (HODCKBLKPNL?.EFEEKGFGNAF() ?? 0);
			bool num4 = num3 >= 0 && num3 >= num2;
			bool flag = Singleton<JEJFJPOIEMN>.Instance.JBCLJKHDFHI(num);
			if (num4 & flag)
			{
				CS_0024_003C_003E8__locals8.selIndex = i;
				if (Singleton<JEJFJPOIEMN>.Instance.LOOPDJFGLIH(num) == 0)
				{
					break;
				}
			}
		}
		FHPCJAPEFHA(CS_0024_003C_003E8__locals8.selIndex, ODOFBGJCOIF.get_Item(CS_0024_003C_003E8__locals8.selIndex));
		CMKMNMPAKDE.CHMBEHKCGJE(CS_0024_003C_003E8__locals8.selIndex, IBNEEGGFFAD: false, () =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.CMKMNMPAKDE.GDHKJHHKLAN(CS_0024_003C_003E8__locals8.selIndex);
		});
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		LAAOOEIGHKJ.IMKGPOMMNEO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		MBDILMMLNHD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time1");
		DDMNFKHGCPJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time2");
		EHGFKIENAKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time3");
		EMPLIKMJILL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time4");
		DLENNNCHBKF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChallengeReward");
		ODMAPHHAGMC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Challenge");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		PDBODOOLDOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextName");
		GBFOHBFDIOM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Deco");
		FGKEJBJMIIK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEndless");
		IFAJHKBKGHB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextContent");
		EEDPJMLANOP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChrLock");
		GBLGNMJPFJA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrLock");
		DBGJKIFKAFD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Ranking");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		HNPOOLFOFLJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Endless");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		MGNGNHKPHDN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpEnemy");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		FOCFJHAFIMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReward");
		BAMBFKHDJBE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpLayout");
		LPAOCGMMMPE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLevel");
	}

	private void ODFEFCOAJDA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JMIMJLGFKGJ();
	}

	private void KFPHNKPNIPP(LoopGridViewItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.DMLAAAJAFLL = new JNMBHAFBECB(OIAPNLFMIFI.HEBBAPGFALO);
	}

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void KEBGBDJEGAA()
	{
		if (HODCKBLKPNL != null)
		{
			long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if ((num < HODCKBLKPNL.EFEEKGFGNAF() || num >= HODCKBLKPNL.COCEFBFAFOA()) && !FFKFONAMEED)
			{
				FFKFONAMEED = true;
				Singleton<FDBHFFLALCK>.Instance.ONFBCPBJIOB();
			}
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void BFGLPFEIBEM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NFHPAGIPMBA = true;
		if (LFEJAICLDNI == null)
		{
			return;
		}
		DIHIALLHDGM dataById = LKPKEOCIFAI.PEAMPKAICME.GetDataById(LFEJAICLDNI.KGGMGNODPBD);
		ODOFBGJCOIF = dataById.BJHIGAPDGBP.ToList();
		CMKMNMPAKDE.NDHGHLJMJKB = ODOFBGJCOIF.Count;
		CMKMNMPAKDE.FFBODONHIOJ();
		if (EEFINGNHPMO && NFHPAGIPMBA)
		{
			GJNAKFKEFJK();
			if (NGGCEAGEANB)
			{
				LoggerHelper.Info("界面已经完全打开，场景才加载完毕，直接显示场景");
				Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.MiniGameTpsShootShow);
			}
		}
		ADHPEKGCBJA();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		ADHPEKGCBJA();
	}

	private void JMIMJLGFKGJ()
	{
		bool jLDANEKNAAH = Singleton<JEJFJPOIEMN>.Instance.KCNBAOONAFK(KDABBICNPDJ);
		HDNOCBKKKCH.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private void FOEFMDEABCJ(GameObject PJIBLJBPEAO)
	{
		if (EEFINGNHPMO && NFHPAGIPMBA && JDEJGEBKFBD != 0)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UITpsShootSelectionPanel, new PFEFJLCHLEB.BBFCLHFHFGI(KDABBICNPDJ, JDEJGEBKFBD, LFEJAICLDNI.ENDBPGBOKFL));
		}
	}

	private void DMNOCNKNJCN(GameObject PJIBLJBPEAO)
	{
		if (EEFINGNHPMO && NFHPAGIPMBA)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UITpsShootChallengeRankingDialog, new JKCABFFDGJK.FKEHFCFGFNK(KDABBICNPDJ, JDEJGEBKFBD));
		}
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		HGACIHLPNMA CS_0024_003C_003E8__locals21 = new HGACIHLPNMA();
		CS_0024_003C_003E8__locals21._003C_003E4__this = this;
		CS_0024_003C_003E8__locals21.index = JFDBEBMJNEE;
		if (CS_0024_003C_003E8__locals21.index < 0 || CS_0024_003C_003E8__locals21.index >= ODOFBGJCOIF.Count || (CS_0024_003C_003E8__locals21.view = OIAPNLFMIFI.DMLAAAJAFLL as JNMBHAFBECB) == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals21.levelId = ODOFBGJCOIF.get_Item(CS_0024_003C_003E8__locals21.index);
		CS_0024_003C_003E8__locals21.view.PKBKGFGNFBL(CS_0024_003C_003E8__locals21.index, CS_0024_003C_003E8__locals21.levelId, HODCKBLKPNL.EFEEKGFGNAF(), () =>
		{
			if (CS_0024_003C_003E8__locals21.view.AEMBKGEGPNE && CS_0024_003C_003E8__locals21.view.KPEGDNEHICJ)
			{
				CS_0024_003C_003E8__locals21._003C_003E4__this.FHPCJAPEFHA(CS_0024_003C_003E8__locals21.index, CS_0024_003C_003E8__locals21.levelId);
				CS_0024_003C_003E8__locals21._003C_003E4__this.AHEMMGNCEFL(CS_0024_003C_003E8__locals21.view);
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(CS_0024_003C_003E8__locals21.view.DOENJMFOPIF);
			}
		});
		if (JDEJGEBKFBD == CS_0024_003C_003E8__locals21.levelId)
		{
			AHEMMGNCEFL(CS_0024_003C_003E8__locals21.view);
		}
		else
		{
			CS_0024_003C_003E8__locals21.view.KBHKCIHMBBK(GFDABLKFBKG: false);
		}
	}

	private void LJHJDMKCOKH(GameObject PJIBLJBPEAO)
	{
		if (EEFINGNHPMO && NFHPAGIPMBA)
		{
			BFHJFJAJPAC();
		}
	}

	public static void JLAGCKLLMEN(BJNDKNKPHAM BLBAOLKJKLI = null)
	{
		EFDLJGHCLPE CS_0024_003C_003E8__locals8 = new EFDLJGHCLPE();
		CS_0024_003C_003E8__locals8.param = BLBAOLKJKLI;
		uint num = 1801u;
		if (CS_0024_003C_003E8__locals8.param != null)
		{
			num = CS_0024_003C_003E8__locals8.param.KDABBICNPDJ;
		}
		KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(num);
		if (dataById == null)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UITpsShootLevelListPanel, CS_0024_003C_003E8__locals8.param);
			return;
		}
		MFNFLIEADHP dataById2 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FNFIJGALEAC);
		if (dataById2 == null)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UITpsShootLevelListPanel, CS_0024_003C_003E8__locals8.param);
			return;
		}
		uint num2 = 0u;
		foreach (KeyValuePair<uint, uint> item in dataById2.IHKPHLFBMKJ)
		{
			if (item.Key == TpsShootGameManager.moduleId)
			{
				num2 = item.Value;
				break;
			}
		}
		HABJNDEDFKO dataById3 = LKPKEOCIFAI.APBJCIINAHP.GetDataById(num2);
		if (dataById3 == null)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UITpsShootLevelListPanel, CS_0024_003C_003E8__locals8.param);
		}
		else if (!Singleton<JEJFJPOIEMN>.Instance.CGNLFBIEPBE(dataById3.MMKGAHDNNPP))
		{
			Singleton<JEJFJPOIEMN>.Instance.ACBFPOJLLHP(dataById3.MMKGAHDNNPP);
			KECMOMBLHJL.CJCFMJDCPML(dataById3.MMKGAHDNNPP, (Action action, bool isSkip) =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.5f, () =>
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UITpsShootLevelListPanel, CS_0024_003C_003E8__locals8.param, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
					{
						Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f);
					});
				}, Ease.Linear, EECHJBEKAJE: false);
			});
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UITpsShootLevelListPanel, CS_0024_003C_003E8__locals8.param);
		}
	}

	public FANDOJJEJKF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
	}

	private void BFHJFJAJPAC()
	{
		Singleton<JEJFJPOIEMN>.Instance.ACBFPOJLLHP(LFEJAICLDNI.MMKGAHDNNPP);
		KECMOMBLHJL.CJCFMJDCPML(LFEJAICLDNI.MMKGAHDNNPP);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(MKFMPMFFOLA).onClick = FFIHABJCMFF;
		ButtonEventTriggerListener.GMBACJEEACH(DLENNNCHBKF).onClick = EOJNJLCPAOP;
		ButtonEventTriggerListener.GMBACJEEACH(ODMAPHHAGMC).onClick = FOEFMDEABCJ;
		ButtonEventTriggerListener.GMBACJEEACH(DBGJKIFKAFD).onClick = DMNOCNKNJCN;
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ).onClick = LJHJDMKCOKH;
		MLMKNPCIAIB(POIPEEKKLBO.OnReceiveTpsShootInfo, BFGLPFEIBEM);
		MLMKNPCIAIB(6011u, ODFEFCOAJDA);
		if (MMCIMBBDCPD.CEGOMBCLFEM is BJNDKNKPHAM bJNDKNKPHAM)
		{
			DJNFMGONDPM = bJNDKNKPHAM.DJNFMGONDPM;
			KDABBICNPDJ = bJNDKNKPHAM.KDABBICNPDJ;
		}
		else
		{
			DJNFMGONDPM = 18001u;
			KDABBICNPDJ = 1801u;
		}
		EJHHACEDMEB = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
		if (EJHHACEDMEB == null)
		{
			return;
		}
		MFNFLIEADHP dataById = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(EJHHACEDMEB.FNFIJGALEAC);
		if (dataById == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item in dataById.IHKPHLFBMKJ)
		{
			if (item.Key == TpsShootGameManager.moduleId)
			{
				JGCHJNDCACB = item.Value;
				break;
			}
		}
		HODCKBLKPNL = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.HOADMGEFGNP[TpsShootGameManager.moduleId]);
		if (HODCKBLKPNL != null)
		{
			long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num >= HODCKBLKPNL.EFEEKGFGNAF() && num < HODCKBLKPNL.COCEFBFAFOA())
			{
				Singleton<JEJFJPOIEMN>.Instance.GCNFJGKLMDE(KDABBICNPDJ);
			}
			LFEJAICLDNI = LKPKEOCIFAI.APBJCIINAHP.GetDataById(JGCHJNDCACB);
			if (LFEJAICLDNI != null)
			{
				Singleton<FBMILMFLJFI>.Instance.BMKOEBPEOPK(EOOJECNCONI);
				PDBODOOLDOD.text = JPKBLHJDOAI.MEKONCAOKFG(LFEJAICLDNI.LOFOELMBDBM);
				IFAJHKBKGHB.text = JPKBLHJDOAI.MEKONCAOKFG(LFEJAICLDNI.CKDEHPPKOEB);
				SuperGridScrollerController cMKMNMPAKDE = CMKMNMPAKDE;
				cMKMNMPAKDE.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(cMKMNMPAKDE.FNDPOPNPFMI, new Action<LoopGridViewItem>(KFPHNKPNIPP));
				SuperGridScrollerController cMKMNMPAKDE2 = CMKMNMPAKDE;
				cMKMNMPAKDE2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(cMKMNMPAKDE2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(IBKHNIKNMJB));
				JMIMJLGFKGJ();
				Singleton<JEJFJPOIEMN>.Instance.PNPOAHMHDCN(KDABBICNPDJ);
			}
		}
	}

	private void AHEMMGNCEFL(JNMBHAFBECB OIAPNLFMIFI)
	{
		if (NKBCKFJKFLG != null)
		{
			NKBCKFJKFLG.KBHKCIHMBBK(GFDABLKFBKG: false);
		}
		OIAPNLFMIFI.KBHKCIHMBBK(GFDABLKFBKG: true);
		NKBCKFJKFLG = OIAPNLFMIFI;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (Time.time - BILAIJGNGMJ < 1f)
		{
			return;
		}
		BILAIJGNGMJ = Time.time;
		foreach (LoopGridViewItem item in CMKMNMPAKDE.MPMPDFCPKKC())
		{
			(item.DMLAAAJAFLL as JNMBHAFBECB).LKOLLIOIEBI();
		}
		KEBGBDJEGAA();
	}

	private void EOJNJLCPAOP(GameObject PJIBLJBPEAO)
	{
		if (EEFINGNHPMO && NFHPAGIPMBA)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UITpsShootChallengeRewardsDialog, new LOKCDEJAJCN.KBCAPCEDHKG(ODOFBGJCOIF, LFEJAICLDNI.OLJNLKIMMFB));
		}
	}

	private void FHPCJAPEFHA(int JFDBEBMJNEE, uint NAJIIMOICOE)
	{
		JDEJGEBKFBD = NAJIIMOICOE;
		ECBFEHIABAI dataById = LKPKEOCIFAI.DJGPGMNNKOB.GetDataById(NAJIIMOICOE);
		if (dataById == null)
		{
			return;
		}
		NKLOIHCAJOG?.JIPEOGLNGFO(dataById.IOHOKFDEBHD);
		JDHONFBEKIM.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.GFMKHIGMOAG);
		GBFOHBFDIOM.sprite = LAAOOEIGHKJ.CBCCOEEJCOB(dataById.KOEOHACHIOF);
		if (!string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(dataById.JCIJEAJNNFF)))
		{
			FGKEJBJMIIK.KJKHOEOBEPE(JLDANEKNAAH: true);
			HNPOOLFOFLJ.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.JCIJEAJNNFF);
		}
		else
		{
			FGKEJBJMIIK.KJKHOEOBEPE(JLDANEKNAAH: false);
			HNPOOLFOFLJ.text = "";
		}
		DBGJKIFKAFD.KJKHOEOBEPE(dataById.PAPJDGEPNMB == 2);
		AEAEMNGPIFA.text = dataById.NHFCKBIMINK.EFBNCCHMFCE;
		BHKLLPIIAPP dataById2 = LKPKEOCIFAI.CCFKBFJIOGG.GetDataById(dataById.BELBBODPENA);
		if (dataById2.BJHIGAPDGBP.Count >= 4)
		{
			List<LCEEHEILKCH> list = new List<LCEEHEILKCH>();
			for (int i = 0; i < 4; i++)
			{
				LCEEHEILKCH dataById3 = LKPKEOCIFAI.NFAOEKGKGCA.GetDataById(dataById2.BJHIGAPDGBP[i]);
				list.Add(dataById3);
			}
			list.Sort((LCEEHEILKCH a, LCEEHEILKCH b) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid field token*/;
			});
			MBDILMMLNHD.text = JPKBLHJDOAI.MEKONCAOKFG(list.get_Item(0).NJLPJEPKELD);
			DDMNFKHGCPJ.text = JPKBLHJDOAI.MEKONCAOKFG(list.get_Item(1).NJLPJEPKELD);
			EHGFKIENAKF.text = JPKBLHJDOAI.MEKONCAOKFG(list.get_Item(2).NJLPJEPKELD);
			EMPLIKMJILL.text = JPKBLHJDOAI.MEKONCAOKFG(list.get_Item(3).NJLPJEPKELD);
		}
		LPAOCGMMMPE.KJKHOEOBEPE(JLDANEKNAAH: false);
		foreach (OBFJLFIHCGJ item in MFHOJJIEAGN)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int num = 0; num < dataById.HHMNMMHHNJI.Count; num++)
		{
			OBFJLFIHCGJ oBFJLFIHCGJ;
			if (num > MFHOJJIEAGN.Count - 1)
			{
				oBFJLFIHCGJ = new OBFJLFIHCGJ(MGNGNHKPHDN.GHHMGPGKEBD());
				MFHOJJIEAGN.Add(oBFJLFIHCGJ);
			}
			else
			{
				oBFJLFIHCGJ = MFHOJJIEAGN.get_Item(num);
			}
			oBFJLFIHCGJ.AGHHMENBCAK(IDJOLHPECMD: true);
			oBFJLFIHCGJ.PPFDFJFDPGF(dataById.HHMNMMHHNJI[num], (uint id) =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UITpsShootEnemyInfoDialog, new DMJPFJGPGKH.JBEOIFJDKKK(id));
			});
		}
		ECHCLNNOGBC(JFDBEBMJNEE, NAJIIMOICOE);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		foreach (LoopGridViewItem item in CMKMNMPAKDE.MPMPDFCPKKC())
		{
			(item.DMLAAAJAFLL as JNMBHAFBECB).LKOLLIOIEBI();
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		NGGCEAGEANB = true;
		Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.MiniGameTpsShootShow);
	}

	private void ECHCLNNOGBC(int JFDBEBMJNEE, uint NAJIIMOICOE)
	{
		List<string> list = Singleton<JEJFJPOIEMN>.Instance.MIEBEFNFFNJ(NAJIIMOICOE);
		if (list.Count <= 0)
		{
			FOCFJHAFIMD.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		FOCFJHAFIMD.KJKHOEOBEPE(JLDANEKNAAH: true);
		BAMBFKHDJBE.PNIJEOPHBEE();
		foreach (string item in list)
		{
			new HCFPIAHNLKM(BAMBFKHDJBE.DADLGCOOECC()).PKBKGFGNFBL(item, Singleton<JEJFJPOIEMN>.Instance.FNHILKKAINB(NAJIIMOICOE));
		}
	}

	private void EOOJECNCONI(IMHOCDOPHBO BPNAMLNEDMJ)
	{
		EEFINGNHPMO = true;
		NKLOIHCAJOG = Singleton<FBMILMFLJFI>.Instance.PBEGCNEAAEB();
		if (EEFINGNHPMO && NFHPAGIPMBA)
		{
			GJNAKFKEFJK();
			if (NGGCEAGEANB)
			{
				LoggerHelper.Info("界面已经完全打开，场景才加载完毕，直接显示场景");
				Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.MiniGameTpsShootShow);
			}
		}
	}
}
