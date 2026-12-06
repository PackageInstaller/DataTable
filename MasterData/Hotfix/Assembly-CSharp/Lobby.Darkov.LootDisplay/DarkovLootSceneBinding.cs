using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using UnityEngine;

namespace Lobby.Darkov.LootDisplay;

[DisallowMultipleComponent]
public sealed class DarkovLootSceneBinding : MonoBehaviour
{
	private sealed class GCJLFDJNHHA
	{
		[CompilerGenerated]
		private readonly int IPPEFBEFCNH__BackingField;

		[CompilerGenerated]
		private readonly KPJONADJMLO EOPPJJMCPJO__BackingField;

		[CompilerGenerated]
		private readonly uint DIHJIEFPDLD__BackingField;

		public int IAFJDOGNNLM
		{
			[CompilerGenerated]
			get
			{
				return IPPEFBEFCNH__BackingField;
			}
		}

		public KPJONADJMLO PPKCPCNMHNA
		{
			[CompilerGenerated]
			get
			{
				return EOPPJJMCPJO__BackingField;
			}
		}

		public uint FELJPPCKCLO
		{
			[CompilerGenerated]
			get
			{
				return DIHJIEFPDLD__BackingField;
			}
		}

		public GCJLFDJNHHA(int CIKJEHLNBCI, KPJONADJMLO JLBPPCKLMMJ, uint IOFIAEPHKGL)
		{
			IPPEFBEFCNH__BackingField = CIKJEHLNBCI;
			EOPPJJMCPJO__BackingField = JLBPPCKLMMJ;
			DIHJIEFPDLD__BackingField = IOFIAEPHKGL;
		}
	}

	[CompilerGenerated]
	private sealed class OBPFIFNELNP
	{
		public DarkovLootSceneBinding _003C_003E4__this;

		public GCJLFDJNHHA context;

		internal void DDMNBEIFBJK(GameObject instance)
		{
			_003C_003E4__this.IFPPFLAAMOJ(instance, context);
		}

		public OBPFIFNELNP()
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

	private int MCLEFPMCDGL;

	private LobbyOutlineEffectController JBBCHFLDOBB;

	private KPJONADJMLO KKBPPNMIPCP;

	private KDLPIMMJOOH GBPJMGNPACE;

	private GCJLFDJNHHA OCNFPHHOJGM;

	private bool IPJKDBAIPIB;

	private bool LAPAKNILDGL = true;

	private bool KHFCDFJCEBD;

	[CompilerGenerated]
	private bool HBHNOJAGKKJ__BackingField;

	[CompilerGenerated]
	private OCFKIDEELKB CLMIKCPNCNF__BackingField;

	public bool KNFFFHIGLHF
	{
		[CompilerGenerated]
		get
		{
			return HBHNOJAGKKJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HBHNOJAGKKJ__BackingField = value;
		}
	}

	public uint NEHAAJCANMG => KKBPPNMIPCP?.NEHAAJCANMG ?? 0;

	public uint FELJPPCKCLO => EMPNNJAAKIN?.FELJPPCKCLO ?? 0;

	public OCFKIDEELKB EMPNNJAAKIN
	{
		[CompilerGenerated]
		get
		{
			return CLMIKCPNCNF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CLMIKCPNCNF__BackingField = value;
		}
	}

	public bool CEGLHPJPGDC => OCNFPHHOJGM != null;

	private void OnDestroy()
	{
		MCLEFPMCDGL++;
		OCNFPHHOJGM = null;
		JBBCHFLDOBB?.KGMHJINBNED();
		EMPNNJAAKIN?.GCOIBHGFMOC();
		EMPNNJAAKIN = null;
	}

	public void KDGFGLDKNDP(bool PPDKKLPAAIC)
	{
		IPJKDBAIPIB = PPDKKLPAAIC;
		LNPKIAHGJGF();
		if (!PPDKKLPAAIC)
		{
			KNFFFHIGLHF = false;
			KHFCDFJCEBD = false;
		}
		PCPEGGNLDLG();
	}

	private void LNPKIAHGJGF()
	{
		if (IPJKDBAIPIB && EMPNNJAAKIN?.LGDNAJAPDHE != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BCHKHEDHPCK(EMPNNJAAKIN.LGDNAJAPDHE);
		}
	}

	private void OnEnable()
	{
		PCPEGGNLDLG();
	}

