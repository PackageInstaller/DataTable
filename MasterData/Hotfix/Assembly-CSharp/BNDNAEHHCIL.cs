using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LitJson;
using LogEngine;
using MICASDK;
using UnityEngine.Networking;

public class BNDNAEHHCIL : global::IDMLPJNFGGC<BNDNAEHHCIL>
{
	[CompilerGenerated]
	private sealed class ABKCGLAGOLL
	{
		public BNDNAEHHCIL _003C_003E4__this;

		public Action callback;

		internal void CHEPFKBKOIJ(object jsonObj)
		{
			_003C_003E4__this.MPJDGHODGMG = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			Dictionary<string, List<ENFCILEAHFC>> dictionary = new Dictionary<string, List<ENFCILEAHFC>>();
			try
			{
				if (!(jsonObj is string text))
				{
					throw new Exception("Acquired data CANNOT convert to json.");
				}
				JsonData jsonData = JsonMapper.ToObject(text);
				JsonData jsonData2 = jsonData.get_Item("code");
				if (!jsonData2.IsInt || jsonData2.Int != 0)
				{
					LoggerHelper.Error("Properly some problems occur! JsonStr: [" + text + "]");
					return;
				}
				JsonData jsonData3 = jsonData.get_Item("data");
				foreach (string key in jsonData3.Keys)
				{
					JsonData jsonData4 = jsonData3.get_Item(key);
					dictionary.set_Item(key, new List<ENFCILEAHFC>());
					foreach (JsonData item2 in (IEnumerable)jsonData4)
					{
						int num = HFKAEGCLGKO.CNKMMBELCCG(item2, "gun_id");
						long pLBJLNMMDCI = HFKAEGCLGKO.MKEDOPKPMNJ(item2, "point");
						int lLHOLOLDGHL = HFKAEGCLGKO.CNKMMBELCCG(item2, "rank");
						if (num <= 0)
						{
							LoggerHelper.Error("获得了无效的gunId，请联系平台检查世界Boss排行数据。" + item2.ToJson());
							continue;
						}
						ENFCILEAHFC item = new ENFCILEAHFC((uint)num, (ulong)pLBJLNMMDCI, (uint)lLHOLOLDGHL);
						dictionary.get_Item(key).Add(item);
					}
				}
			}
			catch (Exception message)
			{
				LoggerHelper.Error(message);
				dictionary.Clear();
			}
			if (dictionary.Count == 0)
			{
				LoggerHelper.Error("map's empty");
				return;
			}
			foreach (KeyValuePair<string, List<ENFCILEAHFC>> item3 in dictionary)
			{
				item3.Value.Sort((ENFCILEAHFC a, ENFCILEAHFC b) => a.IILPPJKCLIO.CompareTo(b.IILPPJKCLIO));
			}
			_003C_003E4__this.FIPLODDNLBG = dictionary;
			List<ENFCILEAHFC> list = dictionary.get_Item("popularity_rank_list");
			_003C_003E4__this.BLHNIAKKPNE.MJFFLOGDFGD((int)LKPKEOCIFAI.FJGKDEHCBJB.Count);
			_003C_003E4__this.BLHNIAKKPNE.NIJCKENBIHJ();
			foreach (ENFCILEAHFC item4 in list)
			{
				_003C_003E4__this.BLHNIAKKPNE.DGNLHCAMELL(item4);
			}
			List<ENFCILEAHFC> list2 = dictionary.get_Item("score_rank_list");
			_003C_003E4__this.NJLDPOPCOJC.MJFFLOGDFGD((int)LKPKEOCIFAI.FJGKDEHCBJB.Count);
			_003C_003E4__this.NJLDPOPCOJC.NIJCKENBIHJ();
			foreach (ENFCILEAHFC item5 in list2)
			{
				_003C_003E4__this.NJLDPOPCOJC.DGNLHCAMELL(item5);
			}
			_003C_003E4__this.CPDCKHDKCGK();
			_003C_003E4__this.GOECLLAIGAP = true;
			callback?.Invoke();
			Singleton<MessageSystemEx>.Instance.SendMessage(AFJBEEJGGLM.OnPlatformRankMsgReturned, null, null);
		}

		public ABKCGLAGOLL()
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
	private sealed class FHFNIMOCIBA : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string url;

		public Action<object> callback;

