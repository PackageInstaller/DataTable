using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UI._3DModel.FacilityBarrack;
using UnityEngine;
using UnityEngine.UI;

public static class PJOKPBJCEIJ
{
	public class CHFCCNAHALI
	{
		public const string PBLCMECIMOO = "BarrackEntrance";

		public const string JJAOFFHOLDP = "BarrackIdle";

		public const string FKIBJIACMLA = "battleIdle";

		public const string OKHHPCNMIAC = "reload";

		public const string EMNLLAOGOCG = "BarrackUpgradeEnding";

		public CHFCCNAHALI()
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

	public enum NEKNMNMDMGF
	{
		None = 0,
		UIChrOverviewPanel = 1,
		UIChrStageUpPanel = 5,
		UIChrTalentPanel = 7
	}

	public enum IBHEFAGGOHF
	{
		None,
		UIChrOverview,
		UIChrBattlePass,
		UIChrBattlePassCollection,
		UIGachaPreview,
		UIBpClothes,
		UIShopClothes,
		UIClothesPreview
	}

	public enum ACBBDGALEKH
	{
		None,
		Level,
		Rank,
		Time,
		Fight
	}

	public enum MCNOKMMFJDI
	{
		None = 0,
		LevelUp = 1,
		Equip = 3,
		Weapon = 4,
		Upgrade = 5,
		GunTalent = 6
	}

	public enum ELLHDKLOAAF
	{
		Gun = 1,
		Weapon,
		Robot
	}

	public static class FGPHNHMOBJD
	{
		public static uint HOIDOONBHGG = 3u;

		public static bool FDBFDGGMCBG = true;
	}

	public static class LHKOLGNOAML
	{
		public const string DLKHDPHKFON = "Base";

		public const string CIFDJCMANBH = "Shot";

		public const string HHCCPINIOMA = "Weapon";

		public const string IILDEKHNLHG = "WeaponToucher";
	}

	[CompilerGenerated]
	private sealed class LNPFLDNECEM
	{
		public ButtonEventTriggerListener.KLCLKGNOJHB onClick;

		internal void AOIMNNEBINC()
		{
			MHCKECCEIAH.DCCGIKDBLPO(HGGFHMAPNLB).onClick = onClick;
		}

		public LNPFLDNECEM()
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
	private sealed class EJDOCAFNCNO
	{
		public bool enable;

		internal void EJDKFPOICLH()
		{
			INMBDPJFNHM(enable);
		}

		public EJDOCAFNCNO()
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
	private sealed class BBAAJGPKPJO
	{
		public bool boolean;

		public BBAAJGPKPJO()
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

		internal void KFJDKDLFGJE()
		{
			if (boolean && !EGAPBFEBONE.activeSelf)
			{
				EGAPBFEBONE.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			if (boolean)
			{
				if (Singleton<KPAPOJAFCEN>.Instance.KJAILMABJBC)
				{
					EGAPBFEBONE.transform.localPosition = new Vector3(0.08f, -0.05f, -0.64f);
				}
				else
				{
					EGAPBFEBONE.transform.localPosition = Vector3.zero;
				}
				JDGEMDKBJJO.ResetTrigger(JFDGPGHLCKL);
				JDGEMDKBJJO.SetTrigger(EKPALGJNNIE);
			}
			else
			{
				JDGEMDKBJJO.ResetTrigger(EKPALGJNNIE);
				JDGEMDKBJJO.SetTrigger(JFDGPGHLCKL);
			}
			CNHLNJNMCAF.enabled = boolean;
			HGGFHMAPNLB.interactable = boolean;
			GLOIPGMCIBO();
		}
	}

	public static GameObject EGAPBFEBONE;

	public static Animator JDGEMDKBJJO;

	public static Collider CNHLNJNMCAF;

	public static GFButton HGGFHMAPNLB;

	public static GameObject FLJMKJPOBBE;

