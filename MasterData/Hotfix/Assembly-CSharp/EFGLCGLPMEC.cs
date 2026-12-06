using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;
using UnityEngine;

public class EFGLCGLPMEC : Singleton<EFGLCGLPMEC>
{
	public sealed class FFHPMIIIBDM
	{
		public uint LDMADIIBOKI;

		public readonly Dictionary<uint, ulong> FJCKKPPFOEF = new Dictionary<uint, ulong>();

		public readonly Dictionary<uint, ulong> DFDEDHOOLKL = new Dictionary<uint, ulong>();

		public MPIJAONDIEH IDOCNJHNPGC()
		{
			MPIJAONDIEH mPIJAONDIEH = new MPIJAONDIEH
			{
				BKGGEFEJHCM = LDMADIIBOKI
			};
			foreach (KeyValuePair<uint, ulong> item in FJCKKPPFOEF)
			{
				mPIJAONDIEH.OLDCFFCHHMK.Add(item.Key, item.Value);
			}
			foreach (KeyValuePair<uint, ulong> item2 in DFDEDHOOLKL)
			{
				mPIJAONDIEH.HPILIGMCEDM.Add(item2.Key, item2.Value);
			}
			return mPIJAONDIEH;
		}

		public FFHPMIIIBDM(FFHPMIIIBDM FKFLCBDOJNP)
		{
			LDMADIIBOKI = FKFLCBDOJNP.LDMADIIBOKI;
			FJCKKPPFOEF = new Dictionary<uint, ulong>(FKFLCBDOJNP.FJCKKPPFOEF);
			DFDEDHOOLKL = new Dictionary<uint, ulong>(FKFLCBDOJNP.DFDEDHOOLKL);
		}

		public FFHPMIIIBDM()
		{
		}
	}

	[CompilerGenerated]
	private sealed class EDKDINNDDFG
	{
		public EFGLCGLPMEC _003C_003E4__this;

		public FPMEMJGMAJF callback;

		public EDKDINNDDFG()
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

		internal void EDGFFBDFHKK(int code)
		{
			bool flag = code == -1000001 && _003C_003E4__this.HLMNGGHKKHG;
			if (!flag)
			{
				_003C_003E4__this.HLMNGGHKKHG = false;
			}
			callback?.Invoke(flag ? (-1000001) : (-1000002));
		}
	}

	[CompilerGenerated]
	private sealed class IJGIIHEDGLC
	{
		public TaskCompletionSource<bool> completion;

		public IJGIIHEDGLC()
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

		internal void EEHHEKHBONO(int code)
		{
			completion.TrySetResult(code == -1000001);
		}
	}

	[CompilerGenerated]
	private sealed class NAALFJAGEJC
	{
		public TaskCompletionSource<AFJEGJKEHON> completion;

		public EFGLCGLPMEC _003C_003E4__this;

		public NAALFJAGEJC()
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

		internal void CEJMBEMFAJN(int code)
		{
			AFJEGJKEHON lAIGFHOENLP = _003C_003E4__this.LAIGFHOENLP;
			_003C_003E4__this.LAIGFHOENLP = null;
			completion.TrySetResult((code == -1000001) ? lAIGFHOENLP : null);
		}
	}

	[CompilerGenerated]
	private sealed class BPFJNDHMDEJ
	{
		public TaskCompletionSource<bool> completion;

		public BPFJNDHMDEJ()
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

		internal void KOANBDBKENL(int code)
		{
			completion.TrySetResult(code == -1000001);
		}
	}

	[CompilerGenerated]
	private sealed class CMIDJKNHECP
	{
		public TaskCompletionSource<bool> completion;

		internal void OIJHDCLJMGH(int code)
		{
			completion.TrySetResult(code == -1000001);
		}

		public CMIDJKNHECP()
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
	private sealed class LDLCIIEDIJM
	{
		public uint roomId;

		public LDLCIIEDIJM()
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

		internal bool NPIFICPOJPH(HGOCGFLJGEH p)
		{
			if (p.FGGOFDJBDKM == roomId)
			{
				return PBJFIPOECLP(p);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class KKDGIFFFGAD
	{
		public uint excludeRoomId;

		internal bool CFFPHIJKLFM(KIDLKBDFPBL entry)
		{
			if (entry.HJPKPEDKABM == ANKIMELBECF.CustomRoom)
			{
				return entry.IDCDOBMGOKG != excludeRoomId;
			}
			return false;
		}

		public KKDGIFFFGAD()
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
	private sealed class NIOCCJJAOAH : IEnumerable<IKGPNNIONDB>, IEnumerable, IEnumerator<IKGPNNIONDB>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private IKGPNNIONDB _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public EFGLCGLPMEC _003C_003E4__this;

		private List<AIGPGMOFHLN>.Enumerator _003C_003E7__wrap1;

		private Dictionary<uint, NIEGLFOPNPO>.Enumerator _003C_003E7__wrap2;

		IKGPNNIONDB IEnumerator<IKGPNNIONDB>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0006: Stack underflow*/ >= (nint)((IntPtr[])/*Error near IL_0004: Stack underflow*/)[6])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0006: Stack underflow*/ >= (nint)((IntPtr[])/*Error near IL_0004: Stack underflow*/)[6])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<IKGPNNIONDB>)this).GetEnumerator();
		}

