using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF.DarKov;
using GF2.Logic.Oversea;
using GF2.Message;
using Lobby.World;
using LogEngine;
using UnityEngine;

public class CLGELBDAINI : IMHOCDOPHBO
{
	public enum DBLLINGCNDA
	{
		FirstStep,
		Step1,
		Step1plus,
		Step2,
		Step3,
		Step4,
		Step5,
		Step6,
		Step7,
		LastStep
	}

	public enum KKLFNDKLLJP
	{
		None = 0,
		Commander = 10,
		Lounge = 26,
		Barrack = 18,
		T0BG = 45,
		Lobby = 50,
		Regress = 67
	}

	public delegate void AEKMANMKKAP();

	[CompilerGenerated]
	private sealed class PEPPMCCACID
	{
		public CLGELBDAINI _003C_003E4__this;

		public KKLFNDKLLJP sceneType;

		public Action action;

		public Action<AsyncOperation> _003C_003E9__1;

		public PEPPMCCACID()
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

		internal void BLKNJLCCBGC(AsyncOperation asyncOp)
		{
			LightmapSettings.lightProbes = null;
			_003C_003E4__this.BFCCEPDABCA.get_Item(sceneType)?.KNHCFMMCAAJ();
		}

		internal void OOMMODDCBBN(IMHOCDOPHBO o)
		{
			if (_003C_003E4__this.BFCCEPDABCA.ContainsKey(_003C_003E4__this.HCICGDFMKDK) && _003C_003E4__this.HCICGDFMKDK != KKLFNDKLLJP.Barrack)
			{
				Singleton<FBMILMFLJFI>.Instance.FANDBEMGLCM(_003C_003E4__this.BFCCEPDABCA.get_Item(_003C_003E4__this.HCICGDFMKDK), (AsyncOperation asyncOp) =>
				{
					LightmapSettings.lightProbes = null;
					_003C_003E4__this.BFCCEPDABCA.get_Item(sceneType)?.KNHCFMMCAAJ();
				});
				_003C_003E4__this.BFCCEPDABCA.Remove(_003C_003E4__this.HCICGDFMKDK);
			}
			_003C_003E4__this.NHJCBFLNAHO.Remove(sceneType);
			if (!_003C_003E4__this.BFCCEPDABCA.ContainsKey(sceneType))
			{
				_003C_003E4__this.BFCCEPDABCA.Add(sceneType, o as NNKPNGPMLDC);
			}
			_003C_003E4__this.BFCCEPDABCA.get_Item(sceneType)?.PCDFCNLIDBJ(_003C_003E4__this.MKCMKDOOEJJ);
			DBLLINGCNDA dBLLINGCNDA = _003C_003E4__this.KDEGLMCLHJP;
			_003C_003E4__this.KDEGLMCLHJP = dBLLINGCNDA + 1;
			_003C_003E4__this.HCICGDFMKDK = sceneType;
			if (action != null)
			{
				action();
			}
		}
	}

	[CompilerGenerated]
	private sealed class AOMAGDKCNBK
	{
		public CLGELBDAINI _003C_003E4__this;

		public Action action;

		public KKLFNDKLLJP targetSceneType;

		public Action _003C_003E9__2;

		internal void FIJANDOHDKF(AsyncOperation asyncOperation)
		{
			LoggerHelper.Info("[Regress AVG] RegressScene unloaded, start loading Lobby");
			_003C_003E4__this.MEEKAPCEFKD(targetSceneType, () =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xA9*/;
			});
		}

		public AOMAGDKCNBK()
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