	public static GameObject MAHAGCHIGIG;

	private static bool CEGLHPJPGDC;

	private static readonly int EKPALGJNNIE = Animator.StringToHash("FadeIn");

	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	public static int MJCINGMGNKB = 0;

	public static IBHEFAGGOHF PIHBFKGNJDB;

	public static bool MGJHPBMEPGL = false;

	public static BBBNMHJHDJO HLGMCHMKPIC = BBBNMHJHDJO.Base;

	public static PAKFDMOIIFN BAHDIBOHMNH = null;

	public static bool BDENFMLDEAM = false;

	public static bool OBDEIJNDKIC = true;

	public static bool EMLLKGHJHNN = false;

	public static uint KDNNEGKAPKC = 0u;

	private static NEKNMNMDMGF DOJNHENNONI = NEKNMNMDMGF.None;

	public static IBHEFAGGOHF KHILNDFEODD = IBHEFAGGOHF.None;

	private static uint MONKPOHPFKJ = 0u;

	public static List<CDHMOFHEFIH> IPFEPJABNBB = new List<CDHMOFHEFIH>();

	public static uint MHPFKINPIDN = 0u;

	public const string KNCLEBKOOPF = "<color=#333333>{0}</color>/{1}";

	public const string LIDGELOFHOO = "<color=#FF5E41>{0}</color>/{1}";

	public const string PEHLMFIMFMB = "SortType";

	public static List<List<string>> GBPPEPBMADG = new List<List<string>>
	{
		new List<string> { "level", "rank", "id" },
		new List<string> { "rank", "level", "id" },
		new List<string> { "getTime", "uuid", "id" },
		new List<string> { "fightingCapacity", "rank", "level", "id" }
	};

	public static List<string> FDJACDMNNII = new List<string> { "LevelUp", "Equip", "Weapon", "Upgrade" };

	public static List<string> ONOLBLDGNIJ = new List<string> { "pow", "max_hp", "shield_armor", "crit_mult", "max_will_value" };

	public static List<uint> OFLGFGCLOGE = new List<uint> { 101001u, 101002u, 101003u, 101007u };

	public static uint AFNCPJFDAOP = 0u;

	public static bool FFNEGJMKDPD = false;

	public static uint CEODOBPNNNB = 0u;

	public static bool GLNKDNMBJPN = false;

	public static uint CJBEEFOKOJB = 0u;

	private static event Action IHDHKFNCJLF;

	public static bool GAPOGDHBFJD(uint GLMHFKJLMDP)
	{
		return PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "WatchedLevelUpTimeline" + GLMHFKJLMDP, 0) != 1;
	}

	public static void GLOIPGMCIBO()
	{
		if (!MLJOHKOJMCL() && !(FLJMKJPOBBE == null) && !HNPDKPBBNJF.HKAJBNMPFNJ(FLJMKJPOBBE) && FLJMKJPOBBE != null)
		{
			bool flag = Singleton<AOBGNMCNGKP>.Instance.NJDMPAIDLJC();
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
			bool flag2 = mCCHHLJGDBF != null && mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 1304;
			bool flag3 = FNNMFMEDHIM() == IBHEFAGGOHF.UIChrOverview;
			FLJMKJPOBBE.KJKHOEOBEPE(flag & flag2 & flag3);
		}
	}

	public static void DIOKCGDFONC()
	{
		AFNCPJFDAOP = 0u;
		FFNEGJMKDPD = false;
		CEODOBPNNNB = 0u;
		GLNKDNMBJPN = false;
		CJBEEFOKOJB = 0u;
	}

	public static void HEKCPCGLJCE(double FFEENLBCEIF)
	{
		if (MLJOHKOJMCL())
		{
			LBCCHJIBHDH();
			return;
		}
		Vector3 position = EGAPBFEBONE.transform.position;
		position = new Vector3(position.x, (float)FFEENLBCEIF, position.z);
		EGAPBFEBONE.transform.position = position;
	}

