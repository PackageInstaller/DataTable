using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GIDAIDHJBFI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum DHNFLFDAMDG
	{
		DetailInfo,
		Import,
		LackInfo,
		LoadConfirm
	}

	public enum IHGNNBGCBKB
	{
		Furniture
	}

	public enum NPEENCDBOJC
	{
		Exhibition,
		Wallpaper,
		Sticker
	}

	public class HNPEPKHMHAM
	{
		public DHNFLFDAMDG FEFPCADDDLG;

		public ELCLECKEIGP.JNGBJHABHNP MDOEPDEILIN;

		public ulong EEKPIJAHOFK;

		public string JCKKEMPFJOB;

		public bool OLKOANJKMOK;

		public HNPEPKHMHAM()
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
	private sealed class IECOFGLIIJE
	{
		public ELCLECKEIGP.JNGBJHABHNP data;

		public GIDAIDHJBFI _003C_003E4__this;

		internal void KFBMLFBAKKK(object o2)
		{
			_003C_003E4__this.KHHAIAPMDAF(data);
		}

		public IECOFGLIIJE()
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
	private sealed class OGONCMDFBFN
	{
		public EJMCDAPHFIB banner;

		public GIDAIDHJBFI _003C_003E4__this;

		public OGONCMDFBFN()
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

		internal void DBPNNFCNLDE()
		{
			bool flag = !banner.LNHBGBEAHIP();
			banner.LIGEKHLIBHL(flag);
			foreach (ELCLECKEIGP.POPDFBCHMBE item in _003C_003E4__this.BPLPBLHFKAE.Keys.ToList())
			{
				_003C_003E4__this.BPLPBLHFKAE.set_Item(item, !_003C_003E4__this.HFDFFMNHJIH(item) & flag);
			}
			_003C_003E4__this.BMPDOCBPPIH();
		}
	}

	[CompilerGenerated]
	private sealed class OPGCHPOBBMA
	{
		public Action refresh;

		internal void OIIJLLJLNKE(object o)
		{
			refresh?.Invoke();
		}

		public OPGCHPOBBMA()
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
	private sealed class AEOHDNNEOAO
	{
		public bool applied;

		public ELCLECKEIGP.JNGBJHABHNP data;

		public GIDAIDHJBFI _003C_003E4__this;

		public AEOHDNNEOAO()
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

		internal void OHMCNHKBBNM()
		{
			if (!Singleton<JAFOLEPKFME>.Instance.JMGOECLMJII())
			{
				KFILJFBOLCE();
			}
		}

		internal void KFILJFBOLCE()
		{
			if (!applied)
			{
				applied = true;
				List<Vector2Int> list = Singleton<JAFOLEPKFME>.Instance.PONCANNCDOM();
				data.FAPOEBLPLMM((list.Count > 0) ? list : null);
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(802211));
				_003C_003E4__this.OBBAHOMKLNP();
				OIIOOCMHDAO.LKHCEMLOPDB(2u, 0u, 0u, _003C_003E4__this.NKMANGCKLDA);
			}
		}
	}

	[CompilerGenerated]
	private sealed class JAHMONHONGB
	{
		public ELCLECKEIGP.JNGBJHABHNP result;

		internal HGOCGFLJGEH HBCOJCMFENL(uint key)
		{
			return result.GGGHOKDEJJO.get_Item(key);
		}

		public JAHMONHONGB()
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

	public const uint IFHPICANIOD = 4294967294u;

	private static HashSet<uint> IHKNPCFBNFO = new HashSet<uint>();

	private static HashSet<uint> ENOLGPHCEKL = new HashSet<uint>();

	private ELCLECKEIGP.JNGBJHABHNP NEEBPPIPBBP;

	private Dictionary<ELCLECKEIGP.POPDFBCHMBE, object> EDBJFANDHPM = new Dictionary<ELCLECKEIGP.POPDFBCHMBE, object>();

	private Dictionary<ELCLECKEIGP.POPDFBCHMBE, object> LIFNHNLELAI = new Dictionary<ELCLECKEIGP.POPDFBCHMBE, object>();

	private Dictionary<uint, Dictionary<uint, List<uint>>> LDDJKHOEGJH = new Dictionary<uint, Dictionary<uint, List<uint>>>();

	private Dictionary<uint, Dictionary<uint, List<uint>>> NNLBNPHLMAF = new Dictionary<uint, Dictionary<uint, List<uint>>>();

	private Dictionary<uint, uint> JAMGMHFMBOO = new Dictionary<uint, uint>();

	private HashSet<uint> JCCJMCPEJJL = new HashSet<uint>();

	private Dictionary<uint, List<(uint key, int total, int owned, bool isByItemId)>> IINIAHALMEB = new Dictionary<uint, List<(uint, int, int, bool)>>();

	private HashSet<uint> FAOAPLBLOKA = new HashSet<uint>();

	private Dictionary<uint, bool> OPFMOHFMABO = new Dictionary<uint, bool>();

	private string MCLHKOAIHKL = string.Empty;

	private bool KLEPKDPFIAB;

	private Dictionary<ELCLECKEIGP.POPDFBCHMBE, bool> BPLPBLHFKAE = new Dictionary<ELCLECKEIGP.POPDFBCHMBE, bool>();

	private DHNFLFDAMDG GBNDHJNMCMF;

	private bool DPAPBCJGLIK;

	private ulong NKMANGCKLDA;

	private bool DNPFDHHCHKO;

	private bool LDEMFKCMHEL;

	private Dictionary<IHGNNBGCBKB, EJMCDAPHFIB> EPNDMPOHGGC = new Dictionary<IHGNNBGCBKB, EJMCDAPHFIB>();

	public static Dictionary<uint, int> GKDCHDAEGIC = new Dictionary<uint, int>();

	public static Dictionary<uint, int> JJLHPMKOBMP = new Dictionary<uint, int>();

	public static Dictionary<uint, int> HGJOMHCOLPO = new Dictionary<uint, int>();

	public static Dictionary<uint, (int total, int owned)> BMILKKPIFKH = new Dictionary<uint, (int, int)>();

	public static Dictionary<uint, uint> FJHLPONPMBJ = new Dictionary<uint, uint>();

	public static Dictionary<uint, uint> PFEKMFFIDPP = new Dictionary<uint, uint>();

	public static HashSet<uint> IFJAPFKFFPI = new HashSet<uint>();

	private ELFHGMIKNKC MAAHOGGIAJF;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MGCDCMJMBDC;

	private Text AEPFEKGHMFN;

	private Text EGGFMCMCMOK;

	private Text DCLHIBHKHKB;

	private Button JBFMOOFOICK;

	private GFButton GDAFPBPJKPG;

	private GFButton GNDFPJKMCKC;

	private GFButton GOOCFHHNPEE;

	private Button LGABHCHHAKH;

	private Button IENJCKBBOAG;

	private Button LJGMIJIELDI;

	private Button KOKLJJDIEMA;

	private ScrollListChild LLKJNOPPFOK;

	private ScrollListChild PAMDNOBOGLP;

	private Text MDPHBEDHNFI;

	private Animator KNLOEPNJDIK;

	private InputField HMBBFGPLCBP;

	private RectTransform OGMAMEIPADH;

	private RectTransform NBDJEHCKODH;

	private RectTransform ABDALNLHEPI;

	private RectTransform LBNLFLICKCL;

	private RectTransform MKHIDAGGAKH;

	private RectTransform GNFHEGJOLAO;

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		IENJCKBBOAG.KJKHOEOBEPE(JLDANEKNAAH: false);
		LJGMIJIELDI.interactable = true;
		ButtonEventTriggerListener.GMBACJEEACH(LJGMIJIELDI).onClick = (GameObject BPHHALPPCME) =>
		{
			HCNHCLENAKF.GOMHPELPKNL gOMHPELPKNL = default;
			gOMHPELPKNL.NCKJEFLCKJB = (LobbyHelper.OKCKBGDBJJG() ? HCNHCLENAKF.JJCEHMGKPAD.WaitSave : HCNHCLENAKF.JJCEHMGKPAD.WaitSaveOutOfLobby);
			gOMHPELPKNL.FLGFNLOGMDP = PLAJKKHEAJN();
			gOMHPELPKNL.ENCPFIOCOPG = NKMANGCKLDA;
			gOMHPELPKNL.IDCDOBMGOKG = gOMHPELPKNL.FLGFNLOGMDP?.FGGOFDJBDKM ?? 0;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyEditProjectManagementDialog, gOMHPELPKNL);
		};
		KOKLJJDIEMA.interactable = true;
		ButtonEventTriggerListener.GMBACJEEACH(KOKLJJDIEMA).onClick = (GameObject BPHHALPPCME) =>
		{
			IECOFGLIIJE CS_0024_003C_003E8__locals6 = new IECOFGLIIJE();
			CS_0024_003C_003E8__locals6._003C_003E4__this = this;
			if (Singleton<ELCLECKEIGP>.Instance.JNLDCHLOGLB())
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802041));
			}
			else if (DPAPBCJGLIK)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802242));
			}
			else
			{
				if (KLEPKDPFIAB)
				{
					BFHAAMBBBAC();
				}
				CS_0024_003C_003E8__locals6.data = PLAJKKHEAJN(GJHHNKLGCKE: true);
				if (MBKGIPIACPH(CS_0024_003C_003E8__locals6.data, out var JCKLKPMBLED))
				{
					if (JCKLKPMBLED)
					{
						LoggerHelper.Info("分享码方案数据中无任何条目");
						PDOCNHDPILG.DLPJCGHFIBL("");
					}
					else
					{
						KHHAIAPMDAF(CS_0024_003C_003E8__locals6.data);
					}
				}
				else
				{
					MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(KLEPKDPFIAB ? 810180 : 802223), null, (object o2) =>
					{
						CS_0024_003C_003E8__locals6._003C_003E4__this.KHHAIAPMDAF(CS_0024_003C_003E8__locals6.data);
					}, (object KHNFENAECOA) =>
					{
						OIIOOCMHDAO.LKHCEMLOPDB(2u, 0u, 0u, NKMANGCKLDA, 2u, 2);
					});
				}
			}
		};
		ButtonEventTriggerListener.GMBACJEEACH(GNDFPJKMCKC).onClick = (GameObject BPHHALPPCME) =>
		{
			HMBBFGPLCBP.text = string.Empty;
		};
		GNDFPJKMCKC.KJKHOEOBEPE(JLDANEKNAAH: false);
		ButtonEventTriggerListener.GMBACJEEACH(GOOCFHHNPEE).onClick = (GameObject BPHHALPPCME) =>
		{
			string systemCopyBuffer = GUIUtility.systemCopyBuffer;
			if (MFOJJCADFLK.FNGCCMMKDEK(systemCopyBuffer))
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802207));
			}
			else
			{
				HMBBFGPLCBP.text = systemCopyBuffer;
			}
		};
		ButtonEventTriggerListener.GMBACJEEACH(LGABHCHHAKH).onClick = (GameObject BPHHALPPCME) =>
		{
			string text = HMBBFGPLCBP.text;
			if (MFOJJCADFLK.FNGCCMMKDEK(text))
			{
				BHGNHJJOMOI();
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802216));
			}
			else
			{
				ELCLECKEIGP.JNGBJHABHNP nEEBPPIPBBP = Singleton<ELCLECKEIGP>.Instance.COPLLMLLGHN(text);
				NEEBPPIPBBP = nEEBPPIPBBP;
				if (NEEBPPIPBBP == null)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802217));
				}
				else
				{
					BHGNHJJOMOI();
					EAHEOGHAAMB(NEEBPPIPBBP.FGGOFDJBDKM);
					KKGIEIKDJBC();
					KLHHELEJFBG();
					IFJAPFKFFPI.Clear();
					MBFOBFIMPKH();
				}
			}
		};
	}

	private void BAFIAFNDKBE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!(IHIJNGMLPPK.PGLIFEADPLM is EKKPLCCGKOG) || !(IHIJNGMLPPK.NGKDJOAJPGD is Dictionary<ELCLECKEIGP.POPDFBCHMBE, bool> dictionary))
		{
			return;
		}
		foreach (KeyValuePair<ELCLECKEIGP.POPDFBCHMBE, bool> item in dictionary)
		{
			ELCLECKEIGP.POPDFBCHMBE key = item.Key;
			bool value = item.Value;
			BPLPBLHFKAE.set_Item(key, !HFDFFMNHJIH(key) & value);
		}
		if (EPNDMPOHGGC.TryGetValue(IHGNNBGCBKB.Furniture, out var value2))
		{
			value2.HAHPHHABMLP(BPLPBLHFKAE);
		}
		BMPDOCBPPIH();
	}

	private void KKGIEIKDJBC()
	{
		LIFNHNLELAI.Clear();
		foreach (ELCLECKEIGP.POPDFBCHMBE value in Enum.GetValues(typeof(ELCLECKEIGP.POPDFBCHMBE)))
		{
			LIFNHNLELAI.set_Item(value, (object)null);
		}
	}

	private bool GFIPDGFBJHN(KIDLKBDFPBL AKOPIEPIMGE)
	{
		if (NEEBPPIPBBP == null)
		{
			return false;
		}
		if (AKOPIEPIMGE.HJPKPEDKABM == ANKIMELBECF.Free)
		{
			BEJOBBHMBNI dataById = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(AKOPIEPIMGE.FELJPPCKCLO);
			if (dataById != null)
			{
				return ELCLECKEIGP.BNFCCKMOAOF(dataById.ONFNKGIOIAH) == NEEBPPIPBBP.FGGOFDJBDKM;
			}
			return false;
		}
		return AKOPIEPIMGE.IDCDOBMGOKG == NEEBPPIPBBP.FGGOFDJBDKM;
	}

	[CompilerGenerated]
	private void FLKJDPAFBIN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		LDEMFKCMHEL = false;
	}

	private bool ADDDFDPHBDH()
	{
		if (NEEBPPIPBBP == null)
		{
			return true;
		}
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		foreach (HGOCGFLJGEH value3 in NEEBPPIPBBP.GGGHOKDEJJO.Values)
		{
			if (ADAKOBINLBB(value3) && OPFMOHFMABO.TryGetValue(value3.IOFIAEPHKGL, out var value) && value && value3.NOBEINPNNLE != 0)
			{
				IHLIMPKMAMA dataById = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(value3.NOBEINPNNLE);
				if (dataById != null && CKGOHEAIACG.FFFFOCIJAFN(dataById.PAPJDGEPNMB) && (dataById.PAPJDGEPNMB != 2 || dataById.IGODHGLMPKI > 1))
				{
					dictionary.TryGetValue(value3.NOBEINPNNLE, out var value2);
					dictionary.set_Item(value3.NOBEINPNNLE, value2 + 1);
				}
			}
		}
		foreach (KeyValuePair<uint, int> item in dictionary)
		{
			if (DFCFBLLHIKL(item.Key) < item.Value)
			{
				return false;
			}
		}
		return true;
	}

	private void FDENEGNKKKE(uint IOFIAEPHKGL, HashSet<uint> MAFAODEEBHH, HashSet<uint> HDONMFDEONA)
	{
		if (!IINIAHALMEB.TryGetValue(IOFIAEPHKGL, out List<(uint, int, int, bool)> value))
		{
			return;
		}
		foreach (var item in value)
		{
			if (item.Item3 < item.Item2)
			{
				if (item.Item4)
				{
					MAFAODEEBHH.Add(item.Item1);
				}
				else
				{
					HDONMFDEONA.Add(item.Item1);
				}
			}
		}
	}

	private bool MBKGIPIACPH(ELCLECKEIGP.JNGBJHABHNP DMLAAAJAFLL, out bool JCKLKPMBLED)
	{
		JCKLKPMBLED = DMLAAAJAFLL == null;
		if (JCKLKPMBLED)
		{
			return true;
		}
		foreach (KeyValuePair<ELCLECKEIGP.POPDFBCHMBE, bool> item in BPLPBLHFKAE)
		{
			ELCLECKEIGP.POPDFBCHMBE key = item.Key;
			if (!item.Value || !LIFNHNLELAI.TryGetValue(key, out var value) || value == null)
			{
				continue;
			}
			switch (key)
			{
			case ELCLECKEIGP.POPDFBCHMBE.HandMade:
				if (!CJNFHNHJLNK())
				{
					return false;
				}
				if (JPNIMPHOPFI((List<uint>)value).Count > 0)
				{
					return false;
				}
				break;
			case ELCLECKEIGP.POPDFBCHMBE.Exhibition:
				if (!Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(10211u))
				{
					return false;
				}
				if (DOECGDLIHJD((List<(uint, NPEENCDBOJC)>)value).Count > 0)
				{
					return false;
				}
				break;
			case ELCLECKEIGP.POPDFBCHMBE.Photo:
				if (EKHAKJDLFIB((List<uint>)value).Count > 0)
				{
					return false;
				}
				break;
			case ELCLECKEIGP.POPDFBCHMBE.Furniture:
				if (HLEPKIOLILD((Dictionary<(uint, uint), int>)value).Count > 0)
				{
					return false;
				}
				break;
			}
		}
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		foreach (KeyValuePair<uint, bool> item2 in OPFMOHFMABO)
		{
			if (!item2.Value || FAOAPLBLOKA.Contains(item2.Key) || !IINIAHALMEB.TryGetValue(item2.Key, out List<(uint, int, int, bool)> value2) || value2.Count <= 0)
			{
				continue;
			}
			uint num = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(item2.Key)?.ONFNKGIOIAH ?? 0;
			if (num != 0 && !Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(num))
			{
				return false;
			}
			foreach (var item3 in value2)
			{
				if (item3.Item4)
				{
					dictionary.TryGetValue(item3.Item1, out var value3);
					dictionary.set_Item(item3.Item1, value3 + item3.Item2);
				}
				else if (item3.Item3 < item3.Item2)
				{
					return false;
				}
			}
		}
		foreach (KeyValuePair<uint, int> item4 in dictionary)
		{
			if (DFCFBLLHIKL(item4.Key) < item4.Value)
			{
				return false;
			}
		}
		if (DMLAAAJAFLL.GGGHOKDEJJO != null && DMLAAAJAFLL.GGGHOKDEJJO.Count > 0)
		{
			foreach (KeyValuePair<uint, HGOCGFLJGEH> item5 in DMLAAAJAFLL.GGGHOKDEJJO)
			{
				uint mDCJADGDMAD = item5.Value.MDCJADGDMAD;
				if (mDCJADGDMAD != 0 && !DMLAAAJAFLL.GGGHOKDEJJO.ContainsKey(mDCJADGDMAD))
				{
					return false;
				}
			}
		}
		if (!ADDDFDPHBDH())
		{
			return false;
		}
		return true;
	}

	private void KHHAIAPMDAF(ELCLECKEIGP.JNGBJHABHNP DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL != null)
		{
			if (!LobbyHelper.DKMMAMJLFPG(DMLAAAJAFLL.FGGOFDJBDKM))
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(810109));
				LoggerHelper.Error($"[ShareCode] id:{DMLAAAJAFLL.FGGOFDJBDKM} 房间不可用");
			}
			else if (DMLAAAJAFLL.GABEAFDKDCP != 0 && !KGEABINNEDN(DMLAAAJAFLL.GABEAFDKDCP))
			{
				LoggerHelper.Error($"[ShareCode] 主题{DMLAAAJAFLL.GABEAFDKDCP}缺失部件，不允许应用");
			}
			else
			{
				DPAPBCJGLIK = true;
				KFCCBGKGNKC(DMLAAAJAFLL);
			}
		}
	}

	public static int MKDIFPILFIL(Dictionary<uint, BMCDGBPFMNH> KMFOCDIFOHK)
	{
		int num = 0;
		foreach (KeyValuePair<uint, BMCDGBPFMNH> item in KMFOCDIFOHK)
		{
			foreach (uint item2 in item.Value.KCAMJGOCJMB)
			{
				ushort num2 = CKGOHEAIACG.POALKEHOKEK(item2);
				IHLIMPKMAMA dataById = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(num2);
				uint num3 = ((dataById != null && dataById.PAPJDGEPNMB == 3) ? dataById.CICBJAGANKJ : (dataById?.IGODHGLMPKI ?? 0));
				if (dataById != null && num3 != 0 && CKGOHEAIACG.GJLCODJPKPJ(dataById.PAPJDGEPNMB, num3, dataById.GBPGEPLGCIK))
				{
					num++;
				}
			}
		}
		return num;
	}

	[CompilerGenerated]
	private void KEDDHIKFBHJ(string EFBNCCHMFCE)
	{
		GNDFPJKMCKC.KJKHOEOBEPE(!MFOJJCADFLK.FNGCCMMKDEK(EFBNCCHMFCE));
	}

	private List<uint> JPNIMPHOPFI(List<uint> ONPBCOBKFAG)
	{
		List<uint> list = new List<uint>();
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		foreach (uint item in ONPBCOBKFAG)
		{
			if (EKHJNMNELMB(item))
			{
				dictionary.set_Item(item, (dictionary.TryGetValue(item, out var value) ? value : 0) + 1);
			}
		}
		foreach (uint item2 in ONPBCOBKFAG)
		{
			bool flag = EKHJNMNELMB(item2);
			uint key;
			if (flag)
			{
				key = AHCLGAMHKIG(item2);
			}
			else
			{
				JNJGMKLLICE jNJGMKLLICE = new JNJGMKLLICE();
				jNJGMKLLICE.KADCAENJOCG(item2);
				key = jNJGMKLLICE.HFECNFHCGGM;
			}
			if (FJHLPONPMBJ.TryGetValue(key, out var value2))
			{
				LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(value2);
				if (!((dataById == null || dataById.ICHENGEAMGJ == 0) ? Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(value2) : (dataById.CICBJAGANKJ != 0 && Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.CICBJAGANKJ, 0L) > 0)))
				{
					if (!list.Contains(item2))
					{
						list.Add(item2);
					}
					continue;
				}
			}
			if (flag)
			{
				if (CPLCFENBPGG(item2) < dictionary.get_Item(item2))
				{
					list.Add(item2);
				}
			}
			else if (CPLCFENBPGG(item2) <= 0 && !list.Contains(item2))
			{
				list.Add(item2);
			}
		}
		return list;
	}

	private Dictionary<(uint furnitureId, uint outfitId), int> HMPGFOPFGGP()
	{
		if (!LIFNHNLELAI.TryGetValue(ELCLECKEIGP.POPDFBCHMBE.Furniture, out var value) || value == null)
		{
			value = new Dictionary<(uint, uint), int>();
			LIFNHNLELAI.set_Item(ELCLECKEIGP.POPDFBCHMBE.Furniture, value);
		}
		return (Dictionary<(uint, uint), int>)value;
	}

	private List<(uint key, int total, int owned, bool isByItemId)> KFDAMLOPPGN(List<uint> GAPFDHKKJMK, Func<uint, int> KKEJGDLEFJA)
	{
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		Dictionary<uint, int> dictionary2 = new Dictionary<uint, int>();
		Dictionary<uint, int> dictionary3 = new Dictionary<uint, int>();
		foreach (uint item in GAPFDHKKJMK)
		{
			IHLIMPKMAMA dataById = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(item);
			uint num = dataById?.PAPJDGEPNMB ?? 0;
			uint num2 = dataById?.IGODHGLMPKI ?? 0;
			bool jMHBHFFAFPO = dataById?.GBPGEPLGCIK ?? false;
			if (CKGOHEAIACG.FFFFOCIJAFN(num))
			{
				if (num != 2 || num2 > 1)
				{
					if (!dictionary3.ContainsKey(item))
					{
						dictionary3.set_Item(item, 0);
					}
					dictionary3.get_Item(item)++;
				}
				continue;
			}
			if (!dictionary.ContainsKey(num))
			{
				dictionary.set_Item(num, 0);
				dictionary2.set_Item(num, 0);
			}
			if (num2 != 0)
			{
				dictionary.get_Item(num)++;
				if (CKGOHEAIACG.GJLCODJPKPJ(num, num2, jMHBHFFAFPO))
				{
					dictionary2.get_Item(num)++;
				}
			}
		}
		List<(uint, int, int, bool)> list = new List<(uint, int, int, bool)>();
		foreach (KeyValuePair<uint, int> item2 in dictionary)
		{
			uint key = item2.Key;
			int value = item2.Value;
			int num3 = (dictionary2.TryGetValue(key, out var value2) ? value2 : 0);
			if (!BMILKKPIFKH.ContainsKey(key))
			{
				BMILKKPIFKH.set_Item(key, (0, 0));
			}
			(int, int) tuple = BMILKKPIFKH.get_Item(key);
			BMILKKPIFKH.set_Item(key, (tuple.Item1 + value, tuple.Item2 + num3));
			list.Add((key, value, num3, false));
		}
		foreach (KeyValuePair<uint, int> item3 in dictionary3)
		{
			uint key2 = item3.Key;
			int value3 = item3.Value;
			int num4 = KKEJGDLEFJA(key2);
			if (num4 < value3)
			{
				KLEPKDPFIAB = true;
			}
			list.Add((key2, value3, num4, true));
		}
		return list;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MGCDCMJMBDC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ImgTextDeco1");
		AEPFEKGHMFN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ImgTextDeco2");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JBFMOOFOICK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close_1");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Close");
		GNDFPJKMCKC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Delete");
		GOOCFHHNPEE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Paste");
		LGABHCHHAKH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnSave");
		IENJCKBBOAG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnView");
		LJGMIJIELDI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGo");
		KOKLJJDIEMA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnImport");
		LLKJNOPPFOK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Tab");
		PAMDNOBOGLP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Banner");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		HMBBFGPLCBP = EBPOFLJGDIC.GMBACJEEACH<InputField>("mInputField_InputField");
		OGMAMEIPADH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTop");
		NBDJEHCKODH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpContent");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		LBNLFLICKCL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Analyzing");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		GNFHEGJOLAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLeft");
	}

	private void IGGEIEKDPIB()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(41801u, BAFIAFNDKBE);
		Singleton<MessageSystemEx>.Instance.AddListener(41802u, BLMHAPEHPLL);
		Singleton<MessageSystemEx>.Instance.AddListener(1136u, EFFFCDGMGAK);
		MLMKNPCIAIB(41803u, HDLEOHFHKHH);
		MLMKNPCIAIB(42302u, (DNJBEJGCEKM IHIJNGMLPPK) =>
		{
			LDEMFKCMHEL = false;
		});
		Singleton<EFGLCGLPMEC>.Instance.OEDJIJDFBKB += ADEAICEILLI;
	}

	private static bool ADAKOBINLBB(HGOCGFLJGEH FMIMJPGEAEL)
	{
		if (FMIMJPGEAEL != null)
		{
			return FMIMJPGEAEL.IOFIAEPHKGL != 0;
		}
		return false;
	}

	private static Dictionary<uint, HGOCGFLJGEH> DHIPEMAICEG(uint NOCNOKBDFDD)
	{
		Dictionary<uint, HGOCGFLJGEH> dictionary = new Dictionary<uint, HGOCGFLJGEH>();
		CICEIHNEBKK dataById = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(NOCNOKBDFDD);
		if (dataById == null || dataById.DBBILEEFMPI == 0)
		{
			return dictionary;
		}
		DOCDMBPHLAF dataById2 = LKPKEOCIFAI.IDMBAGBLMNC.GetDataById(dataById.DBBILEEFMPI);
		if (dataById2 == null || dataById2.BJHIGAPDGBP.Count == 0)
		{
			return dictionary;
		}
		Dictionary<uint, uint> dictionary2 = new Dictionary<uint, uint>();
		uint num = 1u;
		foreach (uint item in dataById2.BJHIGAPDGBP)
		{
			MFLBMHINIFA dataById3 = LKPKEOCIFAI.MOOIJAEABAI.GetDataById(item);
			if (dataById3 != null)
			{
				LEHLFIHMDPK dataById4 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById3.EMFLAKIJLKP);
				if (dataById4 == null || dataById4.CICBJAGANKJ == 0 || Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById4.CICBJAGANKJ, 0L) > 0)
				{
					HGOCGFLJGEH value = new HGOCGFLJGEH
					{
						FGCKOBMEKBH = num,
						FCPGFIFHLFO = dataById3.EMFLAKIJLKP,
						CKCAOMJBIKB = new Vector2Int((int)(float)dataById3.CIFGCLAPDHI[0], (int)(float)dataById3.CIFGCLAPDHI[2]),
						IIDLNHFNHMB = (float)dataById3.CIFGCLAPDHI[1],
						GPMJNEKMNGG = (int)dataById3.LLKOLAIIBDB
					};
					dictionary2.set_Item(item, num);
					dictionary.set_Item(num, value);
					num++;
				}
			}
		}
		foreach (KeyValuePair<uint, uint> item2 in dictionary2)
		{
			uint key = item2.Key;
			MFLBMHINIFA dataById5 = LKPKEOCIFAI.MOOIJAEABAI.GetDataById(key);
			if (dataById5 != null && dataById5.NMMILDIJDLE != 0 && dictionary2.TryGetValue(dataById5.NMMILDIJDLE, out var value2))
			{
				HGOCGFLJGEH hGOCGFLJGEH = dictionary.get_Item(item2.Value);
				HGOCGFLJGEH hGOCGFLJGEH2 = dictionary.get_Item(value2);
				hGOCGFLJGEH.MDCJADGDMAD = value2;
				hGOCGFLJGEH2.HGBPLFLCJFI.Add(item2.Value);
			}
		}
		return dictionary;
	}

	private void HLPFJPFDPNB(Action LDMHEHEFKNL)
	{
		OPGCHPOBBMA CS_0024_003C_003E8__locals2 = new OPGCHPOBBMA();
		CS_0024_003C_003E8__locals2.refresh = LDMHEHEFKNL;
		KMBKAPCDOMO();
		MAAHOGGIAJF = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object o) =>
		{
			CS_0024_003C_003E8__locals2.refresh?.Invoke();
		});
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		IFJAPFKFFPI.Clear();
		MBFOBFIMPKH();
	}

	private bool HFDFFMNHJIH(ELCLECKEIGP.POPDFBCHMBE CDELEFFMPDL)
	{
		if (!LIFNHNLELAI.TryGetValue(CDELEFFMPDL, out var value))
		{
			return true;
		}
		if (value == null)
		{
			return true;
		}
		List<uint> obj = value as List<uint>;
		List<(uint, NPEENCDBOJC)> list = value as List<(uint, NPEENCDBOJC)>;
		Dictionary<(uint, uint), int> dictionary = value as Dictionary<(uint, uint), int>;
		if ((obj == null || obj.Count <= 0) && (list == null || list.Count <= 0))
		{
			return dictionary == null || dictionary.Count <= 0;
		}
		return false;
	}

	public static bool KOIFBCNJMHK(uint IMBDBDFDNLH)
	{
		return ENOLGPHCEKL.Contains(IMBDBDFDNLH);
	}

	[CompilerGenerated]
	private void LLOGIELGKLJ(GameObject BPHHALPPCME)
	{
		string systemCopyBuffer = GUIUtility.systemCopyBuffer;
		if (MFOJJCADFLK.FNGCCMMKDEK(systemCopyBuffer))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802207));
		}
		else
		{
			HMBBFGPLCBP.text = systemCopyBuffer;
		}
	}

	private bool FFOGCOIJPJE(uint NOCNOKBDFDD, Dictionary<uint, HGOCGFLJGEH> MHIBAOFGPKA)
	{
		CICEIHNEBKK dataById = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(NOCNOKBDFDD);
		if (dataById == null || dataById.DBBILEEFMPI == 0)
		{
			return false;
		}
		DOCDMBPHLAF dataById2 = LKPKEOCIFAI.IDMBAGBLMNC.GetDataById(dataById.DBBILEEFMPI);
		if (dataById2 == null || dataById2.BJHIGAPDGBP.Count == 0)
		{
			return false;
		}
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		foreach (uint item in dataById2.BJHIGAPDGBP)
		{
			MFLBMHINIFA dataById3 = LKPKEOCIFAI.MOOIJAEABAI.GetDataById(item);
			if (dataById3 != null)
			{
				if (!dictionary.ContainsKey(dataById3.EMFLAKIJLKP))
				{
					dictionary.set_Item(dataById3.EMFLAKIJLKP, 0);
				}
				dictionary.get_Item(dataById3.EMFLAKIJLKP)++;
			}
		}
		Dictionary<uint, int> dictionary2 = new Dictionary<uint, int>();
		foreach (KeyValuePair<uint, HGOCGFLJGEH> item2 in MHIBAOFGPKA)
		{
			if (ADAKOBINLBB(item2.Value))
			{
				continue;
			}
			uint fCPGFIFHLFO = item2.Value.FCPGFIFHLFO;
			if (fCPGFIFHLFO != 0)
			{
				if (!dictionary2.ContainsKey(fCPGFIFHLFO))
				{
					dictionary2.set_Item(fCPGFIFHLFO, 0);
				}
				dictionary2.get_Item(fCPGFIFHLFO)++;
			}
		}
		foreach (KeyValuePair<uint, int> item3 in dictionary)
		{
			if (!dictionary2.TryGetValue(item3.Key, out var value) || value < item3.Value)
			{
				return false;
			}
		}
		return true;
	}

	private void BLMHAPEHPLL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!(IHIJNGMLPPK.PGLIFEADPLM is MOPGJFBBCPI))
		{
			_ = IHIJNGMLPPK.PGLIFEADPLM is EJMCDAPHFIB;
		}
	}

	[CompilerGenerated]
	private void KBFMAGDADOO(GameObject BPHHALPPCME)
	{
		HMBBFGPLCBP.text = string.Empty;
	}

	private int DFCFBLLHIKL(uint HDJGMLMGAGK)
	{
		IHLIMPKMAMA dataById = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(HDJGMLMGAGK);
		if (dataById == null)
		{
			return 0;
		}
		if (!Singleton<EFGLCGLPMEC>.Instance.FKOBAHKLGFP)
		{
			Singleton<EFGLCGLPMEC>.Instance.HPMNJEFJFLC();
			return CKGOHEAIACG.FAECAPLECFI(NEEBPPIPBBP?.FGGOFDJBDKM ?? 0, HDJGMLMGAGK);
		}
		if (!CKGOHEAIACG.FFFFOCIJAFN(dataById.PAPJDGEPNMB))
		{
			return int.MaxValue;
		}
		EFGLCGLPMEC eFGLCGLPMEC = Singleton<EFGLCGLPMEC>.Instance;
		uint num = ((dataById.PAPJDGEPNMB == 3) ? dataById.CICBJAGANKJ : dataById.IGODHGLMPKI);
		if (num == 0)
		{
			return 0;
		}
		int num2 = (dataById.GBPGEPLGCIK ? eFGLCGLPMEC.JLOKCDPKBPA(num) : Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num, 0L));
		int num3 = 0;
		foreach (KIDLKBDFPBL item in eFGLCGLPMEC.MKGCHJJMDPI)
		{
			if (!GFIPDGFBJHN(item) && item.CMFNKEPCOID(HDJGMLMGAGK, num, 0u))
			{
				num3++;
			}
		}
		return Math.Max(0, num2 - num3);
	}

	[CompilerGenerated]
	private void NMBHDGPFJLF(object KHNFENAECOA)
	{
		OIIOOCMHDAO.LKHCEMLOPDB(2u, 0u, 0u, NKMANGCKLDA, 2u, 2);
	}

	[CompilerGenerated]
	private void AEAAIFEFBOM(GameObject BPHHALPPCME)
	{
		string text = HMBBFGPLCBP.text;
		if (MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			BHGNHJJOMOI();
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802216));
			return;
		}
		ELCLECKEIGP.JNGBJHABHNP nEEBPPIPBBP = Singleton<ELCLECKEIGP>.Instance.COPLLMLLGHN(text);
		NEEBPPIPBBP = nEEBPPIPBBP;
		if (NEEBPPIPBBP == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802217));
			return;
		}
		BHGNHJJOMOI();
		EAHEOGHAAMB(NEEBPPIPBBP.FGGOFDJBDKM);
		KKGIEIKDJBC();
		KLHHELEJFBG();
		IFJAPFKFFPI.Clear();
		MBFOBFIMPKH();
	}

	private List<uint> ALJDPHFPODB(EFGLCGLPMEC.FFHPMIIIBDM JDEPGPMNDLF)
	{
		List<uint> list = new List<uint>();
		if (JDEPGPMNDLF == null)
		{
			return list;
		}
		foreach (uint key in JDEPGPMNDLF.FJCKKPPFOEF.Keys)
		{
			EFGLCGLPMEC.IMLCHAKHGFO(key, out var _, out var DIFPDBHBDAA);
			if (DIFPDBHBDAA != 0)
			{
				list.Add(DIFPDBHBDAA);
			}
		}
		foreach (uint key2 in JDEPGPMNDLF.DFDEDHOOLKL.Keys)
		{
			NIEGLFOPNPO nIEGLFOPNPO = Singleton<EFGLCGLPMEC>.Instance.ECNAEJFBLOH(key2);
			if (nIEGLFOPNPO != null && nIEGLFOPNPO.GCOIMLPPGIH != 0)
			{
				list.Add(nIEGLFOPNPO.GCOIMLPPGIH);
			}
		}
		return list;
	}

	public static int CPLCFENBPGG(uint CLPIBAHMDDP)
	{
		if (GFEHCIGFCBH(CLPIBAHMDDP))
		{
			if (!HGJOMHCOLPO.TryGetValue(CLPIBAHMDDP, out var value))
			{
				return 0;
			}
			return value;
		}
		if (KOIFBCNJMHK(CLPIBAHMDDP))
		{
			if (!JJLHPMKOBMP.TryGetValue(CLPIBAHMDDP, out var value2))
			{
				return 0;
			}
			return value2;
		}
		if (!GKDCHDAEGIC.TryGetValue(CLPIBAHMDDP, out var value3))
		{
			return 0;
		}
		return value3;
	}

	private void BHGNHJJOMOI()
	{
		bool flag = NEEBPPIPBBP == null;
		OGMAMEIPADH.KJKHOEOBEPE(GBNDHJNMCMF == DHNFLFDAMDG.Import);
		MKHIDAGGAKH.KJKHOEOBEPE(GBNDHJNMCMF != DHNFLFDAMDG.LackInfo);
		ABDALNLHEPI.KJKHOEOBEPE(flag);
		NBDJEHCKODH.KJKHOEOBEPE(!flag);
		LJGMIJIELDI.KJKHOEOBEPE(GBNDHJNMCMF != DHNFLFDAMDG.LoadConfirm && !flag);
		KOKLJJDIEMA.KJKHOEOBEPE(!flag);
	}

	private static void HJHOFADOCIJ(Dictionary<(uint furnitureId, uint outfitId), int> PGBOJOIBNEE, uint FCPGFIFHLFO, uint ANMNDKFBGLL, int CCFNJIAIHMB = 1)
	{
		if (CCFNJIAIHMB > 0)
		{
			(uint, uint) key = (FCPGFIFHLFO, ANMNDKFBGLL);
			PGBOJOIBNEE.TryGetValue(key, out var value);
			PGBOJOIBNEE.set_Item(key, value + CCFNJIAIHMB);
		}
	}

	private void MBFOBFIMPKH()
	{
		KKGIEIKDJBC();
		DHAAPNKKAPB();
		KLHHELEJFBG();
		HDLEOHFHKHH();
	}

	private void ADEAICEILLI()
	{
		HLPFJPFDPNB(() =>
		{
			KKGIEIKDJBC();
			DHAAPNKKAPB();
			HDLEOHFHKHH();
		});
	}

	private void EFFFCDGMGAK(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		HLPFJPFDPNB(MBFOBFIMPKH);
	}

	[CompilerGenerated]
	private void EJOMNPEOMNP()
	{
		KKGIEIKDJBC();
		DHAAPNKKAPB();
		HDLEOHFHKHH();
	}

	private bool CJNFHNHJLNK()
	{
		foreach (uint value in FJHLPONPMBJ.Values)
		{
			LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(value);
			if (dataById != null && dataById.ICHENGEAMGJ != 0)
			{
				if (dataById.CICBJAGANKJ == 0 || Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.CICBJAGANKJ, 0L) <= 0)
				{
					return false;
				}
			}
			else if (!Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(value))
			{
				return false;
			}
		}
		return true;
	}

	private string NHDLDJDEABE(uint IOFIAEPHKGL)
	{
		if (FAOAPLBLOKA.Contains(IOFIAEPHKGL))
		{
			return IOFIAEPHKGL switch
			{
				1u => HOMJKCMHFCE.OEFJKLGKDEC(802250), 
				2u => HOMJKCMHFCE.OEFJKLGKDEC(802251), 
				_ => HOMJKCMHFCE.OEFJKLGKDEC(802250), 
			};
		}
		return LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(IOFIAEPHKGL)?.LOFOELMBDBM?.EFBNCCHMFCE ?? $"Wall_{IOFIAEPHKGL}";
	}

	private void EFPCDEJJDBJ()
	{
		OGONCMDFBFN CS_0024_003C_003E8__locals12 = new OGONCMDFBFN();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.banner = new EJMCDAPHFIB(PAMDNOBOGLP.GHHMGPGKEBD());
		CS_0024_003C_003E8__locals12.banner.CEJLOKCKGEN(IHGNNBGCBKB.Furniture);
		CS_0024_003C_003E8__locals12.banner.PBKIGMIJOPD(() =>
		{
			bool flag = !CS_0024_003C_003E8__locals12.banner.LNHBGBEAHIP();
			CS_0024_003C_003E8__locals12.banner.LIGEKHLIBHL(flag);
			foreach (ELCLECKEIGP.POPDFBCHMBE item in CS_0024_003C_003E8__locals12._003C_003E4__this.BPLPBLHFKAE.Keys.ToList())
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.BPLPBLHFKAE.set_Item(item, !CS_0024_003C_003E8__locals12._003C_003E4__this.HFDFFMNHJIH(item) & flag);
			}
			CS_0024_003C_003E8__locals12._003C_003E4__this.BMPDOCBPPIH();
		});
		CS_0024_003C_003E8__locals12.banner.PFOPPBCIFEP();
		EPNDMPOHGGC.set_Item(IHGNNBGCBKB.Furniture, CS_0024_003C_003E8__locals12.banner);
	}

	private static bool LIPDIAMEBJK(uint HDJGMLMGAGK, HashSet<uint> MAFAODEEBHH, HashSet<uint> HDONMFDEONA)
	{
		if (HDJGMLMGAGK == 0)
		{
			return false;
		}
		if (MAFAODEEBHH.Contains(HDJGMLMGAGK))
		{
			return true;
		}
		IHLIMPKMAMA dataById = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(HDJGMLMGAGK);
		if (dataById != null)
		{
			return HDONMFDEONA.Contains(dataById.PAPJDGEPNMB);
		}
		return false;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GNFHEGJOLAO.KJKHOEOBEPE(JLDANEKNAAH: false);
		EAHEOGHAAMB(NEEBPPIPBBP?.FGGOFDJBDKM ?? MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.LobbySceneManager?.EEIEEAHLPLH ?? 0);
		PCPANOLKFGF();
		EFPCDEJJDBJ();
		BHGNHJJOMOI();
		JKHAINDOJOD();
		IGGEIEKDPIB();
		KKGIEIKDJBC();
		DHAAPNKKAPB();
		KLHHELEJFBG();
		HDLEOHFHKHH();
	}

	public static bool EKHJNMNELMB(uint IMBDBDFDNLH)
	{
		if (!GFEHCIGFCBH(IMBDBDFDNLH))
		{
			return KOIFBCNJMHK(IMBDBDFDNLH);
		}
		return true;
	}

	private void DHAAPNKKAPB()
	{
		if (NEEBPPIPBBP == null)
		{
			return;
		}
		HashSet<uint> hashSet = new HashSet<uint>();
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		HashSet<uint> hashSet2 = new HashSet<uint>();
		int num = 0;
		LDDJKHOEGJH.Clear();
		NNLBNPHLMAF.Clear();
		GKDCHDAEGIC.Clear();
		HGJOMHCOLPO.Clear();
		IHKNPCFBNFO.Clear();
		ENOLGPHCEKL.Clear();
		GPDKGJNAOKO gPDKGJNAOKO = new GPDKGJNAOKO();
		foreach (uint item2 in Singleton<JAFOLEPKFME>.Instance.HGCPNCBCDID)
		{
			if (NEEBPPIPBBP.FGGOFDJBDKM == 102)
			{
				continue;
			}
			gPDKGJNAOKO.KADCAENJOCG(item2);
			uint mMABGJHKGAM = gPDKGJNAOKO.MMABGJHKGAM;
			if (Singleton<ELCLECKEIGP>.Instance.JANFHEFGGPD(mMABGJHKGAM))
			{
				if (!dictionary.ContainsKey(mMABGJHKGAM))
				{
					dictionary.set_Item(mMABGJHKGAM, Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(ELCLECKEIGP.CHHIPDJJENF(mMABGJHKGAM), MDNIILLFDAD: false, 0L));
					hashSet2.Add(mMABGJHKGAM);
				}
				dictionary.get_Item(mMABGJHKGAM)--;
			}
		}
		JNJGMKLLICE jNJGMKLLICE = new JNJGMKLLICE();
		foreach (uint item3 in Singleton<JAFOLEPKFME>.Instance.AHECBGOILFI)
		{
			jNJGMKLLICE.KADCAENJOCG(item3);
			if (NEEBPPIPBBP.FGGOFDJBDKM == jNJGMKLLICE.IDCDOBMGOKG)
			{
				continue;
			}
			uint hFECNFHCGGM = jNJGMKLLICE.HFECNFHCGGM;
			if (Singleton<ELCLECKEIGP>.Instance.JANFHEFGGPD(hFECNFHCGGM))
			{
				if (!dictionary.ContainsKey(hFECNFHCGGM))
				{
					dictionary.set_Item(hFECNFHCGGM, Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(ELCLECKEIGP.CHHIPDJJENF(hFECNFHCGGM), MDNIILLFDAD: false, 0L));
					hashSet2.Add(hFECNFHCGGM);
				}
				dictionary.get_Item(hFECNFHCGGM)--;
			}
		}
		FFOKLPLMDBJ fFOKLPLMDBJ = new FFOKLPLMDBJ();
		foreach (NKONNFBHNPD item4 in Singleton<JAFOLEPKFME>.Instance.BCDLCHJEEEB)
		{
			fFOKLPLMDBJ.KADCAENJOCG(item4);
			if (NEEBPPIPBBP.FGGOFDJBDKM == fFOKLPLMDBJ.IDCDOBMGOKG)
			{
				continue;
			}
			uint hFECNFHCGGM2 = fFOKLPLMDBJ.HFECNFHCGGM;
			if (Singleton<ELCLECKEIGP>.Instance.JANFHEFGGPD(hFECNFHCGGM2))
			{
				uint kOKKEMABOMA = ELCLECKEIGP.CHHIPDJJENF(hFECNFHCGGM2);
				if (!dictionary.ContainsKey(hFECNFHCGGM2))
				{
					dictionary.set_Item(hFECNFHCGGM2, Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(kOKKEMABOMA, MDNIILLFDAD: false, 0L));
					hashSet2.Add(hFECNFHCGGM2);
				}
				dictionary.get_Item(hFECNFHCGGM2)--;
			}
		}
		Singleton<ELCLECKEIGP>.Instance.GOKDOHAMPCK(dictionary, hashSet2, NEEBPPIPBBP.FGGOFDJBDKM);
		FJHLPONPMBJ.Clear();
		PFEKMFFIDPP.Clear();
		foreach (uint item5 in NEEBPPIPBBP.IMHANJHHIII)
		{
			if (!hashSet.Add(item5))
			{
				continue;
			}
			JNJGMKLLICE jNJGMKLLICE2 = new JNJGMKLLICE();
			jNJGMKLLICE2.KADCAENJOCG(item5);
			uint hFECNFHCGGM3 = jNJGMKLLICE2.HFECNFHCGGM;
			if (!Singleton<ELCLECKEIGP>.Instance.JANFHEFGGPD(hFECNFHCGGM3))
			{
				continue;
			}
			uint hGDCIDANMCL = jNJGMKLLICE2.HGDCIDANMCL;
			if (hGDCIDANMCL != 0)
			{
				uint key = ELCLECKEIGP.BNFCCKMOAOF(hGDCIDANMCL);
				FJHLPONPMBJ.set_Item(hFECNFHCGGM3, hGDCIDANMCL);
				if (!LIFNHNLELAI.ContainsKey(ELCLECKEIGP.POPDFBCHMBE.HandMade) || LIFNHNLELAI.get_Item(ELCLECKEIGP.POPDFBCHMBE.HandMade) == null)
				{
					LIFNHNLELAI.set_Item(ELCLECKEIGP.POPDFBCHMBE.HandMade, (object)new List<uint>());
				}
				(LIFNHNLELAI.get_Item(ELCLECKEIGP.POPDFBCHMBE.HandMade) as List<uint>)?.Add(item5);
				if (!dictionary.ContainsKey(hFECNFHCGGM3))
				{
					dictionary.set_Item(hFECNFHCGGM3, Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(ELCLECKEIGP.CHHIPDJJENF(hFECNFHCGGM3), MDNIILLFDAD: false, 0L));
				}
				GKDCHDAEGIC.set_Item(item5, (dictionary.get_Item(hFECNFHCGGM3)-- > 0) ? 1 : 0);
				if (hashSet2.Contains(hFECNFHCGGM3) && GKDCHDAEGIC.get_Item(item5) <= 0)
				{
					KLEPKDPFIAB = true;
				}
				if (!LDDJKHOEGJH.ContainsKey(key))
				{
					LDDJKHOEGJH.set_Item(key, new Dictionary<uint, List<uint>>());
				}
				if (!LDDJKHOEGJH.get_Item(key).ContainsKey(hFECNFHCGGM3))
				{
					LDDJKHOEGJH.get_Item(key).set_Item(hFECNFHCGGM3, new List<uint>());
				}
				LDDJKHOEGJH.get_Item(key).get_Item(hFECNFHCGGM3).Add(item5);
				num++;
			}
		}
		foreach (FFOKLPLMDBJ item6 in NEEBPPIPBBP.LBBCJLGNJKI)
		{
			uint hFECNFHCGGM4 = item6.HFECNFHCGGM;
			if (!Singleton<ELCLECKEIGP>.Instance.JANFHEFGGPD(hFECNFHCGGM4))
			{
				continue;
			}
			uint hGDCIDANMCL2 = item6.HGDCIDANMCL;
			if (hGDCIDANMCL2 != 0)
			{
				FJHLPONPMBJ.set_Item(hFECNFHCGGM4, hGDCIDANMCL2);
				if (!LIFNHNLELAI.ContainsKey(ELCLECKEIGP.POPDFBCHMBE.HandMade) || LIFNHNLELAI.get_Item(ELCLECKEIGP.POPDFBCHMBE.HandMade) == null)
				{
					LIFNHNLELAI.set_Item(ELCLECKEIGP.POPDFBCHMBE.HandMade, (object)new List<uint>());
				}
				ENOLGPHCEKL.Add(hFECNFHCGGM4);
				(LIFNHNLELAI.get_Item(ELCLECKEIGP.POPDFBCHMBE.HandMade) as List<uint>)?.Add(hFECNFHCGGM4);
				int num2 = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(ELCLECKEIGP.CHHIPDJJENF(hFECNFHCGGM4), MDNIILLFDAD: false, 0L);
				if (!dictionary.ContainsKey(hFECNFHCGGM4))
				{
					dictionary.set_Item(hFECNFHCGGM4, num2);
				}
				if (!JJLHPMKOBMP.ContainsKey(hFECNFHCGGM4))
				{
					JJLHPMKOBMP.set_Item(hFECNFHCGGM4, dictionary.get_Item(hFECNFHCGGM4));
				}
				dictionary.get_Item(hFECNFHCGGM4)--;
				_ = 0;
				if (JJLHPMKOBMP.get_Item(hFECNFHCGGM4) <= 0 && num2 > 0)
				{
					KLEPKDPFIAB = true;
				}
			}
		}
		int num3 = 0;
		hashSet.Clear();
		foreach (uint item7 in NEEBPPIPBBP.MHLHGOEICBH)
		{
			if (!hashSet.Add(item7))
			{
				continue;
			}
			GPDKGJNAOKO gPDKGJNAOKO2 = new GPDKGJNAOKO();
			gPDKGJNAOKO2.KADCAENJOCG(item7);
			uint mMABGJHKGAM2 = gPDKGJNAOKO2.MMABGJHKGAM;
			if (Singleton<ELCLECKEIGP>.Instance.JANFHEFGGPD(mMABGJHKGAM2))
			{
				if (!LIFNHNLELAI.ContainsKey(ELCLECKEIGP.POPDFBCHMBE.Exhibition) || LIFNHNLELAI.get_Item(ELCLECKEIGP.POPDFBCHMBE.Exhibition) == null)
				{
					LIFNHNLELAI.set_Item(ELCLECKEIGP.POPDFBCHMBE.Exhibition, (object)new List<(uint, NPEENCDBOJC)>());
				}
				(LIFNHNLELAI.get_Item(ELCLECKEIGP.POPDFBCHMBE.Exhibition) as List<(uint, NPEENCDBOJC)>)?.Add((item7, NPEENCDBOJC.Exhibition));
				if (!dictionary.ContainsKey(mMABGJHKGAM2))
				{
					dictionary.set_Item(mMABGJHKGAM2, Singleton<OCOKBDONLOK>.Instance.AHFJGHKCOEB(mMABGJHKGAM2)?.MPHHMBBAMOB ?? 0);
				}
				GKDCHDAEGIC.set_Item(item7, (dictionary.get_Item(mMABGJHKGAM2)-- > 0) ? 1 : 0);
				if (hashSet2.Contains(mMABGJHKGAM2) && GKDCHDAEGIC.get_Item(item7) <= 0)
				{
					KLEPKDPFIAB = true;
				}
				if (!NNLBNPHLMAF.ContainsKey(NEEBPPIPBBP.FGGOFDJBDKM))
				{
					NNLBNPHLMAF.set_Item(NEEBPPIPBBP.FGGOFDJBDKM, new Dictionary<uint, List<uint>>());
				}
				if (!NNLBNPHLMAF.get_Item(NEEBPPIPBBP.FGGOFDJBDKM).ContainsKey(mMABGJHKGAM2))
				{
					NNLBNPHLMAF.get_Item(NEEBPPIPBBP.FGGOFDJBDKM).set_Item(mMABGJHKGAM2, new List<uint>());
				}
				NNLBNPHLMAF.get_Item(NEEBPPIPBBP.FGGOFDJBDKM).get_Item(mMABGJHKGAM2).Add(item7);
				num++;
				num3++;
			}
		}
		if (NEEBPPIPBBP.OHALKMECEIG != 0 && Singleton<ELCLECKEIGP>.Instance.OFCNDAGGDOK(NEEBPPIPBBP.OHALKMECEIG) && NEEBPPIPBBP.FGGOFDJBDKM == 102)
		{
			if (!LIFNHNLELAI.ContainsKey(ELCLECKEIGP.POPDFBCHMBE.Exhibition) || LIFNHNLELAI.get_Item(ELCLECKEIGP.POPDFBCHMBE.Exhibition) == null)
			{
				LIFNHNLELAI.set_Item(ELCLECKEIGP.POPDFBCHMBE.Exhibition, (object)new List<(uint, NPEENCDBOJC)>());
			}
			(LIFNHNLELAI.get_Item(ELCLECKEIGP.POPDFBCHMBE.Exhibition) as List<(uint, NPEENCDBOJC)>)?.Add((NEEBPPIPBBP.OHALKMECEIG, NPEENCDBOJC.Wallpaper));
			num++;
			num3++;
		}
		JCCJMCPEJJL.Clear();
		FAOAPLBLOKA.Clear();
		BMILKKPIFKH.Clear();
		IINIAHALMEB.Clear();
		if (NEEBPPIPBBP.KMFOCDIFOHK.Count > 0)
		{
			int num4 = 0;
			foreach (KeyValuePair<uint, BMCDGBPFMNH> item8 in NEEBPPIPBBP.KMFOCDIFOHK)
			{
				uint num5 = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(item8.Key)?.ONFNKGIOIAH ?? 0;
				int num6 = item8.Value.KCAMJGOCJMB.Count + item8.Value.JHPOKIEFDAF.Count;
				if (num5 != 0 && num6 > 0)
				{
					JCCJMCPEJJL.Add(num5);
				}
				num4 += num6;
				if (num6 <= 0)
				{
					continue;
				}
				List<uint> list = new List<uint>(num6);
				foreach (uint item9 in item8.Value.KCAMJGOCJMB)
				{
					list.Add(CKGOHEAIACG.POALKEHOKEK(item9));
				}
				foreach (uint value5 in item8.Value.JHPOKIEFDAF.Values)
				{
					list.Add(CKGOHEAIACG.POALKEHOKEK(value5));
				}
				IINIAHALMEB.set_Item(item8.Key, KFDAMLOPPGN(list, DFCFBLLHIKL));
			}
			num += num4;
		}
		if (NEEBPPIPBBP.EBFPFMFPMDH.Count > 0)
		{
			int num7 = 0;
			foreach (KeyValuePair<uint, EFGLCGLPMEC.FFHPMIIIBDM> item10 in NEEBPPIPBBP.EBFPFMFPMDH)
			{
				List<uint> list2 = ALJDPHFPODB(item10.Value);
				if (list2.Count > 0)
				{
					uint num8 = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(item10.Key)?.ONFNKGIOIAH ?? 0;
					if (num8 != 0)
					{
						JCCJMCPEJJL.Add(num8);
					}
					num7 += list2.Count;
					IINIAHALMEB.set_Item(item10.Key, KFDAMLOPPGN(list2, DFCFBLLHIKL));
				}
			}
			num += num7;
		}
		Dictionary<uint, List<uint>> dictionary2 = new Dictionary<uint, List<uint>>();
		foreach (HGOCGFLJGEH value6 in NEEBPPIPBBP.GGGHOKDEJJO.Values)
		{
			if (ADAKOBINLBB(value6) && value6.NOBEINPNNLE != 0)
			{
				if (!dictionary2.TryGetValue(value6.IOFIAEPHKGL, out var value))
				{
					value = new List<uint>();
					dictionary2.set_Item(value6.IOFIAEPHKGL, value);
				}
				value.Add(value6.NOBEINPNNLE);
			}
		}
		foreach (KeyValuePair<uint, List<uint>> item11 in dictionary2)
		{
			FAOAPLBLOKA.Add(item11.Key);
			num += item11.Value.Count;
			IINIAHALMEB.set_Item(item11.Key, KFDAMLOPPGN(item11.Value, DFCFBLLHIKL));
		}
		JAMGMHFMBOO.Clear();
		foreach (KeyValuePair<uint, List<uint>> item12 in NEEBPPIPBBP.LOFPEPGMJJM)
		{
			uint key2 = item12.Key;
			List<uint> value2 = item12.Value;
			DFAMFLNIKOJ dataById = LKPKEOCIFAI.GIEJBFOJPGA.GetDataById(key2);
			if (dataById == null || LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById.ONFNKGIOIAH) == null)
			{
				continue;
			}
			foreach (uint item13 in value2)
			{
				if (Singleton<ELCLECKEIGP>.Instance.GJGGPFAEFHD(item13))
				{
					if (!LIFNHNLELAI.ContainsKey(ELCLECKEIGP.POPDFBCHMBE.Photo) || LIFNHNLELAI.get_Item(ELCLECKEIGP.POPDFBCHMBE.Photo) == null)
					{
						LIFNHNLELAI.set_Item(ELCLECKEIGP.POPDFBCHMBE.Photo, (object)new List<uint>());
					}
					(LIFNHNLELAI.get_Item(ELCLECKEIGP.POPDFBCHMBE.Photo) as List<uint>)?.Add(item13);
					num++;
					JAMGMHFMBOO.set_Item(item13, key2);
				}
			}
		}
		foreach (KeyValuePair<uint, uint> item14 in NEEBPPIPBBP.OJBGBCFGBAJ)
		{
			uint key3 = item14.Key;
			uint value3 = item14.Value;
			ELCLECKEIGP.BNFCCKMOAOF(key3);
			if (HOMJKCMHFCE.LCKCNCHCODK(value3, HOMJKCMHFCE.AMIMOHLAOML.LobbyOutfit) && (value3 == 0 || LKPKEOCIFAI.HENHKMNDKJH.GetDataById(value3) != null))
			{
				HJHOFADOCIJ(HMPGFOPFGGP(), key3, value3);
				num++;
			}
		}
		if (FJHLPONPMBJ.Count > 0)
		{
			foreach (uint value7 in FJHLPONPMBJ.Values)
			{
				if (value7 != 0 && LKPKEOCIFAI.AKFPNKIJMND.GetDataById(value7) != null && !Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(value7))
				{
					ELCLECKEIGP.BNFCCKMOAOF(value7);
					HJHOFADOCIJ(HMPGFOPFGGP(), value7, 0u);
				}
			}
		}
		HashSet<uint> hashSet3 = new HashSet<uint>();
		foreach (uint value8 in JAMGMHFMBOO.Values)
		{
			if (hashSet3.Add(value8))
			{
				uint num9 = ELCLECKEIGP.LDCIGPIBDKF(value8);
				if (!Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(num9) && LKPKEOCIFAI.AKFPNKIJMND.GetDataById(num9) != null)
				{
					HJHOFADOCIJ(HMPGFOPFGGP(), num9, 0u);
				}
			}
		}
		if (num3 > 0 && !Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(10211u) && LKPKEOCIFAI.AKFPNKIJMND.GetDataById(10211L) != null)
		{
			HJHOFADOCIJ(HMPGFOPFGGP(), 10211u, 0u);
		}
		foreach (uint item15 in JCCJMCPEJJL)
		{
			if (!Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(item15) && LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item15) != null)
			{
				HJHOFADOCIJ(HMPGFOPFGGP(), item15, 0u);
			}
		}
		if (NEEBPPIPBBP.GABEAFDKDCP != 0)
		{
			HJHOFADOCIJ(HMPGFOPFGGP(), 4294967294u, NEEBPPIPBBP.GABEAFDKDCP);
		}
		bool kLEPKDPFIAB = KLEPKDPFIAB;
		if (NEEBPPIPBBP.GGGHOKDEJJO.Count > 0)
		{
			foreach (HGOCGFLJGEH value9 in NEEBPPIPBBP.GGGHOKDEJJO.Values)
			{
				if (value9.DIFPDBHBDAA != 0)
				{
					uint dIFPDBHBDAA = value9.DIFPDBHBDAA;
					if (value9.MDCJADGDMAD != 0 && NEEBPPIPBBP.GGGHOKDEJJO.TryGetValue(value9.MDCJADGDMAD, out var value4) && value4.FCPGFIFHLFO != 0)
					{
						PFEKMFFIDPP.set_Item(dIFPDBHBDAA, value4.FCPGFIFHLFO);
					}
					IHKNPCFBNFO.Add(dIFPDBHBDAA);
					if (!LIFNHNLELAI.ContainsKey(ELCLECKEIGP.POPDFBCHMBE.HandMade) || LIFNHNLELAI.get_Item(ELCLECKEIGP.POPDFBCHMBE.HandMade) == null)
					{
						LIFNHNLELAI.set_Item(ELCLECKEIGP.POPDFBCHMBE.HandMade, (object)new List<uint>());
					}
					(LIFNHNLELAI.get_Item(ELCLECKEIGP.POPDFBCHMBE.HandMade) as List<uint>)?.Add(dIFPDBHBDAA);
					int num10 = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(ELCLECKEIGP.CHHIPDJJENF(dIFPDBHBDAA), MDNIILLFDAD: false, 0L);
					if (!dictionary.ContainsKey(dIFPDBHBDAA))
					{
						dictionary.set_Item(dIFPDBHBDAA, num10);
					}
					if (!HGJOMHCOLPO.ContainsKey(dIFPDBHBDAA))
					{
						HGJOMHCOLPO.set_Item(dIFPDBHBDAA, dictionary.get_Item(dIFPDBHBDAA));
					}
					dictionary.get_Item(dIFPDBHBDAA)--;
					_ = 0;
					if (HGJOMHCOLPO.get_Item(dIFPDBHBDAA) <= 0 && num10 > 0)
					{
						KLEPKDPFIAB = true;
					}
				}
				else
				{
					uint fCPGFIFHLFO = value9.FCPGFIFHLFO;
					if (fCPGFIFHLFO != 0 && LKPKEOCIFAI.AKFPNKIJMND.GetDataById(fCPGFIFHLFO) != null)
					{
						HJHOFADOCIJ(HMPGFOPFGGP(), fCPGFIFHLFO, value9.ANMNDKFBGLL);
					}
				}
			}
		}
		if (IFJAPFKFFPI.Count > 0)
		{
			foreach (uint item16 in HGJOMHCOLPO.Keys.ToList())
			{
				uint item = AHCLGAMHKIG(item16);
				if (IFJAPFKFFPI.Contains(item))
				{
					HGJOMHCOLPO.set_Item(item16, 1);
				}
			}
			if (KLEPKDPFIAB && !kLEPKDPFIAB)
			{
				KLEPKDPFIAB = false;
				foreach (uint key4 in HGJOMHCOLPO.Keys)
				{
					if (HGJOMHCOLPO.get_Item(key4) <= 0)
					{
						uint num11 = AHCLGAMHKIG(key4);
						if (!IFJAPFKFFPI.Contains(num11) && Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(ELCLECKEIGP.CHHIPDJJENF(num11), MDNIILLFDAD: false, 0L) > 0)
						{
							KLEPKDPFIAB = true;
							break;
						}
					}
				}
			}
		}
		DNPFDHHCHKO = false;
		foreach (ELCLECKEIGP.POPDFBCHMBE item17 in BPLPBLHFKAE.Keys.ToList())
		{
			if (HFDFFMNHJIH(item17))
			{
				BPLPBLHFKAE.set_Item(item17, false);
			}
		}
	}

	private void JKHAINDOJOD()
	{
		HMBBFGPLCBP.onValueChanged.AddListener((string EFBNCCHMFCE) =>
		{
			GNDFPJKMCKC.KJKHOEOBEPE(!MFOJJCADFLK.FNGCCMMKDEK(EFBNCCHMFCE));
		});
		string systemCopyBuffer = GUIUtility.systemCopyBuffer;
		if (!MFOJJCADFLK.FNGCCMMKDEK(systemCopyBuffer) && systemCopyBuffer.StartsWith("LSR:"))
		{
			HMBBFGPLCBP.text = systemCopyBuffer;
		}
	}

	private void PDHDGIFLLML(Dictionary<uint, bool> GEOPPFDDNEO)
	{
		foreach (KeyValuePair<uint, bool> item in GEOPPFDDNEO)
		{
			OPFMOHFMABO.set_Item(item.Key, item.Value);
		}
		if (EPNDMPOHGGC.TryGetValue(IHGNNBGCBKB.Furniture, out var value))
		{
			value.HAHPHHABMLP(BPLPBLHFKAE);
		}
		BMPDOCBPPIH();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		KMBKAPCDOMO();
		HMBBFGPLCBP.onValueChanged.RemoveAllListeners();
		BJPBFFOJCIN();
		foreach (EJMCDAPHFIB value in EPNDMPOHGGC.Values)
		{
			value.MHEEICBDOEE();
		}
		EPNDMPOHGGC.Clear();
		IFJAPFKFFPI.Clear();
		if (LDEMFKCMHEL)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyEditProjectManagementDialog);
		}
	}

	[CompilerGenerated]
	private void LCBHJEIPEHG(GameObject BPHHALPPCME)
	{
		HCNHCLENAKF.GOMHPELPKNL gOMHPELPKNL = default;
		gOMHPELPKNL.NCKJEFLCKJB = (LobbyHelper.OKCKBGDBJJG() ? HCNHCLENAKF.JJCEHMGKPAD.WaitSave : HCNHCLENAKF.JJCEHMGKPAD.WaitSaveOutOfLobby);
		gOMHPELPKNL.FLGFNLOGMDP = PLAJKKHEAJN();
		gOMHPELPKNL.ENCPFIOCOPG = NKMANGCKLDA;
		gOMHPELPKNL.IDCDOBMGOKG = gOMHPELPKNL.FLGFNLOGMDP?.FGGOFDJBDKM ?? 0;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyEditProjectManagementDialog, gOMHPELPKNL);
	}

	public static bool GFEHCIGFCBH(uint IMBDBDFDNLH)
	{
		return IHKNPCFBNFO.Contains(IMBDBDFDNLH);
	}

	public static bool NCAAAHHOJFC(uint DIFPDBHBDAA, out uint FCPGFIFHLFO)
	{
		return FJHLPONPMBJ.TryGetValue(DIFPDBHBDAA, out FCPGFIFHLFO);
	}

	private ELCLECKEIGP.JNGBJHABHNP PLAJKKHEAJN(bool GJHHNKLGCKE = false)
	{
		JAHMONHONGB CS_0024_003C_003E8__locals52 = new JAHMONHONGB();
		CS_0024_003C_003E8__locals52.result = new ELCLECKEIGP.JNGBJHABHNP();
		if (NEEBPPIPBBP == null)
		{
			LoggerHelper.Error("没有有效分享码数据");
			return CS_0024_003C_003E8__locals52.result;
		}
		List<uint> list = NEEBPPIPBBP.LOFPEPGMJJM.Keys.ToList();
		List<uint> list2 = NEEBPPIPBBP.KMFOCDIFOHK.Keys.ToList();
		List<uint> list3 = NEEBPPIPBBP.EBFPFMFPMDH.Keys.ToList();
		CS_0024_003C_003E8__locals52.result.DLENGHKMLKF = NEEBPPIPBBP.DLENGHKMLKF;
		CS_0024_003C_003E8__locals52.result.FGGOFDJBDKM = NEEBPPIPBBP.FGGOFDJBDKM;
		CS_0024_003C_003E8__locals52.result.LOFOELMBDBM = MCLHKOAIHKL;
		CS_0024_003C_003E8__locals52.result.OHALKMECEIG = NEEBPPIPBBP.OHALKMECEIG;
		CS_0024_003C_003E8__locals52.result.EFKPCFMGLBF = NEEBPPIPBBP.EFKPCFMGLBF;
		CS_0024_003C_003E8__locals52.result.GABEAFDKDCP = NEEBPPIPBBP.GABEAFDKDCP;
		foreach (KeyValuePair<uint, HGOCGFLJGEH> item3 in NEEBPPIPBBP.GGGHOKDEJJO)
		{
			CS_0024_003C_003E8__locals52.result.GGGHOKDEJJO.set_Item(item3.Key, item3.Value.MIAONEDPMMA());
		}
		if (CS_0024_003C_003E8__locals52.result.OHALKMECEIG == 0 && Singleton<JAFOLEPKFME>.Instance.OPLJIBBDCDE != 0)
		{
			CS_0024_003C_003E8__locals52.result.OHALKMECEIG = Singleton<JAFOLEPKFME>.Instance.OPLJIBBDCDE;
		}
		if (CS_0024_003C_003E8__locals52.result.EFKPCFMGLBF == 0 && Singleton<JAFOLEPKFME>.Instance.MFBBLNDDNGC != 0)
		{
			CS_0024_003C_003E8__locals52.result.EFKPCFMGLBF = Singleton<JAFOLEPKFME>.Instance.MFBBLNDDNGC;
		}
		List<uint> list4 = new List<uint>();
		List<uint> list5 = new List<uint>();
		foreach (KeyValuePair<ELCLECKEIGP.POPDFBCHMBE, bool> item4 in BPLPBLHFKAE)
		{
			ELCLECKEIGP.POPDFBCHMBE key = item4.Key;
			if (!item4.Value || !LIFNHNLELAI.TryGetValue(key, out var value) || value == null)
			{
				continue;
			}
			switch (key)
			{
			case ELCLECKEIGP.POPDFBCHMBE.HandMade:
				foreach (uint item5 in (List<uint>)value)
				{
					if (GFEHCIGFCBH(item5))
					{
						uint num = AHCLGAMHKIG(item5);
						if (CPLCFENBPGG(item5) > 0)
						{
							continue;
						}
						foreach (KeyValuePair<uint, HGOCGFLJGEH> item6 in CS_0024_003C_003E8__locals52.result.GGGHOKDEJJO)
						{
							if (item6.Value.DIFPDBHBDAA == num)
							{
								list4.Add(item6.Key);
							}
						}
					}
					else if (KOIFBCNJMHK(item5))
					{
						uint num2 = LCEHHEKEEDI(item5);
						if (!GJHHNKLGCKE || CPLCFENBPGG(num2) > 0)
						{
							CS_0024_003C_003E8__locals52.result.IMHANJHHIII.Add(num2);
						}
					}
					else if (!GJHHNKLGCKE || CPLCFENBPGG(item5) > 0)
					{
						CS_0024_003C_003E8__locals52.result.IMHANJHHIII.Add(item5);
					}
				}
				break;
			case ELCLECKEIGP.POPDFBCHMBE.Exhibition:
				foreach (var item7 in (List<(uint, NPEENCDBOJC)>)value)
				{
					if (item7.Item2 == NPEENCDBOJC.Exhibition)
					{
						if (!GJHHNKLGCKE || CPLCFENBPGG(item7.Item1) > 0)
						{
							CS_0024_003C_003E8__locals52.result.MHLHGOEICBH.Add(item7.Item1);
						}
					}
					else if (item7.Item2 == NPEENCDBOJC.Wallpaper)
					{
						CS_0024_003C_003E8__locals52.result.OHALKMECEIG = item7.Item1;
					}
				}
				break;
			case ELCLECKEIGP.POPDFBCHMBE.Photo:
				foreach (uint item8 in (List<uint>)value)
				{
					if (!JAMGMHFMBOO.TryGetValue(item8, out var value2) || !Singleton<JOLLHDEEDJL>.Instance.HOGPHLBEOEC(item8))
					{
						continue;
					}
					uint fCPGFIFHLFO = ELCLECKEIGP.LDCIGPIBDKF(value2);
					if (!GJHHNKLGCKE || Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(fCPGFIFHLFO))
					{
						if (!CS_0024_003C_003E8__locals52.result.LOFPEPGMJJM.ContainsKey(value2))
						{
							CS_0024_003C_003E8__locals52.result.LOFPEPGMJJM.Add(value2, new List<uint>());
						}
						CS_0024_003C_003E8__locals52.result.LOFPEPGMJJM.get_Item(value2).Add(item8);
					}
				}
				break;
			case ELCLECKEIGP.POPDFBCHMBE.Furniture:
			{
				HashSet<uint> hashSet = new HashSet<uint>();
				foreach (KeyValuePair<(uint, uint), int> item9 in (Dictionary<(uint, uint), int>)value)
				{
					uint item = item9.Key.Item1;
					uint item2 = item9.Key.Item2;
					if (item == 4294967294u)
					{
						continue;
					}
					LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item);
					if (dataById == null)
					{
						if (!hashSet.Add(item))
						{
							continue;
						}
						foreach (KeyValuePair<uint, HGOCGFLJGEH> item10 in CS_0024_003C_003E8__locals52.result.GGGHOKDEJJO)
						{
							if (item10.Value.FCPGFIFHLFO == item)
							{
								list4.Add(item10.Key);
							}
						}
					}
					else if (dataById.ICHENGEAMGJ != 0)
					{
						if (dataById.CICBJAGANKJ == 0 || Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.CICBJAGANKJ, 0L) <= 0)
						{
							if (!hashSet.Add(item))
							{
								continue;
							}
							foreach (KeyValuePair<uint, HGOCGFLJGEH> item11 in CS_0024_003C_003E8__locals52.result.GGGHOKDEJJO)
							{
								if (item11.Value.FCPGFIFHLFO == item)
								{
									list4.Add(item11.Key);
								}
							}
						}
						else
						{
							if (!GJHHNKLGCKE || Singleton<ELCLECKEIGP>.Instance.FKJLAPLIIHM(item2))
							{
								continue;
							}
							foreach (KeyValuePair<uint, HGOCGFLJGEH> item12 in CS_0024_003C_003E8__locals52.result.GGGHOKDEJJO)
							{
								if (item12.Value.FCPGFIFHLFO == item && item12.Value.ANMNDKFBGLL == item2)
								{
									list4.Add(item12.Key);
								}
							}
						}
					}
					else if (!GJHHNKLGCKE || (Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(item) && Singleton<ELCLECKEIGP>.Instance.FKJLAPLIIHM(item2)))
					{
						CS_0024_003C_003E8__locals52.result.OJBGBCFGBAJ.set_Item(item, item2);
					}
				}
				break;
			}
			}
		}
		bool flag = BPLPBLHFKAE.TryGetValue(ELCLECKEIGP.POPDFBCHMBE.HandMade, out var value3) & value3;
		bool flag2 = BPLPBLHFKAE.TryGetValue(ELCLECKEIGP.POPDFBCHMBE.Furniture, out var value4) & value4;
		foreach (KeyValuePair<uint, HGOCGFLJGEH> item13 in CS_0024_003C_003E8__locals52.result.GGGHOKDEJJO)
		{
			HGOCGFLJGEH value5 = item13.Value;
			if (ADAKOBINLBB(value5))
			{
				if (OPFMOHFMABO.TryGetValue(value5.IOFIAEPHKGL, out var value6) && !value6)
				{
					list5.Add(item13.Key);
				}
			}
			else if (value5.DIFPDBHBDAA != 0)
			{
				if (!flag)
				{
					list5.Add(item13.Key);
				}
			}
			else if (value5.FCPGFIFHLFO != 0 && !flag2)
			{
				list5.Add(item13.Key);
			}
		}
		if (GJHHNKLGCKE)
		{
			foreach (uint item14 in list4)
			{
				CS_0024_003C_003E8__locals52.result.GGGHOKDEJJO.Remove(item14);
			}
		}
		foreach (uint item15 in list5)
		{
			CS_0024_003C_003E8__locals52.result.GGGHOKDEJJO.Remove(item15);
		}
		foreach (KeyValuePair<uint, bool> item16 in OPFMOHFMABO)
		{
			if (!item16.Value || !NEEBPPIPBBP.KMFOCDIFOHK.TryGetValue(item16.Key, out var value7) || value7.KCAMJGOCJMB.Count + value7.JHPOKIEFDAF.Count <= 0)
			{
				continue;
			}
			uint num3 = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(item16.Key)?.ONFNKGIOIAH ?? 0;
			HashSet<uint> hashSet2 = new HashSet<uint>();
			HashSet<uint> hashSet3 = new HashSet<uint>();
			if (GJHHNKLGCKE)
			{
				if ((num3 != 0 && !Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(num3)) || !IINIAHALMEB.TryGetValue(item16.Key, out List<(uint, int, int, bool)> value8))
				{
					continue;
				}
				foreach (var item17 in value8.ToList())
				{
					if (item17.Item3 < item17.Item2)
					{
						if (item17.Item4)
						{
							hashSet2.Add(item17.Item1);
						}
						else
						{
							hashSet3.Add(item17.Item1);
						}
					}
				}
			}
			BMCDGBPFMNH bMCDGBPFMNH = new BMCDGBPFMNH(value7);
			if (hashSet2.Count > 0 || hashSet3.Count > 0)
			{
				MapField<uint, uint> mapField = new MapField<uint, uint>();
				foreach (KeyValuePair<uint, uint> item18 in bMCDGBPFMNH.JHPOKIEFDAF)
				{
					ushort num4 = CKGOHEAIACG.POALKEHOKEK(item18.Value);
					if (!hashSet2.Contains(num4))
					{
						IHLIMPKMAMA dataById2 = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(num4);
						if (dataById2 == null || !hashSet3.Contains(dataById2.PAPJDGEPNMB))
						{
							mapField[item18.Key] = item18.Value;
						}
					}
				}
				bMCDGBPFMNH.JHPOKIEFDAF.Clear();
				foreach (KeyValuePair<uint, uint> item19 in mapField)
				{
					bMCDGBPFMNH.JHPOKIEFDAF[item19.Key] = item19.Value;
				}
				foreach (uint item20 in bMCDGBPFMNH.KCAMJGOCJMB.ToList())
				{
					ushort num5 = CKGOHEAIACG.POALKEHOKEK(item20);
					if (hashSet2.Contains(num5))
					{
						bMCDGBPFMNH.KCAMJGOCJMB.Remove(item20);
						continue;
					}
					IHLIMPKMAMA dataById3 = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(num5);
					if (dataById3 != null && hashSet3.Contains(dataById3.PAPJDGEPNMB))
					{
						bMCDGBPFMNH.KCAMJGOCJMB.Remove(item20);
					}
				}
			}
			CS_0024_003C_003E8__locals52.result.KMFOCDIFOHK.set_Item(item16.Key, bMCDGBPFMNH);
		}
		foreach (KeyValuePair<uint, bool> item21 in OPFMOHFMABO)
		{
			if (!item21.Value || !NEEBPPIPBBP.EBFPFMFPMDH.TryGetValue(item21.Key, out var value9) || value9.FJCKKPPFOEF.Count + value9.DFDEDHOOLKL.Count <= 0)
			{
				continue;
			}
			uint num6 = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(item21.Key)?.ONFNKGIOIAH ?? 0;
			if (!GJHHNKLGCKE || num6 == 0 || Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(num6))
			{
				HashSet<uint> mAFAODEEBHH = new HashSet<uint>();
				HashSet<uint> hDONMFDEONA = new HashSet<uint>();
				if (GJHHNKLGCKE)
				{
					FDENEGNKKKE(item21.Key, mAFAODEEBHH, hDONMFDEONA);
				}
				EFGLCGLPMEC.FFHPMIIIBDM fFHPMIIIBDM = new EFGLCGLPMEC.FFHPMIIIBDM(value9);
				DAOIDKCOFHH(fFHPMIIIBDM, mAFAODEEBHH, hDONMFDEONA);
				CS_0024_003C_003E8__locals52.result.EBFPFMFPMDH.set_Item(item21.Key, fFHPMIIIBDM);
			}
		}
		if (GJHHNKLGCKE)
		{
			Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
			foreach (HGOCGFLJGEH value14 in CS_0024_003C_003E8__locals52.result.GGGHOKDEJJO.Values)
			{
				if (ADAKOBINLBB(value14) && value14.NOBEINPNNLE != 0)
				{
					IHLIMPKMAMA dataById4 = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(value14.NOBEINPNNLE);
					if (dataById4 != null && CKGOHEAIACG.FFFFOCIJAFN(dataById4.PAPJDGEPNMB) && (dataById4.PAPJDGEPNMB != 2 || dataById4.IGODHGLMPKI > 1))
					{
						dictionary.TryGetValue(value14.NOBEINPNNLE, out var value10);
						dictionary.set_Item(value14.NOBEINPNNLE, value10 + 1);
					}
				}
			}
			HashSet<uint> hashSet4 = new HashSet<uint>();
			foreach (KeyValuePair<uint, int> item22 in dictionary)
			{
				if (DFCFBLLHIKL(item22.Key) < item22.Value)
				{
					hashSet4.Add(item22.Key);
				}
			}
			if (hashSet4.Count > 0)
			{
				List<uint> list6 = new List<uint>();
				foreach (KeyValuePair<uint, HGOCGFLJGEH> item23 in CS_0024_003C_003E8__locals52.result.GGGHOKDEJJO)
				{
					HGOCGFLJGEH value11 = item23.Value;
					if (ADAKOBINLBB(value11) && hashSet4.Contains(value11.NOBEINPNNLE))
					{
						list6.Add(item23.Key);
					}
				}
				foreach (uint item24 in list6)
				{
					CS_0024_003C_003E8__locals52.result.GGGHOKDEJJO.Remove(item24);
				}
			}
		}
		foreach (uint item25 in list)
		{
			if (!CS_0024_003C_003E8__locals52.result.LOFPEPGMJJM.ContainsKey(item25))
			{
				uint fCPGFIFHLFO2 = ELCLECKEIGP.LDCIGPIBDKF(item25);
				if (!GJHHNKLGCKE || Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(fCPGFIFHLFO2))
				{
					CS_0024_003C_003E8__locals52.result.LOFPEPGMJJM.set_Item(item25, new List<uint>());
				}
			}
		}
		foreach (uint item26 in list2)
		{
			if (!CS_0024_003C_003E8__locals52.result.KMFOCDIFOHK.ContainsKey(item26))
			{
				uint num7 = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(item26)?.ONFNKGIOIAH ?? 0;
				if (!GJHHNKLGCKE || num7 == 0 || Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(num7))
				{
					CS_0024_003C_003E8__locals52.result.KMFOCDIFOHK.set_Item(item26, new BMCDGBPFMNH());
				}
			}
		}
		foreach (uint item27 in list3)
		{
			if (!CS_0024_003C_003E8__locals52.result.EBFPFMFPMDH.ContainsKey(item27))
			{
				uint num8 = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(item27)?.ONFNKGIOIAH ?? 0;
				if (!GJHHNKLGCKE || num8 == 0 || Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(num8))
				{
					CS_0024_003C_003E8__locals52.result.EBFPFMFPMDH.set_Item(item27, new EFGLCGLPMEC.FFHPMIIIBDM());
				}
			}
		}
		if (CS_0024_003C_003E8__locals52.result.GGGHOKDEJJO.Count > 0)
		{
			bool flag3;
			do
			{
				flag3 = false;
				List<uint> list7 = new List<uint>();
				foreach (KeyValuePair<uint, HGOCGFLJGEH> item28 in CS_0024_003C_003E8__locals52.result.GGGHOKDEJJO)
				{
					uint mDCJADGDMAD = item28.Value.MDCJADGDMAD;
					if (mDCJADGDMAD != 0 && !CS_0024_003C_003E8__locals52.result.GGGHOKDEJJO.ContainsKey(mDCJADGDMAD))
					{
						list7.Add(item28.Key);
						flag3 = true;
					}
				}
				foreach (uint item29 in list7)
				{
					CS_0024_003C_003E8__locals52.result.GGGHOKDEJJO.Remove(item29);
				}
			}
			while (flag3);
		}
		if (NEEBPPIPBBP.GABEAFDKDCP != 0)
		{
			List<uint> list8 = (from kvp in CS_0024_003C_003E8__locals52.result.GGGHOKDEJJO
				where !ADAKOBINLBB(kvp.Value)
				select kvp.Key).ToList();
			if (list8.Count > 0)
			{
				Dictionary<uint, HGOCGFLJGEH> mHIBAOFGPKA = list8.ToDictionary((uint result) => result, (uint key2) => CS_0024_003C_003E8__locals52.result.GGGHOKDEJJO.get_Item(key2));
				if (FFOGCOIJPJE(NEEBPPIPBBP.GABEAFDKDCP, mHIBAOFGPKA))
				{
					foreach (uint item30 in list8)
					{
						CS_0024_003C_003E8__locals52.result.GGGHOKDEJJO.Remove(item30);
					}
				}
				else
				{
					CS_0024_003C_003E8__locals52.result.GABEAFDKDCP = 0u;
				}
			}
		}
		if (GJHHNKLGCKE)
		{
			HashSet<uint> hashSet5 = new HashSet<uint>();
			foreach (KeyValuePair<uint, BMCDGBPFMNH> item31 in CS_0024_003C_003E8__locals52.result.KMFOCDIFOHK)
			{
				BMCDGBPFMNH value12 = item31.Value;
				MapField<uint, uint> mapField2 = new MapField<uint, uint>();
				foreach (uint value15 in value12.JHPOKIEFDAF.Values)
				{
					ushort dIFPDBHBDAA = CKGOHEAIACG.POALKEHOKEK(value15);
					uint num9 = Singleton<ELCLECKEIGP>.Instance.GAOHINMIEEM(dIFPDBHBDAA, hashSet5);
					if (num9 != 0 && hashSet5.Add(num9))
					{
						mapField2.Add(num9, value15);
					}
				}
				value12.JHPOKIEFDAF.Clear();
				foreach (KeyValuePair<uint, uint> item32 in mapField2)
				{
					value12.JHPOKIEFDAF.Add(item32.Key, item32.Value);
				}
			}
			list4.Clear();
			hashSet5.Clear();
			foreach (KeyValuePair<uint, HGOCGFLJGEH> item33 in CS_0024_003C_003E8__locals52.result.GGGHOKDEJJO)
			{
				HGOCGFLJGEH value13 = item33.Value;
				if (ADAKOBINLBB(value13))
				{
					if (value13.DMNBBFLEDNA != 0)
					{
						uint nOBEINPNNLE = value13.NOBEINPNNLE;
						uint num10 = ((nOBEINPNNLE != 0) ? Singleton<ELCLECKEIGP>.Instance.GAOHINMIEEM(nOBEINPNNLE, hashSet5) : 0u);
						if (num10 != 0 && hashSet5.Add(num10))
						{
							value13.DMNBBFLEDNA = num10;
						}
						else
						{
							list4.Add(item33.Key);
						}
					}
					continue;
				}
				uint dIFPDBHBDAA2 = value13.DIFPDBHBDAA;
				if (dIFPDBHBDAA2 != 0 && ELCLECKEIGP.GEACFOOKAEE(dIFPDBHBDAA2))
				{
					uint num11 = Singleton<ELCLECKEIGP>.Instance.GAOHINMIEEM(dIFPDBHBDAA2, hashSet5);
					if (num11 != 0 && hashSet5.Add(num11))
					{
						value13.ALOAMFEFOGN = num11;
					}
					else
					{
						list4.Add(item33.Key);
					}
				}
			}
			foreach (uint item34 in list4)
			{
				CS_0024_003C_003E8__locals52.result.GGGHOKDEJJO.Remove(item34);
			}
		}
		CS_0024_003C_003E8__locals52.result.FLCNDPNJILN();
		return CS_0024_003C_003E8__locals52.result;
	}

	public static bool KGEABINNEDN(uint NOCNOKBDFDD)
	{
		CICEIHNEBKK dataById = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(NOCNOKBDFDD);
		if (dataById == null || dataById.DBBILEEFMPI == 0)
		{
			return true;
		}
		DOCDMBPHLAF dataById2 = LKPKEOCIFAI.IDMBAGBLMNC.GetDataById(dataById.DBBILEEFMPI);
		if (dataById2 == null || dataById2.BJHIGAPDGBP.Count == 0)
		{
			return true;
		}
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		foreach (uint item in dataById2.BJHIGAPDGBP)
		{
			MFLBMHINIFA dataById3 = LKPKEOCIFAI.MOOIJAEABAI.GetDataById(item);
			if (dataById3 != null)
			{
				if (!dictionary.ContainsKey(dataById3.EMFLAKIJLKP))
				{
					dictionary.set_Item(dataById3.EMFLAKIJLKP, 0);
				}
				dictionary.get_Item(dataById3.EMFLAKIJLKP)++;
			}
		}
		foreach (KeyValuePair<uint, int> item2 in dictionary)
		{
			LEHLFIHMDPK dataById4 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item2.Key);
			if (dataById4 != null && dataById4.CICBJAGANKJ != 0 && Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById4.CICBJAGANKJ, 0L) < item2.Value)
			{
				return false;
			}
		}
		return true;
	}

	private void KMBKAPCDOMO()
	{
		if (MAAHOGGIAJF != null)
		{
			MAAHOGGIAJF.OFCHJEBIIKP();
			MAAHOGGIAJF = null;
		}
	}

	public static uint AHCLGAMHKIG(uint IMBDBDFDNLH)
	{
		return IMBDBDFDNLH;
	}

	public GIDAIDHJBFI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is HNPEPKHMHAM hNPEPKHMHAM)
		{
			GBNDHJNMCMF = hNPEPKHMHAM.FEFPCADDDLG;
			NEEBPPIPBBP = hNPEPKHMHAM.MDOEPDEILIN;
			NKMANGCKLDA = hNPEPKHMHAM.EEKPIJAHOFK;
			MCLHKOAIHKL = hNPEPKHMHAM.JCKKEMPFJOB;
			LDEMFKCMHEL = hNPEPKHMHAM.OLKOANJKMOK;
		}
		MCLHKOAIHKL = (MFOJJCADFLK.FNGCCMMKDEK(MCLHKOAIHKL) ? HOMJKCMHFCE.OEFJKLGKDEC(802243) : MCLHKOAIHKL);
	}

	public static bool PGJOJGCIBLB(uint DIFPDBHBDAA, out uint EDJANKAELHB)
	{
		return PFEKMFFIDPP.TryGetValue(DIFPDBHBDAA, out EDJANKAELHB);
	}

	public void EAHEOGHAAMB(uint FGGOFDJBDKM)
	{
		switch (GBNDHJNMCMF)
		{
		case DHNFLFDAMDG.LoadConfirm:
			MDPHBEDHNFI.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(802202));
			DCLHIBHKHKB.IADCEMBKBHK((FGGOFDJBDKM == 0) ? string.Empty : ELCLECKEIGP.DIMCCCJKNLM(FGGOFDJBDKM));
			return;
		case DHNFLFDAMDG.LackInfo:
			MDPHBEDHNFI.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(802202));
			DCLHIBHKHKB.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(802221, MCLHKOAIHKL));
			return;
		}
		MDPHBEDHNFI.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(810178));
		if (FGGOFDJBDKM != 0)
		{
			ELCLECKEIGP.JNGBJHABHNP nEEBPPIPBBP = NEEBPPIPBBP;
			if (nEEBPPIPBBP != null && !MFOJJCADFLK.FNGCCMMKDEK(nEEBPPIPBBP.LOFOELMBDBM))
			{
				DCLHIBHKHKB.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(810176, NEEBPPIPBBP.LOFOELMBDBM, ELCLECKEIGP.DIMCCCJKNLM(FGGOFDJBDKM)));
				return;
			}
		}
		DCLHIBHKHKB.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(810176, string.Empty, ELCLECKEIGP.DIMCCCJKNLM(FGGOFDJBDKM)));
	}

	private List<(uint, NPEENCDBOJC)> DOECGDLIHJD(List<(uint, NPEENCDBOJC)> ONPBCOBKFAG)
	{
		List<(uint, NPEENCDBOJC)> list = new List<(uint, NPEENCDBOJC)>();
		foreach (var item in ONPBCOBKFAG)
		{
			if (item.Item2 == NPEENCDBOJC.Wallpaper)
			{
				if (!Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(133u, item.Item1))
				{
					list.Add(item);
				}
			}
			else if (item.Item2 == NPEENCDBOJC.Exhibition && CPLCFENBPGG(item.Item1) <= 0 && !list.Contains(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void EJEKJNJHLBG()
	{
		EDBJFANDHPM.set_Item(ELCLECKEIGP.POPDFBCHMBE.HandMade, (object)JPNIMPHOPFI(EDBJFANDHPM.get_Item(ELCLECKEIGP.POPDFBCHMBE.HandMade) as List<uint>));
		EDBJFANDHPM.set_Item(ELCLECKEIGP.POPDFBCHMBE.Exhibition, (object)DOECGDLIHJD(EDBJFANDHPM.get_Item(ELCLECKEIGP.POPDFBCHMBE.Exhibition) as List<(uint, NPEENCDBOJC)>));
		EDBJFANDHPM.set_Item(ELCLECKEIGP.POPDFBCHMBE.Photo, (object)EKHAKJDLFIB(EDBJFANDHPM.get_Item(ELCLECKEIGP.POPDFBCHMBE.Photo) as List<uint>));
		EDBJFANDHPM.set_Item(ELCLECKEIGP.POPDFBCHMBE.Furniture, (object)HLEPKIOLILD(EDBJFANDHPM.get_Item(ELCLECKEIGP.POPDFBCHMBE.Furniture) as Dictionary<(uint, uint), int>));
	}

	private List<uint> EKHAKJDLFIB(List<uint> ONPBCOBKFAG)
	{
		List<uint> list = new List<uint>();
		foreach (uint item in ONPBCOBKFAG)
		{
			uint value;
			if (!Singleton<JOLLHDEEDJL>.Instance.HOGPHLBEOEC(item))
			{
				list.Add(item);
			}
			else if (JAMGMHFMBOO.TryGetValue(item, out value))
			{
				uint fCPGFIFHLFO = ELCLECKEIGP.LDCIGPIBDKF(value);
				if (!Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(fCPGFIFHLFO))
				{
					list.Add(item);
				}
			}
			else
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void BFHAAMBBBAC()
	{
		KLEPKDPFIAB = false;
		HashSet<uint> hashSet = new HashSet<uint>();
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		GPDKGJNAOKO gPDKGJNAOKO = new GPDKGJNAOKO();
		foreach (uint item2 in Singleton<JAFOLEPKFME>.Instance.HGCPNCBCDID)
		{
			if (NEEBPPIPBBP.FGGOFDJBDKM == 102)
			{
				continue;
			}
			gPDKGJNAOKO.KADCAENJOCG(item2);
			uint mMABGJHKGAM = gPDKGJNAOKO.MMABGJHKGAM;
			if (Singleton<ELCLECKEIGP>.Instance.JANFHEFGGPD(mMABGJHKGAM))
			{
				if (!dictionary.ContainsKey(mMABGJHKGAM))
				{
					dictionary.set_Item(mMABGJHKGAM, Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(ELCLECKEIGP.CHHIPDJJENF(mMABGJHKGAM), MDNIILLFDAD: false, 0L));
					hashSet.Add(mMABGJHKGAM);
				}
				dictionary.get_Item(mMABGJHKGAM)--;
			}
		}
		JNJGMKLLICE jNJGMKLLICE = new JNJGMKLLICE();
		foreach (uint item3 in Singleton<JAFOLEPKFME>.Instance.AHECBGOILFI)
		{
			jNJGMKLLICE.KADCAENJOCG(item3);
			if (NEEBPPIPBBP.FGGOFDJBDKM == jNJGMKLLICE.IDCDOBMGOKG)
			{
				continue;
			}
			uint hFECNFHCGGM = jNJGMKLLICE.HFECNFHCGGM;
			if (Singleton<ELCLECKEIGP>.Instance.JANFHEFGGPD(hFECNFHCGGM))
			{
				if (!dictionary.ContainsKey(hFECNFHCGGM))
				{
					dictionary.set_Item(hFECNFHCGGM, Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(ELCLECKEIGP.CHHIPDJJENF(hFECNFHCGGM), MDNIILLFDAD: false, 0L));
					hashSet.Add(hFECNFHCGGM);
				}
				dictionary.get_Item(hFECNFHCGGM)--;
			}
		}
		FFOKLPLMDBJ fFOKLPLMDBJ = new FFOKLPLMDBJ();
		foreach (NKONNFBHNPD item4 in Singleton<JAFOLEPKFME>.Instance.BCDLCHJEEEB)
		{
			fFOKLPLMDBJ.KADCAENJOCG(item4);
			if (NEEBPPIPBBP.FGGOFDJBDKM == fFOKLPLMDBJ.IDCDOBMGOKG)
			{
				continue;
			}
			uint hFECNFHCGGM2 = fFOKLPLMDBJ.HFECNFHCGGM;
			if (Singleton<ELCLECKEIGP>.Instance.JANFHEFGGPD(hFECNFHCGGM2))
			{
				uint kOKKEMABOMA = ELCLECKEIGP.CHHIPDJJENF(hFECNFHCGGM2);
				if (!dictionary.ContainsKey(hFECNFHCGGM2))
				{
					dictionary.set_Item(hFECNFHCGGM2, Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(kOKKEMABOMA, MDNIILLFDAD: false, 0L));
					hashSet.Add(hFECNFHCGGM2);
				}
				dictionary.get_Item(hFECNFHCGGM2)--;
			}
		}
		Singleton<ELCLECKEIGP>.Instance.GOKDOHAMPCK(dictionary, hashSet, NEEBPPIPBBP.FGGOFDJBDKM);
		HashSet<uint> hashSet2 = new HashSet<uint>();
		foreach (uint item5 in NEEBPPIPBBP.IMHANJHHIII)
		{
			if (hashSet2.Add(item5))
			{
				JNJGMKLLICE jNJGMKLLICE2 = new JNJGMKLLICE();
				jNJGMKLLICE2.KADCAENJOCG(item5);
				uint hFECNFHCGGM3 = jNJGMKLLICE2.HFECNFHCGGM;
				if (hashSet.Contains(hFECNFHCGGM3) && GKDCHDAEGIC.get_Item(item5) <= 0)
				{
					KLEPKDPFIAB = true;
				}
			}
		}
		foreach (FFOKLPLMDBJ item6 in NEEBPPIPBBP.LBBCJLGNJKI)
		{
			uint hFECNFHCGGM4 = item6.HFECNFHCGGM;
			int num = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(ELCLECKEIGP.CHHIPDJJENF(hFECNFHCGGM4), MDNIILLFDAD: false, 0L);
			if (JJLHPMKOBMP.get_Item(hFECNFHCGGM4) <= 0 && num > 0)
			{
				KLEPKDPFIAB = true;
			}
		}
		hashSet2.Clear();
		foreach (uint item7 in NEEBPPIPBBP.MHLHGOEICBH)
		{
			if (hashSet2.Add(item7))
			{
				GPDKGJNAOKO gPDKGJNAOKO2 = new GPDKGJNAOKO();
				gPDKGJNAOKO2.KADCAENJOCG(item7);
				uint mMABGJHKGAM2 = gPDKGJNAOKO2.MMABGJHKGAM;
				if (hashSet.Contains(mMABGJHKGAM2) && GKDCHDAEGIC.get_Item(item7) <= 0)
				{
					KLEPKDPFIAB = true;
				}
			}
		}
		bool kLEPKDPFIAB = KLEPKDPFIAB;
		if (NEEBPPIPBBP.GGGHOKDEJJO.Count > 0)
		{
			foreach (HGOCGFLJGEH value in NEEBPPIPBBP.GGGHOKDEJJO.Values)
			{
				if (!ADAKOBINLBB(value) && value.DIFPDBHBDAA != 0)
				{
					uint dIFPDBHBDAA = value.DIFPDBHBDAA;
					int num2 = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(ELCLECKEIGP.CHHIPDJJENF(dIFPDBHBDAA), MDNIILLFDAD: false, 0L);
					if (!dictionary.ContainsKey(dIFPDBHBDAA))
					{
						dictionary.set_Item(dIFPDBHBDAA, num2);
					}
					if (HGJOMHCOLPO.get_Item(dIFPDBHBDAA) <= 0 && num2 > 0)
					{
						KLEPKDPFIAB = true;
					}
				}
			}
		}
		if (IFJAPFKFFPI.Count > 0 && KLEPKDPFIAB && !kLEPKDPFIAB)
		{
			KLEPKDPFIAB = false;
			foreach (uint key in HGJOMHCOLPO.Keys)
			{
				if (HGJOMHCOLPO.get_Item(key) <= 0)
				{
					uint num3 = AHCLGAMHKIG(key);
					if (!IFJAPFKFFPI.Contains(num3) && Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(ELCLECKEIGP.CHHIPDJJENF(num3), MDNIILLFDAD: false, 0L) > 0)
					{
						KLEPKDPFIAB = true;
						break;
					}
				}
			}
		}
		foreach (List<(uint, int, int, bool)> value2 in IINIAHALMEB.Values)
		{
			foreach (var item8 in value2)
			{
				int item = item8.Item3;
				int num4 = CKGOHEAIACG.FAECAPLECFI(NEEBPPIPBBP.FGGOFDJBDKM, item8.Item1, BJAHLDECLLD: false);
				if (item < num4)
				{
					KLEPKDPFIAB = true;
					break;
				}
			}
			if (KLEPKDPFIAB)
			{
				break;
			}
		}
	}

	private static List<(uint key, int total, int owned, bool isByItemId)> DCJNJAMKCON(List<(uint key, int total, int owned, bool isByItemId)> IMJEPJKHLDA)
	{
		List<(uint, int, int, bool)> list = new List<(uint, int, int, bool)>();
		foreach (var IMJEPJKHLDum in IMJEPJKHLDA)
		{
			if (IMJEPJKHLDum.owned < IMJEPJKHLDum.total)
			{
				list.Add(IMJEPJKHLDum);
			}
		}
		return list;
	}

	[CompilerGenerated]
	private void LCJEHHEGAFD(GameObject BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void BJPBFFOJCIN()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(41801u, BAFIAFNDKBE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41802u, BLMHAPEHPLL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1136u, EFFFCDGMGAK);
		Singleton<EFGLCGLPMEC>.Instance.OEDJIJDFBKB -= ADEAICEILLI;
	}

	private Dictionary<(uint furnitureId, uint outfitId), int> HLEPKIOLILD(Dictionary<(uint furnitureId, uint outfitId), int> ONPBCOBKFAG)
	{
		Dictionary<(uint, uint), int> dictionary = new Dictionary<(uint, uint), int>();
		Dictionary<uint, int> dictionary2 = new Dictionary<uint, int>();
		foreach (KeyValuePair<(uint, uint), int> item3 in ONPBCOBKFAG)
		{
			uint item = item3.Key.Item1;
			uint item2 = item3.Key.Item2;
			int value = item3.Value;
			if (item == 4294967294u)
			{
				continue;
			}
			LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item);
			if ((dataById?.ICHENGEAMGJ ?? 0) != 0)
			{
				if (!dictionary2.TryGetValue(item, out var value2))
				{
					int num = ((dataById.CICBJAGANKJ != 0) ? Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.CICBJAGANKJ, 0L) : 0);
					int num2 = Singleton<ELCLECKEIGP>.Instance.MFIELALHFNE(item, NEEBPPIPBBP?.FGGOFDJBDKM ?? 0);
					value2 = Math.Max(0, num - num2);
					dictionary2.set_Item(item, value2);
				}
				int num3 = Math.Min(value, dictionary2.get_Item(item));
				dictionary2.get_Item(item) -= num3;
				bool flag = num3 < value;
				bool flag2 = !Singleton<ELCLECKEIGP>.Instance.FKJLAPLIIHM(item2);
				if (flag | flag2)
				{
					dictionary.set_Item(item3.Key, value);
				}
			}
			else if (!Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(item) || !Singleton<ELCLECKEIGP>.Instance.FKJLAPLIIHM(item2))
			{
				dictionary.set_Item(item3.Key, value);
			}
		}
		return dictionary;
	}

	private void KLHHELEJFBG()
	{
		BPLPBLHFKAE.Clear();
		foreach (ELCLECKEIGP.POPDFBCHMBE value in Enum.GetValues(typeof(ELCLECKEIGP.POPDFBCHMBE)))
		{
			BPLPBLHFKAE.set_Item(value, !HFDFFMNHJIH(value));
		}
		OPFMOHFMABO.Clear();
		foreach (KeyValuePair<uint, List<(uint, int, int, bool)>> item in IINIAHALMEB)
		{
			OPFMOHFMABO.set_Item(item.Key, item.Value.Count > 0);
		}
		foreach (EJMCDAPHFIB value2 in EPNDMPOHGGC.Values)
		{
			value2.AINMAOMCKGM(BPLPBLHFKAE);
			value2.CGLEPKMNKDJ(OPFMOHFMABO);
		}
		BMPDOCBPPIH();
	}

	public void HDLEOHFHKHH(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		if (NEEBPPIPBBP == null)
		{
			return;
		}
		bool flag = GBNDHJNMCMF == DHNFLFDAMDG.LackInfo;
		Dictionary<uint, (string, List<(uint, int, int, bool)>)> dictionary = new Dictionary<uint, (string, List<(uint, int, int, bool)>)>();
		foreach (KeyValuePair<uint, List<(uint, int, int, bool)>> item in IINIAHALMEB)
		{
			List<(uint, int, int, bool)> list = item.Value;
			if (flag)
			{
				list = DCJNJAMKCON(item.Value);
				if (list.Count <= 0)
				{
					continue;
				}
			}
			dictionary.set_Item(item.Key, (NHDLDJDEABE(item.Key), list));
		}
		foreach (KeyValuePair<IHGNNBGCBKB, EJMCDAPHFIB> item2 in EPNDMPOHGGC)
		{
			IHGNNBGCBKB key = item2.Key;
			EJMCDAPHFIB value = item2.Value;
			if (key == IHGNNBGCBKB.Furniture)
			{
				value.JBBKKCLMIIL(0u);
				value.HOPDIPMFOEO(NEEBPPIPBBP.FGGOFDJBDKM);
				value.PKBKGFGNFBL(FGPIDOHMPFI(), GBNDHJNMCMF == DHNFLFDAMDG.LoadConfirm || GBNDHJNMCMF == DHNFLFDAMDG.LackInfo);
				value.IGNMCJFBNIP(dictionary, GBNDHJNMCMF == DHNFLFDAMDG.LoadConfirm || GBNDHJNMCMF == DHNFLFDAMDG.LackInfo);
				value.AINMAOMCKGM(BPLPBLHFKAE);
				value.CGLEPKMNKDJ(OPFMOHFMABO);
				value.FDEEDJMBJFD(PDHDGIFLLML);
				value.PFOPPBCIFEP();
			}
		}
		BMPDOCBPPIH();
	}

	private Dictionary<ELCLECKEIGP.POPDFBCHMBE, object> FGPIDOHMPFI()
	{
		EDBJFANDHPM.Clear();
		List<uint> list = new List<uint>();
		List<(uint, NPEENCDBOJC)> list2 = new List<(uint, NPEENCDBOJC)>();
		List<uint> list3 = new List<uint>();
		Dictionary<(uint, uint), int> dictionary = new Dictionary<(uint, uint), int>();
		foreach (KeyValuePair<ELCLECKEIGP.POPDFBCHMBE, object> item in LIFNHNLELAI)
		{
			if (item.Value == null)
			{
				continue;
			}
			if (item.Key == ELCLECKEIGP.POPDFBCHMBE.HandMade && item.Value is List<uint> collection)
			{
				list.AddRange(collection);
			}
			else if (item.Key == ELCLECKEIGP.POPDFBCHMBE.Exhibition && item.Value is List<(uint, NPEENCDBOJC)> collection2)
			{
				list2.AddRange(collection2);
			}
			else if (item.Key == ELCLECKEIGP.POPDFBCHMBE.Photo && item.Value is List<uint> collection3)
			{
				list3.AddRange(collection3);
			}
			else
			{
				if (item.Key != ELCLECKEIGP.POPDFBCHMBE.Furniture || !(item.Value is Dictionary<(uint, uint), int> dictionary2))
				{
					continue;
				}
				foreach (KeyValuePair<(uint, uint), int> item2 in dictionary2)
				{
					dictionary.set_Item(item2.Key, item2.Value);
				}
			}
		}
		EDBJFANDHPM.set_Item(ELCLECKEIGP.POPDFBCHMBE.HandMade, (object)list);
		EDBJFANDHPM.set_Item(ELCLECKEIGP.POPDFBCHMBE.Exhibition, (object)list2);
		EDBJFANDHPM.set_Item(ELCLECKEIGP.POPDFBCHMBE.Photo, (object)list3);
		EDBJFANDHPM.set_Item(ELCLECKEIGP.POPDFBCHMBE.Furniture, (object)dictionary);
		if (GBNDHJNMCMF == DHNFLFDAMDG.LackInfo)
		{
			EJEKJNJHLBG();
		}
		return EDBJFANDHPM;
	}

	public static uint LCEHHEKEEDI(uint IMBDBDFDNLH)
	{
		return IMBDBDFDNLH;
	}

	private void KFCCBGKGNKC(ELCLECKEIGP.JNGBJHABHNP DMLAAAJAFLL)
	{
		AEOHDNNEOAO CS_0024_003C_003E8__locals9 = new AEOHDNNEOAO();
		CS_0024_003C_003E8__locals9.data = DMLAAAJAFLL;
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.applied = false;
		Singleton<JAFOLEPKFME>.Instance.JIMDLBGOBOB(0u, KPOADNAGJPC: true, () =>
		{
			if (!CS_0024_003C_003E8__locals9.applied)
			{
				CS_0024_003C_003E8__locals9.applied = true;
				List<Vector2Int> list = Singleton<JAFOLEPKFME>.Instance.PONCANNCDOM();
				CS_0024_003C_003E8__locals9.data.FAPOEBLPLMM((list.Count > 0) ? list : null);
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(802211));
				CS_0024_003C_003E8__locals9._003C_003E4__this.OBBAHOMKLNP();
				OIIOOCMHDAO.LKHCEMLOPDB(2u, 0u, 0u, CS_0024_003C_003E8__locals9._003C_003E4__this.NKMANGCKLDA);
			}
		}, () =>
		{
			if (!Singleton<JAFOLEPKFME>.Instance.JMGOECLMJII())
			{
				CS_0024_003C_003E8__locals9.KFILJFBOLCE();
			}
		});
	}

	private void DAOIDKCOFHH(EFGLCGLPMEC.FFHPMIIIBDM NIAKCLDAIME, HashSet<uint> MAFAODEEBHH, HashSet<uint> HDONMFDEONA)
	{
		if (MAFAODEEBHH.Count <= 0 && HDONMFDEONA.Count <= 0)
		{
			return;
		}
		foreach (uint item in NIAKCLDAIME.FJCKKPPFOEF.Keys.ToList())
		{
			EFGLCGLPMEC.IMLCHAKHGFO(item, out var _, out var DIFPDBHBDAA);
			if (LIPDIAMEBJK(DIFPDBHBDAA, MAFAODEEBHH, HDONMFDEONA))
			{
				NIAKCLDAIME.FJCKKPPFOEF.Remove(item);
			}
		}
		foreach (uint item2 in NIAKCLDAIME.DFDEDHOOLKL.Keys.ToList())
		{
			NIEGLFOPNPO nIEGLFOPNPO = Singleton<EFGLCGLPMEC>.Instance.ECNAEJFBLOH(item2);
			if (nIEGLFOPNPO != null && LIPDIAMEBJK(nIEGLFOPNPO.GCOIMLPPGIH, MAFAODEEBHH, HDONMFDEONA))
			{
				NIAKCLDAIME.DFDEDHOOLKL.Remove(item2);
			}
		}
	}

	private void BMPDOCBPPIH()
	{
		bool flag = BPLPBLHFKAE.Values.Contains(value: true) || OPFMOHFMABO.Values.Contains(value: true);
		bool flag2 = NEEBPPIPBBP != null && NEEBPPIPBBP.GABEAFDKDCP != 0 && !KGEABINNEDN(NEEBPPIPBBP.GABEAFDKDCP);
		LJGMIJIELDI.interactable = flag;
		KOKLJJDIEMA.interactable = flag && !flag2;
	}

	[CompilerGenerated]
	private void LGJLPMGNMEG(GameObject BPHHALPPCME)
	{
		IECOFGLIIJE CS_0024_003C_003E8__locals6 = new IECOFGLIIJE();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		if (Singleton<ELCLECKEIGP>.Instance.JNLDCHLOGLB())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802041));
			return;
		}
		if (DPAPBCJGLIK)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802242));
			return;
		}
		if (KLEPKDPFIAB)
		{
			BFHAAMBBBAC();
		}
		CS_0024_003C_003E8__locals6.data = PLAJKKHEAJN(GJHHNKLGCKE: true);
		if (MBKGIPIACPH(CS_0024_003C_003E8__locals6.data, out var JCKLKPMBLED))
		{
			if (JCKLKPMBLED)
			{
				LoggerHelper.Info("分享码方案数据中无任何条目");
				PDOCNHDPILG.DLPJCGHFIBL("");
			}
			else
			{
				KHHAIAPMDAF(CS_0024_003C_003E8__locals6.data);
			}
		}
		else
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(KLEPKDPFIAB ? 810180 : 802223), null, (object o2) =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.KHHAIAPMDAF(CS_0024_003C_003E8__locals6.data);
			}, (object KHNFENAECOA) =>
			{
				OIIOOCMHDAO.LKHCEMLOPDB(2u, 0u, 0u, NKMANGCKLDA, 2u, 2);
			});
		}
	}
}