		internal void OFAEENCHPPA()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xA9*/;
		}

		internal void APDCBOKLJIA()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xA9*/;
		}
	}

	[CompilerGenerated]
	private sealed class HMPFACGMBLG
	{
		public CLGELBDAINI _003C_003E4__this;

		public KKLFNDKLLJP sceneType;

		public HMPFACGMBLG()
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

		internal void JAONAFKHJIB(IMHOCDOPHBO o)
		{
			_003C_003E4__this.NHJCBFLNAHO.Remove(sceneType);
			if (!_003C_003E4__this.BFCCEPDABCA.ContainsKey(sceneType))
			{
				_003C_003E4__this.BFCCEPDABCA.Add(sceneType, o as NNKPNGPMLDC);
			}
			_003C_003E4__this.BFCCEPDABCA.get_Item(sceneType)?.PCDFCNLIDBJ(_003C_003E4__this.MKCMKDOOEJJ);
		}
	}

	[CompilerGenerated]
	private sealed class EINKJLEHMJJ
	{
		public CLGELBDAINI _003C_003E4__this;

		public KKLFNDKLLJP sceneType;

		public uint bg;

		public Action onLoadComplete;

		public EINKJLEHMJJ()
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

		internal void BPJCFNMCIAE()
		{
			if (_003C_003E4__this.BFCCEPDABCA.ContainsKey(sceneType))
			{
				_003C_003E4__this.BFCCEPDABCA.get_Item(sceneType).IEHELNOGDLE(bg);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(1394u, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(1399u, null);
			onLoadComplete?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class AJDPDNDJBEH
	{
		public JMONJFCHFJH task;

		internal void MIFFBPMOFID(object userData2)
		{
			task.HHJFKIFEALP();
		}

		public AJDPDNDJBEH()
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

	private KKLFNDKLLJP HCICGDFMKDK;

	private uint LHEDONJCGPB;

	private Dictionary<KKLFNDKLLJP, NNKPNGPMLDC> BFCCEPDABCA = new Dictionary<KKLFNDKLLJP, NNKPNGPMLDC>();

	private JMONJFCHFJH JAOFCGBLHOO;

	private JMONJFCHFJH FFEFBPOFBJB;

	private JMONJFCHFJH DJJPIEMEJBD;

	private JMONJFCHFJH DDCIGGJGBAN;

	private JMONJFCHFJH MJIIMKDPOIL;

	private NJAHFIIIBEB.BFPBGKGEHGH AFKIIFIEHKP;

	private bool JAHOPAPBMGE;

	private float NHDAMNHLDFA;

	public static bool EPDMNIHLPHF = true;

	public int JLOFKCFJCIC;

	private List<KKLFNDKLLJP> NHJCBFLNAHO = new List<KKLFNDKLLJP>();

	private bool LJJJDPNAMPC;

	private bool ANFHOMKGEAL;

	private DBLLINGCNDA MGAPOFIKKLF;

	public static List<int> NENMFGPMHPB = new List<int> { 554, 2100, 548, 549 };

	private KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF PHLHJKBPBIB;

	private ONEHDAKBKHM GDAHEKKBHNL;

	private uint EAAOKIKKMNO;

	public KKLFNDKLLJP BOPPNPAFCKB
	{
		get
		{
			return HCICGDFMKDK;
		}
		set
		{
			HCICGDFMKDK = value;
		}
	}

	public uint LHAOLJFNDPD => LHEDONJCGPB;

	private DBLLINGCNDA KDEGLMCLHJP
	{
		get
		{
			return MGAPOFIKKLF;
		}
		set
		{
			MGAPOFIKKLF = value;
		}
	}

	public Animator FACKDBOOPBK
	{
		get
		{
			if (BFCCEPDABCA.ContainsKey(HCICGDFMKDK) && HCICGDFMKDK == KKLFNDKLLJP.Commander)
			{
				return (BFCCEPDABCA.get_Item(HCICGDFMKDK) as JPNOPJHMLHB).FACKDBOOPBK;
			}
			return null;
		}
	}

	public static event AEKMANMKKAP DKBLIJHBKBM = () =>
	{
		Singleton<KOOODOBOGBA>.Instance.KGMHJINBNED();
	};

	public void MPGEJDDJMON()
	{
		HMPFACGMBLG CS_0024_003C_003E8__locals18 = new HMPFACGMBLG();
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		CS_0024_003C_003E8__locals18.sceneType = KKLFNDKLLJP.Lobby;
		if (BFCCEPDABCA.ContainsKey(CS_0024_003C_003E8__locals18.sceneType))
		{
			Singleton<FBMILMFLJFI>.Instance.FANDBEMGLCM(BFCCEPDABCA.get_Item(CS_0024_003C_003E8__locals18.sceneType));
			BFCCEPDABCA.Remove(CS_0024_003C_003E8__locals18.sceneType);
		}
		if (NHJCBFLNAHO.IndexOf(CS_0024_003C_003E8__locals18.sceneType) != -1)
		{
			LoggerHelper.Info("当前类型的场景正在加载中 = " + CS_0024_003C_003E8__locals18.sceneType);
			return;
		}
		NHJCBFLNAHO.Add(CS_0024_003C_003E8__locals18.sceneType);
		LobbyHelper.MFLOMKLHODD(JHLKLMPEMBJ: true);
		OEOEHHODOMN iAFDJEGAPCB = Singleton<FBMILMFLJFI>.Instance.MOGKHLNBHJG(0u, JHLKLMPEMBJ: true, EAAOKIKKMNO == EBENCENPCAO.FCENLOONMBP);
		Singleton<FBMILMFLJFI>.Instance.HOJGBMLLGMN((OPAIOHOAACK)CS_0024_003C_003E8__locals18.sceneType, iAFDJEGAPCB, out var _, (IMHOCDOPHBO o) =>
		{
			CS_0024_003C_003E8__locals18._003C_003E4__this.NHJCBFLNAHO.Remove(CS_0024_003C_003E8__locals18.sceneType);
			if (!CS_0024_003C_003E8__locals18._003C_003E4__this.BFCCEPDABCA.ContainsKey(CS_0024_003C_003E8__locals18.sceneType))
			{
				CS_0024_003C_003E8__locals18._003C_003E4__this.BFCCEPDABCA.Add(CS_0024_003C_003E8__locals18.sceneType, o as NNKPNGPMLDC);
			}
			CS_0024_003C_003E8__locals18._003C_003E4__this.BFCCEPDABCA.get_Item(CS_0024_003C_003E8__locals18.sceneType)?.PCDFCNLIDBJ(CS_0024_003C_003E8__locals18._003C_003E4__this.MKCMKDOOEJJ);
		}, JMJGIJNECIN: false);
	}

	[CompilerGenerated]
	private void BBOGACBKCDD(Action JJKNCOLEFOO, bool FMDHHEJLPML)
	{
		PGCDLFJOLEL.JLMFMPLFJFL("WatchedMainScreenAvg", 1);
		NBHMHMBKFDF();
		KECMOMBLHJL.DEOHDFPPNPG = false;
		Singleton<MessageSystemEx>.Instance.SendMessage(1172u, null, null);
	}

	internal void LBGBGDOKEOL()
	{
		if (BFCCEPDABCA.TryGetValue(KKLFNDKLLJP.Commander, out var value))
		{
			(value as JPNOPJHMLHB)?.LBGBGDOKEOL();
		}
	}

	public void NBHMHMBKFDF()
	{
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH();
		bool flag = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.Default).IDLOKGAFPPL;
		if (!((mCCHHLJGDBF == null || !NENMFGPMHPB.Contains(mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG)) | flag) && (Singleton<AccountNetCmdHandler>.Instance.CMPGHPJCHDL((uint)LKPKEOCIFAI.HJEOEEHIBHG.HFJMMDLHNLI) || PGCDLFJOLEL.OOCOIBFDPPE("WatchedMainScreenAvg") == 1))
		{
			PLOJKOEJAOA dataById = LKPKEOCIFAI.MMHBENPDBGK.GetDataById(Singleton<EBENCENPCAO>.Instance.JPPCOGOEHBP);
			if (LKPKEOCIFAI.KFHLCPMNANK.GetDataById(dataById.IGFMMBDNPIB) != null)
			{
				CGBMGEDJEOK.GIHGGCIHBLK((int)dataById.IGFMMBDNPIB, null, "MainMenu", "Lobby");
			}
		}
	}

	public override void OGOCLLGKOKB()
	{
		base.OGOCLLGKOKB();
		LoggerHelper.Info("[Regress AVG] Hall Scene Loading End.");
	}

	protected override void MHEEICBDOEE()
	{
		LBGBGDOKEOL();
		Singleton<IMPDNPHCNMH>.Instance.BCFPBHNMAOC();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1127u, FGIOFPFICGN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1146u, IIAFKICOMAJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1152u, FGIGFEIJEMG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41506u, DDHGIKJANEC);
		DKBLIJHBKBM();
		KDEGLMCLHJP = DBLLINGCNDA.Step1;
		Singleton<FBMILMFLJFI>.Instance.LADOIIBGMKF();
		NHJCBFLNAHO.Clear();
		Physics.autoSimulation = true;
	}

	public bool DBBJILCKEJL()
	{
		if (NHJCBFLNAHO != null)
		{
			return NHJCBFLNAHO.Count > 0;
		}
		return false;
	}

	private void DDHGIKJANEC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD is KDNAIFILDIH.GEJIGCMFMIK gEJIGCMFMIK && T0BGHelper.T0BGClothesData != null && gEJIGCMFMIK.NLCJHAFHLMG == T0BGHelper.T0BGClothesData.BJHIGAPDGBP)
		{
			HPFJCIFGOAF dataById = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(gEJIGCMFMIK.BJHMKKGJPME);
			if (dataById != null && dataById.HPCJHAGGGNI == 2)
			{
				LJJJDPNAMPC = true;
			}
		}
	}

	public void HMDDKPINEJH(bool JLDANEKNAAH)
	{
		if (BFCCEPDABCA.ContainsKey(HCICGDFMKDK) && HCICGDFMKDK == KKLFNDKLLJP.Commander)
		{
			(BFCCEPDABCA.get_Item(HCICGDFMKDK) as JPNOPJHMLHB).HMDDKPINEJH(JLDANEKNAAH);
		}
	}

	private void MNMMPKGIBFJ()
	{
		Singleton<JGOFFJBHLNJ>.Instance.ICFPBHAIDKN();
		Singleton<LCHCJLPEHJI>.Instance.NAGOBFAKCBE(EAOCDGOHLLM.PlanFunctionDarkzone);
		Singleton<LCHCJLPEHJI>.Instance.NAGOBFAKCBE(EAOCDGOHLLM.PlanFunctionActivityThematic, checked((int ret) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC1*/;
		}));
		Singleton<LCHCJLPEHJI>.Instance.NAGOBFAKCBE(EAOCDGOHLLM.PlanFunctionActivityStory);
		Singleton<EBNLCPEGKCN>.Instance.HBBIPCBONKD();
		Singleton<MHKKEJFMAOI>.Instance.CKIICLHDOPB();
		Singleton<FHFPPGNFNOP>.Instance.DLNLJNPDIAD();
		Singleton<CBKFICBBIIB>.Instance.EIJGNABMMJJ();
		Singleton<CBKFICBBIIB>.Instance.LDMKKIHJFAG();
		Singleton<JPNCPBHPNLA>.Instance.ADKEGHOAFCJ();
		Singleton<CBKFICBBIIB>.Instance.IJFGAADNEPD();
		if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() != 0)
		{
			Singleton<BGOLELMCJCK>.Instance.MLJBPCKPDEN();
			Singleton<BGOLELMCJCK>.Instance.OBJBBGKJJOA();
			Singleton<BGOLELMCJCK>.Instance.BJHBBDCNAGG();
		}
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Supportteam))
		{
			Singleton<CDKEAIBCBLG>.Instance.MDLDIHCANJM();
			Singleton<CHBCOICEBKF>.Instance.FCBGOGAEBGB();
		}
	}

	public JMONJFCHFJH ANLINPMELJA(JMONJFCHFJH KLFIEEFFCBB)
	{
		bool flag = Singleton<AccountNetCmdHandler>.Instance.CMPGHPJCHDL((uint)LKPKEOCIFAI.HJEOEEHIBHG.HFJMMDLHNLI) || PGCDLFJOLEL.OOCOIBFDPPE("WatchedMainScreenAvg") == 1;
		LoggerHelper.Info($"指挥室视频：{(uint)LKPKEOCIFAI.HJEOEEHIBHG.HFJMMDLHNLI} 是否观看过：{flag}");
		if (!flag)
		{
			KECMOMBLHJL.DEOHDFPPNPG = true;
			JMONJFCHFJH jMONJFCHFJH = KECMOMBLHJL.CJCFMJDCPML((uint)LKPKEOCIFAI.HJEOEEHIBHG.HFJMMDLHNLI, (Action JJKNCOLEFOO, bool FMDHHEJLPML) =>
			{
				PGCDLFJOLEL.JLMFMPLFJFL("WatchedMainScreenAvg", 1);
				NBHMHMBKFDF();
				KECMOMBLHJL.DEOHDFPPNPG = false;
				Singleton<MessageSystemEx>.Instance.SendMessage(1172u, null, null);
			}, CELMLDNPNDJ: true, FJHIADICLKM: true, MIJOBIEIBDJ: true, DGMBOBINGML: true);
			JMONJFCHFJH jMONJFCHFJH2 = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(Singleton<NJAHFIIIBEB>.Instance, (JMONJFCHFJH task, object userData) =>
			{
				AJDPDNDJBEH CS_0024_003C_003E8__locals2 = new AJDPDNDJBEH();
				CS_0024_003C_003E8__locals2.task = task;
				Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(3, (object obj) =>
				{
					CS_0024_003C_003E8__locals2.task.HHJFKIFEALP();
				});
			}, null, null, null);
			if (KLFIEEFFCBB != null)
			{
				jMONJFCHFJH2.CNBIGEOONOG(KLFIEEFFCBB);
				jMONJFCHFJH.CNBIGEOONOG(jMONJFCHFJH2);
			}
			return jMONJFCHFJH;
		}
		return null;
	}

	private void IIAFKICOMAJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD == null)
		{
			JLOFKCFJCIC = 0;
		}
		else
		{
			JLOFKCFJCIC = (int)DKMPBDOFJNA.NGKDJOAJPGD;
		}
	}

	public void IEHELNOGDLE(uint OFCGONAHHGK, Action FEDLIFCDCNN)
	{
		EINKJLEHMJJ CS_0024_003C_003E8__locals19 = new EINKJLEHMJJ();
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		CS_0024_003C_003E8__locals19.bg = OFCGONAHHGK;
		CS_0024_003C_003E8__locals19.onLoadComplete = FEDLIFCDCNN;
		if (BDJAJIFPHMF.HHDJOJPDFDL)
		{
			LoggerHelper.Info("[Regress AVG] 回流 AVG 播放期间，不切换场景");
			return;
		}
		if (CS_0024_003C_003E8__locals19.bg == 0)
		{
			if (Singleton<CBKFICBBIIB>.Instance.MJGJOOFCACN)
			{
				Singleton<CBKFICBBIIB>.Instance.MJGJOOFCACN = false;
				uint num = Singleton<EBENCENPCAO>.Instance.PNDODKAAMHN;
				if (num == 0)
				{
					num = Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM;
				}
				LHEDONJCGPB = num;
				CS_0024_003C_003E8__locals19.sceneType = OLHHPMLFEEA(num);
			}
			else if (Singleton<AOBGNMCNGKP>.Instance.EHCOOCKEIEA || HCICGDFMKDK == KKLFNDKLLJP.None)
			{
				uint num2 = Singleton<EBENCENPCAO>.Instance.PNDODKAAMHN;
				if (num2 == 0)
				{
					num2 = Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM;
				}
				LHEDONJCGPB = num2;
				CS_0024_003C_003E8__locals19.sceneType = OLHHPMLFEEA(num2);
				Singleton<AOBGNMCNGKP>.Instance.JCLIEIAIDEP();
			}
			else
			{
				LHEDONJCGPB = Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM;
				CS_0024_003C_003E8__locals19.sceneType = OLHHPMLFEEA(LHEDONJCGPB);
			}
			HLGPCIGKCPK.CNKJIAKFACG(LHEDONJCGPB);
		}
		else
		{
			LHEDONJCGPB = CS_0024_003C_003E8__locals19.bg;
			CS_0024_003C_003E8__locals19.sceneType = OLHHPMLFEEA(CS_0024_003C_003E8__locals19.bg);
			HLGPCIGKCPK.CNKJIAKFACG(CS_0024_003C_003E8__locals19.bg);
		}
		bool flag = CS_0024_003C_003E8__locals19.sceneType != HCICGDFMKDK || ((HCICGDFMKDK == KKLFNDKLLJP.T0BG || HCICGDFMKDK == KKLFNDKLLJP.Lobby || HCICGDFMKDK == KKLFNDKLLJP.Regress) && EAAOKIKKMNO != LHEDONJCGPB);
		if (LJJJDPNAMPC)
		{
			LJJJDPNAMPC = false;
			flag = true;
		}
		if (!flag)
		{
			if (BFCCEPDABCA.ContainsKey(HCICGDFMKDK))
			{
				BFCCEPDABCA.get_Item(HCICGDFMKDK).IEHELNOGDLE(LHEDONJCGPB);
			}
			return;
		}
		EAAOKIKKMNO = ((LHEDONJCGPB == 0) ? EAAOKIKKMNO : LHEDONJCGPB);
		Singleton<MessageSystemEx>.Instance.SendMessage(1398u, null);
		MEEKAPCEFKD(CS_0024_003C_003E8__locals19.sceneType, () =>
		{
			if (CS_0024_003C_003E8__locals19._003C_003E4__this.BFCCEPDABCA.ContainsKey(CS_0024_003C_003E8__locals19.sceneType))
			{
				CS_0024_003C_003E8__locals19._003C_003E4__this.BFCCEPDABCA.get_Item(CS_0024_003C_003E8__locals19.sceneType).IEHELNOGDLE(CS_0024_003C_003E8__locals19.bg);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(1394u, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(1399u, null);
			CS_0024_003C_003E8__locals19.onLoadComplete?.Invoke();
		});
	}

	private void FGIOFPFICGN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<FBMILMFLJFI>.Instance.KPKIGHFCJMA(IMHJBDDPHGM).KEFIJBLEDOJ.Count == 0 && Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL().LLODOHKONNJ.NHKPCEKHMKG == 554)
		{
			JMONJFCHFJH nHIMADMIKGI = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(Singleton<NJAHFIIIBEB>.Instance, PHLHJKBPBIB.DCKJFOOFMOF, PHLHJKBPBIB.JDODBAOFDOD, null, null);
			Singleton<NJAHFIIIBEB>.Instance.KDOJKMKHMGB(nHIMADMIKGI);
		}
	}

	public override void KNHCFMMCAAJ()
	{
		if (BFCCEPDABCA.ContainsKey(HCICGDFMKDK))
		{
			BFCCEPDABCA.get_Item(HCICGDFMKDK)?.KNHCFMMCAAJ();
		}
	}

	public void IDDOJLJBHFE()
	{
		if (BFCCEPDABCA.ContainsKey(HCICGDFMKDK))
		{
			BFCCEPDABCA.get_Item(HCICGDFMKDK).IDDOJLJBHFE();
		}
	}

	private void HOIEEPJLMFE(FPMEMJGMAJF LBMGENDDBAI = null)
	{
		Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(IPJEBGDPLAL.EventPazzleStage);
		Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(IPJEBGDPLAL.StoryStage);
		Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(IPJEBGDPLAL.TutorialStage);
		Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(IPJEBGDPLAL.TryStage);
		Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(IPJEBGDPLAL.CashStage);
		Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(IPJEBGDPLAL.ExpStage);
		Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(IPJEBGDPLAL.WeaponExpStage);
		Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(IPJEBGDPLAL.WeaponModStage);
		Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(IPJEBGDPLAL.DailyStage);
		Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(IPJEBGDPLAL.MythicHardStage);
		Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(IPJEBGDPLAL.SequenceStage);
		Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(IPJEBGDPLAL.DarkzoneEggStage);
		Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(IPJEBGDPLAL.NormalStage, LBMGENDDBAI);
		Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(IPJEBGDPLAL.DifficultStage, LBMGENDDBAI);
	}

	public void ACDFLGJCIBK()
	{
		if (BFCCEPDABCA.ContainsKey(HCICGDFMKDK))
		{
			BFCCEPDABCA.get_Item(HCICGDFMKDK).ACDFLGJCIBK();
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		Singleton<MessageSystemEx>.Instance.AddListener(1152u, FGIGFEIJEMG);
		Singleton<MessageSystemEx>.Instance.AddListener(41506u, DDHGIKJANEC);
	}

	public void LIIHDBFEKJJ(bool IMBDBDFDNLH)
	{
		if (BFCCEPDABCA.ContainsKey(HCICGDFMKDK) && HCICGDFMKDK == KKLFNDKLLJP.Commander)
		{
			(BFCCEPDABCA.get_Item(HCICGDFMKDK) as JPNOPJHMLHB).LIIHDBFEKJJ(IMBDBDFDNLH);
		}
	}

	public void ILFMPHKPLPO()
	{
		if (Singleton<MKEEOCNKMMM>.Instance.LJNFNMOGKDD())
		{
			HCICGDFMKDK = KKLFNDKLLJP.Regress;
		}
		MEEKAPCEFKD(HCICGDFMKDK);
	}

	public void HDNDKHPJKKO()
	{
	}

	public void HOFDLAECBMP()
	{
		if (BFCCEPDABCA.ContainsKey(HCICGDFMKDK) && HCICGDFMKDK == KKLFNDKLLJP.Commander)
		{
			(BFCCEPDABCA.get_Item(HCICGDFMKDK) as JPNOPJHMLHB).HOFDLAECBMP();
		}
	}

	private void FGIGFEIJEMG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!NODBLCLNAJG.EEJPNBJLEDL)
		{
			Singleton<NODBLCLNAJG>.Instance.LKHEEEJAMNP();
			LoggerHelper.Info("Start Re Request Login Proto");
		}
		MNMMPKGIBFJ();
		HOIEEPJLMFE();
	}

	private void ALJNLBOFMEM()
	{
		if (!JAHOPAPBMGE)
		{
			HOIEEPJLMFE(APJOGNOLODE);
			JAHOPAPBMGE = true;
			NHDAMNHLDFA = 2f;
			return;
		}
		NHDAMNHLDFA -= Time.deltaTime;
		if (NHDAMNHLDFA < 0f)
		{
			APJOGNOLODE(0);
		}
	}

	public override int CNPBKPOBKKB()
	{
		if (DebugCenter.Instance.DirectEnterStage)
		{
			return 100;
		}
		switch (KDEGLMCLHJP)
		{
		case DBLLINGCNDA.FirstStep:
			if (JAOFCGBLHOO == null)
			{
				JAOFCGBLHOO = JAOFCGBLHOO ?? Singleton<FBMILMFLJFI>.Instance.CEMCBGGMMJK();
			}
			if (JAOFCGBLHOO != null && JAOFCGBLHOO.CHBHOPHEGHL())
			{
				KDEGLMCLHJP++;
				JAOFCGBLHOO = null;
			}
			return 30;
		case DBLLINGCNDA.Step1:
			ILFMPHKPLPO();
			KDEGLMCLHJP++;
			return 45;
		case DBLLINGCNDA.Step1plus:
			return 50;
		case DBLLINGCNDA.Step2:
			Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.Default | KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			KDEGLMCLHJP++;
			return 60;
		case DBLLINGCNDA.Step3:
			if (BDJAJIFPHMF.DLJLKMHCHNH())
			{
				KDEGLMCLHJP++;
			}
			return 65;
		case DBLLINGCNDA.Step4:
			KDEGLMCLHJP++;
			return 70;
		case DBLLINGCNDA.Step5:
			Singleton<KOOODOBOGBA>.Instance.BMEAGOPEENK();
			KDEGLMCLHJP++;
			return 80;
		case DBLLINGCNDA.Step6:
			ALJNLBOFMEM();
			return 90;
		case DBLLINGCNDA.Step7:
			KDEGLMCLHJP++;
			return 90;
		case DBLLINGCNDA.LastStep:
			return 100;
		default:
			KDEGLMCLHJP = DBLLINGCNDA.FirstStep;
			return base.CNPBKPOBKKB();
		}
	}

	public void DKJLAHHEPNA(float IMBDBDFDNLH)
	{
		if (BFCCEPDABCA.ContainsKey(HCICGDFMKDK))
		{
			BFCCEPDABCA.get_Item(HCICGDFMKDK).DKJLAHHEPNA(IMBDBDFDNLH);
		}
	}

	public void ODFNCNLJBNL(bool IMBDBDFDNLH)
	{
		if (BFCCEPDABCA.ContainsKey(HCICGDFMKDK) && HCICGDFMKDK == KKLFNDKLLJP.Commander)
		{
			(BFCCEPDABCA.get_Item(HCICGDFMKDK) as JPNOPJHMLHB).ODFNCNLJBNL(IMBDBDFDNLH);
		}
	}

	private bool NJCMDINFEIA(KKLFNDKLLJP IONEELNJFAH, Action EKKHGACDHMG)
	{
		AOMAGDKCNBK CS_0024_003C_003E8__locals7 = new AOMAGDKCNBK();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.action = EKKHGACDHMG;
		CS_0024_003C_003E8__locals7.targetSceneType = IONEELNJFAH;
		if (HCICGDFMKDK != KKLFNDKLLJP.Regress || CS_0024_003C_003E8__locals7.targetSceneType != KKLFNDKLLJP.Lobby)
		{
			return false;
		}
		if (ANFHOMKGEAL)
		{
			LoggerHelper.Info("[Regress AVG] Regress -> Lobby is already switching");
			return true;
		}
		ANFHOMKGEAL = true;
		LoggerHelper.Info("[Regress AVG] Switch Regress -> Lobby: unload Regress before loading Lobby");
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
		NNKPNGPMLDC nNKPNGPMLDC = null;
		nNKPNGPMLDC = ((!BFCCEPDABCA.TryGetValue(KKLFNDKLLJP.Regress, out var value)) ? Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<BDJAJIFPHMF>() : value);
		BFCCEPDABCA.Remove(KKLFNDKLLJP.Regress);
		HCICGDFMKDK = KKLFNDKLLJP.None;
		if (nNKPNGPMLDC == null)
		{
			LoggerHelper.Info("[Regress AVG] RegressScene not found, load Lobby directly");
			MEEKAPCEFKD(CS_0024_003C_003E8__locals7.targetSceneType, () =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xA9*/;
			});
			return true;
		}
		nNKPNGPMLDC.PCDFCNLIDBJ(NECKPKCEBJM: false);
		Singleton<FBMILMFLJFI>.Instance.FANDBEMGLCM(nNKPNGPMLDC, (AsyncOperation asyncOperation) =>
		{
			LoggerHelper.Info("[Regress AVG] RegressScene unloaded, start loading Lobby");
			CS_0024_003C_003E8__locals7._003C_003E4__this.MEEKAPCEFKD(CS_0024_003C_003E8__locals7.targetSceneType, () =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xA9*/;
			});
		});
		return true;
	}

	public void IEHELNOGDLE(uint OFCGONAHHGK = 0u)
	{
		IEHELNOGDLE(OFCGONAHHGK, null);
	}

	public static KKLFNDKLLJP OLHHPMLFEEA(uint IHCHOJFOAAJ)
	{
		return LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(IHCHOJFOAAJ).PAPJDGEPNMB switch
		{
			1u => KKLFNDKLLJP.Commander, 
			3u => KKLFNDKLLJP.Commander, 
			4u => KKLFNDKLLJP.Lounge, 
			5u => KKLFNDKLLJP.Barrack, 
			6u => KKLFNDKLLJP.T0BG, 
			7u => KKLFNDKLLJP.Lobby, 
			8u => KKLFNDKLLJP.Lobby, 
			_ => KKLFNDKLLJP.Commander, 
		};
	}

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		base.DHEEPDDFIEI(KGLHBNLBMMA);
		if (!KGLHBNLBMMA || HCICGDFMKDK == KKLFNDKLLJP.None)
		{
			return;
		}
		HLGPCIGKCPK hLGPCIGKCPK = Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<HLGPCIGKCPK>();
		BFCCEPDABCA.TryGetValue(KKLFNDKLLJP.T0BG, out var value);
		if (hLGPCIGKCPK != value)
		{
			if (hLGPCIGKCPK == null)
			{
				BFCCEPDABCA.Remove(KKLFNDKLLJP.T0BG);
			}
			else
			{
				BFCCEPDABCA.set_Item(KKLFNDKLLJP.T0BG, (NNKPNGPMLDC)hLGPCIGKCPK);
			}
			EAAOKIKKMNO = 0u;
		}
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH();
		if (mCCHHLJGDBF != null && NENMFGPMHPB.Contains(mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG))
		{
			IEHELNOGDLE(Singleton<EBENCENPCAO>.Instance.PNDODKAAMHN);
			if (BFCCEPDABCA.ContainsKey(HCICGDFMKDK))
			{
				BFCCEPDABCA.get_Item(HCICGDFMKDK)?.PCDFCNLIDBJ(NECKPKCEBJM: true);
			}
		}
		else if (BFCCEPDABCA.ContainsKey(HCICGDFMKDK))
		{
			BFCCEPDABCA.get_Item(HCICGDFMKDK)?.FCHGPGONDMM(KGLHBNLBMMA: true);
		}
	}

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		DarKovGameRoot.FLDBNINEKMI();
		Singleton<IMPDNPHCNMH>.Instance.LPGHBBNLIFA();
		MNMMPKGIBFJ();
		if (DebugCenter.Instance.DirectEnterStage)
		{
			DHEEPDDFIEI(KGLHBNLBMMA: false);
			HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(DebugCenter.Instance.StageId);
			if (dataById != null)
			{
				Singleton<FBMILMFLJFI>.Instance.ANOGCMLCEMN(dataById);
			}
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.AddListener(1127u, FGIOFPFICGN);
			Singleton<MessageSystemEx>.Instance.AddListener(1146u, IIAFKICOMAJ);
			DHEEPDDFIEI(KGLHBNLBMMA: true);
		}
		LKPKEOCIFAI.PEDBKAPFHAB.ForcePreLoadAll();
		LKPKEOCIFAI.DBHBPOIKAPB.ForcePreLoadAll();
		Singleton<JPNCPBHPNLA>.Instance.EIHNKFGKODN();
		Singleton<KOOODOBOGBA>.Instance.NDAENNBGIOH(NMBFAHLNFFF: false);
	}

	public void MEEKAPCEFKD(KKLFNDKLLJP IHDOLLGDFEG = KKLFNDKLLJP.None, Action EKKHGACDHMG = null)
	{
		PEPPMCCACID CS_0024_003C_003E8__locals48 = new PEPPMCCACID();
		CS_0024_003C_003E8__locals48._003C_003E4__this = this;
		CS_0024_003C_003E8__locals48.sceneType = IHDOLLGDFEG;
		CS_0024_003C_003E8__locals48.action = EKKHGACDHMG;
		if (CS_0024_003C_003E8__locals48.sceneType == KKLFNDKLLJP.None)
		{
			EAAOKIKKMNO = Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM;
			HLGPCIGKCPK.CNKJIAKFACG(EAAOKIKKMNO);
			CS_0024_003C_003E8__locals48.sceneType = OLHHPMLFEEA(Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM);
		}
		if (CS_0024_003C_003E8__locals48.sceneType == KKLFNDKLLJP.Regress)
		{
			EAAOKIKKMNO = Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM;
			BDJAJIFPHMF.NCDOLMGAAHE();
		}
		if (NJCMDINFEIA(CS_0024_003C_003E8__locals48.sceneType, CS_0024_003C_003E8__locals48.action))
		{
			return;
		}
		if (NHJCBFLNAHO.IndexOf(CS_0024_003C_003E8__locals48.sceneType) == -1)
		{
			NNKPNGPMLDC nNKPNGPMLDC = null;
			switch (CS_0024_003C_003E8__locals48.sceneType)
			{
			case KKLFNDKLLJP.T0BG:
				nNKPNGPMLDC = Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<HLGPCIGKCPK>();
				break;
			case KKLFNDKLLJP.Lobby:
				nNKPNGPMLDC = Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<BHCPPIICEPK>();
				break;
			case KKLFNDKLLJP.Regress:
				nNKPNGPMLDC = Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<BDJAJIFPHMF>();
				break;
			}
			if (nNKPNGPMLDC != null)
			{
				Singleton<FBMILMFLJFI>.Instance.FANDBEMGLCM(nNKPNGPMLDC);
			}
			if (BFCCEPDABCA.ContainsKey(CS_0024_003C_003E8__locals48.sceneType))
			{
				BFCCEPDABCA.Remove(CS_0024_003C_003E8__locals48.sceneType);
			}
			if (HCICGDFMKDK == CS_0024_003C_003E8__locals48.sceneType)
			{
				HCICGDFMKDK = KKLFNDKLLJP.None;
			}
		}
		if (HCICGDFMKDK == CS_0024_003C_003E8__locals48.sceneType)
		{
			KDEGLMCLHJP++;
			return;
		}
		if (BFCCEPDABCA.TryGetValue(HCICGDFMKDK, out var value))
		{
			(value as JPNOPJHMLHB)?.LBGBGDOKEOL();
			value?.PCDFCNLIDBJ(NECKPKCEBJM: false);
		}
		if (!BFCCEPDABCA.ContainsKey(CS_0024_003C_003E8__locals48.sceneType))
		{
			if (NHJCBFLNAHO.IndexOf(CS_0024_003C_003E8__locals48.sceneType) != -1)
			{
				LoggerHelper.Info("当前类型的场景正在加载中 = " + CS_0024_003C_003E8__locals48.sceneType);
				return;
			}
			NHJCBFLNAHO.Add(CS_0024_003C_003E8__locals48.sceneType);
			OEOEHHODOMN iAFDJEGAPCB = null;
			if (CS_0024_003C_003E8__locals48.sceneType == KKLFNDKLLJP.Lobby)
			{
				LobbyHelper.MFLOMKLHODD(JHLKLMPEMBJ: true);
				iAFDJEGAPCB = Singleton<FBMILMFLJFI>.Instance.MOGKHLNBHJG(0u, JHLKLMPEMBJ: true, EAAOKIKKMNO == EBENCENPCAO.FCENLOONMBP);
			}
			Singleton<FBMILMFLJFI>.Instance.HOJGBMLLGMN((OPAIOHOAACK)CS_0024_003C_003E8__locals48.sceneType, iAFDJEGAPCB, out var _, (IMHOCDOPHBO o) =>
			{
				if (CS_0024_003C_003E8__locals48._003C_003E4__this.BFCCEPDABCA.ContainsKey(CS_0024_003C_003E8__locals48._003C_003E4__this.HCICGDFMKDK) && CS_0024_003C_003E8__locals48._003C_003E4__this.HCICGDFMKDK != KKLFNDKLLJP.Barrack)
				{
					Singleton<FBMILMFLJFI>.Instance.FANDBEMGLCM(CS_0024_003C_003E8__locals48._003C_003E4__this.BFCCEPDABCA.get_Item(CS_0024_003C_003E8__locals48._003C_003E4__this.HCICGDFMKDK), (AsyncOperation asyncOp) =>
					{
						LightmapSettings.lightProbes = null;
						CS_0024_003C_003E8__locals48._003C_003E4__this.BFCCEPDABCA.get_Item(CS_0024_003C_003E8__locals48.sceneType)?.KNHCFMMCAAJ();
					});
					CS_0024_003C_003E8__locals48._003C_003E4__this.BFCCEPDABCA.Remove(CS_0024_003C_003E8__locals48._003C_003E4__this.HCICGDFMKDK);
				}
				CS_0024_003C_003E8__locals48._003C_003E4__this.NHJCBFLNAHO.Remove(CS_0024_003C_003E8__locals48.sceneType);
				if (!CS_0024_003C_003E8__locals48._003C_003E4__this.BFCCEPDABCA.ContainsKey(CS_0024_003C_003E8__locals48.sceneType))
				{
					CS_0024_003C_003E8__locals48._003C_003E4__this.BFCCEPDABCA.Add(CS_0024_003C_003E8__locals48.sceneType, o as NNKPNGPMLDC);
				}
				CS_0024_003C_003E8__locals48._003C_003E4__this.BFCCEPDABCA.get_Item(CS_0024_003C_003E8__locals48.sceneType)?.PCDFCNLIDBJ(CS_0024_003C_003E8__locals48._003C_003E4__this.MKCMKDOOEJJ);
				DBLLINGCNDA dBLLINGCNDA = CS_0024_003C_003E8__locals48._003C_003E4__this.KDEGLMCLHJP;
				CS_0024_003C_003E8__locals48._003C_003E4__this.KDEGLMCLHJP = dBLLINGCNDA + 1;
				CS_0024_003C_003E8__locals48._003C_003E4__this.HCICGDFMKDK = CS_0024_003C_003E8__locals48.sceneType;
				if (CS_0024_003C_003E8__locals48.action != null)
				{
					CS_0024_003C_003E8__locals48.action();
				}
			}, JMJGIJNECIN: false);
		}
		else
		{
			if (BFCCEPDABCA.ContainsKey(HCICGDFMKDK) && HCICGDFMKDK != KKLFNDKLLJP.Barrack)
			{
				Singleton<FBMILMFLJFI>.Instance.FANDBEMGLCM(BFCCEPDABCA.get_Item(HCICGDFMKDK));
				BFCCEPDABCA.Remove(HCICGDFMKDK);
			}
			BFCCEPDABCA.get_Item(CS_0024_003C_003E8__locals48.sceneType)?.PCDFCNLIDBJ(NECKPKCEBJM: true);
			KDEGLMCLHJP++;
			HCICGDFMKDK = CS_0024_003C_003E8__locals48.sceneType;
			if (CS_0024_003C_003E8__locals48.action != null)
			{
				CS_0024_003C_003E8__locals48.action();
			}
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void APJOGNOLODE(int FKIIPJDABHC)
	{
		JAHOPAPBMGE = false;
		KDEGLMCLHJP++;
		if (EPDMNIHLPHF)
		{
			FMEBAMIBCNF.IMONNPPJILH();
			Singleton<MessageSystemEx>.Instance.SendMessage(260002u, null);
		}
		EPDMNIHLPHF = false;
		try
		{
			Singleton<OverseaManager>.Instance.GFIGAHFPJON();
		}
		catch (Exception ex)
		{
			NKPCJIMOOLG.HCACLDKOOCC(ex.ToString());
		}
	}

	public void NIFKNICFMKK()
	{
	}

	public void MMFGLCECOOJ()
	{
		if (BFCCEPDABCA.ContainsKey(HCICGDFMKDK) && HCICGDFMKDK == KKLFNDKLLJP.Commander)
		{
			(BFCCEPDABCA.get_Item(HCICGDFMKDK) as JPNOPJHMLHB).MMFGLCECOOJ();
		}
	}

	public override JMONJFCHFJH KJAGDOAGPCG()
	{
		FBMILMFLJFI.DNEMEEEFBHE dNEMEEEFBHE = Singleton<FBMILMFLJFI>.Instance.KPKIGHFCJMA(IMHJBDDPHGM);
		if (Singleton<FFCPJMPJBKK>.Instance.DAINLKPBGIF && DMAIBPDOCDD.GAHKHDMPEMM.GBCHMJMBCEP && NJKEDFPFDIH.OKKNLLJFFAN(DECABBAKEBH: false))
		{
			KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF jKDLNFGCMHA = new KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF(41171u, null);
			KOOODOBOGBA.GMLPMNKCHCO gMLPMNKCHCO = Singleton<KOOODOBOGBA>.Instance.PINECCAMBFG(41171);
			OPAIOHOAACK iHDOLLGDFEG = Singleton<FBMILMFLJFI>.Instance.OCADIBCAEMA(gMLPMNKCHCO);
			dNEMEEEFBHE.KEFIJBLEDOJ.Add(new FBMILMFLJFI.DNEMEEEFBHE.CIGJBHLKEHP(gMLPMNKCHCO.NHKPCEKHMKG, jKDLNFGCMHA, iHDOLLGDFEG));
			Singleton<FFCPJMPJBKK>.Instance.DAINLKPBGIF = false;
		}
		if (dNEMEEEFBHE.KEFIJBLEDOJ.Count != 0)
		{
			for (int i = 0; i < dNEMEEEFBHE.KEFIJBLEDOJ.Count; i++)
			{
				FBMILMFLJFI.DNEMEEEFBHE.CIGJBHLKEHP cIGJBHLKEHP = dNEMEEEFBHE.KEFIJBLEDOJ.get_Item(i);
				if (cIGJBHLKEHP.NHKPCEKHMKG == 1712 || cIGJBHLKEHP.NHKPCEKHMKG == 1725 || cIGJBHLKEHP.NHKPCEKHMKG == 833 || cIGJBHLKEHP.NHKPCEKHMKG == 10051 || cIGJBHLKEHP.NHKPCEKHMKG == 11087 || cIGJBHLKEHP.NHKPCEKHMKG == 11196)
				{
					int num = dNEMEEEFBHE.KEFIJBLEDOJ.Count - i - 1;
					if (num > 0)
					{
						dNEMEEEFBHE.KEFIJBLEDOJ.RemoveRange(i + 1, num);
					}
					break;
				}
			}
			NJAHFIIIBEB.BFPBGKGEHGH bFPBGKGEHGH = NJAHFIIIBEB.BFPBGKGEHGH.NHCPLHNBHBC(Singleton<NJAHFIIIBEB>.Instance, null, null);
			for (int j = 0; j < dNEMEEEFBHE.KEFIJBLEDOJ.Count; j++)
			{
				FBMILMFLJFI.DNEMEEEFBHE.CIGJBHLKEHP cIGJBHLKEHP2 = dNEMEEEFBHE.KEFIJBLEDOJ.get_Item(j);
				Singleton<FBMILMFLJFI>.Instance.CDAOGGMAJBL(cIGJBHLKEHP2.NHKPCEKHMKG, cIGJBHLKEHP2.ILCBHCICCNI);
				bFPBGKGEHGH.CNBIGEOONOG(Singleton<KOOODOBOGBA>.Instance.HHDAFFOEAPG(cIGJBHLKEHP2.NHKPCEKHMKG, cIGJBHLKEHP2.MMCIMBBDCPD.CEGOMBCLFEM, cIGJBHLKEHP2.MMCIMBBDCPD.NOLAIMNLFKF, KOOODOBOGBA.OFPKOLFGBEM.Default, j == dNEMEEEFBHE.KEFIJBLEDOJ.Count - 1));
			}
			Singleton<NJAHFIIIBEB>.Instance.KDOJKMKHMGB(bFPBGKGEHGH);
			return bFPBGKGEHGH;
		}
		if (BDJAJIFPHMF.HHDJOJPDFDL)
		{
			LoggerHelper.Info("[Regress AVG] 回流 AVG 播放期间，跳过打开 CommandPanelV4");
			return null;
		}
		JMONJFCHFJH jMONJFCHFJH = Singleton<KOOODOBOGBA>.Instance.PCHNMCFJEOA(554);
		if (LobbyHelper.HBDCFIMNEOM())
		{
			return null;
		}
		JMONJFCHFJH jMONJFCHFJH2 = ANLINPMELJA(jMONJFCHFJH);
		return jMONJFCHFJH2 ?? jMONJFCHFJH;
	}

	public override void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		if (!KGLHBNLBMMA)
		{
			LBGBGDOKEOL();
		}
		DHEEPDDFIEI(KGLHBNLBMMA);
		MKCMKDOOEJJ = KGLHBNLBMMA;
	}
}