	public static IBHEFAGGOHF FNNMFMEDHIM()
	{
		return KHILNDFEODD;
	}

	public static void INMBDPJFNHM(bool NMBFAHLNFFF)
	{
		EJDOCAFNCNO CS_0024_003C_003E8__locals6 = new EJDOCAFNCNO();
		CS_0024_003C_003E8__locals6.enable = NMBFAHLNFFF;
		if (MLJOHKOJMCL())
		{
			LBCCHJIBHDH(() =>
			{
				INMBDPJFNHM(CS_0024_003C_003E8__locals6.enable);
			});
			return;
		}
		if (CS_0024_003C_003E8__locals6.enable && !EGAPBFEBONE.activeSelf)
		{
			EGAPBFEBONE.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		if (CS_0024_003C_003E8__locals6.enable)
		{
			JDGEMDKBJJO.ResetTrigger(JFDGPGHLCKL);
			JDGEMDKBJJO.SetTrigger(EKPALGJNNIE);
		}
		else
		{
			JDGEMDKBJJO.ResetTrigger(EKPALGJNNIE);
			JDGEMDKBJJO.SetTrigger(JFDGPGHLCKL);
		}
		CNHLNJNMCAF.enabled = CS_0024_003C_003E8__locals6.enable;
		HGGFHMAPNLB.interactable = CS_0024_003C_003E8__locals6.enable;
	}

	public static bool FPDPDEMMJGB(uint GLMHFKJLMDP)
	{
		string text = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK;
		return PlayerPrefs.GetInt(text + "TodayWatchedBreakTimeline" + GLMHFKJLMDP + NJLJGIPKOMP.POMNGDNBGBD(), 0) != 1;
	}

	public static void IJFOAOBAPDC(uint GLMHFKJLMDP)
	{
		string text = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK;
		PlayerPrefs.SetInt(text + "TodayWatchedLevelUpTimeline" + GLMHFKJLMDP + NJLJGIPKOMP.POMNGDNBGBD(), 1);
	}

	public static void ICDKOAKFLGO(IBHEFAGGOHF BAHMLNBGDEE)
	{
		KHILNDFEODD = BAHMLNBGDEE;
	}

	public static void AGLCFCFLHEA(bool HAGLNLAFGNA = false)
	{
		BBAAJGPKPJO CS_0024_003C_003E8__locals6 = new BBAAJGPKPJO();
		CS_0024_003C_003E8__locals6.boolean = HAGLNLAFGNA;
		if (MLJOHKOJMCL())
		{
			LBCCHJIBHDH(() =>
			{
				if (CS_0024_003C_003E8__locals6.boolean && !EGAPBFEBONE.activeSelf)
				{
					EGAPBFEBONE.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
				if (CS_0024_003C_003E8__locals6.boolean)
				{
					if (Singleton<KPAPOJAFCEN>.Instance.KJAILMABJBC)
					{
						EGAPBFEBONE.transform.localPosition = new Vector3(0.08f, -0.05f, -0.64f);
					}
					else
					{
						EGAPBFEBONE.transform.localPosition = Vector3.zero;
					}
					JDGEMDKBJJO.ResetTrigger(JFDGPGHLCKL);
					JDGEMDKBJJO.SetTrigger(EKPALGJNNIE);
				}
				else
				{
					JDGEMDKBJJO.ResetTrigger(EKPALGJNNIE);
					JDGEMDKBJJO.SetTrigger(JFDGPGHLCKL);
				}
				CNHLNJNMCAF.enabled = CS_0024_003C_003E8__locals6.boolean;
				HGGFHMAPNLB.interactable = CS_0024_003C_003E8__locals6.boolean;
				GLOIPGMCIBO();
			});
		}
		else
		{
			CS_0024_003C_003E8__locals6.KFJDKDLFGJE();
		}
	}

	public static void MALHJEFLLIA(uint GLMHFKJLMDP)
	{
		string text = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK;
		PlayerPrefs.SetInt(text + "TodayWatchedBreakTimeline" + GLMHFKJLMDP + NJLJGIPKOMP.POMNGDNBGBD(), 1);
	}

	public static void COJICCMNOAF(ButtonEventTriggerListener.KLCLKGNOJHB FAPMMFAGJFE)
	{
		LNPFLDNECEM CS_0024_003C_003E8__locals3 = new LNPFLDNECEM();
		CS_0024_003C_003E8__locals3.onClick = FAPMMFAGJFE;
		if (MLJOHKOJMCL())
		{
			LBCCHJIBHDH(() =>
			{
				MHCKECCEIAH.DCCGIKDBLPO(HGGFHMAPNLB).onClick = CS_0024_003C_003E8__locals3.onClick;
			});
		}
		else
		{
			MHCKECCEIAH.DCCGIKDBLPO(HGGFHMAPNLB).onClick = CS_0024_003C_003E8__locals3.onClick;
		}
	}

	public static void CBFJGBPAGKE(NEKNMNMDMGF BAHMLNBGDEE = NEKNMNMDMGF.None)
	{
		DOJNHENNONI = BAHMLNBGDEE;
	}

	public static bool AAODPFINEII(uint GLMHFKJLMDP)
	{
		return PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "WatchedBreakTimeline" + GLMHFKJLMDP, 0) != 1;
	}

	private static void LBCCHJIBHDH(Action LBAIOLLNDDK = null)
	{
		if (!MLJOHKOJMCL())
		{
			LBAIOLLNDDK?.Invoke();
			return;
		}
		IHDHKFNCJLF += LBAIOLLNDDK;
		if (CEGLHPJPGDC)
		{
			return;
		}
		string oICLNGFHCKK = "ChrPowerUpPanelV3_Visual_Mesh";
		if (!(Singleton<KPAPOJAFCEN>.Instance.KFONEAKIICM != null))
		{
			return;
		}
		CEGLHPJPGDC = true;
		Singleton<JIHMNDGPNMF>.Instance.HPOHDPMNPBM(oICLNGFHCKK, (string str, UnityEngine.Object o, object userData) =>
		{
			EGAPBFEBONE = o as GameObject;
			if (!(EGAPBFEBONE == null))
			{
				CEGLHPJPGDC = false;
				EGAPBFEBONE.transform.MDCAEBBOIKK();
				GameObject gameObject = EGAPBFEBONE.transform.Find("GrpEffectNum/Root").gameObject;
				JDGEMDKBJJO = gameObject.GetComponent<Animator>();
				CNHLNJNMCAF = gameObject.GetComponent<Collider>();
				HGGFHMAPNLB = gameObject.GetComponent<GFButton>();
				FLJMKJPOBBE = gameObject.transform.Find("RedPoint").gameObject;
				FLJMKJPOBBE.KJKHOEOBEPE(JLDANEKNAAH: false);
				PIPDEMPLGPK(ECACABAAFDJ: false);
				IHDHKFNCJLF?.Invoke();
			}
		});
	}

	public static void BCFEMHBMJDO(string EFGBOBEHCGC)
	{
		Singleton<KPAPOJAFCEN>.Instance.BCFEMHBMJDO(EFGBOBEHCGC);
	}

	private static bool MLJOHKOJMCL()
	{
		if (!(EGAPBFEBONE == null))
		{
			return HNPDKPBBNJF.HKAJBNMPFNJ(EGAPBFEBONE);
		}
		return true;
	}

	public static void OCPMKKBEJGI(uint GLMHFKJLMDP)
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "WatchedLevelUpTimeline" + GLMHFKJLMDP, 1);
		IJFOAOBAPDC(GLMHFKJLMDP);
	}