	private void GIECOOIFJOA(string PGJKIKKCAPJ)
	{
		MCLEFPMCDGL++;
		OCNFPHHOJGM = null;
		Debug.LogError(PGJKIKKCAPJ, this);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.DarkovLootWallLoadFailed, this, PGJKIKKCAPJ);
	}

	private void KBAJAEOKBAM(OCFKIDEELKB JDEPGPMNDLF, KPJONADJMLO JLBPPCKLMMJ)
	{
		bool flag = IPJKDBAIPIB && KNFFFHIGLHF && JDEPGPMNDLF.FELJPPCKCLO == JLBPPCKLMMJ.HFECNFHCGGM;
		bool dPCHOKEKFID = !KHFCDFJCEBD && PFNMEBCKAPD.NIKGBAMGDHP(GBPJMGNPACE, JLBPPCKLMMJ, JDEPGPMNDLF.FELJPPCKCLO, flag);
		foreach (NECCJBFEJEF item in JLBPPCKLMMJ.KPBHPMIPJKP)
		{
			if (JDEPGPMNDLF.NGHAKBKGOLE(item.DDJBFOIOGCC, out var LIIAEDJDEMG))
			{
				LIIAEDJDEMG.BLGHFNOKMDM(dPCHOKEKFID);
				LIIAEDJDEMG.AHFDAIKGOHE(flag ? HHDMCLHLNIG.Unlocked : PFNMEBCKAPD.JFIDGEADFDD(GBPJMGNPACE, JLBPPCKLMMJ.NEHAAJCANMG, item, (uint itemId) => (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(itemId, 0L) > 0) ? 1 : 0), IPJKDBAIPIB && !flag, LAPAKNILDGL);
			}
		}
	}

	private void Awake()
	{
		JBBCHFLDOBB = gameObject.GGIKAPJFCNL<LobbyOutlineEffectController>();
	}