		private void LPPHLEGPGFA()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap2/*cast due to constrained. prefix*/).Dispose();
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			switch (_003C_003E1__state)
			{
			case -3:
			case 1:
				try
				{
					break;
				}
				finally
				{
					CFLOAMBEKHM();
				}
			case -4:
			case 2:
				try
				{
					break;
				}
				finally
				{
					LPPHLEGPGFA();
				}
			case -2:
			case -1:
			case 0:
				break;
			}
		}

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				EFGLCGLPMEC eFGLCGLPMEC = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					LKPKEOCIFAI.DAMPFBEGHME.ForcePreLoadAll();
					_003C_003E7__wrap1 = LKPKEOCIFAI.DAMPFBEGHME.GetList().GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_00fd;
				case 1:
					_003C_003E1__state = -3;
					goto IL_00fd;
				case 2:
					{
						_003C_003E1__state = -4;
						break;
					}
					IL_00fd:
					while (_003C_003E7__wrap1.MoveNext())
					{
						AIGPGMOFHLN current = _003C_003E7__wrap1.Current;
						if (HOMJKCMHFCE.LCKCNCHCODK(current.IHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.LobbyCustomWall))
						{
							IHLIMPKMAMA dataById = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(current.IHCHOJFOAAJ);
							if (dataById != null && !dataById.GBPGEPLGCIK && LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.IGODHGLMPKI) != null && Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.IGODHGLMPKI, 0L) > 0)
							{
								_003C_003E2__current = new IKGPNNIONDB(dataById)
								{
									HDOJJLEPBFK = eFGLCGLPMEC.CCONDIILEAO(dataById.HGPIFEECAEE)
								};
								_003C_003E1__state = 1;
								return true;
							}
						}
					}
					CFLOAMBEKHM();
					_003C_003E7__wrap1 = default;
					_003C_003E7__wrap2 = eFGLCGLPMEC.MPLGENBNAEO.GetEnumerator();
					_003C_003E1__state = -4;
					break;
				}
				while (_003C_003E7__wrap2.MoveNext())
				{
					KeyValuePair<uint, NIEGLFOPNPO> current2 = _003C_003E7__wrap2.Current;
					IHLIMPKMAMA dataById2 = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(current2.Value.GCOIMLPPGIH);
					if (dataById2 != null)
					{
						_003C_003E2__current = new IKGPNNIONDB(dataById2, current2.Key)
						{
							HDOJJLEPBFK = eFGLCGLPMEC.CCONDIILEAO(dataById2.HGPIFEECAEE, current2.Key)
						};
						_003C_003E1__state = 2;
						return true;
					}
				}
				LPPHLEGPGFA();
				_003C_003E7__wrap2 = default;
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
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

		[DebuggerHidden]
		IEnumerator<IKGPNNIONDB> IEnumerable<IKGPNNIONDB>.GetEnumerator()
		{
			NIOCCJJAOAH result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new NIOCCJJAOAH(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			return result;
		}

		[DebuggerHidden]
		public NIOCCJJAOAH(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}
	}

	[CompilerGenerated]
	private sealed class CFPAMKONJFG
	{
		public EFGLCGLPMEC _003C_003E4__this;

		public uint wallId;

		public uint backgroundId;

		public FPMEMJGMAJF callback;

		internal void NBJLJPAJGED(int o)
		{
			_003C_003E4__this.LEHAPMHPIKM.Remove(wallId);
			if (o == -1000001)
			{
				uint key = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(wallId).ONFNKGIOIAH;
				_003C_003E4__this.BAIJJDBIOEF.Remove(wallId);
				_003C_003E4__this.PBIOJNMJBFO++;
				_003C_003E4__this.GILEHBMCMHA();
				_003C_003E4__this.CBIKMBBBNNM.set_Item(key, backgroundId);
			}
			callback?.Invoke(o);
		}

		public CFPAMKONJFG()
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

	private readonly Dictionary<uint, bool> EJIEBDPKHGL = new Dictionary<uint, bool>();

	private readonly HashSet<uint> LEHAPMHPIKM = new HashSet<uint>();

	private bool INCJCAEMALF;

	private uint? MCCNDMCAPGK;

	[CompilerGenerated]
	private bool GBMJKABKCJK__BackingField;

	private int PBIOJNMJBFO;

	private AFJEGJKEHON LAIGFHOENLP;

	private Task<bool> LKPDFMEFDBJ;

	private int GBDFDFKEPIO;

	private string PKBNBDOCMEM;

	private Dictionary<uint, FFHPMIIIBDM> BAIJJDBIOEF = new Dictionary<uint, FFHPMIIIBDM>();

	private readonly LHGCLLBFHPI KIGJALPNCGE = new LHGCLLBFHPI();

	private bool HALPOFLJDIM;

	private bool AHOCCFMCMMC;

	private Dictionary<(uint itemId, uint guid), int> OABAAGNAIJA = new Dictionary<(uint, uint), int>();

	private Dictionary<uint, List<uint>> HOJPAHMOBHD = new Dictionary<uint, List<uint>>();

	private Dictionary<uint, Dictionary<int, uint>> JJCCDPKCJNJ = new Dictionary<uint, Dictionary<int, uint>>();

	private Dictionary<uint, uint> CBIKMBBBNNM = new Dictionary<uint, uint>();

	private Dictionary<uint, StickerWall> PHICGMNDGEG = new Dictionary<uint, StickerWall>();

	private Dictionary<uint, NIEGLFOPNPO> MPLGENBNAEO = new Dictionary<uint, NIEGLFOPNPO>();

	public static int IBCOPJFNOFO = 0;

	private ANPEJKABBJA FLNALGHCFJD;

	public static string CKBKMOABMIC = "newWallDataKey";

	public static string OMEDLGMJMHE = "newGunDataKey";

	public static string PKDDFMLGIKN = "newOrnamentDataKey";

	private const string NBCIBGNPNGJ = "newSpecialEmojiDataKey";

	private const int HNDLKIKENMH = 0;

	private const int KCBNNBABBEK = 1;

	private bool EMJPLEPDHBI
	{
		get
		{
			if (INCJCAEMALF)
			{
				return Singleton<FBMILMFLJFI>.Instance.KDPEOLDOFIM == OPAIOHOAACK.Lobby;
			}
			return false;
		}
	}

	public bool HLMNGGHKKHG
	{
		[CompilerGenerated]
		get
		{
			return GBMJKABKCJK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GBMJKABKCJK__BackingField = value;
		}
	}

	public bool KIAOJMPCGOB
	{
		get
		{
			if (LKPDFMEFDBJ != null)
			{
				return !LKPDFMEFDBJ.IsCompleted;
			}
			return false;
		}
	}

	public string PGHIFDEPJLF
	{
		get
		{
			if (!FKOBAHKLGFP)
			{
				return PKBNBDOCMEM;
			}
			return null;
		}
	}

	public Dictionary<uint, FFHPMIIIBDM> EBFPFMFPMDH => BAIJJDBIOEF;

	public bool FKOBAHKLGFP => KIGJALPNCGE.CJMIODAMPAK;

	public IReadOnlyList<KIDLKBDFPBL> MKGCHJJMDPI => KIGJALPNCGE.DAMPCBNJJKK;

	public event Action OEDJIJDFBKB;

	public void MCMAOJFLNDA(uint FCPGFIFHLFO)
	{
		LFJPPLHICKH(FCPGFIFHLFO);
	}

	public void GOOBFHNAEJB(ANPEJKABBJA PAAMEFLHNON, uint IOFIAEPHKGL, FFHPMIIIBDM JDEPGPMNDLF)
	{
		Dictionary<uint, FFHPMIIIBDM> mNJJABOCLPM = new Dictionary<uint, FFHPMIIIBDM>(BAIJJDBIOEF) { [IOFIAEPHKGL] = JDEPGPMNDLF };
		LENFDMGHBDN(PAAMEFLHNON, mNJJABOCLPM);
	}

	private void NAPDKNLAKCF()
	{
		if (LobbyHelper.CPNLJKGNMAK() && Singleton<EDKIFPKEJCF>.Instance.OCBFCECEKHL("Main/Lobby/LobbyCustomWall") != null)
		{
			Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("Main/Lobby/LobbyCustomWall");
		}
	}

	public void EPFMIFCFAGL(uint FCPGFIFHLFO)
	{
		PHICGMNDGEG.Remove(FCPGFIFHLFO);
	}

	public static uint NJEBHJLFHLA(uint HDJGMLMGAGK)
	{
		IBCOPJFNOFO++;
		return (uint)IBCOPJFNOFO + HDJGMLMGAGK * 100000;
	}

	private bool KKBMGBPPNPF(uint FCPGFIFHLFO)
	{
		bool flag = false;
		uint num = 0u;
		foreach (BEJOBBHMBNI item in LKPKEOCIFAI.BIGAMEPBFIF.GetList())
		{
			if (item.ONFNKGIOIAH == FCPGFIFHLFO)
			{
				num = item.HJPHJMMIAGJ;
				break;
			}
		}
		if (num == 0)
		{
			return false;
		}
		LKPKEOCIFAI.DAMPFBEGHME.ForcePreLoadAll();
		List<AIGPGMOFHLN> list = LKPKEOCIFAI.DAMPFBEGHME.GetList().ToList();
		JNPMBMOANCH dataById = LKPKEOCIFAI.FOBIDBHMBFK.GetDataById(51L, ignoreEmpty: true);
		if (dataById != null)
		{
			for (int num2 = list.Count - 1; num2 >= 0; num2--)
			{
				foreach (uint item2 in dataById.BJHIGAPDGBP)
				{
					if (LKPKEOCIFAI.KBOPGFPGOIA.GetDataById(item2).LNJFNFJHPJH == list.get_Item(num2).IHCHOJFOAAJ && !HOMJKCMHFCE.LCKCNCHCODK(list.get_Item(num2).IHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.LobbyCustomWall))
					{
						list.RemoveAt(num2);
						break;
					}
				}
			}
		}
		foreach (AIGPGMOFHLN item3 in list)
		{
			IHLIMPKMAMA dataById2 = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(item3.IHCHOJFOAAJ);
			if (LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById2.IGODHGLMPKI) != null && dataById2.JDEPGPMNDLF.Contains(num) && !dataById2.GBPGEPLGCIK)
			{
				bool flag2 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById2.IGODHGLMPKI, 0L) <= 0;
				bool flag3 = CCONDIILEAO(dataById2.HGPIFEECAEE);
				AIGPGMOFHLN dataById3 = LKPKEOCIFAI.DAMPFBEGHME.GetDataById(dataById2.HGPIFEECAEE);
				if ((dataById3 != null && dataById3.PNAHHJMGAPC && !flag2) & flag3)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag && MPLGENBNAEO != null && MPLGENBNAEO.Count > 0)
		{
			foreach (KeyValuePair<uint, NIEGLFOPNPO> item4 in MPLGENBNAEO)
			{
				IHLIMPKMAMA dataById4 = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(item4.Value.GCOIMLPPGIH);
				if (dataById4.JDEPGPMNDLF.Contains(num))
				{
					bool flag4 = CCONDIILEAO(dataById4.HGPIFEECAEE, item4.Key);
					if ((LKPKEOCIFAI.DAMPFBEGHME.GetDataById(dataById4.HGPIFEECAEE)?.PNAHHJMGAPC ?? false) & flag4)
					{
						flag = true;
						break;
					}
				}
			}
		}
		if (!flag)
		{
			LKPKEOCIFAI.JHDPPJJBEMI.ForcePreLoadAll();
			foreach (IHLIMPKMAMA item5 in LKPKEOCIFAI.JHDPPJJBEMI.GetList())
			{
				if (item5.PAPJDGEPNMB == 3 && item5.JDEPGPMNDLF.Contains(num) && HOHDBKKLJJE(item5.HGPIFEECAEE))
				{
					flag = true;
					break;
				}
			}
		}
		return flag;
	}

	private void ACECKGDHILH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PHICGMNDGEG.Clear();
		OLKEMJOJPGM();
	}

	public void OEGEDLDBAII()
	{
		KIGJALPNCGE.KLHCJCNOCMH();
		OEDJIJDFBKB?.Invoke();
	}

	private void BEELJPFHPGB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA == null || DKMPBDOFJNA.PGLIFEADPLM == null)
		{
			return;
		}
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		bool flag = false;
		LKPKEOCIFAI.JHDPPJJBEMI.ForcePreLoadAll();
		foreach (IHLIMPKMAMA item in LKPKEOCIFAI.JHDPPJJBEMI.GetList())
		{
			bool num2 = item.PAPJDGEPNMB == 2 && item.IGODHGLMPKI == num;
			bool flag2 = item.PAPJDGEPNMB == 3 && item.CICBJAGANKJ == num;
			if (num2 || flag2)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			NAPDKNLAKCF();
		}
	}

	public void JOIJPDBHEMC(uint HDJGMLMGAGK, uint FODFCDFMHCG = 0u)
	{
		(uint, uint) key = AKAJPMODIMI(HDJGMLMGAGK, FODFCDFMHCG);
		if (key.Item1 != 0 || key.Item2 != 0)
		{
			OABAAGNAIJA.TryGetValue(key, out var value);
			OABAAGNAIJA.set_Item(key, value + 1);
		}
	}

	public void FKKPEDHGLOM(GLONNFAODGD DMLAAAJAFLL)
	{
		MPLGENBNAEO.Clear();
		foreach (KeyValuePair<uint, NIEGLFOPNPO> item in DMLAAAJAFLL.NGNOGMOAOKE)
		{
			MPLGENBNAEO.Add(item.Key, item.Value);
		}
		CMEPMCLNOIN();
		NAPDKNLAKCF();
	}

	public void PMICCDCNOBC(uint FCPGFIFHLFO, ushort HDJGMLMGAGK, bool GOHFOOOKGFM, ushort PHNBJCKBHEH, ushort LLKOLAIIBDB)
	{
		uint item = CKGOHEAIACG.PGEKHOOALDI(HDJGMLMGAGK, PHNBJCKBHEH, GOHFOOOKGFM, LLKOLAIIBDB);
		HOJPAHMOBHD.get_Item(FCPGFIFHLFO).Add(item);
	}

	public void IEFNENFAEOJ(uint IOFIAEPHKGL, Dictionary<uint, uint> LFDMOFIHHII, StickerWall GJFAMFFNEFE, uint LDMADIIBOKI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CFPAMKONJFG CS_0024_003C_003E8__locals30 = new CFPAMKONJFG();
		CS_0024_003C_003E8__locals30._003C_003E4__this = this;
		CS_0024_003C_003E8__locals30.wallId = IOFIAEPHKGL;
		CS_0024_003C_003E8__locals30.backgroundId = LDMADIIBOKI;
		CS_0024_003C_003E8__locals30.callback = JJKNCOLEFOO;
		if (BHFPCLOIOHM(CS_0024_003C_003E8__locals30.wallId))
		{
			PDOCNHDPILG.DLPJCGHFIBL(LCHIIKEKINL.GLPHGBFGOAC);
			CS_0024_003C_003E8__locals30.callback?.Invoke(-1000002);
			return;
		}
		if (!FKOBAHKLGFP)
		{
			PDOCNHDPILG.DLPJCGHFIBL(LCHIIKEKINL.MHPNEHELABA);
			CS_0024_003C_003E8__locals30.callback?.Invoke(-1000002);
			return;
		}
		ANPEJKABBJA aNPEJKABBJA = BNBIEELLEML.MNCMHKPLCMO(FLNALGHCFJD);
		uint key = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
		if (!aNPEJKABBJA.JHBJIBCCILG.TryGetValue(key, out var value))
		{
			value = new FOGKDJMNAMG();
			aNPEJKABBJA.JHBJIBCCILG[key] = value;
		}
		MapField<uint, BMCDGBPFMNH> mapField = value.DDOHBPOFMJF;
		mapField[CS_0024_003C_003E8__locals30.wallId] = new BMCDGBPFMNH();
		mapField[CS_0024_003C_003E8__locals30.wallId].BKGGEFEJHCM = CS_0024_003C_003E8__locals30.backgroundId;
		if (LFDMOFIHHII.Count > 0)
		{
			List<uint> list = LFDMOFIHHII.Values.ToList();
			List<uint> list2 = LFDMOFIHHII.Keys.ToList();
			RepeatedField<uint> repeatedField = mapField[CS_0024_003C_003E8__locals30.wallId].KCAMJGOCJMB;
			repeatedField.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				StickerClickDragItem stickerClickDragItem = GJFAMFFNEFE.NEPICPPLLFL(list2.get_Item(i));
				if (stickerClickDragItem != null && stickerClickDragItem.OKLIOBFOMNI)
				{
					mapField[CS_0024_003C_003E8__locals30.wallId].JHPOKIEFDAF.Add(list2.get_Item(i), list.get_Item(i));
				}
				else
				{
					repeatedField.Add(list.get_Item(i));
				}
			}
		}
		if (!AGGMDMNKJMA(aNPEJKABBJA, Singleton<ELCLECKEIGP>.Instance.DAFNBMLAGDC().Values.SelectMany((Dictionary<uint, HGOCGFLJGEH> room) => room.Values), null, null, CS_0024_003C_003E8__locals30.wallId))
		{
			PDOCNHDPILG.LMNJKPJOPIG(810171);
			CS_0024_003C_003E8__locals30.callback?.Invoke(-10015);
			return;
		}
		HGIKLFEAPPN dKMPBDOFJNA = new HGIKLFEAPPN
		{
			HHBIILALFBA = aNPEJKABBJA
		};
		if (!LEHAPMHPIKM.Add(CS_0024_003C_003E8__locals30.wallId))
		{
			CS_0024_003C_003E8__locals30.callback?.Invoke(-1000002);
			return;
		}
		try
		{
			if (Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, (int o) =>
			{
				CS_0024_003C_003E8__locals30._003C_003E4__this.LEHAPMHPIKM.Remove(CS_0024_003C_003E8__locals30.wallId);
				if (o == -1000001)
				{
					uint key2 = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(CS_0024_003C_003E8__locals30.wallId).ONFNKGIOIAH;
					CS_0024_003C_003E8__locals30._003C_003E4__this.BAIJJDBIOEF.Remove(CS_0024_003C_003E8__locals30.wallId);
					CS_0024_003C_003E8__locals30._003C_003E4__this.PBIOJNMJBFO = CS_0024_003C_003E8__locals30._003C_003E4__this.PBIOJNMJBFO + 1;
					CS_0024_003C_003E8__locals30._003C_003E4__this.GILEHBMCMHA();
					CS_0024_003C_003E8__locals30._003C_003E4__this.CBIKMBBBNNM.set_Item(key2, CS_0024_003C_003E8__locals30.backgroundId);
				}
				CS_0024_003C_003E8__locals30.callback?.Invoke(o);
			}) == 0)
			{
				LEHAPMHPIKM.Remove(CS_0024_003C_003E8__locals30.wallId);
				CS_0024_003C_003E8__locals30.callback?.Invoke(-1000002);
			}
		}
		catch
		{
			LEHAPMHPIKM.Remove(CS_0024_003C_003E8__locals30.wallId);
			throw;
		}
	}

	public void JPDHLFFMHFN()
	{
		NEOFFEPHPGL();
		INCJCAEMALF = true;
	}

	public void CMEPMCLNOIN()
	{
		foreach (IKGPNNIONDB item in KBJNMPNIBLJ())
		{
			uint iHCHOJFOAAJ = ((item.FODFCDFMHCG != 0) ? item.FODFCDFMHCG : item.ALPKHEJLMCH.HGPIFEECAEE);
			string jOKMLKMJMFD = DIMDDAKHCEB.LKGLLBNHDIO(4u, iHCHOJFOAAJ);
			Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(jOKMLKMJMFD, FEBALALGNAG, 0u, BPKBEEDKILM: false, item);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(jOKMLKMJMFD);
		}
		string jOKMLKMJMFD2 = DIMDDAKHCEB.OLFGHEEBHLF(4u);
		if (Singleton<EDKIFPKEJCF>.Instance.OCBFCECEKHL(jOKMLKMJMFD2) != null)
		{
			Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI(jOKMLKMJMFD2);
		}
	}

	public bool LIMPIOHCNAI(uint IOFIAEPHKGL)
	{
		if (BAIJJDBIOEF.ContainsKey(IOFIAEPHKGL))
		{
			return !BHFPCLOIOHM(IOFIAEPHKGL);
		}
		if (!IHBHGAEFGMF(IOFIAEPHKGL, out var KCPBOMINHNL))
		{
			return false;
		}
		if (!KCPBOMINHNL || FLNALGHCFJD == null)
		{
			return false;
		}
		foreach (FOGKDJMNAMG value in FLNALGHCFJD.JHBJIBCCILG.Values)
		{
			if (value.DDOHBPOFMJF.ContainsKey(IOFIAEPHKGL))
			{
				return true;
			}
		}
		return false;
	}

	public static string NKGDDMCFEHJ(uint IOFIAEPHKGL, int GIEKONNDIJA, int PHEFFBOEDGK)
	{
		BEJOBBHMBNI dataById = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(IOFIAEPHKGL);
		if (dataById == null || !Singleton<EFGLCGLPMEC>.Instance.BHFPCLOIOHM(IOFIAEPHKGL))
		{
			return LCHIIKEKINL.GLPHGBFGOAC;
		}
		long num = (long)GIEKONNDIJA + (long)PHEFFBOEDGK;
		if (dataById.NDFDOOJLPEO != 0 && num > dataById.NDFDOOJLPEO)
		{
			return LCHIIKEKINL.LPIDLEJDGIB;
		}
		if (GIEKONNDIJA > 512)
		{
			return LCHIIKEKINL.LPIDLEJDGIB;
		}
		return null;
	}

	public bool AGGMDMNKJMA(ANPEJKABBJA PAAMEFLHNON, IEnumerable<HGOCGFLJGEH> OGANILBMCAN, uint? ODOJLCCIMNK = null, FFHPMIIIBDM ONOAFDMOCJJ = null, uint? MNDODFOCDAC = null)
	{
		if (!FKOBAHKLGFP)
		{
			return false;
		}
		try
		{
			Dictionary<uint, FFHPMIIIBDM> dictionary = new Dictionary<uint, FFHPMIIIBDM>(BAIJJDBIOEF);
			if (MNDODFOCDAC.HasValue)
			{
				dictionary.Remove(MNDODFOCDAC.Value);
			}
			if (ODOJLCCIMNK.HasValue)
			{
				dictionary.set_Item(ODOJLCCIMNK.Value, ONOAFDMOCJJ);
			}
			List<KIDLKBDFPBL> list = DHDAFNCAADL(PAAMEFLHNON, dictionary);
			PCEOIBCKGMC(list, OGANILBMCAN);
			return LHGCLLBFHPI.KEAAOHPOLCA(list, MHLNDJOMKLA);
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("[WallOrnament] Invalid save candidate: " + ex);
			return false;
		}
	}

	public void GILEHBMCMHA(bool CPFCLBDEDNB = false, bool CBNEMNODJAG = false)
	{
		IBCOPJFNOFO = 0;
		FLNALGHCFJD = Singleton<ELCLECKEIGP>.Instance.MLHEDPBAPIM();
		if (!CBNEMNODJAG)
		{
			LENFDMGHBDN(FLNALGHCFJD, BAIJJDBIOEF, PJAOMKGHGIO: false);
		}
		HOJPAHMOBHD.Clear();
		JJCCDPKCJNJ.Clear();
		CBIKMBBBNNM.Clear();
		OABAAGNAIJA.Clear();
		foreach (FOGKDJMNAMG value in FLNALGHCFJD.JHBJIBCCILG.Values)
		{
			foreach (KeyValuePair<uint, BMCDGBPFMNH> item in value.DDOHBPOFMJF)
			{
				uint key = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(item.Key).ONFNKGIOIAH;
				CBIKMBBBNNM.set_Item(key, item.Value.BKGGEFEJHCM);
				HOJPAHMOBHD.set_Item(key, new List<uint>(item.Value.KCAMJGOCJMB));
				JJCCDPKCJNJ.set_Item(key, new Dictionary<int, uint>());
				if (item.Value.JHPOKIEFDAF == null)
				{
					continue;
				}
				foreach (KeyValuePair<uint, uint> item2 in item.Value.JHPOKIEFDAF)
				{
					HOJPAHMOBHD.get_Item(key).Add(item2.Value);
					JJCCDPKCJNJ.get_Item(key).Add(HOJPAHMOBHD.get_Item(key).Count - 1, item2.Key);
				}
			}
		}
		if (!CBNEMNODJAG || HLMNGGHKKHG)
		{
			foreach (KeyValuePair<uint, FFHPMIIIBDM> item3 in BAIJJDBIOEF)
			{
				CBIKMBBBNNM.set_Item(LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(item3.Key).ONFNKGIOIAH, item3.Value.LDMADIIBOKI);
			}
		}
		PBGKNEIEPPO();
		JNACHECLPAE();
		if (CPFCLBDEDNB)
		{
			OLKEMJOJPGM();
		}
	}

	public void IDMEMHJDJGG(uint FGGOFDJBDKM, IDictionary<uint, MPIJAONDIEH> MNJJABOCLPM)
	{
		Dictionary<uint, FFHPMIIIBDM> dictionary = new Dictionary<uint, FFHPMIIIBDM>(BAIJJDBIOEF);
		foreach (BEJOBBHMBNI item in LKPKEOCIFAI.BIGAMEPBFIF.GetList())
		{
			if (ELCLECKEIGP.BNFCCKMOAOF(item.ONFNKGIOIAH) == FGGOFDJBDKM && ELCLECKEIGP.HHHIEONNGKB(item.HJPHJMMIAGJ))
			{
				dictionary.Remove(item.HJPHJMMIAGJ);
			}
		}
		foreach (KeyValuePair<uint, MPIJAONDIEH> item2 in MNJJABOCLPM)
		{
			dictionary.set_Item(item2.Key, FEJMDCBEKDA(item2.Value));
		}
		BAIJJDBIOEF = dictionary;
		PBIOJNMJBFO++;
	}

	private async Task<bool> KINJCANILGK(string IMJEPJKHLDA, Func<Task<bool>> FAMFIJKJMEL, List<string> DACMBFDOEOK)
	{
		_ = 1;
		try
		{
			Task<bool> task = FAMFIJKJMEL();
			if (await Task.WhenAny(task, Task.Delay(30000)) != task)
			{
				DACMBFDOEOK.Add(IMJEPJKHLDA + ": timeout");
				return false;
			}
			if (await task)
			{
				return true;
			}
			DACMBFDOEOK.Add(IMJEPJKHLDA + ": request failed");
		}
		catch (Exception ex)
		{
			DACMBFDOEOK.Add(IMJEPJKHLDA + ": " + ex.GetType().Name);
			UnityEngine.Debug.LogError("[WallOrnament] Source " + IMJEPJKHLDA + " failed: " + ex);
		}
		return false;
	}

	public async Task<bool> DBOICAHIKNN(uint IOFIAEPHKGL, FFHPMIIIBDM DMLAAAJAFLL, bool IJLNGLMKLGF = false)
	{
		if (DMLAAAJAFLL == null)
		{
			return false;
		}
		string text = NKGDDMCFEHJ(IOFIAEPHKGL, DMLAAAJAFLL.FJCKKPPFOEF.Count, DMLAAAJAFLL.DFDEDHOOLKL.Count);
		if (text != null)
		{
			if (!IJLNGLMKLGF)
			{
				PDOCNHDPILG.DLPJCGHFIBL(text);
			}
			return false;
		}
		if (!FKOBAHKLGFP || FLNALGHCFJD == null)
		{
			return false;
		}
		if (!AGGMDMNKJMA(FLNALGHCFJD, Singleton<ELCLECKEIGP>.Instance.DAFNBMLAGDC().Values.SelectMany((Dictionary<uint, HGOCGFLJGEH> room) => room.Values), IOFIAEPHKGL, DMLAAAJAFLL))
		{
			if (!IJLNGLMKLGF)
			{
				PDOCNHDPILG.LMNJKPJOPIG(810171);
			}
			return false;
		}
		MPIJAONDIEH detail = new MPIJAONDIEH
		{
			BKGGEFEJHCM = DMLAAAJAFLL.LDMADIIBOKI
		};
		foreach (KeyValuePair<uint, ulong> item in DMLAAAJAFLL.FJCKKPPFOEF)
		{
			detail.OLDCFFCHHMK.Add(item.Key, item.Value);
		}
		foreach (KeyValuePair<uint, ulong> item2 in DMLAAAJAFLL.DFDEDHOOLKL)
		{
			detail.HPILIGMCEDM.Add(item2.Key, item2.Value);
		}
		if (!LEHAPMHPIKM.Add(IOFIAEPHKGL))
		{
			return false;
		}
		try
		{
			NAALFJAGEJC CS_0024_003C_003E8__locals7 = new NAALFJAGEJC();
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			int version = ++PBIOJNMJBFO;
			LAIGFHOENLP = null;
			CS_0024_003C_003E8__locals7.completion = new TaskCompletionSource<AFJEGJKEHON>();
			JMNELIGLONE dKMPBDOFJNA = new JMNELIGLONE
			{
				FELJPPCKCLO = IOFIAEPHKGL,
				BJLHMOBMAMJ = detail
			};
			if (Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, (int code) =>
			{
				AFJEGJKEHON lAIGFHOENLP = CS_0024_003C_003E8__locals7._003C_003E4__this.LAIGFHOENLP;
				CS_0024_003C_003E8__locals7._003C_003E4__this.LAIGFHOENLP = null;
				CS_0024_003C_003E8__locals7.completion.TrySetResult((code == -1000001) ? lAIGFHOENLP : null);
			}) == 0)
			{
				CS_0024_003C_003E8__locals7.completion.TrySetResult(null);
			}
			AFJEGJKEHON aFJEGJKEHON = await CS_0024_003C_003E8__locals7.completion.Task;
			if (aFJEGJKEHON == null || version != PBIOJNMJBFO || FLNALGHCFJD == null || (aFJEGJKEHON.FELJPPCKCLO != 0 && aFJEGJKEHON.FELJPPCKCLO != IOFIAEPHKGL))
			{
				return false;
			}
			GOOBFHNAEJB(FLNALGHCFJD, IOFIAEPHKGL, FEJMDCBEKDA(aFJEGJKEHON.BJLHMOBMAMJ ?? detail));
			return true;
		}
		finally
		{
			LEHAPMHPIKM.Remove(IOFIAEPHKGL);
		}
	}

	public (uint itemId, uint guid) AKAJPMODIMI(uint IMMJDDPMPDO, uint FODFCDFMHCG = 0u)
	{
		if (FODFCDFMHCG != 0)
		{
			return (itemId: 0u, guid: FODFCDFMHCG);
		}
		IHLIMPKMAMA dataById = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(IMMJDDPMPDO);
		if (dataById == null)
		{
			throw new InvalidOperationException("Missing wall ornament configuration: " + IMMJDDPMPDO);
		}
		if (!CKGOHEAIACG.FFFFOCIJAFN(dataById.PAPJDGEPNMB))
		{
			return (itemId: 0u, guid: 0u);
		}
		uint num = ((dataById.PAPJDGEPNMB == 3) ? dataById.CICBJAGANKJ : dataById.IGODHGLMPKI);
		if (num == 0)
		{
			throw new InvalidOperationException("Missing wall ornament inventory item: " + IMMJDDPMPDO);
		}
		return (itemId: num, guid: 0u);
	}

	public bool KAGBODCPFGB(uint IOFIAEPHKGL, out FFHPMIIIBDM DMLAAAJAFLL)
	{
		return BAIJJDBIOEF.TryGetValue(IOFIAEPHKGL, out DMLAAAJAFLL);
	}

	private int BPIHAPAGHLE(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		uint fCPGFIFHLFO = (uint)CBJNHMPKKCN.LCHDHKPOFMB;
		if (KKBMGBPPNPF(fCPGFIFHLFO))
		{
			return 1;
		}
		return 0;
	}

	private static (uint placementId, uint magnetId, uint guid, uint wallId) LEPGPPHBBJJ(HGOCGFLJGEH FMIMJPGEAEL)
	{
		return (placementId: FMIMJPGEAEL.FGCKOBMEKBH, magnetId: FMIMJPGEAEL.NOBEINPNNLE, guid: FMIMJPGEAEL.DMNBBFLEDNA, wallId: FMIMJPGEAEL.IOFIAEPHKGL);
	}

	public bool APNPAEAPAGO(uint FGGOFDJBDKM, IEnumerable<HGOCGFLJGEH> FNKONFFJOBC)
	{
		LDLCIIEDIJM CS_0024_003C_003E8__locals4 = new LDLCIIEDIJM();
		CS_0024_003C_003E8__locals4.roomId = FGGOFDJBDKM;
		List<HGOCGFLJGEH> list = FNKONFFJOBC.ToList();
		if (!FKOBAHKLGFP)
		{
			ELCLECKEIGP eLCLECKEIGP = Singleton<ELCLECKEIGP>.Instance;
			if (eLCLECKEIGP.AAPMJPECAMB(CS_0024_003C_003E8__locals4.roomId))
			{
				IEnumerable<HGOCGFLJGEH> source;
				if (!eLCLECKEIGP.DAFNBMLAGDC().TryGetValue(CS_0024_003C_003E8__locals4.roomId, out var value))
				{
					source = Enumerable.Empty<HGOCGFLJGEH>();
				}
				else
				{
					IEnumerable<HGOCGFLJGEH> values = value.Values;
					source = values;
				}
				List<(uint placementId, uint magnetId, uint guid, uint wallId)> first = (from key in source.Where(PBJFIPOECLP).Select(LEPGPPHBBJJ)
					orderby key
					select key).ToList();
				List<(uint, uint, uint, uint)> second = (from key in list.Where((HGOCGFLJGEH p) => p.FGGOFDJBDKM == CS_0024_003C_003E8__locals4.roomId && PBJFIPOECLP(p)).Select(LEPGPPHBBJJ)
					orderby key
					select key).ToList();
				if (first.SequenceEqual(second))
				{
					return true;
				}
			}
			CINABNAOGDB();
			return false;
		}
		if (AGGMDMNKJMA(Singleton<ELCLECKEIGP>.Instance.MLHEDPBAPIM(), list))
		{
			return true;
		}
		PDOCNHDPILG.LMNJKPJOPIG(810171);
		return false;
	}

	private int MHLNDJOMKLA(uint KOKKEMABOMA, uint FODFCDFMHCG)
	{
		if (FODFCDFMHCG == 0)
		{
			if (KOKKEMABOMA != 0)
			{
				return Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(KOKKEMABOMA, 0L);
			}
			return int.MaxValue;
		}
		if (ECNAEJFBLOH(FODFCDFMHCG) == null)
		{
			return 0;
		}
		return 1;
	}

	private bool IHBHGAEFGMF(uint IOFIAEPHKGL, out bool KCPBOMINHNL)
	{
		KCPBOMINHNL = false;
		if (EMJPLEPDHBI)
		{
			return EJIEBDPKHGL.TryGetValue(IOFIAEPHKGL, out KCPBOMINHNL);
		}
		return false;
	}

	public bool MJPMMFKLKNK(uint FCPGFIFHLFO)
	{
		if (!EMJPLEPDHBI)
		{
			return false;
		}
		foreach (KeyValuePair<uint, bool> item in EJIEBDPKHGL)
		{
			if (item.Value)
			{
				BEJOBBHMBNI dataById = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(item.Key);
				if (dataById != null && dataById.ONFNKGIOIAH == FCPGFIFHLFO)
				{
					return true;
				}
			}
		}
		return false;
	}

	public int HGFNDKCDHOL(uint HDJGMLMGAGK, uint FODFCDFMHCG = 0u)
	{
		(uint, uint) key = AKAJPMODIMI(HDJGMLMGAGK, FODFCDFMHCG);
		OABAAGNAIJA.TryGetValue(key, out var value);
		return value + FDNLLJKKJLB(HDJGMLMGAGK, FODFCDFMHCG);
	}

	public void JFBNEPNCBDE(uint FCPGFIFHLFO, StickerWall IMHGDGCHBBI)
	{
		PHICGMNDGEG.set_Item(FCPGFIFHLFO, IMHGDGCHBBI);
	}

	public void LEHEMNIOMDF()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GNEAHMINMKL>(AFKDMDMGOAJ.MsgScGetLobbyCustomwallInfo, KHLMMAFNBAK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AFJEGJKEHON>(AFKDMDMGOAJ.MsgScLobbySetCustomwall, FLMOFFANLHM);
	}

	private void PCEOIBCKGMC(List<KIDLKBDFPBL> IINEHHIDJBB, IEnumerable<HGOCGFLJGEH> MHIBAOFGPKA)
	{
		foreach (HGOCGFLJGEH item in MHIBAOFGPKA)
		{
			if (item.NOBEINPNNLE != 0 || item.DMNBBFLEDNA != 0)
			{
				IINEHHIDJBB.Add(GEKCLCMBNLG(item.NOBEINPNNLE, item.DMNBBFLEDNA, ANKIMELBECF.CustomRoom, item.FGGOFDJBDKM, item.IOFIAEPHKGL, item.FGCKOBMEKBH));
			}
		}
	}

	public NIEGLFOPNPO ECNAEJFBLOH(uint FODFCDFMHCG)
	{
		if (MPLGENBNAEO != null && MPLGENBNAEO.ContainsKey(FODFCDFMHCG))
		{
			return MPLGENBNAEO.get_Item(FODFCDFMHCG);
		}
		return null;
	}

	public void KAOLPFCPBDH()
	{
		MCCNDMCAPGK = null;
		PBGKNEIEPPO();
	}

	public void JMLMMCPKBBP(uint GLMHFKJLMDP)
	{
		if (NGFAPBAOCLM(GLMHFKJLMDP))
		{
			PGCDLFJOLEL.JLMFMPLFJFL(CKBKMOABMIC + GLMHFKJLMDP, 0);
		}
	}

	public bool CCONDIILEAO(uint MGKBJEMCFNC, uint FODFCDFMHCG = 0u)
	{
		string mDODOCLDJJO = ((FODFCDFMHCG != 0) ? (PKDDFMLGIKN + MGKBJEMCFNC + FODFCDFMHCG) : (PKDDFMLGIKN + MGKBJEMCFNC));
		if (PGCDLFJOLEL.LJKDKLIKALA(mDODOCLDJJO))
		{
			return PGCDLFJOLEL.OOCOIBFDPPE(mDODOCLDJJO) == 0;
		}
		return true;
	}

	public Task<bool> EBBHAIOGOGL()
	{
		IJGIIHEDGLC CS_0024_003C_003E8__locals3 = new IJGIIHEDGLC();
		CS_0024_003C_003E8__locals3.completion = new TaskCompletionSource<bool>();
		BIOMKCMGCJK((int code) =>
		{
			CS_0024_003C_003E8__locals3.completion.TrySetResult(code == -1000001);
		});
		return CS_0024_003C_003E8__locals3.completion.Task;
	}

	public Dictionary<int, uint> DAKFGJNLEMJ(uint FCPGFIFHLFO)
	{
		if (MJPMMFKLKNK(FCPGFIFHLFO))
		{
			return new Dictionary<int, uint>();
		}
		JJCCDPKCJNJ.TryGetValue(FCPGFIFHLFO, out var value);
		return value ?? new Dictionary<int, uint>();
	}

	public static void IMLCHAKHGFO(uint JJHIEGJDPCP, out uint FJLPDJOIEAI, out uint DIFPDBHBDAA)
	{
		FJLPDJOIEAI = JJHIEGJDPCP >> 23;
		DIFPDBHBDAA = JJHIEGJDPCP & 0x7FFF;
	}

	public static uint DMIEJBNMABN(uint EONIHPAHOFP)
	{
		return EONIHPAHOFP / 100000;
	}

	public uint DKPJKOJKKOA(uint FCPGFIFHLFO)
	{
		if (KLDFHBNFONJ(FCPGFIFHLFO))
		{
			return 0u;
		}
		CBIKMBBBNNM.TryGetValue(FCPGFIFHLFO, out var value);
		return value;
	}

	public void JKNGMHNBDEN()
	{
		HECPKHGKMAI();
		AHOCCFMCMMC = true;
		Singleton<ELCLECKEIGP>.Instance.CJKNMMDIJMD();
		HALPOFLJDIM = false;
		HLMNGGHKKHG = false;
		PBIOJNMJBFO++;
		KIGJALPNCGE.NIJCKENBIHJ();
	}

	private static bool LLJGGJCBODD(uint IOFIAEPHKGL, uint? DAGGLJPPEGH)
	{
		return (LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(IOFIAEPHKGL) ?? throw new InvalidOperationException("Missing wall configuration: " + IOFIAEPHKGL)).ONFNKGIOIAH == DAGGLJPPEGH;
	}

	private static uint IMGDFJNJMNK(float KCPBOMINHNL, string LOFOELMBDBM)
	{
		if (float.IsNaN(KCPBOMINHNL) || float.IsInfinity(KCPBOMINHNL) || KCPBOMINHNL < 0f)
		{
			throw new ArgumentOutOfRangeException(LOFOELMBDBM);
		}
		double num = Math.Round((double)KCPBOMINHNL * 1000.0, MidpointRounding.AwayFromZero);
		if (num > 65535.0)
		{
			throw new ArgumentOutOfRangeException(LOFOELMBDBM);
		}
		return (uint)num;
	}

	public EOHEFDGIHFI NEMKKMIPBEL(uint IMMJDDPMPDO, uint FODFCDFMHCG = 0u)
	{
		(uint, uint) tuple = AKAJPMODIMI(IMMJDDPMPDO, FODFCDFMHCG);
		return KIGJALPNCGE.JJJALFFELEN(IMMJDDPMPDO, tuple.Item1, FODFCDFMHCG, MHLNDJOMKLA(tuple.Item1, FODFCDFMHCG));
	}

	public int FDNLLJKKJLB(uint IMMJDDPMPDO, uint FODFCDFMHCG = 0u, uint KPAGNABBJGL = 0u)
	{
		KKDGIFFFGAD CS_0024_003C_003E8__locals2 = new KKDGIFFFGAD();
		CS_0024_003C_003E8__locals2.excludeRoomId = KPAGNABBJGL;
		(uint, uint) tuple = AKAJPMODIMI(IMMJDDPMPDO, FODFCDFMHCG);
		return KIGJALPNCGE.PLOJGEPEHHL(IMMJDDPMPDO, tuple.Item1, FODFCDFMHCG, (KIDLKBDFPBL entry) => entry.HJPKPEDKABM == ANKIMELBECF.CustomRoom && entry.IDCDOBMGOKG != CS_0024_003C_003E8__locals2.excludeRoomId);
	}

	private void KHLMMAFNBAK(GNEAHMINMKL DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		Dictionary<uint, FFHPMIIIBDM> dictionary = new Dictionary<uint, FFHPMIIIBDM>();
		if (DMLAAAJAFLL.DOGDJKJCMCG != null)
		{
			foreach (KeyValuePair<uint, MPIJAONDIEH> item in DMLAAAJAFLL.DOGDJKJCMCG.MNJADJDMLBC)
			{
				dictionary.Add(item.Key, FEJMDCBEKDA(item.Value));
			}
		}
		BAIJJDBIOEF = dictionary;
		HLMNGGHKKHG = true;
	}

	public Task<bool> HPMNJEFJFLC()
	{
		if (KIAOJMPCGOB)
		{
			return LKPDFMEFDBJ;
		}
		if (FKOBAHKLGFP)
		{
			return Task.FromResult(result: true);
		}
		PKBNBDOCMEM = null;
		LKPDFMEFDBJ = FHHLLMPEHGP(GBDFDFKEPIO);
		return LKPDFMEFDBJ;
	}

	public static uint CLANPDNHJKK(uint FJLPDJOIEAI, uint DIFPDBHBDAA)
	{
		if (FJLPDJOIEAI > 511)
		{
			throw new ArgumentOutOfRangeException("uid");
		}
		if (DIFPDBHBDAA > 32767)
		{
			throw new ArgumentOutOfRangeException("handmadeId");
		}
		return (FJLPDJOIEAI << 23) | DIFPDBHBDAA;
	}

	private void OLKEMJOJPGM()
	{
		if (!LobbyHelper.CPNLJKGNMAK())
		{
			return;
		}
		foreach (BEJOBBHMBNI item in LKPKEOCIFAI.BIGAMEPBFIF.GetList())
		{
			uint num = item.ONFNKGIOIAH;
			KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(num);
			if (kOALNCOOKKG != null)
			{
				StickerWall componentInChildren = kOALNCOOKKG.NGDDIIBGNLA.GetComponentInChildren<StickerWall>();
				if (componentInChildren != null)
				{
					componentInChildren.NJALDOHKJOP();
				}
			}
			Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(DIMDDAKHCEB.FLMLDFCNICE(num), BPIHAPAGHLE, 0u, BPKBEEDKILM: false, num);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(DIMDDAKHCEB.FLMLDFCNICE(num));
		}
	}

	public void JGGJLCIHHIF(JNBCHOEDPKL DMLAAAJAFLL)
	{
		if (MPLGENBNAEO != null && !MPLGENBNAEO.ContainsKey(DMLAAAJAFLL.ACIBPBNJPFD))
		{
			MPLGENBNAEO.Add(DMLAAAJAFLL.ACIBPBNJPFD, DMLAAAJAFLL.NGGBHGDCFFG);
			NAPDKNLAKCF();
		}
	}

	private static bool PBJFIPOECLP(HGOCGFLJGEH FMIMJPGEAEL)
	{
		if (FMIMJPGEAEL.NOBEINPNNLE == 0)
		{
			return FMIMJPGEAEL.DMNBBFLEDNA != 0;
		}
		return true;
	}

	public static void GCJGGINLNCM(ulong IMBDBDFDNLH, out float MDLJCPCEJCM, out float JNMGEKPDOCF, out bool ONNHDJNINMJ, out float LLKOLAIIBDB)
	{
		uint num = (uint)(IMBDBDFDNLH & 0x7F);
		if (num >= 120)
		{
			throw new ArgumentOutOfRangeException("value", "Invalid wall rotation code.");
		}
		MDLJCPCEJCM = (float)((IMBDBDFDNLH >> 24) & 0xFFFF) / 1000f;
		JNMGEKPDOCF = (float)((IMBDBDFDNLH >> 8) & 0xFFFF) / 1000f;
		ONNHDJNINMJ = (IMBDBDFDNLH & 0x80) != 0;
		LLKOLAIIBDB = num * 3;
	}

	public bool BBKJPEIENBE(uint GLMHFKJLMDP)
	{
		if (PGCDLFJOLEL.LJKDKLIKALA(OMEDLGMJMHE + GLMHFKJLMDP))
		{
			return PGCDLFJOLEL.OOCOIBFDPPE(OMEDLGMJMHE + GLMHFKJLMDP) == 1;
		}
		return false;
	}

	public static FFHPMIIIBDM DPFHBFGOACK(FreeStickerLayout AFCNNBHAJKO)
	{
		if (AFCNNBHAJKO == null || AFCNNBHAJKO.placements == null)
		{
			throw new ArgumentNullException("layout");
		}
		FFHPMIIIBDM fFHPMIIIBDM = new FFHPMIIIBDM
		{
			LDMADIIBOKI = AFCNNBHAJKO.backgroundId
		};
		uint num = 0u;
		foreach (FreeStickerPlacement placement in AFCNNBHAJKO.placements)
		{
			if (placement == null)
			{
				throw new ArgumentException("Null wall placement.", "layout");
			}
			ulong value = AEJABBCCKBD(placement.localPosition.x, placement.localPosition.y, placement.mirror, placement.rotation);
			if (placement.handmadeGuid != 0)
			{
				if (fFHPMIIIBDM.DFDEDHOOLKL.ContainsKey(placement.handmadeGuid))
				{
					throw new ArgumentException("Duplicate handmade GUID on wall.", "layout");
				}
				fFHPMIIIBDM.DFDEDHOOLKL.Add(placement.handmadeGuid, value);
			}
			else
			{
				if (num > 511)
				{
					throw new ArgumentException("A wall supports at most 512 ordinary placements.", "layout");
				}
				fFHPMIIIBDM.FJCKKPPFOEF.Add(CLANPDNHJKK(num++, placement.configId), value);
			}
		}
		return fFHPMIIIBDM;
	}

	public bool OODJEFLOJLI(uint HNDJFLMBJMI)
	{
		OLNHKKBPACK dataById = LKPKEOCIFAI.ICFKGNNFGOI.GetDataById(HNDJFLMBJMI);
		if (dataById != null)
		{
			foreach (uint item in dataById.BHKLIAFGFBL)
			{
				IHLIMPKMAMA dataById2 = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(item);
				if (dataById2.PAPJDGEPNMB == 3 && HOHDBKKLJJE(dataById2.HGPIFEECAEE))
				{
					return true;
				}
			}
		}
		return false;
	}

	public List<uint> CCEHDGGKLHE(uint FCPGFIFHLFO)
	{
		if (MJPMMFKLKNK(FCPGFIFHLFO))
		{
			return new List<uint>();
		}
		HOJPAHMOBHD.TryGetValue(FCPGFIFHLFO, out var value);
		return value ?? new List<uint>();
	}

	public bool CGKIBGDAJOO(uint IOFIAEPHKGL)
	{
		if (!BHFPCLOIOHM(IOFIAEPHKGL) || BAIJJDBIOEF.ContainsKey(IOFIAEPHKGL) || LIMPIOHCNAI(IOFIAEPHKGL) || FLNALGHCFJD == null)
		{
			return false;
		}
		foreach (FOGKDJMNAMG value in FLNALGHCFJD.JHBJIBCCILG.Values)
		{
			if (value.DDOHBPOFMJF.ContainsKey(IOFIAEPHKGL))
			{
				return true;
			}
		}
		return false;
	}

	private static bool PJGNMCBMJOL()
	{
		KCCEOAPFOEH kCCEOAPFOEH = Singleton<KCCEOAPFOEH>.Instance;
		if (kCCEOAPFOEH.LNGOOLDOFDF != null && kCCEOAPFOEH.DMIKJCJPKGG != null)
		{
			return kCCEOAPFOEH.GMMMPCNBMAA();
		}
		return false;
	}

	[IteratorStateMachine(typeof(NIOCCJJAOAH))]
	public IEnumerable<IKGPNNIONDB> KBJNMPNIBLJ()
	{
		//yield-return decompiler failed: Could not find currentField
		return new NIOCCJJAOAH(-2)
		{
			_003C_003E4__this = this
		};
	}

	public void LPPHHKCLIHG(uint GLMHFKJLMDP)
	{
		if (NGFAPBAOCLM(GLMHFKJLMDP))
		{
			PGCDLFJOLEL.JLMFMPLFJFL(OMEDLGMJMHE + GLMHFKJLMDP, 0);
		}
	}

	public static ulong AEJABBCCKBD(float MDLJCPCEJCM, float JNMGEKPDOCF, bool ONNHDJNINMJ, float LLKOLAIIBDB)
	{
		uint num = IMGDFJNJMNK(MDLJCPCEJCM, "x");
		uint num2 = IMGDFJNJMNK(JNMGEKPDOCF, "y");
		if (float.IsNaN(LLKOLAIIBDB) || float.IsInfinity(LLKOLAIIBDB))
		{
			throw new ArgumentOutOfRangeException("rotation");
		}
		uint num3 = (uint)Math.Round(((double)LLKOLAIIBDB % 360.0 + 360.0) % 360.0 / 3.0, MidpointRounding.AwayFromZero) % 120;
		return ((ulong)num << 24) | ((ulong)num2 << 8) | (ulong)(ONNHDJNINMJ ? 128 : 0) | num3;
	}

	private static string FAGAANBAKEH(uint HDJGMLMGAGK)
	{
		return "newSpecialEmojiDataKey" + HDJGMLMGAGK;
	}

	private uint? CIKIPAKCBGG()
	{
		if (!MCCNDMCAPGK.HasValue || !KLDFHBNFONJ(MCCNDMCAPGK.Value))
		{
			return null;
		}
		return MCCNDMCAPGK;
	}

	public List<IHLIMPKMAMA> APBDMANCHPH()
	{
		LKPKEOCIFAI.JHDPPJJBEMI.ForcePreLoadAll();
		List<IHLIMPKMAMA> list = LKPKEOCIFAI.JHDPPJJBEMI.GetList();
		JNPMBMOANCH dataById = LKPKEOCIFAI.FOBIDBHMBFK.GetDataById(51L);
		if (dataById == null)
		{
			return list;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				if (LKPKEOCIFAI.KBOPGFPGOIA.GetDataById(item).BIOFALBEGEH == list.get_Item(num).HGPIFEECAEE && HOMJKCMHFCE.LCKCNCHCODK(item, HOMJKCMHFCE.AMIMOHLAOML.LobbyCustomWall))
				{
					list.Remove(list.get_Item(num));
					break;
				}
			}
		}
		return list;
	}

	public FreeStickerLayout NHMNLHNGJLE(uint FCPGFIFHLFO, Vector2 MICLJJNHJEA, FFHPMIIIBDM DMLAAAJAFLL)
	{
		FreeStickerLayout freeStickerLayout = new FreeStickerLayout
		{
			furnitureId = FCPGFIFHLFO,
			size = MICLJJNHJEA,
			backgroundId = DMLAAAJAFLL.LDMADIIBOKI
		};
		foreach (KeyValuePair<uint, ulong> item in DMLAAAJAFLL.FJCKKPPFOEF)
		{
			IMLCHAKHGFO(item.Key, out var _, out var DIFPDBHBDAA);
			freeStickerLayout.placements.Add(EDEDFKHNMAM(DIFPDBHBDAA, 0u, item.Value));
		}
		foreach (KeyValuePair<uint, ulong> item2 in DMLAAAJAFLL.DFDEDHOOLKL)
		{
			NIEGLFOPNPO nIEGLFOPNPO = ECNAEJFBLOH(item2.Key);
			if (nIEGLFOPNPO == null)
			{
				throw new InvalidOperationException("Missing handmade gift: " + item2.Key);
			}
			freeStickerLayout.placements.Add(EDEDFKHNMAM(nIEGLFOPNPO.GCOIMLPPGIH, item2.Key, item2.Value));
		}
		return freeStickerLayout;
	}

	public void GLCNGJDDBOK()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GNEAHMINMKL>(AFKDMDMGOAJ.MsgScGetLobbyCustomwallInfo, KHLMMAFNBAK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AFJEGJKEHON>(AFKDMDMGOAJ.MsgScLobbySetCustomwall, FLMOFFANLHM);
		LAIGFHOENLP = null;
	}

	public bool PGDIKJIICKD(uint IOFIAEPHKGL, int GDOKHMHOCKH, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = null;
		if (!EMJPLEPDHBI || !LobbyHelper.CPNLJKGNMAK())
		{
			PGJKIKKCAPJ = "只能在 LobbyScene 中切换墙面编辑模式。";
		}
		else if (GDOKHMHOCKH < 0 || GDOKHMHOCKH > 2 || LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(IOFIAEPHKGL) == null)
		{
			PGJKIKKCAPJ = "请输入有效的 wallId 和模式（0 网格、1 自由、2 恢复配置）。";
		}
		else if (MCCNDMCAPGK.HasValue || LEHAPMHPIKM.Count != 0)
		{
			PGJKIKKCAPJ = "请先关闭墙面编辑界面，并等待保存完成后再切换。";
		}
		else if (!FKOBAHKLGFP)
		{
			PGJKIKKCAPJ = "墙面数据尚未读取完成，请稍后再切换。";
		}
		if (PGJKIKKCAPJ != null)
		{
			return false;
		}
		if (GDOKHMHOCKH == 2)
		{
			EJIEBDPKHGL.Remove(IOFIAEPHKGL);
		}
		else
		{
			EJIEBDPKHGL.set_Item(IOFIAEPHKGL, GDOKHMHOCKH == 1);
		}
		PBGKNEIEPPO();
		uint num = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(IOFIAEPHKGL).ONFNKGIOIAH;
		if (PHICGMNDGEG.TryGetValue(num, out var value) && value != null)
		{
			value.KFANEAJHHFD();
			uint num2 = DKPJKOJKKOA(num);
			value.AEPHKJEPMDL((num2 == 0) ? 1u : num2);
		}
		return true;
	}

	public void BGJNNLCBGFK()
	{
		if (!LobbyHelper.CPNLJKGNMAK())
		{
			return;
		}
		foreach (BEJOBBHMBNI item in LKPKEOCIFAI.BIGAMEPBFIF.GetList())
		{
			uint fCPGFIFHLFO = item.ONFNKGIOIAH;
			KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(fCPGFIFHLFO);
			if (kOALNCOOKKG != null)
			{
				StickerWall componentInChildren = kOALNCOOKKG.NGDDIIBGNLA.GetComponentInChildren<StickerWall>();
				if (componentInChildren != null)
				{
					componentInChildren.KFANEAJHHFD();
				}
			}
		}
	}

	public void MFAICFHGPKB()
	{
		foreach (FOGKDJMNAMG value in Singleton<ELCLECKEIGP>.Instance.MLHEDPBAPIM().JHBJIBCCILG.Values)
		{
			foreach (uint key in value.DDOHBPOFMJF.Keys)
			{
				BAIJJDBIOEF.Remove(key);
			}
		}
		PBIOJNMJBFO++;
		GILEHBMCMHA();
	}

	public void HIEEPMPIBJD()
	{
		HECPKHGKMAI();
		NEOFFEPHPGL();
		LEHAPMHPIKM.Clear();
		LAIGFHOENLP = null;
		HOJPAHMOBHD.Clear();
		CBIKMBBBNNM.Clear();
		FLNALGHCFJD = null;
		BAIJJDBIOEF.Clear();
		AHOCCFMCMMC = false;
		HLMNGGHKKHG = false;
		HALPOFLJDIM = false;
		KIGJALPNCGE.NIJCKENBIHJ();
		PBIOJNMJBFO++;
		OABAAGNAIJA.Clear();
	}

	public bool BHFPCLOIOHM(uint IOFIAEPHKGL)
	{
		if (IHBHGAEFGMF(IOFIAEPHKGL, out var KCPBOMINHNL))
		{
			return KCPBOMINHNL;
		}
		return LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(IOFIAEPHKGL)?.DLKBBCBHPCM ?? false;
	}

	public void JHBMJPHGKPB(uint GLMHFKJLMDP)
	{
		PGCDLFJOLEL.JLMFMPLFJFL(OMEDLGMJMHE + GLMHFKJLMDP, 0);
	}

	public void DDMDDJAJIKN(uint HDJGMLMGAGK, uint FODFCDFMHCG = 0u)
	{
		(uint, uint) key = AKAJPMODIMI(HDJGMLMGAGK, FODFCDFMHCG);
		if (OABAAGNAIJA.TryGetValue(key, out var value) && value > 0)
		{
			OABAAGNAIJA.set_Item(key, value - 1);
		}
	}

	public void PFLOBLFOOCA(uint IACBOPKHPAB)
	{
		PGCDLFJOLEL.JLMFMPLFJFL(CKBKMOABMIC + IACBOPKHPAB, 0);
	}

	public bool ACGEAMPAPOJ(uint FCPGFIFHLFO)
	{
		return PHICGMNDGEG.ContainsKey(FCPGFIFHLFO);
	}

	public bool CNAOCEDPNBH()
	{
		if (!AHOCCFMCMMC && FKOBAHKLGFP)
		{
			return true;
		}
		if (!HALPOFLJDIM || !HLMNGGHKKHG || !Singleton<ELCLECKEIGP>.Instance.OJFPNNPKJFB)
		{
			return false;
		}
		try
		{
			LENFDMGHBDN(FLNALGHCFJD, BAIJJDBIOEF, PJAOMKGHGIO: false);
			AHOCCFMCMMC = false;
			if (!JNACHECLPAE())
			{
				return false;
			}
			PKBNBDOCMEM = null;
			BGJNNLCBGFK();
			return true;
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("[WallOrnament] Invalid wall caches: " + ex);
			return false;
		}
	}

	public Dictionary<uint, NIEGLFOPNPO> KAECBHPGKLN()
	{
		return MPLGENBNAEO;
	}

	public void NEOFFEPHPGL()
	{
		INCJCAEMALF = false;
		EJIEBDPKHGL.Clear();
		MCCNDMCAPGK = null;
	}

	public int FDKFJNGLNEI(uint HDJGMLMGAGK, uint FODFCDFMHCG = 0u)
	{
		(uint, uint) tuple = AKAJPMODIMI(HDJGMLMGAGK, FODFCDFMHCG);
		return KIGJALPNCGE.PLOJGEPEHHL(HDJGMLMGAGK, tuple.Item1, FODFCDFMHCG, (KIDLKBDFPBL entry) => entry.HJPKPEDKABM != ANKIMELBECF.CustomRoom);
	}

	private List<KIDLKBDFPBL> DHDAFNCAADL(ANPEJKABBJA PAAMEFLHNON, IDictionary<uint, FFHPMIIIBDM> MMBCLFANJHN, uint? DAGGLJPPEGH = null)
	{
		if (PAAMEFLHNON == null)
		{
			throw new ArgumentNullException("scheme");
		}
		List<KIDLKBDFPBL> list = new List<KIDLKBDFPBL>();
		foreach (KeyValuePair<uint, FOGKDJMNAMG> item in PAAMEFLHNON.JHBJIBCCILG)
		{
			foreach (KeyValuePair<uint, BMCDGBPFMNH> item2 in item.Value.DDOHBPOFMJF)
			{
				if (MMBCLFANJHN.ContainsKey(item2.Key) || LLJGGJCBODD(item2.Key, DAGGLJPPEGH))
				{
					continue;
				}
				uint num = 0u;
				foreach (uint item3 in item2.Value.KCAMJGOCJMB)
				{
					list.Add(GEKCLCMBNLG(CKGOHEAIACG.POALKEHOKEK(item3), 0u, ANKIMELBECF.LegacyGrid, item.Key, item2.Key, num++));
				}
				foreach (KeyValuePair<uint, uint> item4 in item2.Value.JHPOKIEFDAF)
				{
					list.Add(GEKCLCMBNLG(CKGOHEAIACG.POALKEHOKEK(item4.Value), item4.Key, ANKIMELBECF.LegacyGrid, item.Key, item2.Key, item4.Key));
				}
			}
		}
		foreach (KeyValuePair<uint, FFHPMIIIBDM> item5 in MMBCLFANJHN)
		{
			if (LLJGGJCBODD(item5.Key, DAGGLJPPEGH))
			{
				continue;
			}
			if (item5.Value == null)
			{
				throw new InvalidOperationException("Missing free wall data.");
			}
			HashSet<uint> hashSet = new HashSet<uint>();
			float MDLJCPCEJCM;
			float JNMGEKPDOCF;
			bool ONNHDJNINMJ;
			float LLKOLAIIBDB;
			foreach (KeyValuePair<uint, ulong> item6 in item5.Value.FJCKKPPFOEF)
			{
				GCJGGINLNCM(item6.Value, out MDLJCPCEJCM, out JNMGEKPDOCF, out ONNHDJNINMJ, out LLKOLAIIBDB);
				IMLCHAKHGFO(item6.Key, out var FJLPDJOIEAI, out var DIFPDBHBDAA);
				if (!hashSet.Add(FJLPDJOIEAI))
				{
					throw new InvalidOperationException("Duplicate free wall UID.");
				}
				list.Add(GEKCLCMBNLG(DIFPDBHBDAA, 0u, ANKIMELBECF.Free, 0u, item5.Key, FJLPDJOIEAI));
			}
			foreach (KeyValuePair<uint, ulong> item7 in item5.Value.DFDEDHOOLKL)
			{
				GCJGGINLNCM(item7.Value, out LLKOLAIIBDB, out JNMGEKPDOCF, out ONNHDJNINMJ, out MDLJCPCEJCM);
				if (item7.Key == 0)
				{
					throw new InvalidOperationException("Invalid free wall GUID.");
				}
				list.Add(GEKCLCMBNLG(0u, item7.Key, ANKIMELBECF.Free, 0u, item5.Key, item7.Key));
			}
		}
		return list;
	}

	private int FEBALALGNAG(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		if (!PJGNMCBMJOL())
		{
			return 0;
		}
		IKGPNNIONDB iKGPNNIONDB = (IKGPNNIONDB)CBJNHMPKKCN.LCHDHKPOFMB;
		IHLIMPKMAMA aLPKHEJLMCH = iKGPNNIONDB.ALPKHEJLMCH;
		if (iKGPNNIONDB.FODFCDFMHCG != 0)
		{
			NIEGLFOPNPO nIEGLFOPNPO = ECNAEJFBLOH(iKGPNNIONDB.FODFCDFMHCG);
			if (nIEGLFOPNPO == null || nIEGLFOPNPO.GCOIMLPPGIH != aLPKHEJLMCH.HGPIFEECAEE)
			{
				return 0;
			}
		}
		else if (aLPKHEJLMCH.GBPGEPLGCIK || Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(aLPKHEJLMCH.IGODHGLMPKI, 0L) <= 0 || !HOMJKCMHFCE.LCKCNCHCODK(aLPKHEJLMCH.HGPIFEECAEE, HOMJKCMHFCE.AMIMOHLAOML.LobbyCustomWall))
		{
			return 0;
		}
		if (!CCONDIILEAO(aLPKHEJLMCH.HGPIFEECAEE, iKGPNNIONDB.FODFCDFMHCG))
		{
			return 0;
		}
		return 1;
	}

	public void PBGKNEIEPPO()
	{
		LFJPPLHICKH(CIKIPAKCBGG());
	}

	public bool CINABNAOGDB(bool IJLNGLMKLGF = false)
	{
		if (FKOBAHKLGFP)
		{
			return true;
		}
		if (!IJLNGLMKLGF)
		{
			PDOCNHDPILG.DLPJCGHFIBL(LCHIIKEKINL.MHPNEHELABA);
			HPMNJEFJFLC();
		}
		return false;
	}

	public bool CCDGCFOPKKF()
	{
		if (PJGNMCBMJOL())
		{
			return KBJNMPNIBLJ().Any((IKGPNNIONDB ornament) => ornament.HDOJJLEPBFK);
		}
		return false;
	}

	public void FIKPCBCLBMB(uint KOKKEMABOMA, uint GLMHFKJLMDP, uint DIOPIFHLFCL, uint OFCGONAHHGK, uint OCMDNBHCBEH, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PJLFAOPCOHJ pJLFAOPCOHJ = new PJLFAOPCOHJ();
		pJLFAOPCOHJ.HFECNFHCGGM = KOKKEMABOMA;
		pJLFAOPCOHJ.DDFILLABJKL.Add(GLMHFKJLMDP);
		pJLFAOPCOHJ.DDFILLABJKL.Add(OFCGONAHHGK);
		pJLFAOPCOHJ.DDFILLABJKL.Add(OCMDNBHCBEH);
		pJLFAOPCOHJ.DDFILLABJKL.Add(DIOPIFHLFCL);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pJLFAOPCOHJ, JJKNCOLEFOO);
	}

	private void HECPKHGKMAI()
	{
		GBDFDFKEPIO++;
		LKPDFMEFDBJ = null;
		PKBNBDOCMEM = null;
	}

	public void BGKBBOPAPDG(JMOLBCKHKOE DMLAAAJAFLL)
	{
	}

	private bool KLDFHBNFONJ(uint FCPGFIFHLFO)
	{
		foreach (uint key in BAIJJDBIOEF.Keys)
		{
			BEJOBBHMBNI dataById = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(key);
			if (dataById != null && dataById.ONFNKGIOIAH == FCPGFIFHLFO && LIMPIOHCNAI(key))
			{
				return true;
			}
		}
		if (!EMJPLEPDHBI)
		{
			return false;
		}
		foreach (KeyValuePair<uint, bool> item in EJIEBDPKHGL)
		{
			BEJOBBHMBNI dataById2 = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(item.Key);
			if (dataById2 != null && dataById2.ONFNKGIOIAH == FCPGFIFHLFO)
			{
				return LIMPIOHCNAI(item.Key);
			}
		}
		return false;
	}

	private void FLMOFFANLHM(AFJEGJKEHON DMLAAAJAFLL)
	{
		LAIGFHOENLP = DMLAAAJAFLL;
	}

	public bool JNACHECLPAE()
	{
		KIGJALPNCGE.KLHCJCNOCMH();
		if (AHOCCFMCMMC || !HALPOFLJDIM || !HLMNGGHKKHG || !Singleton<ELCLECKEIGP>.Instance.OJFPNNPKJFB)
		{
			return false;
		}
		try
		{
			List<KIDLKBDFPBL> list = DHDAFNCAADL(FLNALGHCFJD, BAIJJDBIOEF);
			PCEOIBCKGMC(list, Singleton<ELCLECKEIGP>.Instance.DAFNBMLAGDC().Values.SelectMany((Dictionary<uint, HGOCGFLJGEH> room) => room.Values));
			KIGJALPNCGE.CHGIIMOMCCP(list);
			OEDJIJDFBKB?.Invoke();
			return true;
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("[WallOrnament] Invalid saved placement data: " + ex);
			return false;
		}
	}

	private static FreeStickerPlacement EDEDFKHNMAM(uint IHCHOJFOAAJ, uint FODFCDFMHCG, ulong IMBDBDFDNLH)
	{
		GCJGGINLNCM(IMBDBDFDNLH, out var MDLJCPCEJCM, out var JNMGEKPDOCF, out var ONNHDJNINMJ, out var LLKOLAIIBDB);
		return new FreeStickerPlacement
		{
			configId = IHCHOJFOAAJ,
			handmadeGuid = FODFCDFMHCG,
			localPosition = new Vector2(MDLJCPCEJCM, JNMGEKPDOCF),
			mirror = ONNHDJNINMJ,
			rotation = LLKOLAIIBDB
		};
	}

	public void LEMLFJMPKBJ(uint FCPGFIFHLFO)
	{
		MCCNDMCAPGK = FCPGFIFHLFO;
		PBGKNEIEPPO();
	}

	public static FFHPMIIIBDM FEJMDCBEKDA(MPIJAONDIEH GLGNFCLLIKL)
	{
		if (GLGNFCLLIKL == null)
		{
			throw new ArgumentNullException("detail");
		}
		FFHPMIIIBDM fFHPMIIIBDM = new FFHPMIIIBDM
		{
			LDMADIIBOKI = GLGNFCLLIKL.BKGGEFEJHCM
		};
		foreach (KeyValuePair<uint, ulong> item in GLGNFCLLIKL.OLDCFFCHHMK)
		{
			fFHPMIIIBDM.FJCKKPPFOEF.Add(item.Key, item.Value);
		}
		foreach (KeyValuePair<uint, ulong> item2 in GLGNFCLLIKL.HPILIGMCEDM)
		{
			fFHPMIIIBDM.DFDEDHOOLKL.Add(item2.Key, item2.Value);
		}
		return fFHPMIIIBDM;
	}

	public void LENFDMGHBDN(ANPEJKABBJA PAAMEFLHNON, IDictionary<uint, FFHPMIIIBDM> MNJJABOCLPM, bool PJAOMKGHGIO = true)
	{
		if (PAAMEFLHNON == null || PAAMEFLHNON != FLNALGHCFJD)
		{
			throw new ArgumentException("Free wall snapshot does not belong to the current scheme.", "scheme");
		}
		if (MNJJABOCLPM == null)
		{
			throw new ArgumentNullException("walls");
		}
		Dictionary<uint, FFHPMIIIBDM> dictionary = new Dictionary<uint, FFHPMIIIBDM>();
		foreach (KeyValuePair<uint, FFHPMIIIBDM> item in MNJJABOCLPM)
		{
			if (item.Value == null)
			{
				throw new ArgumentException("Missing free wall snapshot.", "walls");
			}
			FFHPMIIIBDM fFHPMIIIBDM = new FFHPMIIIBDM
			{
				LDMADIIBOKI = item.Value.LDMADIIBOKI
			};
			foreach (KeyValuePair<uint, ulong> item2 in item.Value.FJCKKPPFOEF)
			{
				fFHPMIIIBDM.FJCKKPPFOEF.Add(item2.Key, item2.Value);
			}
			foreach (KeyValuePair<uint, ulong> item3 in item.Value.DFDEDHOOLKL)
			{
				fFHPMIIIBDM.DFDEDHOOLKL.Add(item3.Key, item3.Value);
			}
			dictionary.Add(item.Key, fFHPMIIIBDM);
		}
		Dictionary<(uint, uint), int> oABAAGNAIJA = DDCLLDPLLLH(PAAMEFLHNON, dictionary);
		foreach (KeyValuePair<uint, FFHPMIIIBDM> item4 in dictionary)
		{
			foreach (FOGKDJMNAMG value in PAAMEFLHNON.JHBJIBCCILG.Values)
			{
				value.DDOHBPOFMJF.Remove(item4.Key);
			}
			if (PAAMEFLHNON == Singleton<ELCLECKEIGP>.Instance.MLHEDPBAPIM())
			{
				ANPEJKABBJA aNPEJKABBJA = Singleton<ELCLECKEIGP>.Instance.NIMEFCPJJAB();
				if (aNPEJKABBJA != null)
				{
					foreach (FOGKDJMNAMG value2 in aNPEJKABBJA.JHBJIBCCILG.Values)
					{
						value2.DDOHBPOFMJF.Remove(item4.Key);
					}
				}
			}
			uint key = LKPKEOCIFAI.BIGAMEPBFIF.GetDataById(item4.Key).ONFNKGIOIAH;
			HOJPAHMOBHD.Remove(key);
			JJCCDPKCJNJ.Remove(key);
			CBIKMBBBNNM.set_Item(key, item4.Value.LDMADIIBOKI);
		}
		BAIJJDBIOEF = dictionary;
		OABAAGNAIJA = oABAAGNAIJA;
		if (PJAOMKGHGIO)
		{
			JNACHECLPAE();
		}
	}

	private void NGGFKJLKOIO(CEKIDEMFAKK FJIJPJEHALB)
	{
		JHBMJPHGKPB(FJIJPJEHALB.AFALBEJNOGK.BJHIGAPDGBP);
	}

	public void IOKJMEBFAFH(uint MGKBJEMCFNC, uint FODFCDFMHCG = 0u)
	{
		string mDODOCLDJJO = ((FODFCDFMHCG != 0) ? (PKDDFMLGIKN + MGKBJEMCFNC + FODFCDFMHCG) : (PKDDFMLGIKN + MGKBJEMCFNC));
		if (CCONDIILEAO(MGKBJEMCFNC, FODFCDFMHCG))
		{
			PGCDLFJOLEL.JLMFMPLFJFL(mDODOCLDJJO, 1);
			uint iHCHOJFOAAJ = ((FODFCDFMHCG != 0) ? FODFCDFMHCG : MGKBJEMCFNC);
			string jOKMLKMJMFD = DIMDDAKHCEB.LKGLLBNHDIO(4u, iHCHOJFOAAJ);
			if (Singleton<EDKIFPKEJCF>.Instance.OCBFCECEKHL(jOKMLKMJMFD) != null)
			{
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(jOKMLKMJMFD);
			}
			NAPDKNLAKCF();
		}
	}

	public void IDEBIFADJLE(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GBHNAOBAJKO dKMPBDOFJNA = new GBHNAOBAJKO();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public Dictionary<(uint itemId, uint guid), int> DDCLLDPLLLH(ANPEJKABBJA PAAMEFLHNON, IDictionary<uint, FFHPMIIIBDM> MMBCLFANJHN, uint? DAGGLJPPEGH = null)
	{
		Dictionary<(uint, uint), int> dictionary = new Dictionary<(uint, uint), int>();
		foreach (KIDLKBDFPBL item in DHDAFNCAADL(PAAMEFLHNON, MMBCLFANJHN, DAGGLJPPEGH))
		{
			if (item.HFECNFHCGGM != 0 || item.OEEJMMKLOLE != 0)
			{
				(uint, uint) key = (item.HFECNFHCGGM, item.OEEJMMKLOLE);
				dictionary.TryGetValue(key, out var value);
				dictionary.set_Item(key, value + 1);
			}
		}
		return dictionary;
	}

	public bool HOHDBKKLJJE(uint HDJGMLMGAGK)
	{
		IHLIMPKMAMA dataById = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(HDJGMLMGAGK);
		if (dataById == null || dataById.PAPJDGEPNMB != 3 || dataById.CICBJAGANKJ == 0 || Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.CICBJAGANKJ, 0L) <= 0)
		{
			return false;
		}
		return PGCDLFJOLEL.OOCOIBFDPPE(FAGAANBAKEH(HDJGMLMGAGK)) == 0;
	}

	public void AHDFBIKMBLN(uint HNDJFLMBJMI)
	{
		bool flag = false;
		OLNHKKBPACK dataById = LKPKEOCIFAI.ICFKGNNFGOI.GetDataById(HNDJFLMBJMI);
		if (dataById != null)
		{
			foreach (uint item in dataById.BHKLIAFGFBL)
			{
				IHLIMPKMAMA dataById2 = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(item);
				if (dataById2 != null && dataById2.PAPJDGEPNMB == 3)
				{
					string mDODOCLDJJO = FAGAANBAKEH(item);
					if (PGCDLFJOLEL.OOCOIBFDPPE(mDODOCLDJJO) == 0)
					{
						PGCDLFJOLEL.JLMFMPLFJFL(mDODOCLDJJO, 1);
						flag = true;
					}
				}
			}
		}
		if (flag)
		{
			NAPDKNLAKCF();
		}
	}

	public void DJPMMLABKOH(uint MGKBJEMCFNC)
	{
		PGCDLFJOLEL.JLMFMPLFJFL(PKDDFMLGIKN + MGKBJEMCFNC, 0);
		NAPDKNLAKCF();
	}

	public void EAODHKKKBMC()
	{
		HALPOFLJDIM = true;
	}

	public void JGJHLHDICDM()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CEKIDEMFAKK>(AFKDMDMGOAJ.MsgScNewGun, NGGFKJLKOIO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GLONNFAODGD>(AFKDMDMGOAJ.MsgScGetLobbyHandmadeCommonGift, FKKPEDHGLOM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JNBCHOEDPKL>(AFKDMDMGOAJ.MsgScLobbyHandGiftUsedCommonAdd, JGGJLCIHHIF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JMOLBCKHKOE>(AFKDMDMGOAJ.MsgScLobbyHandmadeGiftCommonUse, BGKBBOPAPDG);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnSchemeBackUpApply, ACECKGDHILH);
		Singleton<MessageSystemEx>.Instance.AddListener(5000u, BEELJPFHPGB);
	}

	public int JLOKCDPKBPA(uint KOKKEMABOMA)
	{
		int num = 0;
		foreach (NIEGLFOPNPO value in MPLGENBNAEO.Values)
		{
			IHLIMPKMAMA dataById = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(value.GCOIMLPPGIH);
			if (dataById != null && dataById.IGODHGLMPKI == KOKKEMABOMA)
			{
				num++;
			}
		}
		return num;
	}

	private void LFJPPLHICKH(uint? DAGGLJPPEGH)
	{
		if (FLNALGHCFJD == null)
		{
			OABAAGNAIJA.Clear();
		}
		else
		{
			OABAAGNAIJA = DDCLLDPLLLH(FLNALGHCFJD, BAIJJDBIOEF, DAGGLJPPEGH);
		}
	}

	public bool NGFAPBAOCLM(uint IACBOPKHPAB)
	{
		if (PGCDLFJOLEL.LJKDKLIKALA(CKBKMOABMIC + IACBOPKHPAB))
		{
			return PGCDLFJOLEL.OOCOIBFDPPE(CKBKMOABMIC + IACBOPKHPAB) == 1;
		}
		return false;
	}

	private KIDLKBDFPBL GEKCLCMBNLG(uint IMMJDDPMPDO, uint FODFCDFMHCG, ANKIMELBECF GEACDNOGEDO, uint FGGOFDJBDKM, uint IOFIAEPHKGL, uint FGCKOBMEKBH)
	{
		if (FODFCDFMHCG != 0)
		{
			NIEGLFOPNPO nIEGLFOPNPO = ECNAEJFBLOH(FODFCDFMHCG);
			if (nIEGLFOPNPO == null || (IMMJDDPMPDO != 0 && IMMJDDPMPDO != nIEGLFOPNPO.GCOIMLPPGIH))
			{
				throw new InvalidOperationException("Missing or mismatched wall ornament GUID: " + FODFCDFMHCG);
			}
			IMMJDDPMPDO = nIEGLFOPNPO.GCOIMLPPGIH;
			if (LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(IMMJDDPMPDO) == null)
			{
				throw new InvalidOperationException("Missing special wall ornament configuration: " + IMMJDDPMPDO);
			}
		}
		return new KIDLKBDFPBL(IMMJDDPMPDO, AKAJPMODIMI(IMMJDDPMPDO, FODFCDFMHCG).itemId, FODFCDFMHCG, GEACDNOGEDO, FGGOFDJBDKM, IOFIAEPHKGL, FGCKOBMEKBH);
	}

	public bool KANLBBOEPLO(uint IOFIAEPHKGL)
	{
		return !BHFPCLOIOHM(IOFIAEPHKGL);
	}

	public void BIOMKCMGCJK(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EDKDINNDDFG CS_0024_003C_003E8__locals6 = new EDKDINNDDFG();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.callback = JJKNCOLEFOO;
		HLMNGGHKKHG = false;
		OEGEDLDBAII();
		if (Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(new DKNDKBDDPHF(), (int code) =>
		{
			bool flag = code == -1000001 && CS_0024_003C_003E8__locals6._003C_003E4__this.HLMNGGHKKHG;
			if (!flag)
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.HLMNGGHKKHG = false;
			}
			CS_0024_003C_003E8__locals6.callback?.Invoke(flag ? (-1000001) : (-1000002));
		}) == 0)
		{
			CS_0024_003C_003E8__locals6.callback?.Invoke(-1000002);
		}
	}

	private async Task<bool> FHHLLMPEHGP(int CIKJEHLNBCI)
	{
		AHOCCFMCMMC = true;
		List<string> errors = new List<string>();
		Task<bool> task = (HALPOFLJDIM ? Task.FromResult(result: true) : KINJCANILGK("A", () =>
		{
			BPFJNDHMDEJ CS_0024_003C_003E8__locals6 = new BPFJNDHMDEJ();
			CS_0024_003C_003E8__locals6.completion = new TaskCompletionSource<bool>();
			Singleton<ELCLECKEIGP>.Instance.HHGHHKIFMMK((int code) =>
			{
				CS_0024_003C_003E8__locals6.completion.TrySetResult(code == -1000001);
			});
			return CS_0024_003C_003E8__locals6.completion.Task;
		}, errors));
		Task<bool> task2 = (HLMNGGHKKHG ? Task.FromResult(result: true) : KINJCANILGK("B", EBBHAIOGOGL, errors));
		Task<bool> task3 = (Singleton<ELCLECKEIGP>.Instance.OJFPNNPKJFB ? Task.FromResult(result: true) : KINJCANILGK("C", () =>
		{
			CMIDJKNHECP CS_0024_003C_003E8__locals7 = new CMIDJKNHECP();
			CS_0024_003C_003E8__locals7.completion = new TaskCompletionSource<bool>();
			Singleton<ELCLECKEIGP>.Instance.IDEICCIHJCF((int code) =>
			{
				CS_0024_003C_003E8__locals7.completion.TrySetResult(code == -1000001);
			}, AJOEKPKOLLE: true);
			return CS_0024_003C_003E8__locals7.completion.Task;
		}, errors));
		bool[] source = await Task.WhenAll<bool>(task, task2, task3);
		if (CIKJEHLNBCI != GBDFDFKEPIO)
		{
			return false;
		}
		bool num = source.All((bool result) => result) && CNAOCEDPNBH();
		if (!num)
		{
			PKBNBDOCMEM = ((errors.Count > 0) ? string.Join(", ", errors) : "Invalid wall inventory snapshot");
			UnityEngine.Debug.LogError("[WallOrnament] Load failed: " + PGHIFDEPJLF);
		}
		return num;
	}
}
