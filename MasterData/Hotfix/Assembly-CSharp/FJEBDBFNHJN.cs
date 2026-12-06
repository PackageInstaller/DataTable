using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.MiniGame.Fitness;
using Lobby.World;
using LogEngine;
using UnityEngine;

public class FJEBDBFNHJN : JEGPBOODPDA
{
	[CompilerGenerated]
	private sealed class NDMDDPIBECN
	{
		public FJEBDBFNHJN _003C_003E4__this;

		public bool showItemDialog;

		public Action onSelected;

		public Action _003C_003E9__1;

		public NDMDDPIBECN()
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

		internal void NBIDLAFFCHK(bool isSupportLeft)
		{
			_003C_003E4__this.LKFLBCDCFHG = isSupportLeft;
			_003C_003E4__this.CGDFHEFIKMH = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.SupportChrSelected, null, null);
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBAJNFKKENH() is CEFCAHJJAIO cEFCAHJJAIO)
			{
				cEFCAHJJAIO.CMDAMDOAEMA((isSupportLeft ? _003C_003E4__this.PMDMAKOOEAB : _003C_003E4__this.HHDHFABNKLP)?.transform);
			}
			if (!showItemDialog)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: false);
				onSelected?.Invoke();
				return;
			}
			DALNMNILJPK.DNEOIPFGIAP lCHDHKPOFMB = new DALNMNILJPK.DNEOIPFGIAP
			{
				CKOEAFHBGGN = 0u,
				HGEGBGBIFDN = _003C_003E4__this.NAJIIMOICOE,
				HCPHHBEOLJF = () =>
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: false);
					onSelected?.Invoke();
				}
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGymGameItemDialog, lCHDHKPOFMB);
		}

		internal void GOEOLDFMPCD()
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: false);
			onSelected?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class GGGLPBFDLAD
	{
		public DEKMCBGGKNC location;

		public uint gun_id;

		public uint clothes_id;

		public uint config_id;

		public FJEBDBFNHJN _003C_003E4__this;

		public GGGLPBFDLAD()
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

		internal void EGNOKNBPFOB(GameObject go)
		{
			TreadmillCharacter treadmillCharacter = go.AddComponent<TreadmillCharacter>();
			treadmillCharacter.MKOJLJMCPPG(location, gun_id, clothes_id, config_id);
			treadmillCharacter.HBGHGKJEBNF();
			treadmillCharacter.MLJHHIMNAME();
			if (location == DEKMCBGGKNC.P1)
			{
				_003C_003E4__this.PBPEJANPNLF = treadmillCharacter;
			}
			else
			{
				_003C_003E4__this.PPOOFHHEHBF = treadmillCharacter;
			}
			_003C_003E4__this.ALFAKBMKKDN();
		}
	}

	[CompilerGenerated]
	private sealed class EAMFMABJODJ
	{
		public Action countdownCallback;

		public EAMFMABJODJ()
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

		internal void CDEOGOHHHOO()
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.BeginCountdown, null, countdownCallback);
		}
	}

	public TreadmillCharacter PBPEJANPNLF;

	public TreadmillCharacter PPOOFHHEHBF;

	private bool LKFLBCDCFHG = true;

	private bool CGDFHEFIKMH;

	[CompilerGenerated]
	private float OOFGFHEFHJE__BackingField;

	private GameObject PMDMAKOOEAB;

	private GameObject HHDHFABNKLP;

	private Animator LBFNDDDOOFA;

	private Animator CNMFEJMBKMB;

	private float LCPEGFDOJBI;

	private bool GCHKNCJKMBB;

	private const uint LGLBKFKBHNO = 3u;

	private const uint EGODFPKANON = 4u;

	private uint DPOPEMOIKDI;

	private uint MPKOBAJPGIA;

	private const int PCKNPIPAFEL = 1;

	private const int NFECCDOMBGH = 2;

	private readonly List<AJKNCHEJGEA> IGGFMIALCGH = new List<AJKNCHEJGEA>();

	private readonly Dictionary<Animator, float> NPEJNCJNGDE = new Dictionary<Animator, float>();

	private bool DHHCMDKKIEO;

	private bool OGAPOABNPPD;

	public override GameObject NHFPOLCKGMJ => PMDMAKOOEAB;

	public override ELCLECKEIGP.BBPACABGNMM NCOMDIFMKLO
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool KCIIAIEBNBH => LKFLBCDCFHG;

	public bool DLOAANEBBBJ => CGDFHEFIKMH;

	public TreadmillCharacter MKIEFJDIJPH
	{
		get
		{
			if (!LKFLBCDCFHG)
			{
				return PPOOFHHEHBF;
			}
			return PBPEJANPNLF;
		}
	}

	public TreadmillCharacter KGJGONDPKOI
	{
		get
		{
			if (!LKFLBCDCFHG)
			{
				return PBPEJANPNLF;
			}
			return PPOOFHHEHBF;
		}
	}

	public DEKMCBGGKNC BNCOOMDJNDA
	{
		get
		{
			if (GGPKDNJFKHM != IHGPNMHCOND.PvE && !LKFLBCDCFHG)
			{
				return DEKMCBGGKNC.P2;
			}
			return DEKMCBGGKNC.P1;
		}
	}

	public float FFIJJHHEPPH
	{
		[CompilerGenerated]
		get
		{
			return OOFGFHEFHJE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OOFGFHEFHJE__BackingField = value;
		}
	}

	public uint CCAFIHOBBKD => DPOPEMOIKDI;

	public uint DKPDHOGOAGN => MPKOBAJPGIA;

	private void BEIINPNAOKO()
	{
		NLMCIKOMFNK = null;
		OLAPMDEDFHL = null;
		PBPEJANPNLF = null;
		PPOOFHHEHBF = null;
		PMDMAKOOEAB = null;
		HHDHFABNKLP = null;
		LBFNDDDOOFA = null;
		CNMFEJMBKMB = null;
		LCPEGFDOJBI = 0f;
		GCHKNCJKMBB = false;
		DPOPEMOIKDI = 0u;
		MPKOBAJPGIA = 0u;
		LKFLBCDCFHG = true;
		CGDFHEFIKMH = false;
		FFIJJHHEPPH = NBNIDKMHOMD.JHJBAOOLLJJ.GDHNFJIHAHA;
	}

	private void GABPLLMLGEE(bool BFHPNFMMFLN)
	{
		DHHCMDKKIEO = BFHPNFMMFLN;
		JCCCNPNKHPB();
		for (int num = IGGFMIALCGH.Count - 1; num >= 0; num--)
		{
			if (BFHPNFMMFLN)
			{
				IGGFMIALCGH.get_Item(num).GGEDAFGGFOG();
			}
			else
			{
				IGGFMIALCGH.get_Item(num).IJMGCDPDGDA();
			}
		}
	}

	private static void EMKMMOPDACH(Animator OILBECOLKKK, TreadmillCharacter KNKKOKLLMCC)
	{
		if (!(OILBECOLKKK == null) && !(KNKKOKLLMCC == null))
		{
			OILBECOLKKK.speed = KNKKOKLLMCC.AKNDMJAHAPB();
		}
	}

	public void ELFODDCPJBK()
	{
		if (GGPKDNJFKHM == IHGPNMHCOND.Spectate && JLJPLNKNJLE == HNHIDOKIEJN.Playing && !GCHKNCJKMBB)
		{
			if (MPKOBAJPGIA == 0)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.UseItemDisabled, null, 2);
				return;
			}
			if (KGJGONDPKOI == null || !KGJGONDPKOI.DMJLLOKOFGK)
			{
				MPKOBAJPGIA--;
				Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.UseItemFail, null, 2);
				return;
			}
			MPKOBAJPGIA--;
			KGJGONDPKOI.LBNOIMENCHA();
			KGJGONDPKOI.AGCBGDFGDDB();
			Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.UseItemSuccess, null, 2);
		}
	}

	[CompilerGenerated]
	private void MJFFPCNCOKP()
	{
		GABPLLMLGEE(BFHPNFMMFLN: false);
		NFGHJFKHNCE(BFHPNFMMFLN: false);
		JLJPLNKNJLE = HNHIDOKIEJN.Playing;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: true);
	}

	private void JCCCNPNKHPB()
	{
		for (int num = IGGFMIALCGH.Count - 1; num >= 0; num--)
		{
			AJKNCHEJGEA aJKNCHEJGEA = IGGFMIALCGH.get_Item(num);
			if (aJKNCHEJGEA == null || aJKNCHEJGEA.LLLONELJNAG || aJKNCHEJGEA.FEIPBNPOGBJ)
			{
				IGGFMIALCGH.RemoveAt(num);
			}
		}
	}

	private void ENIFOJOPJDM()
	{
		NBNIDKMHOMD.CMGBJAIPCCG(NCOMDIFMKLO, NBNIDKMHOMD.JADONKPCMIH, 0u, PMDMAKOOEAB.transform, (GameObject PJIBLJBPEAO) =>
		{
			PBPEJANPNLF = PJIBLJBPEAO.AddComponent<TreadmillCharacter>();
			PBPEJANPNLF.FGNKFNPEHPL();
			PBPEJANPNLF.HBGHGKJEBNF();
			PBPEJANPNLF.MLJHHIMNAME();
			ALFAKBMKKDN();
		});
	}

	public void NEGDGEPALJK()
	{
		for (int num = IGGFMIALCGH.Count - 1; num >= 0; num--)
		{
			IGGFMIALCGH.get_Item(num)?.OFCHJEBIIKP();
		}
		IGGFMIALCGH.Clear();
		DHHCMDKKIEO = false;
	}

	private void GJKEFCELHCO()
	{
		DPOPEMOIKDI = 0u;
		MPKOBAJPGIA = 0u;
		MapField<uint, uint> mapField = OLAPMDEDFHL.CKMCMPKBDMB;
		if (mapField.TryGetValue(3u, out var value))
		{
			DPOPEMOIKDI = value;
		}
		if (mapField.TryGetValue(4u, out var value2))
		{
			MPKOBAJPGIA = value2;
		}
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
		JCCCNPNKHPB();
		if (JLJPLNKNJLE == HNHIDOKIEJN.None)
		{
			return;
		}
		if (JLJPLNKNJLE == HNHIDOKIEJN.Playing)
		{
			float deltaTime = Time.deltaTime;
			LCPEGFDOJBI += deltaTime;
			if (GGPKDNJFKHM == IHGPNMHCOND.PvE)
			{
				PBPEJANPNLF?.KDHGKJHDPLI(deltaTime);
			}
			else
			{
				PBPEJANPNLF?.DHIBHHJDLNL(deltaTime);
			}
			PPOOFHHEHBF?.DHIBHHJDLNL(deltaTime);
			GKGFJFMOBKA();
			FFIJJHHEPPH = Mathf.Max(0f, (float)NBNIDKMHOMD.JHJBAOOLLJJ.GDHNFJIHAHA - LCPEGFDOJBI);
			if (FFIJJHHEPPH <= 0f)
			{
				OLFGIFGBBLJ();
			}
		}
		else if (JLJPLNKNJLE == HNHIDOKIEJN.KillShow)
		{
			GKGFJFMOBKA();
			if ((PBPEJANPNLF == null || PBPEJANPNLF.NCNFFCJMGCO()) && (PPOOFHHEHBF == null || PPOOFHHEHBF.NCNFFCJMGCO()))
			{
				BFAOGNLPNCA();
			}
		}
	}

	private void ALFAKBMKKDN()
	{
		if (!(PBPEJANPNLF == null) && !(PPOOFHHEHBF == null) && JLJPLNKNJLE == HNHIDOKIEJN.Initing)
		{
			NBNIDKMHOMD.OEECHHOMKMC(this);
		}
	}

	public override void IDAINAPMENK(Action EFEFGECBFIA, bool AKIAFKAPCIP = true)
	{
		NDMDDPIBECN CS_0024_003C_003E8__locals11 = new NDMDDPIBECN();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.showItemDialog = AKIAFKAPCIP;
		CS_0024_003C_003E8__locals11.onSelected = EFEFGECBFIA;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: true);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGymSelectChrDialog, new MDCBDLNMMKO.GDAFODPOOAE((bool isSupportLeft) =>
		{
			CS_0024_003C_003E8__locals11._003C_003E4__this.LKFLBCDCFHG = isSupportLeft;
			CS_0024_003C_003E8__locals11._003C_003E4__this.CGDFHEFIKMH = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.SupportChrSelected, null, null);
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBAJNFKKENH() is CEFCAHJJAIO cEFCAHJJAIO)
			{
				cEFCAHJJAIO.CMDAMDOAEMA((isSupportLeft ? CS_0024_003C_003E8__locals11._003C_003E4__this.PMDMAKOOEAB : CS_0024_003C_003E8__locals11._003C_003E4__this.HHDHFABNKLP)?.transform);
			}
			if (!CS_0024_003C_003E8__locals11.showItemDialog)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: false);
				CS_0024_003C_003E8__locals11.onSelected?.Invoke();
			}
			else
			{
				DALNMNILJPK.DNEOIPFGIAP lCHDHKPOFMB = new DALNMNILJPK.DNEOIPFGIAP
				{
					CKOEAFHBGGN = 0u,
					HGEGBGBIFDN = CS_0024_003C_003E8__locals11._003C_003E4__this.NAJIIMOICOE,
					HCPHHBEOLJF = () =>
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: false);
						CS_0024_003C_003E8__locals11.onSelected?.Invoke();
					}
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGymGameItemDialog, lCHDHKPOFMB);
			}
		}));
	}

	public unsafe override void BNBHFBPAMNB()
	{
		EAMFMABJODJ CS_0024_003C_003E8__locals3 = new EAMFMABJODJ();
		NEGDGEPALJK();
		NFGHJFKHNCE(BFHPNFMMFLN: false);
		BMHGBCBCKLD();
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBAJNFKKENH() is CEFCAHJJAIO cEFCAHJJAIO)
		{
			cEFCAHJJAIO.KAIGKLBFGFE();
		}
		PBPEJANPNLF?.HBGHGKJEBNF();
		PPOOFHHEHBF?.HBGHGKJEBNF();
		LCPEGFDOJBI = 0f;
		GCHKNCJKMBB = false;
		if (GGPKDNJFKHM == IHGPNMHCOND.Spectate)
		{
			GJKEFCELHCO();
			CGDFHEFIKMH = false;
		}
		FFIJJHHEPPH = NBNIDKMHOMD.JHJBAOOLLJJ.GDHNFJIHAHA;
		JLJPLNKNJLE = HNHIDOKIEJN.Countdown;
		Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.OnRestartGame, null, null);
		CS_0024_003C_003E8__locals3.countdownCallback = () =>
		{
			//IL_0002: Invalid comparison between Unknown and I4
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			if ((int)/*Error near IL_0004: Stack underflow*/ != *(sbyte*)4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				_ = /*Error near IL_000d: Stack underflow*/+ unchecked(/*Error near IL_000c: Stack underflow*/ - /*Error near IL_000c: Stack underflow*/);
				/*Error near IL_000d: Unknown opcode: 0xE7*/;
			}
		};
		if (GGPKDNJFKHM == IHGPNMHCOND.Spectate)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: false);
			IDAINAPMENK(() =>
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.BeginCountdown, null, CS_0024_003C_003E8__locals3.countdownCallback);
			}, AKIAFKAPCIP: false);
		}
		else
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: true);
			Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.BeginCountdown, null, CS_0024_003C_003E8__locals3.countdownCallback);
		}
	}

	public override void CGCIJAFOEMM()
	{
		if (JLJPLNKNJLE == HNHIDOKIEJN.Playing)
		{
			JLJPLNKNJLE = HNHIDOKIEJN.Pause;
			GABPLLMLGEE(BFHPNFMMFLN: true);
			NFGHJFKHNCE(BFHPNFMMFLN: true);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: true);
		}
	}

	[CompilerGenerated]
	private void PLEEEPDLBOA(GameObject PJIBLJBPEAO)
	{
		PBPEJANPNLF = PJIBLJBPEAO.AddComponent<TreadmillCharacter>();
		PBPEJANPNLF.FGNKFNPEHPL();
		PBPEJANPNLF.HBGHGKJEBNF();
		PBPEJANPNLF.MLJHHIMNAME();
		ALFAKBMKKDN();
	}

	private void BMHGBCBCKLD()
	{
		if (LBFNDDDOOFA != null)
		{
			LBFNDDDOOFA.speed = 0f;
		}
		if (CNMFEJMBKMB != null)
		{
			CNMFEJMBKMB.speed = 0f;
		}
	}

	[CompilerGenerated]
	private void OEKMPDADILF(object BPHHALPPCME)
	{
		if (JLJPLNKNJLE == HNHIDOKIEJN.KillShow)
		{
			BFAOGNLPNCA();
		}
	}

	public AJKNCHEJGEA CDJLABHKHMF(float LDFDKFBCNIF, Action<object> JJKNCOLEFOO, object DMLAAAJAFLL = null, int HCCFOHLOPNL = 1)
	{
		return MEHIPLAOHOL(Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(LDFDKFBCNIF, JJKNCOLEFOO, DMLAAAJAFLL, HCCFOHLOPNL));
	}

	private void IKPOCJIJLJA()
	{
		if (JLJPLNKNJLE != HNHIDOKIEJN.None)
		{
			NBNIDKMHOMD.LGLMMKLNLPD();
			return;
		}
		Singleton<NBNIDKMHOMD>.Instance.NCOMDIFMKLO = NCOMDIFMKLO;
		JLJPLNKNJLE = HNHIDOKIEJN.Initing;
		Singleton<NBNIDKMHOMD>.Instance.MPHGMDIGINK();
		JCPLGJHIHGF = new GameObject("LobbyFitnessTreadmillGame");
		PMDMAKOOEAB = NBNIDKMHOMD.EEFILFIGFMP(NCOMDIFMKLO, JCPLGJHIHGF.transform, DEKMCBGGKNC.P1);
		HHDHFABNKLP = NBNIDKMHOMD.EEFILFIGFMP(NCOMDIFMKLO, JCPLGJHIHGF.transform, DEKMCBGGKNC.P2);
		LBFNDDDOOFA = ((PMDMAKOOEAB != null) ? PMDMAKOOEAB.GetComponentInChildren<Animator>() : null);
		CNMFEJMBKMB = ((HHDHFABNKLP != null) ? HHDHFABNKLP.GetComponentInChildren<Animator>() : null);
		BMHGBCBCKLD();
		if (GGPKDNJFKHM == IHGPNMHCOND.PvE)
		{
			ENIFOJOPJDM();
			JIENJHBHCPN(DEKMCBGGKNC.P2);
		}
		else
		{
			JIENJHBHCPN(DEKMCBGGKNC.P1);
			JIENJHBHCPN(DEKMCBGGKNC.P2);
		}
	}

	public override void JOLEDCPEHGK()
	{
		if (JLJPLNKNJLE == HNHIDOKIEJN.Pause)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: false);
			JLJPLNKNJLE = HNHIDOKIEJN.Countdown2;
			Action content = () =>
			{
				GABPLLMLGEE(BFHPNFMMFLN: false);
				NFGHJFKHNCE(BFHPNFMMFLN: false);
				JLJPLNKNJLE = HNHIDOKIEJN.Playing;
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: true);
			};
			Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.BeginCountdown, null, content);
		}
	}

	private void JIENJHBHCPN(DEKMCBGGKNC CIFGCLAPDHI)
	{
		GGGLPBFDLAD CS_0024_003C_003E8__locals26 = new GGGLPBFDLAD();
		CS_0024_003C_003E8__locals26.location = CIFGCLAPDHI;
		CS_0024_003C_003E8__locals26._003C_003E4__this = this;
		uint num = 0u;
		CS_0024_003C_003E8__locals26.clothes_id = 0u;
		CS_0024_003C_003E8__locals26.gun_id = 0u;
		CS_0024_003C_003E8__locals26.config_id = 0u;
		if (GGPKDNJFKHM == IHGPNMHCOND.PvE)
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(NLMCIKOMFNK.NFNNCOGKONI);
			CS_0024_003C_003E8__locals26.clothes_id = NLMCIKOMFNK.NFNNCOGKONI;
			num = dataById.DHHOFLAJEIH;
			CS_0024_003C_003E8__locals26.gun_id = NLMCIKOMFNK.KOPEKKOAHAD;
			CS_0024_003C_003E8__locals26.config_id = NLMCIKOMFNK.EHPGDGCOFFM;
		}
		else if (CS_0024_003C_003E8__locals26.location == DEKMCBGGKNC.P1)
		{
			OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(OLAPMDEDFHL.KENHNJAEDFL);
			CS_0024_003C_003E8__locals26.clothes_id = OLAPMDEDFHL.KENHNJAEDFL;
			num = dataById2.DHHOFLAJEIH;
			CS_0024_003C_003E8__locals26.gun_id = OLAPMDEDFHL.PEFIKOHHFCA;
			CS_0024_003C_003E8__locals26.config_id = OLAPMDEDFHL.JIEJEGEBNDJ;
		}
		else
		{
			OOEDOMCFFAM dataById3 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(OLAPMDEDFHL.MMKJDGLHHMH);
			CS_0024_003C_003E8__locals26.clothes_id = OLAPMDEDFHL.MMKJDGLHHMH;
			num = dataById3.DHHOFLAJEIH;
			CS_0024_003C_003E8__locals26.gun_id = OLAPMDEDFHL.LHHDFCELKMB;
			CS_0024_003C_003E8__locals26.config_id = OLAPMDEDFHL.PHDLJEFEJFD;
		}
		if (num == 0)
		{
			return;
		}
		GameObject gameObject = ((CS_0024_003C_003E8__locals26.location == DEKMCBGGKNC.P1) ? PMDMAKOOEAB : HHDHFABNKLP);
		NBNIDKMHOMD.CMGBJAIPCCG(NCOMDIFMKLO, CS_0024_003C_003E8__locals26.gun_id, CS_0024_003C_003E8__locals26.clothes_id, gameObject.transform, (GameObject go) =>
		{
			TreadmillCharacter treadmillCharacter = go.AddComponent<TreadmillCharacter>();
			treadmillCharacter.MKOJLJMCPPG(CS_0024_003C_003E8__locals26.location, CS_0024_003C_003E8__locals26.gun_id, CS_0024_003C_003E8__locals26.clothes_id, CS_0024_003C_003E8__locals26.config_id);
			treadmillCharacter.HBGHGKJEBNF();
			treadmillCharacter.MLJHHIMNAME();
			if (CS_0024_003C_003E8__locals26.location == DEKMCBGGKNC.P1)
			{
				CS_0024_003C_003E8__locals26._003C_003E4__this.PBPEJANPNLF = treadmillCharacter;
			}
			else
			{
				CS_0024_003C_003E8__locals26._003C_003E4__this.PPOOFHHEHBF = treadmillCharacter;
			}
			CS_0024_003C_003E8__locals26._003C_003E4__this.ALFAKBMKKDN();
		});
	}

	public void KIFNGIONAJK()
	{
		if (GGPKDNJFKHM == IHGPNMHCOND.Spectate && JLJPLNKNJLE == HNHIDOKIEJN.Playing && !GCHKNCJKMBB)
		{
			if (DPOPEMOIKDI == 0)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.UseItemDisabled, null, 1);
				return;
			}
			if (MKIEFJDIJPH == null || MKIEFJDIJPH.Energy >= MKIEFJDIJPH.CKOEBAOALBD())
			{
				DPOPEMOIKDI--;
				Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.UseItemFail, null, 1);
				return;
			}
			DPOPEMOIKDI--;
			MKIEFJDIJPH.MFFJPCANFPO(DDGKMBBOGLG());
			MKIEFJDIJPH.MDFKDDEGJOA();
			Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.UseItemSuccess, null, 1);
		}
	}

	public override void BFAOGNLPNCA()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: true);
		if (GGPKDNJFKHM == IHGPNMHCOND.PvE)
		{
			bool flag = PBPEJANPNLF.Distance > PPOOFHHEHBF.Distance;
			JLJPLNKNJLE = (flag ? HNHIDOKIEJN.Win : HNHIDOKIEJN.Lose);
			ADIKKCHCGNJ.OPMIKGLCGGL lCHDHKPOFMB = new ADIKKCHCGNJ.OPMIKGLCGGL(ELCLECKEIGP.BBPACABGNMM.Treadmill, NAJIIMOICOE, AHLGHOCIAHN: false, flag, PPOOFHHEHBF.NpcId, (uint)PBPEJANPNLF.Distance);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGymSettlementDialog, lCHDHKPOFMB);
			Singleton<ELCLECKEIGP>.Instance.PJALCGICFCL(DGONGLMBHNI.Normal, NAJIIMOICOE, flag, (uint)PBPEJANPNLF.Distance);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GymMiniGamesLog, null, new KFAJHNKBLPC(Singleton<ELCLECKEIGP>.Instance.OKGGAIJMDKK, 2u, NAJIIMOICOE, flag ? 1u : 2u, 0u, 0u, (uint)PBPEJANPNLF.Distance, (uint)PPOOFHHEHBF.Distance));
		}
		else
		{
			bool flag2 = MKIEFJDIJPH.Distance > KGJGONDPKOI.Distance;
			JLJPLNKNJLE = (flag2 ? HNHIDOKIEJN.Win : HNHIDOKIEJN.Lose);
			ADIKKCHCGNJ.OPMIKGLCGGL lCHDHKPOFMB2 = new ADIKKCHCGNJ.OPMIKGLCGGL(ELCLECKEIGP.BBPACABGNMM.Treadmill, NAJIIMOICOE, AHLGHOCIAHN: true, flag2, MKIEFJDIJPH.NpcId, (uint)MKIEFJDIJPH.Distance);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGymSettlementDialog, lCHDHKPOFMB2);
			Singleton<ELCLECKEIGP>.Instance.PJALCGICFCL(DGONGLMBHNI.Witness, NAJIIMOICOE, flag2, (uint)MKIEFJDIJPH.Distance);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GymMiniGamesLog, null, new KFAJHNKBLPC(Singleton<ELCLECKEIGP>.Instance.OKGGAIJMDKK, 2u, NAJIIMOICOE, flag2 ? 1u : 2u, 1u, MKIEFJDIJPH.NpcId, (uint)MKIEFJDIJPH.Distance, (uint)KGJGONDPKOI.Distance));
		}
	}

	public override void LNDPINBLLDM()
	{
		if (JLJPLNKNJLE != HNHIDOKIEJN.None)
		{
			NBNIDKMHOMD.ABJHICLFNEM();
			Singleton<NBNIDKMHOMD>.Instance.HIKIPANDFNI();
			NEGDGEPALJK();
			NFGHJFKHNCE(BFHPNFMMFLN: false);
			JLJPLNKNJLE = HNHIDOKIEJN.None;
			if (PBPEJANPNLF != null)
			{
				PBPEJANPNLF.LJJDGMDIGFF();
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PBPEJANPNLF.gameObject);
				PBPEJANPNLF = null;
			}
			if (PPOOFHHEHBF != null)
			{
				PPOOFHHEHBF.LJJDGMDIGFF();
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PPOOFHHEHBF.gameObject);
				PPOOFHHEHBF = null;
			}
			if (PMDMAKOOEAB != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PMDMAKOOEAB);
				PMDMAKOOEAB = null;
			}
			if (HHDHFABNKLP != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(HHDHFABNKLP);
				HHDHFABNKLP = null;
			}
			if (JCPLGJHIHGF != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JCPLGJHIHGF);
				JCPLGJHIHGF = null;
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: true);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<JBMPEAODOLC>();
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGymMainPanel);
			CGBMGEDJEOK.GIHGGCIHBLK(30143);
			NBNIDKMHOMD.LGLMMKLNLPD(1f);
		}
	}

	public void LLCFHNLCHIG()
	{
		LCPEGFDOJBI = 0f;
		FFIJJHHEPPH = NBNIDKMHOMD.JHJBAOOLLJJ.GDHNFJIHAHA;
		JLJPLNKNJLE = HNHIDOKIEJN.Playing;
		PBPEJANPNLF?.CAIFKEHNPMP();
		PPOOFHHEHBF?.CAIFKEHNPMP();
	}

	private uint DDGKMBBOGLG()
	{
		LDPLGBPOENO dataById = LKPKEOCIFAI.MHKIOEJMGMG.GetDataById(3L);
		if (dataById != null && dataById.CHLOOJCBMLD.Count > 0)
		{
			return dataById.CHLOOJCBMLD[0];
		}
		LoggerHelper.Error($"Fitnessgame item config is missing or arg is empty. propId = {3u}");
		return 0u;
	}

	public override void PDIIIKCIFBB(IHGPNMHCOND FBEMKFCFKCF, uint NAJIIMOICOE)
	{
		if (JLJPLNKNJLE != HNHIDOKIEJN.None)
		{
			return;
		}
		if (FBEMKFCFKCF == IHGPNMHCOND.PvE)
		{
			MJMMGICIOHO dataById = LKPKEOCIFAI.CKGGLKEHLCH.GetDataById(NAJIIMOICOE);
			if (dataById == null)
			{
				return;
			}
			BEIINPNAOKO();
			NLMCIKOMFNK = dataById;
		}
		else
		{
			IPGHLHANMKG dataById2 = LKPKEOCIFAI.HPFLCALNDPE.GetDataById(NAJIIMOICOE);
			if (dataById2 == null)
			{
				return;
			}
			BEIINPNAOKO();
			OLAPMDEDFHL = dataById2;
			GJKEFCELHCO();
		}
		NBNIDKMHOMD.ABJHICLFNEM();
		GGPKDNJFKHM = FBEMKFCFKCF;
		base.NAJIIMOICOE = NAJIIMOICOE;
		IKPOCJIJLJA();
	}

	private void GKGFJFMOBKA()
	{
		EMKMMOPDACH(LBFNDDDOOFA, PBPEJANPNLF);
		EMKMMOPDACH(CNMFEJMBKMB, PPOOFHHEHBF);
	}

	public AJKNCHEJGEA MEHIPLAOHOL(AJKNCHEJGEA IGGJIGCDGHA)
	{
		if (IGGJIGCDGHA == null)
		{
			return null;
		}
		JCCCNPNKHPB();
		if (!IGGFMIALCGH.Contains(IGGJIGCDGHA))
		{
			IGGFMIALCGH.Add(IGGJIGCDGHA);
		}
		if (DHHCMDKKIEO)
		{
			IGGJIGCDGHA.GGEDAFGGFOG();
		}
		return IGGJIGCDGHA;
	}

	private void NFGHJFKHNCE(bool BFHPNFMMFLN)
	{
		if (OGAPOABNPPD == BFHPNFMMFLN)
		{
			return;
		}
		if (BFHPNFMMFLN)
		{
			NPEJNCJNGDE.Clear();
			if (JCPLGJHIHGF != null)
			{
				Animator[] componentsInChildren = JCPLGJHIHGF.GetComponentsInChildren<Animator>(includeInactive: true);
				foreach (Animator animator in componentsInChildren)
				{
					if (!(animator == null))
					{
						NPEJNCJNGDE.set_Item(animator, animator.speed);
						animator.speed = 0f;
					}
				}
			}
		}
		else
		{
			foreach (KeyValuePair<Animator, float> item in NPEJNCJNGDE)
			{
				if (item.Key != null)
				{
					item.Key.speed = item.Value;
				}
			}
			NPEJNCJNGDE.Clear();
		}
		OGAPOABNPPD = BFHPNFMMFLN;
	}

	private void OLFGIFGBBLJ()
	{
		if (GCHKNCJKMBB)
		{
			return;
		}
		GCHKNCJKMBB = true;
		JLJPLNKNJLE = HNHIDOKIEJN.KillShow;
		Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.TreadmillGameOver, null, null);
		PBPEJANPNLF?.NPJHIOGNEFB();
		PPOOFHHEHBF?.NPJHIOGNEFB();
		CDJLABHKHMF(6f, (object BPHHALPPCME) =>
		{
			if (JLJPLNKNJLE == HNHIDOKIEJN.KillShow)
			{
				BFAOGNLPNCA();
			}
		});
	}

	public bool FILHMLODIMA(bool OCIDBBHAIGP)
	{
		if (GGPKDNJFKHM != IHGPNMHCOND.PvE || JLJPLNKNJLE != HNHIDOKIEJN.Playing || GCHKNCJKMBB)
		{
			return false;
		}
		if (PBPEJANPNLF != null)
		{
			return PBPEJANPNLF.KBBOGLEOMNH(OCIDBBHAIGP);
		}
		return false;
	}
}