	private static void DODMDJHCCPB(GameObject BJNGHCLFJAL)
	{
		if (BJNGHCLFJAL != null)
		{
			BJNGHCLFJAL.SetActive(value: false);
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BJNGHCLFJAL);
		}
	}

	private void PCPEGGNLDLG()
	{
		if (EMPNNJAAKIN != null && GBPJMGNPACE != null)
		{
			JBBCHFLDOBB.CKJMPBMDOBD(LobbyOutlineEffectController.HIDFBKMHOLG.Dissolve);
			KBAJAEOKBAM(EMPNNJAAKIN, KKBPPNMIPCP);
			NAEGDDNPNIH();
		}
		else
		{
			JBBCHFLDOBB?.KGMHJINBNED();
		}
	}

	public bool KLFOPOFAHDH(KPJONADJMLO JLBPPCKLMMJ, uint IOFIAEPHKGL, bool LJAEDIOCCLB = false)
	{
		OBPFIFNELNP CS_0024_003C_003E8__locals5 = new OBPFIFNELNP();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		if (JLBPPCKLMMJ == null || GBPJMGNPACE == null || !JLBPPCKLMMJ.GDKHJELEOOO(IOFIAEPHKGL, out var AFCNNBHAJKO))
		{
			return false;
		}
		if (!LJAEDIOCCLB)
		{
			if (OCNFPHHOJGM != null && OCNFPHHOJGM.PPKCPCNMHNA.NEHAAJCANMG == JLBPPCKLMMJ.NEHAAJCANMG && OCNFPHHOJGM.FELJPPCKCLO == IOFIAEPHKGL)
			{
				return true;
			}
			if (OCNFPHHOJGM == null && EMPNNJAAKIN != null && NEHAAJCANMG == JLBPPCKLMMJ.NEHAAJCANMG && FELJPPCKCLO == IOFIAEPHKGL)
			{
				LNPKIAHGJGF();
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.DarkovLootWallChanged, this, new uint[2] { NEHAAJCANMG, FELJPPCKCLO });
				return true;
			}
		}
		CS_0024_003C_003E8__locals5.context = new GCJLFDJNHHA(++MCLEFPMCDGL, JLBPPCKLMMJ, IOFIAEPHKGL);
		OCNFPHHOJGM = CS_0024_003C_003E8__locals5.context;
		Singleton<JIHMNDGPNMF>.Instance.OJLLFBELLFB(AFCNNBHAJKO, (GameObject instance) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.IFPPFLAAMOJ(instance, CS_0024_003C_003E8__locals5.context);
		});
		return true;
	}

	public void KPAFNCHFKMG(bool KGLHBNLBMMA)
	{
		if (LAPAKNILDGL != KGLHBNLBMMA)
		{
			LAPAKNILDGL = KGLHBNLBMMA;
			PCPEGGNLDLG();
		}
	}

	public void DLIJGDDBLJC(KDLPIMMJOOH MJCKAFAFJCH)
	{
		GBPJMGNPACE = MJCKAFAFJCH;
		PCPEGGNLDLG();
	}

	public void AAEDPLEKPPD(bool PLGIJFDHLDK)
	{
		KHFCDFJCEBD = PLGIJFDHLDK;
		PCPEGGNLDLG();
	}

	private void IFPPFLAAMOJ(GameObject BJNGHCLFJAL, GCJLFDJNHHA LBAGFFMFJLC)
	{
		if (this == null || LBAGFFMFJLC.IAFJDOGNNLM != MCLEFPMCDGL || LBAGFFMFJLC != OCNFPHHOJGM)
		{
			DODMDJHCCPB(BJNGHCLFJAL);
			return;
		}
		if (BJNGHCLFJAL == null)
		{
			GIECOOIFJOA($"Failed to load Darkov loot layout: season {LBAGFFMFJLC.PPKCPCNMHNA.NEHAAJCANMG}, wall {LBAGFFMFJLC.FELJPPCKCLO}.");
			return;
		}
		BJNGHCLFJAL.SetActive(value: false);
		BJNGHCLFJAL.transform.SetParent(transform, worldPositionStays: false);
		BJNGHCLFJAL.transform.localPosition = Vector3.zero;
		BJNGHCLFJAL.transform.localRotation = Quaternion.identity;
		if (!OCFKIDEELKB.HLCMLHODOEA(LBAGFFMFJLC.FELJPPCKCLO, BJNGHCLFJAL, LBAGFFMFJLC.PPKCPCNMHNA.KPBHPMIPJKP, out var NFOHEPHCHGM, out var PGJKIKKCAPJ))
		{
			DODMDJHCCPB(BJNGHCLFJAL);
			GIECOOIFJOA(PGJKIKKCAPJ);
			return;
		}
		KBAJAEOKBAM(NFOHEPHCHGM, LBAGFFMFJLC.PPKCPCNMHNA);
		JBBCHFLDOBB.KGMHJINBNED(PMEJBFJKOLB: false);
		EMPNNJAAKIN?.GCOIBHGFMOC();
		EMPNNJAAKIN = NFOHEPHCHGM;
		KKBPPNMIPCP = LBAGFFMFJLC.PPKCPCNMHNA;
		OCNFPHHOJGM = null;
		BJNGHCLFJAL.SetActive(value: true);
		PCPEGGNLDLG();
		LNPKIAHGJGF();
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.DarkovLootWallChanged, this, new uint[2] { NEHAAJCANMG, FELJPPCKCLO });
	}

	private void NAEGDDNPNIH()
	{
		foreach (NECCJBFEJEF item in KKBPPNMIPCP.KPBHPMIPJKP)
		{
			if (EMPNNJAAKIN.NGHAKBKGOLE(item.DDJBFOIOGCC, out var LIIAEDJDEMG))
			{
				if (LIIAEDJDEMG.NIHCCDEGHHE && LIIAEDJDEMG.BFNMHCFDELN == HHDMCLHLNIG.Locked)
				{
					JBBCHFLDOBB.MLCBIPNBJLE(LobbyOutlineEffectController.HIDFBKMHOLG.Locked, LIIAEDJDEMG.MEEDMDMIPFM);
				}
				else
				{
					JBBCHFLDOBB.CICMOFAGFOI(LobbyOutlineEffectController.HIDFBKMHOLG.Locked, LIIAEDJDEMG.MEEDMDMIPFM);
				}
				if (LIIAEDJDEMG.NIHCCDEGHHE && LIIAEDJDEMG.BFNMHCFDELN == HHDMCLHLNIG.Unlockable)
				{
					JBBCHFLDOBB.MLCBIPNBJLE(LobbyOutlineEffectController.HIDFBKMHOLG.Unlockable, LIIAEDJDEMG.MEEDMDMIPFM);
				}
				else
				{
					JBBCHFLDOBB.CICMOFAGFOI(LobbyOutlineEffectController.HIDFBKMHOLG.Unlockable, LIIAEDJDEMG.MEEDMDMIPFM);
				}
			}
		}
	}
}
