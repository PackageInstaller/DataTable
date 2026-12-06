using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;
using XLua;
using XLuaBase;

public class BOBHLFMFMNG
{
	internal enum IMDNMKDKKLF
	{
		NO,
		INFO,
		WARN,
		ERROR
	}

	public delegate void EGGGIODPAMA(IntPtr KAMIBMCMPJA, object BPNAMLNEDMJ);

	public delegate object MKMHHABABBC(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA);

	public delegate void BBEDPPGPFKL(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, object BPNAMLNEDMJ);

	public delegate bool ADCNHECGDFM<T>(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA);

	public delegate void MGILNMMIBGI<T>(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, out T AANCOLACKNB);

	[CompilerGenerated]
	private sealed class CGCMJHEKJJA
	{
		public Type delegateType;

		public CGCMJHEKJJA()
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
	private sealed class MEKEFOOGJFC
	{
		public MethodInfo genericMethodInfo;

		public CGCMJHEKJJA CS_0024_003C_003E8__locals1;

		public MEKEFOOGJFC()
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

		internal Delegate AMNOBCOMJPF(ANJMFHIAKAJ o)
		{
			return Delegate.CreateDelegate(CS_0024_003C_003E8__locals1.delegateType, o, genericMethodInfo);
		}
	}

	[CompilerGenerated]
	private sealed class DACNLHOFFMC
	{
		public MethodInfo methodInfo;

		public MEKEFOOGJFC CS_0024_003C_003E8__locals2;

		internal Delegate NHLEKBKABME(ANJMFHIAKAJ o)
		{
			return Delegate.CreateDelegate(CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.delegateType, o, methodInfo);
		}

		public DACNLHOFFMC()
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
	private sealed class ONOLNNGIIED
	{
		public Type delegateType;

		public ONOLNNGIIED()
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
	private sealed class MODPLHJKKCM
	{
		public MethodInfo foundMethod;

		public ONOLNNGIIED CS_0024_003C_003E8__locals1;

		public MODPLHJKKCM()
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

		internal Delegate FIBLAEFPJON(ANJMFHIAKAJ o)
		{
			return Delegate.CreateDelegate(CS_0024_003C_003E8__locals1.delegateType, o, foundMethod);
		}
	}

	[CompilerGenerated]
	private sealed class GDGHINFMLHI<T>
	{
		public MGILNMMIBGI<T> get;

		public Action<IntPtr, T> push;

		public Action<IntPtr, int, T> update;

		internal T HKEFPCBMEFF(IntPtr L, int idx)
		{
			get(L, idx, out var AANCOLACKNB);
			return AANCOLACKNB;
		}

		internal void JBEFPGMBMMP(IntPtr L, int idx, object obj)
		{
			update(L, idx, (T)obj);
		}

		internal object AOFPMDGAFIC(IntPtr L, int idx)
		{
			get(L, idx, out var AANCOLACKNB);
			return AANCOLACKNB;
		}

		public GDGHINFMLHI()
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

		internal void EEOIDOKDGBC(IntPtr L, object obj)
		{
			push(L, (T)obj);
		}
	}

	[CompilerGenerated]
	private sealed class DJMPIPGCKKH<T>
	{
		public ADCNHECGDFM<T> check;

		public DJMPIPGCKKH()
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

		internal bool ACHMFJILJLH(IntPtr L, int idx)
		{
			return check(L, idx);
		}
	}

	[CompilerGenerated]
	private sealed class OABGEMCGIKB<T>
	{
		public MGILNMMIBGI<T> get;

		internal object CJHFPIAKCFM(IntPtr L, int idx, object o)
		{
			get(L, idx, out var AANCOLACKNB);
			return AANCOLACKNB;
		}

		public OABGEMCGIKB()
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

	internal BDNBABGOJMM OOFLNAINEPA;

	internal PPNCNGDNLPK GBFCBGIABOF;

	internal HNBEBEBABFI PAKEDOFBBDN;

	internal readonly AIBDGDGBCOC IIMDABNHAKL = new AIBDGDGBCOC();

	internal readonly Dictionary<object, int> CLHOCGNPIEJ = new Dictionary<object, int>(new PJMEMCCJPIK());

	internal APNHOPGJGHN KHMOHFCNBGB;

	internal DPCHNIGGHFE FNGOIFLOGFO;

	internal List<Assembly> KKBFJHIJKJD;

	private lua_CSFunction LEPCOHFDGJK;

	private lua_CSFunction BDPNBOIOJCD;

	private lua_CSFunction FHMFGNEKHHJ;

	private readonly Dictionary<Type, Action<IntPtr>> EBJLGLBJPMD = new Dictionary<Type, Action<IntPtr>>();

	private readonly Dictionary<Type, Func<int, APNHOPGJGHN, HJMFBDDOMOE>> KJPGGDPOHML = new Dictionary<Type, Func<int, APNHOPGJGHN, HJMFBDDOMOE>>();

	private readonly Dictionary<Type, Type> PCLMBIDFEAL = new Dictionary<Type, Type>();

	private Dictionary<Type, bool> JOFAEBIBDDE = new Dictionary<Type, bool>();

	public int JDEMOHKMHOI;

	private MethodInfo[] FFGPCPDEFFF;

	private MethodInfo[] GMKNJLMFNDJ;

	private Dictionary<Type, Func<ANJMFHIAKAJ, Delegate>> HKPKDPJBBKP = new Dictionary<Type, Func<ANJMFHIAKAJ, Delegate>>();

	private Dictionary<int, WeakReference> AOELNDJEJMP = new Dictionary<int, WeakReference>();

	private int LJNJFLBDLEG = -1;

	private int PEELBCHOEED = -1;

	private int LEGEGDMPNPC = -1;

	private Dictionary<Type, int> OMMFPCEAPIC = new Dictionary<Type, int>();

	private Dictionary<int, Type> IGKGIJNJMNI = new Dictionary<int, Type>();

	private HashSet<Type> AAAIFGKEIHD = new HashSet<Type>();

	private Dictionary<object, int> CIADOPGFKPB = new Dictionary<object, int>();

	private List<lua_CSFunction> DMFBAPPMNDG = new List<lua_CSFunction>();

	private Dictionary<Type, EGGGIODPAMA> BHNOGEKBCJN = new Dictionary<Type, EGGGIODPAMA>();

	private Dictionary<Type, MKMHHABABBC> KAEFHKOIKHA = new Dictionary<Type, MKMHHABABBC>();

	private Dictionary<Type, BBEDPPGPFKL> EIMNOJGCDLN = new Dictionary<Type, BBEDPPGPFKL>();

	private Dictionary<Type, Delegate> NAKIIALBAMD;

	private Dictionary<Type, Delegate> NAJMBALMEMF;

	private int FGBGKOABGFE = -1;

	public bool FNPMCKDJFOE(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		if (FGBGKOABGFE == -1)
		{
			return false;
		}
		return HPOICJENMAH.OGFOMHJICLF(KAMIBMCMPJA, JFDBEBMJNEE) == FGBGKOABGFE;
	}

	public Type PKKHKAKMALM(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA)
	{
		Type value = null;
		int num = HPOICJENMAH.OGFOMHJICLF(KAMIBMCMPJA, OGDJMLEPNMA);
		if (num != -1)
		{
			IGKGIJNJMNI.TryGetValue(num, out value);
		}
		return value;
	}

	public T IFHKAEOLAGP<T>(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE) where T : class
	{
		if (HPOICJENMAH.LPIJFALJKCK(KAMIBMCMPJA, JFDBEBMJNEE))
		{
			return LPGJGKLLMMH(KAMIBMCMPJA, typeof(T), JFDBEBMJNEE) as T;
		}
		if (HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, JFDBEBMJNEE) == FMPPFHIOMEA.LUA_TUSERDATA)
		{
			return (T)AAHLDFILEFH(KAMIBMCMPJA, JFDBEBMJNEE);
		}
		return null;
	}

	private void JIIDNPAJJBN()
	{
	}

