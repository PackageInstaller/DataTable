using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using GF2.Logic.Oversea;
using GF2.Message;
using GF2.SDK;
using Google.Protobuf.Collections;
using LitJson;
using LogEngine;
using MICASDK;
using UnityEngine;
using UnityEngine.Networking;

public class HAICIEFCEOB : Singleton<HAICIEFCEOB>
{
	public enum EJDIHOOCGMP
	{
		Normal = 1,
		GunUp = 3,
		WeaponUp = 4,
		Novice = 5,
		GunUpOptional = 6,
		WeaponUpOptional = 7,
		ControlRoom = 8,
		Skin = 9,
		SkinHide = 10
	}

	[CompilerGenerated]
	private sealed class NNNEOBNMAFL
	{
		public System.Random rnd;

		internal int ILMGKFMIOHC(PGCEMCDNEJI x)
		{
			return rnd.Next();
		}

		public NNNEOBNMAFL()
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
	private sealed class LMHIKMKIOJG : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int page;

		public HAICIEFCEOB _003C_003E4__this;

		public string nextStr;

		public int type;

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
				/*Error near IL_0002: Unknown opcode: 0xF2*/;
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
				/*Error near IL_0002: Unknown opcode: 0xF2*/;
			}
		}

		[DebuggerHidden]
		public LMHIKMKIOJG(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			HAICIEFCEOB hAICIEFCEOB = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (page == 0)
				{
					hAICIEFCEOB.BAHOLMDNHLJ.Clear();
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				string uri = ClientConfig.GachaRecordUrl;
				if (hAICIEFCEOB.NNGNJHHMKAJ)
				{
					uri = hAICIEFCEOB.KPDBLMJNEFI;
				}
				WWWForm wWWForm = new WWWForm();
				_003Cwww_003E5__2 = UnityWebRequest.Post(uri, wWWForm);
				if (Singlet<PlatformLoginManager>.Instance.Token == string.Empty)
				{
					_003Cwww_003E5__2.SetRequestHeader("Authorization", hAICIEFCEOB.NMOKHIABOOO);
				}
				else
				{
					_003Cwww_003E5__2.SetRequestHeader("Authorization", Singlet<PlatformLoginManager>.Instance.Token);
				}
				if (nextStr != null)
				{
					wWWForm.AddField("next", nextStr);
					wWWForm.AddField("type_id", type);
					byte[] data = wWWForm.data;
					_003Cwww_003E5__2.uploadHandler = new UploadHandlerRaw(data);
				}
				else
				{
					wWWForm.AddField("type_id", type);
					byte[] data2 = wWWForm.data;
					_003Cwww_003E5__2.uploadHandler = new UploadHandlerRaw(data2);
				}
				_003Cwww_003E5__2.SendWebRequest();
				break;
			}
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
				_003Cwww_003E5__2.Dispose();
				_003Cwww_003E5__2 = null;
				return false;
			}
			hAICIEFCEOB.HJDKAIFJILP(_003Cwww_003E5__2.downloadHandler.text, page);
			_003Cwww_003E5__2.Dispose();
			_003Cwww_003E5__2 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct PODOGJLCFMH
	{
		public int lack;

		public int formerLack;

		public Dictionary<uint, uint> costMap;
	}

	private Dictionary<long, ADPPDKOGFJL> LDMIPGBHMMD = new Dictionary<long, ADPPDKOGFJL>();

	private Dictionary<uint, uint> GADKPHGEMFF = new Dictionary<uint, uint>();

	private Dictionary<uint, IECBCGLGBGM> JLNILEJCEBI = new Dictionary<uint, IECBCGLGBGM>();

	private Dictionary<uint, uint> MANEFPDHBEO = new Dictionary<uint, uint>();

	private List<IOPEKEBOEMP> BAHOLMDNHLJ = new List<IOPEKEBOEMP>();

	[CompilerGenerated]
	private uint LJJHKNABCHC__BackingField;

	[CompilerGenerated]
	private bool KJOMEGFJIPO__BackingField;

	[CompilerGenerated]
	private uint FOHMGPOGEGJ__BackingField;

	[CompilerGenerated]
	private uint FAOIJIAFOHE__BackingField;

	[CompilerGenerated]
	private uint MGEOLKPPAFO__BackingField;

	[CompilerGenerated]
	private ulong KHODBOIIJLK__BackingField;

	[CompilerGenerated]
	private uint EALEHKNNBLE__BackingField;

	[CompilerGenerated]
	private RepeatedField<PGCEMCDNEJI> EILHNBDOHFM__BackingField;

	private bool NNGNJHHMKAJ;

	private string KPDBLMJNEFI = "https://gf2-gacha-record-test.sunborngame.com/list";

	private string NMOKHIABOOO = "eyJvcGVuaWQiOiIwNWU1MDY0NzYyN2RmOWMwNDAyYyIsImV4cGlyZXMiOjE3MzMzODQ2NjEsImlzX2d1ZXN0IjowLCJ0aW54IjoxMn0=.uTUwi9Y7ucNBu6iMZ8J7eC0eHYTN3SNHbb3hOvlx6XQ=";

	private uint BFBHKIBNEJP;

	private uint GKDFEIGLFDE;

	private long NONDICODIDG;

	private long AMLGGJFPBJP;

	private Dictionary<uint, HashSet<uint>> OJEDEJFGANE = new Dictionary<uint, HashSet<uint>>();

	private Dictionary<uint, uint> FGEOBCBHLKG = new Dictionary<uint, uint>();

	public uint PEOLAACDBOE
	{
		[CompilerGenerated]
		get
		{
			return LJJHKNABCHC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LJJHKNABCHC__BackingField = value;
		}
	}

	public bool HOPFGCLOKJK
	{
		[CompilerGenerated]
		get
		{
			return KJOMEGFJIPO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KJOMEGFJIPO__BackingField = value;
		}
	}

	public uint JEOOIECEMAO
	{
		[CompilerGenerated]
		get
		{
			return FOHMGPOGEGJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FOHMGPOGEGJ__BackingField = value;
		}
	}

	public uint CFAGEAGKLIM
	{
		[CompilerGenerated]
		get
		{
			return FAOIJIAFOHE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FAOIJIAFOHE__BackingField = value;
		}
	}

	public uint CAMFEKNPODP
	{
		[CompilerGenerated]
		get
		{
			return MGEOLKPPAFO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MGEOLKPPAFO__BackingField = value;
		}
	}

	public ulong CAFDBPKBECA
	{
		[CompilerGenerated]
		get
		{
			return KHODBOIIJLK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KHODBOIIJLK__BackingField = value;
		}
	}

	public uint JHGDFCHIEFM
	{
		[CompilerGenerated]
		get
		{
			return EALEHKNNBLE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EALEHKNNBLE__BackingField = value;
		}
	}

	public RepeatedField<PGCEMCDNEJI> IACBPLCLAPG
	{
		[CompilerGenerated]
		get
		{
			return EILHNBDOHFM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EILHNBDOHFM__BackingField = value;
		}
	}

	public int OLMIBAPBPLM => 12;

	public string FHBJNFBJIHP(int IHCHOJFOAAJ)
	{
		PPFOGGEBJNC dataById = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(IHCHOJFOAAJ);
		int iPHIGCPAMGO = ((!KBEBLHEANKM.OKNPILEHHAG() || !(ClientConfig.CurrentServerName == "kr") || string.IsNullOrEmpty(dataById.KHLMOPHDHOD)) ? int.Parse(dataById.PHBJEKIMDFC) : int.Parse(dataById.KHLMOPHDHOD));
		string text = GJGPDDAFGEK.LLGLLCJHIPL(iPHIGCPAMGO);
		if (dataById.PJMHLNODFIG == 0)
		{
			EPDEPFDGKEI ePDEPFDGKEI = new EPDEPFDGKEI(IHCHOJFOAAJ);
			string text2 = "";
			if (ePDEPFDGKEI.JNEHDFNPICI != 0)
			{
				if (dataById.PAPJDGEPNMB == 6)
				{
					text2 = string.Empty;
					IECBCGLGBGM iECBCGLGBGM = EJPMLIBEKFI(dataById.IHCHOJFOAAJ);
					if (iECBCGLGBGM.LCHBPNMACIJ != 0)
					{
						PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(iECBCGLGBGM.LCHBPNMACIJ);
						if (dataById2 != null)
						{
							text2 = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
						}
					}
				}
				else
				{
					text2 = ePDEPFDGKEI.FJMAKMNILDC;
				}
			}
			else if (ePDEPFDGKEI.FCFICLIHHCC != 0)
			{
				if (dataById.PAPJDGEPNMB == 7)
				{
					text2 = string.Empty;
					IECBCGLGBGM iECBCGLGBGM2 = EJPMLIBEKFI(dataById.IHCHOJFOAAJ);
					if (iECBCGLGBGM2.LCHBPNMACIJ != 0)
					{
						EJNIMGOPKGL dataById3 = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(iECBCGLGBGM2.LCHBPNMACIJ);
						if (dataById3 != null)
						{
							text2 = dataById3.LOFOELMBDBM.EFBNCCHMFCE;
						}
					}
					else
					{
						text2 = string.Empty;
					}
				}
				else
				{
					text2 = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(ePDEPFDGKEI.FCFICLIHHCC).LOFOELMBDBM.EFBNCCHMFCE;
				}
			}
			uint num = ePDEPFDGKEI.JLFPEAMMFNP[0];
			uint num2 = ePDEPFDGKEI.JLFPEAMMFNP[1];
			EJNIMGOPKGL dataById4 = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(num);
			EJNIMGOPKGL dataById5 = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(num2);
			return string.Format(text, text2, dataById4.LOFOELMBDBM.EFBNCCHMFCE, dataById5.LOFOELMBDBM.EFBNCCHMFCE, dataById.LOFOELMBDBM.EFBNCCHMFCE, text2);
		}
		return text;
	}

	private void EIEAMIGLHGM(MDBKEPFDAHK FJIJPJEHALB)
	{
		foreach (KeyValuePair<uint, uint> item in FJIJPJEHALB.DJCEIIBKGOG)
		{
			_ = item;
		}
	}

	public uint BKJEGCNLPED()
	{
		return GKDFEIGLFDE;
	}

	private void AAEKKEFCNAA(JBGBPGKJAJC FJIJPJEHALB)
	{
		if (JLNILEJCEBI.ContainsKey(FJIJPJEHALB.BCHKCJMBCJF))
		{
			JLNILEJCEBI.get_Item(FJIJPJEHALB.BCHKCJMBCJF).LCHBPNMACIJ = FJIJPJEHALB.GNFLJCPKGBH;
		}
		else
		{
			IECBCGLGBGM iECBCGLGBGM = new IECBCGLGBGM();
			iECBCGLGBGM.LCHBPNMACIJ = FJIJPJEHALB.GNFLJCPKGBH;
			iECBCGLGBGM.FDDLILPKBME = false;
			JLNILEJCEBI.Add(FJIJPJEHALB.BCHKCJMBCJF, iECBCGLGBGM);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(120010u, FJIJPJEHALB.BCHKCJMBCJF);
	}

	public uint PGBAGBPBCHP(uint IHCHOJFOAAJ)
	{
		if (MANEFPDHBEO.ContainsKey(IHCHOJFOAAJ))
		{
			return MANEFPDHBEO.get_Item(IHCHOJFOAAJ);
		}
		return 0u;
	}

	public bool FLMMPHGBCPG(int JEKBCECGHJP)
	{
		if (JEKBCECGHJP == -1)
		{
			return false;
		}
		return PlayerPrefs.HasKey("PoolPreviewed_" + Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_" + JEKBCECGHJP);
	}

	private void LMODCJDKOEH(DAJKDEKEJJH FJIJPJEHALB)
	{
		HOPFGCLOKJK = true;
	}

	public void ONLKPHHKEAJ()
	{
		BFBHKIBNEJP = 0u;
		NONDICODIDG = 0L;
		AMLGGJFPBJP = 0L;
		GKDFEIGLFDE = 0u;
		OJEDEJFGANE.Clear();
		FGEOBCBHLKG.Clear();
	}

	public void BJHJHDELJEI(uint KKDJFMNADPB, ulong LGOHDCPOOFA, uint BJNADAPANMD)
	{
		CAMFEKNPODP = KKDJFMNADPB;
		CAFDBPKBECA = LGOHDCPOOFA;
		JHGDFCHIEFM = BJNADAPANMD;
	}

	private void FBKLAJECODJ(KEHMDGJBNCC FJIJPJEHALB)
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		if ((ulong)(dateTime.Year * 10000 + dateTime.Month * 100 + dateTime.Day) != CAFDBPKBECA)
		{
			CAFDBPKBECA = (ulong)(dateTime.Year * 10000 + dateTime.Month * 100 + dateTime.Day);
			JHGDFCHIEFM = 0u;
		}
		if (JHGDFCHIEFM < 100 && JHGDFCHIEFM + FJIJPJEHALB.GOHDCAIMNLO >= 100)
		{
			string[] param = new string[1] { Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString() };
			Singlet<PlatformLoginManager>.Instance.StatsEvent("dupspend1500", param);
		}
		JHGDFCHIEFM += FJIJPJEHALB.GOHDCAIMNLO;
	}

	private void PLJMIKFMPIJ(AGEHIDFGCLK FJIJPJEHALB)
	{
		if (MGPKEEGHDLB() == 0)
		{
			return;
		}
		if (!OJEDEJFGANE.ContainsKey(MGPKEEGHDLB()))
		{
			OJEDEJFGANE.set_Item(MGPKEEGHDLB(), new HashSet<uint>());
		}
		if (FJIJPJEHALB?.FNBBNBMIJLN == null)
		{
			return;
		}
		foreach (uint item in FJIJPJEHALB.FNBBNBMIJLN)
		{
			OJEDEJFGANE.get_Item(MGPKEEGHDLB()).Add(item);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(42200u, null);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main:MainGacha");
	}

	public void DIIEKCGMGLE(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CIMCMEHNMJE dKMPBDOFJNA = new CIMCMEHNMJE();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void FMAPFICEPLO(uint JEKBCECGHJP)
	{
		PlayerPrefs.SetInt("PoolTagClicked_" + Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_" + JEKBCECGHJP, 1);
	}

	public void LDMBECBMCIK(uint APJEAGOCGHJ)
	{
		GKDFEIGLFDE = APJEAGOCGHJ;
	}

	private void GMIBDCLBKAJ(KKPPFFMNPJP FJIJPJEHALB)
	{
		if (FJIJPJEHALB.AKEFGDNLCMF == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, CEHEJLLMLCN> item in FJIJPJEHALB.AKEFGDNLCMF)
		{
			uint key = item.Key;
			CEHEJLLMLCN value = item.Value;
			OJEDEJFGANE.set_Item(key, new HashSet<uint>());
			FGEOBCBHLKG.set_Item(key, 0u);
			if (value == null)
			{
				continue;
			}
			FGEOBCBHLKG.set_Item(key, value.GOHDCAIMNLO);
			if (key == MGPKEEGHDLB())
			{
				LDMBECBMCIK(value.GOHDCAIMNLO);
			}
			foreach (uint item2 in value.CDLGLPAMBLK)
			{
				OJEDEJFGANE.get_Item(key).Add(item2);
			}
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main:MainGacha");
	}

	[CompilerGenerated]
	internal static void KBPKCMOPNLI(uint KOKKEMABOMA, ref PODOGJLCFMH P_1)
	{
		if (P_1.lack <= 0)
		{
			return;
		}
		int num = Singleton<EEDEOLNDCFF>.Instance.MCIMNHJEICE(KOKKEMABOMA);
		P_1.formerLack = P_1.lack;
		P_1.lack = Math.Max(0, P_1.lack - num);
		int num2 = P_1.formerLack - P_1.lack;
		if (num2 > 0)
		{
			if (!P_1.costMap.ContainsKey(KOKKEMABOMA))
			{
				P_1.costMap.Add(KOKKEMABOMA, (uint)num2);
			}
			else
			{
				P_1.costMap.get_Item(KOKKEMABOMA) += (uint)num2;
			}
		}
	}

	private void DMDCJMHMKHA(NMNEMADEBNG FJIJPJEHALB)
	{
		BFBHKIBNEJP = FJIJPJEHALB.NIGNAOPNOIE;
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main:MainGacha");
	}

	public List<(uint, uint)> AMHOJANNFEH()
	{
		List<(uint, uint)> list = new List<(uint, uint)>();
		uint num = MGPKEEGHDLB();
		if (num == 0)
		{
			return list;
		}
		FGGLLNOBHBB dataById = LKPKEOCIFAI.BDGJFILKKCP.GetDataById(num);
		if (dataById == null)
		{
			return list;
		}
		GKKMIAGNAHD gKKMIAGNAHD = null;
		foreach (uint item3 in dataById.BJHIGAPDGBP)
		{
			GKKMIAGNAHD dataById2 = LKPKEOCIFAI.MNAEMFFIOBD.GetDataById(item3);
			if (gKKMIAGNAHD == null || gKKMIAGNAHD.IEELGIJIDAL < dataById2.IEELGIJIDAL)
			{
				gKKMIAGNAHD = dataById2;
			}
		}
		if (gKKMIAGNAHD != null)
		{
			for (int i = 0; i < gKKMIAGNAHD.MJBEIBBKNIN.OMLJOLDNBOE.Count; i++)
			{
				uint item = gKKMIAGNAHD.MJBEIBBKNIN.OMLJOLDNBOE[i];
				uint item2 = gKKMIAGNAHD.MJBEIBBKNIN.DNKINNAGKKE[i];
				list.Add((item, item2));
			}
		}
		return list;
	}

	private void DFOCMGDJPMK(LCAEFADKBEH FJIJPJEHALB)
	{
		BFBHKIBNEJP = 0u;
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main:MainGacha");
	}

	public List<IOPEKEBOEMP> LGBNAPMIMOE(int LHKIBIICEFP)
	{
		List<IOPEKEBOEMP> list = new List<IOPEKEBOEMP>();
		if (BAHOLMDNHLJ.Count > (LHKIBIICEFP - 1) * 6)
		{
			for (int i = (LHKIBIICEFP - 1) * 6; i < Mathf.Min(BAHOLMDNHLJ.Count, LHKIBIICEFP * 6); i++)
			{
				list.Add(BAHOLMDNHLJ.get_Item(i));
			}
		}
		return list;
	}

	public int BCCHPFGFIJC()
	{
		return LKPKEOCIFAI.NFHGNKKDPII.GEDFHECLPBK;
	}

	public List<uint> PNDIDJCGLDF()
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		if (MGPKEEGHDLB() == 0)
		{
			return hashSet.ToList();
		}
		OJEDEJFGANE.TryGetValue(MGPKEEGHDLB(), out var value);
		FGEOBCBHLKG.TryGetValue(MGPKEEGHDLB(), out var value2);
		FGGLLNOBHBB dataById = LKPKEOCIFAI.BDGJFILKKCP.GetDataById(MGPKEEGHDLB());
		if (dataById == null)
		{
			return hashSet.ToList();
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			if ((value == null || !value.Contains(item)) && LKPKEOCIFAI.MNAEMFFIOBD.GetDataById(item).IEELGIJIDAL <= value2)
			{
				hashSet.Add(item);
			}
		}
		return hashSet.ToList();
	}

	public List<(uint, uint)> CECBABBLFCK()
	{
		List<uint> list = new List<uint>();
		List<(uint, uint)> list2 = new List<(uint, uint)>();
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		uint num = MGPKEEGHDLB();
		if (num == 0)
		{
			return list2;
		}
		OJEDEJFGANE.TryGetValue(num, out var value);
		FGEOBCBHLKG.TryGetValue(num, out var value2);
		FGGLLNOBHBB dataById = LKPKEOCIFAI.BDGJFILKKCP.GetDataById(num);
		if (dataById == null)
		{
			return list2;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			if (value != null && value.Contains(item))
			{
				continue;
			}
			GKKMIAGNAHD dataById2 = LKPKEOCIFAI.MNAEMFFIOBD.GetDataById(item);
			if (dataById2.IEELGIJIDAL > value2)
			{
				continue;
			}
			for (int i = 0; i < dataById2.MJBEIBBKNIN.OMLJOLDNBOE.Count; i++)
			{
				uint num2 = dataById2.MJBEIBBKNIN.OMLJOLDNBOE[i];
				uint num3 = dataById2.MJBEIBBKNIN.DNKINNAGKKE[i];
				if (!dictionary.ContainsKey(num2))
				{
					list.Add(num2);
					dictionary.set_Item(num2, num3);
				}
				else
				{
					dictionary.get_Item(num2) += num3;
				}
			}
		}
		foreach (uint item2 in list)
		{
			list2.Add((item2, dictionary.get_Item(item2)));
		}
		return list2;
	}

	public bool BGJFJMFCHPN()
	{
		if (MGPKEEGHDLB() == 0)
		{
			return false;
		}
		if (NONDICODIDG == 0L || AMLGGJFPBJP == 0L)
		{
			return false;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < NONDICODIDG)
		{
			return false;
		}
		if (num > AMLGGJFPBJP)
		{
			return false;
		}
		return true;
	}

	public uint IPOEECHHDKN(uint APJEAGOCGHJ, bool IFDJLIBOHFE = false)
	{
		uint num = MGPKEEGHDLB();
		FGGLLNOBHBB dataById = LKPKEOCIFAI.BDGJFILKKCP.GetDataById(num);
		if (dataById == null)
		{
			return 0u;
		}
		uint num2 = 0u;
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			GKKMIAGNAHD dataById2 = LKPKEOCIFAI.MNAEMFFIOBD.GetDataById(item);
			if (APJEAGOCGHJ >= dataById2.IEELGIJIDAL && (!IFDJLIBOHFE || APJEAGOCGHJ != dataById2.IEELGIJIDAL))
			{
				num2 = Math.Max(num2, dataById2.IEELGIJIDAL);
			}
		}
		if (num2 != 0)
		{
			return num2;
		}
		return 0u;
	}

	public void PFABBAGJOOD(uint IHCHOJFOAAJ, uint MCGOKBBEENO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PBJDOLAFKEA pBJDOLAFKEA = new PBJDOLAFKEA();
		pBJDOLAFKEA.BCHKCJMBCJF = IHCHOJFOAAJ;
		pBJDOLAFKEA.GNFLJCPKGBH = MCGOKBBEENO;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pBJDOLAFKEA, JJKNCOLEFOO);
	}

	public uint HCLDIJKILLJ(uint IHCHOJFOAAJ)
	{
		if (GADKPHGEMFF.ContainsKey(IHCHOJFOAAJ))
		{
			return GADKPHGEMFF.get_Item(IHCHOJFOAAJ);
		}
		return 0u;
	}

	public bool BPEKBJFKJHO(int BOGPDIFEPMG, PPFOGGEBJNC IDPFLGLLMFL, Action<int> JJKNCOLEFOO, out Dictionary<uint, uint> IMKPLHNLGFA)
	{
		IMKPLHNLGFA = new Dictionary<uint, uint>();
		PODOGJLCFMH pODOGJLCFMH = default;
		pODOGJLCFMH.costMap = IMKPLHNLGFA;
		pODOGJLCFMH.lack = BOGPDIFEPMG;
		pODOGJLCFMH.formerLack = BOGPDIFEPMG;
		foreach (uint item in IDPFLGLLMFL.AEADJFDDBCP)
		{
			KBPKCMOPNLI(item, ref pODOGJLCFMH);
		}
		KBPKCMOPNLI(IDPFLGLLMFL.HJIEKEMOAPE, ref pODOGJLCFMH);
		JJKNCOLEFOO?.Invoke(pODOGJLCFMH.lack);
		return pODOGJLCFMH.lack == 0;
	}

	private void HJDKAIFJILP(string MCKHOKCGENJ, int LHKIBIICEFP)
	{
		if (MCKHOKCGENJ == null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1403u, null);
			return;
		}
		if (string.IsNullOrEmpty(MCKHOKCGENJ))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1403u, null);
			return;
		}
		try
		{
			JsonData jsonData = JsonMapper.ToObject(MCKHOKCGENJ);
			JsonData jsonData2 = jsonData.get_Item("data").get_Item("list");
			string content = jsonData.get_Item("data").get_Item("next").ToString();
			if (jsonData2 == null)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1403u, null);
				return;
			}
			try
			{
				_ = jsonData2.Count;
				foreach (JsonData item in (IEnumerable)jsonData2)
				{
					IOPEKEBOEMP iOPEKEBOEMP = new IOPEKEBOEMP();
					iOPEKEBOEMP.BCHKCJMBCJF = uint.Parse(item.get_Item("pool_id").ToString());
					iOPEKEBOEMP.HFECNFHCGGM = uint.Parse(item.get_Item("item").ToString());
					iOPEKEBOEMP.JAJFKGGLGEN = long.Parse(item.get_Item("time").ToString());
					iOPEKEBOEMP.MBDABOECGJH = uint.Parse(item.get_Item("item_num").ToString());
					BAHOLMDNHLJ.Add(iOPEKEBOEMP);
				}
				Singleton<MessageSystemEx>.Instance.SendMessage(1403u, LHKIBIICEFP, content);
			}
			catch (Exception)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1403u, null);
			}
		}
		catch (Exception)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1403u, null);
		}
	}

	public uint JBJHPDHJJJM()
	{
		string[] array = LKPKEOCIFAI.HJEOEEHIBHG.JBJHPDHJJJM.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		if (int.Parse(array[0]) != -1)
		{
			return uint.Parse(array[1]);
		}
		return 0u;
	}

	public uint LNJKGBOJJID()
	{
		uint num = MGPKEEGHDLB();
		if (num == 0)
		{
			return 0u;
		}
		OJEDEJFGANE.TryGetValue(num, out var value);
		FGGLLNOBHBB dataById = LKPKEOCIFAI.BDGJFILKKCP.GetDataById(num);
		if (dataById == null)
		{
			return 0u;
		}
		uint result = 0u;
		uint num2 = 0u;
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			if (value == null || !value.Contains(item))
			{
				GKKMIAGNAHD dataById2 = LKPKEOCIFAI.MNAEMFFIOBD.GetDataById(item);
				if (num2 == 0 || num2 >= dataById2.IEELGIJIDAL)
				{
					result = item;
					num2 = dataById2.IEELGIJIDAL;
				}
			}
		}
		return result;
	}

	public void IDJEBOCOIAF(List<uint> JMPAMAHIFAE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NNKJJKLNBBC nNKJJKLNBBC = new NNKJJKLNBBC();
		foreach (uint item in JMPAMAHIFAE)
		{
			nNKJJKLNBBC.FNBBNBMIJLN.Add(item);
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nNKJJKLNBBC, JJKNCOLEFOO);
	}

	public void FNIOHCBMLJJ()
	{
		CFAGEAGKLIM = 0u;
	}

	public List<EPDEPFDGKEI> LDIBIJPAEDJ(bool LOMJKIOHGBP = false)
	{
		_ = PlatInfoConfig.TimeZoneDelta;
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		List<EPDEPFDGKEI> list = new List<EPDEPFDGKEI>();
		List<PPFOGGEBJNC> list2 = new List<PPFOGGEBJNC>();
		for (int i = 1; i < 8; i++)
		{
			if (i == 2)
			{
				continue;
			}
			MGBHEEDPGGI dataById = LKPKEOCIFAI.HNIGEBFBJFC.GetDataById(i);
			if (dataById == null)
			{
				continue;
			}
			foreach (uint item2 in dataById.BJHIGAPDGBP)
			{
				PPFOGGEBJNC dataById2 = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(item2, ignoreEmpty: true);
				if (dataById2 != null)
				{
					list2.Add(dataById2);
				}
			}
		}
		list.Clear();
		foreach (PPFOGGEBJNC item3 in list2)
		{
			EPDEPFDGKEI item = new EPDEPFDGKEI((int)item3.BJHIGAPDGBP);
			uint num2 = PGBAGBPBCHP(item3.BJHIGAPDGBP);
			if ((item3.GINCOJIAGKC == 0L || (item3.GINCOJIAGKC > num && item3.ACFFDNHHDGH < num)) && (item3.GGEOOOHMANB == 0 || item3.GGEOOOHMANB > num2))
			{
				list.Add(item);
			}
		}
		if (LOMJKIOHGBP)
		{
			list.Sort((EPDEPFDGKEI g1, EPDEPFDGKEI g2) =>
			{
				if (g1.NLCEOGLCJCH != 1 && g2.NLCEOGLCJCH != 1)
				{
					return g2.EJINJNLEOFD.CompareTo(g1.EJINJNLEOFD);
				}
				if (g1.NLCEOGLCJCH == 5 && g2.NLCEOGLCJCH == 1)
				{
					return -1;
				}
				if (g1.NLCEOGLCJCH == 1 && g2.NLCEOGLCJCH == 5)
				{
					return 1;
				}
				if (g1.NLCEOGLCJCH == 1 && g2.NLCEOGLCJCH != 1)
				{
					return -1;
				}
				return (g1.NLCEOGLCJCH != 1 && g2.NLCEOGLCJCH == 1) ? 1 : g2.EJINJNLEOFD.CompareTo(g1.EJINJNLEOFD);
			});
			return list;
		}
		return list.OrderByDescending((EPDEPFDGKEI l) => l.EJINJNLEOFD).ToList();
	}

	public static void CMNOLNILEEG()
	{
		Singleton<PlatformReviewUtils>.Instance.BMBEFIALDAC();
	}

	public bool GOHDJILCDKH(uint HGMGNPMEOIN)
	{
		if (MGPKEEGHDLB() == 0)
		{
			return false;
		}
		OJEDEJFGANE.TryGetValue(MGPKEEGHDLB(), out var value);
		return value?.Contains(HGMGNPMEOIN) ?? false;
	}

	public IECBCGLGBGM EJPMLIBEKFI(uint IHCHOJFOAAJ)
	{
		if (JLNILEJCEBI.ContainsKey(IHCHOJFOAAJ))
		{
			return JLNILEJCEBI.get_Item(IHCHOJFOAAJ);
		}
		return null;
	}

	public uint NPHOPELMIEJ()
	{
		uint num = MGPKEEGHDLB();
		if (num == 0)
		{
			return 0u;
		}
		FGEOBCBHLKG.TryGetValue(num, out var value);
		return value;
	}

	public void AGMOGIHKBMD(int JEKBCECGHJP)
	{
		if (JEKBCECGHJP != -1)
		{
			PlayerPrefs.SetInt("PoolPreviewed_" + Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_" + JEKBCECGHJP, 1);
		}
	}

	public void FGJDOEKCEGI(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DIFFNIMHBHE dIFFNIMHBHE = new DIFFNIMHBHE();
		dIFFNIMHBHE.BJHIGAPDGBP = IHCHOJFOAAJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dIFFNIMHBHE, JJKNCOLEFOO);
	}

	public int OOOGFDLMIFC()
	{
		return LKPKEOCIFAI.NFHGNKKDPII.BPCBEAIGEKN;
	}

	[IteratorStateMachine(typeof(LMHIKMKIOJG))]
	private IEnumerator ODHECECDAPF(int LHKIBIICEFP, int PAPJDGEPNMB, string DNLHJMMEGBO)
	{
		//yield-return decompiler failed: Could not find currentField
		return new LMHIKMKIOJG(0)
		{
			_003C_003E4__this = this,
			page = LHKIBIICEFP,
			type = PAPJDGEPNMB,
			nextStr = DNLHJMMEGBO
		};
	}

	public ADPPDKOGFJL FHIHDAMFHJD(uint IHCHOJFOAAJ)
	{
		if (LDMIPGBHMMD.ContainsKey(IHCHOJFOAAJ))
		{
			return LDMIPGBHMMD.get_Item((long)IHCHOJFOAAJ);
		}
		return null;
	}

	public void GBBNMGLJJOP()
	{
	}

	public uint IPOEECHHDKN()
	{
		return IPOEECHHDKN(NPHOPELMIEJ());
	}

	private void KGNKCANLFFI(GCNCDLDEFOI IHIJNGMLPPK)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1602u, null);
	}

	public void ADJDHLFIMHN(int IJCGJGJAMCN)
	{
		if (IJCGJGJAMCN.PDGJBGCPCDD())
		{
			uint num = Singleton<KILGDGPEMBF>.Instance.EDCBMGDOMME?.BJHIGAPDGBP ?? 0;
			FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(num);
			if (dataById != null && dataById.FJOHFBDLKDH.Count > 0)
			{
				BFBHKIBNEJP = dataById.FJOHFBDLKDH[0];
				NONDICODIDG = dataById.PJGLDKEOBNI;
				AMLGGJFPBJP = dataById.DPNEGCDHJHI;
			}
		}
	}

	public int BNIOPKHMODB()
	{
		return int.Parse(LKPKEOCIFAI.HJEOEEHIBHG.JBJHPDHJJJM.Split(FOLNGIKNDAM.JCPGMGCIBNJ)[0]);
	}

	private void JELBJONPGEB()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KEHMDGJBNCC>(AFKDMDMGOAJ.MsgScGachaAcquirement, JDOPJJGPFPO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MKNNMDHGJBJ>(AFKDMDMGOAJ.MsgScActivityAllList, HNOKNBPCOMO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KEJLMNEGOGD>(AFKDMDMGOAJ.MsgScGachaRecordReset, PBPDEELLKOF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MDBKEPFDAHK>(AFKDMDMGOAJ.MsgScGetGachaCounter, EIEAMIGLHGM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DAJKDEKEJJH>(AFKDMDMGOAJ.MsgScGetGachaOptionalReward, LMODCJDKOEH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GCNCDLDEFOI>(AFKDMDMGOAJ.MsgScGetGachaOptionalReward, KGNKCANLFFI);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JBGBPGKJAJC>(AFKDMDMGOAJ.MsgScGachaSelectUp, AAEKKEFCNAA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KKPPFFMNPJP>(AFKDMDMGOAJ.MsgScGetGachaCumulativeInfo, GMIBDCLBKAJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AGEHIDFGCLK>(AFKDMDMGOAJ.MsgScGachaCumulativeGetReward, PLJMIKFMPIJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NMNEMADEBNG>(AFKDMDMGOAJ.MsgScGachaCumulativeGroupStart, DMDCJMHMKHA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LCAEFADKBEH>(AFKDMDMGOAJ.MsgScGachaCumulativeGroupSettle, DFOCMGDJPMK);
	}

	public uint MGPKEEGHDLB()
	{
		return BFBHKIBNEJP;
	}

	public void DACBMJGCAPK()
	{
		JELBJONPGEB();
	}

	public void JPKIIJDFLKE(uint MMDPLJAANBI, Dictionary<uint, uint> JHNHGDPCHHB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<EEDEOLNDCFF>.Instance.JDBNGLNILAF(GNPEIJIEMJM: true);
		CAAEMOBIIPM cAAEMOBIIPM = new CAAEMOBIIPM();
		cAAEMOBIIPM.BCHKCJMBCJF = MMDPLJAANBI;
		foreach (KeyValuePair<uint, uint> item in JHNHGDPCHHB)
		{
			cAAEMOBIIPM.JINKPHMFNAN[item.Key] = item.Value;
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cAAEMOBIIPM, JJKNCOLEFOO);
	}

	public void LPGHBBNLIFA()
	{
		ONLKPHHKEAJ();
		DNMBGNEOJPI();
	}

	public long POOGHFMFHID()
	{
		return AMLGGJFPBJP;
	}

	private bool NOANLLGAKLG(KEHMDGJBNCC FJIJPJEHALB)
	{
		if (CAMFEKNPODP == 1)
		{
			return false;
		}
		bool flag = false;
		foreach (PGCEMCDNEJI item in FJIJPJEHALB.BGOBEEDFHOL)
		{
			if (LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item.HFECNFHCGGM).IILPPJKCLIO == 5)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			CAMFEKNPODP = 1u;
			return true;
		}
		return false;
	}

	public bool LABJAOOPEEP()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Gacha))
		{
			return false;
		}
		return BGJFJMFCHPN();
	}

	public static bool KCEFMFILNGE()
	{
		if (KBEBLHEANKM.LHPJEEKKJCE() && Application.platform == RuntimePlatform.Android)
		{
			return true;
		}
		if (KBEBLHEANKM.LHPJEEKKJCE() && Singleton<AccountNetCmdHandler>.Instance.IHIIGOEECNN())
		{
			LoggerHelper.Info("[IsNeedRequestPreview] pc steam");
			return true;
		}
		return false;
	}

	public void LMFOPNLJLOP(MapField<uint, uint> HJDHHFKMJEI, MapField<uint, uint> MGMJNEEPBHB, uint JBHKMMLEHEI, RepeatedField<bool> BIHOOBHOMMJ, MapField<uint, IECBCGLGBGM> KHHJBPLFMHG)
	{
		GADKPHGEMFF.Clear();
		foreach (KeyValuePair<uint, uint> item in HJDHHFKMJEI)
		{
			if (GADKPHGEMFF.ContainsKey(item.Key))
			{
				GADKPHGEMFF.set_Item(item.Key, item.Value);
			}
			else
			{
				GADKPHGEMFF.Add(item.Key, item.Value);
			}
		}
		MANEFPDHBEO.Clear();
		foreach (KeyValuePair<uint, uint> item2 in MGMJNEEPBHB)
		{
			if (MANEFPDHBEO.ContainsKey(item2.Key))
			{
				MANEFPDHBEO.set_Item(item2.Key, item2.Value);
			}
			else
			{
				MANEFPDHBEO.Add(item2.Key, item2.Value);
			}
		}
		JLNILEJCEBI.Clear();
		foreach (KeyValuePair<uint, IECBCGLGBGM> item3 in KHHJBPLFMHG)
		{
			if (JLNILEJCEBI.ContainsKey(item3.Key))
			{
				JLNILEJCEBI.set_Item(item3.Key, item3.Value);
			}
			else
			{
				JLNILEJCEBI.Add(item3.Key, item3.Value);
			}
		}
		PEOLAACDBOE = JBHKMMLEHEI;
		HOPFGCLOKJK = false;
		if (BIHOOBHOMMJ.Count >= 6 && BIHOOBHOMMJ[5])
		{
			HOPFGCLOKJK = true;
		}
	}

	private void PBPDEELLKOF(KEJLMNEGOGD FJIJPJEHALB)
	{
		foreach (KeyValuePair<uint, uint> item in GADKPHGEMFF)
		{
			_ = item;
		}
	}

	private void HNOKNBPCOMO(MKNNMDHGJBJ FJIJPJEHALB)
	{
		ADPPDKOGFJL[] array = global::BNOGCDNJEAB<ADPPDKOGFJL>.ILEAJJLLNBK(FJIJPJEHALB.PANNNCKPMGK);
		LDMIPGBHMMD.Clear();
		ADPPDKOGFJL[] array2 = array;
		foreach (ADPPDKOGFJL aDPPDKOGFJL in array2)
		{
			LDMIPGBHMMD.set_Item(aDPPDKOGFJL.BJHIGAPDGBP, aDPPDKOGFJL);
		}
	}

	public bool JLBJDKJIILK(uint BNGBDKFKIFH)
	{
		if (!LABJAOOPEEP())
		{
			return false;
		}
		return LKPKEOCIFAI.JLKGPJGJDLH.GetDataById(MGPKEEGHDLB())?.MMDPLJAANBI.Contains(BNGBDKFKIFH) ?? false;
	}

	public void CDMDCNAIMFD()
	{
		FNIOHCBMLJJ();
		JEOOIECEMAO = JBJHPDHJJJM() - CFAGEAGKLIM;
	}

	public void MDOPGEIPOCD(uint MHMKILDDPBC)
	{
	}

	public bool KGJPLIIPIBB(uint GHKGFMEAKCM)
	{
		if (!PlayerPrefs.HasKey("PoolTagClicked_" + Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_" + GHKGFMEAKCM))
		{
			return true;
		}
		return false;
	}

	private void DNMBGNEOJPI()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KEHMDGJBNCC>(AFKDMDMGOAJ.MsgScGachaAcquirement, JDOPJJGPFPO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MKNNMDHGJBJ>(AFKDMDMGOAJ.MsgScActivityAllList, HNOKNBPCOMO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KEJLMNEGOGD>(AFKDMDMGOAJ.MsgScGachaRecordReset, PBPDEELLKOF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MDBKEPFDAHK>(AFKDMDMGOAJ.MsgScGetGachaCounter, EIEAMIGLHGM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DAJKDEKEJJH>(AFKDMDMGOAJ.MsgScGetGachaOptionalReward, LMODCJDKOEH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GCNCDLDEFOI>(AFKDMDMGOAJ.MsgScGachaGetSsr, KGNKCANLFFI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JBGBPGKJAJC>(AFKDMDMGOAJ.MsgScGachaSelectUp, AAEKKEFCNAA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KKPPFFMNPJP>(AFKDMDMGOAJ.MsgScGetGachaCumulativeInfo, GMIBDCLBKAJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AGEHIDFGCLK>(AFKDMDMGOAJ.MsgScGachaCumulativeGetReward, PLJMIKFMPIJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NMNEMADEBNG>(AFKDMDMGOAJ.MsgScGachaCumulativeGroupStart, DMDCJMHMKHA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LCAEFADKBEH>(AFKDMDMGOAJ.MsgScGachaCumulativeGroupSettle, DFOCMGDJPMK);
	}

	public int MAIFJPCNBGP()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Gacha))
		{
			return 0;
		}
		List<EPDEPFDGKEI> list = LDIBIJPAEDJ();
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			EPDEPFDGKEI ePDEPFDGKEI = list.get_Item(i);
			if (ePDEPFDGKEI.NLCEOGLCJCH == 3 && !FLMMPHGBCPG((int)ePDEPFDGKEI.CNDOPKAALBE))
			{
				num++;
			}
		}
		return num;
	}

	public void GNEAJIAJPJK(uint MMDPLJAANBI, Dictionary<uint, uint> JHNHGDPCHHB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<EEDEOLNDCFF>.Instance.JDBNGLNILAF(GNPEIJIEMJM: true);
		JOCEDONEGPP jOCEDONEGPP = new JOCEDONEGPP();
		jOCEDONEGPP.BCHKCJMBCJF = MMDPLJAANBI;
		foreach (KeyValuePair<uint, uint> item in JHNHGDPCHHB)
		{
			jOCEDONEGPP.JINKPHMFNAN[item.Key] = item.Value;
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jOCEDONEGPP, JJKNCOLEFOO);
	}

	public void DCMLBHFFLJI(uint NKPJOIAIDCJ, uint INBEPFFJIJG)
	{
		if (!FGEOBCBHLKG.ContainsKey(NKPJOIAIDCJ))
		{
			FGEOBCBHLKG.set_Item(NKPJOIAIDCJ, INBEPFFJIJG);
		}
		else
		{
			FGEOBCBHLKG.get_Item(NKPJOIAIDCJ) += INBEPFFJIJG;
		}
	}

	public uint MCEKCOGNDLO()
	{
		uint num = MGPKEEGHDLB();
		FGGLLNOBHBB dataById = LKPKEOCIFAI.BDGJFILKKCP.GetDataById(num);
		if (dataById == null)
		{
			return 0u;
		}
		uint num2 = NPHOPELMIEJ();
		uint num3 = uint.MaxValue;
		uint num4 = 0u;
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			GKKMIAGNAHD dataById2 = LKPKEOCIFAI.MNAEMFFIOBD.GetDataById(item);
			num4 = Math.Max(num4, dataById2.IEELGIJIDAL);
			if (num2 < dataById2.IEELGIJIDAL)
			{
				num3 = Math.Min(num3, dataById2.IEELGIJIDAL);
			}
		}
		if (num3 != uint.MaxValue)
		{
			return num3;
		}
		return num4;
	}

	public void EDNHMNNDKKK(int LHKIBIICEFP, int PAPJDGEPNMB, string GCJPMPHCKAN = null)
	{
		GameRoot.Instance.StartCoroutine(ODHECECDAPF(LHKIBIICEFP, PAPJDGEPNMB, GCJPMPHCKAN));
	}

	public void MNKDEBJAGOC(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DHMEONJPFEP dKMPBDOFJNA = new DHMEONJPFEP();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool KGJPLIIPIBB()
	{
		foreach (EPDEPFDGKEI item in LDIBIJPAEDJ())
		{
			if ((item.NLCEOGLCJCH == 3 || item.NLCEOGLCJCH == 4) && !PlayerPrefs.HasKey("PoolTagClicked_" + Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_" + item.CNDOPKAALBE))
			{
				return true;
			}
		}
		return false;
	}

	public string JKCABJKJHFH(uint KFHKDLHKMLC)
	{
		if (LKPKEOCIFAI.GJBEGBIIAGH.GetDataById((int)KFHKDLHKMLC) != null)
		{
			return JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById((int)KFHKDLHKMLC).NHIJNFCHPLL);
		}
		LoggerHelper.Error("没有hint_id:" + KFHKDLHKMLC);
		return "UnKnown";
	}

	private void JDOPJJGPFPO(KEHMDGJBNCC FJIJPJEHALB)
	{
		NNNEOBNMAFL CS_0024_003C_003E8__locals2 = new NNNEOBNMAFL();
		if (KBEBLHEANKM.LHPJEEKKJCE() && KBEBLHEANKM.OKNPILEHHAG())
		{
			FBKLAJECODJ(FJIJPJEHALB);
			if (NOANLLGAKLG(FJIJPJEHALB))
			{
				string[] param = new string[1] { Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString() };
				Singlet<PlatformLoginManager>.Instance.StatsEvent("stdhour3", param);
			}
		}
		CS_0024_003C_003E8__locals2.rnd = new System.Random();
		FJIJPJEHALB.BGOBEEDFHOL.OrderBy((PGCEMCDNEJI x) => CS_0024_003C_003E8__locals2.rnd.Next()).ToArray();
		foreach (KeyValuePair<uint, uint> item in FJIJPJEHALB.IEFCFMELAHH)
		{
			GADKPHGEMFF.set_Item(item.Key, item.Value);
		}
		if (MANEFPDHBEO.ContainsKey(FJIJPJEHALB.BCHKCJMBCJF))
		{
			MANEFPDHBEO.get_Item(FJIJPJEHALB.BCHKCJMBCJF) += FJIJPJEHALB.GOHDCAIMNLO;
		}
		else
		{
			MANEFPDHBEO.set_Item(FJIJPJEHALB.BCHKCJMBCJF, FJIJPJEHALB.GOHDCAIMNLO);
		}
		if (FJIJPJEHALB.FDDLILPKBME && JLNILEJCEBI.ContainsKey(FJIJPJEHALB.BCHKCJMBCJF))
		{
			JLNILEJCEBI.get_Item(FJIJPJEHALB.BCHKCJMBCJF).FDDLILPKBME = true;
		}
		PEOLAACDBOE = FJIJPJEHALB.PEOLAACDBOE;
		IACBPLCLAPG = FJIJPJEHALB.BGOBEEDFHOL;
		bool flag = false;
		if (LABJAOOPEEP() && FJIJPJEHALB.FALNDIIHIIK != null)
		{
			foreach (uint item2 in FJIJPJEHALB.FALNDIIHIIK)
			{
				if (FJIJPJEHALB.GOHDCAIMNLO != 0)
				{
					flag = true;
				}
				DCMLBHFFLJI(item2, FJIJPJEHALB.GOHDCAIMNLO);
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(new DNJBEJGCEKM(120001u, FJIJPJEHALB.BCHKCJMBCJF, FJIJPJEHALB.BGOBEEDFHOL));
		Singleton<MessageSystemEx>.Instance.SendMessage(301075u, FJIJPJEHALB.BCHKCJMBCJF, FJIJPJEHALB.BGOBEEDFHOL);
		if (flag)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(42202u, FJIJPJEHALB.BCHKCJMBCJF, FJIJPJEHALB.BGOBEEDFHOL);
		}
		Singleton<DFPIPJGBAHF>.Instance.OOEAMHDELID(FJIJPJEHALB.BCHKCJMBCJF, FJIJPJEHALB.CDIMMLAGOKL);
	}
}
