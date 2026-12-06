using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;
using LobbyEventManager;
using LogEngine;
using UnityEngine;

public class FHBNACNALEO : Singleton<FHBNACNALEO>
{
	[CompilerGenerated]
	private sealed class PFIMDGDGKDI
	{
		public int i;

		public FHBNACNALEO _003C_003E4__this;

		public Func<BaseLobbyEvent, bool> _003C_003E9__0;

		internal bool AJKJNHICEBH(BaseLobbyEvent e)
		{
			return e.EventGuns.IndexOf(_003C_003E4__this.GPLECCNCKMN.get_Item(i)) > -1;
		}

		public PFIMDGDGKDI()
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
	private sealed class FOPMAEDICGB
	{
		public uint paramPartId;

		public GPDCPOHFKPD model;

		public FHBNACNALEO _003C_003E4__this;

		public Action callback;

		public FOPMAEDICGB()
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

		internal void OJGNOAHKIOC(GPDCPOHFKPD obj)
		{
			if (paramPartId != 0)
			{
				model.GACCJPBCPPL(paramPartId);
			}
			_003C_003E4__this.JJNBKAACNCA();
			callback?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class CDJDNDMAGFK
	{
		public uint gunId;

		public Func<BaseLobbyEvent, bool> _003C_003E9__0;

		internal bool AOCLAMEMPPC(BaseLobbyEvent e)
		{
			return e.EventGuns.IndexOf(gunId) > -1;
		}

		public CDJDNDMAGFK()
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
	private sealed class BDOLOALOGLN
	{
		public KIFAHDCJPML spotData;

		internal bool FGKPEABPALC(uint data)
		{
			return spotData.FEPEGPBNILB.Contains(data);
		}

		public BDOLOALOGLN()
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
	private sealed class DFBPMFFPINI
	{
		public List<KGMCKCGNLHH> nodes;

		public FHBNACNALEO _003C_003E4__this;

		public DFBPMFFPINI()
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

		internal void CHKBBPNEJPJ(object o)
		{
			if (LobbyHelper.CPNLJKGNMAK() && nodes != null && nodes.Count > 0)
			{
				_003C_003E4__this.KCOKLDLCFBM(nodes.get_Item(0).OMLLHNECHED);
			}
			_003C_003E4__this.PLJMDJKLEKK = null;
		}
	}

	[CompilerGenerated]
	private sealed class CAEHHEPCABO
	{
		public FHBNACNALEO _003C_003E4__this;

		public uint spotId;

		internal void BGOJGKLFHOE()
		{
			//IL_0004: Expected F8, but got I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((double[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (int)checked((byte)/*Error near IL_0003: Stack underflow*/);
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0008: Unknown opcode: 0xF5*/;
		}

		public CAEHHEPCABO()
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

		internal void ONEBJEMBPNB()
		{
			//IL_0004: Expected F8, but got I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((double[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (int)checked((byte)/*Error near IL_0003: Stack underflow*/);
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0008: Unknown opcode: 0xF5*/;
		}
	}

	[CompilerGenerated]
	private sealed class IMPNCPEEOAP
	{
		public KODADNOCELN interactBase;

		public IMPNCPEEOAP()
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

		internal void GFIJOCMACNI(object obj)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.DHDENMAEPDJ(interactBase);
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f);
		}
	}

	[CompilerGenerated]
	private sealed class GHPGBPHIFNM
	{
		public GPDCPOHFKPD lobbyModelGo;

		internal void CJJGFLOHOKF(object obj)
		{
			lobbyModelGo.NECGLNMBOMO();
		}

		public GHPGBPHIFNM()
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

	public static uint OINDNKHDNCM = 0u;

	public static bool NMDHECCPIPA = false;

	public const string LFKJCCNNADB = "LobbyNormalSpotIdGunKey";

	public const string JBANLDFKDJJ = "LobbyNormalSpotIdCdKey";

	public List<BIEKJCNGBCH> IHGCCNLODPF = new List<BIEKJCNGBCH>();

	public List<uint> GPLECCNCKMN = new List<uint>();

	public Dictionary<uint, EIDJGMBHGMJ> LDJPCIHIOFH = new Dictionary<uint, EIDJGMBHGMJ>();

	public bool BJLDIKGPLIC;

	public bool FEDGAFECJLC;

	public static int HMLAALELLIB = 6;

	private List<uint> MAEBKKCFMCI = new List<uint>();

	private List<uint> CDPHGNGPOCN = new List<uint>();

	private uint NJPACMMHDED;

	private uint FMMJALLDCNM;

	private Dictionary<uint, uint> BIOIGFDEHNI = new Dictionary<uint, uint>();

	private List<uint> NBLNDGBNILN = new List<uint>();

	private List<uint> NPNHDMLEGOH = new List<uint>();

	private Dictionary<uint, uint> JPOOIHKJFLB = new Dictionary<uint, uint>();

	private Dictionary<uint, uint> BNHOGEEENPM = new Dictionary<uint, uint>();

	private List<uint> LGIPFIPGBIL = new List<uint>();

	private Dictionary<uint, List<uint>> DDNJDFHAHIB = new Dictionary<uint, List<uint>>();

	private bool MBGPCCAPKKF;

	private bool LPFNKALHGAF;

	public Dictionary<uint, uint> HLGOHOAPMCK = new Dictionary<uint, uint>();

	private ELFHGMIKNKC PLJMDJKLEKK;

	private AJKNCHEJGEA EFKOMOHKCKG;

	private AJKNCHEJGEA OHDNNBONEFL;

	public void DIBBAKLCAIN(uint GLMHFKJLMDP)
	{
		GHPGBPHIFNM CS_0024_003C_003E8__locals4 = new GHPGBPHIFNM();
		CS_0024_003C_003E8__locals4.lobbyModelGo = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.DEEDIMPHIBA(GLMHFKJLMDP);
		if (CS_0024_003C_003E8__locals4.lobbyModelGo != null)
		{
			CS_0024_003C_003E8__locals4.lobbyModelGo.EHKALJHHFHO();
			OHDNNBONEFL?.OFCHJEBIIKP();
			OHDNNBONEFL = null;
			OHDNNBONEFL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object obj) =>
			{
				CS_0024_003C_003E8__locals4.lobbyModelGo.NECGLNMBOMO();
			});
		}
	}

	private uint HFGKLCMEPMG(uint GLMHFKJLMDP)
	{
		if (!DDNJDFHAHIB.TryGetValue(GLMHFKJLMDP, out var value))
		{
			return 0u;
		}
		int num = 0;
		for (int i = 0; i < value.Count; i++)
		{
			DPDLFJPGOEA dataById = LKPKEOCIFAI.OOMDBPOMENE.GetDataById(value.get_Item(i));
			num += (int)dataById.HKBKMKOIBMD;
		}
		int num2 = UnityEngine.Random.Range(0, num);
		num = 0;
		uint result = 0u;
		for (int j = 0; j < value.Count; j++)
		{
			DPDLFJPGOEA dataById2 = LKPKEOCIFAI.OOMDBPOMENE.GetDataById(value.get_Item(j));
			num += (int)dataById2.HKBKMKOIBMD;
			if (num2 <= num)
			{
				result = dataById2.BDFOCHGIHLA;
				break;
			}
		}
		return result;
	}

	public void HFEGHOGLAGF(uint FGGOFDJBDKM)
	{
		List<BIEKJCNGBCH> list = new List<BIEKJCNGBCH>();
		List<BIEKJCNGBCH> list2 = new List<BIEKJCNGBCH>();
		List<uint> list3 = new List<uint>();
		if (LDJPCIHIOFH.TryGetValue(FGGOFDJBDKM, out var value))
		{
			foreach (KeyValuePair<uint, BIEKJCNGBCH> item in value.IHGCCNLODPF)
			{
				if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ABJLEMKNPKB.JOJMBPMNEON(FGGOFDJBDKM, item.Value.EOICOPLMKAL.OMPKIALFHKL, out var PPNNPBHKKAC) || PPNNPBHKKAC == null)
				{
					continue;
				}
				uint num = PPNNPBHKKAC.EBCMAMLOPAA.ENJFAHGNLKK;
				if (num == item.Key)
				{
					continue;
				}
				list3.Add(item.Key);
				list.Add(item.Value);
				if (value.IHGCCNLODPF.TryGetValue(num, out var value2))
				{
					list3.Add(num);
					if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ABJLEMKNPKB.JOJMBPMNEON(FGGOFDJBDKM, value2.EOICOPLMKAL.OMPKIALFHKL, out PPNNPBHKKAC) && PPNNPBHKKAC != null)
					{
						list.Add(value2);
					}
					else
					{
						list2.Add(value2);
					}
				}
			}
			list = list.Distinct().ToList();
			list2 = list2.Distinct().ToList();
			list3 = list3.Distinct().ToList();
			for (int i = 0; i < list3.Count; i++)
			{
				uint num2 = list3.get_Item(i);
				value.IHGCCNLODPF.Remove(num2);
				MAEBKKCFMCI.Remove(num2);
				CDPHGNGPOCN.Add(num2);
				KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(num2);
				if (dataById != null)
				{
					if (!value.COFFOAKCGEJ.TryGetValue(dataById.NEFOGMJNOGK, out var value3))
					{
						value3 = new List<uint>();
						value.COFFOAKCGEJ.Add(dataById.NEFOGMJNOGK, value3);
					}
					value3.Add(num2);
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ABJLEMKNPKB.JOJMBPMNEON(FGGOFDJBDKM, list.get_Item(j).EOICOPLMKAL.OMPKIALFHKL, out var PPNNPBHKKAC2) && PPNNPBHKKAC2 != null)
				{
					uint num3 = PPNNPBHKKAC2.EBCMAMLOPAA.ENJFAHGNLKK;
					if (value.IHGCCNLODPF.TryGetValue(num3, out var value4))
					{
						LoggerHelper.Info($"设置复合动画时抢占同一个点位，请检查spotId：{num3} oldGunId:{value4.EOICOPLMKAL.OMPKIALFHKL} newGunId:{list.get_Item(j).EOICOPLMKAL.OMPKIALFHKL}");
					}
					else
					{
						list.get_Item(j).IEFEGJGGKMH = num3;
						value.IHGCCNLODPF.Add(num3, list.get_Item(j));
					}
					MAEBKKCFMCI.Add(num3);
					CDPHGNGPOCN.Remove(num3);
					KIFAHDCJPML dataById2 = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(num3);
					if (dataById2 != null && value.COFFOAKCGEJ.TryGetValue(dataById2.NEFOGMJNOGK, out var value5))
					{
						value5.Remove(num3);
					}
				}
			}
			for (int k = 0; k < list2.Count; k++)
			{
				uint num4 = NIOBOGKOMDI(FGGOFDJBDKM, list2.get_Item(k).EOICOPLMKAL.OMPKIALFHKL);
				if (num4 != 0)
				{
					if (value.IHGCCNLODPF.TryGetValue(num4, out var value6))
					{
						LoggerHelper.Info($"设置普通放置时抢占同一个点位，请检查spotId：{num4} oldGunId:{value6.EOICOPLMKAL.OMPKIALFHKL} newGunId:{list2.get_Item(k).EOICOPLMKAL.OMPKIALFHKL}");
						continue;
					}
					value.PCECPGALDJE--;
					MDNKNEKOAHE(FGGOFDJBDKM, num4, list2.get_Item(k));
				}
				else
				{
					LoggerHelper.Info("请检查为什么没有锚点");
				}
			}
		}
		else
		{
			LoggerHelper.Info("没有此房间数据 roomId:" + FGGOFDJBDKM);
		}
	}

	private void HDIHFHHGIOP(PMGFOOCGFFF IALCNEAMIKK)
	{
		uint key = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(IALCNEAMIKK.OMPKIALFHKL);
		BIOIGFDEHNI.set_Item(key, IALCNEAMIKK.FCAIELCBINH);
		Singleton<MessageSystemEx>.Instance.SendMessage(301109u, null);
	}