	private Func<ANJMFHIAKAJ, Delegate> NGPLHLEFMBJ(ANJMFHIAKAJ NMMOCLDOLIG, Type FIOLJEINFDA, MethodInfo PIFFNOOPBFP)
	{
		CGCMJHEKJJA cGCMJHEKJJA = new CGCMJHEKJJA();
		cGCMJHEKJJA.delegateType = FIOLJEINFDA;
		Func<ANJMFHIAKAJ, Delegate> func = null;
		if (FFGPCPDEFFF == null)
		{
			MethodInfo[] methods = typeof(DelegateBridge).GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
			FFGPCPDEFFF = methods.Where((MethodInfo m) => m.Name == "Action").OrderBy((Func<MethodInfo, int>)((MethodInfo m) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid metadata token*/;
			})).ToArray();
			GMKNJLMFNDJ = methods.Where((MethodInfo m) => m.Name == "Func").OrderBy((Func<MethodInfo, int>)((MethodInfo m) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid metadata token*/;
			})).ToArray();
		}
		if (FFGPCPDEFFF.Length != 5 || GMKNJLMFNDJ.Length != 5)
		{
			return null;
		}
		ParameterInfo[] parameters = PIFFNOOPBFP.GetParameters();
		if ((IELPCHNHIAE.MECLEDEDMPC(PIFFNOOPBFP.ReturnType) && PIFFNOOPBFP.ReturnType != typeof(void)) || parameters.Length > 4)
		{
			func = (ANJMFHIAKAJ x) =>
			{
				/*Error: Read out of bounds.*/;
			};
		}
		else
		{
			ParameterInfo[] array = parameters;
			foreach (ParameterInfo parameterInfo in array)
			{
				if (IELPCHNHIAE.MECLEDEDMPC(parameterInfo.ParameterType) || parameterInfo.IsOut || parameterInfo.ParameterType.IsByRef)
				{
					func = (ANJMFHIAKAJ x) =>
					{
						/*Error: Read out of bounds.*/;
					};
					break;
				}
			}
			if (func == null)
			{
				MEKEFOOGJFC CS_0024_003C_003E8__locals8 = new MEKEFOOGJFC();
				CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1 = cGCMJHEKJJA;
				IEnumerable<Type> enumerable = parameters.Select((ParameterInfo pinfo) => pinfo.ParameterType);
				CS_0024_003C_003E8__locals8.genericMethodInfo = null;
				if (PIFFNOOPBFP.ReturnType == typeof(void))
				{
					CS_0024_003C_003E8__locals8.genericMethodInfo = FFGPCPDEFFF[parameters.Length];
				}
				else
				{
					CS_0024_003C_003E8__locals8.genericMethodInfo = GMKNJLMFNDJ[parameters.Length];
					enumerable = enumerable.Concat(new Type[1] { PIFFNOOPBFP.ReturnType });
				}
				if (CS_0024_003C_003E8__locals8.genericMethodInfo.IsGenericMethodDefinition)
				{
					DACNLHOFFMC dACNLHOFFMC = new DACNLHOFFMC();
					dACNLHOFFMC.CS_0024_003C_003E8__locals2 = CS_0024_003C_003E8__locals8;
					dACNLHOFFMC.methodInfo = dACNLHOFFMC.CS_0024_003C_003E8__locals2.genericMethodInfo.MakeGenericMethod(enumerable.ToArray());
					func = (ANJMFHIAKAJ o) => Delegate.CreateDelegate(dACNLHOFFMC.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.delegateType, o, dACNLHOFFMC.methodInfo);
				}
				else
				{
					func = (ANJMFHIAKAJ o) => Delegate.CreateDelegate(CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1.delegateType, o, CS_0024_003C_003E8__locals8.genericMethodInfo);
				}
			}
		}
		return func;
	}

	private void PDCEHBPGDEK(Type PAPJDGEPNMB, EGGGIODPAMA OIAODKAJCGJ, MKMHHABABBC HMNCDLFDAHL, BBEDPPGPFKL OHLLHOPBMBI)
	{
		if (OIAODKAJCGJ != null)
		{
			BHNOGEKBCJN.Add(PAPJDGEPNMB, OIAODKAJCGJ);
		}
		if (HMNCDLFDAHL != null)
		{
			KAEFHKOIKHA.Add(PAPJDGEPNMB, HMNCDLFDAHL);
		}
		if (OHLLHOPBMBI != null)
		{
			EIMNOJGCDLN.Add(PAPJDGEPNMB, OHLLHOPBMBI);
		}
	}

