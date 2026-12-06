using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KJENFMDMCBJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class HHJGKOMGPAM
	{
		[CompilerGenerated]
		private uint LDJFAEKGMKO__BackingField;

		[CompilerGenerated]
		private int LCEGIEOJIAJ__BackingField;

		[CompilerGenerated]
		private uint GFCOBKJGGLL__BackingField;

		public uint OPDLOFANENP
		{
			[CompilerGenerated]
			get
			{
				return LDJFAEKGMKO__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				LDJFAEKGMKO__BackingField = value;
			}
		}

		public int JGHGDIKNMMP
		{
			[CompilerGenerated]
			get
			{
				return LCEGIEOJIAJ__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				LCEGIEOJIAJ__BackingField = value;
			}
		}

		public uint PFINJNBFBFG
		{
			[CompilerGenerated]
			get
			{
				return GFCOBKJGGLL__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				GFCOBKJGGLL__BackingField = value;
			}
		}

		public HHJGKOMGPAM(uint BOMMPOGHGMC, uint OAENJCJJELG)
		{
			OPDLOFANENP = BOMMPOGHGMC;
			JGHGDIKNMMP = -1;
			PFINJNBFBFG = OAENJCJJELG;
		}

		public HHJGKOMGPAM(uint BOMMPOGHGMC, int JFGJBOGNEBB)
		{
			OPDLOFANENP = BOMMPOGHGMC;
			JGHGDIKNMMP = JFGJBOGNEBB;
		}
	}

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild GJAKECGOPBM;

	private RectTransform OHKMBHIGNEL;

	private Animator EOBHELMIIEL;

	private Button NMLEDDFACCG;

	private FIIHKPPPKLA LLKBPDMLDIB;

	private readonly List<FDEMHHCKPBN> GBLGNOBFEOG = new List<FDEMHHCKPBN>();

	private readonly Dictionary<uint, DDKNFGAHKCM> NBFAOCNCIHC = new Dictionary<uint, DDKNFGAHKCM>();

	private int NOJFJBHLKJJ = -1;

	private int MPCJCJHCFDP = -1;

	private static readonly int NIALDPJJEFC = Animator.StringToHash("Tab_FadeIn");

	private HHJGKOMGPAM ADDKIFNONCJ;

	private bool FFKFONAMEED;

	private float BILAIJGNGMJ;

	private void CKGMOFFJJEG()
	{
		bool eCACABAAFDJ = AFBFEMPAPAM();
		NMLEDDFACCG.transform.parent.parent.gameObject.BOCNBCKMHOI(eCACABAAFDJ);
	}

	protected override void BLCJCOKPOPD()
	{
		base.BLCJCOKPOPD();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		PGJLKFMEOEN()?.CADMIGPKNIM();
		foreach (FDEMHHCKPBN item in GBLGNOBFEOG)
		{
			item.OOBMAFNFHCM();
		}
		CKGMOFFJJEG();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		PGJLKFMEOEN()?.HEKGDJBHLCE();
		foreach (FDEMHHCKPBN item in GBLGNOBFEOG)
		{
			item.OOBMAFNFHCM();
		}
		CKGMOFFJJEG();
	}

	private DDKNFGAHKCM PGJLKFMEOEN()
	{
		if (0 <= MPCJCJHCFDP && MPCJCJHCFDP < GBLGNOBFEOG.Count)
		{
			FDEMHHCKPBN fDEMHHCKPBN = GBLGNOBFEOG.get_Item(MPCJCJHCFDP);
			foreach (DDKNFGAHKCM value in NBFAOCNCIHC.Values)
			{
				if (value != null && fDEMHHCKPBN.LKOFFGEAJNJ == value.LKOFFGEAJNJ)
				{
					return value;
				}
			}
		}
		return null;
	}

	protected override void CGECMKLPJAO()
	{
		base.CGECMKLPJAO();
		PGJLKFMEOEN()?.OOBMAFNFHCM();
		foreach (FDEMHHCKPBN item in GBLGNOBFEOG)
		{
			item.OOBMAFNFHCM();
		}
		CKGMOFFJJEG();
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
	}

	private void KEBGBDJEGAA()
	{
		if (LLKBPDMLDIB != null)
		{
			long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if ((num < LLKBPDMLDIB.EFEEKGFGNAF() || num >= LLKBPDMLDIB.COCEFBFAFOA()) && !FFKFONAMEED)
			{
				FFKFONAMEED = true;
				Singleton<FDBHFFLALCK>.Instance.ONFBCPBJIOB();
			}
		}
	}

	private void AEEILKBIADE(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private bool IHCCBBPKKLG()
	{
		return Singleton<MGAKAMGODCN>.Instance.GCBGJNMEKEH(ADDKIFNONCJ.PFINJNBFBFG, () =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		});
	}

	private async void LEJHHDNCMEE(GameObject PJIBLJBPEAO)
	{
		if (IHCCBBPKKLG())
		{
			return;
		}
		List<uint> list = new List<uint>();
		foreach (FDEMHHCKPBN item in GBLGNOBFEOG)
		{
			foreach (KBNGIGGAEGA item2 in item.CNDPJHFKPMO)
			{
				bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityMainTask, item2.IHCHOJFOAAJ);
				if (!Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityMainTask, item2.IHCHOJFOAAJ) & flag)
				{
					list.Add(item2.IHCHOJFOAAJ);
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		DLODMMBEMDK(NGADOECMJMP: false);
		(DAABGJAHEON, OOBABDMOAKP) tuple = await OGOCIJPIFPC.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityMainTask, list, CancellationToken.None);
		DLODMMBEMDK(NGADOECMJMP: true);
		if (tuple.Item2 == OOBABDMOAKP.Success)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
			{
				CGECMKLPJAO();
				PGJLKFMEOEN()?.HCGEOCMKBIB();
			}, EGNEOBEKBEO: true);
			await Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ).LFCIBIJEMJO(CancellationToken.None);
		}
	}

	[CompilerGenerated]
	private void NEFKECGNJNJ()
	{
		CGECMKLPJAO();
		PGJLKFMEOEN()?.HCGEOCMKBIB();
	}

	private void ICPEJHOIGPA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB2*/;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (!(MMCIMBBDCPD.CEGOMBCLFEM is HHJGKOMGPAM hHJGKOMGPAM))
		{
			return;
		}
		if (hHJGKOMGPAM.JGHGDIKNMMP <= 0)
		{
			for (int i = 0; i < GBLGNOBFEOG.Count; i++)
			{
				if (GBLGNOBFEOG.get_Item(i).IAGAECGAJEH())
				{
					HGDMGHEDPJO(GBLGNOBFEOG.get_Item(i).LKOFFGEAJNJ);
					break;
				}
			}
			if (MPCJCJHCFDP == -1)
			{
				BMFCNNGCNIO(0);
			}
		}
		else
		{
			HGDMGHEDPJO(hHJGKOMGPAM.OPDLOFANENP);
		}
		CKGMOFFJJEG();
	}

	protected override void FALCDMCOLAO()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(6009u, ICPEJHOIGPA);
		NOJFJBHLKJJ = -1;
		MPCJCJHCFDP = -1;
		foreach (FDEMHHCKPBN item in GBLGNOBFEOG)
		{
			item?.GCOIBHGFMOC();
		}
		GBLGNOBFEOG.Clear();
		foreach (DDKNFGAHKCM value in NBFAOCNCIHC.Values)
		{
			value?.BNMIMODLHDJ();
		}
		base.FALCDMCOLAO();
		foreach (DDKNFGAHKCM value2 in NBFAOCNCIHC.Values)
		{
			value2?.GCOIBHGFMOC();
		}
		NBFAOCNCIHC.Clear();
	}

	private bool AFBFEMPAPAM()
	{
		foreach (FDEMHHCKPBN item in GBLGNOBFEOG)
		{
			foreach (KBNGIGGAEGA item2 in item.CNDPJHFKPMO)
			{
				bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityMainTask, item2.IHCHOJFOAAJ);
				if (!Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityMainTask, item2.IHCHOJFOAAJ) & flag)
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		NLHEFBAELJH = component.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = component.GMBACJEEACH<Button>("mBtn_BtnHome");
		GJAKECGOPBM = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpLeftTabList");
		OHKMBHIGNEL = component.GMBACJEEACH<RectTransform>("mTrans_GrpRight");
		EOBHELMIIEL = component.GMBACJEEACH<Animator>("mAnimator");
		NMLEDDFACCG = component.GMBACJEEACH<Button>("mBtn_BtnReceive");
	}

	private FDEMHHCKPBN EONHCIPILME()
	{
		if (0 <= MPCJCJHCFDP && MPCJCJHCFDP < GBLGNOBFEOG.Count)
		{
			return GBLGNOBFEOG.get_Item(MPCJCJHCFDP);
		}
		return null;
	}

	private async void MGPDMFFONFD()
	{
		if (0 <= NOJFJBHLKJJ && NOJFJBHLKJJ < GBLGNOBFEOG.Count)
		{
			uint num = GBLGNOBFEOG.get_Item(NOJFJBHLKJJ).LKOFFGEAJNJ;
			if (!NBFAOCNCIHC.ContainsKey(num))
			{
				NBFAOCNCIHC.set_Item(num, FADMJPNILCO(num));
			}
			DDKNFGAHKCM dDKNFGAHKCM = NBFAOCNCIHC.get_Item(num);
			if (dDKNFGAHKCM != null)
			{
				await dDKNFGAHKCM.BNMIMODLHDJ();
			}
		}
		if (0 <= MPCJCJHCFDP && MPCJCJHCFDP < GBLGNOBFEOG.Count)
		{
			uint num2 = GBLGNOBFEOG.get_Item(MPCJCJHCFDP).LKOFFGEAJNJ;
			if (!NBFAOCNCIHC.ContainsKey(num2))
			{
				NBFAOCNCIHC.set_Item(num2, FADMJPNILCO(num2));
			}
			DDKNFGAHKCM dDKNFGAHKCM2 = NBFAOCNCIHC.get_Item(num2);
			if (dDKNFGAHKCM2 != null)
			{
				await dDKNFGAHKCM2.FJCKNDEFDKB();
			}
		}
	}

	private void EHEOPLEONKE()
	{
		EOBHELMIIEL.SetTrigger(NIALDPJJEFC);
		MGPDMFFONFD();
		CKGMOFFJJEG();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		PGJLKFMEOEN()?.Update();
		if (!(Time.time - BILAIJGNGMJ < 1f))
		{
			BILAIJGNGMJ = Time.time;
			KEBGBDJEGAA();
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = OONPCFFJLGJ;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = AEEILKBIADE;
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = LEJHHDNCMEE;
		Singleton<MessageSystemEx>.Instance.AddListener(6009u, ICPEJHOIGPA);
		ADDKIFNONCJ = MMCIMBBDCPD.CEGOMBCLFEM as HHJGKOMGPAM;
		if (ADDKIFNONCJ == null)
		{
			return;
		}
		uint bOMMPOGHGMC = ADDKIFNONCJ.OPDLOFANENP;
		if (ADDKIFNONCJ.PFINJNBFBFG != 0)
		{
			LLKBPDMLDIB = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(ADDKIFNONCJ.PFINJNBFBFG);
		}
		Dictionary<uint, List<KBNGIGGAEGA>> dictionary = HCLJNIBFKHP(bOMMPOGHGMC);
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, List<KBNGIGGAEGA>> item in dictionary)
		{
			FDEMHHCKPBN fDEMHHCKPBN = new FDEMHHCKPBN(GJAKECGOPBM.AGKMMNILDEP());
			fDEMHHCKPBN.FCHGPGONDMM(KGLHBNLBMMA: true);
			fDEMHHCKPBN.PKBKGFGNFBL(item);
			fDEMHHCKPBN.KFEHMMKEJLO(BMFCNNGCNIO);
			fDEMHHCKPBN.OOBMAFNFHCM();
			GBLGNOBFEOG.Add(fDEMHHCKPBN);
		}
	}

	private void OONPCFFJLGJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void HGDMGHEDPJO(uint BOMMPOGHGMC)
	{
		foreach (FDEMHHCKPBN item in GBLGNOBFEOG)
		{
			if (item.LKOFFGEAJNJ == BOMMPOGHGMC)
			{
				BMFCNNGCNIO(item);
				return;
			}
		}
		BMFCNNGCNIO(0);
	}

	private Dictionary<uint, List<KBNGIGGAEGA>> HCLJNIBFKHP(uint BOMMPOGHGMC)
	{
		return Singleton<MGAKAMGODCN>.Instance.CDMEOKNKGAA(BOMMPOGHGMC);
	}

	private void BMFCNNGCNIO(int OFIODIIEEBC)
	{
		if (IHCCBBPKKLG())
		{
			return;
		}
		if (MPCJCJHCFDP == OFIODIIEEBC)
		{
			LoggerHelper.Error("尝试选中已选中的Tab!!");
		}
		else if (OFIODIIEEBC >= 0 && OFIODIIEEBC < GBLGNOBFEOG.Count)
		{
			NOJFJBHLKJJ = MPCJCJHCFDP;
			MPCJCJHCFDP = OFIODIIEEBC;
			if (0 <= NOJFJBHLKJJ && NOJFJBHLKJJ < GBLGNOBFEOG.Count)
			{
				GBLGNOBFEOG.get_Item(NOJFJBHLKJJ)?.LJIFGCCBABD(NGADOECMJMP: true);
			}
			GBLGNOBFEOG.get_Item(MPCJCJHCFDP)?.LJIFGCCBABD(NGADOECMJMP: false);
			EHEOPLEONKE();
		}
	}

	private DDKNFGAHKCM FADMJPNILCO(uint JIHAHEADMBM)
	{
		FDEMHHCKPBN fDEMHHCKPBN = EONHCIPILME();
		return new DDKNFGAHKCM(OHKMBHIGNEL, this, JIHAHEADMBM, fDEMHHCKPBN.CNDPJHFKPMO, ADDKIFNONCJ.PFINJNBFBFG);
	}

	public KJENFMDMCBJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void BMFCNNGCNIO(NMLFELCLBME LGIKPHFEPON)
	{
		int oFIODIIEEBC = GBLGNOBFEOG.IndexOf(LGIKPHFEPON as FDEMHHCKPBN);
		BMFCNNGCNIO(oFIODIIEEBC);
	}
}
