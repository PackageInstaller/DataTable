using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using Lobby.World;
using LogEngine;
using UnityEngine;
using UnityEngine.Playables;

public class EPFAKANPPBH : PNIJFNJEHDI
{
	[CompilerGenerated]
	private sealed class CNEPCDNCLJM
	{
		public uint avg3dPlayedTime;

		internal void HGEIOHGHDLA(object obj)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.BPCKGOLHHEJ(IOPLHJCIIAN: true);
			LoggerHelper.Info("AVG3D on asmr StopAVG3D");
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.JCEACOAHIKO(avg3dPlayedTime);
			AVG3DMainSystem.IMEHFOJFKKB.ALDDGIOOJEO();
		}

		public CNEPCDNCLJM()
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
	private sealed class GJBAPHGGLGJ
	{
		public EPFAKANPPBH _003C_003E4__this;

		public float voice;

		public float effect;

		public float ambient;

		public float music;

		internal void JMFDEOBDICJ(object o)
		{
			_003C_003E4__this.PKJIFPDPCCD(3, 0, voice, effect, ambient, music);
		}

		public GJBAPHGGLGJ()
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

	private uint BPIINPOBIOD;

	private uint PHPAFOKEFKJ;

	private int IDANKGBDHEM;

	private uint JGKGKKDCHOH;

	private bool GMMLMOPDFAK;

	public uint MNLJJIKCHKK;

	private bool NIEBHHKIMAA;

	private bool MJEJNCOMALH;

	private bool MNGKLEOKEAK;

	public int BJBKGDJFIDJ;

	public int LBOMOAGMIFG;

	private int ABJBFFFLIAJ = 2;

	private string DPIGNFCONPB = "Assets/ConfigPrefab/Nonbattle_Timeline/Lobby_Timeline/CommanderLobby/Lobby_CommanderNeutral_Asmr.prefab";

	private PlayableDirector KNPGBEBCLGF;

	public KIFAHDCJPML ALMDFNGMAJH;

	private bool OKKDEJOJCGF;

	private uint MJHAPAHLLFH;

	private uint KOFNANKBOKA;

	private uint ACLEGMCNKCF;

	private AJKNCHEJGEA BDIONDOFKJO;

	public uint AGCBHDIAJLG => BPIINPOBIOD;

	public uint PHDPCLGKBEA => PHPAFOKEFKJ;

	public int CMMPIOAIOKE => IDANKGBDHEM;

	public bool NDFHFFMLHEH => GMMLMOPDFAK;

	public bool AGAFJEGICGL => NIEBHHKIMAA;

	public bool HBBEAFADBMK => MJEJNCOMALH;

	public bool DHPHLPBFIHD => MNGKLEOKEAK;

	public void FMNGPNEHGKO(bool FPOGNJHPOKP)
	{
		GMMLMOPDFAK = FPOGNJHPOKP;
	}

	public List<uint> HPBEPHFNHLA(string MKPPHJACPMI)
	{
		LKPKEOCIFAI.GOLJKKHFKPG.ForcePreLoadAll();
		List<uint> list = new List<uint>();
		string[] array = MKPPHJACPMI.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			if (string.IsNullOrEmpty(array[i]))
			{
				continue;
			}
			foreach (LOAFHNPIJMJ item in LKPKEOCIFAI.GOLJKKHFKPG.GetList())
			{
				if (BIMHIAPDNGO.JKGACNJEDDG(item) == array[i])
				{
					list.Add(item.BJHIGAPDGBP);
					break;
				}
			}
		}
		return list;
	}

	private void DLABIMGAIAI()
	{
		CGBMGEDJEOK.GIHGGCIHBLK(1020954);
	}

	public uint BKFJPIPEFNE()
	{
		return JGKGKKDCHOH;
	}

	public string LALLHDFNMOO(uint GLMHFKJLMDP)
	{
		return $"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_AsmrAvgRecord_{GLMHFKJLMDP}";
	}