	private void CBFJNKLGFCL(uint GHBFIPLHELO)
	{
		KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(GHBFIPLHELO);
		KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(dataById.PMCABJDFNDH);
		if (kOALNCOOKKG == null)
		{
			return;
		}
		foreach (KODADNOCELN item in kOALNCOOKKG.MDDAAOBADCH)
		{
			if (item.JNDFOMBONDE.ENJFAHGNLKK == GHBFIPLHELO)
			{
				if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.ODNLJCLKNAI == HJFIHDFHLNM.MFGCJEJKJNM.Interacting)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ExitInteractState, null, null);
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.IDNGBGCMLIL(ICFJNIIILKJ.FreeMove);
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.KMKOEOJNPEB();
				}
				LDIBANCCNEB(item);
			}
		}
	}

	public bool PNJBCBHBBEC(uint GLMHFKJLMDP)
	{
		if (GPLECCNCKMN.Contains(GLMHFKJLMDP))
		{
			return true;
		}
		return false;
	}

	private uint ICDKKPONPCI(List<uint> MGDEDBFDMAA)
	{
		if (MGDEDBFDMAA.Count <= 0)
		{
			return 0u;
		}
		uint num = 0u;
		float num2 = 0f;
		for (int i = 0; i < MGDEDBFDMAA.Count; i++)
		{
			LDJPCIHIOFH.TryGetValue(MGDEDBFDMAA.get_Item(i), out var value);
			float num3 = PNKHDCEHHIH(value);
			num2 += (float)value.CFHNBPKMFLD * num3;
		}
		float num4 = UnityEngine.Random.Range(0f, num2);
		num2 = 0f;
		for (int j = 0; j < MGDEDBFDMAA.Count; j++)
		{
			LDJPCIHIOFH.TryGetValue(MGDEDBFDMAA.get_Item(j), out var value2);
			float num5 = PNKHDCEHHIH(value2);
			num2 += (float)value2.CFHNBPKMFLD * num5;
			if (num4 <= num2)
			{
				num = MGDEDBFDMAA.get_Item(j);
				break;
			}
		}
		if (num == 0)
		{
			num = MGDEDBFDMAA.get_Item(0);
		}
		return num;
	}

	public uint OBHENBLCGHL()
	{
		uint num = LKPKEOCIFAI.IHMIGPPBMCB.NICFPAHOENB;
		for (int i = 0; i < Singleton<KCCEOAPFOEH>.Instance.GIMGFEPLAFP.Count; i++)
		{
			POAKFPDCHCF dataById = LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(Singleton<KCCEOAPFOEH>.Instance.GIMGFEPLAFP.get_Item(i));
			if (dataById != null)
			{
				num += dataById.JKPBLMGCFBP;
			}
		}
		return (uint)Mathf.Min((int)LKPKEOCIFAI.IHMIGPPBMCB.IKCHGCICBAD, (int)num);
	}

	private void KFFLIKNLFBL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.HEKDAKMJOPG = true;
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnRoomLoadRefreshGuns, null, null);
	}

	private void JAJAEAAHCMB()
	{
		KeyValuePair<uint, uint> keyValuePair = LKPKEOCIFAI.IHMIGPPBMCB.HILOLKBGLMB.First();
		NJPACMMHDED = keyValuePair.Key;
		FMMJALLDCNM = keyValuePair.Value;
	}

	private void EPBFMAKJDGJ()
	{
		DDNJDFHAHIB.Clear();
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		Dictionary<uint, uint> hCIHIJMAFGE = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ABJLEMKNPKB.HCIHIJMAFGE;
		LKPKEOCIFAI.OOMDBPOMENE.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.OOMDBPOMENE.Count; i++)
		{
			hCIHIJMAFGE.TryGetValue(LKPKEOCIFAI.OOMDBPOMENE[i].PLICOCCGIGE, out var value);
			if (num - value <= LKPKEOCIFAI.IHMIGPPBMCB.ECCODMKANDM * 60)
			{
				continue;
			}
			List<uint> list = DMGCCBFJLBB(LKPKEOCIFAI.OOMDBPOMENE[i].OMPKIALFHKL);
			for (int j = 0; j < list.Count; j++)
			{
				if (!DDNJDFHAHIB.TryGetValue(list.get_Item(j), out var value2))
				{
					value2 = new List<uint>();
					DDNJDFHAHIB.Add(list.get_Item(j), value2);
				}
				value2.Add(LKPKEOCIFAI.OOMDBPOMENE[i].PLICOCCGIGE);
			}
		}
	}

	public void IJMPKCOGDNG()
	{
		ODHJNKKDAGK();
		CPJACGBPABM();
		EAAHKCLOMFM();
		List<BIEKJCNGBCH> list = new List<BIEKJCNGBCH>();
		List<BIEKJCNGBCH> list2 = new List<BIEKJCNGBCH>();
		for (int i = 0; i < IHGCCNLODPF.Count; i++)
		{
			if (IHGCCNLODPF.get_Item(i) != null)
			{
				if (IHGCCNLODPF.get_Item(i).FCAIELCBINH != 0)
				{
					list.Add(IHGCCNLODPF.get_Item(i));
				}
				else
				{
					list2.Add(IHGCCNLODPF.get_Item(i));
				}
			}
		}
		List<BIEKJCNGBCH> list3 = new List<BIEKJCNGBCH>();
		NPLFHEILBBK(list, list3, IOIKIDAHHHL: true);
		NPLFHEILBBK(list2, list3, IOIKIDAHHHL: true);
		int num = 0;
		while (list3.Count > 0 && num < 10)
		{
			List<BIEKJCNGBCH> list4 = new List<BIEKJCNGBCH>();
			NPLFHEILBBK(list3, list4, IOIKIDAHHHL: false);
			list3 = list4;
			num++;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ABJLEMKNPKB.NOJLCLCPLDA();
	}

	private void MDNKNEKOAHE(uint FGGOFDJBDKM, uint GHBFIPLHELO, BIEKJCNGBCH NILPEBIFCJF)
	{
		MAEBKKCFMCI.Add(GHBFIPLHELO);
		CDPHGNGPOCN.Remove(GHBFIPLHELO);
		NILPEBIFCJF.IEFEGJGGKMH = GHBFIPLHELO;
		if (!LDJPCIHIOFH.TryGetValue(FGGOFDJBDKM, out var value))
		{
			return;
		}
		value.PCECPGALDJE++;
		value.IHGCCNLODPF.set_Item(GHBFIPLHELO, NILPEBIFCJF);
		foreach (KeyValuePair<uint, List<uint>> item in value.COFFOAKCGEJ)
		{
			if (item.Value.IndexOf(GHBFIPLHELO) > -1)
			{
				item.Value.Remove(GHBFIPLHELO);
				break;
			}
		}
	}

	public void CJONMIHKFFG(uint JACONMNICNN, uint CJJKMPMJOGB)
	{
		if (BNHOGEEENPM.ContainsKey(JACONMNICNN))
		{
			BNHOGEEENPM.set_Item(JACONMNICNN, CJJKMPMJOGB);
		}
		else
		{
			BNHOGEEENPM.Add(JACONMNICNN, CJJKMPMJOGB);
		}
		BNBIEELLEML.LMGCMGJHMHP(BNBIEELLEML.KIDHAELLMDL(), BNHOGEEENPM);
	}

	public void DKKMGAKNECP()
	{
		HIEEPMPIBJD();
		ACEMHFHGAIC();
	}

	private void LDIBANCCNEB(KODADNOCELN FMACNHGBJDN)
	{
		IMPNCPEEOAP CS_0024_003C_003E8__locals2 = new IMPNCPEEOAP();
		CS_0024_003C_003E8__locals2.interactBase = FMACNHGBJDN;
		EFKOMOHKCKG?.OFCHJEBIIKP();
		EFKOMOHKCKG = null;
		EFKOMOHKCKG = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object obj) =>
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.DHDENMAEPDJ(CS_0024_003C_003E8__locals2.interactBase);
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f);
		});
	}

	public void CCKONLKPDJB(uint GLMHFKJLMDP, uint GHBFIPLHELO, uint CHGGIPKBIKF = 0u, uint MKLADNKPGNO = 0u, Action JJKNCOLEFOO = null, bool FJCGEGLFAMI = false, bool AMFICNDPLML = false, bool MGFANELHGJO = false)
	{
		KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(GHBFIPLHELO);
		if (dataById == null)
		{
			LoggerHelper.Info("spotId无配置");
			return;
		}
		if (IGPNKLIFDKE() == GHBFIPLHELO)
		{
			LoggerHelper.Info("指挥官占用此点位");
			return;
		}
		uint num = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById.ELMFPICBGKN).EIOGAFCGGAF;
		if (FJCGEGLFAMI)
		{
			if (!Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(dataById.ELMFPICBGKN))
			{
				LoggerHelper.Info("家具未解锁");
				return;
			}
			if (num != MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH)
			{
				LoggerHelper.Info("指定锚点没有在当前房间");
				return;
			}
		}
		LDJPCIHIOFH.TryGetValue(num, out var value);
		if (value == null)
		{
			LoggerHelper.Info("房间不可能存在空值");
			return;
		}
		List<uint> list = new List<uint>();
		BIEKJCNGBCH bIEKJCNGBCH = HHJLMCJMOFD(GHBFIPLHELO);
		if (bIEKJCNGBCH != null)
		{
			uint fGGOFDJBDKM = LAIDNMAOHJJ(GHBFIPLHELO);
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ABJLEMKNPKB.JOJMBPMNEON(fGGOFDJBDKM, bIEKJCNGBCH.ODIOMGCMBHK.OMPKIALFHKL, out var PPNNPBHKKAC))
			{
				for (int i = 0; i < PPNNPBHKKAC.EBCMAMLOPAA.IHIDJKOAPPJ.Count; i++)
				{
					list.Add(PPNNPBHKKAC.EBCMAMLOPAA.IHIDJKOAPPJ[i]);
				}
			}
		}
		if (dataById.DIGGGGNCLMD != 0)
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.PPHCPCENCHE.GetDataById(dataById.DIGGGGNCLMD)?.IEFEGJGGKMH;
			if (repeatedField != null)
			{
				for (int j = 0; j < repeatedField.Count; j++)
				{
					if (repeatedField[j] != GHBFIPLHELO)
					{
						list.Add(repeatedField[j]);
					}
				}
			}
		}
		if (MGFANELHGJO)
		{
			NBLNDGBNILN.Add(GHBFIPLHELO);
			NBLNDGBNILN.AddRange(list);
		}
		GLMHFKJLMDP = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(GLMHFKJLMDP);
		LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(num);
		BIEKJCNGBCH bIEKJCNGBCH2 = null;
		List<uint> list2 = new List<uint>();
		foreach (KeyValuePair<uint, EIDJGMBHGMJ> item3 in LDJPCIHIOFH)
		{
			if (bIEKJCNGBCH2 == null)
			{
				foreach (KeyValuePair<uint, BIEKJCNGBCH> item4 in item3.Value.IHGCCNLODPF)
				{
					if (item4.Value.ODIOMGCMBHK.OMPKIALFHKL != GLMHFKJLMDP)
					{
						continue;
					}
					if (item3.Value.IDCDOBMGOKG == num && item4.Key == GHBFIPLHELO)
					{
						bool flag = false;
						if (CHGGIPKBIKF != 0)
						{
							if (item4.Value.ODIOMGCMBHK.DJJLILLNKDF == CHGGIPKBIKF)
							{
								if (MKLADNKPGNO != 0)
								{
									if (item4.Value.ODIOMGCMBHK.NBJEJPIKNFM == MKLADNKPGNO)
									{
										flag = true;
									}
								}
								else
								{
									flag = true;
								}
							}
						}
						else
						{
							flag = true;
						}
						if (flag)
						{
							LoggerHelper.Info("已经在需要的点位上了");
							if (AMFICNDPLML)
							{
								HFGCKFCIHAK(GLMHFKJLMDP, item4.Value, CHGGIPKBIKF, MKLADNKPGNO);
							}
							JJKNCOLEFOO?.Invoke();
							return;
						}
					}
					bIEKJCNGBCH2 = item4.Value;
					item3.Value.IHGCCNLODPF.Remove(item4.Key);
					break;
				}
			}
			if (item3.Value.PCECPGALDJE >= item3.Value.HJMLCFNEBCC || item3.Value.COFFOAKCGEJ.Count <= 0)
			{
				continue;
			}
			foreach (KeyValuePair<uint, List<uint>> item5 in item3.Value.COFFOAKCGEJ)
			{
				if (item5.Value.Count > 0)
				{
					list2.Add(item3.Key);
					break;
				}
			}
		}
		if (bIEKJCNGBCH2 == null)
		{
			(uint, uint) tuple = PHJMIMBMIEN(GLMHFKJLMDP);
			uint item = tuple.Item1;
			uint item2 = tuple.Item2;
			bIEKJCNGBCH2 = new BIEKJCNGBCH(GHBFIPLHELO, new LPOKFKHMMPO
			{
				OMPKIALFHKL = GLMHFKJLMDP,
				DJJLILLNKDF = item,
				NBJEJPIKNFM = item2,
				FCAIELCBINH = 0u,
				EEJOMFGPPLE = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(),
				IECIINGBPCE = new KGLGPOBFABJ
				{
					OLHCEDOOEKK = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(),
					OGOCEOFAONF = 0u
				}
			});
		}
		else
		{
			bIEKJCNGBCH2.IEFEGJGGKMH = GHBFIPLHELO;
		}
		if (value.PCECPGALDJE >= value.HJMLCFNEBCC)
		{
			List<(uint, BIEKJCNGBCH)> list3 = new List<(uint, BIEKJCNGBCH)>();
			List<(uint, BIEKJCNGBCH)> list4 = new List<(uint, BIEKJCNGBCH)>();
			List<(uint, BIEKJCNGBCH)> list5 = new List<(uint, BIEKJCNGBCH)>();
			foreach (KeyValuePair<uint, BIEKJCNGBCH> item6 in value.IHGCCNLODPF)
			{
				if (item6.Value.FCAIELCBINH == 0)
				{
					list3.Add((item6.Key, item6.Value));
				}
				else if (item6.Value.FCAIELCBINH != value.IDCDOBMGOKG)
				{
					list4.Add((item6.Key, item6.Value));
				}
				else
				{
					list5.Add((item6.Key, item6.Value));
				}
			}
			uint num2 = 0u;
			BIEKJCNGBCH bIEKJCNGBCH3 = null;
			if (list3.Count > 0)
			{
				int index = UnityEngine.Random.Range(0, list3.Count);
				(num2, bIEKJCNGBCH3) = list3.get_Item(index);
			}
			else if (list4.Count > 0)
			{
				int index2 = UnityEngine.Random.Range(0, list4.Count);
				(num2, bIEKJCNGBCH3) = list4.get_Item(index2);
			}
			else if (list5.Count > 0)
			{
				int index3 = UnityEngine.Random.Range(0, list5.Count);
				(num2, bIEKJCNGBCH3) = list5.get_Item(index3);
			}
			if (num2 != 0)
			{
				if (list2.Count > 0)
				{
					bool flag2 = false;
					int num3 = 0;
					while (!flag2 && num3 < 10)
					{
						uint num4 = ICDKKPONPCI(list2);
						uint num5 = NIOBOGKOMDI(num4, bIEKJCNGBCH3.ODIOMGCMBHK.OMPKIALFHKL);
						if (num5 != 0)
						{
							MDNKNEKOAHE(num4, num5, bIEKJCNGBCH3);
							flag2 = true;
						}
						else
						{
							num3++;
						}
					}
				}
				value.IHGCCNLODPF.Remove(num2);
			}
		}
		value.IHGCCNLODPF.TryGetValue(GHBFIPLHELO, out var value2);
		if (value2 != null)
		{
			uint num6 = NIOBOGKOMDI(num, value2.ODIOMGCMBHK.OMPKIALFHKL);
			if (num6 != 0)
			{
				MDNKNEKOAHE(num, num6, value2);
			}
			else
			{
				LoggerHelper.Info("此房间没有合适的点位了，进入随机看看");
				bool flag3 = false;
				int num7 = 0;
				while (!flag3 && num7 < 10)
				{
					uint num8 = ICDKKPONPCI(list2);
					uint num9 = NIOBOGKOMDI(num8, value2.ODIOMGCMBHK.OMPKIALFHKL);
					if (num9 != 0)
					{
						MDNKNEKOAHE(num8, num9, value2);
						flag3 = true;
					}
					else
					{
						num7++;
					}
				}
			}
		}
		value.IHGCCNLODPF.set_Item(GHBFIPLHELO, bIEKJCNGBCH2);
		for (int k = 0; k < list.Count; k++)
		{
			BIEKJCNGBCH bIEKJCNGBCH4 = HHJLMCJMOFD(list.get_Item(k));
			if (bIEKJCNGBCH4 == null)
			{
				continue;
			}
			value.IHGCCNLODPF.Remove(bIEKJCNGBCH4.IEFEGJGGKMH);
			uint num10 = NIOBOGKOMDI(num, bIEKJCNGBCH4.ODIOMGCMBHK.OMPKIALFHKL);
			if (num10 != 0)
			{
				MDNKNEKOAHE(num, num10, bIEKJCNGBCH4);
				continue;
			}
			LoggerHelper.Info("此房间没有合适的点位了，进入随机看看");
			bool flag4 = false;
			int num11 = 0;
			while (!flag4 && num11 < 10)
			{
				uint num12 = ICDKKPONPCI(list2);
				uint num13 = NIOBOGKOMDI(num12, bIEKJCNGBCH4.ODIOMGCMBHK.OMPKIALFHKL);
				if (num13 != 0)
				{
					MDNKNEKOAHE(num12, num13, bIEKJCNGBCH4);
					flag4 = true;
				}
				else
				{
					num11++;
				}
			}
		}
		if (CHGGIPKBIKF != 0)
		{
			FGJAGHNHGIF(GLMHFKJLMDP, CHGGIPKBIKF, MKLADNKPGNO);
		}
		if (AMFICNDPLML)
		{
			HFGCKFCIHAK(GLMHFKJLMDP, bIEKJCNGBCH2, CHGGIPKBIKF, MKLADNKPGNO);
		}
		if (CHGGIPKBIKF != 0 || MKLADNKPGNO != 0)
		{
			EPEJCACOACP(GHBFIPLHELO, CHGGIPKBIKF, MKLADNKPGNO, JJKNCOLEFOO);
		}
		else
		{
			JJNBKAACNCA();
		}
	}

	public uint PJELFDICGEM(uint GLMHFKJLMDP, uint JACONMNICNN)
	{
		if (BNHOGEEENPM.Count == 0)
		{
			string dBEPIAGFNID = PlayerPrefs.GetString(BNBIEELLEML.KIDHAELLMDL(), "");
			BNHOGEEENPM = BNBIEELLEML.JMIIOBNMBLC(dBEPIAGFNID);
		}
		(uint, uint) tuple = PHJMIMBMIEN(GLMHFKJLMDP);
		if (tuple.Item1 == JACONMNICNN)
		{
			return tuple.Item2;
		}
		if (BNHOGEEENPM.ContainsKey(JACONMNICNN))
		{
			return BNHOGEEENPM.get_Item(JACONMNICNN);
		}
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(JACONMNICNN);
		if (Singleton<KDNAIFILDIH>.Instance.EOACMDIDFFB(dataById))
		{
			return new Dictionary<uint, uint>(dataById.CLNBDIDKEEM(0u)).HFIOGCOCBPK(dataById.IHCHOJFOAAJ);
		}
		return 0u;
	}

	private List<uint> DMGCCBFJLBB(string HJBGODAGJAP)
	{
		List<uint> list = new List<uint>();
		string[] array = HJBGODAGJAP.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			for (int j = 0; j < array2.Length; j++)
			{
				list.Add(Convert.ToUInt32(array2[j]));
			}
		}
		return list.Distinct().ToList();
	}

	private void FACDDABNPNG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DFBPMFFPINI CS_0024_003C_003E8__locals7 = new DFBPMFFPINI();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.nodes = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.BJEIKPKFIPD();
		PLJMDJKLEKK?.OFCHJEBIIKP();
		PLJMDJKLEKK = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object o) =>
		{
			if (LobbyHelper.CPNLJKGNMAK() && CS_0024_003C_003E8__locals7.nodes != null && CS_0024_003C_003E8__locals7.nodes.Count > 0)
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.KCOKLDLCFBM(CS_0024_003C_003E8__locals7.nodes.get_Item(0).OMLLHNECHED);
			}
			CS_0024_003C_003E8__locals7._003C_003E4__this.PLJMDJKLEKK = null;
		});
	}

	public int ECIKLINIJFE()
	{
		int num = 0;
		for (int i = 0; i < IHGCCNLODPF.Count; i++)
		{
			if (IHGCCNLODPF.get_Item(i) != null)
			{
				num++;
			}
		}
		return num;
	}

	private string KMOKALMIACH(uint GLMHFKJLMDP)
	{
		return "LobbyNormalSpotIdGunKey" + GLMHFKJLMDP * 1000;
	}

	private void ACEMHFHGAIC()
	{
		LDJPCIHIOFH.Clear();
		PCILLNJIANJ dataById = LKPKEOCIFAI.FPPKEHHMAOA.GetDataById(1L);
		for (int i = 0; i < dataById.EJOEJOKBFHH.Count; i++)
		{
			if (!LobbyHelper.AJNNEDLFFAO(dataById.EJOEJOKBFHH[i]))
			{
				continue;
			}
			NGGBAOMODNK dataById2 = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(dataById.EJOEJOKBFHH[i]);
			EIDJGMBHGMJ eIDJGMBHGMJ = new EIDJGMBHGMJ();
			eIDJGMBHGMJ.IDCDOBMGOKG = dataById2.EJOEJOKBFHH;
			if (dataById2.PLPGPKCOGJD != null && dataById2.PLPGPKCOGJD.Count > 0)
			{
				foreach (KeyValuePair<uint, uint> item in dataById2.PLPGPKCOGJD)
				{
					eIDJGMBHGMJ.PLPGPKCOGJD.set_Item(item.Key, item.Value);
				}
				LDJPCIHIOFH.Add(eIDJGMBHGMJ.IDCDOBMGOKG, eIDJGMBHGMJ);
			}
			if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC)
			{
				if (dataById2.GNPHAKCILKK != null && dataById2.GNPHAKCILKK.Count >= 2)
				{
					eIDJGMBHGMJ.BDCOAEAJPKO = dataById2.GNPHAKCILKK[0];
					eIDJGMBHGMJ.HJMLCFNEBCC = dataById2.GNPHAKCILKK[1];
				}
			}
			else if (dataById2.FOGOGCONKCM != null && dataById2.FOGOGCONKCM.Count >= 2)
			{
				eIDJGMBHGMJ.BDCOAEAJPKO = dataById2.FOGOGCONKCM[0];
				eIDJGMBHGMJ.HJMLCFNEBCC = dataById2.FOGOGCONKCM[1];
			}
			eIDJGMBHGMJ.CFHNBPKMFLD = dataById2.IJMNGNHBMDB;
		}
	}

	public void GOHEJIADIBP(uint GLMHFKJLMDP, uint FGGOFDJBDKM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CGPHCGCGGCI cGPHCGCGGCI = new CGPHCGCGGCI();
		List<uint> list = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(GLMHFKJLMDP);
		cGPHCGCGGCI.OMPKIALFHKL = list.get_Item(0);
		cGPHCGCGGCI.FCAIELCBINH = FGGOFDJBDKM;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cGPHCGCGGCI, JJKNCOLEFOO);
		Singleton<FHBNACNALEO>.Instance.BJLDIKGPLIC = true;
	}

	public void IHFMKAOBLLA(uint GHBFIPLHELO)
	{
		CAEHHEPCABO CS_0024_003C_003E8__locals5 = new CAEHHEPCABO();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.spotId = GHBFIPLHELO;
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode != LINLGPJHBJL.Normal)
		{
			return;
		}
		KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(CS_0024_003C_003E8__locals5.spotId);
		if (dataById == null || !Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(dataById.PMCABJDFNDH))
		{
			return;
		}
		uint num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
		uint num2 = LAIDNMAOHJJ(CS_0024_003C_003E8__locals5.spotId);
		bool flag = num2 != num;
		BIEKJCNGBCH bIEKJCNGBCH = HHJLMCJMOFD(CS_0024_003C_003E8__locals5.spotId);
		if (bIEKJCNGBCH != null)
		{
			int index = UnityEngine.Random.Range(0, CDPHGNGPOCN.Count);
			CCKONLKPDJB(bIEKJCNGBCH.EOICOPLMKAL.OMPKIALFHKL, CDPHGNGPOCN.get_Item(index));
		}
		if (flag)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.LKJIOCONNNG(num2, () =>
			{
				//IL_0004: Expected F8, but got I4
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((double[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (int)checked((byte)/*Error near IL_0003: Stack underflow*/);
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0008: Unknown opcode: 0xF5*/;
			}, IFNGNIFODLE: false);
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(1f, () =>
		{
			//IL_0004: Expected F8, but got I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((double[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (int)checked((byte)/*Error near IL_0003: Stack underflow*/);
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0008: Unknown opcode: 0xF5*/;
		});
	}

	public void KCOKLDLCFBM(uint LCOENBNFJBE)
	{
		IHGCCNLODPF.Clear();
		GPLECCNCKMN.Clear();
		HLGOHOAPMCK.Clear();
		IPBKBCBBFKC dataById = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(LCOENBNFJBE);
		if (dataById.KHNMMFIMMGG.Count != dataById.LAAMOHIAJHF.Count || dataById.KHNMMFIMMGG.Count != dataById.IHHDGGPIPKE.Count || dataById.KHNMMFIMMGG.Count != dataById.FEKELJGDPOM.Count)
		{
			return;
		}
		foreach (KeyValuePair<uint, EIDJGMBHGMJ> item3 in LDJPCIHIOFH)
		{
			item3.Value.IHGCCNLODPF.Clear();
		}
		int count = dataById.KHNMMFIMMGG.Count;
		for (int i = 0; i < count; i++)
		{
			uint num = dataById.KHNMMFIMMGG[i];
			uint num2 = dataById.LAAMOHIAJHF[i];
			if (num2 == 0)
			{
				uint aAHKFKDDCAB = dataById.FEKELJGDPOM[i];
				num2 = DPPKHHEJOIJ(aAHKFKDDCAB, num);
			}
			if (num2 != 0)
			{
				uint value = dataById.IHHDGGPIPKE[i];
				uint num3 = LAIDNMAOHJJ(num2);
				GPLECCNCKMN.Add(num);
				(uint, uint) tuple = PHJMIMBMIEN(num);
				uint item = tuple.Item1;
				uint item2 = tuple.Item2;
				BIEKJCNGBCH bIEKJCNGBCH = new BIEKJCNGBCH(num2, new LPOKFKHMMPO
				{
					OMPKIALFHKL = num,
					DJJLILLNKDF = item,
					NBJEJPIKNFM = item2,
					FCAIELCBINH = num3,
					EEJOMFGPPLE = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(),
					IECIINGBPCE = new KGLGPOBFABJ
					{
						OLHCEDOOEKK = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(),
						OGOCEOFAONF = 0u
					}
				}, BDLNFNCOEOI: false);
				IHGCCNLODPF.Add(bIEKJCNGBCH);
				HLGOHOAPMCK.Add(num, value);
				if (LDJPCIHIOFH.TryGetValue(num3, out var value2))
				{
					value2.IHGCCNLODPF.set_Item(num2, bIEKJCNGBCH);
				}
			}
		}
		JJNBKAACNCA();
	}

	public void OJHPAEHHCBB(uint FGGOFDJBDKM, List<uint> EGEPAPIPAOE)
	{
		if (LDJPCIHIOFH.TryGetValue(FGGOFDJBDKM, out var value))
		{
			int num = EGEPAPIPAOE.Count;
			foreach (KeyValuePair<uint, BIEKJCNGBCH> item in value.IHGCCNLODPF)
			{
				if (EGEPAPIPAOE.IndexOf(item.Value.EOICOPLMKAL.OMPKIALFHKL) > -1)
				{
					num--;
				}
			}
			value.PCECPGALDJE -= (uint)num;
		}
		else
		{
			LoggerHelper.Info("此房间不进行人形放置");
		}
	}

	public void FGJAGHNHGIF(uint GLMHFKJLMDP, uint JCLIANGLPBP, uint CJJKMPMJOGB)
	{
		for (int i = 0; i < IHGCCNLODPF.Count; i++)
		{
			if (IHGCCNLODPF.get_Item(i) != null && IHGCCNLODPF.get_Item(i).EOICOPLMKAL.OMPKIALFHKL == GLMHFKJLMDP)
			{
				BIEKJCNGBCH bIEKJCNGBCH = IHGCCNLODPF.get_Item(i);
				bIEKJCNGBCH.ODIOMGCMBHK.DJJLILLNKDF = JCLIANGLPBP;
				bIEKJCNGBCH.ODIOMGCMBHK.NBJEJPIKNFM = CJJKMPMJOGB;
				bIEKJCNGBCH.EOICOPLMKAL.KPJMPKBBDDP(JCLIANGLPBP);
				bIEKJCNGBCH.EOICOPLMKAL.GPACFMHGKKJ = CJJKMPMJOGB;
				break;
			}
		}
		foreach (KeyValuePair<uint, EIDJGMBHGMJ> item in LDJPCIHIOFH)
		{
			bool flag = false;
			foreach (KeyValuePair<uint, BIEKJCNGBCH> item2 in item.Value.IHGCCNLODPF)
			{
				if (item2.Value.EOICOPLMKAL.OMPKIALFHKL == GLMHFKJLMDP)
				{
					BIEKJCNGBCH value = item2.Value;
					value.ODIOMGCMBHK.DJJLILLNKDF = JCLIANGLPBP;
					value.ODIOMGCMBHK.NBJEJPIKNFM = CJJKMPMJOGB;
					value.EOICOPLMKAL.KPJMPKBBDDP(JCLIANGLPBP);
					value.EOICOPLMKAL.GPACFMHGKKJ = CJJKMPMJOGB;
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		eOICOPLMKAL?.KPJMPKBBDDP(JCLIANGLPBP);
		if (eOICOPLMKAL != null)
		{
			eOICOPLMKAL.GPACFMHGKKJ = CJJKMPMJOGB;
		}
	}

	public void EPEJCACOACP(uint GHBFIPLHELO, uint CHGGIPKBIKF = 0u, uint MKLADNKPGNO = 0u, Action JJKNCOLEFOO = null)
	{
		FOPMAEDICGB CS_0024_003C_003E8__locals21 = new FOPMAEDICGB();
		CS_0024_003C_003E8__locals21.paramPartId = MKLADNKPGNO;
		CS_0024_003C_003E8__locals21._003C_003E4__this = this;
		CS_0024_003C_003E8__locals21.callback = JJKNCOLEFOO;
		KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(GHBFIPLHELO);
		if (dataById == null)
		{
			return;
		}
		uint key = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById.ELMFPICBGKN).EIOGAFCGGAF;
		LDJPCIHIOFH.TryGetValue(key, out var value);
		if (value == null)
		{
			LoggerHelper.Info("房间不可能存在空值");
			return;
		}
		if (!value.IHGCCNLODPF.TryGetValue(GHBFIPLHELO, out var value2))
		{
			LoggerHelper.Info("点位没有人形");
			return;
		}
		if (CHGGIPKBIKF != 0)
		{
			value2.ODIOMGCMBHK.DJJLILLNKDF = CHGGIPKBIKF;
			value2.EOICOPLMKAL.DECHLBKEAOK = CHGGIPKBIKF;
			value2.KIILDJHNEPC().DECHLBKEAOK = CHGGIPKBIKF;
		}
		if (CS_0024_003C_003E8__locals21.paramPartId != 0)
		{
			value2.ODIOMGCMBHK.NBJEJPIKNFM = CS_0024_003C_003E8__locals21.paramPartId;
			value2.EOICOPLMKAL.GPACFMHGKKJ = CS_0024_003C_003E8__locals21.paramPartId;
			value2.KIILDJHNEPC().GPACFMHGKKJ = CS_0024_003C_003E8__locals21.paramPartId;
		}
		if (Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(value2.EOICOPLMKAL.OMPKIALFHKL) == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals21.model = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.ILFCCCHKGHN(value2.EOICOPLMKAL.OMPKIALFHKL);
		if (CS_0024_003C_003E8__locals21.model != null)
		{
			if (CHGGIPKBIKF != 0)
			{
				if (CS_0024_003C_003E8__locals21.model.LCGJGHODNLB != CHGGIPKBIKF)
				{
					CS_0024_003C_003E8__locals21.model.BGEOHDGJPOC();
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.FJAPGKIPHLB(BMBAMAFMGMP.Lobby, value2.EOICOPLMKAL.OMPKIALFHKL, MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.JCLMCLNMAKE.transform, 0u, default, default, 0u, (GPDCPOHFKPD obj) =>
					{
						if (CS_0024_003C_003E8__locals21.paramPartId != 0)
						{
							CS_0024_003C_003E8__locals21.model.GACCJPBCPPL(CS_0024_003C_003E8__locals21.paramPartId);
						}
						CS_0024_003C_003E8__locals21._003C_003E4__this.JJNBKAACNCA();
						CS_0024_003C_003E8__locals21.callback?.Invoke();
					});
				}
				else
				{
					JJNBKAACNCA();
					CS_0024_003C_003E8__locals21.callback?.Invoke();
				}
			}
			else if (CS_0024_003C_003E8__locals21.paramPartId != 0)
			{
				CS_0024_003C_003E8__locals21.model.GACCJPBCPPL(CS_0024_003C_003E8__locals21.paramPartId);
				CS_0024_003C_003E8__locals21.callback?.Invoke();
			}
		}
		else
		{
			JJNBKAACNCA();
		}
	}

	public void HPBHHHLIENN(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (ELCLECKEIGP.PCLGMFHGCAL() && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
		{
			LPFNKALHGAF = false;
			FGKNCHKAGKP dKMPBDOFJNA = new FGKNCHKAGKP();
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
		}
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OFLIKKCOACM>(AFKDMDMGOAJ.MsgScLobbyGetGunSetting, LLKIPEAPIAF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IGECFELLKDA>(AFKDMDMGOAJ.MsgScLobbySetGun, DANMABKPNDM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PMGFOOCGFFF>(AFKDMDMGOAJ.MsgScLobbySetGunFavourite, HDIHFHHGIOP);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, KFFLIKNLFBL);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.PartyNodeUpdate, FACDDABNPNG);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.PartySectionFinish, FACDDABNPNG);
		Singleton<MessageSystemEx>.Instance.AddListener(41504u, KENDMIKPAJD);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.LobbyWeekChange, KDOFCBAANID);
	}

	public void ELIKIHDINFE(int JFDBEBMJNEE, uint GLMHFKJLMDP)
	{
		while (GPLECCNCKMN.Count <= JFDBEBMJNEE)
		{
			GPLECCNCKMN.Add(0u);
		}
		while (IHGCCNLODPF.Count <= JFDBEBMJNEE)
		{
			IHGCCNLODPF.Add(null);
		}
		GPLECCNCKMN.set_Item(JFDBEBMJNEE, GLMHFKJLMDP);
		if (GLMHFKJLMDP == 0)
		{
			IHGCCNLODPF.set_Item(JFDBEBMJNEE, (BIEKJCNGBCH)null);
			return;
		}
		BIOIGFDEHNI.TryGetValue(GLMHFKJLMDP, out var value);
		GLMHFKJLMDP = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(GLMHFKJLMDP);
		GPLECCNCKMN.set_Item(JFDBEBMJNEE, GLMHFKJLMDP);
		var (iMBDBDFDNLH, iMBDBDFDNLH2) = PHJMIMBMIEN(GLMHFKJLMDP);
		if (value == 0)
		{
			BIOIGFDEHNI.TryGetValue(GLMHFKJLMDP, out value);
		}
		BIEKJCNGBCH bIEKJCNGBCH = new BIEKJCNGBCH(0u, new LPOKFKHMMPO
		{
			OMPKIALFHKL = GLMHFKJLMDP,
			DJJLILLNKDF = iMBDBDFDNLH,
			NBJEJPIKNFM = iMBDBDFDNLH2,
			FCAIELCBINH = value,
			EEJOMFGPPLE = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(),
			IECIINGBPCE = new KGLGPOBFABJ
			{
				OLHCEDOOEKK = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(),
				OGOCEOFAONF = 0u
			}
		});
		bIEKJCNGBCH.FCAIELCBINH = value;
		IHGCCNLODPF.set_Item(JFDBEBMJNEE, bIEKJCNGBCH);
	}

	public void KJLEHLDIGDH()
	{
		HIEEPMPIBJD();
		ACEMHFHGAIC();
		HLGOHOAPMCK.Clear();
	}

	private uint CJANKHHIGMA(List<uint> NPIMGOKNLGK, List<uint> HFKNDJPNMDM)
	{
		List<uint> list = new List<uint>();
		List<uint> list2 = new List<uint>();
		for (int i = 0; i < HFKNDJPNMDM.Count; i++)
		{
			BDOLOALOGLN CS_0024_003C_003E8__locals3 = new BDOLOALOGLN();
			CS_0024_003C_003E8__locals3.spotData = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(HFKNDJPNMDM.get_Item(i));
			if (CS_0024_003C_003E8__locals3.spotData.FEPEGPBNILB.Count <= 0)
			{
				list.Add(HFKNDJPNMDM.get_Item(i));
			}
			else if (NPIMGOKNLGK.Any((uint data) => CS_0024_003C_003E8__locals3.spotData.FEPEGPBNILB.Contains(data)))
			{
				list2.Add(HFKNDJPNMDM.get_Item(i));
			}
		}
		if (list2.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, list2.Count);
			return list2.get_Item(index);
		}
		if (list.Count > 0)
		{
			int index2 = UnityEngine.Random.Range(0, list.Count);
			return list.get_Item(index2);
		}
		return 0u;
	}

	public void EDELAIGKCBE(Dictionary<int, uint> EBCHDDMHHCG)
	{
		if (EBCHDDMHHCG.Count > 0)
		{
			BJLDIKGPLIC = true;
		}
		foreach (KeyValuePair<int, uint> item in EBCHDDMHHCG)
		{
			int key = item.Key;
			uint value = item.Value;
			ELIKIHDINFE(key, value);
		}
		for (int num = GPLECCNCKMN.Count - 1; num >= HMLAALELLIB; num--)
		{
			if (GPLECCNCKMN.get_Item(num) == 0)
			{
				GPLECCNCKMN.RemoveAt(num);
				IHGCCNLODPF.RemoveAt(num);
			}
		}
	}

	private void LLKIPEAPIAF(OFLIKKCOACM IALCNEAMIKK)
	{
		IHGCCNLODPF.Clear();
		GPLECCNCKMN.Clear();
		for (int i = 0; i < IALCNEAMIKK.NNLNCDFHMCM.Count; i++)
		{
			if (IALCNEAMIKK.NNLNCDFHMCM[i] == null || IALCNEAMIKK.NNLNCDFHMCM[i].OMPKIALFHKL == 0)
			{
				if (i < HMLAALELLIB)
				{
					GPLECCNCKMN.Add(0u);
					IHGCCNLODPF.Add(null);
				}
			}
			else
			{
				uint num = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(IALCNEAMIKK.NNLNCDFHMCM[i].OMPKIALFHKL);
				GPLECCNCKMN.Add(num);
				BIEKJCNGBCH bIEKJCNGBCH = new BIEKJCNGBCH(0u, IALCNEAMIKK.NNLNCDFHMCM[i]);
				bIEKJCNGBCH.FCAIELCBINH = IALCNEAMIKK.NNLNCDFHMCM[i].FCAIELCBINH;
				IHGCCNLODPF.Add(bIEKJCNGBCH);
				BIOIGFDEHNI.set_Item(num, IALCNEAMIKK.NNLNCDFHMCM[i].FCAIELCBINH);
				FGJAGHNHGIF(num, IALCNEAMIKK.NNLNCDFHMCM[i].DJJLILLNKDF, IALCNEAMIKK.NNLNCDFHMCM[i].NBJEJPIKNFM);
			}
		}
		BGJJFCOHLPG();
		Singleton<IPBMGBAOIHH>.Instance.DKKJKOKDCAF(IALCNEAMIKK);
		bool mBGPCCAPKKF = MBGPCCAPKKF;
		MBGPCCAPKKF = false;
		if (!mBGPCCAPKKF && LobbyHelper.CPNLJKGNMAK())
		{
			IJMPKCOGDNG();
		}
	}

	public void JJNBKAACNCA()
	{
		List<uint> list = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.MIPIGJNHMBK();
		for (int i = 0; i < list.Count; i++)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OINIOEJHLNJ(list.get_Item(i));
		}
	}

	private void CPJACGBPABM()
	{
		CDPHGNGPOCN.Clear();
		NPNHDMLEGOH.Clear();
		JPOOIHKJFLB.Clear();
		foreach (KeyValuePair<uint, EIDJGMBHGMJ> item in LDJPCIHIOFH)
		{
			item.Value.COFFOAKCGEJ.Clear();
		}
		List<uint> list = new List<uint>();
		List<uint> list2 = new List<uint>();
		LKPKEOCIFAI.AKFPNKIJMND.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.AKFPNKIJMND.Count; i++)
		{
			if (!Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(LKPKEOCIFAI.AKFPNKIJMND[i].PKIOIDKPECP) || !Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(LKPKEOCIFAI.AKFPNKIJMND[i].ONFNKGIOIAH))
			{
				continue;
			}
			list.Add(LKPKEOCIFAI.AKFPNKIJMND[i].ONFNKGIOIAH);
			FOGKDJMNAMG fOGKDJMNAMG = Singleton<ELCLECKEIGP>.Instance.AOIFEFKKPFO(LKPKEOCIFAI.AKFPNKIJMND[i].PKIOIDKPECP);
			if (fOGKDJMNAMG == null || !fOGKDJMNAMG.GPENOCLDAFF.TryGetValue(LKPKEOCIFAI.AKFPNKIJMND[i].ONFNKGIOIAH, out var value))
			{
				continue;
			}
			CONDFODNIPL dataById = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(value);
			if (dataById != null && dataById.HCBJALJEOII != 0)
			{
				NPNHDMLEGOH.Add(value);
				DJGINOBGDMO dataById2 = LKPKEOCIFAI.INDBBDHFKEL.GetDataById(dataById.HCBJALJEOII);
				if (dataById2.PAPJDGEPNMB == 2 && dataById2.OGLLMOIOHBO.Count > 0)
				{
					list2.AddRange(dataById2.OGLLMOIOHBO.ToList());
				}
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			LEHLFIHMDPK dataById3 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(list.get_Item(j));
			if (dataById3.ELMFPICBGKN == 0)
			{
				continue;
			}
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.FLPCOBADCDF.GetDataById(dataById3.ELMFPICBGKN, ignoreEmpty: true)?.IEFEGJGGKMH;
			if (repeatedField == null)
			{
				continue;
			}
			for (int k = 0; k < repeatedField.Count; k++)
			{
				if (list2.IndexOf(repeatedField[k]) > -1)
				{
					continue;
				}
				KIFAHDCJPML dataById4 = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(repeatedField[k]);
				if (MAEBKKCFMCI.IndexOf(dataById4.IEFEGJGGKMH) >= 0 || dataById4.ILHDBJCPNND == 0 || BNBIEELLEML.BAPPFLKMIFO(dataById4).IndexOf(901u) >= 0 || !LobbyHelper.AJNNEDLFFAO(dataById3.EIOGAFCGGAF))
				{
					continue;
				}
				NGGBAOMODNK dataById5 = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(dataById3.EIOGAFCGGAF);
				if (!LDJPCIHIOFH.TryGetValue(dataById5.EJOEJOKBFHH, out var value2))
				{
					LoggerHelper.Info("不应该没有数据，请检查初始化");
					continue;
				}
				CDPHGNGPOCN.Add(dataById4.IEFEGJGGKMH);
				value2.PLPGPKCOGJD.TryGetValue(dataById4.ILHDBJCPNND, out var value3);
				if (value3 != 0)
				{
					if (!value2.COFFOAKCGEJ.TryGetValue(dataById4.ILHDBJCPNND, out var value4))
					{
						value4 = new List<uint>();
						value2.COFFOAKCGEJ.Add(dataById4.ILHDBJCPNND, value4);
					}
					value4.Add(dataById4.IEFEGJGGKMH);
				}
			}
		}
	}

	private float PNKHDCEHHIH(EIDJGMBHGMJ FDDMBOMMIPI)
	{
		if (FDDMBOMMIPI.PCECPGALDJE < FDDMBOMMIPI.BDCOAEAJPKO)
		{
			return 3f;
		}
		return 0.5f;
	}

	public Dictionary<uint, uint> PMLOGKEHDIH()
	{
		return JPOOIHKJFLB;
	}

	public void KCPANHHMAFK(List<uint> EGEPAPIPAOE)
	{
		for (int i = 0; i < EGEPAPIPAOE.Count; i++)
		{
			uint num = EGEPAPIPAOE.get_Item(i);
			for (int num2 = IHGCCNLODPF.Count - 1; num2 >= 0; num2--)
			{
				if (IHGCCNLODPF.get_Item(num2) != null && IHGCCNLODPF.get_Item(num2).ODIOMGCMBHK.OMPKIALFHKL == num)
				{
					IHGCCNLODPF.RemoveAt(num2);
					GPLECCNCKMN.Remove(num);
					break;
				}
			}
		}
	}

	public void BGJJFCOHLPG()
	{
		List<EOICOPLMKAL> list = Singleton<JPNCPBHPNLA>.Instance.AIHNOHMJAKL;
		for (int i = 0; i < list.Count; i++)
		{
			if (GPLECCNCKMN.IndexOf(list.get_Item(i).OMPKIALFHKL) < 0)
			{
				if (list.get_Item(i).BHPPBAAOGMK != 0)
				{
					uint iMBDBDFDNLH = Singleton<KDNAIFILDIH>.Instance.PLJBOAFEJDA(list.get_Item(i).BHPPBAAOGMK, 1u);
					list.get_Item(i).DECHLBKEAOK = list.get_Item(i).BHPPBAAOGMK;
					list.get_Item(i).GPACFMHGKKJ = iMBDBDFDNLH;
				}
				else
				{
					list.get_Item(i).DECHLBKEAOK = list.get_Item(i).BOHJCMEPBHO;
					list.get_Item(i).GPACFMHGKKJ = list.get_Item(i).DHANAGEHHOM.HJAMBANEMFE;
				}
			}
		}
	}

	public bool AJBEILIIDEP(uint LDLNCCCBEEE)
	{
		IHHBMCADHEK iHHBMCADHEK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.AEAEJFGCDFP;
		if (iHHBMCADHEK != null)
		{
			uint num = iHHBMCADHEK.IJGFCLHOGPL();
			if (num != 0)
			{
				KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(num);
				if (dataById.DIGGGGNCLMD == 0)
				{
					return num == LDLNCCCBEEE;
				}
				RepeatedField<uint> repeatedField = LKPKEOCIFAI.PPHCPCENCHE.GetDataById(dataById.DIGGGGNCLMD).IEFEGJGGKMH;
				if (repeatedField != null && repeatedField.IndexOf(LDLNCCCBEEE) > -1)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IFFKEBILDAM(uint FGGOFDJBDKM)
	{
		if (LDJPCIHIOFH.TryGetValue(FGGOFDJBDKM, out var value) && value.PCECPGALDJE < value.HJMLCFNEBCC)
		{
			return false;
		}
		return true;
	}

	private void KENDMIKPAJD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK == null || IHIJNGMLPPK.NGKDJOAJPGD == null)
		{
			return;
		}
		LNLBGHFDECJ lNLBGHFDECJ = (LNLBGHFDECJ)IHIJNGMLPPK.NGKDJOAJPGD;
		if (lNLBGHFDECJ.OMPKIALFHKL != 0)
		{
			uint oMPKIALFHKL = lNLBGHFDECJ.OMPKIALFHKL;
			if (Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(oMPKIALFHKL) != null)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.ILFCCCHKGHN(oMPKIALFHKL)?.GACCJPBCPPL(lNLBGHFDECJ.BLKCHHCFJLD);
			}
		}
	}

	public void MPCNKJNKGOL()
	{
		ACEMHFHGAIC();
		JAJAEAAHCMB();
	}

	public bool AMNMHLNIDCI(uint GLMELCHINHI)
	{
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(GLMELCHINHI);
		if (dataById == null)
		{
			return false;
		}
		for (int i = 0; i < IHGCCNLODPF.Count; i++)
		{
			if (IHGCCNLODPF.get_Item(i) != null && IHGCCNLODPF.get_Item(i).EOICOPLMKAL.OMPKIALFHKL == dataById.AHIMLLJCLLP)
			{
				return IHGCCNLODPF.get_Item(i).ODIOMGCMBHK.DJJLILLNKDF == GLMELCHINHI;
			}
		}
		return false;
	}

	public BIEKJCNGBCH CENGANPBDPE(uint GLMHFKJLMDP)
	{
		for (int i = 0; i < IHGCCNLODPF.Count; i++)
		{
			if (IHGCCNLODPF.get_Item(i) != null && IHGCCNLODPF.get_Item(i).EOICOPLMKAL.OMPKIALFHKL == GLMHFKJLMDP)
			{
				return IHGCCNLODPF.get_Item(i);
			}
		}
		foreach (KeyValuePair<uint, EIDJGMBHGMJ> item in LDJPCIHIOFH)
		{
			foreach (KeyValuePair<uint, BIEKJCNGBCH> item2 in item.Value.IHGCCNLODPF)
			{
				if (item2.Value.EOICOPLMKAL.OMPKIALFHKL == GLMHFKJLMDP)
				{
					return item2.Value;
				}
			}
		}
		return null;
	}

	public uint IGPNKLIFDKE()
	{
		return MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.AEAEJFGCDFP?.IJGFCLHOGPL() ?? 0;
	}

	public void DHANMJGGAFN()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OFLIKKCOACM>(AFKDMDMGOAJ.MsgScLobbyGetGunSetting, LLKIPEAPIAF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IGECFELLKDA>(AFKDMDMGOAJ.MsgScLobbySetGun, DANMABKPNDM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PMGFOOCGFFF>(AFKDMDMGOAJ.MsgScLobbySetGunFavourite, HDIHFHHGIOP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, KFFLIKNLFBL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.PartyNodeUpdate, FACDDABNPNG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.PartySectionFinish, FACDDABNPNG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41504u, KENDMIKPAJD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.LobbyWeekChange, KDOFCBAANID);
	}

	public List<uint> JINMKMDDMJD(uint FGGOFDJBDKM)
	{
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, uint> item in JPOOIHKJFLB)
		{
			if (LAIDNMAOHJJ(item.Key) == FGGOFDJBDKM)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public int DMPMPPCNJPA()
	{
		for (int i = HMLAALELLIB; i < GPLECCNCKMN.Count; i++)
		{
			if (GPLECCNCKMN.get_Item(i) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	private List<uint> JDMNHMFMPHK(Dictionary<uint, uint> EIIPCONCDKP)
	{
		return (from kv in EIIPCONCDKP
			select new
			{
				Key = kv.Key,
				RandomWeight = ((kv.Value == 0) ? 0f : Mathf.Pow(1f - UnityEngine.Random.Range(0f, 1f), 1f / (float)kv.Value))
			} into item
			orderby item.RandomWeight descending
			select item.Key).ToList();
	}

	public bool OMPOBIFGODI(uint GLMHFKJLMDP, uint FGGOFDJBDKM)
	{
		if (GLMHFKJLMDP == 0 || FGGOFDJBDKM == 0)
		{
			return false;
		}
		if (LDJPCIHIOFH.TryGetValue(FGGOFDJBDKM, out var value))
		{
			foreach (KeyValuePair<uint, BIEKJCNGBCH> item in value.IHGCCNLODPF)
			{
				if (item.Value.EOICOPLMKAL.OMPKIALFHKL == GLMHFKJLMDP)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void NAAAOHPMNLC(uint FGGOFDJBDKM, List<uint> EGEPAPIPAOE)
	{
		if (LDJPCIHIOFH.TryGetValue(FGGOFDJBDKM, out var value))
		{
			int num = EGEPAPIPAOE.Count;
			foreach (KeyValuePair<uint, BIEKJCNGBCH> item in value.IHGCCNLODPF)
			{
				if (EGEPAPIPAOE.IndexOf(item.Value.EOICOPLMKAL.OMPKIALFHKL) > -1)
				{
					num--;
				}
			}
			value.PCECPGALDJE += (uint)num;
		}
		else
		{
			LoggerHelper.Info("此房间不进行人形放置");
		}
	}

	public List<uint> MOCENJGKIPI()
	{
		return NBLNDGBNILN;
	}

	private uint DPPKHHEJOIJ(uint AAHKFKDDCAB, uint GLMHFKJLMDP)
	{
		DPDLFJPGOEA dataById = LKPKEOCIFAI.OOMDBPOMENE.GetDataById(AAHKFKDDCAB);
		if (dataById == null)
		{
			Debug.LogError("检查复合动作配置错误，comId = " + AAHKFKDDCAB);
			return 0u;
		}
		List<uint> list = new List<uint>();
		string[] array = dataById.KOPEKKOAHAD.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			if (uint.TryParse(array[i], out var result))
			{
				list.Add(result);
			}
		}
		List<List<uint>> list2 = new List<List<uint>>();
		string[] array2 = dataById.AEFGIBDDDPM.Split(';');
		for (int j = 0; j < array2.Length; j++)
		{
			list2.Add(new List<uint>());
			array = array2[j].Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				if (uint.TryParse(array[i], out var result2))
				{
					list2.get_Item(j).Add(result2);
				}
			}
		}
		uint num = 0u;
		if (dataById.GGJLKLIECAM > 1)
		{
			int num2 = list.IndexOf(GLMHFKJLMDP);
			if (num2 >= 0 && list2.Count > 0 && list2.Count > num2 && list2.get_Item(num2).Count > 0)
			{
				num = list2.get_Item(num2).get_Item(0);
			}
		}
		else if (list2.Count > 0 && list2.get_Item(0).Count > 0)
		{
			num = list2.get_Item(0).get_Item(0);
		}
		if (num != 0)
		{
			HNPPBHHFKFE dataById2 = LKPKEOCIFAI.IMNIMPJPOCE.GetDataById(num);
			if (dataById2 != null)
			{
				return dataById2.ENJFAHGNLKK;
			}
		}
		return 0u;
	}

	private void MNDEEAKHDHB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
		{
			return;
		}
		uint num = Convert.ToUInt32(DKMPBDOFJNA.NGKDJOAJPGD);
		FOGKDJMNAMG fOGKDJMNAMG = Singleton<ELCLECKEIGP>.Instance.AOIFEFKKPFO(num);
		if (fOGKDJMNAMG == null)
		{
			return;
		}
		LDJPCIHIOFH.TryGetValue(num, out var value);
		List<BIEKJCNGBCH> list = new List<BIEKJCNGBCH>();
		List<uint> list2 = JINMKMDDMJD(num);
		for (int i = 0; i < list2.Count; i++)
		{
			DJGINOBGDMO dataById = LKPKEOCIFAI.INDBBDHFKEL.GetDataById(list2.get_Item(i));
			if (fOGKDJMNAMG.GPENOCLDAFF.Values.Contains(dataById.HNIDJCFPKDO))
			{
				continue;
			}
			MAEBKKCFMCI.Remove(list2.get_Item(i));
			CDPHGNGPOCN.Remove(list2.get_Item(i));
			JPOOIHKJFLB.Remove(list2.get_Item(i));
			NPNHDMLEGOH.Remove(list2.get_Item(i));
			if (value == null)
			{
				continue;
			}
			foreach (KeyValuePair<uint, List<uint>> item in value.COFFOAKCGEJ)
			{
				item.Value.Remove(list2.get_Item(i));
			}
			if (value.IHGCCNLODPF.TryGetValue(list2.get_Item(i), out var value2))
			{
				list.Add(value2);
				value.IHGCCNLODPF.Remove(list2.get_Item(i));
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			uint num2 = NIOBOGKOMDI(num, list.get_Item(j).ODIOMGCMBHK.OMPKIALFHKL);
			if (num2 != 0)
			{
				MDNKNEKOAHE(num, num2, list.get_Item(j));
			}
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ABJLEMKNPKB.NOJLCLCPLDA();
		JJNBKAACNCA();
	}

	public uint LAIDNMAOHJJ(uint GHBFIPLHELO)
	{
		KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(GHBFIPLHELO);
		if (dataById == null)
		{
			return 0u;
		}
		return LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById.ELMFPICBGKN)?.EIOGAFCGGAF ?? 0;
	}

	public void ALCBAMAJLJA(uint GLMHFKJLMDP)
	{
		CDJDNDMAGFK CS_0024_003C_003E8__locals7 = new CDJDNDMAGFK();
		CS_0024_003C_003E8__locals7.gunId = GLMHFKJLMDP;
		if (GPLECCNCKMN.IndexOf(CS_0024_003C_003E8__locals7.gunId) > -1)
		{
			LoggerHelper.Info("已经在房间了");
			return;
		}
		if (LGIPFIPGBIL.Count >= 2)
		{
			uint key = LGIPFIPGBIL.get_Item(0);
			if (LDJPCIHIOFH.TryGetValue(key, out var value))
			{
				uint num = LGIPFIPGBIL.get_Item(1);
				if (value.IHGCCNLODPF.TryGetValue(num, out var value2) && GPLECCNCKMN.IndexOf(value2.ODIOMGCMBHK.OMPKIALFHKL) < 0)
				{
					value.IHGCCNLODPF.Remove(num);
					value.PCECPGALDJE--;
					CDPHGNGPOCN.Add(num);
					MAEBKKCFMCI.Remove(num);
					KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(num);
					if (!value.COFFOAKCGEJ.TryGetValue(dataById.ILHDBJCPNND, out var value3))
					{
						value3 = new List<uint>();
					}
					value3.Add(num);
				}
			}
			LGIPFIPGBIL.Clear();
		}
		List<uint> list = new List<uint>();
		uint num2 = 0u;
		foreach (KeyValuePair<uint, EIDJGMBHGMJ> item in LDJPCIHIOFH)
		{
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.KPJBCGCJAKD(item.Key).Any((BaseLobbyEvent e) => e.EventGuns.IndexOf(CS_0024_003C_003E8__locals7.gunId) > -1))
			{
				num2 = item.Key;
				break;
			}
			if (item.Value.PCECPGALDJE >= item.Value.HJMLCFNEBCC || item.Value.COFFOAKCGEJ.Count <= 0)
			{
				continue;
			}
			foreach (KeyValuePair<uint, List<uint>> item2 in item.Value.COFFOAKCGEJ)
			{
				if (item2.Value.Count > 0)
				{
					list.Add(item.Key);
					break;
				}
			}
		}
		if (num2 == 0)
		{
			if (list.Count <= 0)
			{
				list = LDJPCIHIOFH.Keys.ToList();
			}
			num2 = ICDKKPONPCI(list);
		}
		uint num3 = NIOBOGKOMDI(num2, CS_0024_003C_003E8__locals7.gunId);
		if (num3 != 0)
		{
			var (iMBDBDFDNLH, iMBDBDFDNLH2) = PHJMIMBMIEN(CS_0024_003C_003E8__locals7.gunId);
			BIOIGFDEHNI.TryGetValue(CS_0024_003C_003E8__locals7.gunId, out var value4);
			BIEKJCNGBCH nILPEBIFCJF = new BIEKJCNGBCH(num3, new LPOKFKHMMPO
			{
				OMPKIALFHKL = CS_0024_003C_003E8__locals7.gunId,
				DJJLILLNKDF = iMBDBDFDNLH,
				NBJEJPIKNFM = iMBDBDFDNLH2,
				FCAIELCBINH = value4,
				EEJOMFGPPLE = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(),
				IECIINGBPCE = new KGLGPOBFABJ
				{
					OLHCEDOOEKK = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(),
					OGOCEOFAONF = 0u
				}
			});
			MDNKNEKOAHE(num2, num3, nILPEBIFCJF);
			LGIPFIPGBIL.Add(num2);
			LGIPFIPGBIL.Add(num3);
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH == num2)
		{
			HFEGHOGLAGF(num2);
		}
	}

	public List<uint> HOJIPAADOHG(uint FGGOFDJBDKM)
	{
		List<uint> list = new List<uint>();
		for (int i = 0; i < IHGCCNLODPF.Count; i++)
		{
			if (IHGCCNLODPF.get_Item(i) != null && IHGCCNLODPF.get_Item(i).FCAIELCBINH == FGGOFDJBDKM)
			{
				list.Add(IHGCCNLODPF.get_Item(i).EOICOPLMKAL.OMPKIALFHKL);
			}
		}
		return list;
	}

	public void AMPAKKPPEIK(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HHHPHCBGMNI hHHPHCBGMNI = new HHHPHCBGMNI();
		for (int i = 0; i < IHGCCNLODPF.Count; i++)
		{
			HHHPHCBGMNI.LPBPJFACCNF.FLGNAPMMNLG fLGNAPMMNLG = new HHHPHCBGMNI.LPBPJFACCNF.FLGNAPMMNLG();
			if (IHGCCNLODPF.get_Item(i) == null)
			{
				hHHPHCBGMNI.PFHOELLBLBF.Add(fLGNAPMMNLG);
				continue;
			}
			List<uint> list = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(IHGCCNLODPF.get_Item(i).ODIOMGCMBHK.OMPKIALFHKL);
			fLGNAPMMNLG.OMPKIALFHKL = list.get_Item(0);
			fLGNAPMMNLG.DJJLILLNKDF = IHGCCNLODPF.get_Item(i).ODIOMGCMBHK.DJJLILLNKDF;
			fLGNAPMMNLG.NBJEJPIKNFM = IHGCCNLODPF.get_Item(i).ODIOMGCMBHK.NBJEJPIKNFM;
			fLGNAPMMNLG.FCAIELCBINH = IHGCCNLODPF.get_Item(i).FCAIELCBINH;
			hHHPHCBGMNI.PFHOELLBLBF.Add(fLGNAPMMNLG);
		}
		Singleton<IPBMGBAOIHH>.Instance.GDKEJLADJAH();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hHHPHCBGMNI, JJKNCOLEFOO);
	}

	private void DANMABKPNDM(IGECFELLKDA IALCNEAMIKK)
	{
		Singleton<IPBMGBAOIHH>.Instance.DANMABKPNDM(IALCNEAMIKK);
		if (Singleton<IPBMGBAOIHH>.Instance.PAADKILBFMN != null)
		{
			for (int num = Singleton<IPBMGBAOIHH>.Instance.PAADKILBFMN.Count - 1; num >= 0; num--)
			{
				IPBMGBAOIHH.GKEKIPEOKAJ gKEKIPEOKAJ = Singleton<IPBMGBAOIHH>.Instance.PAADKILBFMN.get_Item(num);
				if (gKEKIPEOKAJ.ONAHILOCLMM <= 0 || gKEKIPEOKAJ.ONAHILOCLMM - gKEKIPEOKAJ.DALKKPFGNAM <= 0 || (gKEKIPEOKAJ.BGEPPJKBMOK && gKEKIPEOKAJ.NBGJBKAKGMN.Count <= 0))
				{
					Singleton<IPBMGBAOIHH>.Instance.PAADKILBFMN.RemoveAt(num);
				}
			}
			for (int i = 0; i < Singleton<IPBMGBAOIHH>.Instance.PAADKILBFMN.Count; i++)
			{
				PDOCNHDPILG.IJGJDAACPMH(Singleton<IPBMGBAOIHH>.Instance.PAADKILBFMN.get_Item(i));
			}
			Singleton<IPBMGBAOIHH>.Instance.PAADKILBFMN.Clear();
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnSetGun, null, null);
		MBGPCCAPKKF = true;
		HPBHHHLIENN();
	}

	public List<int> CNHEDCHOJKO()
	{
		List<int> list = new List<int>();
		for (int i = 0; i < GPLECCNCKMN.Count; i++)
		{
			if (i < HMLAALELLIB && GPLECCNCKMN.get_Item(i) == 0)
			{
				list.Add(i);
			}
		}
		return list;
	}

	public SortedDictionary<uint, BIEKJCNGBCH> IKIPJCFHEJH(uint FGGOFDJBDKM)
	{
		if (LDJPCIHIOFH == null || LDJPCIHIOFH.Count == 0)
		{
			return null;
		}
		if (!LDJPCIHIOFH.TryGetValue(FGGOFDJBDKM, out var value))
		{
			return null;
		}
		return value.IHGCCNLODPF;
	}

	public BIEKJCNGBCH HHJLMCJMOFD(uint GHBFIPLHELO)
	{
		uint key = LAIDNMAOHJJ(GHBFIPLHELO);
		if (LDJPCIHIOFH.TryGetValue(key, out var value) && value.IHGCCNLODPF.TryGetValue(GHBFIPLHELO, out var value2))
		{
			return value2;
		}
		return null;
	}

	public int FCBMJMOOALK()
	{
		for (int i = 0; i < GPLECCNCKMN.Count; i++)
		{
			if (i < HMLAALELLIB && GPLECCNCKMN.get_Item(i) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	public List<uint> MPEMAFCMOKO(ECELNMCINFH HOIDOONBHGG)
	{
		Singleton<FHBNACNALEO>.Instance.BJLDIKGPLIC = true;
		List<uint> list = new List<uint>();
		List<EOICOPLMKAL> list2 = (from item in Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK()
			orderby Singleton<CBKFICBBIIB>.Instance.LHKFHFBCIJK(item.OMPKIALFHKL).hasMax ? int.MaxValue : 0, Singleton<CBKFICBBIIB>.Instance.JMHBABDFIPA(item) descending, item.OCKHIGMCDLE descending
			select item).ThenByDescending((Func<EOICOPLMKAL, int>)((EOICOPLMKAL item) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFF*/;
		})).ThenBy((EOICOPLMKAL item) => item.OMPKIALFHKL).ToList();
		for (int num = 0; num < HMLAALELLIB; num++)
		{
			if (num >= list2.Count)
			{
				return list;
			}
			list.Add(list2.get_Item(num).OMPKIALFHKL);
		}
		if (list.Count >= list2.Count)
		{
			return list;
		}
		list2 = HOIDOONBHGG switch
		{
			ECELNMCINFH.Rank => Singleton<JPNCPBHPNLA>.Instance.HBCGIMJIOMM(list2), 
			ECELNMCINFH.Favorability => Singleton<JPNCPBHPNLA>.Instance.PLEBCGINGGM(list2), 
			_ => Singleton<JPNCPBHPNLA>.Instance.HBCGIMJIOMM(list2), 
		};
		int num2 = (int)Singleton<FHBNACNALEO>.Instance.OBHENBLCGHL();
		for (int num3 = 0; num3 < list2.Count; num3++)
		{
			if (list.IndexOf(list2.get_Item(num3).OMPKIALFHKL) < 0)
			{
				list.Add(list2.get_Item(num3).OMPKIALFHKL);
			}
			if (list.Count >= num2)
			{
				return list;
			}
		}
		return list;
	}

	private void NPLFHEILBBK(List<BIEKJCNGBCH> HIBBCMNMJHB, List<BIEKJCNGBCH> MHCJAHFHGHC, bool IOIKIDAHHHL)
	{
		List<uint> list = new List<uint>();
		PFIMDGDGKDI CS_0024_003C_003E8__locals12 = new PFIMDGDGKDI();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.i = 0;
		for (; CS_0024_003C_003E8__locals12.i < HIBBCMNMJHB.Count; CS_0024_003C_003E8__locals12.i++)
		{
			if (HIBBCMNMJHB.get_Item(CS_0024_003C_003E8__locals12.i) == null)
			{
				continue;
			}
			uint num = HIBBCMNMJHB.get_Item(CS_0024_003C_003E8__locals12.i).EOICOPLMKAL.OMPKIALFHKL;
			uint num2 = 0u;
			uint num3 = 0u;
			if (num2 == 0)
			{
				list.Clear();
				foreach (KeyValuePair<uint, EIDJGMBHGMJ> item in LDJPCIHIOFH)
				{
					List<BaseLobbyEvent> source = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.KPJBCGCJAKD(item.Key);
					if (IOIKIDAHHHL && source.Any((BaseLobbyEvent e) => e.EventGuns.IndexOf(CS_0024_003C_003E8__locals12._003C_003E4__this.GPLECCNCKMN.get_Item(CS_0024_003C_003E8__locals12.i)) > -1))
					{
						num3 = item.Key;
					}
					if (item.Value.PCECPGALDJE >= item.Value.HJMLCFNEBCC || item.Value.COFFOAKCGEJ.Count <= 0)
					{
						continue;
					}
					foreach (KeyValuePair<uint, List<uint>> item2 in item.Value.COFFOAKCGEJ)
					{
						if (item2.Value.Count > 0)
						{
							list.Add(item.Key);
							break;
						}
					}
				}
				if (list.Count <= 0)
				{
					LoggerHelper.Info("房间全满员了");
					continue;
				}
				if (num3 != 0 && list.IndexOf(num3) < 0)
				{
					num3 = 0u;
				}
				if ((num3 == 0) & IOIKIDAHHHL)
				{
					num3 = HIBBCMNMJHB.get_Item(CS_0024_003C_003E8__locals12.i).FCAIELCBINH;
					if (list.IndexOf(num3) < 0)
					{
						num3 = 0u;
					}
				}
				if (num3 == 0)
				{
					num3 = ICDKKPONPCI(list);
				}
				if (num3 == 0)
				{
					LoggerHelper.Info("找不到合适的房间了");
					continue;
				}
				for (int num4 = 0; num4 < NPNHDMLEGOH.Count; num4++)
				{
					DJGINOBGDMO dataById = LKPKEOCIFAI.INDBBDHFKEL.GetDataById(NPNHDMLEGOH.get_Item(num4));
					if (dataById != null && Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(dataById.KOPEKKOAHAD) == num && (double)UnityEngine.Random.Range(0, 100) < dataById.AIJFCOCOIDE && LAIDNMAOHJJ(NPNHDMLEGOH.get_Item(num4)) == num3)
					{
						num2 = NPNHDMLEGOH.get_Item(num4);
						JPOOIHKJFLB.set_Item(NPNHDMLEGOH.get_Item(num4), num);
						break;
					}
				}
				if (num2 == 0)
				{
					num2 = NIOBOGKOMDI(num3, num);
				}
				if (num2 == 0)
				{
					LoggerHelper.Info($"此房间内找不到合适的点，进入随机看看逻辑, {HIBBCMNMJHB.get_Item(CS_0024_003C_003E8__locals12.i).EOICOPLMKAL.OMPKIALFHKL}");
					MHCJAHFHGHC.Add(HIBBCMNMJHB.get_Item(CS_0024_003C_003E8__locals12.i));
				}
			}
			else
			{
				KIFAHDCJPML dataById2 = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(num2);
				num3 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById2.ELMFPICBGKN).EIOGAFCGGAF;
			}
			if (num2 != 0)
			{
				MDNKNEKOAHE(num3, num2, HIBBCMNMJHB.get_Item(CS_0024_003C_003E8__locals12.i));
			}
		}
	}

	public void HIEEPMPIBJD()
	{
		BIOIGFDEHNI.Clear();
		BNHOGEEENPM.Clear();
		IHGCCNLODPF.Clear();
		GPLECCNCKMN.Clear();
		LDJPCIHIOFH.Clear();
		MAEBKKCFMCI.Clear();
		CDPHGNGPOCN.Clear();
		NBLNDGBNILN.Clear();
		EFKOMOHKCKG?.OFCHJEBIIKP();
		EFKOMOHKCKG = null;
		OHDNNBONEFL?.OFCHJEBIIKP();
		OHDNNBONEFL = null;
	}

	public void KKIPMOPKCPF()
	{
		IHHBMCADHEK iHHBMCADHEK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.AEAEJFGCDFP;
		if (iHHBMCADHEK == null)
		{
			return;
		}
		uint num = iHHBMCADHEK.IJGFCLHOGPL();
		if (num == 0)
		{
			return;
		}
		uint key = LAIDNMAOHJJ(num);
		if (LDJPCIHIOFH.TryGetValue(key, out var value))
		{
			KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(num);
			if (value.COFFOAKCGEJ.TryGetValue(dataById.NEFOGMJNOGK, out var value2))
			{
				value2.Add(num);
			}
		}
	}

	private uint NIOBOGKOMDI(uint OOKEKEMECLD, uint GLMHFKJLMDP)
	{
		if (!LDJPCIHIOFH.TryGetValue(OOKEKEMECLD, out var value))
		{
			return 0u;
		}
		uint num = 0u;
		num = CENGANPBDPE(GLMHFKJLMDP)?.ODIOMGCMBHK.DJJLILLNKDF ?? Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP).BOHJCMEPBHO;
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num);
		List<uint> nPIMGOKNLGK = new List<uint>();
		if (dataById != null)
		{
			nPIMGOKNLGK = dataById.MMIOPLCLFOL.ToList();
		}
		uint num2 = 0u;
		if (num2 == 0)
		{
			List<uint> list = JDMNHMFMPHK(value.PLPGPKCOGJD);
			for (int i = 0; i < list.Count; i++)
			{
				if (!value.COFFOAKCGEJ.TryGetValue(list.get_Item(i), out var value2))
				{
					continue;
				}
				num2 = CJANKHHIGMA(nPIMGOKNLGK, value2);
				if (num2 != 0)
				{
					KIFAHDCJPML dataById2 = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(num2);
					if (dataById2 != null && dataById2.DIGGGGNCLMD != 0)
					{
						RepeatedField<uint> repeatedField = LKPKEOCIFAI.PPHCPCENCHE.GetDataById(dataById2.DIGGGGNCLMD)?.IEFEGJGGKMH;
						if (repeatedField != null)
						{
							for (int j = 0; j < repeatedField.Count; j++)
							{
								if (HHJLMCJMOFD(repeatedField[j]) != null)
								{
									num2 = 0u;
									break;
								}
							}
						}
					}
				}
				if (num2 != 0)
				{
					return num2;
				}
			}
		}
		return num2;
	}

	private void KDOFCBAANID(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (ELCLECKEIGP.PCLGMFHGCAL() && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
		{
			MBGPCCAPKKF = true;
			HPBHHHLIENN();
		}
	}

	public uint FLMEIEKIOKK(uint GHBFIPLHELO)
	{
		uint key = LAIDNMAOHJJ(GHBFIPLHELO);
		if (LDJPCIHIOFH.TryGetValue(key, out var value) && value.IHGCCNLODPF.TryGetValue(GHBFIPLHELO, out var value2))
		{
			return value2.EOICOPLMKAL.OMPKIALFHKL;
		}
		return 0u;
	}

	public void EAAHKCLOMFM()
	{
		IHHBMCADHEK iHHBMCADHEK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.AEAEJFGCDFP;
		if (iHHBMCADHEK == null)
		{
			return;
		}
		uint num = iHHBMCADHEK.IJGFCLHOGPL();
		if (num == 0)
		{
			return;
		}
		KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(num);
		if (dataById.DIGGGGNCLMD != 0)
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.PPHCPCENCHE.GetDataById(dataById.DIGGGGNCLMD).IEFEGJGGKMH;
			if (repeatedField == null)
			{
				return;
			}
			for (int i = 0; i < repeatedField.Count; i++)
			{
				uint key = LAIDNMAOHJJ(repeatedField[i]);
				if (LDJPCIHIOFH.TryGetValue(key, out var value))
				{
					KIFAHDCJPML dataById2 = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(repeatedField[i]);
					if (value.COFFOAKCGEJ.TryGetValue(dataById2.NEFOGMJNOGK, out var value2))
					{
						value2.Remove(repeatedField[i]);
					}
				}
			}
			return;
		}
		uint key2 = LAIDNMAOHJJ(num);
		if (LDJPCIHIOFH.TryGetValue(key2, out var value3))
		{
			KIFAHDCJPML dataById3 = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(num);
			if (value3.COFFOAKCGEJ.TryGetValue(dataById3.NEFOGMJNOGK, out var value4))
			{
				value4.Remove(num);
			}
		}
	}

	public uint KGDAIKBLKFF(uint GLMHFKJLMDP, bool FODHLGFKKOA = false)
	{
		uint result = 0u;
		if (GLMHFKJLMDP == 0)
		{
			return result;
		}
		List<uint> list = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(GLMHFKJLMDP);
		if (FODHLGFKKOA)
		{
			list.Clear();
			list.Add(GLMHFKJLMDP);
		}
		foreach (KeyValuePair<uint, EIDJGMBHGMJ> item in LDJPCIHIOFH)
		{
			foreach (KeyValuePair<uint, BIEKJCNGBCH> item2 in item.Value.IHGCCNLODPF)
			{
				if ((list.Count > 0 && item2.Value.EOICOPLMKAL.OMPKIALFHKL == list.get_Item(0)) || (list.Count > 1 && item2.Value.EOICOPLMKAL.OMPKIALFHKL == list.get_Item(1)))
				{
					result = item.Key;
				}
			}
		}
		return result;
	}

	private void ODHJNKKDAGK()
	{
		MAEBKKCFMCI.Clear();
		foreach (KeyValuePair<uint, EIDJGMBHGMJ> item in LDJPCIHIOFH)
		{
			item.Value.IHGCCNLODPF.Clear();
			item.Value.PCECPGALDJE = 0u;
			List<BaseLobbyEvent> list = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.KPJBCGCJAKD(item.Key);
			for (int i = 0; i < list.Count; i++)
			{
				item.Value.PCECPGALDJE += (uint)list.get_Item(i).EventGuns.Count;
			}
		}
	}

	public (uint, uint) PHJMIMBMIEN(uint GLMHFKJLMDP, bool BDLNFNCOEOI = true)
	{
		if (BDLNFNCOEOI)
		{
			GLMHFKJLMDP = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(GLMHFKJLMDP);
		}
		foreach (KeyValuePair<uint, EIDJGMBHGMJ> item2 in LDJPCIHIOFH)
		{
			foreach (KeyValuePair<uint, BIEKJCNGBCH> item3 in item2.Value.IHGCCNLODPF)
			{
				if (item3.Value.EOICOPLMKAL.OMPKIALFHKL == GLMHFKJLMDP && item3.Value.ODIOMGCMBHK.DJJLILLNKDF != 0)
				{
					OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(item3.Value.ODIOMGCMBHK.DJJLILLNKDF);
					uint num = item3.Value.ODIOMGCMBHK.NBJEJPIKNFM;
					if (Singleton<KDNAIFILDIH>.Instance.EOACMDIDFFB(dataById) && num == 0)
					{
						num = new Dictionary<uint, uint>(dataById.CLNBDIDKEEM(0u)).HFIOGCOCBPK(dataById.IHCHOJFOAAJ);
					}
					return (item3.Value.ODIOMGCMBHK.DJJLILLNKDF, (dataById.NINIOLIDBLO == 1) ? num : 0u);
				}
			}
		}
		for (int i = 0; i < IHGCCNLODPF.Count; i++)
		{
			if (IHGCCNLODPF.get_Item(i) != null && IHGCCNLODPF.get_Item(i).EOICOPLMKAL.OMPKIALFHKL == GLMHFKJLMDP && IHGCCNLODPF.get_Item(i).ODIOMGCMBHK.DJJLILLNKDF != 0)
			{
				OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(IHGCCNLODPF.get_Item(i).ODIOMGCMBHK.DJJLILLNKDF);
				uint num2 = IHGCCNLODPF.get_Item(i).ODIOMGCMBHK.NBJEJPIKNFM;
				if (Singleton<KDNAIFILDIH>.Instance.EOACMDIDFFB(dataById2) && num2 == 0)
				{
					num2 = new Dictionary<uint, uint>(dataById2.CLNBDIDKEEM(0u)).HFIOGCOCBPK(dataById2.IHCHOJFOAAJ);
				}
				return (IHGCCNLODPF.get_Item(i).ODIOMGCMBHK.DJJLILLNKDF, num2);
			}
		}
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			eOICOPLMKAL = new EOICOPLMKAL();
			eOICOPLMKAL.BLOJHAHFPEI(GLMHFKJLMDP);
		}
		if (eOICOPLMKAL.BHPPBAAOGMK != 0)
		{
			uint item = Singleton<KDNAIFILDIH>.Instance.PLJBOAFEJDA(eOICOPLMKAL.BHPPBAAOGMK, 1u);
			return (eOICOPLMKAL.BHPPBAAOGMK, item);
		}
		if (eOICOPLMKAL.DHANAGEHHOM != null)
		{
			return (eOICOPLMKAL.BOHJCMEPBHO, eOICOPLMKAL.DHANAGEHHOM.HJAMBANEMFE);
		}
		return (eOICOPLMKAL.BOHJCMEPBHO, 0u);
	}

	private void HFGCKFCIHAK(uint GLMHFKJLMDP, BIEKJCNGBCH DECLNJCCJNG, uint CHGGIPKBIKF = 0u, uint MKLADNKPGNO = 0u)
	{
		if (GPLECCNCKMN.IndexOf(GLMHFKJLMDP) < 0)
		{
			bool flag = false;
			int num = FCBMJMOOALK();
			if (num > -1)
			{
				GPLECCNCKMN.set_Item(num, GLMHFKJLMDP);
				IHGCCNLODPF.set_Item(num, DECLNJCCJNG);
				flag = true;
			}
			else if (GPLECCNCKMN.Count < OBHENBLCGHL())
			{
				GPLECCNCKMN.Add(GLMHFKJLMDP);
				IHGCCNLODPF.Add(DECLNJCCJNG);
				flag = true;
			}
			if (flag)
			{
				AMPAKKPPEIK();
			}
		}
		if (CHGGIPKBIKF != 0)
		{
			Singleton<ELCLECKEIGP>.Instance.ILPCLNHKGPD(GLMHFKJLMDP, CHGGIPKBIKF, MKLADNKPGNO, null, HNDLIBMKPFL: true);
		}
	}
}
