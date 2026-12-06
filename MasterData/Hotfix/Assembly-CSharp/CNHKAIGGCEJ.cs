using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CNHKAIGGCEJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum PGGMAIIEBBB
	{
		None,
		SlotOne,
		SlotTwo,
		SlotThree,
		SlotFour
	}

	public enum BCFKPPDIGDJ
	{
		Weapon,
		TalentKey,
		RemouldPattern
	}

	public sealed class OMGKJKOIMBP
	{
		[CompilerGenerated]
		private readonly int BFCJLKNGKNL__BackingField;

		[CompilerGenerated]
		private readonly NDHMMAOAIGH DAAPMAFALPK__BackingField;

		[CompilerGenerated]
		private readonly BCFKPPDIGDJ HKNGHNIKBEA__BackingField;

		[CompilerGenerated]
		private readonly uint KBJKMABMGCE__BackingField;

		[CompilerGenerated]
		private int BNAOEAFCDDP__BackingField;

		[CompilerGenerated]
		private readonly CCLIEPEBJPB GNBDLNAHJJG__BackingField;

		[CompilerGenerated]
		private readonly JABKANNGELA BGKFOCGKDOG__BackingField;

		[CompilerGenerated]
		private readonly Action<JABKANNGELA> AIBEKKABMIL__BackingField;

		public int ENIGAALKHFC
		{
			[CompilerGenerated]
			get
			{
				return BFCJLKNGKNL__BackingField;
			}
		}

		public NDHMMAOAIGH NDHMMAOAIGH
		{
			[CompilerGenerated]
			get
			{
				return DAAPMAFALPK__BackingField;
			}
		}

		public BCFKPPDIGDJ OPGIMLIFBAO
		{
			[CompilerGenerated]
			get
			{
				return HKNGHNIKBEA__BackingField;
			}
		}

		public uint OMPKIALFHKL
		{
			[CompilerGenerated]
			get
			{
				return KBJKMABMGCE__BackingField;
			}
		}

		public int DLJNLGFJHMH
		{
			[CompilerGenerated]
			get
			{
				return BNAOEAFCDDP__BackingField;
			}
			[CompilerGenerated]
			set
			{
				BNAOEAFCDDP__BackingField = value;
			}
		}

		public CCLIEPEBJPB CCLIEPEBJPB
		{
			[CompilerGenerated]
			get
			{
				return GNBDLNAHJJG__BackingField;
			}
		}

		public JABKANNGELA JABKANNGELA
		{
			[CompilerGenerated]
			get
			{
				return BGKFOCGKDOG__BackingField;
			}
		}

		public Action<JABKANNGELA> NBAGEBHJDMB
		{
			[CompilerGenerated]
			get
			{
				return AIBEKKABMIL__BackingField;
			}
		}

		private NDHMMAOAIGH LFPIBAOJFDA(NDHMMAOAIGH JIKMODPDOFI)
		{
			if (JIKMODPDOFI == null)
			{
				return null;
			}
			NDHMMAOAIGH nDHMMAOAIGH = NDHMMAOAIGH.CFNAOEAFCEB(JIKMODPDOFI);
			List<ulong> collection = new List<ulong> { 0uL, 0uL, 0uL, 0uL };
			for (int i = 0; i < nDHMMAOAIGH.HKBCLHLLPBK(); i++)
			{
				JABKANNGELA jABKANNGELA = nDHMMAOAIGH.POAEDOKBCBL(i);
				uint num = Singleton<IPOOJMGOLIE>.Instance.HCEGCNDCCKC(jABKANNGELA.OMPKIALFHKL);
				uint num2 = Singleton<IPOOJMGOLIE>.Instance.LOLJLANAIAB(jABKANNGELA.OMPKIALFHKL);
				uint num3 = Singleton<IPOOJMGOLIE>.Instance.INFJEKFNNBM(jABKANNGELA.OMPKIALFHKL);
				uint num4 = IJNGNNBCAON.DBNMCIINBBO(jABKANNGELA.OMPKIALFHKL);
				if (jABKANNGELA.MGKEDNOCNOO.Count == 0)
				{
					jABKANNGELA.MGKEDNOCNOO.AddRange(collection);
				}
				if (jABKANNGELA.FEMLALMNGBI.Count == 0)
				{
					for (int j = 0; j < num; j++)
					{
						jABKANNGELA.FEMLALMNGBI.Add(0u);
					}
				}
				if (jABKANNGELA.CPODEKNMDLN.Count == 0)
				{
					for (int k = 0; k < num2; k++)
					{
						jABKANNGELA.CPODEKNMDLN.Add(0uL);
					}
				}
				if (jABKANNGELA.FNHBKLEJJNA.Count == 0)
				{
					for (int l = 0; l < num4; l++)
					{
						jABKANNGELA.FNHBKLEJJNA.Add(0uL);
					}
				}
				if (jABKANNGELA.KJBPEPEKGFL.Count == 0)
				{
					for (int m = 0; m < num3; m++)
					{
						jABKANNGELA.KJBPEPEKGFL.Add(0u);
					}
				}
			}
			return nDHMMAOAIGH;
		}

		public OMGKJKOIMBP(uint GLMHFKJLMDP, NDHMMAOAIGH JIKMODPDOFI, PGGMAIIEBBB NOJOGEHFPAF, Action<JABKANNGELA> AMLOPLENGAH)
		{
			DAAPMAFALPK__BackingField = LFPIBAOJFDA(JIKMODPDOFI);
			BGKFOCGKDOG__BackingField = NDHMMAOAIGH.DEHPDKDDMCN(GLMHFKJLMDP);
			GNBDLNAHJJG__BackingField = JCLHMLCIJGB();
			KBJKMABMGCE__BackingField = JABKANNGELA.OMPKIALFHKL;
			DLJNLGFJHMH = (int)NOJOGEHFPAF;
			HKNGHNIKBEA__BackingField = BCFKPPDIGDJ.Weapon;
			AIBEKKABMIL__BackingField = AMLOPLENGAH;
			BFCJLKNGKNL__BackingField = NDHMMAOAIGH.JGHOMMNALCB;
		}

		private CCLIEPEBJPB JCLHMLCIJGB()
		{
			CCLIEPEBJPB cCLIEPEBJPB = new CCLIEPEBJPB(Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(JABKANNGELA.PPPBHNNFAHA).LNFLJEKNLOI)
			{
				KOPEKKOAHAD = JABKANNGELA.OMPKIALFHKL
			};
			RepeatedField<ulong> repeatedField = new RepeatedField<ulong>();
			repeatedField.AddRange(JABKANNGELA.MGKEDNOCNOO);
			cCLIEPEBJPB.BNBJLPFBGNL(repeatedField);
			return cCLIEPEBJPB;
		}

		public OMGKJKOIMBP(uint GLMHFKJLMDP, NDHMMAOAIGH JIKMODPDOFI, BCFKPPDIGDJ BHOMIGKNIOK, Action<JABKANNGELA> AMLOPLENGAH)
		{
			DAAPMAFALPK__BackingField = LFPIBAOJFDA(JIKMODPDOFI);
			BGKFOCGKDOG__BackingField = NDHMMAOAIGH.DEHPDKDDMCN(GLMHFKJLMDP);
			GNBDLNAHJJG__BackingField = JCLHMLCIJGB();
			KBJKMABMGCE__BackingField = JABKANNGELA.OMPKIALFHKL;
			HKNGHNIKBEA__BackingField = BHOMIGKNIOK;
			AIBEKKABMIL__BackingField = AMLOPLENGAH;
			BFCJLKNGKNL__BackingField = NDHMMAOAIGH.JGHOMMNALCB;
		}
	}

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private RectTransform KFNGKILPOML;

	private RectTransform JDJHPIKOOJL;

	private ScrollListChild EHAMIKAPJOL;

	private Text AHOOLCCMHAM;

	private Image GIJIINIFICM;

	private Text GHKFPDKJFFK;

	private Text LPNMCANKKCB;

	private Image MEJMJDHDBHK;

	private Image ACGLNDDIGLP;

	private RectTransform KHLBPEAILBK;

	private readonly global::KHAAHMLILNE<global::ILIPKMFINDP<BCFKPPDIGDJ>, BCFKPPDIGDJ> MJPGHMECBDF = new global::KHAAHMLILNE<global::ILIPKMFINDP<BCFKPPDIGDJ>, BCFKPPDIGDJ>();

	private readonly global::KHALMBNHAMD<FCIOAMHJMGM, BCFKPPDIGDJ> EMFOPHCGEEF = new global::KHALMBNHAMD<FCIOAMHJMGM, BCFKPPDIGDJ>();

	private OMGKJKOIMBP ADDKIFNONCJ;

	private string IKAKADOMDPB = "Img_FormationNum_0";

	private string BEOJCDEIBNG = "Assets/_UI/UIRes/Sprites/GeneralUI/Icon_Formation_Character.png";

	private string BEDKMPFPAKC = "Assets/_UI/UIRes/Sprites/GeneralUI/Icon_Formation_Flag.png";

	public ulong KPAKELPOLML(ulong FJLPDJOIEAI)
	{
		if (!(EMFOPHCGEEF.MBIMCDNKBDI is GEGEDHLABGO gEGEDHLABGO))
		{
			return 0uL;
		}
		return gEGEDHLABGO.DPHAJDJMNJH(FJLPDJOIEAI);
	}

	private void MOLLKIGICAC()
	{
		JDJHPIKOOJL.KJKHOEOBEPE(ADDKIFNONCJ.OPGIMLIFBAO == BCFKPPDIGDJ.TalentKey);
		KFNGKILPOML.KJKHOEOBEPE(ADDKIFNONCJ.OPGIMLIFBAO == BCFKPPDIGDJ.Weapon);
		EHAMIKAPJOL.PNIJEOPHBEE();
		for (int i = 0; i < Enum.GetNames(typeof(BCFKPPDIGDJ)).Length; i++)
		{
			if (i != 2)
			{
				DELBLGMHMBL pKLEOMAJGNO = new DELBLGMHMBL(EHAMIKAPJOL.JBJILGPFMHJ() as RectTransform);
				MJPGHMECBDF.EFODBKIKGHK(pKLEOMAJGNO, (BCFKPPDIGDJ)i);
			}
		}
		MJPGHMECBDF.CPJBEGADIPP();
		MJPGHMECBDF.LFGFNNMLBCC(JANJCJEIHJC);
		EMFOPHCGEEF.LPJIKLHNGFA(HLMOECMBABF);
		MJPGHMECBDF.MLOGMAKDOEA(ADDKIFNONCJ.OPGIMLIFBAO);
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		MJPGHMECBDF.GCOIBHGFMOC();
		EMFOPHCGEEF.GCOIBHGFMOC();
		GDAFPBPJKPG.onClick.RemoveListener(NLDOADIGHNG);
	}

	private void CDLCMJOEGGL()
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(ADDKIFNONCJ.OMPKIALFHKL);
		if (dataById != null)
		{
			GHKFPDKJFFK.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		}
		if (ADDKIFNONCJ.ENIGAALKHFC < 0)
		{
			AHOOLCCMHAM.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			ACGLNDDIGLP.KJKHOEOBEPE(JLDANEKNAAH: false);
			KHLBPEAILBK.KJKHOEOBEPE(JLDANEKNAAH: true);
			LPNMCANKKCB.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(620032L).NHIJNFCHPLL.EFBNCCHMFCE;
		}
		else
		{
			ACGLNDDIGLP.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(BEDKMPFPAKC));
			ACGLNDDIGLP.KJKHOEOBEPE(JLDANEKNAAH: true);
			KHLBPEAILBK.KJKHOEOBEPE(JLDANEKNAAH: false);
			AHOOLCCMHAM.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			AHOOLCCMHAM.text = (ADDKIFNONCJ.ENIGAALKHFC + 1).ToString();
			LPNMCANKKCB.text = ADDKIFNONCJ.NDHMMAOAIGH.NHPNKOLHADO();
			Sprite iFECOKPIPNB = APCFNMEIDEM.AHPLGKIEBKA("Formation", IKAKADOMDPB + (ADDKIFNONCJ.ENIGAALKHFC + 1));
			MEJMJDHDBHK.NOKAKOLECDM(iFECOKPIPNB);
		}
		APCFNMEIDEM.PLDEMHHKIGI(GIJIINIFICM, "Avatar", ADDKIFNONCJ.OMPKIALFHKL);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		ADDKIFNONCJ = (OMGKJKOIMBP)MMCIMBBDCPD.CEGOMBCLFEM;
		CABFAEFNFJI();
		HBACGGGLJHI();
		MOLLKIGICAC();
		CDLCMJOEGGL();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KFNGKILPOML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Weapon");
		JDJHPIKOOJL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TalentSet");
		EHAMIKAPJOL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Top");
		AHOOLCCMHAM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TeamIndex");
		GIJIINIFICM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_GunIcon");
		GHKFPDKJFFK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GunName");
		LPNMCANKKCB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TeamName");
		MEJMJDHDBHK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_TeamIcon");
		ACGLNDDIGLP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_FlagIcon");
		KHLBPEAILBK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CommonIcon");
	}

	private FCIOAMHJMGM HLMOECMBABF(BCFKPPDIGDJ AABOOPELKBB)
	{
		return AABOOPELKBB switch
		{
			BCFKPPDIGDJ.Weapon => (FCIOAMHJMGM)new GEGEDHLABGO(KFNGKILPOML, ADDKIFNONCJ, this), 
			BCFKPPDIGDJ.TalentKey => new OELEMHEMAOK(JDJHPIKOOJL, ADDKIFNONCJ, this), 
			_ => null, 
		};
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		try
		{
			ADDKIFNONCJ.NBAGEBHJDMB?.Invoke(ADDKIFNONCJ.JABKANNGELA);
			MJPGHMECBDF.GCOIBHGFMOC();
			KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
	}

	private void NLDOADIGHNG()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		EMFOPHCGEEF.GCOIBHGFMOC();
	}

	private void JANJCJEIHJC(BCFKPPDIGDJ OMNBJDNCCBO, BCFKPPDIGDJ NPCCFMGCDCI)
	{
		EMFOPHCGEEF.CNDBBOIPNFJ(OMNBJDNCCBO, NPCCFMGCDCI);
		JDJHPIKOOJL.KJKHOEOBEPE(NPCCFMGCDCI == BCFKPPDIGDJ.TalentKey);
		KFNGKILPOML.KJKHOEOBEPE(NPCCFMGCDCI == BCFKPPDIGDJ.Weapon);
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		MOLLKIGICAC();
	}

	[CompilerGenerated]
	private void KHBLDAODIFG()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	public CNHKAIGGCEJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void HBACGGGLJHI()
	{
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, () =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		});
		GDAFPBPJKPG.ABKMCKCGHPF(NLDOADIGHNG);
	}

	public override void KOEBHNEGABE(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB, bool CEHPAIFMFEJ = false, bool HCBGDFJMKCK = false)
	{
		base.KOEBHNEGABE(CALAGKJPPDG, LCHDHKPOFMB, CEHPAIFMFEJ, HCBGDFJMKCK);
		MOLLKIGICAC();
	}

	protected override void HEKGDJBHLCE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (sbyte)checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