	public static uint EGPIGDPAIKJ()
	{
		if (MONKPOHPFKJ == 0)
		{
			MONKPOHPFKJ = LKPKEOCIFAI.HJEOEEHIBHG.MONKPOHPFKJ;
		}
		return MONKPOHPFKJ;
	}

	public static bool ADNJNOPELKE(uint GLMHFKJLMDP)
	{
		string text = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK;
		return PlayerPrefs.GetInt(text + "TodayWatchedLevelUpTimeline" + GLMHFKJLMDP + NJLJGIPKOMP.POMNGDNBGBD(), 0) != 1;
	}

	public static NEKNMNMDMGF AEAHGPBICAB()
	{
		return DOJNHENNONI;
	}

	public static void FIIGFMKMLMK(BBBNMHJHDJO PPHILEEABNJ, bool HPMKKJHLDFO = true)
	{
		HLGMCHMKPIC = PPHILEEABNJ;
		BarrackCharacterCameraCtrl barrackCharacterCameraCtrl = Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF;
		if (null == barrackCharacterCameraCtrl)
		{
			LoggerHelper.Error("没有找到cameraCtrl");
			return;
		}
		switch (PPHILEEABNJ)
		{
		case BBBNMHJHDJO.Base:
			barrackCharacterCameraCtrl.PKMCADKMLAF(BBBNMHJHDJO.Base, HPMKKJHLDFO);
			break;
		case BBBNMHJHDJO.Shot:
		{
			BCFEMHBMJDO("battleIdle");
			barrackCharacterCameraCtrl.PKMCADKMLAF(BBBNMHJHDJO.Shot, HPMKKJHLDFO);
			KIBBHKACAFD kIBBHKACAFD = Singleton<KPAPOJAFCEN>.Instance.HAFOJLFGHPJ;
			if (kIBBHKACAFD == null || HNPDKPBBNJF.HKAJBNMPFNJ(kIBBHKACAFD) || HNPDKPBBNJF.HKAJBNMPFNJ(kIBBHKACAFD.PPJGFEAOAKE))
			{
				LoggerHelper.Error("当前模型为空!");
				break;
			}
			Transform transform = null;
			ModelBonesGroup component = kIBBHKACAFD.LLJMDMEOLKJ.GetComponent<ModelBonesGroup>();
			if (component != null)
			{
				transform = component.Head;
			}
			if (transform == null)
			{
				transform = kIBBHKACAFD.PPJGFEAOAKE.Find("Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Spine2/Bip001 Neck/Bip001 Head");
			}
			barrackCharacterCameraCtrl.MJAMBMGAOEK(transform);
			barrackCharacterCameraCtrl.MMHCBBMPCON(transform);
			break;
		}
		case BBBNMHJHDJO.Weapon:
			barrackCharacterCameraCtrl.PKMCADKMLAF(BBBNMHJHDJO.Weapon, HPMKKJHLDFO);
			break;
		case BBBNMHJHDJO.WeaponToucher:
			barrackCharacterCameraCtrl.PKMCADKMLAF(BBBNMHJHDJO.WeaponToucher, HPMKKJHLDFO);
			break;
		case BBBNMHJHDJO.StageUp:
			barrackCharacterCameraCtrl.PKMCADKMLAF(BBBNMHJHDJO.StageUp, HPMKKJHLDFO);
			break;
		case BBBNMHJHDJO.LookAt:
			barrackCharacterCameraCtrl.PKMCADKMLAF(BBBNMHJHDJO.LookAt, HPMKKJHLDFO);
			break;
		}
	}

	public static void CLNMLMOIBKC(uint GLMHFKJLMDP)
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "WatchedBreakTimeline" + GLMHFKJLMDP, 1);
		MALHJEFLLIA(GLMHFKJLMDP);
	}

	public static void PIPDEMPLGPK(bool ECACABAAFDJ)
	{
		if (!MLJOHKOJMCL())
		{
			EGAPBFEBONE.KJKHOEOBEPE(ECACABAAFDJ);
		}
	}
}
