using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.MiniGame.Fitness;
using Lobby.World;
using LogEngine;
using UnityEngine;

public class BCAPJEOLFPI : JEGPBOODPDA
{
	public enum IHEECBDNJGF
	{
		WaitingStart,
		BuildUp,
		Qte,
		QteEnding
	}

	[CompilerGenerated]
	private sealed class FBGAEJDMAPM
	{
		public PunchCharacter npcCharacter;

		public FBGAEJDMAPM()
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

		internal void AMKIOLAKNPE(object o)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.NpcBuildUpEnd, null, npcCharacter);
		}
	}

	[CompilerGenerated]
	private sealed class KIIBCJPOLAO
	{
		public BCAPJEOLFPI _003C_003E4__this;

		public bool showItemDialog;

		public Action onSelected;

		public Action _003C_003E9__1;

		public KIIBCJPOLAO()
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
			if (isSupportLeft)
			{
				_003C_003E4__this.GGLDBOPHEGO = DEKMCBGGKNC.P1;
			}
			else
			{
				_003C_003E4__this.GGLDBOPHEGO = DEKMCBGGKNC.P2;
			}
			_003C_003E4__this.CGDFHEFIKMH = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.SupportChrSelected, null, null);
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
	private sealed class ECHKFNBHANL
	{
		public DEKMCBGGKNC location;

		public uint gun_id;

		public uint clothes_id;

		public uint config_id;

		public BCAPJEOLFPI _003C_003E4__this;

		internal void EGNOKNBPFOB(GameObject go)
		{
			PunchCharacter punchCharacter = go.AddComponent<PunchCharacter>();
			punchCharacter.IsCommander = false;
			punchCharacter.MKOJLJMCPPG(location, gun_id, clothes_id, config_id);
			if (location == DEKMCBGGKNC.P1)
			{
				_003C_003E4__this.PBPEJANPNLF = punchCharacter;
				_003C_003E4__this.PBPEJANPNLF.DFLIFNGMPOB(AJFOPBEKJPA: true);
			}
			else
			{
				_003C_003E4__this.PPOOFHHEHBF = punchCharacter;
				_003C_003E4__this.PPOOFHHEHBF.DFLIFNGMPOB(AJFOPBEKJPA: false);
				go.transform.localPosition = new Vector3((float)NBNIDKMHOMD.JHJBAOOLLJJ.IFGNKKGKGJI[0], (float)NBNIDKMHOMD.JHJBAOOLLJJ.IFGNKKGKGJI[1], (float)NBNIDKMHOMD.JHJBAOOLLJJ.IFGNKKGKGJI[2]);
				go.transform.localEulerAngles = new Vector3((float)NBNIDKMHOMD.JHJBAOOLLJJ.MLACJGLGHAL[0], (float)NBNIDKMHOMD.JHJBAOOLLJJ.MLACJGLGHAL[1], (float)NBNIDKMHOMD.JHJBAOOLLJJ.MLACJGLGHAL[2]);
			}
			_003C_003E4__this.ALFAKBMKKDN();
		}

		public ECHKFNBHANL()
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
	private sealed class AMMCILGOCED
	{
		public Action countdownCallback;

		public AMMCILGOCED()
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

	public static readonly string IBDHPIIMAFG = "Img_GymMain_Round1";

	public static readonly string AAEBJONGBOO = "Img_GymMain_Round2";

	public static readonly string NBINHMOMFGG = "Img_GymMain_Round3";

	public static readonly string IJAHDHLDGHJ = "Img_GymMain_Num1";

	public static readonly string CPHNEHJPJLK = "Img_GymMain_Num2";

	public static readonly string HBFGAJMBNCF = "Img_GymMain_Num3";

	public static readonly string PMIMGMNDPCG = "Icon_GymMain_Boxing";

	public GameObject IFPKLMLIDKP;

	public Animator NBKBOIHLIDO;

	public ParticleNumberDisplay PEJDFGJPMKC;

	public ParticleNumberDisplay CDDGFGOONJB;

	public List<GameObject> OOCFPEEOHPN = new List<GameObject>();

	public GameObject AAPLBJIPJHL;

	public GameObject CDBIIIBENNK;

	public GameObject GJBOGCHCBFE;

	private JLCPHBLGJAH OENHPMBDGMN;

	public IHEECBDNJGF AMHOMPHMAMP;

	public PunchCharacter PBPEJANPNLF;

	public PunchCharacter PPOOFHHEHBF;

	public int EMLKADMGMNC;

	public bool KBEBIGDGHIL;

	public DEKMCBGGKNC GGLDBOPHEGO;

	private readonly List<AJKNCHEJGEA> NCEDKJFDEKF = new List<AJKNCHEJGEA>();

	private readonly Dictionary<Animator, float> NPEJNCJNGDE = new Dictionary<Animator, float>();

	private bool IDAIPKCBGBJ;

	private bool KJOIANAFOCC;

	private float NAKEPMDDPLE = 1f;

	public readonly uint DCGNDCPPAJK = 1u;

	public uint JNIAPFDBJEE;

	public readonly uint AMMHNCPBOCE = 2u;

	public uint ILOLEHDCOJK;

	public bool DDENOLMEKLB;

	private bool CGDFHEFIKMH;

	private string KCELEMMNBHO = "";

	public override GameObject NHFPOLCKGMJ => IFPKLMLIDKP;

	public override ELCLECKEIGP.BBPACABGNMM NCOMDIFMKLO => ELCLECKEIGP.BBPACABGNMM.Punch;

	public JLCPHBLGJAH KPKAJIIDBMD
	{
		get
		{
			if (OENHPMBDGMN == null)
			{
				OENHPMBDGMN = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<JLCPHBLGJAH>(LODPNJFOIBN.UIGymMainPanel);
			}
			return OENHPMBDGMN;
		}
	}

	public bool DLOAANEBBBJ => CGDFHEFIKMH;

	public void PAFJKKIFBFI()
	{
		if (GGPKDNJFKHM == IHGPNMHCOND.Spectate)
		{
			JNIAPFDBJEE = OLAPMDEDFHL.PDEEOEDOEGA[DCGNDCPPAJK];
			ILOLEHDCOJK = OLAPMDEDFHL.PDEEOEDOEGA[AMMHNCPBOCE];
			DDENOLMEKLB = false;
		}
	}

	private void GKONMLCLPCL()
	{
		GameObject gameObject = NBNIDKMHOMD.GEDLEHMGMEM("Lobby_Punch_Score_Fitnessgame_number_1");
		gameObject.transform.SetParent(IFPKLMLIDKP.transform);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localEulerAngles = Vector3.zero;
		OOCFPEEOHPN.Add(gameObject);
		PEJDFGJPMKC = gameObject.GetComponent<ParticleNumberDisplay>();
		GameObject gameObject2 = NBNIDKMHOMD.GEDLEHMGMEM("Lobby_Punch_Score_Fitnessgame_number_2");
		gameObject2.transform.SetParent(IFPKLMLIDKP.transform);
		gameObject2.transform.localPosition = Vector3.zero;
		gameObject2.transform.localEulerAngles = Vector3.zero;
		OOCFPEEOHPN.Add(gameObject2);
		CDDGFGOONJB = gameObject2.GetComponent<ParticleNumberDisplay>();
		AAPLBJIPJHL = NBNIDKMHOMD.GEDLEHMGMEM("Lobby_Punch_Score_Fitnessgame");
		OOCFPEEOHPN.Add(AAPLBJIPJHL);
		AAPLBJIPJHL.transform.SetParent(IFPKLMLIDKP.transform);
		AAPLBJIPJHL.transform.localPosition = Vector3.zero;
		AAPLBJIPJHL.transform.localEulerAngles = Vector3.zero;
		AAPLBJIPJHL.KJKHOEOBEPE(JLDANEKNAAH: false);
		CDBIIIBENNK = NBNIDKMHOMD.GEDLEHMGMEM("Lobby_Punch_Highscore_Fitnessgame");
		OOCFPEEOHPN.Add(CDBIIIBENNK);
		CDBIIIBENNK.transform.SetParent(IFPKLMLIDKP.transform);
		CDBIIIBENNK.transform.localPosition = Vector3.zero;
		CDBIIIBENNK.transform.localEulerAngles = Vector3.zero;
		CDBIIIBENNK.KJKHOEOBEPE(JLDANEKNAAH: false);
		GJBOGCHCBFE = NBNIDKMHOMD.GEDLEHMGMEM("Lobby_Punch_Fitnessgame_Feature_Time");
		OOCFPEEOHPN.Add(GJBOGCHCBFE);
		GJBOGCHCBFE.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BKANDEMDIOE.transform);
		GJBOGCHCBFE.transform.localPosition = Vector3.zero;
		GJBOGCHCBFE.transform.localEulerAngles = Vector3.zero;
		GJBOGCHCBFE.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	[CompilerGenerated]
	private void FHBJJFGBNEK(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	public void GBIKHFDCMOH()
	{
		PBPEJANPNLF.HGBJKAOAJAA();
		NBKBOIHLIDO.SetTrigger("BuildUp");
	}

	public void KIGKOPLNLKK(int HOLGLJJKALN, DEKMCBGGKNC CIFGCLAPDHI)
	{
		JLJPLNKNJLE = HNHIDOKIEJN.Playing;
		AMHOMPHMAMP = IHEECBDNJGF.WaitingStart;
		EMLKADMGMNC = HOLGLJJKALN;
		DDENOLMEKLB = false;
		if (CIFGCLAPDHI == DEKMCBGGKNC.P1)
		{
			KBEBIGDGHIL = true;
			PBPEJANPNLF.IsPlaying = true;
			PPOOFHHEHBF.IsPlaying = false;
			ILLCLJALIEK(PBPEJANPNLF);
		}
		else
		{
			KBEBIGDGHIL = false;
			PBPEJANPNLF.IsPlaying = false;
			PPOOFHHEHBF.IsPlaying = true;
			ILLCLJALIEK(PPOOFHHEHBF);
		}
	}

	private void IFPCFGGADGF()
	{
		if (!(NBKBOIHLIDO == null))
		{
			GJBOGCHCBFE.KJKHOEOBEPE(JLDANEKNAAH: false);
			NBKBOIHLIDO.speed = NAKEPMDDPLE;
			NBKBOIHLIDO.ResetTrigger("BuildUp");
			NBKBOIHLIDO.ResetTrigger("HitSuccess");
			NBKBOIHLIDO.ResetTrigger("HitMiss");
			NBKBOIHLIDO.Rebind();
			NBKBOIHLIDO.Update(0f);
		}
	}

	public override void BFAOGNLPNCA()
	{
		JLJPLNKNJLE = HNHIDOKIEJN.Win;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: true);
		if (GGPKDNJFKHM == IHGPNMHCOND.PvE)
		{
			int num = PBPEJANPNLF.CMJGPFOLJMO + PBPEJANPNLF.JCKKPBJEJBF;
			int num2 = PPOOFHHEHBF.CMJGPFOLJMO + PPOOFHHEHBF.JCKKPBJEJBF;
			bool flag = num > num2;
			ADIKKCHCGNJ.OPMIKGLCGGL lCHDHKPOFMB = new ADIKKCHCGNJ.OPMIKGLCGGL(ELCLECKEIGP.BBPACABGNMM.Punch, NAJIIMOICOE, AHLGHOCIAHN: false, flag, PPOOFHHEHBF.NpcId, (uint)num);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGymSettlementDialog, lCHDHKPOFMB);
			Singleton<ELCLECKEIGP>.Instance.PJALCGICFCL(DGONGLMBHNI.Normal, NAJIIMOICOE, flag, (uint)num);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GymMiniGamesLog, null, new KFAJHNKBLPC(Singleton<ELCLECKEIGP>.Instance.OKGGAIJMDKK, 1u, NAJIIMOICOE, flag ? 1u : 2u, 0u, 0u, (uint)num, (uint)num2));
		}
		else
		{
			bool flag2 = GGLDBOPHEGO == DEKMCBGGKNC.P1;
			PunchCharacter punchCharacter = (flag2 ? PBPEJANPNLF : PPOOFHHEHBF);
			PunchCharacter punchCharacter2 = (flag2 ? PPOOFHHEHBF : PBPEJANPNLF);
			int num3 = punchCharacter.CMJGPFOLJMO + punchCharacter.JCKKPBJEJBF;
			int num4 = punchCharacter2.CMJGPFOLJMO + punchCharacter2.JCKKPBJEJBF;
			bool flag3 = num3 > num4;
			ADIKKCHCGNJ.OPMIKGLCGGL lCHDHKPOFMB2 = new ADIKKCHCGNJ.OPMIKGLCGGL(ELCLECKEIGP.BBPACABGNMM.Punch, NAJIIMOICOE, AHLGHOCIAHN: true, flag3, punchCharacter.NpcId, (uint)num3);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGymSettlementDialog, lCHDHKPOFMB2);
			Singleton<ELCLECKEIGP>.Instance.PJALCGICFCL(DGONGLMBHNI.Witness, NAJIIMOICOE, flag3, (uint)num3);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GymMiniGamesLog, null, new KFAJHNKBLPC(Singleton<ELCLECKEIGP>.Instance.OKGGAIJMDKK, 1u, NAJIIMOICOE, flag3 ? 1u : 2u, 1u, punchCharacter.NpcId, (uint)num3, (uint)num4));
		}
	}

	private void ENIFOJOPJDM()
	{
		NBNIDKMHOMD.CMGBJAIPCCG(NCOMDIFMKLO, NBNIDKMHOMD.JADONKPCMIH, 0u, NHFPOLCKGMJ.transform, (GameObject PJIBLJBPEAO) =>
		{
			PBPEJANPNLF = PJIBLJBPEAO.AddComponent<PunchCharacter>();
			PBPEJANPNLF.FGNKFNPEHPL();
			CPDBODHHDEH(PBPEJANPNLF);
			ALFAKBMKKDN();
		});
	}

	public void MGKPAAIEMJG(bool FFPOBENLABA)
	{
		if (DDENOLMEKLB || JNIAPFDBJEE == 0)
		{
			return;
		}
		DDENOLMEKLB = true;
		JNIAPFDBJEE--;
		if (FFPOBENLABA)
		{
			PunchCharacter punchCharacter = AFJDPFENFPL();
			if (punchCharacter.IsMiss)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.UseItemFail, null, null);
				return;
			}
			LDPLGBPOENO dataById = LKPKEOCIFAI.MHKIOEJMGMG.GetDataById(DCGNDCPPAJK);
			punchCharacter.OGNAPABJGKA(EMLKADMGMNC, (int)dataById.CHLOOJCBMLD[0], (int)dataById.CHLOOJCBMLD[1]);
			Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.UseItemSuccess, null, null);
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.UseItemFail, null, null);
		}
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
		JCPLGJHIHGF = new GameObject("LobbyFitnessPunchGame");
		IFPKLMLIDKP = NBNIDKMHOMD.EEFILFIGFMP(NCOMDIFMKLO, JCPLGJHIHGF.transform, DEKMCBGGKNC.P1);
		if (IFPKLMLIDKP != null)
		{
			NBKBOIHLIDO = IFPKLMLIDKP.GetComponent<Animator>();
			if (NBKBOIHLIDO != null)
			{
				NAKEPMDDPLE = NBKBOIHLIDO.speed;
			}
			GKONMLCLPCL();
		}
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

	private void KGHHIODIKPB()
	{
		for (int num = NCEDKJFDEKF.Count - 1; num >= 0; num--)
		{
			AJKNCHEJGEA aJKNCHEJGEA = NCEDKJFDEKF.get_Item(num);
			if (aJKNCHEJGEA == null || aJKNCHEJGEA.LLLONELJNAG || aJKNCHEJGEA.FEIPBNPOGBJ)
			{
				NCEDKJFDEKF.RemoveAt(num);
			}
		}
	}

	[CompilerGenerated]
	private void FECLPCJEEOO(GameObject PJIBLJBPEAO)
	{
		PBPEJANPNLF = PJIBLJBPEAO.AddComponent<PunchCharacter>();
		PBPEJANPNLF.FGNKFNPEHPL();
		CPDBODHHDEH(PBPEJANPNLF);
		ALFAKBMKKDN();
	}

	[CompilerGenerated]
	private void OAODAFMLDHB(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	public float BOPNKMOJOOE(DEKMCBGGKNC CIFGCLAPDHI)
	{
		float num = 0f;
		PunchCharacter punchCharacter;
		PunchCharacter punchCharacter2;
		if (CIFGCLAPDHI == DEKMCBGGKNC.P1)
		{
			punchCharacter = PBPEJANPNLF;
			punchCharacter2 = PPOOFHHEHBF;
		}
		else
		{
			punchCharacter = PPOOFHHEHBF;
			punchCharacter2 = PBPEJANPNLF;
		}
		if (punchCharacter.IsMiss)
		{
			punchCharacter.CHMMIADNOPA();
			NBKBOIHLIDO.SetTrigger("HitMiss");
			punchCharacter2.CDDGBELOGMB();
			num = PunchCharacter.HitMissTime;
		}
		else
		{
			punchCharacter.CIAGPJHLFNP();
			NBKBOIHLIDO.SetTrigger("HitSuccess");
			num = PunchCharacter.HitSuccessTime;
		}
		if (punchCharacter.IsPerfect)
		{
			punchCharacter2.COOGGBIKINM();
		}
		return num;
	}

	public override void LNDPINBLLDM()
	{
		if (JLJPLNKNJLE == HNHIDOKIEJN.None)
		{
			return;
		}
		NBNIDKMHOMD.ABJHICLFNEM();
		Singleton<NBNIDKMHOMD>.Instance.HIKIPANDFNI();
		OECENOIDMFL();
		GCCHKLHKDGH(BFHPNFMMFLN: false);
		JLJPLNKNJLE = HNHIDOKIEJN.None;
		if (PBPEJANPNLF != null)
		{
			PBPEJANPNLF.JJAOIBHCNFJ();
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PBPEJANPNLF.gameObject);
			PBPEJANPNLF = null;
		}
		if (PPOOFHHEHBF != null)
		{
			PPOOFHHEHBF.JJAOIBHCNFJ();
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PPOOFHHEHBF.gameObject);
			PPOOFHHEHBF = null;
		}
		foreach (GameObject item in OOCFPEEOHPN)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
		}
		if (IFPKLMLIDKP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IFPKLMLIDKP);
			IFPKLMLIDKP = null;
		}
		if (JCPLGJHIHGF != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JCPLGJHIHGF);
		}
		KCELEMMNBHO = "";
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<JBMPEAODOLC>();
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGymMainPanel);
		CGBMGEDJEOK.GIHGGCIHBLK(30143);
		NBNIDKMHOMD.LGLMMKLNLPD(1f);
	}

	public void DPAEFJIFNKO()
	{
		AMHOMPHMAMP = IHEECBDNJGF.Qte;
	}

	public void AHNNHLDFFJO(bool FFPOBENLABA)
	{
		if (!DDENOLMEKLB && ILOLEHDCOJK != 0)
		{
			DDENOLMEKLB = true;
			ILOLEHDCOJK--;
			if (FFPOBENLABA)
			{
				LDPLGBPOENO dataById = LKPKEOCIFAI.MHKIOEJMGMG.GetDataById(AMMHNCPBOCE);
				AFJDPFENFPL().OGNAPABJGKA(EMLKADMGMNC, (int)(0 - dataById.CHLOOJCBMLD[0]), (int)(0 - dataById.CHLOOJCBMLD[1]));
				Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.UseItemSuccess, null, null);
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.UseItemFail, null, null);
			}
		}
	}

	public override void JOLEDCPEHGK()
	{
		if (JLJPLNKNJLE == HNHIDOKIEJN.Pause)
		{
			JLJPLNKNJLE = HNHIDOKIEJN.Playing;
			HDABLNGAFJM(BFHPNFMMFLN: false);
			GCCHKLHKDGH(BFHPNFMMFLN: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: true);
		}
	}

	public void OECENOIDMFL()
	{
		for (int num = NCEDKJFDEKF.Count - 1; num >= 0; num--)
		{
			NCEDKJFDEKF.get_Item(num)?.OFCHJEBIIKP();
		}
		NCEDKJFDEKF.Clear();
		IDAIPKCBGBJ = false;
	}

	public override void CGCIJAFOEMM()
	{
		if (JLJPLNKNJLE == HNHIDOKIEJN.Playing)
		{
			JLJPLNKNJLE = HNHIDOKIEJN.Pause;
			HDABLNGAFJM(BFHPNFMMFLN: true);
			GCCHKLHKDGH(BFHPNFMMFLN: true);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: true);
		}
	}

	public void KEBGKAJEMGP(bool JMIBAFKJDJF)
	{
		GJBOGCHCBFE.KJKHOEOBEPE(JMIBAFKJDJF);
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBAJNFKKENH() is CEFCAHJJAIO cEFCAHJJAIO)
		{
			if (JMIBAFKJDJF)
			{
				cEFCAHJJAIO.MDOIDNMCBKP();
			}
			else
			{
				cEFCAHJJAIO.FPDFDGJPHCL();
			}
		}
	}

	public PunchCharacter AFJDPFENFPL()
	{
		if (KBEBIGDGHIL)
		{
			return PBPEJANPNLF;
		}
		return PPOOFHHEHBF;
	}

	public void OJBJKIHEPMP(int INBEPFFJIJG)
	{
		PEJDFGJPMKC.LALIFMGACMD(INBEPFFJIJG, () =>
		{
			CGBMGEDJEOK.GIHGGCIHBLK(1021173);
		});
		if (INBEPFFJIJG > 0)
		{
			CGBMGEDJEOK.GIHGGCIHBLK(1021120);
			AAPLBJIPJHL.KJKHOEOBEPE(JLDANEKNAAH: false);
			AAPLBJIPJHL.KJKHOEOBEPE(JLDANEKNAAH: true);
			DOBIAJNPECM(1.5f, (object o) =>
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.HitDisplayShowEnd, null, null);
			});
		}
	}

	private void JIENJHBHCPN(DEKMCBGGKNC CIFGCLAPDHI)
	{
		ECHKFNBHANL CS_0024_003C_003E8__locals27 = new ECHKFNBHANL();
		CS_0024_003C_003E8__locals27.location = CIFGCLAPDHI;
		CS_0024_003C_003E8__locals27._003C_003E4__this = this;
		uint num = 0u;
		CS_0024_003C_003E8__locals27.clothes_id = 0u;
		CS_0024_003C_003E8__locals27.gun_id = 0u;
		CS_0024_003C_003E8__locals27.config_id = 0u;
		if (GGPKDNJFKHM == IHGPNMHCOND.PvE)
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(NLMCIKOMFNK.NFNNCOGKONI);
			CS_0024_003C_003E8__locals27.clothes_id = NLMCIKOMFNK.NFNNCOGKONI;
			num = dataById.DHHOFLAJEIH;
			CS_0024_003C_003E8__locals27.gun_id = NLMCIKOMFNK.KOPEKKOAHAD;
			CS_0024_003C_003E8__locals27.config_id = NLMCIKOMFNK.EHPGDGCOFFM;
		}
		else if (CS_0024_003C_003E8__locals27.location == DEKMCBGGKNC.P1)
		{
			OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(OLAPMDEDFHL.KENHNJAEDFL);
			CS_0024_003C_003E8__locals27.clothes_id = OLAPMDEDFHL.KENHNJAEDFL;
			num = dataById2.DHHOFLAJEIH;
			CS_0024_003C_003E8__locals27.gun_id = OLAPMDEDFHL.PEFIKOHHFCA;
			CS_0024_003C_003E8__locals27.config_id = OLAPMDEDFHL.JIEJEGEBNDJ;
		}
		else
		{
			OOEDOMCFFAM dataById3 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(OLAPMDEDFHL.MMKJDGLHHMH);
			CS_0024_003C_003E8__locals27.clothes_id = OLAPMDEDFHL.MMKJDGLHHMH;
			num = dataById3.DHHOFLAJEIH;
			CS_0024_003C_003E8__locals27.gun_id = OLAPMDEDFHL.LHHDFCELKMB;
			CS_0024_003C_003E8__locals27.config_id = OLAPMDEDFHL.PHDLJEFEJFD;
		}
		if (num == 0)
		{
			return;
		}
		NBNIDKMHOMD.CMGBJAIPCCG(NCOMDIFMKLO, CS_0024_003C_003E8__locals27.gun_id, CS_0024_003C_003E8__locals27.clothes_id, NHFPOLCKGMJ.transform, (GameObject go) =>
		{
			PunchCharacter punchCharacter = go.AddComponent<PunchCharacter>();
			punchCharacter.IsCommander = false;
			punchCharacter.MKOJLJMCPPG(CS_0024_003C_003E8__locals27.location, CS_0024_003C_003E8__locals27.gun_id, CS_0024_003C_003E8__locals27.clothes_id, CS_0024_003C_003E8__locals27.config_id);
			if (CS_0024_003C_003E8__locals27.location == DEKMCBGGKNC.P1)
			{
				CS_0024_003C_003E8__locals27._003C_003E4__this.PBPEJANPNLF = punchCharacter;
				CS_0024_003C_003E8__locals27._003C_003E4__this.PBPEJANPNLF.DFLIFNGMPOB(AJFOPBEKJPA: true);
			}
			else
			{
				CS_0024_003C_003E8__locals27._003C_003E4__this.PPOOFHHEHBF = punchCharacter;
				CS_0024_003C_003E8__locals27._003C_003E4__this.PPOOFHHEHBF.DFLIFNGMPOB(AJFOPBEKJPA: false);
				go.transform.localPosition = new Vector3((float)NBNIDKMHOMD.JHJBAOOLLJJ.IFGNKKGKGJI[0], (float)NBNIDKMHOMD.JHJBAOOLLJJ.IFGNKKGKGJI[1], (float)NBNIDKMHOMD.JHJBAOOLLJJ.IFGNKKGKGJI[2]);
				go.transform.localEulerAngles = new Vector3((float)NBNIDKMHOMD.JHJBAOOLLJJ.MLACJGLGHAL[0], (float)NBNIDKMHOMD.JHJBAOOLLJJ.MLACJGLGHAL[1], (float)NBNIDKMHOMD.JHJBAOOLLJJ.MLACJGLGHAL[2]);
			}
			CS_0024_003C_003E8__locals27._003C_003E4__this.ALFAKBMKKDN();
		});
	}

	public AJKNCHEJGEA DOBIAJNPECM(float LDFDKFBCNIF, Action<object> JJKNCOLEFOO, object DMLAAAJAFLL = null, int HCCFOHLOPNL = 1)
	{
		return KOCACJJNNBF(Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(LDFDKFBCNIF, JJKNCOLEFOO, DMLAAAJAFLL, HCCFOHLOPNL));
	}

	public override void IDAINAPMENK(Action EFEFGECBFIA, bool AKIAFKAPCIP = true)
	{
		KIIBCJPOLAO CS_0024_003C_003E8__locals10 = new KIIBCJPOLAO();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.showItemDialog = AKIAFKAPCIP;
		CS_0024_003C_003E8__locals10.onSelected = EFEFGECBFIA;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: true);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGymSelectChrDialog, new MDCBDLNMMKO.GDAFODPOOAE((bool isSupportLeft) =>
		{
			if (isSupportLeft)
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.GGLDBOPHEGO = DEKMCBGGKNC.P1;
			}
			else
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.GGLDBOPHEGO = DEKMCBGGKNC.P2;
			}
			CS_0024_003C_003E8__locals10._003C_003E4__this.CGDFHEFIKMH = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.SupportChrSelected, null, null);
			if (!CS_0024_003C_003E8__locals10.showItemDialog)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: false);
				CS_0024_003C_003E8__locals10.onSelected?.Invoke();
			}
			else
			{
				DALNMNILJPK.DNEOIPFGIAP lCHDHKPOFMB = new DALNMNILJPK.DNEOIPFGIAP
				{
					CKOEAFHBGGN = 0u,
					HGEGBGBIFDN = CS_0024_003C_003E8__locals10._003C_003E4__this.NAJIIMOICOE,
					HCPHHBEOLJF = () =>
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: false);
						CS_0024_003C_003E8__locals10.onSelected?.Invoke();
					}
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGymGameItemDialog, lCHDHKPOFMB);
			}
		}));
	}

	public void BPABDDMAJJH(PunchCharacter KNKKOKLLMCC)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.PunchCharacterHit, null, null);
		KEBGKAJEMGP(JMIBAFKJDJF: false);
		if (KNKKOKLLMCC.IsPlaying)
		{
			if (KNKKOKLLMCC.IsPerfect)
			{
				KNKKOKLLMCC.HKAMKHAMFFP();
			}
			else if (!KNKKOKLLMCC.IsMiss)
			{
				KNKKOKLLMCC.JGHPLIKNGOD();
			}
		}
	}

	private void CPDBODHHDEH(PunchCharacter KNKKOKLLMCC)
	{
		KNKKOKLLMCC.KGBCPENHEFJ();
	}

	public void ILLCLJALIEK(PunchCharacter KNKKOKLLMCC)
	{
		string text = ((Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male) ? "CommanderMale" : "CommanderFemale");
		if (!KNKKOKLLMCC.IsCommander)
		{
			text = HOMJKCMHFCE.NMLFEMACNPN(LKPKEOCIFAI.CJPJOENAHLN.GetDataById(KNKKOKLLMCC.NpcSkinId).DHHOFLAJEIH).FPGEFLMBLHH;
		}
		if (!KCELEMMNBHO.Equals(text))
		{
			KCELEMMNBHO = text;
			string lJOKKHADJFE = "Assets/ArtsResource/MNgame/MNgame_punch/Object/Lobby_Fitness_dynameterA/" + text + "/" + text + "_Animator.overrideController";
			RuntimeAnimatorController runtimeAnimatorController = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE);
			if (runtimeAnimatorController != null)
			{
				NBKBOIHLIDO.runtimeAnimatorController = runtimeAnimatorController;
			}
		}
	}

	public AJKNCHEJGEA KOCACJJNNBF(AJKNCHEJGEA IGGJIGCDGHA)
	{
		if (IGGJIGCDGHA == null)
		{
			return null;
		}
		KGHHIODIKPB();
		if (!NCEDKJFDEKF.Contains(IGGJIGCDGHA))
		{
			NCEDKJFDEKF.Add(IGGJIGCDGHA);
		}
		if (IDAIPKCBGBJ)
		{
			IGGJIGCDGHA.GGEDAFGGFOG();
		}
		return IGGJIGCDGHA;
	}

	public void PFALDOBDPCH()
	{
		if (KBEBIGDGHIL)
		{
			PBPEJANPNLF.transform.localPosition = NBNIDKMHOMD.MJAAKLKJHND(NCOMDIFMKLO, PBPEJANPNLF.NpcId);
			PBPEJANPNLF.transform.localEulerAngles = NBNIDKMHOMD.DDOIKAPBMPE(NCOMDIFMKLO, PBPEJANPNLF.NpcId);
			PBPEJANPNLF.DFLIFNGMPOB(AJFOPBEKJPA: true);
			if (!PBPEJANPNLF.IsCommander)
			{
				DOBIAJNPECM(1f, (object BPHHALPPCME) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Invalid branch target*/;
				});
			}
			PPOOFHHEHBF.transform.localPosition = new Vector3((float)NBNIDKMHOMD.JHJBAOOLLJJ.IFGNKKGKGJI[0], (float)NBNIDKMHOMD.JHJBAOOLLJJ.IFGNKKGKGJI[1], (float)NBNIDKMHOMD.JHJBAOOLLJJ.IFGNKKGKGJI[2]);
			PPOOFHHEHBF.transform.localEulerAngles = new Vector3((float)NBNIDKMHOMD.JHJBAOOLLJJ.MLACJGLGHAL[0], (float)NBNIDKMHOMD.JHJBAOOLLJJ.MLACJGLGHAL[1], (float)NBNIDKMHOMD.JHJBAOOLLJJ.MLACJGLGHAL[2]);
			PPOOFHHEHBF.DFLIFNGMPOB(AJFOPBEKJPA: false);
			return;
		}
		PPOOFHHEHBF.transform.localPosition = NBNIDKMHOMD.MJAAKLKJHND(NCOMDIFMKLO, PPOOFHHEHBF.NpcId);
		PPOOFHHEHBF.transform.localEulerAngles = NBNIDKMHOMD.DDOIKAPBMPE(NCOMDIFMKLO, PPOOFHHEHBF.NpcId);
		PPOOFHHEHBF.DFLIFNGMPOB(AJFOPBEKJPA: true);
		if (!PPOOFHHEHBF.IsCommander)
		{
			DOBIAJNPECM(1f, (object BPHHALPPCME) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid branch target*/;
			});
		}
		PBPEJANPNLF.transform.localPosition = new Vector3((float)NBNIDKMHOMD.JHJBAOOLLJJ.IFGNKKGKGJI[0], (float)NBNIDKMHOMD.JHJBAOOLLJJ.IFGNKKGKGJI[1], (float)NBNIDKMHOMD.JHJBAOOLLJJ.IFGNKKGKGJI[2]);
		PBPEJANPNLF.transform.localEulerAngles = new Vector3((float)NBNIDKMHOMD.JHJBAOOLLJJ.MLACJGLGHAL[0], (float)NBNIDKMHOMD.JHJBAOOLLJJ.MLACJGLGHAL[1], (float)NBNIDKMHOMD.JHJBAOOLLJJ.MLACJGLGHAL[2]);
		PBPEJANPNLF.DFLIFNGMPOB(AJFOPBEKJPA: false);
	}

	private void HDABLNGAFJM(bool BFHPNFMMFLN)
	{
		IDAIPKCBGBJ = BFHPNFMMFLN;
		KGHHIODIKPB();
		for (int num = NCEDKJFDEKF.Count - 1; num >= 0; num--)
		{
			if (BFHPNFMMFLN)
			{
				NCEDKJFDEKF.get_Item(num).GGEDAFGGFOG();
			}
			else
			{
				NCEDKJFDEKF.get_Item(num).IJMGCDPDGDA();
			}
		}
	}

	public static string EAJLFFBHIIH(int HOLGLJJKALN)
	{
		switch (HOLGLJJKALN)
		{
		case 1:
			return IBDHPIIMAFG;
		case 2:
			return AAEBJONGBOO;
		case 3:
			return NBINHMOMFGG;
		default:
			LoggerHelper.Error($"回合数错误，检查round = {HOLGLJJKALN}");
			return IBDHPIIMAFG;
		}
	}

	public void GCAHMOBAGGC()
	{
		AMHOMPHMAMP = IHEECBDNJGF.BuildUp;
		GBIKHFDCMOH();
	}

	public void BJCOFBHLDGM()
	{
		PBPEJANPNLF.transform.localPosition = NBNIDKMHOMD.MJAAKLKJHND(NCOMDIFMKLO, PBPEJANPNLF.NpcId);
		PBPEJANPNLF.transform.localEulerAngles = NBNIDKMHOMD.DDOIKAPBMPE(NCOMDIFMKLO, PBPEJANPNLF.NpcId);
		PBPEJANPNLF.DFLIFNGMPOB(AJFOPBEKJPA: true);
		PPOOFHHEHBF.transform.localPosition = new Vector3((float)NBNIDKMHOMD.JHJBAOOLLJJ.IFGNKKGKGJI[0], (float)NBNIDKMHOMD.JHJBAOOLLJJ.IFGNKKGKGJI[1], (float)NBNIDKMHOMD.JHJBAOOLLJJ.IFGNKKGKGJI[2]);
		PPOOFHHEHBF.transform.localEulerAngles = new Vector3((float)NBNIDKMHOMD.JHJBAOOLLJJ.MLACJGLGHAL[0], (float)NBNIDKMHOMD.JHJBAOOLLJJ.MLACJGLGHAL[1], (float)NBNIDKMHOMD.JHJBAOOLLJJ.MLACJGLGHAL[2]);
		PPOOFHHEHBF.DFLIFNGMPOB(AJFOPBEKJPA: false);
	}

	private void GCCHKLHKDGH(bool BFHPNFMMFLN)
	{
		if (KJOIANAFOCC == BFHPNFMMFLN)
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
		KJOIANAFOCC = BFHPNFMMFLN;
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
		}
		NBNIDKMHOMD.ABJHICLFNEM();
		GGPKDNJFKHM = FBEMKFCFKCF;
		base.NAJIIMOICOE = NAJIIMOICOE;
		PAFJKKIFBFI();
		IKPOCJIJLJA();
	}

	private void BEIINPNAOKO()
	{
		NLMCIKOMFNK = null;
		OLAPMDEDFHL = null;
		CGDFHEFIKMH = false;
	}

	public void HLDLNNNCPOE()
	{
		CDBIIIBENNK.KJKHOEOBEPE(JLDANEKNAAH: false);
		CDBIIIBENNK.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void OJKEJHNJANA(int INBEPFFJIJG)
	{
		CDDGFGOONJB.LALIFMGACMD(INBEPFFJIJG);
	}

	public void HEGLNIOBMKM()
	{
		FBGAEJDMAPM CS_0024_003C_003E8__locals5 = new FBGAEJDMAPM();
		CS_0024_003C_003E8__locals5.npcCharacter = AFJDPFENFPL();
		CS_0024_003C_003E8__locals5.npcCharacter.LCFDDEKBCID(EMLKADMGMNC);
		CS_0024_003C_003E8__locals5.npcCharacter.HGBJKAOAJAA();
		Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.NpcBuildUpStart, null, CS_0024_003C_003E8__locals5.npcCharacter);
		NBKBOIHLIDO.SetTrigger("BuildUp");
		DOBIAJNPECM(PunchCharacter.BuildUpTime, (object o) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.NpcBuildUpEnd, null, CS_0024_003C_003E8__locals5.npcCharacter);
		});
	}

	private void ALFAKBMKKDN()
	{
		if (!(PBPEJANPNLF == null) && !(PPOOFHHEHBF == null))
		{
			_ = GGPKDNJFKHM;
			ILLCLJALIEK(PBPEJANPNLF);
			NBNIDKMHOMD.OEECHHOMKMC(this);
		}
	}

	public unsafe override void BNBHFBPAMNB()
	{
		AMMCILGOCED CS_0024_003C_003E8__locals3 = new AMMCILGOCED();
		OECENOIDMFL();
		GCCHKLHKDGH(BFHPNFMMFLN: false);
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBAJNFKKENH() is CEFCAHJJAIO cEFCAHJJAIO)
		{
			cEFCAHJJAIO.KAIGKLBFGFE();
		}
		if (GGPKDNJFKHM == IHGPNMHCOND.Spectate)
		{
			PAFJKKIFBFI();
			CGDFHEFIKMH = false;
		}
		PBPEJANPNLF.HBGHGKJEBNF();
		PPOOFHHEHBF.HBGHGKJEBNF();
		ILLCLJALIEK(PBPEJANPNLF);
		IFPCFGGADGF();
		JLJPLNKNJLE = HNHIDOKIEJN.Countdown;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: true);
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
			Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.BeginCountdown, null, CS_0024_003C_003E8__locals3.countdownCallback);
		}
	}

	public static string JFILCJIAEHB(int HOLGLJJKALN)
	{
		switch (HOLGLJJKALN)
		{
		case 1:
			return IJAHDHLDGHJ;
		case 2:
			return CPHNEHJPJLK;
		case 3:
			return HBFGAJMBNCF;
		default:
			LoggerHelper.Error($"回合数错误，检查round = {HOLGLJJKALN}");
			return IJAHDHLDGHJ;
		}
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
		KGHHIODIKPB();
		_ = JLJPLNKNJLE;
	}
}