	public void PANOHGFDBLG(IntPtr KAMIBMCMPJA)
	{
		if (HPOICJENMAH.MCNJDBMHNMD(KAMIBMCMPJA, "xlua") != 0)
		{
			throw new Exception("call xlua_getglobal fail!" + HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, -1));
		}
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "import_type");
		HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, LEPCOHFDGJK);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "import_generic_type");
		HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, DPCHNIGGHFE.IMFABDEAJBG);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "cast");
		HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, FHMFGNEKHHJ);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "load_assembly");
		HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, BDPNBOIOJCD);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "access");
		HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, DPCHNIGGHFE.POKHKAHPFAF);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "private_accessible");
		HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, DPCHNIGGHFE.IGLEEFELPOJ);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "metatable_operation");
		HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, DPCHNIGGHFE.PDDEHDDJLCM);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "tofunction");
		HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, DPCHNIGGHFE.JIOCNDFJJKN);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "get_generic_method");
		HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, DPCHNIGGHFE.BBCHJKEBBAF);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "release");
		HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, DPCHNIGGHFE.AMKJCLAACML);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
		HPOICJENMAH.APHGMBGPMNN(KAMIBMCMPJA, 1, 4);
		LJNJFLBDLEG = HPOICJENMAH.HILMAJAPBPN(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		HPOICJENMAH.APHGMBGPMNN(KAMIBMCMPJA, 1, 4);
		PEELBCHOEED = HPOICJENMAH.HILMAJAPBPN(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
	}

	public BOBHLFMFMNG(APNHOPGJGHN GHMMHBPKEJA, IntPtr KAMIBMCMPJA)
	{
		KKBFJHIJKJD = new List<Assembly>();
		KKBFJHIJKJD.Add(Assembly.GetExecutingAssembly());
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		CPCIOAJFIBH(assemblies, "mscorlib,");
		CPCIOAJFIBH(assemblies, "System,");
		CPCIOAJFIBH(assemblies, "System.Core,");
		Assembly[] array = assemblies;
		foreach (Assembly item in array)
		{
			if (!KKBFJHIJKJD.Contains(item))
			{
				KKBFJHIJKJD.Add(item);
			}
		}
		KHMOHFCNBGB = GHMMHBPKEJA;
		PAKEDOFBBDN = new HNBEBEBABFI(this);
		GBFCBGIABOF = new PPNCNGDNLPK(this);
		OOFLNAINEPA = new BDNBABGOJMM(this, GBFCBGIABOF, PAKEDOFBBDN);
		FNGOIFLOGFO = new DPCHNIGGHFE();
		LEPCOHFDGJK = DPCHNIGGHFE.LKDCNIIOLLE;
		BDPNBOIOJCD = DPCHNIGGHFE.CJHCFDGGMJP;
		FHMFGNEKHHJ = DPCHNIGGHFE.AAHLMJMJLOG;
		HPOICJENMAH.AICFGEODFIP(KAMIBMCMPJA);
		HPOICJENMAH.AICFGEODFIP(KAMIBMCMPJA);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "__mode");
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "v");
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		HPOICJENMAH.GLPHBFIGBHJ(KAMIBMCMPJA, -2);
		JDEMOHKMHOI = HPOICJENMAH.HILMAJAPBPN(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		JIIDNPAJJBN();
	}

	public void JPHACMHIPDK(IntPtr KAMIBMCMPJA, Type PAPJDGEPNMB)
	{
		if (!AAAIFGKEIHD.Contains(PAPJDGEPNMB))
		{
			AAAIFGKEIHD.Add(PAPJDGEPNMB);
			if (OMMFPCEAPIC.ContainsKey(PAPJDGEPNMB))
			{
				MHOBKLFLMNE.ODJCGJKKACM(KAMIBMCMPJA, PAPJDGEPNMB);
			}
		}
	}

	public void AACMDEJIFGM(IntPtr KAMIBMCMPJA, int GPOBGIEPJFC, bool PCAJLKGMLMB)
	{
		if (PCAJLKGMLMB)
		{
			HPOICJENMAH.ABLCLDHKKFF(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE, GPOBGIEPJFC);
			if (HPOICJENMAH.KJPICIIOLOE(KAMIBMCMPJA, -1))
			{
				HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
			}
			else
			{
				HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, -1);
				HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
				if (HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, -1) == FMPPFHIOMEA.LUA_TNUMBER && HPOICJENMAH.JKOLGKLPIDM(KAMIBMCMPJA, -1) == GPOBGIEPJFC)
				{
					HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
					HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
					HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
				}
				else
				{
					HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 2);
				}
			}
			HPOICJENMAH.BJNIHNMKBFA(KAMIBMCMPJA, GPOBGIEPJFC);
			AOELNDJEJMP.Remove(GPOBGIEPJFC);
		}
		else
		{
			HPOICJENMAH.BJNIHNMKBFA(KAMIBMCMPJA, GPOBGIEPJFC);
		}
	}

	internal void KOGFJMOJEEH(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		int num = HPOICJENMAH.IBKLNCHCFAL(KAMIBMCMPJA, JFDBEBMJNEE);
		if (num != -1)
		{
			object obj = IIMDABNHAKL.CACECLIBKJB(num, null);
			if (obj != null && CLHOCGNPIEJ.ContainsKey(obj))
			{
				CLHOCGNPIEJ.Remove(obj);
			}
		}
	}

	private bool JDPJEMJPGGP(Type PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB == null)
		{
			return true;
		}
		if (PAPJDGEPNMB.IsGenericType && PAPJDGEPNMB.GetGenericTypeDefinition() == typeof(RepeatedField<>))
		{
			return true;
		}
		if (PAPJDGEPNMB.IsGenericType && PAPJDGEPNMB.GetGenericTypeDefinition() == typeof(MapField<, >))
		{
			return true;
		}
		return false;
	}

	public object LAJPFDEADNI(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		return DFILJOJJPKJ(KAMIBMCMPJA, JFDBEBMJNEE, HPOICJENMAH.JDGFHKKNLNG(KAMIBMCMPJA, JFDBEBMJNEE));
	}

	public bool CNAEOGFKGJC(IntPtr KAMIBMCMPJA, Type PAPJDGEPNMB)
	{
		if (JOFAEBIBDDE.ContainsKey(PAPJDGEPNMB))
		{
			return true;
		}
		JOFAEBIBDDE.Add(PAPJDGEPNMB, value: true);
		HPOICJENMAH.LKMFMDNABJN(KAMIBMCMPJA, PAPJDGEPNMB.FullName);
		HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
		int num = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		if (EBJLGLBJPMD.TryGetValue(PAPJDGEPNMB, out var value))
		{
			EBJLGLBJPMD.Remove(PAPJDGEPNMB);
			value(KAMIBMCMPJA);
		}
		else
		{
			MHOBKLFLMNE.KBHKNOHHMIG(KAMIBMCMPJA, PAPJDGEPNMB, AAAIFGKEIHD.Contains(PAPJDGEPNMB));
		}
		if (num != HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA))
		{
			throw new Exception("top change, before:" + num + ", after:" + HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA));
		}
		Type[] nestedTypes = PAPJDGEPNMB.GetNestedTypes(BindingFlags.Public);
		foreach (Type pAPJDGEPNMB in nestedTypes)
		{
			if (!pAPJDGEPNMB.GDJDHNJEEAI())
			{
				KEBACILIAGK(KAMIBMCMPJA, pAPJDGEPNMB);
			}
		}
		return true;
	}

	public T[] KDFHGNKFADF<T>(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		T[] array = new T[Math.Max(HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA) - JFDBEBMJNEE + 1, 0)];
		for (int i = 0; i < array.Length; i++)
		{
			GMBACJEEACH(KAMIBMCMPJA, JFDBEBMJNEE + i, out array[i]);
		}
		return array;
	}

	public void Update(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE, object BPNAMLNEDMJ)
	{
		int num = HPOICJENMAH.JDGFHKKNLNG(KAMIBMCMPJA, JFDBEBMJNEE);
		if (num != -1)
		{
			IIMDABNHAKL.CACECLIBKJB(num, BPNAMLNEDMJ);
			return;
		}
		if (EIMNOJGCDLN.TryGetValue(BPNAMLNEDMJ.GetType(), out var value))
		{
			value(KAMIBMCMPJA, JFDBEBMJNEE, BPNAMLNEDMJ);
			return;
		}
		throw new Exception(string.Concat("can not update [", BPNAMLNEDMJ, "]"));
	}

	public decimal CJIPBAKNFAG(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_0007: Stack underflow*/)[/*Error near IL_0007: Stack underflow*/] = (int)/*Error near IL_0007: Stack underflow*/;
		/*Error near IL_0007: Invalid calli metadata token*/;
	}

	public void GMBACJEEACH<T>(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE, out T NECKPKCEBJM)
	{
		if (EJBAOHKCCPA<Func<IntPtr, int, T>>(typeof(T), out var GLOMABFJPLO))
		{
			NECKPKCEBJM = GLOMABFJPLO(KAMIBMCMPJA, JFDBEBMJNEE);
		}
		else
		{
			NECKPKCEBJM = (T)FFIDBACBGBP(KAMIBMCMPJA, JFDBEBMJNEE, typeof(T));
		}
	}

	private Delegate OHBBMOMOFAG(ANJMFHIAKAJ NMMOCLDOLIG, Type FIOLJEINFDA)
	{
		ONOLNNGIIED oNOLNNGIIED = new ONOLNNGIIED();
		oNOLNNGIIED.delegateType = FIOLJEINFDA;
		Delegate obj = NMMOCLDOLIG.IHPHLEANJGD(oNOLNNGIIED.delegateType);
		if ((object)obj != null)
		{
			return obj;
		}
		if (oNOLNNGIIED.delegateType == typeof(Delegate) || oNOLNNGIIED.delegateType == typeof(MulticastDelegate))
		{
			return null;
		}
		if (!HKPKDPJBBKP.TryGetValue(oNOLNNGIIED.delegateType, out var value))
		{
			MethodInfo method = oNOLNNGIIED.delegateType.GetMethod("Invoke");
			MethodInfo[] array = (from m in NMMOCLDOLIG.GetType().GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public)
				where !m.IsGenericMethodDefinition && (m.Name.StartsWith("__Gen_Delegate_Imp") || m.Name == "Action")
				select m).ToArray();
			for (int num = 0; num < array.Length; num++)
			{
				if (!array[num].IsConstructor && MHOBKLFLMNE.JCBCBJGGHCF(method, array[num]))
				{
					MODPLHJKKCM mODPLHJKKCM = new MODPLHJKKCM();
					mODPLHJKKCM.CS_0024_003C_003E8__locals1 = oNOLNNGIIED;
					mODPLHJKKCM.foundMethod = array[num];
					value = (ANJMFHIAKAJ o) => Delegate.CreateDelegate(mODPLHJKKCM.CS_0024_003C_003E8__locals1.delegateType, o, mODPLHJKKCM.foundMethod);
					break;
				}
			}
			if (value == null)
			{
				value = NGPLHLEFMBJ(NMMOCLDOLIG, oNOLNNGIIED.delegateType, method);
			}
			HKPKDPJBBKP.Add(oNOLNNGIIED.delegateType, value);
		}
		obj = value(NMMOCLDOLIG);
		if ((object)obj != null)
		{
			return obj;
		}
		throw new InvalidCastException("This type must add to CSharpCallLua: " + oNOLNNGIIED.delegateType.BDLKHFPEKDF());
	}

	private string HBPFDGHBEPP(Type GIANBBJADPH)
	{
		string text = GIANBBJADPH.FullName ?? GIANBBJADPH.Name;
		if (GIANBBJADPH.IsGenericType && !GIANBBJADPH.IsGenericTypeDefinition)
		{
			return HBPFDGHBEPP(GIANBBJADPH.GetGenericTypeDefinition()) + "<" + string.Join(",", GIANBBJADPH.GetGenericArguments().Select(HBPFDGHBEPP)) + ">";
		}
		if (GIANBBJADPH.IsGenericTypeDefinition)
		{
			return text.Remove(text.IndexOf('`'));
		}
		return text;
	}

	public void OAOIFHGBCDP(IntPtr KAMIBMCMPJA, object BPHHALPPCME, int LKKDKMMMOKM)
	{
		if (BPHHALPPCME == null)
		{
			HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
			return;
		}
		int value = -1;
		if (!CLHOCGNPIEJ.TryGetValue(BPHHALPPCME, out value) || HPOICJENMAH.NOGHCJEOIJA(KAMIBMCMPJA, value, JDEMOHKMHOI) != 1)
		{
			value = EJDAEAJLJEH(BPHHALPPCME, NCBGNEEPIMJ: false, DLIPCCHMMCB: false);
			HPOICJENMAH.AEKBGBEMMFA(KAMIBMCMPJA, value, LKKDKMMMOKM, HHCABGLKEBK: true, JDEMOHKMHOI);
		}
	}

	internal int PAJODOABJAH(IntPtr KAMIBMCMPJA, Type PAPJDGEPNMB, out bool BNHLNNBFCML, IMDNMKDKKLF LNPBMBFNDHG = IMDNMKDKKLF.WARN)
	{
		BNHLNNBFCML = false;
		if (!OMMFPCEAPIC.TryGetValue(PAPJDGEPNMB, out var value))
		{
			if (PAPJDGEPNMB.IsArray)
			{
				if (LJNJFLBDLEG == -1)
				{
					throw new Exception("Fatal Exception! Array Metatable not inited!");
				}
				return LJNJFLBDLEG;
			}
			if (typeof(MulticastDelegate).IsAssignableFrom(PAPJDGEPNMB))
			{
				if (PEELBCHOEED == -1)
				{
					throw new Exception("Fatal Exception! Delegate Metatable not inited!");
				}
				CNAEOGFKGJC(KAMIBMCMPJA, PAPJDGEPNMB);
				return PEELBCHOEED;
			}
			BNHLNNBFCML = true;
			Type value2 = null;
			PCLMBIDFEAL.TryGetValue(PAPJDGEPNMB, out value2);
			HPOICJENMAH.BCNMPIIDEFH(KAMIBMCMPJA, (value2 == null) ? PAPJDGEPNMB.FullName : value2.FullName);
			if (HPOICJENMAH.KJPICIIOLOE(KAMIBMCMPJA, -1))
			{
				HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
				if (!CNAEOGFKGJC(KAMIBMCMPJA, (value2 == null) ? PAPJDGEPNMB : value2))
				{
					throw new Exception("Fatal: can not load metatable of type:" + PAPJDGEPNMB);
				}
				HPOICJENMAH.BCNMPIIDEFH(KAMIBMCMPJA, (value2 == null) ? PAPJDGEPNMB.FullName : value2.FullName);
			}
			if (OMMFPCEAPIC.TryGetValue(PAPJDGEPNMB, out value))
			{
				HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
			}
			else
			{
				if (IELPCHNHIAE.AAHHAIDKIOP(PAPJDGEPNMB))
				{
					HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "__band");
					HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, FNGOIFLOGFO.PFLLGGMDIDI);
					HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
					HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "__bor");
					HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, FNGOIFLOGFO.CMCFCGCMLLD);
					HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
				}
				if (typeof(IEnumerable).IsAssignableFrom(PAPJDGEPNMB))
				{
					HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "__pairs");
					HPOICJENMAH.JKBLHGGOOME(KAMIBMCMPJA, LEGEGDMPNPC);
					HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
				}
				HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, -1);
				value = HPOICJENMAH.HILMAJAPBPN(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
				HPOICJENMAH.PDKHMDEMGCI(KAMIBMCMPJA, value);
				HPOICJENMAH.CCIJDFPPPOC(KAMIBMCMPJA, -2, 1L);
				HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
				if (IELPCHNHIAE.MECLEDEDMPC(PAPJDGEPNMB))
				{
					IGKGIJNJMNI.Add(value, PAPJDGEPNMB);
				}
				OMMFPCEAPIC.Add(PAPJDGEPNMB, value);
			}
		}
		return value;
	}

	internal lua_CSFunction GPFBHMAMKBH(int JFDBEBMJNEE)
	{
		return DMFBAPPMNDG.get_Item(JFDBEBMJNEE);
	}

	public void DKFGGMGIDHM(IntPtr KAMIBMCMPJA, lua_CSFunction BPHHALPPCME)
	{
		if (MHOBKLFLMNE.LCMDOLNLFIF(BPHHALPPCME))
		{
			HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, BPHHALPPCME);
			return;
		}
		DKFGGMGIDHM(KAMIBMCMPJA, (object)BPHHALPPCME);
		HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, FNGOIFLOGFO.MLNGOJHOMKJ, 1);
	}

	public object MLAFDPNMEFH(IntPtr KAMIBMCMPJA, Type IGMANKJDIKO, int OGDJMLEPNMA)
	{
		if (!KJPGGDPOHML.TryGetValue(IGMANKJDIKO, out var value))
		{
			throw new InvalidCastException("This type must add to CSharpCallLua: " + IGMANKJDIKO);
		}
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, OGDJMLEPNMA);
		return value(HPOICJENMAH.HILMAJAPBPN(KAMIBMCMPJA), KHMOHFCNBGB);
	}

	public Array KDFHGNKFADF(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE, Type PAPJDGEPNMB)
	{
		Array array = Array.CreateInstance(PAPJDGEPNMB, Math.Max(HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA) - JFDBEBMJNEE + 1, 0));
		for (int i = 0; i < array.Length; i++)
		{
			array.SetValue(FFIDBACBGBP(KAMIBMCMPJA, JFDBEBMJNEE + i, PAPJDGEPNMB), i);
		}
		return array;
	}

	public void GJHKKJPMLAG<T>(ADCNHECGDFM<T> EIPOGFFOLCB)
	{
		DJMPIPGCKKH<T> CS_0024_003C_003E8__locals2 = new DJMPIPGCKKH<T>();
		CS_0024_003C_003E8__locals2.check = EIPOGFFOLCB;
		GBFCBGIABOF.MMBJCFLEMGP(typeof(T), (IntPtr L, int idx) => CS_0024_003C_003E8__locals2.check(L, idx));
	}

	private bool MCIJHLJGMNO<T>(Type PAPJDGEPNMB, out T GLOMABFJPLO) where T : class
	{
		if (NAKIIALBAMD == null)
		{
			NAKIIALBAMD = new Dictionary<Type, Delegate>
			{
				{
					typeof(int),
					new Action<IntPtr, int>(HPOICJENMAH.EECGPNBGNEM)
				},
				{
					typeof(double),
					new Action<IntPtr, double>(HPOICJENMAH.PDKHMDEMGCI)
				},
				{
					typeof(string),
					new Action<IntPtr, string>(HPOICJENMAH.KABBFANMKNP)
				},
				{
					typeof(byte[]),
					new Action<IntPtr, byte[]>(HPOICJENMAH.KABBFANMKNP)
				},
				{
					typeof(bool),
					new Action<IntPtr, bool>(HPOICJENMAH.NAJIEKBPGHP)
				},
				{
					typeof(long),
					new Action<IntPtr, long>(HPOICJENMAH.LELCMJHGFGP)
				},
				{
					typeof(ulong),
					new Action<IntPtr, ulong>(HPOICJENMAH.JCAEAEBPNHF)
				},
				{
					typeof(IntPtr),
					new Action<IntPtr, IntPtr>(HPOICJENMAH.JENOLLFBEJP)
				},
				{
					typeof(decimal),
					new Action<IntPtr, decimal>(BJJGJGHOHPA)
				},
				{
					typeof(byte),
					(Action<IntPtr, byte>)((IntPtr L, byte v) =>
					{
						HPOICJENMAH.EECGPNBGNEM(L, v);
					})
				},
				{
					typeof(sbyte),
					(Action<IntPtr, sbyte>)((IntPtr L, sbyte v) =>
					{
						HPOICJENMAH.EECGPNBGNEM(L, v);
					})
				},
				{
					typeof(char),
					(Action<IntPtr, char>)((IntPtr L, char v) =>
					{
						HPOICJENMAH.EECGPNBGNEM(L, v);
					})
				},
				{
					typeof(short),
					(Action<IntPtr, short>)((IntPtr L, short v) =>
					{
						HPOICJENMAH.EECGPNBGNEM(L, v);
					})
				},
				{
					typeof(ushort),
					(Action<IntPtr, ushort>)((IntPtr L, ushort v) =>
					{
						HPOICJENMAH.EECGPNBGNEM(L, v);
					})
				},
				{
					typeof(uint),
					new Action<IntPtr, uint>(HPOICJENMAH.PIKHOFLGJBI)
				},
				{
					typeof(float),
					(Action<IntPtr, float>)((IntPtr L, float v) =>
					{
						HPOICJENMAH.PDKHMDEMGCI(L, v);
					})
				}
			};
		}
		if (NAKIIALBAMD.TryGetValue(PAPJDGEPNMB, out var value))
		{
			GLOMABFJPLO = value as T;
			return true;
		}
		GLOMABFJPLO = null;
		return false;
	}

	private bool OELEOJODNLB(Type PAPJDGEPNMB, string AOIIMBHJNBI)
	{
		MethodInfo[] methods = PAPJDGEPNMB.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
		for (int i = 0; i < methods.Length; i++)
		{
			if (methods[i].Name == AOIIMBHJNBI)
			{
				return true;
			}
		}
		return false;
	}

	private void CPCIOAJFIBH(IEnumerable<Assembly> GHLPHJMBFMD, string LOFOELMBDBM)
	{
		foreach (Assembly item in GHLPHJMBFMD)
		{
			if (item.FullName.StartsWith(LOFOELMBDBM) && !KKBFJHIJKJD.Contains(item))
			{
				KKBFJHIJKJD.Add(item);
				break;
			}
		}
	}

	public void DBPLOKDKJGI(Type PAPJDGEPNMB, Action<IntPtr> PKIDNMFEDKI)
	{
		EBJLGLBJPMD.set_Item(PAPJDGEPNMB, PKIDNMFEDKI);
	}

	public bool HAFIMKLPKPA(Type PAPJDGEPNMB)
	{
		return BHNOGEKBCJN.ContainsKey(PAPJDGEPNMB);
	}

	public void FDMIPCOJMAL(IntPtr KAMIBMCMPJA)
	{
		MHOBKLFLMNE.DLFDEINKKCK(null, KAMIBMCMPJA, this, 3, 0, 0, 0, PEELBCHOEED);
		MHOBKLFLMNE.PGPLKNAFHDM(KAMIBMCMPJA, -4, "__call", DPCHNIGGHFE.JJIBELNOCPK);
		MHOBKLFLMNE.PGPLKNAFHDM(KAMIBMCMPJA, -4, "__add", DPCHNIGGHFE.DJCOELINCBN);
		MHOBKLFLMNE.PGPLKNAFHDM(KAMIBMCMPJA, -4, "__sub", DPCHNIGGHFE.FMIBMKNHLEA);
		MHOBKLFLMNE.DIDHAEDABDO(null, KAMIBMCMPJA, this, null, null, typeof(MulticastDelegate), null, null);
	}

	public int NGHBGKGCAPK(IntPtr KAMIBMCMPJA, Type PAPJDGEPNMB, int OGDJMLEPNMA)
	{
		object obj = null;
		switch (HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, OGDJMLEPNMA))
		{
		case FMPPFHIOMEA.LUA_TNUMBER:
		{
			int value2 = (int)HPOICJENMAH.GNNKNPANCNO(KAMIBMCMPJA, OGDJMLEPNMA);
			obj = Enum.ToObject(PAPJDGEPNMB, value2);
			break;
		}
		case FMPPFHIOMEA.LUA_TSTRING:
		{
			string value = HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, OGDJMLEPNMA);
			obj = Enum.Parse(PAPJDGEPNMB, value);
			break;
		}
		default:
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "#1 argument must be a integer or a string");
		}
		BMMKCGPJIJK(KAMIBMCMPJA, obj);
		return 1;
	}

	public void GNICHDPGHFF(Type PAPJDGEPNMB, Func<int, APNHOPGJGHN, HJMFBDDOMOE> LNEJKGLJINL)
	{
		KJPGGDPOHML.Add(PAPJDGEPNMB, LNEJKGLJINL);
	}

	public void EJLODEGGMAA<T>(MGILNMMIBGI<T> HMNCDLFDAHL)
	{
		OABGEMCGIKB<T> CS_0024_003C_003E8__locals2 = new OABGEMCGIKB<T>();
		CS_0024_003C_003E8__locals2.get = HMNCDLFDAHL;
		PAKEDOFBBDN.BDHEBBMNNIN(typeof(T), (IntPtr L, int idx, object o) =>
		{
			CS_0024_003C_003E8__locals2.get(L, idx, out var AANCOLACKNB);
			return AANCOLACKNB;
		});
	}

	internal object[] KBOAKFDLEHH(IntPtr KAMIBMCMPJA, int JAGKPAKOBMO, Type[] HFHOEPFBAOD)
	{
		int num = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		if (JAGKPAKOBMO == num)
		{
			return null;
		}
		ArrayList arrayList = new ArrayList();
		int num2 = ((HFHOEPFBAOD[0] == typeof(void)) ? 1 : 0);
		for (int i = JAGKPAKOBMO + 1; i <= num; i++)
		{
			arrayList.Add(FFIDBACBGBP(KAMIBMCMPJA, i, HFHOEPFBAOD[num2]));
			num2++;
		}
		HPOICJENMAH.OEIKCAOKJNI(KAMIBMCMPJA, JAGKPAKOBMO);
		return arrayList.ToArray();
	}

	internal void GOBELMMCBPL(int BJOCHNDFHCD)
	{
		if (!IIMDABNHAKL.PJLPKNLMIEL(BJOCHNDFHCD, out var BPNAMLNEDMJ))
		{
			return;
		}
		IIMDABNHAKL.BPHECINOEEH(BJOCHNDFHCD);
		if (BPNAMLNEDMJ == null)
		{
			return;
		}
		bool flag = IELPCHNHIAE.AAHHAIDKIOP(BPNAMLNEDMJ.GetType());
		if ((flag ? CIADOPGFKPB.TryGetValue(BPNAMLNEDMJ, out var value) : CLHOCGNPIEJ.TryGetValue(BPNAMLNEDMJ, out value)) && value == BJOCHNDFHCD)
		{
			if (flag)
			{
				CIADOPGFKPB.Remove(BPNAMLNEDMJ);
			}
			else
			{
				CLHOCGNPIEJ.Remove(BPNAMLNEDMJ);
			}
		}
	}

	internal object FFIDBACBGBP(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		return PAKEDOFBBDN.KDEODJLNJAL(typeof(object))(KAMIBMCMPJA, JFDBEBMJNEE, null);
	}

	public object LPGJGKLLMMH(IntPtr KAMIBMCMPJA, Type FIOLJEINFDA, int OGDJMLEPNMA)
	{
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, OGDJMLEPNMA);
		HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		if (!HPOICJENMAH.KJPICIIOLOE(KAMIBMCMPJA, -1))
		{
			int key = HPOICJENMAH.JKOLGKLPIDM(KAMIBMCMPJA, -1);
			HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
			if (AOELNDJEJMP.get_Item(key).IsAlive)
			{
				if (FIOLJEINFDA == null)
				{
					return AOELNDJEJMP.get_Item(key).Target;
				}
				ANJMFHIAKAJ aNJMFHIAKAJ = AOELNDJEJMP.get_Item(key).Target as ANJMFHIAKAJ;
				if (aNJMFHIAKAJ.GLKOAAPBEHP(FIOLJEINFDA, out var IMBDBDFDNLH))
				{
					return IMBDBDFDNLH;
				}
				IMBDBDFDNLH = OHBBMOMOFAG(aNJMFHIAKAJ, FIOLJEINFDA);
				aNJMFHIAKAJ.IBOPGOHIEOA(FIOLJEINFDA, IMBDBDFDNLH);
				return IMBDBDFDNLH;
			}
		}
		else
		{
			HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
		}
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, OGDJMLEPNMA);
		int num = HPOICJENMAH.HILMAJAPBPN(KAMIBMCMPJA);
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, OGDJMLEPNMA);
		HPOICJENMAH.PDKHMDEMGCI(KAMIBMCMPJA, num);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		ANJMFHIAKAJ aNJMFHIAKAJ2;
		try
		{
			aNJMFHIAKAJ2 = new DelegateBridge(num, KHMOHFCNBGB);
		}
		catch (Exception ex)
		{
			HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, OGDJMLEPNMA);
			HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
			HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
			HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
			HPOICJENMAH.CCIJDFPPPOC(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE, num);
			throw ex;
		}
		if (FIOLJEINFDA == null)
		{
			AOELNDJEJMP.set_Item(num, new WeakReference(aNJMFHIAKAJ2));
			return aNJMFHIAKAJ2;
		}
		try
		{
			Delegate obj = OHBBMOMOFAG(aNJMFHIAKAJ2, FIOLJEINFDA);
			aNJMFHIAKAJ2.IBOPGOHIEOA(FIOLJEINFDA, obj);
			AOELNDJEJMP.set_Item(num, new WeakReference(aNJMFHIAKAJ2));
			return obj;
		}
		catch (Exception ex2)
		{
			aNJMFHIAKAJ2.Dispose();
			throw ex2;
		}
	}

	public bool OAAOPNIDFAH(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE, Type PAPJDGEPNMB)
	{
		if (HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, JFDBEBMJNEE) == FMPPFHIOMEA.LUA_TUSERDATA)
		{
			int num = HPOICJENMAH.IBKLNCHCFAL(KAMIBMCMPJA, JFDBEBMJNEE);
			if (num != -1 && IIMDABNHAKL.PJLPKNLMIEL(num, out var BPNAMLNEDMJ))
			{
				if (BPNAMLNEDMJ is BFBILPANIGJ bFBILPANIGJ)
				{
					BPNAMLNEDMJ = bFBILPANIGJ.KKGEHCPMFDC;
				}
				if (BPNAMLNEDMJ == null)
				{
					return !IELPCHNHIAE.MECLEDEDMPC(PAPJDGEPNMB);
				}
				return PAPJDGEPNMB.IsAssignableFrom(BPNAMLNEDMJ.GetType());
			}
			int num2 = HPOICJENMAH.OGFOMHJICLF(KAMIBMCMPJA, JFDBEBMJNEE);
			if (num2 != -1 && IGKGIJNJMNI.TryGetValue(num2, out var value))
			{
				return PAPJDGEPNMB.IsAssignableFrom(value);
			}
		}
		return GBFCBGIABOF.JNDHJDKPDEO(PAPJDGEPNMB)(KAMIBMCMPJA, JFDBEBMJNEE);
	}

	private void CIEKBMLPBDP(Type PAPJDGEPNMB)
	{
	}

	private bool EJBAOHKCCPA<T>(Type PAPJDGEPNMB, out T GLOMABFJPLO) where T : class
	{
		if (NAJMBALMEMF == null)
		{
			NAJMBALMEMF = new Dictionary<Type, Delegate>
			{
				{
					typeof(int),
					new Func<IntPtr, int, int>(HPOICJENMAH.JKOLGKLPIDM)
				},
				{
					typeof(double),
					new Func<IntPtr, int, double>(HPOICJENMAH.GNNKNPANCNO)
				},
				{
					typeof(string),
					new Func<IntPtr, int, string>(HPOICJENMAH.BAHPHLNEHEJ)
				},
				{
					typeof(byte[]),
					new Func<IntPtr, int, byte[]>(HPOICJENMAH.GANBDDBLCCP)
				},
				{
					typeof(bool),
					new Func<IntPtr, int, bool>(HPOICJENMAH.OJCLDAMBFNB)
				},
				{
					typeof(long),
					new Func<IntPtr, int, long>(HPOICJENMAH.CCBJHMKPEPG)
				},
				{
					typeof(ulong),
					new Func<IntPtr, int, ulong>(HPOICJENMAH.PPIKBPIBFJN)
				},
				{
					typeof(IntPtr),
					new Func<IntPtr, int, IntPtr>(HPOICJENMAH.IHNONBHJFHN)
				},
				{
					typeof(decimal),
					(Func<IntPtr, int, decimal>)((IntPtr KAMIBMCMPJA, int OGDJMLEPNMA) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						((int[])/*Error near IL_0007: Stack underflow*/)[/*Error near IL_0007: Stack underflow*/] = (int)/*Error near IL_0007: Stack underflow*/;
						/*Error near IL_0007: Invalid calli metadata token*/;
					})
				},
				{
					typeof(byte),
					(Func<IntPtr, int, byte>)((IntPtr L, int idx) => (byte)HPOICJENMAH.JKOLGKLPIDM(L, idx))
				},
				{
					typeof(sbyte),
					(Func<IntPtr, int, sbyte>)((IntPtr L, int idx) => (sbyte)HPOICJENMAH.JKOLGKLPIDM(L, idx))
				},
				{
					typeof(char),
					(Func<IntPtr, int, char>)((IntPtr L, int idx) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = 6;
						/*Error near IL_0003: Unknown opcode: 0xCE*/;
					})
				},
				{
					typeof(short),
					(Func<IntPtr, int, short>)((IntPtr L, int idx) => (short)HPOICJENMAH.JKOLGKLPIDM(L, idx))
				},
				{
					typeof(ushort),
					(Func<IntPtr, int, ushort>)((IntPtr L, int idx) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = 6;
						/*Error near IL_0003: Unknown opcode: 0xCE*/;
					})
				},
				{
					typeof(uint),
					new Func<IntPtr, int, uint>(HPOICJENMAH.DADJPMHAEIN)
				},
				{
					typeof(float),
					(Func<IntPtr, int, float>)((IntPtr L, int idx) => (float)HPOICJENMAH.GNNKNPANCNO(L, idx))
				}
			};
		}
		if (NAJMBALMEMF.TryGetValue(PAPJDGEPNMB, out var value))
		{
			GLOMABFJPLO = value as T;
			return true;
		}
		GLOMABFJPLO = null;
		return false;
	}

	public void EEMEINBBFMI<T>(IntPtr KAMIBMCMPJA, T NECKPKCEBJM)
	{
		if (MCIJHLJGMNO<Action<IntPtr, T>>(typeof(T), out var GLOMABFJPLO))
		{
			GLOMABFJPLO(KAMIBMCMPJA, NECKPKCEBJM);
		}
		else
		{
			BMMKCGPJIJK(KAMIBMCMPJA, NECKPKCEBJM);
		}
	}

	public bool OAAOPNIDFAH<T>(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		return OAAOPNIDFAH(KAMIBMCMPJA, JFDBEBMJNEE, typeof(T));
	}

	internal Type BFPCOEHIMLC(string NJGLGPFLHEF, bool CDBIAOMLNLJ = false)
	{
		string text = NJGLGPFLHEF;
		if (FDIFKOBPIDK.KPKKLGHOIBM.TryGetValue(text, out var value))
		{
			text = value;
		}
		foreach (Assembly item in KKBFJHIJKJD)
		{
			Type type = item.GetType(text);
			if (type != null)
			{
				return type;
			}
		}
		int num = text.IndexOf('[');
		if (num > 0 && !CDBIAOMLNLJ)
		{
			string text2 = text.Substring(0, num + 1);
			string[] array = text.Substring(num + 1, text.Length - text2.Length - 1).Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				Type type2 = BFPCOEHIMLC(array[i].Trim());
				if (type2 == null)
				{
					return null;
				}
				if (i != 0)
				{
					text2 += ", ";
				}
				text2 = text2 + "[" + type2.AssemblyQualifiedName + "]";
			}
			text2 += "]";
			return BFPCOEHIMLC(text2, CDBIAOMLNLJ: true);
		}
		return null;
	}

	internal void JLJMAIJCJFD(IntPtr KAMIBMCMPJA)
	{
		HEMOFEBKPBA obj = KHMOHFCNBGB.AELMLAMOPKM("\r\n                return function(obj)\r\n                    local isKeyValuePair\r\n                    local function lua_iter(cs_iter, k)\r\n                        if cs_iter:MoveNext() then\r\n                            local current = cs_iter.Current\r\n                            if isKeyValuePair == nil then\r\n                                if type(current) == 'userdata' then\r\n                                    local t = current:GetType()\r\n                                    isKeyValuePair = t.Name == 'KeyValuePair`2' and t.Namespace == 'System.Collections.Generic'\r\n                                 else\r\n                                    isKeyValuePair = false\r\n                                 end\r\n                                 --print(current, isKeyValuePair)\r\n                            end\r\n                            if isKeyValuePair then\r\n                                return current.Key, current.Value\r\n                            else\r\n                                return k + 1, current\r\n                            end\r\n                        end\r\n                    end\r\n                    return lua_iter, obj:GetEnumerator(), -1\r\n                end\r\n            ")[0] as HEMOFEBKPBA;
		obj.OIAODKAJCGJ(KAMIBMCMPJA);
		LEGEGDMPNPC = HPOICJENMAH.HILMAJAPBPN(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		obj.Dispose();
	}

	public void DKFGGMGIDHM(IntPtr KAMIBMCMPJA, object BPHHALPPCME)
	{
		if (BPHHALPPCME == null)
		{
			HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
			return;
		}
		int value = -1;
		Type type = BPHHALPPCME.GetType();
		bool isEnum = type.IsEnum;
		bool isValueType = type.IsValueType;
		bool flag = !isValueType | isEnum;
		if (!flag || !(isEnum ? CIADOPGFKPB.TryGetValue(BPHHALPPCME, out value) : CLHOCGNPIEJ.TryGetValue(BPHHALPPCME, out value)) || HPOICJENMAH.NOGHCJEOIJA(KAMIBMCMPJA, value, JDEMOHKMHOI) != 1)
		{
			int nHMONHMDPEK = PAJODOABJAH(KAMIBMCMPJA, type, out var BNHLNNBFCML);
			if (!(BNHLNNBFCML & flag) || !(isEnum ? CIADOPGFKPB.TryGetValue(BPHHALPPCME, out value) : CLHOCGNPIEJ.TryGetValue(BPHHALPPCME, out value)) || HPOICJENMAH.NOGHCJEOIJA(KAMIBMCMPJA, value, JDEMOHKMHOI) != 1)
			{
				value = EJDAEAJLJEH(BPHHALPPCME, isValueType, isEnum);
				HPOICJENMAH.AEKBGBEMMFA(KAMIBMCMPJA, value, nHMONHMDPEK, flag, JDEMOHKMHOI);
			}
		}
	}

	public object FFIDBACBGBP(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE, Type PAPJDGEPNMB)
	{
		int num = HPOICJENMAH.IBKLNCHCFAL(KAMIBMCMPJA, JFDBEBMJNEE);
		if (num != -1)
		{
			object obj = IIMDABNHAKL.GMBACJEEACH(num);
			if (obj is BFBILPANIGJ bFBILPANIGJ)
			{
				return bFBILPANIGJ.KKGEHCPMFDC;
			}
			return obj;
		}
		if (HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, JFDBEBMJNEE) == FMPPFHIOMEA.LUA_TUSERDATA)
		{
			int num2 = HPOICJENMAH.OGFOMHJICLF(KAMIBMCMPJA, JFDBEBMJNEE);
			if (num2 != -1 && num2 == FGBGKOABGFE)
			{
				GMBACJEEACH(KAMIBMCMPJA, JFDBEBMJNEE, out var AANCOLACKNB);
				return AANCOLACKNB;
			}
			if (num2 != -1 && IGKGIJNJMNI.TryGetValue(num2, out var value) && PAPJDGEPNMB.IsAssignableFrom(value) && KAEFHKOIKHA.TryGetValue(PAPJDGEPNMB, out var value2))
			{
				return value2(KAMIBMCMPJA, JFDBEBMJNEE);
			}
		}
		return PAKEDOFBBDN.KDEODJLNJAL(PAPJDGEPNMB)(KAMIBMCMPJA, JFDBEBMJNEE, null);
	}

	internal void FCLLGMHIHIO(IntPtr KAMIBMCMPJA, lua_CSFunction GLOMABFJPLO)
	{
		if (GLOMABFJPLO == null)
		{
			HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
			return;
		}
		HPOICJENMAH.EECGPNBGNEM(KAMIBMCMPJA, DMFBAPPMNDG.Count);
		DMFBAPPMNDG.Add(GLOMABFJPLO);
		HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, FNGOIFLOGFO.CECNDELPCNH, 1);
	}

	internal void GBPHGDLCCNB(IntPtr KAMIBMCMPJA)
	{
		HPOICJENMAH.AICFGEODFIP(KAMIBMCMPJA);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "__gc");
		HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, FNGOIFLOGFO.OADGLEOGING);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		HPOICJENMAH.JENOLLFBEJP(KAMIBMCMPJA, HPOICJENMAH.INEAPHMNMNM());
		HPOICJENMAH.PDKHMDEMGCI(KAMIBMCMPJA, 1.0);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, -1);
		int num = HPOICJENMAH.HILMAJAPBPN(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		HPOICJENMAH.PDKHMDEMGCI(KAMIBMCMPJA, num);
		HPOICJENMAH.CCIJDFPPPOC(KAMIBMCMPJA, -2, 1L);
		HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
		OMMFPCEAPIC.Add(typeof(lua_CSFunction), num);
	}

	private void OEGHCMCLPOP(IntPtr KAMIBMCMPJA, object BPHHALPPCME)
	{
		if (BPHHALPPCME is sbyte || BPHHALPPCME is byte || BPHHALPPCME is short || BPHHALPPCME is ushort || BPHHALPPCME is int)
		{
			int iMBDBDFDNLH = Convert.ToInt32(BPHHALPPCME);
			HPOICJENMAH.EECGPNBGNEM(KAMIBMCMPJA, iMBDBDFDNLH);
			return;
		}
		if (BPHHALPPCME is uint)
		{
			HPOICJENMAH.PIKHOFLGJBI(KAMIBMCMPJA, (uint)BPHHALPPCME);
			return;
		}
		if (BPHHALPPCME is float || BPHHALPPCME is double)
		{
			double kOGPPAADLEM = Convert.ToDouble(BPHHALPPCME);
			HPOICJENMAH.PDKHMDEMGCI(KAMIBMCMPJA, kOGPPAADLEM);
			return;
		}
		if (BPHHALPPCME is IntPtr)
		{
			HPOICJENMAH.JENOLLFBEJP(KAMIBMCMPJA, (IntPtr)BPHHALPPCME);
			return;
		}
		if (BPHHALPPCME is char)
		{
			HPOICJENMAH.EECGPNBGNEM(KAMIBMCMPJA, (char)BPHHALPPCME);
			return;
		}
		if (BPHHALPPCME is long)
		{
			HPOICJENMAH.LELCMJHGFGP(KAMIBMCMPJA, Convert.ToInt64(BPHHALPPCME));
			return;
		}
		if (BPHHALPPCME is ulong)
		{
			HPOICJENMAH.JCAEAEBPNHF(KAMIBMCMPJA, Convert.ToUInt64(BPHHALPPCME));
			return;
		}
		if (BPHHALPPCME is bool kOGPPAADLEM2)
		{
			HPOICJENMAH.NAJIEKBPGHP(KAMIBMCMPJA, kOGPPAADLEM2);
			return;
		}
		throw new Exception("No support type " + BPHHALPPCME.GetType());
	}

	private int EJDAEAJLJEH(object BPNAMLNEDMJ, bool NCBGNEEPIMJ, bool DLIPCCHMMCB)
	{
		int num = IIMDABNHAKL.LDLOOKIHCMO(BPNAMLNEDMJ);
		if (DLIPCCHMMCB)
		{
			CIADOPGFKPB.set_Item(BPNAMLNEDMJ, num);
		}
		else if (!NCBGNEEPIMJ)
		{
			CLHOCGNPIEJ.set_Item(BPNAMLNEDMJ, num);
		}
		return num;
	}

	public void PLJMEOIEJLM(Type PAPJDGEPNMB, string MBIJMFNDGJF)
	{
		Type type = BFPCOEHIMLC(MBIJMFNDGJF);
		if (type == null)
		{
			throw new ArgumentException("Can not find " + MBIJMFNDGJF);
		}
		PCLMBIDFEAL.set_Item(type, PAPJDGEPNMB);
	}

	[CompilerGenerated]
	private decimal JFAJDGGELMH<T>(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA) where T : class
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_0007: Stack underflow*/)[/*Error near IL_0007: Stack underflow*/] = (int)/*Error near IL_0007: Stack underflow*/;
		/*Error near IL_0007: Invalid calli metadata token*/;
	}

	public void BJJGJGHOHPA(IntPtr KAMIBMCMPJA, decimal AANCOLACKNB)
	{
		if (FGBGKOABGFE == -1)
		{
			FGBGKOABGFE = PAJODOABJAH(KAMIBMCMPJA, typeof(decimal), out var _);
		}
		if (!OGMOMFODFEC.ANEHJKIPBIB(HPOICJENMAH.AIFIDKAJADI(KAMIBMCMPJA, 16u, FGBGKOABGFE), 0, AANCOLACKNB))
		{
			throw new Exception("pack fail for decimal ,value=" + AANCOLACKNB);
		}
	}

	public int KEBACILIAGK(IntPtr KAMIBMCMPJA, Type PAPJDGEPNMB)
	{
		bool BNHLNNBFCML;
		return PAJODOABJAH(KAMIBMCMPJA, PAPJDGEPNMB, out BNHLNNBFCML);
	}

	public void HAGPHECIEAC(IntPtr KAMIBMCMPJA)
	{
		MHOBKLFLMNE.DLFDEINKKCK(null, KAMIBMCMPJA, this, 0, 0, 1, 0, LJNJFLBDLEG);
		MHOBKLFLMNE.PGPLKNAFHDM(KAMIBMCMPJA, -2, "Length", DPCHNIGGHFE.FJILKMNHDJI);
		MHOBKLFLMNE.DIDHAEDABDO(null, KAMIBMCMPJA, this, null, null, typeof(Array), DPCHNIGGHFE.NEFODLOBKCN, DPCHNIGGHFE.DMIBHNKIDIC);
	}

	public bool LJGJHEPEIML()
	{
		foreach (KeyValuePair<int, WeakReference> item in AOELNDJEJMP)
		{
			if (item.Value.IsAlive)
			{
				return false;
			}
		}
		return true;
	}

	private object DFILJOJJPKJ(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE, int FGNFDFIAKJB)
	{
		if (FGNFDFIAKJB == -1)
		{
			if (HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, JFDBEBMJNEE) != FMPPFHIOMEA.LUA_TUSERDATA)
			{
				return null;
			}
			Type type = PKKHKAKMALM(KAMIBMCMPJA, JFDBEBMJNEE);
			if (type == typeof(decimal))
			{
				GMBACJEEACH(KAMIBMCMPJA, JFDBEBMJNEE, out var AANCOLACKNB);
				return AANCOLACKNB;
			}
			if (type != null && KAEFHKOIKHA.TryGetValue(type, out var value))
			{
				return value(KAMIBMCMPJA, JFDBEBMJNEE);
			}
			return null;
		}
		if (IIMDABNHAKL.PJLPKNLMIEL(FGNFDFIAKJB, out var BPNAMLNEDMJ))
		{
			return BPNAMLNEDMJ;
		}
		return null;
	}

	public void GMBACJEEACH(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE, out decimal AANCOLACKNB)
	{
		FMPPFHIOMEA fMPPFHIOMEA = HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, JFDBEBMJNEE);
		switch (fMPPFHIOMEA)
		{
		case FMPPFHIOMEA.LUA_TUSERDATA:
			if (HPOICJENMAH.OGFOMHJICLF(KAMIBMCMPJA, JFDBEBMJNEE) != FGBGKOABGFE)
			{
				throw new Exception("invalid userdata for decimal!");
			}
			if (!OGMOMFODFEC.IGALLHPGDLJ(HPOICJENMAH.IHNONBHJFHN(KAMIBMCMPJA, JFDBEBMJNEE), 0, out AANCOLACKNB))
			{
				throw new Exception("unpack decimal fail!");
			}
			break;
		case FMPPFHIOMEA.LUA_TNUMBER:
			if (HPOICJENMAH.CGMNELMMJAG(KAMIBMCMPJA, JFDBEBMJNEE))
			{
				AANCOLACKNB = HPOICJENMAH.CCBJHMKPEPG(KAMIBMCMPJA, JFDBEBMJNEE);
			}
			else
			{
				AANCOLACKNB = (decimal)HPOICJENMAH.GNNKNPANCNO(KAMIBMCMPJA, JFDBEBMJNEE);
			}
			break;
		default:
			throw new Exception("invalid lua value for decimal, LuaType=" + fMPPFHIOMEA);
		}
	}

	public void BMMKCGPJIJK(IntPtr KAMIBMCMPJA, object BPHHALPPCME)
	{
		if (BPHHALPPCME == null)
		{
			HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
			return;
		}
		Type type = BPHHALPPCME.GetType();
		if (type.FGABPLBMMFK())
		{
			OEGHCMCLPOP(KAMIBMCMPJA, BPHHALPPCME);
		}
		else if (BPHHALPPCME is string)
		{
			HPOICJENMAH.KABBFANMKNP(KAMIBMCMPJA, BPHHALPPCME as string);
		}
		else if (type == typeof(byte[]))
		{
			HPOICJENMAH.KABBFANMKNP(KAMIBMCMPJA, BPHHALPPCME as byte[]);
		}
		else if (BPHHALPPCME is decimal)
		{
			BJJGJGHOHPA(KAMIBMCMPJA, (decimal)BPHHALPPCME);
		}
		else if (BPHHALPPCME is HJMFBDDOMOE)
		{
			((HJMFBDDOMOE)BPHHALPPCME).OIAODKAJCGJ(KAMIBMCMPJA);
		}
		else if (BPHHALPPCME is lua_CSFunction)
		{
			DKFGGMGIDHM(KAMIBMCMPJA, BPHHALPPCME as lua_CSFunction);
		}
		else if (BPHHALPPCME is ValueType)
		{
			if (BHNOGEKBCJN.TryGetValue(BPHHALPPCME.GetType(), out var value))
			{
				value(KAMIBMCMPJA, BPHHALPPCME);
			}
			else
			{
				DKFGGMGIDHM(KAMIBMCMPJA, BPHHALPPCME);
			}
		}
		else
		{
			DKFGGMGIDHM(KAMIBMCMPJA, BPHHALPPCME);
		}
	}

	internal object[] KBOAKFDLEHH(IntPtr KAMIBMCMPJA, int JAGKPAKOBMO)
	{
		int num = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		if (JAGKPAKOBMO == num)
		{
			return null;
		}
		ArrayList arrayList = new ArrayList();
		for (int i = JAGKPAKOBMO + 1; i <= num; i++)
		{
			arrayList.Add(FFIDBACBGBP(KAMIBMCMPJA, i));
		}
		HPOICJENMAH.OEIKCAOKJNI(KAMIBMCMPJA, JAGKPAKOBMO);
		return arrayList.ToArray();
	}

	internal object AAHLDFILEFH(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		return DFILJOJJPKJ(KAMIBMCMPJA, JFDBEBMJNEE, HPOICJENMAH.IBKLNCHCFAL(KAMIBMCMPJA, JFDBEBMJNEE));
	}

	public void NLIPPECLBCC<T>(Action<IntPtr, T> OIAODKAJCGJ, MGILNMMIBGI<T> HMNCDLFDAHL, Action<IntPtr, int, T> OHLLHOPBMBI)
	{
		GDGHINFMLHI<T> CS_0024_003C_003E8__locals8 = new GDGHINFMLHI<T>();
		CS_0024_003C_003E8__locals8.get = HMNCDLFDAHL;
		CS_0024_003C_003E8__locals8.push = OIAODKAJCGJ;
		CS_0024_003C_003E8__locals8.update = OHLLHOPBMBI;
		Type typeFromHandle = typeof(T);
		if (MCIJHLJGMNO<Action<IntPtr, T>>(typeFromHandle, out var _) || EJBAOHKCCPA<Func<IntPtr, int, T>>(typeFromHandle, out var _))
		{
			throw new InvalidOperationException(string.Concat("push or get of ", typeFromHandle, " has register!"));
		}
		NAKIIALBAMD.Add(typeFromHandle, CS_0024_003C_003E8__locals8.push);
		NAJMBALMEMF.Add(typeFromHandle, (Func<IntPtr, int, T>)((IntPtr L, int idx) =>
		{
			CS_0024_003C_003E8__locals8.get(L, idx, out var AANCOLACKNB);
			return AANCOLACKNB;
		}));
		PDCEHBPGDEK(typeFromHandle, (IntPtr L, object obj) =>
		{
			CS_0024_003C_003E8__locals8.push(L, (T)obj);
		}, (IntPtr L, int idx) =>
		{
			CS_0024_003C_003E8__locals8.get(L, idx, out var AANCOLACKNB);
			return AANCOLACKNB;
		}, (IntPtr L, int idx, object obj) =>
		{
			CS_0024_003C_003E8__locals8.update(L, idx, (T)obj);
		});
	}

	public void DKFGGMGIDHM(IntPtr KAMIBMCMPJA, HJMFBDDOMOE BPHHALPPCME)
	{
		if (BPHHALPPCME == null)
		{
			HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
		}
		else
		{
			BPHHALPPCME.OIAODKAJCGJ(KAMIBMCMPJA);
		}
	}
}