		private UnityWebRequest _003Cwww_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 8;
				/*Error near IL_0003: Unknown opcode: 0xCA*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 8;
				/*Error near IL_0003: Unknown opcode: 0xCA*/;
			}
		}

		[DebuggerHidden]
		public FHFNIMOCIBA(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003Cwww_003E5__2 = UnityWebRequest.Get(url);
				_003Cwww_003E5__2.SendWebRequest();
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
			}
			if (!_003Cwww_003E5__2.isDone && string.IsNullOrEmpty(_003Cwww_003E5__2.error))
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			}
			if (!string.IsNullOrEmpty(_003Cwww_003E5__2.error) || _003Cwww_003E5__2.downloadHandler.data.Length == 0)
			{
				LoggerHelper.Error("下载服务器配置失败！" + _003Cwww_003E5__2.error);
				_003Cwww_003E5__2.Dispose();
				_003Cwww_003E5__2 = null;
				return false;
			}
			string text = _003Cwww_003E5__2.downloadHandler.text;
			_003Cwww_003E5__2.Dispose();
			_003Cwww_003E5__2 = null;
			callback?.Invoke(text);
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class GCCDBMMGBHC
	{
		public Action openPanelFunc;

		public GCCDBMMGBHC()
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

		internal void BHGCICDNIBJ(int rtCode)
		{
			openPanelFunc?.Invoke();
		}
	}

	public const int HOPOAFMEHKP = 6;

	public const int LKIOFIMBHGC = 2;

	public const int FOIKPADIBCK = 10;

	public const int DMFHGANALDB = 4;

	public uint COCCHLHJMPJ;

	private string FCKEMFOPLFN;

	private string IHKDGOPCJEB;

	private uint MPJDGHODGMG;

	private Dictionary<string, List<ENFCILEAHFC>> FIPLODDNLBG;

	private Dictionary<uint, JCNCKLAHKLE> GEKHOHMCCHE = new Dictionary<uint, JCNCKLAHKLE>();

	private Dictionary<uint, KLIKAKFHHHP> EJLOMOGEOJJ = new Dictionary<uint, KLIKAKFHHHP>();

	private Dictionary<uint, DOFOMOMPEAD> EMJNHPCAPOK = new Dictionary<uint, DOFOMOMPEAD>();

	private global::KPLLNPNGNJM<ENFCILEAHFC, uint, ulong> BLHNIAKKPNE = new global::KPLLNPNGNJM<ENFCILEAHFC, uint, ulong>();

	private global::KPLLNPNGNJM<ENFCILEAHFC, uint, ulong> NJLDPOPCOJC = new global::KPLLNPNGNJM<ENFCILEAHFC, uint, ulong>();

	public readonly AMOIIFPPIMJ IELHHBLKHLM = new AMOIIFPPIMJ();

	private List<AMOIIFPPIMJ> NEOFKCGCJHA = new List<AMOIIFPPIMJ>(4);

	private bool PADAJEEBMCI;

	private bool GONBCJADJFE;

	public bool GOECLLAIGAP;

	public long FKJAAIKKCJH;

	private readonly List<string> MAEELGMCMAO = new List<string> { "Main/Activity/WorldBoss/Prepare/CharaUnselect", "Main/Activity/WorldBoss/Prepare/QuestReward", "Main/Activity/WorldBoss/Prepare", "Main/Activity/WorldBoss" };

	private readonly List<string> PIELNFPMBHK = new List<string> { "Main/Activity/WorldBoss/Battle/BossChallenge/ScoreReward", "Main/Activity/WorldBoss/Battle/BossChallenge/StartBattle", "Main/Activity/WorldBoss/Battle/GunSupport/VouchEnable", "Main/Activity/WorldBoss/Battle/GunSupport/VouchReward", "Main/Activity/WorldBoss/Battle/GunSupport", "Main/Activity/WorldBoss/Battle/BossChallenge", "Main/Activity/WorldBoss/Battle", "Main/Activity/WorldBoss" };

	private readonly List<string> AMOCPGIMCDO = new List<string> { "Main/Activity/WorldBoss/Result/Checked", "Main/Activity/WorldBoss/Result", "Main/Activity/WorldBoss" };

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/WorldBossItemTab";
	}

	public bool GKMDLFIODKD(uint BBADBPKMNDA)
	{
		if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(BBADBPKMNDA))
		{
			return false;
		}
		MHJLIKCPLAK mHJLIKCPLAK = HFKAEGCLGKO.HBECPFFJHJI(BBADBPKMNDA);
		if (mHJLIKCPLAK == null)
		{
			return false;
		}
		LAPHOCNKJFP dataById = LKPKEOCIFAI.LCKCEDAJEGM.GetDataById(mHJLIKCPLAK.NEHDKAPIKBG);
		uint num = IFMCBPKOOHA(BBADBPKMNDA);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num2 = dataById.BJHIGAPDGBP[i];
			if (LKPKEOCIFAI.BELLGAOIHCL.GetDataById(num2).ELFHGHBOKBE <= num && !LABEIMIAFAG(BBADBPKMNDA, num2))
			{
				return true;
			}
		}
		return false;
	}

	public AMOIIFPPIMJ OHPALOBFGPL(uint JGCHJNDCACB, uint GLMHFKJLMDP)
	{
		GLMHFKJLMDP = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(GLMHFKJLMDP);
		if (GLMHFKJLMDP == Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(CHKHOJCECPE(JGCHJNDCACB)))
		{
			return IELHHBLKHLM;
		}
		AMOIIFPPIMJ result = null;
		for (int i = 0; i < NEOFKCGCJHA.Count; i++)
		{
			AMOIIFPPIMJ aMOIIFPPIMJ = NEOFKCGCJHA.get_Item(i);
			if (aMOIIFPPIMJ.OMPKIALFHKL == GLMHFKJLMDP)
			{
				result = aMOIIFPPIMJ;
				break;
			}
		}
		return result;
	}

	public override void COOBIHKCEOJ(uint BBADBPKMNDA)
	{
		NBBAPMCIBEK nBBAPMCIBEK = new NBBAPMCIBEK();
		nBBAPMCIBEK.KPHCPDGPJBC = BBADBPKMNDA;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nBBAPMCIBEK);
		JFBALIPCJAF(BBADBPKMNDA, null);
	}

	private int GPAEBDKCMFG(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		foreach (ABODIJCIPCF item in Singleton<AGGGDPHMFMI>.Instance.MGPFDIJGPCG())
		{
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(item.BJHIGAPDGBP);
			if (dataById.PAPJDGEPNMB == 26 && FBGJMJOALOO(dataById.IHCHOJFOAAJ) == GKJLPBCKBLK.Battle)
			{
				return (IHMNLGKIEFI(dataById.IHCHOJFOAAJ) == 0) ? 1 : 0;
			}
		}
		return 0;
	}

	public uint BBBOGGOKHLB(uint BBADBPKMNDA)
	{
		return IHMNLGKIEFI(BBADBPKMNDA);
	}

	private void OKEKELDIGDE(CDFLHOFPBJF IHIJNGMLPPK)
	{
		GKJLPBCKBLK gKJLPBCKBLK = FBGJMJOALOO(IHIJNGMLPPK.KPHCPDGPJBC);
		if (gKJLPBCKBLK != GKJLPBCKBLK.Prepare && gKJLPBCKBLK == GKJLPBCKBLK.Battle)
		{
			KLIKAKFHHHP kLIKAKFHHHP = GEMGHFMPHGI(IHIJNGMLPPK.KPHCPDGPJBC);
			kLIKAKFHHHP.BNDOIOKMDNJ(IHIJNGMLPPK.OJFHKMNPENK);
			kLIKAKFHHHP.OFAKMOILEBE(IHIJNGMLPPK.LDMCHAKJPCC, IHIJNGMLPPK.MEBBNMMEAHD);
		}
		IELHHBLKHLM.HNDKDAHLFIN(IHIJNGMLPPK.OJFHKMNPENK, GONBCJADJFE);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBoss/Battle/GunSupport/VouchReward");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBoss/Battle/GunSupport/VouchEnable");
	}

	public static uint HGOGIKFJMEG()
	{
		return LKPKEOCIFAI.OIMAKIHDIPN.MGOOPEMIPCH;
	}

	private void GANIGJLJJGD(DAABGJAHEON IHIJNGMLPPK)
	{
		if (-41 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Not a type handle*/;
	}

	public static List<KeyValuePair<uint, uint>> PJJGAFHBDEE(uint BBADBPKMNDA, uint LLHOLOLDGHL, uint JPMACMEMCEM, uint PHFMKPIMANB = 0u)
	{
		return JMCPBFLOLHH(GKHLFIOMBDL(BBADBPKMNDA, LLHOLOLDGHL, JPMACMEMCEM), PHFMKPIMANB);
	}

	private void EDBOGCCGAFN(OKNJLAECHBK IHIJNGMLPPK)
	{
		GEMGHFMPHGI(IHIJNGMLPPK.KPHCPDGPJBC).IECKEAGDHAO(IHIJNGMLPPK.MMEEKIOMPOL);
	}

	public bool KJFPMCDKKFP(uint BBADBPKMNDA, uint PHJPELDPDIF)
	{
		switch (FBGJMJOALOO(BBADBPKMNDA))
		{
		case GKJLPBCKBLK.Battle:
		{
			KLIKAKFHHHP kLIKAKFHHHP = GEMGHFMPHGI(BBADBPKMNDA);
			if (kLIKAKFHHHP != null)
			{
				return kLIKAKFHHHP.KJFPMCDKKFP(PHJPELDPDIF);
			}
			break;
		}
		}
		return false;
	}

	private void GBFHJKMNFHI(DJKDMEIMOOI IHIJNGMLPPK)
	{
		foreach (KLIKAKFHHHP value in EJLOMOGEOJJ.Values)
		{
			value.PCKEBNOPPMA(IHIJNGMLPPK.LPCLHAAFECG);
		}
		List<MPCAEBJJGFD> list = new List<MPCAEBJJGFD>();
		foreach (KeyValuePair<uint, uint> item2 in IHIJNGMLPPK.CDLGLPAMBLK)
		{
			MPCAEBJJGFD item = new MPCAEBJJGFD
			{
				IMJMMNPMIEH = (int)item2.Key,
				INBEPFFJIJG = (int)item2.Value
			};
			list.Add(item);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(AFJBEEJGGLM.OnRaidFinish, null, list);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBoss/Battle/GunSupport/VouchEnable");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBoss/Battle/BossChallenge/ScoreReward");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBoss/Battle/BossChallenge/StartBattle");
	}

	public uint GNHMEIBOIJO(uint BBADBPKMNDA)
	{
		uint num = (uint)PGCDLFJOLEL.OOCOIBFDPPE($"WorldBossPersonVouchRank{BBADBPKMNDA}", 0);
		if (num == 0)
		{
			num = uint.MaxValue;
		}
		return num;
	}

	private void NDLLPFAAMDP(ANJCBPGJAPA IHIJNGMLPPK)
	{
		AMOIIFPPIMJ aMOIIFPPIMJ = MKMOEEFGFHI(IHIJNGMLPPK.OMPKIALFHKL);
		for (int i = 0; i < IHIJNGMLPPK.LBPOADKAFHA.Count; i++)
		{
			AGCKKPCOPKB gLJCEGGBFHC = IHIJNGMLPPK.LBPOADKAFHA[i];
			aMOIIFPPIMJ.BFGLFHAGMHF(gLJCEGGBFHC);
		}
		aMOIIFPPIMJ.OCLNABBFDJA(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
	}

	private void INHCGFEECAN(MIGHMIEDADD IHIJNGMLPPK)
	{
		if (-41 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Not a type handle*/;
	}

	public void GJPKDHPOKMF(uint BBADBPKMNDA, uint MPKKNDPEACC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NNMOEBFGDAB nNMOEBFGDAB = new NNMOEBFGDAB();
		nNMOEBFGDAB.KPHCPDGPJBC = BBADBPKMNDA;
		nNMOEBFGDAB.MEBBNMMEAHD = MPKKNDPEACC;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nNMOEBFGDAB, JJKNCOLEFOO);
	}

	public static GKJLPBCKBLK FBGJMJOALOO(uint BBADBPKMNDA)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return GKJLPBCKBLK.NotOpen;
		}
		if (!uint.TryParse(dataById.NEFPHCKAMHC, out var result))
		{
			return GKJLPBCKBLK.NotOpen;
		}
		if (!uint.TryParse(dataById.IMIEEMKCOIF, out var result2))
		{
			return GKJLPBCKBLK.NotOpen;
		}
		MHJLIKCPLAK dataById2 = LKPKEOCIFAI.PJPGADFPBHN.GetDataById(result);
		if (dataById2 == null)
		{
			return GKJLPBCKBLK.NotOpen;
		}
		for (int i = 0; i < dataById2.GEJIPKKLIPD.Count; i++)
		{
			if (dataById2.GEJIPKKLIPD[i] == result2)
			{
				return (GKJLPBCKBLK)i;
			}
		}
		return GKJLPBCKBLK.NotOpen;
	}

	private void ENALGCIFIPH(BLCIFMLPDEH IHIJNGMLPPK)
	{
		switch (FBGJMJOALOO(IHIJNGMLPPK.KPHCPDGPJBC))
		{
		case GKJLPBCKBLK.Prepare:
			FIMBEDNAPNL(IHIJNGMLPPK.KPHCPDGPJBC).PKBKGFGNFBL(IHIJNGMLPPK.LLEOPFIIKDF);
			break;
		case GKJLPBCKBLK.Battle:
		{
			KLIKAKFHHHP kLIKAKFHHHP = GEMGHFMPHGI(IHIJNGMLPPK.KPHCPDGPJBC);
			kLIKAKFHHHP.PEALCIPFOLH(IHIJNGMLPPK.LLEOPFIIKDF);
			kLIKAKFHHHP.IECKEAGDHAO(IHIJNGMLPPK.MMEEKIOMPOL);
			break;
		}
		case GKJLPBCKBLK.Result:
			GGFFHBGJAJE(IHIJNGMLPPK.KPHCPDGPJBC).PKBKGFGNFBL(IHIJNGMLPPK.LLEOPFIIKDF);
			break;
		}
		GONBCJADJFE = IHIJNGMLPPK.LLEOPFIIKDF.FCEOCNMMKBL;
		FKJAAIKKCJH = IHIJNGMLPPK.LLEOPFIIKDF.FKJAAIKKCJH;
		IELHHBLKHLM.LPGHBBNLIFA();
		IELHHBLKHLM.PHKPCIFOFJI();
		IELHHBLKHLM.HNDKDAHLFIN(IHIJNGMLPPK.LLEOPFIIKDF.OJFHKMNPENK, GONBCJADJFE);
		Singleton<MessageSystemEx>.Instance.SendMessage(AFJBEEJGGLM.OnMainInfoReturned, null, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(AFJBEEJGGLM.RefreshCenterPanelBanner, null, null);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBoss/Battle/GunSupport/VouchReward");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBoss/Battle/BossChallenge/ScoreReward");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBoss/Battle/BossChallenge/StartBattle");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBoss/Prepare/CharaUnselect");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBoss/Prepare");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBoss");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBoss/Battle/CharaUnselect");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBoss/Battle/GunSupport/VouchEnable");
	}

	public uint KHMAMGMIHJD(uint LLHOLOLDGHL)
	{
		return NJLDPOPCOJC.NIKJICMONLP((int)LLHOLOLDGHL)?.OMPKIALFHKL ?? 0;
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		int num = Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM("Main/Activity/WorldBoss");
		if (num > 0)
		{
			return (uint)num;
		}
		return 0u;
	}

	private int NHHMJIGJBJP(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		foreach (ABODIJCIPCF item in Singleton<AGGGDPHMFMI>.Instance.MGPFDIJGPCG())
		{
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(item.BJHIGAPDGBP);
			if (dataById.PAPJDGEPNMB == 26 && FBGJMJOALOO(dataById.IHCHOJFOAAJ) == GKJLPBCKBLK.Prepare)
			{
				return (IHMNLGKIEFI(dataById.IHCHOJFOAAJ) == 0) ? 1 : 0;
			}
		}
		return 0;
	}

	public static string FFHNAOGDKJL()
	{
		return HOMJKCMHFCE.OEFJKLGKDEC(570149);
	}

	public static MapField<uint, uint> IMOCELOPJBE(uint BBADBPKMNDA, uint CFPDINLKEEA)
	{
		return AKICHNBLIOB(HKGOOCJPDHD(BBADBPKMNDA, CFPDINLKEEA));
	}

	public override void FCJANODCMOJ()
	{
		ClientConfig.TryRequireOssResUrl();
	}

	public void PCGINNLPLPO(uint BBADBPKMNDA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KLIKAKFHHHP kLIKAKFHHHP = GEMGHFMPHGI(BBADBPKMNDA);
		if (kLIKAKFHHHP == null)
		{
			return;
		}
		AAFNKLJPFCM aAFNKLJPFCM = new AAFNKLJPFCM();
		aAFNKLJPFCM.KPHCPDGPJBC = BBADBPKMNDA;
		aAFNKLJPFCM.MJCJGJMKAGE = LNABAMMIJIL.TypeTotalScore;
		LAPHOCNKJFP dataById = LKPKEOCIFAI.LCKCEDAJEGM.GetDataById(kLIKAKFHHHP.KLCKEEDOBPO.NEHDKAPIKBG);
		if (dataById == null)
		{
			return;
		}
		uint num = kLIKAKFHHHP.CKMPOKINHMJ;
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num2 = dataById.BJHIGAPDGBP[i];
			if (!kLIKAKFHHHP.LABEIMIAFAG(num2))
			{
				KOKAKOFIFFO dataById2 = LKPKEOCIFAI.BELLGAOIHCL.GetDataById(num2);
				if (num >= dataById2.ELFHGHBOKBE)
				{
					aAFNKLJPFCM.AILLJFKNAEJ.Add(num2);
				}
			}
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aAFNKLJPFCM, JJKNCOLEFOO);
	}

	public void JDDHLCIPMPN(uint BBADBPKMNDA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OJFOHDOJOLI oJFOHDOJOLI = new OJFOHDOJOLI();
		oJFOHDOJOLI.KPHCPDGPJBC = BBADBPKMNDA;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oJFOHDOJOLI, JJKNCOLEFOO);
	}

	public uint NENBGCLBCCM(uint BBADBPKMNDA)
	{
		uint num = (uint)PGCDLFJOLEL.OOCOIBFDPPE($"WorldBossSupportGunRank{BBADBPKMNDA}", 0);
		if (num == 0)
		{
			uint iODEHIBODGP = BBBOGGOKHLB(BBADBPKMNDA);
			num = AHAHBJEAANL(iODEHIBODGP);
		}
		return num;
	}

	public ENFCILEAHFC JHBONKLLAGA(uint IODEHIBODGP)
	{
		return BLHNIAKKPNE.PBGCOFCOABG(Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(IODEHIBODGP));
	}

	public static uint KJCDGIMEPEC(uint BBADBPKMNDA)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			LoggerHelper.Error($"没有找到活动信息, activityId[{BBADBPKMNDA}]");
			return 0u;
		}
		if (!uint.TryParse(dataById.NEFPHCKAMHC, out var result))
		{
			LoggerHelper.Error($"param2 无法转换为uint类型，activityId[{BBADBPKMNDA}]");
			return 0u;
		}
		return result;
	}

	public ulong GFNJAFDLKJF(uint BBADBPKMNDA, uint IODEHIBODGP)
	{
		uint num = AHAHBJEAANL(IODEHIBODGP);
		if (num <= 1)
		{
			return 0uL;
		}
		ulong fMGBEOFMIDM = NJLDPOPCOJC.NIKJICMONLP((int)num).FMGBEOFMIDM;
		return NJLDPOPCOJC.NIKJICMONLP((int)(num - 1)).FMGBEOFMIDM - fMGBEOFMIDM + 1;
	}

	public DOFOMOMPEAD GGFFHBGJAJE(uint BBADBPKMNDA)
	{
		if (!EMJNHPCAPOK.TryGetValue(BBADBPKMNDA, out var value))
		{
			if (FBGJMJOALOO(BBADBPKMNDA) != GKJLPBCKBLK.Result)
			{
				LoggerHelper.Error($"传入的活动不是展示期: activityId[{BBADBPKMNDA}]");
				return null;
			}
			value = new DOFOMOMPEAD(BBADBPKMNDA);
			EMJNHPCAPOK.Add(BBADBPKMNDA, value);
		}
		return value;
	}

	public ENFCILEAHFC JMMAHHKBIAF(int LLHOLOLDGHL)
	{
		return NJLDPOPCOJC.NIKJICMONLP(LLHOLOLDGHL);
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BLCIFMLPDEH>(AFKDMDMGOAJ.MsgScActivityWorldBossInfo, ENALGCIFIPH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<EDOIDCOEIGH>(AFKDMDMGOAJ.MsgScActivityWorldBossPayTickets, CONLBMIEIIK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DJKDMEIMOOI>(AFKDMDMGOAJ.MsgScActivityWorldBossRaid, GBFHJKMNFHI);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ANJCBPGJAPA>(AFKDMDMGOAJ.MsgScActivityWorldBossCampRank, FNHFNBAAAHF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NKFABPJFLIK>(AFKDMDMGOAJ.MsgScActivityWorldBossSelectGun, JBPAGGNIPJL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AKEMDMCOEGH>(AFKDMDMGOAJ.MsgScActivityWorldBossGetReward, AIMJNFHFIIJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CDFLHOFPBJF>(AFKDMDMGOAJ.MsgScActivityWorldBossVoucher, OKEKELDIGDE);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HNMPFMKMEAD>(AFKDMDMGOAJ.MsgScActivityWorldBossVoucherBackup, FHMEIIEOKNO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MIGHMIEDADD>(AFKDMDMGOAJ.MsgScCommonQuestCountUpdate, INHCGFEECAN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DAABGJAHEON>(AFKDMDMGOAJ.MsgScCommonQuestTakeReward, GANIGJLJJGD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OKNJLAECHBK>(AFKDMDMGOAJ.MsgScActivityWorldBossRemainHp, EDBOGCCGAFN);
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Activity/WorldBoss/Battle/GunSupport/VouchReward");
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Activity/WorldBoss/Battle/GunSupport/VouchEnable");
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Activity/WorldBoss/Battle/BossChallenge/ScoreReward");
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Activity/WorldBoss/Battle/BossChallenge/StartBattle");
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Activity/WorldBoss/Result/Checked");
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Activity/WorldBoss/Prepare/QuestReward");
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Activity/WorldBoss/Prepare/CharaUnselect");
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Activity/WorldBoss/Battle/CharaUnselect");
		Singleton<EDKIFPKEJCF>.Instance.MJNIGOHANIC("Main/Activity/WorldBoss", CJJPMKCAEII);
	}

	public string BNDKJOINOHP(uint BBADBPKMNDA)
	{
		if (MFOJJCADFLK.FNGCCMMKDEK(IHKDGOPCJEB))
		{
			IHKDGOPCJEB = ClientConfig.GetPlatformUrl("bbs_web_url");
			if (MFOJJCADFLK.FNGCCMMKDEK(IHKDGOPCJEB))
			{
				ClientConfig.TryRequireOssResUrl();
				return string.Empty;
			}
		}
		return IHKDGOPCJEB;
	}

	public uint CHKHOJCECPE(uint JGCHJNDCACB)
	{
		uint num = HFKAEGCLGKO.PCIEIPDLPGP(JGCHJNDCACB, GKJLPBCKBLK.Prepare);
		uint num2 = 0u;
		if (num != 0)
		{
			num2 = IHMNLGKIEFI(num);
		}
		if (num2 != 0)
		{
			return num2;
		}
		num = HFKAEGCLGKO.PCIEIPDLPGP(JGCHJNDCACB, GKJLPBCKBLK.Battle);
		if (num != 0)
		{
			num2 = IHMNLGKIEFI(num);
		}
		if (num2 != 0)
		{
			return num2;
		}
		num = HFKAEGCLGKO.PCIEIPDLPGP(JGCHJNDCACB, GKJLPBCKBLK.Result);
		if (num != 0)
		{
			num2 = IHMNLGKIEFI(num);
		}
		if (num2 != 0)
		{
			return num2;
		}
		return 0u;
	}

	private int EDCAGMJGHBD(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		int num = 0;
		foreach (KeyValuePair<uint, KLIKAKFHHHP> item in EJLOMOGEOJJ)
		{
			if (Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(item.Value.HADLJHNHFNC))
			{
				num += Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(item.Value.KLCKEEDOBPO.GIKNHKLLFGP, 0L);
			}
		}
		if (num <= 0)
		{
			num = 0;
		}
		return num;
	}

	public uint IFMCBPKOOHA(uint BBADBPKMNDA)
	{
		switch (FBGJMJOALOO(BBADBPKMNDA))
		{
		case GKJLPBCKBLK.Battle:
		{
			KLIKAKFHHHP kLIKAKFHHHP = GEMGHFMPHGI(BBADBPKMNDA);
			if (kLIKAKFHHHP != null)
			{
				return kLIKAKFHHHP.CKMPOKINHMJ;
			}
			break;
		}
		}
		return 0u;
	}

	public override void HIEEPMPIBJD()
	{
		foreach (KeyValuePair<uint, JCNCKLAHKLE> item in GEKHOHMCCHE)
		{
			item.Value.HIEEPMPIBJD();
		}
		foreach (KeyValuePair<uint, KLIKAKFHHHP> item2 in EJLOMOGEOJJ)
		{
			item2.Value.HIEEPMPIBJD();
		}
		GEKHOHMCCHE.Clear();
		EJLOMOGEOJJ.Clear();
		EMJNHPCAPOK.Clear();
		BLHNIAKKPNE.NIJCKENBIHJ();
		NJLDPOPCOJC.NIJCKENBIHJ();
		IELHHBLKHLM.NIJCKENBIHJ();
		PADAJEEBMCI = false;
		GONBCJADJFE = false;
		FKJAAIKKCJH = 0L;
		for (int i = 0; i < NEOFKCGCJHA.Count; i++)
		{
			NEOFKCGCJHA.get_Item(i).NIJCKENBIHJ();
		}
		FCKEMFOPLFN = string.Empty;
		IHKDGOPCJEB = string.Empty;
	}

	public uint EEIKNPHLGIN(uint BBADBPKMNDA)
	{
		return GEMGHFMPHGI(BBADBPKMNDA).FNIJFEJOJLH;
	}

	public void JFBALIPCJAF(uint BBADBPKMNDA, Action JJKNCOLEFOO)
	{
		ABKCGLAGOLL CS_0024_003C_003E8__locals14 = new ABKCGLAGOLL();
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.callback = JJKNCOLEFOO;
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		uint num2 = num - MPJDGHODGMG;
		if (num2 < 6)
		{
			if (FIPLODDNLBG != null && num2 > 2)
			{
				CS_0024_003C_003E8__locals14.callback?.Invoke();
			}
			return;
		}
		MPJDGHODGMG = num;
		string text = JGJNNNPKGCH(BBADBPKMNDA);
		if (MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			LoggerHelper.Error("Rank URL is NULL currently");
			return;
		}
		GameRootTypeClass.GetInstance().StartCoroutineSys(IOFBMDJEFMM(text, (object jsonObj) =>
		{
			CS_0024_003C_003E8__locals14._003C_003E4__this.MPJDGHODGMG = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			Dictionary<string, List<ENFCILEAHFC>> dictionary = new Dictionary<string, List<ENFCILEAHFC>>();
			try
			{
				if (!(jsonObj is string text2))
				{
					throw new Exception("Acquired data CANNOT convert to json.");
				}
				JsonData jsonData = JsonMapper.ToObject(text2);
				JsonData jsonData2 = jsonData.get_Item("code");
				if (!jsonData2.IsInt || jsonData2.Int != 0)
				{
					LoggerHelper.Error("Properly some problems occur! JsonStr: [" + text2 + "]");
					return;
				}
				JsonData jsonData3 = jsonData.get_Item("data");
				foreach (string key in jsonData3.Keys)
				{
					JsonData jsonData4 = jsonData3.get_Item(key);
					dictionary.set_Item(key, new List<ENFCILEAHFC>());
					foreach (JsonData item2 in (IEnumerable)jsonData4)
					{
						int num3 = HFKAEGCLGKO.CNKMMBELCCG(item2, "gun_id");
						long pLBJLNMMDCI = HFKAEGCLGKO.MKEDOPKPMNJ(item2, "point");
						int lLHOLOLDGHL = HFKAEGCLGKO.CNKMMBELCCG(item2, "rank");
						if (num3 <= 0)
						{
							LoggerHelper.Error("获得了无效的gunId，请联系平台检查世界Boss排行数据。" + item2.ToJson());
						}
						else
						{
							ENFCILEAHFC item = new ENFCILEAHFC((uint)num3, (ulong)pLBJLNMMDCI, (uint)lLHOLOLDGHL);
							dictionary.get_Item(key).Add(item);
						}
					}
				}
			}
			catch (Exception message)
			{
				LoggerHelper.Error(message);
				dictionary.Clear();
			}
			if (dictionary.Count == 0)
			{
				LoggerHelper.Error("map's empty");
			}
			else
			{
				foreach (KeyValuePair<string, List<ENFCILEAHFC>> item3 in dictionary)
				{
					item3.Value.Sort((ENFCILEAHFC a, ENFCILEAHFC b) => a.IILPPJKCLIO.CompareTo(b.IILPPJKCLIO));
				}
				CS_0024_003C_003E8__locals14._003C_003E4__this.FIPLODDNLBG = dictionary;
				List<ENFCILEAHFC> list = dictionary.get_Item("popularity_rank_list");
				CS_0024_003C_003E8__locals14._003C_003E4__this.BLHNIAKKPNE.MJFFLOGDFGD((int)LKPKEOCIFAI.FJGKDEHCBJB.Count);
				CS_0024_003C_003E8__locals14._003C_003E4__this.BLHNIAKKPNE.NIJCKENBIHJ();
				foreach (ENFCILEAHFC item4 in list)
				{
					CS_0024_003C_003E8__locals14._003C_003E4__this.BLHNIAKKPNE.DGNLHCAMELL(item4);
				}
				List<ENFCILEAHFC> list2 = dictionary.get_Item("score_rank_list");
				CS_0024_003C_003E8__locals14._003C_003E4__this.NJLDPOPCOJC.MJFFLOGDFGD((int)LKPKEOCIFAI.FJGKDEHCBJB.Count);
				CS_0024_003C_003E8__locals14._003C_003E4__this.NJLDPOPCOJC.NIJCKENBIHJ();
				foreach (ENFCILEAHFC item5 in list2)
				{
					CS_0024_003C_003E8__locals14._003C_003E4__this.NJLDPOPCOJC.DGNLHCAMELL(item5);
				}
				CS_0024_003C_003E8__locals14._003C_003E4__this.CPDCKHDKCGK();
				CS_0024_003C_003E8__locals14._003C_003E4__this.GOECLLAIGAP = true;
				CS_0024_003C_003E8__locals14.callback?.Invoke();
				Singleton<MessageSystemEx>.Instance.SendMessage(AFJBEEJGGLM.OnPlatformRankMsgReturned, null, null);
			}
		}));
	}

	public static string CMIOHCNIDFP()
	{
		return HOMJKCMHFCE.OEFJKLGKDEC(570150);
	}

	public static string CHOEJMHNFMM(uint BBADBPKMNDA)
	{
		uint num = KJCDGIMEPEC(BBADBPKMNDA);
		return $"WorldBoss_{num}_Request_Change_Role_Timestamp";
	}

	public bool AKJKJJNNGBA(uint BBADBPKMNDA)
	{
		if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(BBADBPKMNDA))
		{
			return false;
		}
		MHJLIKCPLAK mHJLIKCPLAK = HFKAEGCLGKO.HBECPFFJHJI(BBADBPKMNDA);
		if (mHJLIKCPLAK == null)
		{
			return false;
		}
		IAEKPLNJEON dataById = LKPKEOCIFAI.DDKOIKDFMCK.GetDataById(mHJLIKCPLAK.OGNPBBFEPAF);
		uint num = CIFKMJHNDMN(BBADBPKMNDA);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num2 = dataById.BJHIGAPDGBP[i];
			if (LKPKEOCIFAI.HAPFPDHKFJE.GetDataById(num2).EHDNIIBHCKE <= num && !KJFPMCDKKFP(BBADBPKMNDA, num2))
			{
				return true;
			}
		}
		return false;
	}

	private int IMFGFCPEJLJ(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		foreach (ABODIJCIPCF item in Singleton<AGGGDPHMFMI>.Instance.MGPFDIJGPCG())
		{
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(item.BJHIGAPDGBP);
			if (dataById.PAPJDGEPNMB == 26 && FBGJMJOALOO(dataById.IHCHOJFOAAJ) == GKJLPBCKBLK.Result)
			{
				return (!GGFFHBGJAJE(dataById.IHCHOJFOAAJ).HDOMMGKLBLP()) ? 1 : 0;
			}
		}
		return 0;
	}

	public void BIGALOPOCEP(uint BBADBPKMNDA)
	{
		GKJLPBCKBLK gKJLPBCKBLK = FBGJMJOALOO(BBADBPKMNDA);
		if (gKJLPBCKBLK == GKJLPBCKBLK.Battle)
		{
			GEMGHFMPHGI(BBADBPKMNDA).MMLHJMNELBO();
		}
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool EBBEEKCDLJO(uint BBADBPKMNDA, out uint GGELCJBEGHB)
	{
		GGELCJBEGHB = 0u;
		if (OMMHPKBDFDO(BBADBPKMNDA) == 0)
		{
			return false;
		}
		uint num = (uint)IELHHBLKHLM.CCMCAKEAHLF(Singleton<AccountNetCmdHandler>.Instance.GetUID());
		if (num == 0)
		{
			num = IELHHBLKHLM.FKJBGJONBJD.IILPPJKCLIO;
		}
		if (num == 0 || num > LKPKEOCIFAI.OIMAKIHDIPN.HGGHMBJJJKG)
		{
			GGELCJBEGHB = IELHHBLKHLM.AGMECIEFKJB;
			return false;
		}
		GGELCJBEGHB = num;
		return true;
	}

	private void FHMEIIEOKNO(HNMPFMKMEAD IHIJNGMLPPK)
	{
		GEMGHFMPHGI(IHIJNGMLPPK.KPHCPDGPJBC).HLBCOAKIFOB(IHIJNGMLPPK.DBBDIEGFMAK);
	}

	public bool GKPAKOFCMBC(uint BBADBPKMNDA)
	{
		GKJLPBCKBLK gKJLPBCKBLK = FBGJMJOALOO(BBADBPKMNDA);
		if (gKJLPBCKBLK == GKJLPBCKBLK.Battle)
		{
			return GEMGHFMPHGI(BBADBPKMNDA).AHNDMGMLFEM;
		}
		return false;
	}

	[IteratorStateMachine(typeof(FHFNIMOCIBA))]
	private IEnumerator IOFBMDJEFMM(string FMBBPDFFBOA, Action<object> JJKNCOLEFOO)
	{
		//yield-return decompiler failed: Could not find currentField
		return new FHFNIMOCIBA(0)
		{
			url = FMBBPDFFBOA,
			callback = JJKNCOLEFOO
		};
	}

	public uint IHMNLGKIEFI(uint BBADBPKMNDA)
	{
		return FBGJMJOALOO(BBADBPKMNDA) switch
		{
			GKJLPBCKBLK.Prepare => FIMBEDNAPNL(BBADBPKMNDA)?.IFJFCMHELAI() ?? 0, 
			GKJLPBCKBLK.Battle => GEMGHFMPHGI(BBADBPKMNDA)?.OGEKMBHDCCN ?? 0, 
			GKJLPBCKBLK.Result => GGFFHBGJAJE(BBADBPKMNDA)?.IFJFCMHELAI() ?? 0, 
			_ => 0u, 
		};
	}

	public JCNCKLAHKLE FIMBEDNAPNL(uint BBADBPKMNDA)
	{
		if (!GEKHOHMCCHE.TryGetValue(BBADBPKMNDA, out var value))
		{
			if (FBGJMJOALOO(BBADBPKMNDA) != GKJLPBCKBLK.Prepare)
			{
				LoggerHelper.Error($"传入的活动不是准备期: activityId[{BBADBPKMNDA}]");
				return null;
			}
			value = new JCNCKLAHKLE(BBADBPKMNDA);
			GEKHOHMCCHE.Add(BBADBPKMNDA, value);
		}
		return value;
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BLCIFMLPDEH>(AFKDMDMGOAJ.MsgScActivityWorldBossInfo, ENALGCIFIPH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EDOIDCOEIGH>(AFKDMDMGOAJ.MsgScActivityWorldBossPayTickets, CONLBMIEIIK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DJKDMEIMOOI>(AFKDMDMGOAJ.MsgScActivityWorldBossRaid, GBFHJKMNFHI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ANJCBPGJAPA>(AFKDMDMGOAJ.MsgScActivityWorldBossCampRank, FNHFNBAAAHF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NKFABPJFLIK>(AFKDMDMGOAJ.MsgScActivityWorldBossSelectGun, JBPAGGNIPJL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AKEMDMCOEGH>(AFKDMDMGOAJ.MsgScActivityWorldBossGetReward, AIMJNFHFIIJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CDFLHOFPBJF>(AFKDMDMGOAJ.MsgScActivityWorldBossVoucher, OKEKELDIGDE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HNMPFMKMEAD>(AFKDMDMGOAJ.MsgScActivityWorldBossVoucherBackup, FHMEIIEOKNO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MIGHMIEDADD>(AFKDMDMGOAJ.MsgScCommonQuestCountUpdate, INHCGFEECAN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DAABGJAHEON>(AFKDMDMGOAJ.MsgScCommonQuestTakeReward, GANIGJLJJGD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OKNJLAECHBK>(AFKDMDMGOAJ.MsgScActivityWorldBossRemainHp, EDBOGCCGAFN);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Activity/WorldBoss/Battle/GunSupport/VouchReward", KPNJLBMLPAP);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Activity/WorldBoss/Battle/GunSupport/VouchEnable", BNLECEIPADK);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Activity/WorldBoss/Battle/BossChallenge/ScoreReward", GMIOJPPELGJ);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Activity/WorldBoss/Battle/BossChallenge/StartBattle", EDCAGMJGHBD);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Activity/WorldBoss/Result/Checked", IMFGFCPEJLJ);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Activity/WorldBoss/Prepare/QuestReward", IIAOPPKHLAF);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Activity/WorldBoss/Prepare/CharaUnselect", NHHMJIGJBJP);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Activity/WorldBoss/Battle/CharaUnselect", GPAEBDKCMFG);
		Singleton<EDKIFPKEJCF>.Instance.ICPFKGDAFPK("Main/Activity/WorldBoss", CJJPMKCAEII);
		Singleton<MessageSystemEx>.Instance.AddListener(41307u, ILHPOEENPBB);
	}

	private void CONLBMIEIIK(EDOIDCOEIGH IHIJNGMLPPK)
	{
		GEMGHFMPHGI(IHIJNGMLPPK.KPHCPDGPJBC).NKKIHBBDIFC(IHIJNGMLPPK.NDKEFJFNKBI);
	}

	private void ILHPOEENPBB(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBoss/Result/Checked");
	}

	public static bool DGDMDOLKJEG(uint BBADBPKMNDA, bool NCEKNECJKOI = false)
	{
		long num = MGFHMELPHBF(BBADBPKMNDA);
		uint num2 = LKPKEOCIFAI.OIMAKIHDIPN.FODIMLBPFPP;
		uint num3 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		long num4 = num + num2;
		if (num4 > num3)
		{
			if (NCEKNECJKOI)
			{
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(570181), NJLJGIPKOMP.DPNHHMCGAOC(num4)));
			}
			return false;
		}
		return true;
	}

	public uint JHEECIFNIMA(uint BBADBPKMNDA)
	{
		if (EBBEEKCDLJO(BBADBPKMNDA, out var GGELCJBEGHB))
		{
			FDDCCLJEMFK fDDCCLJEMFK = IELHHBLKHLM.NIKJICMONLP((int)(GGELCJBEGHB - 1));
			if (fDDCCLJEMFK != null)
			{
				return fDDCCLJEMFK.ADFLCMPNINC.FMGBEOFMIDM - OMMHPKBDFDO(BBADBPKMNDA) + 1;
			}
			return 0u;
		}
		FDDCCLJEMFK fDDCCLJEMFK2 = IELHHBLKHLM.NIKJICMONLP((int)LKPKEOCIFAI.OIMAKIHDIPN.HGGHMBJJJKG);
		if (fDDCCLJEMFK2 == null)
		{
			fDDCCLJEMFK2 = IELHHBLKHLM.JKBPBEMPKMA();
		}
		if (fDDCCLJEMFK2 == null)
		{
			return 0u;
		}
		return fDDCCLJEMFK2.ADFLCMPNINC.FMGBEOFMIDM - OMMHPKBDFDO(BBADBPKMNDA) + 1;
	}

	private void DFGIEKIAOBL(ANJCBPGJAPA IHIJNGMLPPK)
	{
		IELHHBLKHLM.OCLNABBFDJA(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		IELHHBLKHLM.AGMECIEFKJB = IHIJNGMLPPK.JHAPEDOJHAM;
		IELHHBLKHLM.FKJBGJONBJD.IILPPJKCLIO = IHIJNGMLPPK.CBCONHANHBF.IILPPJKCLIO;
		if (IHIJNGMLPPK.BADNHLIGBMF - IHIJNGMLPPK.KPGNGBOPEAB + 1 != IHIJNGMLPPK.LBPOADKAFHA.Count)
		{
			return;
		}
		for (int i = 0; i < IHIJNGMLPPK.LBPOADKAFHA.Count; i++)
		{
			AGCKKPCOPKB aGCKKPCOPKB = IHIJNGMLPPK.LBPOADKAFHA[i];
			if (aGCKKPCOPKB.ELNACDAMPEL.EEKPIJAHOFK == Singleton<AccountNetCmdHandler>.Instance.GetUID())
			{
				aGCKKPCOPKB = IELHHBLKHLM.FKJBGJONBJD;
				if (GONBCJADJFE)
				{
					continue;
				}
			}
			IELHHBLKHLM.BFGLFHAGMHF(aGCKKPCOPKB);
		}
	}

	private int KPNJLBMLPAP(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		foreach (KeyValuePair<uint, JCNCKLAHKLE> item in GEKHOHMCCHE)
		{
			if (AKJKJJNNGBA(item.Key))
			{
				return 1;
			}
		}
		foreach (KeyValuePair<uint, KLIKAKFHHHP> item2 in EJLOMOGEOJJ)
		{
			if (AKJKJJNNGBA(item2.Key))
			{
				return 1;
			}
		}
		foreach (KeyValuePair<uint, DOFOMOMPEAD> item3 in EMJNHPCAPOK)
		{
			if (AKJKJJNNGBA(item3.Key))
			{
				return 1;
			}
		}
		return 0;
	}

	public string JGJNNNPKGCH(uint BBADBPKMNDA)
	{
		if (MFOJJCADFLK.FNGCCMMKDEK(FCKEMFOPLFN))
		{
			FCKEMFOPLFN = ClientConfig.GetPlatformUrl("world_rank_url");
			if (MFOJJCADFLK.FNGCCMMKDEK(FCKEMFOPLFN))
			{
				ClientConfig.TryRequireOssResUrl();
				return string.Empty;
			}
		}
		uint num = KJCDGIMEPEC(BBADBPKMNDA);
		return $"{FCKEMFOPLFN}?activity_period_id={num}";
	}

	public static List<KeyValuePair<uint, uint>> JMCPBFLOLHH(uint JJDBINEHHEK, uint PHFMKPIMANB = 0u)
	{
		PHFMKPIMANB = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(PHFMKPIMANB);
		List<KeyValuePair<uint, uint>> list = new List<KeyValuePair<uint, uint>>();
		if (JJDBINEHHEK == 0)
		{
			return list;
		}
		ECDKGCALJHN dataById = LKPKEOCIFAI.CKKLEAFHALF.GetDataById(JJDBINEHHEK);
		if (dataById == null)
		{
			return list;
		}
		foreach (KeyValuePair<uint, uint> item in dataById.MJBEIBBKNIN)
		{
			list.Add(item);
		}
		if (PHFMKPIMANB != 0)
		{
			DCDAKEANMOO dataById2 = LKPKEOCIFAI.KGMMIAMBOII.GetDataById(dataById.PKGIHDBBOEF);
			for (int i = 0; i < dataById2.BJHIGAPDGBP.Count; i++)
			{
				uint num = dataById2.BJHIGAPDGBP[i];
				CMCNBPHKPHL dataById3 = LKPKEOCIFAI.COBGNGPGIKL.GetDataById(num);
				if (dataById3.KOPEKKOAHAD == PHFMKPIMANB)
				{
					list.Add(new KeyValuePair<uint, uint>(dataById3.CMCLLJGIKEI, 1u));
					break;
				}
			}
		}
		list.Sort((KeyValuePair<uint, uint> a, KeyValuePair<uint, uint> b) =>
		{
			OIJFLKHENML dataById4 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(a.Key);
			OIJFLKHENML dataById5 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(b.Key);
			if (dataById4 == null || dataById5 == null)
			{
				if (dataById4 != null)
				{
					return -1;
				}
				return 1;
			}
			if (dataById4.PAPJDGEPNMB != dataById5.PAPJDGEPNMB && (dataById4.PAPJDGEPNMB == 40 || dataById5.PAPJDGEPNMB == 40))
			{
				if (dataById4.PAPJDGEPNMB != 40)
				{
					return 1;
				}
				return -1;
			}
			if (dataById4.PAPJDGEPNMB != dataById5.PAPJDGEPNMB && (dataById4.PAPJDGEPNMB == 37 || dataById5.PAPJDGEPNMB == 37))
			{
				if (dataById4.PAPJDGEPNMB != 37)
				{
					return 1;
				}
				return -1;
			}
			return (dataById4.LLHOLOLDGHL != dataById5.LLHOLOLDGHL) ? dataById5.LLHOLOLDGHL.CompareTo(dataById4.LLHOLOLDGHL) : dataById5.IHCHOJFOAAJ.CompareTo(dataById4.IHCHOJFOAAJ);
		});
		return list;
	}

	public void CIMCNOKJKEM(uint BBADBPKMNDA, uint IKFDAONOKLM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AAFNKLJPFCM aAFNKLJPFCM = new AAFNKLJPFCM();
		aAFNKLJPFCM.KPHCPDGPJBC = BBADBPKMNDA;
		aAFNKLJPFCM.MJCJGJMKAGE = LNABAMMIJIL.TypeTotalScore;
		aAFNKLJPFCM.AILLJFKNAEJ.Add(IKFDAONOKLM);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aAFNKLJPFCM, JJKNCOLEFOO);
	}

	public void CPDCKHDKCGK()
	{
		for (int i = 0; i < LKPKEOCIFAI.FJGKDEHCBJB.Count; i++)
		{
			MBMALCLKELO dataByIndex = LKPKEOCIFAI.FJGKDEHCBJB.GetDataByIndex(i);
			if (!dataByIndex.BDOACHPHOKE)
			{
				ENFCILEAHFC eNFCILEAHFC = BLHNIAKKPNE.PBGCOFCOABG(dataByIndex.IHCHOJFOAAJ);
				if (eNFCILEAHFC == null)
				{
					eNFCILEAHFC = new ENFCILEAHFC(dataByIndex.IHCHOJFOAAJ, 0uL, 0u);
					BLHNIAKKPNE.DGNLHCAMELL(eNFCILEAHFC);
				}
				ENFCILEAHFC eNFCILEAHFC2 = NJLDPOPCOJC.PBGCOFCOABG(dataByIndex.IHCHOJFOAAJ);
				if (eNFCILEAHFC2 == null)
				{
					eNFCILEAHFC2 = new ENFCILEAHFC(dataByIndex.IHCHOJFOAAJ, 0uL, 0u);
					NJLDPOPCOJC.DGNLHCAMELL(eNFCILEAHFC2);
				}
			}
		}
	}

	public uint CIFKMJHNDMN(uint BBADBPKMNDA)
	{
		switch (FBGJMJOALOO(BBADBPKMNDA))
		{
		case GKJLPBCKBLK.Battle:
		{
			KLIKAKFHHHP kLIKAKFHHHP = GEMGHFMPHGI(BBADBPKMNDA);
			if (kLIKAKFHHHP != null)
			{
				return kLIKAKFHHHP.OJFHKMNPENK;
			}
			break;
		}
		}
		return 0u;
	}

	public KLIKAKFHHHP GEMGHFMPHGI(uint BBADBPKMNDA)
	{
		if (!EJLOMOGEOJJ.TryGetValue(BBADBPKMNDA, out var value))
		{
			if (FBGJMJOALOO(BBADBPKMNDA) != GKJLPBCKBLK.Battle)
			{
				return null;
			}
			value = new KLIKAKFHHHP(BBADBPKMNDA);
			EJLOMOGEOJJ.Add(BBADBPKMNDA, value);
		}
		return value;
	}

	public void OEGOOOCFEPO(uint BBADBPKMNDA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		uint num = EEIKNPHLGIN(BBADBPKMNDA);
		if (num >= PDJMNKGLLME(BBADBPKMNDA))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(106012));
			return;
		}
		IGBPCCKMIFC iGBPCCKMIFC = new IGBPCCKMIFC();
		iGBPCCKMIFC.KPHCPDGPJBC = BBADBPKMNDA;
		iGBPCCKMIFC.NDKEFJFNKBI = num + 1;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iGBPCCKMIFC, JJKNCOLEFOO);
	}

	public void JFLJLBBHHOA(uint BBADBPKMNDA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KLIKAKFHHHP kLIKAKFHHHP = GEMGHFMPHGI(BBADBPKMNDA);
		if (kLIKAKFHHHP == null)
		{
			return;
		}
		AAFNKLJPFCM aAFNKLJPFCM = new AAFNKLJPFCM();
		aAFNKLJPFCM.KPHCPDGPJBC = BBADBPKMNDA;
		aAFNKLJPFCM.MJCJGJMKAGE = LNABAMMIJIL.TypeVoucher;
		IAEKPLNJEON dataById = LKPKEOCIFAI.DDKOIKDFMCK.GetDataById(kLIKAKFHHHP.KLCKEEDOBPO.OGNPBBFEPAF);
		if (dataById == null)
		{
			return;
		}
		uint num = kLIKAKFHHHP.OJFHKMNPENK;
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num2 = dataById.BJHIGAPDGBP[i];
			if (!kLIKAKFHHHP.KJFPMCDKKFP(num2))
			{
				MJNKNGIKHML dataById2 = LKPKEOCIFAI.HAPFPDHKFJE.GetDataById(num2);
				if (num >= dataById2.EHDNIIBHCKE)
				{
					aAFNKLJPFCM.AILLJFKNAEJ.Add(num2);
				}
			}
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aAFNKLJPFCM, JJKNCOLEFOO);
	}

	public void CPGCPLAPIEP(uint BBADBPKMNDA, uint IKFDAONOKLM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AAFNKLJPFCM aAFNKLJPFCM = new AAFNKLJPFCM();
		aAFNKLJPFCM.KPHCPDGPJBC = BBADBPKMNDA;
		aAFNKLJPFCM.MJCJGJMKAGE = LNABAMMIJIL.TypeVoucher;
		aAFNKLJPFCM.AILLJFKNAEJ.Add(IKFDAONOKLM);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aAFNKLJPFCM, JJKNCOLEFOO);
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void OBPOMBJDNOF()
	{
		foreach (string item in MAEELGMCMAO)
		{
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(item);
		}
		foreach (string item2 in PIELNFPMBHK)
		{
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(item2);
		}
		foreach (string item3 in AMOCPGIMCDO)
		{
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(item3);
		}
	}

	private void AIMJNFHFIIJ(AKEMDMCOEGH IHIJNGMLPPK)
	{
		switch (FBGJMJOALOO(IHIJNGMLPPK.KPHCPDGPJBC))
		{
		case GKJLPBCKBLK.Prepare:
			if (IHIJNGMLPPK.MJCJGJMKAGE == LNABAMMIJIL.TypeShare)
			{
				FIMBEDNAPNL(IHIJNGMLPPK.KPHCPDGPJBC).KCACIMOOCMA();
			}
			break;
		case GKJLPBCKBLK.Battle:
			GEMGHFMPHGI(IHIJNGMLPPK.KPHCPDGPJBC).OOHGENDEFEH(IHIJNGMLPPK.MJCJGJMKAGE, IHIJNGMLPPK.AILLJFKNAEJ);
			break;
		case GKJLPBCKBLK.Result:
			if (IHIJNGMLPPK.MJCJGJMKAGE == LNABAMMIJIL.TypeShare)
			{
				GGFFHBGJAJE(IHIJNGMLPPK.KPHCPDGPJBC).KCACIMOOCMA();
			}
			break;
		}
		switch (IHIJNGMLPPK.MJCJGJMKAGE)
		{
		case LNABAMMIJIL.TypeVoucher:
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBoss/Battle/GunSupport/VouchReward");
			break;
		case LNABAMMIJIL.TypeTotalScore:
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBoss/Battle/BossChallenge/ScoreReward");
			break;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(AFJBEEJGGLM.OnShareRewardGot, null, null);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBoss/Battle/GunSupport/VouchEnable");
	}

	public static MapField<uint, uint> AKICHNBLIOB(uint JJDBINEHHEK)
	{
		if (JJDBINEHHEK == 0)
		{
			return new MapField<uint, uint>();
		}
		KOKAKOFIFFO dataById = LKPKEOCIFAI.BELLGAOIHCL.GetDataById(JJDBINEHHEK);
		if (dataById == null)
		{
			return new MapField<uint, uint>();
		}
		return dataById.MJBEIBBKNIN;
	}

	public bool LABEIMIAFAG(uint BBADBPKMNDA, uint AOMGNOGLLKF)
	{
		switch (FBGJMJOALOO(BBADBPKMNDA))
		{
		case GKJLPBCKBLK.Battle:
		{
			KLIKAKFHHHP kLIKAKFHHHP = GEMGHFMPHGI(BBADBPKMNDA);
			if (kLIKAKFHHHP != null)
			{
				return kLIKAKFHHHP.LABEIMIAFAG(AOMGNOGLLKF);
			}
			break;
		}
		}
		return false;
	}

	private void FNHFNBAAAHF(ANJCBPGJAPA IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.OMPKIALFHKL == Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(CHKHOJCECPE(IHIJNGMLPPK.LMCKFHOGJDO)))
		{
			DFGIEKIAOBL(IHIJNGMLPPK);
		}
		else
		{
			NDLLPFAAMDP(IHIJNGMLPPK);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(AFJBEEJGGLM.OnCampRankMsgReturned, null, null);
	}

	public static void OGHFNKMDICH(uint BBADBPKMNDA, uint DJBGJECPPLA)
	{
		Singleton<BNDNAEHHCIL>.Instance.FKJAAIKKCJH = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
	}

	public int MIBOHFFMAMN()
	{
		return BLHNIAKKPNE.AOOCDKBNGED;
	}

	public override void PDMONGPIPCG()
	{
		FCJANODCMOJ();
		if (!PADAJEEBMCI)
		{
			PADAJEEBMCI = true;
			BLHNIAKKPNE.MJFFLOGDFGD((int)LKPKEOCIFAI.FJGKDEHCBJB.Count);
			NJLDPOPCOJC.MJFFLOGDFGD((int)LKPKEOCIFAI.FJGKDEHCBJB.Count);
			CPDCKHDKCGK();
		}
		OBPOMBJDNOF();
	}

	public static uint HKGOOCJPDHD(uint BBADBPKMNDA, uint CFPDINLKEEA)
	{
		uint num = 0u;
		uint num2 = KJCDGIMEPEC(BBADBPKMNDA);
		uint num3 = LKPKEOCIFAI.PJPGADFPBHN.GetDataById(num2).IHCHOJFOAAJ;
		LAPHOCNKJFP dataById = LKPKEOCIFAI.LCKCEDAJEGM.GetDataById(num3);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Length; i++)
		{
			uint num4 = dataById.BJHIGAPDGBP[i];
			KOKAKOFIFFO dataById2 = LKPKEOCIFAI.BELLGAOIHCL.GetDataById(num4);
			if (CFPDINLKEEA >= dataById2.ELFHGHBOKBE)
			{
				num = ((num >= dataById2.IHCHOJFOAAJ) ? num : dataById2.IHCHOJFOAAJ);
			}
		}
		return num;
	}

	public ENFCILEAHFC GFBKOIDCMOM(int LLHOLOLDGHL)
	{
		return BLHNIAKKPNE.NIKJICMONLP(LLHOLOLDGHL);
	}

	public uint EEBOBBCFABK(uint BBADBPKMNDA)
	{
		GKJLPBCKBLK gKJLPBCKBLK = FBGJMJOALOO(BBADBPKMNDA);
		if (gKJLPBCKBLK == GKJLPBCKBLK.Battle)
		{
			return GEMGHFMPHGI(BBADBPKMNDA).BILCKKLCHJO();
		}
		return 0u;
	}

	private int BNLECEIPADK(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		foreach (KeyValuePair<uint, KLIKAKFHHHP> item in EJLOMOGEOJJ)
		{
			if (Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(item.Key))
			{
				MHJLIKCPLAK mHJLIKCPLAK = HFKAEGCLGKO.HBECPFFJHJI(item.Key);
				if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(mHJLIKCPLAK.OLDNKPFDELN, 0L) > 0)
				{
					return 1;
				}
			}
		}
		return 0;
	}

	public ENFCILEAHFC MJMMBLAICNH(uint IODEHIBODGP)
	{
		return NJLDPOPCOJC.PBGCOFCOABG(Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(IODEHIBODGP));
	}

	private void JBPAGGNIPJL(NKFABPJFLIK IHIJNGMLPPK)
	{
		switch (FBGJMJOALOO(IHIJNGMLPPK.KPHCPDGPJBC))
		{
		case GKJLPBCKBLK.Prepare:
			FIMBEDNAPNL(IHIJNGMLPPK.KPHCPDGPJBC).MLHPLAFGNDO(IHIJNGMLPPK);
			break;
		case GKJLPBCKBLK.Battle:
			GEMGHFMPHGI(IHIJNGMLPPK.KPHCPDGPJBC).FHNHFIKBCFE(IHIJNGMLPPK.NHDMAFCHFIK);
			break;
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBoss/Prepare/CharaUnselect");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBoss/Prepare");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBoss");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBoss/Battle/CharaUnselect");
		Singleton<MessageSystemEx>.Instance.SendMessage(AFJBEEJGGLM.OnSupportCharaChanged, null, null);
	}

	public uint AHAHBJEAANL(uint IODEHIBODGP)
	{
		return (uint)NJLDPOPCOJC.EHJGHLOHAAP(Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(IODEHIBODGP));
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	private int IIAOPPKHLAF(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		foreach (ABODIJCIPCF item in Singleton<AGGGDPHMFMI>.Instance.MGPFDIJGPCG())
		{
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(item.BJHIGAPDGBP);
			if (dataById.PAPJDGEPNMB != 26 || FBGJMJOALOO(dataById.IHCHOJFOAAJ) != GKJLPBCKBLK.Prepare)
			{
				continue;
			}
			foreach (JCNCKLAHKLE.OLHAIHPFBMN item2 in FIMBEDNAPNL(dataById.IHCHOJFOAAJ).NKDFGOLEHCE)
			{
				if (item2.NCJGGAEGIEC)
				{
					return 1;
				}
			}
		}
		return 0;
	}

	public uint HNEPHGPKNIN()
	{
		return IELHHBLKHLM.FKJBGJONBJD?.FMGBEOFMIDM ?? 0;
	}

	public uint OMMHPKBDFDO(uint BBADBPKMNDA)
	{
		return FBGJMJOALOO(BBADBPKMNDA) switch
		{
			GKJLPBCKBLK.Prepare => FIMBEDNAPNL(BBADBPKMNDA)?.JOHAFKBDFPB?.OJFHKMNPENK ?? 0, 
			GKJLPBCKBLK.Battle => GEMGHFMPHGI(BBADBPKMNDA).OJFHKMNPENK, 
			GKJLPBCKBLK.Result => GGFFHBGJAJE(BBADBPKMNDA)?.JOHAFKBDFPB?.OJFHKMNPENK ?? 0, 
			_ => 0u, 
		};
	}

	public ulong JHJHPCLIPGN(uint IODEHIBODGP)
	{
		return NJLDPOPCOJC.PBGCOFCOABG(Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(IODEHIBODGP))?.FMGBEOFMIDM ?? 0;
	}

	private int GMIOJPPELGJ(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		foreach (KeyValuePair<uint, JCNCKLAHKLE> item in GEKHOHMCCHE)
		{
			if (GKMDLFIODKD(item.Key))
			{
				return 1;
			}
		}
		foreach (KeyValuePair<uint, KLIKAKFHHHP> item2 in EJLOMOGEOJJ)
		{
			if (GKMDLFIODKD(item2.Key))
			{
				return 1;
			}
		}
		foreach (KeyValuePair<uint, DOFOMOMPEAD> item3 in EMJNHPCAPOK)
		{
			if (GKMDLFIODKD(item3.Key))
			{
				return 1;
			}
		}
		return 0;
	}

	public uint ILBMLBJFBIM(uint BBADBPKMNDA)
	{
		GKJLPBCKBLK gKJLPBCKBLK = FBGJMJOALOO(BBADBPKMNDA);
		if (gKJLPBCKBLK == GKJLPBCKBLK.Battle)
		{
			return GEMGHFMPHGI(BBADBPKMNDA).PAIMJHFJEGI;
		}
		return 0u;
	}

	public void LKIILAIPNEB(uint BBADBPKMNDA)
	{
		uint iODEHIBODGP = BBBOGGOKHLB(BBADBPKMNDA);
		PGCDLFJOLEL.JLMFMPLFJFL($"WorldBossSupportGunRank{BBADBPKMNDA}", (int)AHAHBJEAANL(iODEHIBODGP));
		if (EBBEEKCDLJO(BBADBPKMNDA, out var GGELCJBEGHB))
		{
			PGCDLFJOLEL.JLMFMPLFJFL($"WorldBossPersonVouchRank{BBADBPKMNDA}", (int)GGELCJBEGHB);
		}
	}

	public void GJBDFLIKACE(uint BBADBPKMNDA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NBBAPMCIBEK nBBAPMCIBEK = new NBBAPMCIBEK();
		nBBAPMCIBEK.KPHCPDGPJBC = BBADBPKMNDA;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nBBAPMCIBEK, JJKNCOLEFOO);
	}

	public static long MGFHMELPHBF(uint BBADBPKMNDA)
	{
		return Singleton<BNDNAEHHCIL>.Instance.FKJAAIKKCJH;
	}

	public ulong IGFENNHHNFC(uint IODEHIBODGP)
	{
		return BLHNIAKKPNE.PBGCOFCOABG(Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(IODEHIBODGP))?.FMGBEOFMIDM ?? 0;
	}

	private void CJJPMKCAEII(string JOKMLKMJMFD, int CCFNJIAIHMB)
	{
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/WorldBossItemTab");
	}

	private AMOIIFPPIMJ MKMOEEFGFHI(uint GLMHFKJLMDP)
	{
		AMOIIFPPIMJ aMOIIFPPIMJ = null;
		uint num = uint.MaxValue;
		int index = 0;
		for (int i = 0; i < NEOFKCGCJHA.Count; i++)
		{
			AMOIIFPPIMJ aMOIIFPPIMJ2 = NEOFKCGCJHA.get_Item(i);
			if (aMOIIFPPIMJ2.OMPKIALFHKL == GLMHFKJLMDP)
			{
				aMOIIFPPIMJ = aMOIIFPPIMJ2;
				break;
			}
			if (num > aMOIIFPPIMJ2.GHJDGMFEFDC)
			{
				index = i;
				num = aMOIIFPPIMJ2.GHJDGMFEFDC;
			}
		}
		if (aMOIIFPPIMJ == null)
		{
			if (NEOFKCGCJHA.Count < 4)
			{
				aMOIIFPPIMJ = new AMOIIFPPIMJ();
				aMOIIFPPIMJ.LPGHBBNLIFA();
				NEOFKCGCJHA.Add(aMOIIFPPIMJ);
			}
			else
			{
				aMOIIFPPIMJ = NEOFKCGCJHA.get_Item(index);
				aMOIIFPPIMJ.NIJCKENBIHJ();
			}
			aMOIIFPPIMJ.HKJGFPBNLAN(GLMHFKJLMDP);
		}
		return aMOIIFPPIMJ;
	}

	public void HAPNLNJBALH(uint BBADBPKMNDA, Action AKCHALCGBIH, bool GHKBODMCNCP = false)
	{
		GCCDBMMGBHC CS_0024_003C_003E8__locals3 = new GCCDBMMGBHC();
		CS_0024_003C_003E8__locals3.openPanelFunc = AKCHALCGBIH;
		uint num = HFKAEGCLGKO.HBECPFFJHJI(BBADBPKMNDA)?.IHCHOJFOAAJ ?? 0;
		if (num == 0)
		{
			LoggerHelper.Error($"未获取到正确的 base id, activity id:[{BBADBPKMNDA}]");
		}
		else if (GHKBODMCNCP)
		{
			DNACLEMABBM(num, BBBOGGOKHLB(BBADBPKMNDA), (int rtCode) =>
			{
				CS_0024_003C_003E8__locals3.openPanelFunc?.Invoke();
			});
		}
		else
		{
			CS_0024_003C_003E8__locals3.openPanelFunc?.Invoke();
			DNACLEMABBM(num, BBBOGGOKHLB(BBADBPKMNDA));
		}
	}

	public static uint ILBNLGLPMBN()
	{
		return LKPKEOCIFAI.OIMAKIHDIPN.HGGHMBJJJKG;
	}

	public void LDFLOCDEBEF(uint BBADBPKMNDA, uint IODEHIBODGP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IODEHIBODGP = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(IODEHIBODGP);
		JFKBFOKNNNO jFKBFOKNNNO = new JFKBFOKNNNO();
		jFKBFOKNNNO.KPHCPDGPJBC = BBADBPKMNDA;
		jFKBFOKNNNO.NHDMAFCHFIK = IODEHIBODGP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jFKBFOKNNNO, JJKNCOLEFOO);
	}

	public bool JGNDLPJFONC(uint BBADBPKMNDA)
	{
		switch (FBGJMJOALOO(BBADBPKMNDA))
		{
		case GKJLPBCKBLK.Battle:
		{
			KLIKAKFHHHP kLIKAKFHHHP = GEMGHFMPHGI(BBADBPKMNDA);
			if (kLIKAKFHHHP != null)
			{
				return kLIKAKFHHHP.PFLLKFGHNPK();
			}
			break;
		}
		}
		return false;
	}

	public static uint GKHLFIOMBDL(uint BBADBPKMNDA, uint LLHOLOLDGHL, uint JPMACMEMCEM)
	{
		if (LLHOLOLDGHL == 0 && (JPMACMEMCEM == 0 || JPMACMEMCEM == 100))
		{
			return 0u;
		}
		uint num = uint.MaxValue;
		uint num2 = KJCDGIMEPEC(BBADBPKMNDA);
		GIFDFOAIMCE dataById = LKPKEOCIFAI.OCPNIPINBPO.GetDataById(num2);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Length; i++)
		{
			uint num3 = dataById.BJHIGAPDGBP[i];
			ECDKGCALJHN dataById2 = LKPKEOCIFAI.CKKLEAFHALF.GetDataById(num3);
			if (dataById2.PAPJDGEPNMB == 1)
			{
				if (dataById2.JJKHNFCHHJJ[0] <= LLHOLOLDGHL && LLHOLOLDGHL <= dataById2.JJKHNFCHHJJ[1])
				{
					return num3;
				}
			}
			else if (dataById2.PAPJDGEPNMB == 2 && JPMACMEMCEM <= dataById2.JJKHNFCHHJJ[0])
			{
				num = ((num < num3) ? num : num3);
			}
		}
		if (num != uint.MaxValue)
		{
			return num;
		}
		return 0u;
	}

	public int FKPBPHFOMCJ()
	{
		return NJLDPOPCOJC.AOOCDKBNGED;
	}

	public uint IGGGDMEJHIC(uint BBADBPKMNDA)
	{
		KLIKAKFHHHP kLIKAKFHHHP = GEMGHFMPHGI(BBADBPKMNDA);
		return PDJMNKGLLME(BBADBPKMNDA) - kLIKAKFHHHP.FNIJFEJOJLH;
	}

	public uint PDJMNKGLLME(uint BBADBPKMNDA)
	{
		return (uint)LKPKEOCIFAI.AFKEKLAGAFK.Count;
	}

	public static uint JPAHAOECGKM()
	{
		return LKPKEOCIFAI.OIMAKIHDIPN.PLBMDLFMEJO;
	}

	public void DNACLEMABBM(uint JGCHJNDCACB, uint GLMHFKJLMDP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GLMHFKJLMDP = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(GLMHFKJLMDP);
		AMOIIFPPIMJ aMOIIFPPIMJ = OHPALOBFGPL(JGCHJNDCACB, GLMHFKJLMDP);
		if (aMOIIFPPIMJ != null)
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num - aMOIIFPPIMJ.GHJDGMFEFDC < 6)
			{
				JJKNCOLEFOO?.Invoke(-1000001);
				return;
			}
			aMOIIFPPIMJ.OCLNABBFDJA(num);
		}
		DJJKCBFGEKJ dJJKCBFGEKJ = new DJJKCBFGEKJ();
		dJJKCBFGEKJ.LMCKFHOGJDO = JGCHJNDCACB;
		dJJKCBFGEKJ.OMPKIALFHKL = GLMHFKJLMDP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dJJKCBFGEKJ, JJKNCOLEFOO);
	}

	public uint FIJDFFCHEJB(uint IODEHIBODGP)
	{
		return (uint)BLHNIAKKPNE.EHJGHLOHAAP(Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(IODEHIBODGP));
	}
}