	public static bool HDGILPEIDIH(uint FFGLGMOAAHO)
	{
		KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(FFGLGMOAAHO);
		if (dataById == null)
		{
			return false;
		}
		float MEEPBPJJGMN = float.MaxValue;
		return HDGILPEIDIH(dataById, out MEEPBPJJGMN);
	}

	public override void HDHBPLBCFEH()
	{
		AMCGACAOPNH(DGCBJKCMJHE: false);
	}

	public uint JCEACOAHIKO(uint MANLBPPPPAH)
	{
		return JGKGKKDCHOH = MANLBPPPPAH;
	}

	public void ADOBOENEAHG()
	{
		BIMHIAPDNGO bIMHIAPDNGO = new BIMHIAPDNGO(MJHAPAHLLFH);
		bIMHIAPDNGO.FOPAOAMGKIC = "WeddingAvg";
		bIMHIAPDNGO.PMKMNHMBHOP = true;
		bIMHIAPDNGO.LOBDJJIGDGJ = false;
		bIMHIAPDNGO.HADJFCGNIDN = true;
		bIMHIAPDNGO.HGLCEGCFIDG = true;
		bIMHIAPDNGO.AFIKNLDIJMI = false;
		bIMHIAPDNGO.BCOELJGOHMO = true;
		bIMHIAPDNGO.JAGIHOMJNHF(() =>
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.JKJLMKMMMCO(IHLBNNCELJB: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: true);
			Singleton<FBMILMFLJFI>.Instance.FANDBEMGLCM(OPAIOHOAACK.LobbyWedding, (AsyncOperation o) =>
			{
				LoggerHelper.Info($"场景卸载,Name = LobbyWedding,progress = {o.progress},down = {o.isDone}");
				if (o.isDone)
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbySkinWeddingDressPanel, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
					{
						Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.8f, (object op) =>
						{
							_ = 6;
							/*Error near IL_0001: Unknown opcode: 0xE5*/;
						});
					});
				}
			});
			Singleton<MessageSystemEx>.Instance.SendMessage(41309u, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(41321u, 1);
			MEOJCLILNJL();
		});
		AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
	}

	[CompilerGenerated]
	private void FDIFKGFOPCL()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.JKJLMKMMMCO(IHLBNNCELJB: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: true);
		Singleton<FBMILMFLJFI>.Instance.FANDBEMGLCM(OPAIOHOAACK.LobbyWedding, (AsyncOperation o) =>
		{
			LoggerHelper.Info($"场景卸载,Name = LobbyWedding,progress = {o.progress},down = {o.isDone}");
			if (o.isDone)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbySkinWeddingDressPanel, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
				{
					Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.8f, (object op) =>
					{
						_ = 6;
						/*Error near IL_0001: Unknown opcode: 0xE5*/;
					});
				});
			}
		});
		Singleton<MessageSystemEx>.Instance.SendMessage(41309u, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(41321u, 1);
		MEOJCLILNJL();
	}

	public void HAJHDMLGIJB(uint GLMHFKJLMDP, List<uint> NJMPPBDLBPJ, uint DFOJMJKMFLP = 4u)
	{
		List<uint> list = new List<uint>();
		string key = LALLHDFNMOO(GLMHFKJLMDP);
		string text = JDMKANNFHDL(GLMHFKJLMDP);
		if (!string.IsNullOrEmpty(text) && NJMPPBDLBPJ.Count < DFOJMJKMFLP)
		{
			string[] array = text.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				if (NJMPPBDLBPJ.Count + list.Count < DFOJMJKMFLP && !NJMPPBDLBPJ.Contains(uint.Parse(array[i])))
				{
					list.Add(uint.Parse(array[i]));
				}
			}
		}
		for (int j = 0; j < NJMPPBDLBPJ.Count; j++)
		{
			list.Add(NJMPPBDLBPJ.get_Item(j));
		}
		string text2 = "";
		int num = list.Count - 1;
		while (num >= 0 && num >= list.Count - DFOJMJKMFLP)
		{
			text2 = ((num != 0 && num != list.Count - DFOJMJKMFLP) ? (text2 + list.get_Item(num) + ",") : (text2 + list.get_Item(num)));
			num--;
		}
		PlayerPrefs.SetString(key, text2);
	}

	public void AMCGACAOPNH(bool DGCBJKCMJHE)
	{
		NIEBHHKIMAA = DGCBJKCMJHE;
	}

	public void NOLCIDDCPGL(uint AJOLKBDEEKI)
	{
		BPIINPOBIOD = AJOLKBDEEKI;
	}

	private void AOAOLMJNPGJ(string LJOKKHADJFE, Object BPHHALPPCME, object KFGMKBJHBGB)
	{
		LoggerHelper.Info("<color=red>[ASMR] OnLoadTimelineComplete</color>");
		GameObject gameObject = (GameObject)Object.Instantiate(BPHHALPPCME);
		KNPGBEBCLGF = gameObject.GetComponent<PlayableDirector>();
		PDNJDHNIIGA();
	}

	private void MEOJCLILNJL()
	{
		HPDEOKJPOGE hPDEOKJPOGE = new HPDEOKJPOGE
		{
			KOPEKKOAHAD = ACLEGMCNKCF,
			DHHOFLAJEIH = KOFNANKBOKA
		};
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.LobbyWeddingLog, null, hPDEOKJPOGE);
	}

	public void EMOGDIJFBAE(KIFAHDCJPML OKOLMHFAAHL)
	{
		ALMDFNGMAJH = OKOLMHFAAHL;
	}

	public string JDMKANNFHDL(uint GLMHFKJLMDP)
	{
		return PlayerPrefs.GetString(LALLHDFNMOO(GLMHFKJLMDP), "");
	}

	[CompilerGenerated]
	private void JEDLBJGACFG(BIMHIAPDNGO.ALGGFIHAGHD CBJNHMPKKCN)
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.JCEACOAHIKO((uint)CMMPIOAIOKE);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.AMCGACAOPNH(DGCBJKCMJHE: true);
	}

	public bool AMOGMBLHBGF(string GBPENAAFJII)
	{
		if (GBPENAAFJII == "LobbyASMR")
		{
			return true;
		}
		return false;
	}

	public bool OEBMDCNMAAH()
	{
		return HBBEAFADBMK;
	}

	public void AKHEBMGDLLL(uint KANBFHACCCK, uint NFNNCOGKONI = 0u)
	{
		LoggerHelper.Info("<color=red>[ASMR] LoadWeddingTimeline</color> - " + DPIGNFCONPB);
		OKKDEJOJCGF = true;
		MJHAPAHLLFH = KANBFHACCCK;
		if (NFNNCOGKONI != 0)
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(NFNNCOGKONI);
			KOFNANKBOKA = NFNNCOGKONI;
			ACLEGMCNKCF = dataById.AHIMLLJCLLP;
		}
		else
		{
			KOFNANKBOKA = 0u;
			ACLEGMCNKCF = 0u;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.JKJLMKMMMCO(IHLBNNCELJB: true);
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<GameObject>(DPIGNFCONPB, AOAOLMJNPGJ);
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
		Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DEnd, IHLDELEEGNP);
		Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DStart, LLHJIAMAHKO);
	}

	public void CNOGCICNGBH(int KCNEMJOFANK)
	{
		IDANKGBDHEM = KCNEMJOFANK;
		MNLJJIKCHKK = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		BJBKGDJFIDJ = 0;
		LBOMOAGMIFG = 0;
		ABJBFFFLIAJ = 2;
	}

	public void PKJIFPDPCCD(float EJEAFLAIJLG, float OEHBJHOIKDN, float IGLBPMHDBDM, float JGIMEEEBCHD)
	{
		GJBAPHGGLGJ CS_0024_003C_003E8__locals10 = new GJBAPHGGLGJ();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.voice = EJEAFLAIJLG;
		CS_0024_003C_003E8__locals10.effect = OEHBJHOIKDN;
		CS_0024_003C_003E8__locals10.ambient = IGLBPMHDBDM;
		CS_0024_003C_003E8__locals10.music = JGIMEEEBCHD;
		BDIONDOFKJO?.OFCHJEBIIKP();
		BDIONDOFKJO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object o) =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.PKJIFPDPCCD(3, 0, CS_0024_003C_003E8__locals10.voice, CS_0024_003C_003E8__locals10.effect, CS_0024_003C_003E8__locals10.ambient, CS_0024_003C_003E8__locals10.music);
		});
	}

	private void IHLDELEEGNP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (OKKDEJOJCGF)
		{
			return;
		}
		INLAKKOIMAP iNLAKKOIMAP = (INLAKKOIMAP)DKMPBDOFJNA.NGKDJOAJPGD;
		if (iNLAKKOIMAP == null)
		{
			return;
		}
		_ = iNLAKKOIMAP.BJHIGAPDGBP;
		_ = iNLAKKOIMAP.BPOBEPCMNIC;
		string fOPAOAMGKIC = iNLAKKOIMAP.FOPAOAMGKIC;
		if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.AMOGMBLHBGF(fOPAOAMGKIC))
		{
			return;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.JKJLMKMMMCO(IHLBNNCELJB: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: true);
		MAKGIIFNBEE content = new MAKGIIFNBEE
		{
			OMPKIALFHKL = AGCBHDIAJLG,
			DDPHLCLMCJM = (uint)(CMMPIOAIOKE / 60),
			FHGFCABIMMN = (uint)Mathf.RoundToInt(iNLAKKOIMAP.LEKOIKNENMC),
			HEONDKJHGLK = BJBKGDJFIDJ,
			PLBHLLMHMND = LBOMOAGMIFG,
			FOLNBIDNHLI = ABJBFFFLIAJ
		};
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.LobbyAsmrLog, null, content);
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
		bool flag = false;
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.DHPHLPBFIHD)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.JCEACOAHIKO(iNLAKKOIMAP.JPBDHEBDCGC);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyASMREndDialog);
			flag = true;
		}
		DLABIMGAIAI();
		Singleton<FBMILMFLJFI>.Instance.CLFPPLOHJMP(PHPAFOKEFKJ);
		AVG3DMainSystem.IMEHFOJFKKB.transform.localPosition = Vector3.zero;
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.NDFHFFMLHEH && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.DHPHLPBFIHD)
		{
			LoggerHelper.Error($"==OnAvg3DEnd ASMR 自动关闭游戏 PlatformLoginManager.Instance.QuitClient =  {MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.ACBDHLCBPJF()} - {MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.CMMPIOAIOKE}");
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
			Singleton<COGHNFFEMCF>.Instance.BFDGCPFNCKN((int errorCode) =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xAC*/;
			});
			return;
		}
		Singleton<COGHNFFEMCF>.Instance.BFDGCPFNCKN();
		if (!flag)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(2f, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(0f);
				Singleton<MessageSystemEx>.Instance.SendMessage(41309u, null);
			}, Ease.Linear, EECHJBEKAJE: false);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(41321u, 1);
	}

	public List<uint> ELFGAKHLHPL(uint GLMHFKJLMDP, uint DFOJMJKMFLP = 4u)
	{
		List<uint> list = new List<uint>();
		LALLHDFNMOO(GLMHFKJLMDP);
		string text = JDMKANNFHDL(GLMHFKJLMDP);
		if (!string.IsNullOrEmpty(text) && list.Count < DFOJMJKMFLP)
		{
			string[] array = text.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				if (list.Count < DFOJMJKMFLP)
				{
					list.Add(uint.Parse(array[i]));
				}
			}
		}
		return list;
	}

	public void BPCKGOLHHEJ(bool IOPLHJCIIAN)
	{
		MNGKLEOKEAK = IOPLHJCIIAN;
	}

	public static bool HDGILPEIDIH(KIFAHDCJPML JNDFOMBONDE, out float MEEPBPJJGMN)
	{
		MEEPBPJJGMN = float.MaxValue;
		if (JNDFOMBONDE == null)
		{
			return false;
		}
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ();
		if (null == gameObject)
		{
			return false;
		}
		_ = gameObject.transform.position;
		float num = LKPKEOCIFAI.IHMIGPPBMCB.FPBOHBPJEIK;
		if (JNDFOMBONDE.CDLGKICCMHO > (double)Mathf.Epsilon)
		{
			num = (float)JNDFOMBONDE.CDLGKICCMHO;
		}
		Vector3 a = Vector3.zero;
		LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(JNDFOMBONDE.ELMFPICBGKN);
		if (dataById != null)
		{
			a = dataById.KHIIAHDOGJN;
		}
		MEEPBPJJGMN = Vector3.Distance(a, gameObject.transform.position);
		if (MEEPBPJJGMN > num)
		{
			return false;
		}
		return true;
	}

	private void LLHJIAMAHKO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LoggerHelper.Info("==OnAvg3DStart");
		CJABGJDPIJP cJABGJDPIJP = (CJABGJDPIJP)DKMPBDOFJNA.NGKDJOAJPGD;
		if (cJABGJDPIJP != null)
		{
			string fOPAOAMGKIC = cJABGJDPIJP.FOPAOAMGKIC;
			LoggerHelper.Info("==OnAvg3DStart avgInfo = " + fOPAOAMGKIC);
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.AMOGMBLHBGF(fOPAOAMGKIC))
			{
				AVG3DMainSystem.IMEHFOJFKKB.ANAGPNKONCC();
			}
		}
	}

	public void PDNJDHNIIGA()
	{
		LoggerHelper.Info("<color=red>[ASMR] PlayTimeline</color>");
		if (KNPGBEBCLGF == null)
		{
			LoggerHelper.Info("<color=red>[ASMR PlayTimeline] _timelinePlayable == null </color>");
			return;
		}
		KNPGBEBCLGF.KJKHOEOBEPE(JLDANEKNAAH: true);
		KNPGBEBCLGF.stopped += JLOMEKCHBNB;
		KNPGBEBCLGF.Play();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<JBMPEAODOLC>();
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.05f);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: false);
		LoggerHelper.Info("<color=red>[ASMR] PlayTimeline  Success!!!</color>");
	}

	private void MJDFIAKKKLA(List<uint> OIMNBAJNPAA)
	{
		string text = "";
		for (int i = 0; i < OIMNBAJNPAA.Count; i++)
		{
			text += OIMNBAJNPAA.get_Item(i);
			text += ",";
		}
		LoggerHelper.Info("PlayAvgIds = " + text);
	}

	public override void DBACAELENFL()
	{
		base.DBACAELENFL();
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DEnd, IHLDELEEGNP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DStart, LLHJIAMAHKO);
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.HBBEAFADBMK)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.JKJLMKMMMCO(IHLBNNCELJB: false);
		}
	}

	private void PKJNOIAHKDF(IFDEINKBFDD AKBFJCBMECJ)
	{
		foreach (uint item in AKBFJCBMECJ.MHEGKKDEMMK)
		{
			LKIICGIDLKP dataById = LKPKEOCIFAI.CFADHGGIJPN.GetDataById(item);
			uint num = MEFPBKDAJMD.MEEBMGBABJH(dataById.IHCHOJFOAAJ);
			if (num == 0 || num == dataById.DKDMGMGNEEB)
			{
				CGBMGEDJEOK.GIHGGCIHBLK((int)dataById.DKDMGMGNEEB);
				ABJBFFFLIAJ = 2;
			}
			else if (num == dataById.GBONFMILDOA)
			{
				CGBMGEDJEOK.GIHGGCIHBLK((int)dataById.GBONFMILDOA);
				ABJBFFFLIAJ = 1;
			}
		}
	}

	public int JPJIPPDDCFP()
	{
		return IDANKGBDHEM / 900;
	}

	public static int CCNKMCEGOHN(RectTransform BKEBFFEMFKP)
	{
		Vector3[] array = new Vector3[4];
		BKEBFFEMFKP.GetWorldCorners(array);
		int result = 0;
		Vector3[] array2 = array;
		foreach (Vector3 vector in array2)
		{
			bool flag = EJNPKDAADCL(vector);
			Camera camera = Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA;
			if (null == camera)
			{
				flag = true;
			}
			if (!flag)
			{
				Vector3 vector2 = camera.WorldToViewportPoint(vector);
				if (vector2.x < 0f)
				{
					result = 1;
					break;
				}
				if (vector2.x > 1f)
				{
					result = 2;
					break;
				}
			}
		}
		return result;
	}

	public void JKJLMKMMMCO(bool IHLBNNCELJB)
	{
		MJEJNCOMALH = IHLBNNCELJB;
	}

	private void JLOMEKCHBNB(PlayableDirector BPNAMLNEDMJ)
	{
		if (OKKDEJOJCGF)
		{
			LoggerHelper.Info("====OnTimelinePlayableStopped,isWedding");
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: true);
			LoggerHelper.Info("====OpenLobbyWeddingScene");
			Singleton<FBMILMFLJFI>.Instance.NPIHNNMKMJO();
			HNENPLKLOCN();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: true);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.ADOBOENEAHG();
		}
		else
		{
			LoggerHelper.Info("====OnTimelinePlayableStopped");
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: true);
			LoggerHelper.Info("====OpenLobbyASMRScene");
			IFDEINKBFDD dataById = LKPKEOCIFAI.MLFLPKAFHGM.GetDataById(BPIINPOBIOD);
			OJOMBBPEAGF dataById2 = LKPKEOCIFAI.HFHLFPFBNEK.GetDataById(PHPAFOKEFKJ);
			string text = "";
			text = ((!MFOJJCADFLK.FNGCCMMKDEK(dataById.LPONCKMKGJO)) ? dataById.LPONCKMKGJO : dataById2.LPONCKMKGJO);
			Singleton<FBMILMFLJFI>.Instance.DCHIIPGDCFH(text);
			HNENPLKLOCN();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: true);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.BFHJFJAJPAC();
		}
	}

	public uint ACBDHLCBPJF()
	{
		return DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - MNLJJIKCHKK;
	}

	public void HNENPLKLOCN()
	{
		LoggerHelper.Info("====StopTimeline");
		if (!(KNPGBEBCLGF == null))
		{
			KNPGBEBCLGF.Stop();
			KNPGBEBCLGF.KJKHOEOBEPE(JLDANEKNAAH: false);
			KNPGBEBCLGF.stopped -= JLOMEKCHBNB;
			Object.Destroy(KNPGBEBCLGF.gameObject);
			KNPGBEBCLGF = null;
		}
	}

	public void BFHJFJAJPAC()
	{
		LoggerHelper.Info("====PlayAvg");
		IFDEINKBFDD dataById = LKPKEOCIFAI.MLFLPKAFHGM.GetDataById(BPIINPOBIOD);
		uint item = dataById.IOEOPLEFHBJ;
		uint num = dataById.APDFMFPFCGC;
		_ = dataById.AMOIFFMDJEN;
		List<uint> list = Singleton<COGHNFFEMCF>.Instance.LCONLJJAKOJ(dataById.AMOIFFMDJEN, MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.JPJIPPDDCFP(), BPIINPOBIOD);
		HAJHDMLGIJB(BPIINPOBIOD, list, (uint)dataById.AMOIFFMDJEN.Count);
		List<uint> list2 = new List<uint>();
		list2.Add(item);
		int num2 = 0;
		while (list != null && num2 < list.Count)
		{
			list2.Add(list.get_Item(num2));
			num2++;
		}
		if (num != 0)
		{
			list2.Add(num);
		}
		MJDFIAKKKLA(list2);
		BIMHIAPDNGO bIMHIAPDNGO = new BIMHIAPDNGO(list2);
		bIMHIAPDNGO.FOPAOAMGKIC = "LobbyASMR";
		bIMHIAPDNGO.IDCDOBMGOKG = BIMHIAPDNGO.OAAMHKIECKP;
		bIMHIAPDNGO.PMKMNHMBHOP = true;
		bIMHIAPDNGO.LOBDJJIGDGJ = false;
		bIMHIAPDNGO.HADJFCGNIDN = true;
		bIMHIAPDNGO.BCOELJGOHMO = true;
		bIMHIAPDNGO.HGLCEGCFIDG = true;
		bIMHIAPDNGO.AFIKNLDIJMI = false;
		string text = "";
		if (list2.Count >= 2)
		{
			LOAFHNPIJMJ dataById2 = LKPKEOCIFAI.GOLJKKHFKPG.GetDataById(list2.get_Item(1), ignoreEmpty: true);
			if (dataById2 != null)
			{
				text = BIMHIAPDNGO.JKGACNJEDDG(dataById2);
				LoggerHelper.Info($"ASMRStartTimerScenarioName =  {text} {list2.get_Item(1)}");
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			bIMHIAPDNGO.AGGDDIOIAMJ = text.Substring(text.IndexOf('A'));
		}
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(BPIINPOBIOD);
		if (eOICOPLMKAL != null)
		{
			if (eOICOPLMKAL.BHPPBAAOGMK == 0)
			{
				bIMHIAPDNGO.CFHGBHAACBC(new List<BIMHIAPDNGO.NKPEAEEOLKI>
				{
					new BIMHIAPDNGO.NKPEAEEOLKI(BPIINPOBIOD, 0u, JICDDPLNENP: true)
				});
			}
			else
			{
				bIMHIAPDNGO.CFHGBHAACBC(new List<BIMHIAPDNGO.NKPEAEEOLKI>
				{
					new BIMHIAPDNGO.NKPEAEEOLKI(BPIINPOBIOD, eOICOPLMKAL.BHPPBAAOGMK, JICDDPLNENP: false, IICBFEDAKPH: true)
				});
			}
		}
		bIMHIAPDNGO.EIBHDGANHAB((BIMHIAPDNGO.MAJPIPOEAFN CBJNHMPKKCN) =>
		{
			CNEPCDNCLJM CS_0024_003C_003E8__locals2 = new CNEPCDNCLJM();
			AVG3DMainSystem.IMEHFOJFKKB.HJKBGIBHMPG();
			CS_0024_003C_003E8__locals2.avg3dPlayedTime = AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.FJGEBJEBPJG.LOKNOGHDFLN();
			string arg = NJLJGIPKOMP.DPNHHMCGAOC(CMMPIOAIOKE - CBJNHMPKKCN.HAGMJNENMFP + DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
			string fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(800605), arg);
			if (CMMPIOAIOKE == CBJNHMPKKCN.HAGMJNENMFP)
			{
				fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(800615);
			}
			LoggerHelper.Info("AVG3D on asmr click back btn");
			Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), fCMKJABEDAA, null, (object obj) =>
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.BPCKGOLHHEJ(IOPLHJCIIAN: true);
				LoggerHelper.Info("AVG3D on asmr StopAVG3D");
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.JCEACOAHIKO(CS_0024_003C_003E8__locals2.avg3dPlayedTime);
				AVG3DMainSystem.IMEHFOJFKKB.ALDDGIOOJEO();
			}, (object obj) =>
			{
				LoggerHelper.Info("AVG3D on asmr ResumeGame");
				AVG3DMainSystem.IMEHFOJFKKB.DGCOGCFCDML();
			}, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		});
		bIMHIAPDNGO.LNMLDFBNBON((uint)CMMPIOAIOKE, (BIMHIAPDNGO.ALGGFIHAGHD CBJNHMPKKCN) =>
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.JCEACOAHIKO((uint)CMMPIOAIOKE);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.AMCGACAOPNH(DGCBJKCMJHE: true);
		});
		bIMHIAPDNGO.BCOELJGOHMO = true;
		AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
		PKJNOIAHKDF(dataById);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.AMCGACAOPNH(DGCBJKCMJHE: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.BPCKGOLHHEJ(IOPLHJCIIAN: false);
		Singleton<COGHNFFEMCF>.Instance.LPIJKPKLDHK(BPIINPOBIOD);
	}

	public void PKJIFPDPCCD(int KIJLENPEEOE, int GEKEBBMFKJH, float EJEAFLAIJLG, float OEHBJHOIKDN, float IGLBPMHDBDM, float JGIMEEEBCHD)
	{
		OKECKLPIOFE oKECKLPIOFE = new OKECKLPIOFE
		{
			KOPEKKOAHAD = AGCBHDIAJLG,
			DHIJGMHAHNM = (uint)CMMPIOAIOKE / 60u,
			FPJMCBJOJLL = KIJLENPEEOE,
			AEDJJBLIEPO = GEKEBBMFKJH,
			EJEAFLAIJLG = EJEAFLAIJLG,
			OEHBJHOIKDN = OEHBJHOIKDN,
			IGLBPMHDBDM = IGLBPMHDBDM,
			JGIMEEEBCHD = JGIMEEEBCHD,
			ACFFDNHHDGH = MNLJJIKCHKK
		};
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AsmrVolumeLog, null, oKECKLPIOFE);
	}

	public static bool EJNPKDAADCL(Vector3 PLBJLNMMDCI)
	{
		Camera camera = Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA;
		if (null == camera)
		{
			return true;
		}
		Vector3 vector = camera.WorldToViewportPoint(PLBJLNMMDCI);
		if (vector.x >= 0f && vector.y >= 0f && vector.x <= 1f)
		{
			return vector.y <= 1f;
		}
		return false;
	}

	[CompilerGenerated]
	private void BFLLNDDCHNA(BIMHIAPDNGO.MAJPIPOEAFN CBJNHMPKKCN)
	{
		CNEPCDNCLJM CS_0024_003C_003E8__locals2 = new CNEPCDNCLJM();
		AVG3DMainSystem.IMEHFOJFKKB.HJKBGIBHMPG();
		CS_0024_003C_003E8__locals2.avg3dPlayedTime = AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.FJGEBJEBPJG.LOKNOGHDFLN();
		string arg = NJLJGIPKOMP.DPNHHMCGAOC(CMMPIOAIOKE - CBJNHMPKKCN.HAGMJNENMFP + DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		string fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(800605), arg);
		if (CMMPIOAIOKE == CBJNHMPKKCN.HAGMJNENMFP)
		{
			fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(800615);
		}
		LoggerHelper.Info("AVG3D on asmr click back btn");
		Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), fCMKJABEDAA, null, (object obj) =>
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.BPCKGOLHHEJ(IOPLHJCIIAN: true);
			LoggerHelper.Info("AVG3D on asmr StopAVG3D");
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.JCEACOAHIKO(CS_0024_003C_003E8__locals2.avg3dPlayedTime);
			AVG3DMainSystem.IMEHFOJFKKB.ALDDGIOOJEO();
		}, (object obj) =>
		{
			LoggerHelper.Info("AVG3D on asmr ResumeGame");
			AVG3DMainSystem.IMEHFOJFKKB.DGCOGCFCDML();
		}, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	public bool AMOGMBLHBGF(uint KANBFHACCCK)
	{
		if (KANBFHACCCK == 105)
		{
			return true;
		}
		return false;
	}

	public void CIGCGOPKLDN(uint IDMPEAHPPAE)
	{
		PHPAFOKEFKJ = IDMPEAHPPAE;
	}

	public void FPDGKFAJDAB()
	{
		LoggerHelper.Info("<color=red>[ASMR] LoadTimeline</color> - " + DPIGNFCONPB);
		OKKDEJOJCGF = false;
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<GameObject>(DPIGNFCONPB, AOAOLMJNPGJ);
	}
}
