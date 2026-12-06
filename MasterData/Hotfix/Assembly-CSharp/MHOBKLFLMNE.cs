using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using XLua;
using XLuaBase;

public static class MHOBKLFLMNE
{
	private struct BLFNFIEKNPC
	{
		public string MOLMKCBPIAH;

		public bool OMEOJEINFOL;
	}

	[CompilerGenerated]
	private sealed class KMLPDDGGMFF
	{
		public bool exclude_generic_definition;

		public Func<Type, bool> _003C_003E9__0;

		public KMLPDDGGMFF()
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

		internal bool KKGCNJGLEFC(Type type)
		{
			if (!exclude_generic_definition)
			{
				return true;
			}
			return !type.GDJDHNJEEAI();
		}
	}

	[CompilerGenerated]
	private sealed class CMLGCCDLPNE
	{
		public FieldInfo field;

		public Type type;

		internal int FNDEMAFJKND(IntPtr L)
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(L);
			object obj = bOBHLFMFMNG.LAJPFDEADNI(L, 1);
			if (obj == null || !type.IsInstanceOfType(obj))
			{
				return HPOICJENMAH.DOCFKMDDCJI(L, string.Concat("Expected type ", type, ", but got ", (obj == null) ? "null" : obj.GetType().ToString(), ", while get field ", field));
			}
			bOBHLFMFMNG.BMMKCGPJIJK(L, field.GetValue(obj));
			return 1;
		}

		public CMLGCCDLPNE()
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

		internal int LMKIENFGJOJ(IntPtr L)
		{
			OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(L).BMMKCGPJIJK(L, field.GetValue(null));
			return 1;
		}
	}

	[CompilerGenerated]
	private sealed class OKHLJCIEMMC
	{
		public FieldInfo field;

		public Type type;

		public OKHLJCIEMMC()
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

		internal int FBJHFGGHEAG(IntPtr L)
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(L);
			object obj = bOBHLFMFMNG.LAJPFDEADNI(L, 1);
			if (obj == null || !type.IsInstanceOfType(obj))
			{
				return HPOICJENMAH.DOCFKMDDCJI(L, string.Concat("Expected type ", type, ", but got ", (obj == null) ? "null" : obj.GetType().ToString(), ", while set field ", field));
			}
			object obj2 = bOBHLFMFMNG.FFIDBACBGBP(L, 2, field.FieldType);
			if (IELPCHNHIAE.MECLEDEDMPC(field.FieldType) && Nullable.GetUnderlyingType(field.FieldType) == null && obj2 == null)
			{
				return HPOICJENMAH.DOCFKMDDCJI(L, type.Name + "." + field.Name + " Expected type " + field.FieldType);
			}
			field.SetValue(obj, obj2);
			if (IELPCHNHIAE.MECLEDEDMPC(type))
			{
				bOBHLFMFMNG.Update(L, 1, obj);
			}
			return 0;
		}

		internal int ECKFBDMOMEE(IntPtr L)
		{
			object obj = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(L).FFIDBACBGBP(L, 1, field.FieldType);
			if (IELPCHNHIAE.MECLEDEDMPC(field.FieldType) && Nullable.GetUnderlyingType(field.FieldType) == null && obj == null)
			{
				return HPOICJENMAH.DOCFKMDDCJI(L, type.Name + "." + field.Name + " Expected type " + field.FieldType);
			}
			field.SetValue(null, obj);
			return 0;
		}
	}

	[CompilerGenerated]
	private sealed class PBEOOGOOEMJ
	{
		public Type type;

		public PropertyInfo[] props;

		public Type[] params_type;

		public object[] arg;

		public PBEOOGOOEMJ()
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

		internal int MGDLKMJCHCF(IntPtr L)
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(L);
			object obj = bOBHLFMFMNG.LAJPFDEADNI(L, 1);
			if (obj == null || !type.IsInstanceOfType(obj))
			{
				return HPOICJENMAH.DOCFKMDDCJI(L, string.Concat("Expected type ", type, ", but got ", (obj == null) ? "null" : obj.GetType().ToString(), ", while get prop ", props[0].Name));
			}
			for (int i = 0; i < props.Length; i++)
			{
				if (bOBHLFMFMNG.OAAOPNIDFAH(L, 2, params_type[i]))
				{
					PropertyInfo propertyInfo = props[i];
					try
					{
						object obj2 = bOBHLFMFMNG.FFIDBACBGBP(L, 2, params_type[i]);
						arg[0] = obj2;
						object value = propertyInfo.GetValue(obj, arg);
						HPOICJENMAH.NAJIEKBPGHP(L, KOGPPAADLEM: true);
						bOBHLFMFMNG.BMMKCGPJIJK(L, value);
						return 2;
					}
					catch (Exception ex)
					{
						return HPOICJENMAH.DOCFKMDDCJI(L, string.Concat("try to get ", type, ".", propertyInfo.Name, " throw a exception:", ex, ",stack:", ex.StackTrace));
					}
				}
			}
			HPOICJENMAH.NAJIEKBPGHP(L, KOGPPAADLEM: false);
			return 1;
		}
	}

	[CompilerGenerated]
	private sealed class FHFDGPHIEEI
	{
		public Type type;

		public PropertyInfo[] props;

		public Type[] params_type;

		public object[] arg;

		internal int GHGPIMNCJPD(IntPtr L)
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(L);
			object obj = bOBHLFMFMNG.LAJPFDEADNI(L, 1);
			if (obj == null || !type.IsInstanceOfType(obj))
			{
				return HPOICJENMAH.DOCFKMDDCJI(L, string.Concat("Expected type ", type, ", but got ", (obj == null) ? "null" : obj.GetType().ToString(), ", while set prop ", props[0].Name));
			}
			for (int i = 0; i < props.Length; i++)
			{
				if (!bOBHLFMFMNG.OAAOPNIDFAH(L, 2, params_type[i]))
				{
					continue;
				}
				PropertyInfo propertyInfo = props[i];
				try
				{
					arg[0] = bOBHLFMFMNG.FFIDBACBGBP(L, 2, params_type[i]);
					object obj2 = bOBHLFMFMNG.FFIDBACBGBP(L, 3, propertyInfo.PropertyType);
					if (obj2 == null)
					{
						return HPOICJENMAH.DOCFKMDDCJI(L, type.Name + "." + propertyInfo.Name + " Expected type " + propertyInfo.PropertyType);
					}
					propertyInfo.SetValue(obj, obj2, arg);
					HPOICJENMAH.NAJIEKBPGHP(L, KOGPPAADLEM: true);
					return 1;
				}
				catch (Exception ex)
				{
					return HPOICJENMAH.DOCFKMDDCJI(L, string.Concat("try to set ", type, ".", propertyInfo.Name, " throw a exception:", ex, ",stack:", ex.StackTrace));
				}
			}
			HPOICJENMAH.NAJIEKBPGHP(L, KOGPPAADLEM: false);
			return 1;
		}

		public FHFDGPHIEEI()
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
	private sealed class OMBEADLMPCE
	{
		public Type type;

		internal int NNLNNJGOHKH(IntPtr L)
		{
			try
			{
				return OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(L).NGHBGKGCAPK(L, type, 1);
			}
			catch (Exception ex)
			{
				return HPOICJENMAH.DOCFKMDDCJI(L, string.Concat(new object[4] { "cast to ", type, " exception:", ex }));
			}
		}

		public OMBEADLMPCE()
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
	private sealed class ACCPLABKIBD
	{
		public string fieldName;

		public ACCPLABKIBD()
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

		internal bool JCLGGDNBHKM(EventInfo e)
		{
			return e.Name == fieldName;
		}
	}

	[CompilerGenerated]
	private sealed class DNIDEMBGBEH
	{
		public string memberName;

		public DNIDEMBGBEH()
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

		internal bool DPJGLJMCCAD(MethodInfo m)
		{
			return m.Name == memberName;
		}
	}

	[CompilerGenerated]
	private sealed class DHJMJLLHFOL
	{
		public Type type;

		public DHJMJLLHFOL()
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

		internal int LDOLPDJNPHK(IntPtr LL)
		{
			return HPOICJENMAH.DOCFKMDDCJI(LL, "No constructor for " + type);
		}
	}

	public const int FLINHHDHAHE = -4;

	public const int HNPMNFGOCOD = -3;

	public const int GKICIONJPLC = -2;

	public const int CIPHFDKKKCH = -1;

	public const int DLDIEPGKEKO = -4;

	public const int JDPJEBKDHDN = -3;

	public const int JHIKFBHPJHB = -2;

	public const int NFOKMNPICIG = -1;

	public const string IKLPNDGPLPP = "LuaIndexs";

	public const string OFJKGGHLKLD = "LuaNewIndexs";

	public const string NGAOGPLGCNK = "LuaClassIndexs";

	public const string JCFJIEFIFED = "LuaClassNewIndexs";

	private static Type HGGAPMKMNLL(MethodInfo FGEAAFIPBCE)
	{
		Type parameterType = FGEAAFIPBCE.GetParameters()[0].ParameterType;
		if (!parameterType.IsGenericParameter)
		{
			return parameterType;
		}
		Type[] genericParameterConstraints = parameterType.GetGenericParameterConstraints();
		if (genericParameterConstraints.Length == 0)
		{
			throw new InvalidOperationException();
		}
		Type obj = genericParameterConstraints[0];
		if (!obj.MGOPGJFCLBJ())
		{
			throw new InvalidOperationException();
		}
		return obj;
	}

	public static void BFCKMGPAFJB(IntPtr KAMIBMCMPJA, Type PAPJDGEPNMB)
	{
		int kOGPPAADLEM = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "xlua_csharp_namespace");
		HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		List<string> list = HBCEPCKOKPA(PAPJDGEPNMB);
		for (int i = 0; i < list.Count; i++)
		{
			HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, list.get_Item(i));
			if (HPOICJENMAH.JJNCGOBONGD(KAMIBMCMPJA, -2) != 0)
			{
				HPOICJENMAH.OEIKCAOKJNI(KAMIBMCMPJA, kOGPPAADLEM);
				HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
				break;
			}
			if (!HPOICJENMAH.ONKCLEDLDDM(KAMIBMCMPJA, -1) && i < list.Count - 1)
			{
				HPOICJENMAH.OEIKCAOKJNI(KAMIBMCMPJA, kOGPPAADLEM);
				HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
				break;
			}
			HPOICJENMAH.AJMLLMIMEOO(KAMIBMCMPJA, -2);
		}
	}

	private static lua_CSFunction CIOEAEIBGGL(Type PAPJDGEPNMB, PropertyInfo[] EFEMECHHBMC)
	{
		FHFDGPHIEEI CS_0024_003C_003E8__locals22 = new FHFDGPHIEEI();
		CS_0024_003C_003E8__locals22.type = PAPJDGEPNMB;
		CS_0024_003C_003E8__locals22.props = EFEMECHHBMC;
		CS_0024_003C_003E8__locals22.props = CS_0024_003C_003E8__locals22.props.Where((PropertyInfo prop) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEC*/;
		}).ToArray();
		if (CS_0024_003C_003E8__locals22.props.Length == 0)
		{
			return null;
		}
		CS_0024_003C_003E8__locals22.params_type = new Type[CS_0024_003C_003E8__locals22.props.Length];
		for (int num = 0; num < CS_0024_003C_003E8__locals22.props.Length; num++)
		{
			CS_0024_003C_003E8__locals22.params_type[num] = CS_0024_003C_003E8__locals22.props[num].GetIndexParameters()[0].ParameterType;
		}
		CS_0024_003C_003E8__locals22.arg = new object[1];
		return (IntPtr L) =>
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(L);
			object obj = bOBHLFMFMNG.LAJPFDEADNI(L, 1);
			if (obj == null || !CS_0024_003C_003E8__locals22.type.IsInstanceOfType(obj))
			{
				return HPOICJENMAH.DOCFKMDDCJI(L, string.Concat("Expected type ", CS_0024_003C_003E8__locals22.type, ", but got ", (obj == null) ? "null" : obj.GetType().ToString(), ", while set prop ", CS_0024_003C_003E8__locals22.props[0].Name));
			}
			for (int i = 0; i < CS_0024_003C_003E8__locals22.props.Length; i++)
			{
				if (bOBHLFMFMNG.OAAOPNIDFAH(L, 2, CS_0024_003C_003E8__locals22.params_type[i]))
				{
					PropertyInfo propertyInfo = CS_0024_003C_003E8__locals22.props[i];
					try
					{
						CS_0024_003C_003E8__locals22.arg[0] = bOBHLFMFMNG.FFIDBACBGBP(L, 2, CS_0024_003C_003E8__locals22.params_type[i]);
						object obj2 = bOBHLFMFMNG.FFIDBACBGBP(L, 3, propertyInfo.PropertyType);
						if (obj2 == null)
						{
							return HPOICJENMAH.DOCFKMDDCJI(L, CS_0024_003C_003E8__locals22.type.Name + "." + propertyInfo.Name + " Expected type " + propertyInfo.PropertyType);
						}
						propertyInfo.SetValue(obj, obj2, CS_0024_003C_003E8__locals22.arg);
						HPOICJENMAH.NAJIEKBPGHP(L, KOGPPAADLEM: true);
						return 1;
					}
					catch (Exception ex)
					{
						return HPOICJENMAH.DOCFKMDDCJI(L, string.Concat("try to set ", CS_0024_003C_003E8__locals22.type, ".", propertyInfo.Name, " throw a exception:", ex, ",stack:", ex.StackTrace));
					}
				}
			}
			HPOICJENMAH.NAJIEKBPGHP(L, KOGPPAADLEM: false);
			return 1;
		};
	}

	public static List<Type> FCKBHJMFCHF(bool PCLFNJFNEEO = true)
	{
		KMLPDDGGMFF CS_0024_003C_003E8__locals2 = new KMLPDDGGMFF();
		CS_0024_003C_003E8__locals2.exclude_generic_definition = PCLFNJFNEEO;
		List<Type> list = new List<Type>();
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		for (int i = 0; i < assemblies.Length; i++)
		{
			try
			{
				list.AddRange(from type in assemblies[i].GetTypes()
					where !CS_0024_003C_003E8__locals2.exclude_generic_definition || !type.GDJDHNJEEAI()
					select type);
			}
			catch (Exception)
			{
			}
		}
		return list;
	}

	private static lua_CSFunction GGIDKHODMOP(Type PAPJDGEPNMB)
	{
		OMBEADLMPCE oMBEADLMPCE = new OMBEADLMPCE();
		oMBEADLMPCE.type = PAPJDGEPNMB;
		return (IntPtr L) =>
		{
			try
			{
				return OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(L).NGHBGKGCAPK(L, oMBEADLMPCE.type, 1);
			}
			catch (Exception ex)
			{
				return HPOICJENMAH.DOCFKMDDCJI(L, string.Concat(new object[4] { "cast to ", oMBEADLMPCE.type, " exception:", ex }));
			}
		};
	}

	public static bool ALECBLEEEAN(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, string IBMKHPLOCBO)
	{
		OGDJMLEPNMA = ((OGDJMLEPNMA > 0) ? OGDJMLEPNMA : (HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA) + OGDJMLEPNMA + 1));
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, IBMKHPLOCBO);
		HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, OGDJMLEPNMA);
		return !HPOICJENMAH.KJPICIIOLOE(KAMIBMCMPJA, -1);
	}

	public static void IAEBNGDBGOP(IntPtr KAMIBMCMPJA, Type PAPJDGEPNMB, int CEMEJJDAIBI)
	{
		int num = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		CEMEJJDAIBI = LLANKJMNOPG(num, CEMEJJDAIBI);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "xlua_csharp_namespace");
		HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		List<string> list = HBCEPCKOKPA(PAPJDGEPNMB);
		for (int i = 0; i < list.Count - 1; i++)
		{
			HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, list.get_Item(i));
			if (HPOICJENMAH.JJNCGOBONGD(KAMIBMCMPJA, -2) != 0)
			{
				string text = HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, -1);
				HPOICJENMAH.OEIKCAOKJNI(KAMIBMCMPJA, num);
				throw new Exception(string.Concat(new object[4] { "SetCSTable for [", PAPJDGEPNMB, "] error: ", text }));
			}
			if (HPOICJENMAH.KJPICIIOLOE(KAMIBMCMPJA, -1))
			{
				HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
				HPOICJENMAH.APHGMBGPMNN(KAMIBMCMPJA, 0, 0);
				HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, list.get_Item(i));
				HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, -2);
				HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -4);
			}
			else if (!HPOICJENMAH.ONKCLEDLDDM(KAMIBMCMPJA, -1))
			{
				HPOICJENMAH.OEIKCAOKJNI(KAMIBMCMPJA, num);
				throw new Exception(string.Concat("SetCSTable for [", PAPJDGEPNMB, "] error: ancestors is not a table!"));
			}
			HPOICJENMAH.AJMLLMIMEOO(KAMIBMCMPJA, -2);
		}
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, list.get_Item(list.Count - 1));
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, CEMEJJDAIBI);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "xlua_csharp_namespace");
		HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA).BMMKCGPJIJK(KAMIBMCMPJA, PAPJDGEPNMB);
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, CEMEJJDAIBI);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
	}

	public static void DODJOGBONIJ(Type PAPJDGEPNMB, IntPtr KAMIBMCMPJA, lua_CSFunction LNEJKGLJINL, int KKOALACCKCK, int DHEDHDOOEBH, int JFGLHNGPABJ)
	{
		BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
		HPOICJENMAH.APHGMBGPMNN(KAMIBMCMPJA, 0, KKOALACCKCK);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "UnderlyingSystemType");
		bOBHLFMFMNG.BMMKCGPJIJK(KAMIBMCMPJA, PAPJDGEPNMB);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		int num = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		IAEBNGDBGOP(KAMIBMCMPJA, PAPJDGEPNMB, num);
		HPOICJENMAH.APHGMBGPMNN(KAMIBMCMPJA, 0, 3);
		int kOGPPAADLEM = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		if (LNEJKGLJINL != null)
		{
			HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "__call");
			HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, LNEJKGLJINL);
			HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		}
		if (DHEDHDOOEBH == 0)
		{
			HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
		}
		else
		{
			HPOICJENMAH.APHGMBGPMNN(KAMIBMCMPJA, 0, DHEDHDOOEBH);
		}
		if (JFGLHNGPABJ == 0)
		{
			HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
		}
		else
		{
			HPOICJENMAH.APHGMBGPMNN(KAMIBMCMPJA, 0, JFGLHNGPABJ);
		}
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, kOGPPAADLEM);
		HPOICJENMAH.GLPHBFIGBHJ(KAMIBMCMPJA, num);
	}

	public static void PGPLKNAFHDM(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, string LOFOELMBDBM, lua_CSFunction GLOMABFJPLO)
	{
		OGDJMLEPNMA = LLANKJMNOPG(HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA), OGDJMLEPNMA);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, LOFOELMBDBM);
		HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, GLOMABFJPLO);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, OGDJMLEPNMA);
	}

	public static void PIJNPGJBMLH(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, string LOFOELMBDBM, Type PAPJDGEPNMB, PAEFJOHJLAC JPMCJNAOHGM, bool OOPHMKOMPIL)
	{
		OGDJMLEPNMA = LLANKJMNOPG(HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA), OGDJMLEPNMA);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, LOFOELMBDBM);
		OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA).BMMKCGPJIJK(KAMIBMCMPJA, PAPJDGEPNMB);
		HPOICJENMAH.EECGPNBGNEM(KAMIBMCMPJA, (int)JPMCJNAOHGM);
		HPOICJENMAH.KABBFANMKNP(KAMIBMCMPJA, LOFOELMBDBM);
		HPOICJENMAH.NAJIEKBPGHP(KAMIBMCMPJA, OOPHMKOMPIL);
		HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, OFHNDDCDCBL.HLBCOPKNPMO, 4);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, OGDJMLEPNMA);
	}

	private static List<string> HBCEPCKOKPA(Type PAPJDGEPNMB)
	{
		List<string> list = new List<string>();
		if (FDIFKOBPIDK.MEJCDOPCHJJ.TryGetValue(PAPJDGEPNMB, out var value))
		{
			list.AddRange(value.Split('.'));
		}
		else
		{
			if (PAPJDGEPNMB.Namespace != null)
			{
				list.AddRange(PAPJDGEPNMB.Namespace.Split('.'));
			}
			string text = PAPJDGEPNMB.ToString().Substring((PAPJDGEPNMB.Namespace != null) ? (PAPJDGEPNMB.Namespace.Length + 1) : 0);
			if (PAPJDGEPNMB.IsNested)
			{
				list.AddRange(text.Split('+'));
			}
			else
			{
				list.Add(text);
			}
		}
		return list;
	}

	public static IntPtr EOJAOFDLFDB(IntPtr KAMIBMCMPJA)
	{
		IntPtr result = default;
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "xlua_main_thread");
		HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		if (HPOICJENMAH.MEMHAAGIKFC(KAMIBMCMPJA, -1))
		{
			result = HPOICJENMAH.JDNOKAGHFCI(KAMIBMCMPJA, -1);
		}
		HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
		return result;
	}

	private static void BBNBBIIECLE(IntPtr KAMIBMCMPJA, Type PAPJDGEPNMB, int DCAHALMJMAM, int FLLADAKBNFF, int OPDNDPJCKEH, int LMLIIGIMMDJ, int POCBGCACOCH, int AKDDNCHPMMD, int FMPGPGGHDOE, out lua_CSFunction LDJMIMNBFKP, out lua_CSFunction FKPBEBFDCIB, BindingFlags KFAPJKBMCHH)
	{
		BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
		BindingFlags bindingFlags = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | KFAPJKBMCHH;
		FieldInfo[] fields = PAPJDGEPNMB.GetFields(bindingFlags);
		EventInfo[] events = PAPJDGEPNMB.GetEvents(bindingFlags | BindingFlags.Public | BindingFlags.NonPublic);
		HPOICJENMAH.FPJDDKDMIBM(KAMIBMCMPJA, 2);
		for (int i = 0; i < fields.Length; i++)
		{
			ACCPLABKIBD CS_0024_003C_003E8__locals7 = new ACCPLABKIBD();
			FieldInfo fieldInfo = fields[i];
			CS_0024_003C_003E8__locals7.fieldName = fieldInfo.Name;
			if (!fieldInfo.IsStatic || (!fieldInfo.Name.StartsWith("__Hotfix") && !fieldInfo.Name.StartsWith("_c__Hotfix")) || !typeof(Delegate).IsAssignableFrom(fieldInfo.FieldType))
			{
				if (events.Any((EventInfo e) => e.Name == CS_0024_003C_003E8__locals7.fieldName))
				{
					CS_0024_003C_003E8__locals7.fieldName = "&" + CS_0024_003C_003E8__locals7.fieldName;
				}
				if (fieldInfo.IsStatic && (fieldInfo.IsInitOnly || fieldInfo.IsLiteral))
				{
					HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, CS_0024_003C_003E8__locals7.fieldName);
					bOBHLFMFMNG.BMMKCGPJIJK(KAMIBMCMPJA, fieldInfo.GetValue(null));
					HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, DCAHALMJMAM);
					continue;
				}
				HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, CS_0024_003C_003E8__locals7.fieldName);
				bOBHLFMFMNG.FCLLGMHIHIO(KAMIBMCMPJA, CPJPJGPPKDJ(PAPJDGEPNMB, fieldInfo));
				HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, fieldInfo.IsStatic ? FLLADAKBNFF : POCBGCACOCH);
				HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, CS_0024_003C_003E8__locals7.fieldName);
				bOBHLFMFMNG.FCLLGMHIHIO(KAMIBMCMPJA, GNNPFMALPOF(PAPJDGEPNMB, fieldInfo));
				HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, fieldInfo.IsStatic ? OPDNDPJCKEH : AKDDNCHPMMD);
			}
		}
		EventInfo[] events2 = PAPJDGEPNMB.GetEvents(bindingFlags);
		foreach (EventInfo eventInfo in events2)
		{
			HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, eventInfo.Name);
			bOBHLFMFMNG.FCLLGMHIHIO(KAMIBMCMPJA, bOBHLFMFMNG.OOFLNAINEPA.LLMCECKANKA(PAPJDGEPNMB, eventInfo.Name));
			bool flag = ((eventInfo.GetAddMethod(nonPublic: true) != null) ? eventInfo.GetAddMethod(nonPublic: true).IsStatic : eventInfo.GetRemoveMethod(nonPublic: true).IsStatic);
			HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, flag ? DCAHALMJMAM : LMLIIGIMMDJ);
		}
		List<PropertyInfo> list = new List<PropertyInfo>();
		PropertyInfo[] properties = PAPJDGEPNMB.GetProperties(bindingFlags);
		Dictionary<MethodInfo, string> dictionary = new Dictionary<MethodInfo, string>();
		foreach (PropertyInfo propertyInfo in properties)
		{
			MethodInfo getMethod = propertyInfo.GetGetMethod(KFAPJKBMCHH == BindingFlags.NonPublic);
			if (getMethod != null && !getMethod.Name.StartsWith("get_"))
			{
				dictionary.Add(getMethod, "get_" + propertyInfo.Name);
			}
			getMethod = propertyInfo.GetSetMethod(KFAPJKBMCHH == BindingFlags.NonPublic);
			if (getMethod != null && !getMethod.Name.StartsWith("set_"))
			{
				dictionary.Add(getMethod, "set_" + propertyInfo.Name);
			}
			if (propertyInfo.GetIndexParameters().Length != 0)
			{
				list.Add(propertyInfo);
			}
		}
		PropertyInfo[] array = list.ToArray();
		LDJMIMNBFKP = ((array.Length != 0) ? NGKOGKPPJFE(PAPJDGEPNMB, array) : null);
		FKPBEBFDCIB = ((array.Length != 0) ? CIOEAEIBGGL(PAPJDGEPNMB, array) : null);
		MethodInfo[] array2 = PAPJDGEPNMB.GetMethods(bindingFlags);
		if (KFAPJKBMCHH == BindingFlags.NonPublic)
		{
			array2 = (from p in PAPJDGEPNMB.GetMethods(bindingFlags | BindingFlags.Public)
				join q in array2 on p.Name equals q.Name
				select p).ToArray();
		}
		Dictionary<BLFNFIEKNPC, List<MemberInfo>> dictionary2 = new Dictionary<BLFNFIEKNPC, List<MemberInfo>>();
		foreach (MethodInfo methodInfo in array2)
		{
			if (!dictionary.TryGetValue(methodInfo, out var value))
			{
				value = methodInfo.Name;
			}
			BLFNFIEKNPC key = new BLFNFIEKNPC
			{
				MOLMKCBPIAH = value,
				OMEOJEINFOL = methodInfo.IsStatic
			};
			if (dictionary2.TryGetValue(key, out var value2))
			{
				value2.Add(methodInfo);
			}
			else
			{
				if ((methodInfo.IsSpecialName && ((key.MOLMKCBPIAH == "get_Item" && methodInfo.GetParameters().Length == 1) || (key.MOLMKCBPIAH == "set_Item" && methodInfo.GetParameters().Length == 2)) && !methodInfo.GetParameters()[0].ParameterType.IsAssignableFrom(typeof(string))) || ((value.StartsWith("add_") || value.StartsWith("remove_")) && methodInfo.IsSpecialName))
				{
					continue;
				}
				if (value.StartsWith("op_") && methodInfo.IsSpecialName)
				{
					if (OFHNDDCDCBL.LPLHBNAEFCO.ContainsKey(value))
					{
						if (value2 == null)
						{
							value2 = new List<MemberInfo>();
							dictionary2.Add(key, value2);
						}
						value2.Add(methodInfo);
					}
				}
				else if (value.StartsWith("get_") && methodInfo.IsSpecialName && methodInfo.GetParameters().Length != 1)
				{
					string text = value.Substring(4);
					HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, text);
					bOBHLFMFMNG.FCLLGMHIHIO(KAMIBMCMPJA, bOBHLFMFMNG.OOFLNAINEPA.BNIIIKELIEM(methodInfo.DeclaringType, text, new MethodBase[1] { methodInfo }).NBEIDALGGAH);
					HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, methodInfo.IsStatic ? FLLADAKBNFF : POCBGCACOCH);
				}
				else if (value.StartsWith("set_") && methodInfo.IsSpecialName && methodInfo.GetParameters().Length != 2)
				{
					string text2 = value.Substring(4);
					HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, text2);
					bOBHLFMFMNG.FCLLGMHIHIO(KAMIBMCMPJA, bOBHLFMFMNG.OOFLNAINEPA.BNIIIKELIEM(methodInfo.DeclaringType, text2, new MethodBase[1] { methodInfo }).NBEIDALGGAH);
					HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, methodInfo.IsStatic ? OPDNDPJCKEH : AKDDNCHPMMD);
				}
				else if (!(value == ".ctor") || !methodInfo.IsConstructor)
				{
					if (value2 == null)
					{
						value2 = new List<MemberInfo>();
						dictionary2.Add(key, value2);
					}
					value2.Add(methodInfo);
				}
			}
		}
		IEnumerable<MethodInfo> enumerable = KFHBEDEGDLO(PAPJDGEPNMB);
		if (enumerable != null)
		{
			foreach (MethodInfo item in enumerable)
			{
				BLFNFIEKNPC key2 = new BLFNFIEKNPC
				{
					MOLMKCBPIAH = item.Name,
					OMEOJEINFOL = false
				};
				if (dictionary2.TryGetValue(key2, out var value3))
				{
					value3.Add(item);
					continue;
				}
				value3 = new List<MemberInfo> { item };
				dictionary2.Add(key2, value3);
			}
		}
		foreach (KeyValuePair<BLFNFIEKNPC, List<MemberInfo>> item2 in dictionary2)
		{
			if (item2.Key.MOLMKCBPIAH.StartsWith("op_"))
			{
				HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, OFHNDDCDCBL.LPLHBNAEFCO.get_Item(item2.Key.MOLMKCBPIAH));
				bOBHLFMFMNG.FCLLGMHIHIO(KAMIBMCMPJA, bOBHLFMFMNG.OOFLNAINEPA.BNIIIKELIEM(PAPJDGEPNMB, item2.Key.MOLMKCBPIAH, item2.Value.ToArray()).NBEIDALGGAH);
				HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, FMPGPGGHDOE);
			}
			else
			{
				HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, item2.Key.MOLMKCBPIAH);
				bOBHLFMFMNG.FCLLGMHIHIO(KAMIBMCMPJA, bOBHLFMFMNG.OOFLNAINEPA.BNIIIKELIEM(PAPJDGEPNMB, item2.Key.MOLMKCBPIAH, item2.Value.ToArray()).NBEIDALGGAH);
				HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, item2.Key.OMEOJEINFOL ? DCAHALMJMAM : LMLIIGIMMDJ);
			}
		}
	}

	public static void DIDHAEDABDO(Type PAPJDGEPNMB, IntPtr KAMIBMCMPJA, BOBHLFMFMNG AMAAGLKOCEL, lua_CSFunction FPCJLEELNEL, lua_CSFunction EGABHINHIJN, Type JELDKKIKEKF, lua_CSFunction FHKPPANIEKF, lua_CSFunction NAGEGBGLDCN)
	{
		int cFNDFBIBMJE = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		int kOGPPAADLEM = LLANKJMNOPG(cFNDFBIBMJE, -4);
		int kOGPPAADLEM2 = LLANKJMNOPG(cFNDFBIBMJE, -3);
		int kOGPPAADLEM3 = LLANKJMNOPG(cFNDFBIBMJE, -2);
		int kOGPPAADLEM4 = LLANKJMNOPG(cFNDFBIBMJE, -1);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "__index");
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, kOGPPAADLEM2);
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, kOGPPAADLEM3);
		if (FPCJLEELNEL == null)
		{
			HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
		}
		else
		{
			HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, FPCJLEELNEL);
		}
		AMAAGLKOCEL.DKFGGMGIDHM(KAMIBMCMPJA, (PAPJDGEPNMB == null) ? JELDKKIKEKF : PAPJDGEPNMB.DMHPJOGJPNP());
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "LuaIndexs");
		HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		if (FHKPPANIEKF == null)
		{
			HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
		}
		else
		{
			HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, FHKPPANIEKF);
		}
		HPOICJENMAH.LLPPNMKPOGA(KAMIBMCMPJA);
		if (PAPJDGEPNMB != null)
		{
			HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "LuaIndexs");
			HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
			AMAAGLKOCEL.DKFGGMGIDHM(KAMIBMCMPJA, PAPJDGEPNMB);
			HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, -3);
			HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
			HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
		}
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, kOGPPAADLEM);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "__newindex");
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, kOGPPAADLEM4);
		if (EGABHINHIJN == null)
		{
			HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
		}
		else
		{
			HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, EGABHINHIJN);
		}
		AMAAGLKOCEL.DKFGGMGIDHM(KAMIBMCMPJA, (PAPJDGEPNMB == null) ? JELDKKIKEKF : PAPJDGEPNMB.DMHPJOGJPNP());
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "LuaNewIndexs");
		HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		if (NAGEGBGLDCN == null)
		{
			HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
		}
		else
		{
			HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, NAGEGBGLDCN);
		}
		HPOICJENMAH.LHGIEAPBEDA(KAMIBMCMPJA);
		if (PAPJDGEPNMB != null)
		{
			HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "LuaNewIndexs");
			HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
			AMAAGLKOCEL.DKFGGMGIDHM(KAMIBMCMPJA, PAPJDGEPNMB);
			HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, -3);
			HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
			HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
		}
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, kOGPPAADLEM);
		HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 4);
	}

	public static bool LCMDOLNLFIF(lua_CSFunction HMGEDODKIKC)
	{
		if (HMGEDODKIKC.Method.IsStatic)
		{
			return Attribute.IsDefined(HMGEDODKIKC.Method, typeof(MonoPInvokeCallbackAttribute));
		}
		return false;
	}

	private static lua_CSFunction NGKOGKPPJFE(Type PAPJDGEPNMB, PropertyInfo[] EFEMECHHBMC)
	{
		PBEOOGOOEMJ CS_0024_003C_003E8__locals21 = new PBEOOGOOEMJ();
		CS_0024_003C_003E8__locals21.type = PAPJDGEPNMB;
		CS_0024_003C_003E8__locals21.props = EFEMECHHBMC;
		CS_0024_003C_003E8__locals21.props = CS_0024_003C_003E8__locals21.props.Where((PropertyInfo prop) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEC*/;
		}).ToArray();
		if (CS_0024_003C_003E8__locals21.props.Length == 0)
		{
			return null;
		}
		CS_0024_003C_003E8__locals21.params_type = new Type[CS_0024_003C_003E8__locals21.props.Length];
		for (int num = 0; num < CS_0024_003C_003E8__locals21.props.Length; num++)
		{
			CS_0024_003C_003E8__locals21.params_type[num] = CS_0024_003C_003E8__locals21.props[num].GetIndexParameters()[0].ParameterType;
		}
		CS_0024_003C_003E8__locals21.arg = new object[1];
		return (IntPtr L) =>
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(L);
			object obj = bOBHLFMFMNG.LAJPFDEADNI(L, 1);
			if (obj == null || !CS_0024_003C_003E8__locals21.type.IsInstanceOfType(obj))
			{
				return HPOICJENMAH.DOCFKMDDCJI(L, string.Concat("Expected type ", CS_0024_003C_003E8__locals21.type, ", but got ", (obj == null) ? "null" : obj.GetType().ToString(), ", while get prop ", CS_0024_003C_003E8__locals21.props[0].Name));
			}
			for (int i = 0; i < CS_0024_003C_003E8__locals21.props.Length; i++)
			{
				if (bOBHLFMFMNG.OAAOPNIDFAH(L, 2, CS_0024_003C_003E8__locals21.params_type[i]))
				{
					PropertyInfo propertyInfo = CS_0024_003C_003E8__locals21.props[i];
					try
					{
						object obj2 = bOBHLFMFMNG.FFIDBACBGBP(L, 2, CS_0024_003C_003E8__locals21.params_type[i]);
						CS_0024_003C_003E8__locals21.arg[0] = obj2;
						object value = propertyInfo.GetValue(obj, CS_0024_003C_003E8__locals21.arg);
						HPOICJENMAH.NAJIEKBPGHP(L, KOGPPAADLEM: true);
						bOBHLFMFMNG.BMMKCGPJIJK(L, value);
						return 2;
					}
					catch (Exception ex)
					{
						return HPOICJENMAH.DOCFKMDDCJI(L, string.Concat("try to get ", CS_0024_003C_003E8__locals21.type, ".", propertyInfo.Name, " throw a exception:", ex, ",stack:", ex.StackTrace));
					}
				}
			}
			HPOICJENMAH.NAJIEKBPGHP(L, KOGPPAADLEM: false);
			return 1;
		};
	}

	internal static IEnumerable<MethodInfo> KFHBEDEGDLO(Type ILPIHKLPDOB)
	{
		if (OFHNDDCDCBL.NHKINGKHGLE == null)
		{
			List<Type> list = new List<Type>();
			IEnumerator<Type> enumerator = FCKBHJMFCHF().GetEnumerator();
			while (enumerator.MoveNext())
			{
				Type current = enumerator.Current;
				if (current.IsDefined(typeof(ExtensionAttribute), inherit: false) && current.IsDefined(typeof(JOOBLLGCCGN), inherit: false))
				{
					list.Add(current);
				}
				if (!current.GBMNLAHHMMH() || !current.HGCIKENLBIB())
				{
					continue;
				}
				FieldInfo[] fields = current.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (FieldInfo fieldInfo in fields)
				{
					if (!fieldInfo.IsDefined(typeof(JOOBLLGCCGN), inherit: false) || !typeof(IEnumerable<Type>).IsAssignableFrom(fieldInfo.FieldType))
					{
						continue;
					}
					list.AddRange((fieldInfo.GetValue(null) as IEnumerable<Type>).Where((Type t) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Unknown opcode: 0xBB*/;
					}));
				}
				PropertyInfo[] properties = current.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (PropertyInfo propertyInfo in properties)
				{
					if (!propertyInfo.IsDefined(typeof(JOOBLLGCCGN), inherit: false) || !typeof(IEnumerable<Type>).IsAssignableFrom(propertyInfo.PropertyType))
					{
						continue;
					}
					list.AddRange((propertyInfo.GetValue(null, null) as IEnumerable<Type>).Where((Type t) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Unknown opcode: 0xBB*/;
					}));
				}
			}
			enumerator.Dispose();
			OFHNDDCDCBL.NHKINGKHGLE = (from type in list
				from method in type.GetMethods(BindingFlags.Static | BindingFlags.Public)
				where method.IsDefined(typeof(ExtensionAttribute), inherit: false) && NPNDCIAPMCK(method)
				group method by HGGAPMKMNLL(method)).ToDictionary((Func<IGrouping<Type, MethodInfo>, Type>)((IGrouping<Type, MethodInfo> g) => g.Key), (Func<IGrouping<Type, MethodInfo>, IEnumerable<MethodInfo>>)((IGrouping<Type, MethodInfo> g) => g));
		}
		IEnumerable<MethodInfo> value = null;
		OFHNDDCDCBL.NHKINGKHGLE.TryGetValue(ILPIHKLPDOB, out value);
		return value;
	}

	public static void BCDPANMFBLB(IntPtr KAMIBMCMPJA, BOBHLFMFMNG AMAAGLKOCEL, int OGDJMLEPNMA, string LOFOELMBDBM, object BPNAMLNEDMJ)
	{
		OGDJMLEPNMA = LLANKJMNOPG(HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA), OGDJMLEPNMA);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, LOFOELMBDBM);
		AMAAGLKOCEL.BMMKCGPJIJK(KAMIBMCMPJA, BPNAMLNEDMJ);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, OGDJMLEPNMA);
	}

	public static void IKHHDHCOHAD(IntPtr KAMIBMCMPJA, Type PAPJDGEPNMB, string BCBNAOKALDI, int JFDBEBMJNEE)
	{
		BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, BCBNAOKALDI);
		HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		bOBHLFMFMNG.DKFGGMGIDHM(KAMIBMCMPJA, PAPJDGEPNMB);
		HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, -2);
		HPOICJENMAH.AJMLLMIMEOO(KAMIBMCMPJA, -2);
		for (int i = 1; i <= JFDBEBMJNEE; i++)
		{
			HPOICJENMAH.NIBAGBJJMBM(KAMIBMCMPJA, -i, i);
			if (HPOICJENMAH.KJPICIIOLOE(KAMIBMCMPJA, -1))
			{
				HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
				HPOICJENMAH.AICFGEODFIP(KAMIBMCMPJA);
				HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, -1);
				HPOICJENMAH.GPCKNEJMJPK(KAMIBMCMPJA, -i - 2, i);
			}
		}
		for (int j = 0; j < JFDBEBMJNEE; j++)
		{
			HPOICJENMAH.AJMLLMIMEOO(KAMIBMCMPJA, -2);
		}
	}

	public static void KBHKNOHHMIG(IntPtr KAMIBMCMPJA, Type PAPJDGEPNMB, bool GGOFBHGOEKI)
	{
		DHJMJLLHFOL CS_0024_003C_003E8__locals20 = new DHJMJLLHFOL();
		CS_0024_003C_003E8__locals20.type = PAPJDGEPNMB;
		HPOICJENMAH.FPJDDKDMIBM(KAMIBMCMPJA, 20);
		HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
		HPOICJENMAH.BCNMPIIDEFH(KAMIBMCMPJA, CS_0024_003C_003E8__locals20.type.FullName);
		if (HPOICJENMAH.KJPICIIOLOE(KAMIBMCMPJA, -1))
		{
			HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
			HPOICJENMAH.LKMFMDNABJN(KAMIBMCMPJA, CS_0024_003C_003E8__locals20.type.FullName);
		}
		HPOICJENMAH.JENOLLFBEJP(KAMIBMCMPJA, HPOICJENMAH.INEAPHMNMNM());
		HPOICJENMAH.PDKHMDEMGCI(KAMIBMCMPJA, 1.0);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		int num = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		HPOICJENMAH.AICFGEODFIP(KAMIBMCMPJA);
		int kOGPPAADLEM = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		HPOICJENMAH.AICFGEODFIP(KAMIBMCMPJA);
		int num2 = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		HPOICJENMAH.AICFGEODFIP(KAMIBMCMPJA);
		int num3 = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		HPOICJENMAH.AICFGEODFIP(KAMIBMCMPJA);
		int num4 = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		HPOICJENMAH.AICFGEODFIP(KAMIBMCMPJA);
		int num5 = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		IAEBNGDBGOP(KAMIBMCMPJA, CS_0024_003C_003E8__locals20.type, num5);
		HPOICJENMAH.AICFGEODFIP(KAMIBMCMPJA);
		int num6 = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		HPOICJENMAH.AICFGEODFIP(KAMIBMCMPJA);
		int num7 = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		BBNBBIIECLE(KAMIBMCMPJA, CS_0024_003C_003E8__locals20.type, num5, num6, num7, num2, num3, num4, num, out var LDJMIMNBFKP, out var FKPBEBFDCIB, GGOFBHGOEKI ? (BindingFlags.Public | BindingFlags.NonPublic) : BindingFlags.Public);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "__gc");
		HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, bOBHLFMFMNG.FNGOIFLOGFO.OADGLEOGING);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, num);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "__tostring");
		HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, bOBHLFMFMNG.FNGOIFLOGFO.HCMONGIJPNH);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, num);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "__index");
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, num2);
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, num3);
		bOBHLFMFMNG.FCLLGMHIHIO(KAMIBMCMPJA, LDJMIMNBFKP);
		bOBHLFMFMNG.BMMKCGPJIJK(KAMIBMCMPJA, CS_0024_003C_003E8__locals20.type.DMHPJOGJPNP());
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "LuaIndexs");
		HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
		HPOICJENMAH.LLPPNMKPOGA(KAMIBMCMPJA);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "LuaIndexs");
		HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		bOBHLFMFMNG.DKFGGMGIDHM(KAMIBMCMPJA, CS_0024_003C_003E8__locals20.type);
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, -3);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, num);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "__newindex");
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, num4);
		bOBHLFMFMNG.FCLLGMHIHIO(KAMIBMCMPJA, FKPBEBFDCIB);
		bOBHLFMFMNG.DKFGGMGIDHM(KAMIBMCMPJA, CS_0024_003C_003E8__locals20.type.DMHPJOGJPNP());
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "LuaNewIndexs");
		HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
		HPOICJENMAH.LHGIEAPBEDA(KAMIBMCMPJA);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "LuaNewIndexs");
		HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		bOBHLFMFMNG.DKFGGMGIDHM(KAMIBMCMPJA, CS_0024_003C_003E8__locals20.type);
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, -3);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, num);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "UnderlyingSystemType");
		bOBHLFMFMNG.BMMKCGPJIJK(KAMIBMCMPJA, CS_0024_003C_003E8__locals20.type);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, num5);
		if (CS_0024_003C_003E8__locals20.type != null && IELPCHNHIAE.AAHHAIDKIOP(CS_0024_003C_003E8__locals20.type))
		{
			HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "__CastFrom");
			bOBHLFMFMNG.FCLLGMHIHIO(KAMIBMCMPJA, GGIDKHODMOP(CS_0024_003C_003E8__locals20.type));
			HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, num5);
		}
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "__index");
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, num6);
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, num5);
		bOBHLFMFMNG.DKFGGMGIDHM(KAMIBMCMPJA, CS_0024_003C_003E8__locals20.type.DMHPJOGJPNP());
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "LuaClassIndexs");
		HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		HPOICJENMAH.FAOIDFECLLO(KAMIBMCMPJA);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "LuaClassIndexs");
		HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		bOBHLFMFMNG.DKFGGMGIDHM(KAMIBMCMPJA, CS_0024_003C_003E8__locals20.type);
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, -3);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, kOGPPAADLEM);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "__newindex");
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, num7);
		bOBHLFMFMNG.DKFGGMGIDHM(KAMIBMCMPJA, CS_0024_003C_003E8__locals20.type.DMHPJOGJPNP());
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "LuaClassNewIndexs");
		HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		HPOICJENMAH.CBAGHCLEIKE(KAMIBMCMPJA);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "LuaClassNewIndexs");
		HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		bOBHLFMFMNG.DKFGGMGIDHM(KAMIBMCMPJA, CS_0024_003C_003E8__locals20.type);
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, -3);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, kOGPPAADLEM);
		lua_CSFunction lua_CSFunction2 = (typeof(Delegate).IsAssignableFrom(CS_0024_003C_003E8__locals20.type) ? bOBHLFMFMNG.FNGOIFLOGFO.OFEGBFNNHKP : bOBHLFMFMNG.OOFLNAINEPA.HJDHBOBFAKN(CS_0024_003C_003E8__locals20.type));
		if (lua_CSFunction2 == null)
		{
			lua_CSFunction2 = (IntPtr LL) => HPOICJENMAH.DOCFKMDDCJI(LL, "No constructor for " + CS_0024_003C_003E8__locals20.type);
		}
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "__call");
		bOBHLFMFMNG.FCLLGMHIHIO(KAMIBMCMPJA, lua_CSFunction2);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, kOGPPAADLEM);
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, kOGPPAADLEM);
		HPOICJENMAH.GLPHBFIGBHJ(KAMIBMCMPJA, num5);
		HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 8);
	}

	private static lua_CSFunction GNNPFMALPOF(Type PAPJDGEPNMB, FieldInfo JGKAHBPHPFO)
	{
		OKHLJCIEMMC CS_0024_003C_003E8__locals21 = new OKHLJCIEMMC();
		CS_0024_003C_003E8__locals21.field = JGKAHBPHPFO;
		CS_0024_003C_003E8__locals21.type = PAPJDGEPNMB;
		if (CS_0024_003C_003E8__locals21.field.IsStatic)
		{
			return (IntPtr L) =>
			{
				object obj = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(L).FFIDBACBGBP(L, 1, CS_0024_003C_003E8__locals21.field.FieldType);
				if (IELPCHNHIAE.MECLEDEDMPC(CS_0024_003C_003E8__locals21.field.FieldType) && Nullable.GetUnderlyingType(CS_0024_003C_003E8__locals21.field.FieldType) == null && obj == null)
				{
					return HPOICJENMAH.DOCFKMDDCJI(L, CS_0024_003C_003E8__locals21.type.Name + "." + CS_0024_003C_003E8__locals21.field.Name + " Expected type " + CS_0024_003C_003E8__locals21.field.FieldType);
				}
				CS_0024_003C_003E8__locals21.field.SetValue(null, obj);
				return 0;
			};
		}
		return (IntPtr L) =>
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(L);
			object obj = bOBHLFMFMNG.LAJPFDEADNI(L, 1);
			if (obj == null || !CS_0024_003C_003E8__locals21.type.IsInstanceOfType(obj))
			{
				return HPOICJENMAH.DOCFKMDDCJI(L, string.Concat("Expected type ", CS_0024_003C_003E8__locals21.type, ", but got ", (obj == null) ? "null" : obj.GetType().ToString(), ", while set field ", CS_0024_003C_003E8__locals21.field));
			}
			object obj2 = bOBHLFMFMNG.FFIDBACBGBP(L, 2, CS_0024_003C_003E8__locals21.field.FieldType);
			if (IELPCHNHIAE.MECLEDEDMPC(CS_0024_003C_003E8__locals21.field.FieldType) && Nullable.GetUnderlyingType(CS_0024_003C_003E8__locals21.field.FieldType) == null && obj2 == null)
			{
				return HPOICJENMAH.DOCFKMDDCJI(L, CS_0024_003C_003E8__locals21.type.Name + "." + CS_0024_003C_003E8__locals21.field.Name + " Expected type " + CS_0024_003C_003E8__locals21.field.FieldType);
			}
			CS_0024_003C_003E8__locals21.field.SetValue(obj, obj2);
			if (IELPCHNHIAE.MECLEDEDMPC(CS_0024_003C_003E8__locals21.type))
			{
				bOBHLFMFMNG.Update(L, 1, obj);
			}
			return 0;
		};
	}

	public static bool JCBCBJGGHCF(MethodInfo PIFFNOOPBFP, MethodInfo JFMDAPBJIKM)
	{
		if (PIFFNOOPBFP == null || JFMDAPBJIKM == null)
		{
			return false;
		}
		if (PIFFNOOPBFP.ReturnType != JFMDAPBJIKM.ReturnType)
		{
			return false;
		}
		ParameterInfo[] parameters = PIFFNOOPBFP.GetParameters();
		ParameterInfo[] parameters2 = JFMDAPBJIKM.GetParameters();
		if (parameters.Length != parameters2.Length)
		{
			return false;
		}
		for (int i = 0; i < parameters.Length; i++)
		{
			if (parameters[i].ParameterType != parameters2[i].ParameterType || parameters[i].IsOut != parameters2[i].IsOut)
			{
				return false;
			}
		}
		int num = parameters.Length - 1;
		if (num >= 0)
		{
			return parameters[num].IsDefined(typeof(ParamArrayAttribute), inherit: false) == parameters2[num].IsDefined(typeof(ParamArrayAttribute), inherit: false);
		}
		return true;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	internal static int ODDLIICDIDL(IntPtr KAMIBMCMPJA)
	{
		try
		{
			DNIDEMBGBEH CS_0024_003C_003E8__locals12 = new DNIDEMBGBEH();
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
			bOBHLFMFMNG.GMBACJEEACH(KAMIBMCMPJA, HPOICJENMAH.FCOJFNLKKPC(1), out Type NECKPKCEBJM);
			PAEFJOHJLAC pAEFJOHJLAC = (PAEFJOHJLAC)HPOICJENMAH.JKOLGKLPIDM(KAMIBMCMPJA, HPOICJENMAH.FCOJFNLKKPC(2));
			CS_0024_003C_003E8__locals12.memberName = HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, HPOICJENMAH.FCOJFNLKKPC(3));
			bool flag = HPOICJENMAH.OJCLDAMBFNB(KAMIBMCMPJA, HPOICJENMAH.FCOJFNLKKPC(4));
			lua_CSFunction lua_CSFunction2 = null;
			switch (pAEFJOHJLAC)
			{
			case PAEFJOHJLAC.Method:
			{
				MemberInfo[] member = NECKPKCEBJM.GetMember(CS_0024_003C_003E8__locals12.memberName);
				if (member == null || member.Length == 0)
				{
					return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "can not find " + CS_0024_003C_003E8__locals12.memberName + " for " + NECKPKCEBJM);
				}
				IEnumerable<MemberInfo> enumerable = member;
				if (!flag)
				{
					IEnumerable<MethodInfo> enumerable2 = KFHBEDEGDLO(NECKPKCEBJM);
					if (enumerable2 != null)
					{
						enumerable = enumerable.Concat(enumerable2.Where((MethodInfo m) => m.Name == CS_0024_003C_003E8__locals12.memberName).Cast<MemberInfo>());
					}
				}
				lua_CSFunction2 = bOBHLFMFMNG.OOFLNAINEPA.BNIIIKELIEM(NECKPKCEBJM, CS_0024_003C_003E8__locals12.memberName, enumerable.ToArray()).NBEIDALGGAH;
				if (flag)
				{
					BFCKMGPAFJB(KAMIBMCMPJA, NECKPKCEBJM);
				}
				else
				{
					IKHHDHCOHAD(KAMIBMCMPJA, NECKPKCEBJM, "LuaIndexs", 1);
				}
				if (HPOICJENMAH.KJPICIIOLOE(KAMIBMCMPJA, -1))
				{
					return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "can not find the meta info for " + NECKPKCEBJM);
				}
				break;
			}
			case PAEFJOHJLAC.FieldGet:
			case PAEFJOHJLAC.FieldSet:
			{
				FieldInfo field = NECKPKCEBJM.GetField(CS_0024_003C_003E8__locals12.memberName);
				if (field == null)
				{
					return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "can not find " + CS_0024_003C_003E8__locals12.memberName + " for " + NECKPKCEBJM);
				}
				if (flag)
				{
					if (pAEFJOHJLAC == PAEFJOHJLAC.FieldGet)
					{
						IKHHDHCOHAD(KAMIBMCMPJA, NECKPKCEBJM, "LuaClassIndexs", 1);
					}
					else
					{
						IKHHDHCOHAD(KAMIBMCMPJA, NECKPKCEBJM, "LuaClassNewIndexs", 1);
					}
				}
				else if (pAEFJOHJLAC == PAEFJOHJLAC.FieldGet)
				{
					IKHHDHCOHAD(KAMIBMCMPJA, NECKPKCEBJM, "LuaIndexs", 2);
				}
				else
				{
					IKHHDHCOHAD(KAMIBMCMPJA, NECKPKCEBJM, "LuaNewIndexs", 1);
				}
				lua_CSFunction2 = ((pAEFJOHJLAC == PAEFJOHJLAC.FieldGet) ? CPJPJGPPKDJ(NECKPKCEBJM, field) : GNNPFMALPOF(NECKPKCEBJM, field));
				break;
			}
			case PAEFJOHJLAC.PropertyGet:
			case PAEFJOHJLAC.PropertySet:
			{
				PropertyInfo property = NECKPKCEBJM.GetProperty(CS_0024_003C_003E8__locals12.memberName);
				if (property == null)
				{
					return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "can not find " + CS_0024_003C_003E8__locals12.memberName + " for " + NECKPKCEBJM);
				}
				if (flag)
				{
					if (pAEFJOHJLAC == PAEFJOHJLAC.PropertyGet)
					{
						IKHHDHCOHAD(KAMIBMCMPJA, NECKPKCEBJM, "LuaClassIndexs", 1);
					}
					else
					{
						IKHHDHCOHAD(KAMIBMCMPJA, NECKPKCEBJM, "LuaClassNewIndexs", 1);
					}
				}
				else if (pAEFJOHJLAC == PAEFJOHJLAC.PropertyGet)
				{
					IKHHDHCOHAD(KAMIBMCMPJA, NECKPKCEBJM, "LuaIndexs", 2);
				}
				else
				{
					IKHHDHCOHAD(KAMIBMCMPJA, NECKPKCEBJM, "LuaNewIndexs", 1);
				}
				if (HPOICJENMAH.KJPICIIOLOE(KAMIBMCMPJA, -1))
				{
					return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "can not find the meta info for " + NECKPKCEBJM);
				}
				lua_CSFunction2 = bOBHLFMFMNG.OOFLNAINEPA.BNIIIKELIEM(property.DeclaringType, property.Name, new MethodBase[1] { (pAEFJOHJLAC == PAEFJOHJLAC.PropertyGet) ? property.GetGetMethod() : property.GetSetMethod() }).NBEIDALGGAH;
				break;
			}
			case PAEFJOHJLAC.Event:
			{
				EventInfo eventInfo = NECKPKCEBJM.GetEvent(CS_0024_003C_003E8__locals12.memberName);
				if (eventInfo == null)
				{
					return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "can not find " + CS_0024_003C_003E8__locals12.memberName + " for " + NECKPKCEBJM);
				}
				if (flag)
				{
					BFCKMGPAFJB(KAMIBMCMPJA, NECKPKCEBJM);
				}
				else
				{
					IKHHDHCOHAD(KAMIBMCMPJA, NECKPKCEBJM, "LuaIndexs", 1);
				}
				if (HPOICJENMAH.KJPICIIOLOE(KAMIBMCMPJA, -1))
				{
					return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "can not find the meta info for " + NECKPKCEBJM);
				}
				lua_CSFunction2 = bOBHLFMFMNG.OOFLNAINEPA.LLMCECKANKA(NECKPKCEBJM, eventInfo.Name);
				break;
			}
			default:
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "unsupport member type" + pAEFJOHJLAC);
			}
			HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, CS_0024_003C_003E8__locals12.memberName);
			bOBHLFMFMNG.FCLLGMHIHIO(KAMIBMCMPJA, lua_CSFunction2);
			HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
			HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
			return lua_CSFunction2(KAMIBMCMPJA);
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in LazyReflectionCall:" + ex);
		}
	}

	public static bool ODELIPEFDEN(Type PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB.IsNested)
		{
			if (!PAPJDGEPNMB.EPFBCHHGMFL())
			{
				return false;
			}
			return ODELIPEFDEN(PAPJDGEPNMB.DeclaringType);
		}
		if (PAPJDGEPNMB.CADDFNLGIKB())
		{
			Type[] genericArguments = PAPJDGEPNMB.GetGenericArguments();
			for (int i = 0; i < genericArguments.Length; i++)
			{
				if (!ODELIPEFDEN(genericArguments[i]))
				{
					return false;
				}
			}
		}
		return PAPJDGEPNMB.ODELIPEFDEN();
	}

	public static void MDCPCNDFKOJ(Type PAPJDGEPNMB, IntPtr KAMIBMCMPJA, BOBHLFMFMNG AMAAGLKOCEL)
	{
		int cFNDFBIBMJE = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		int kOGPPAADLEM = LLANKJMNOPG(cFNDFBIBMJE, -4);
		int kOGPPAADLEM2 = LLANKJMNOPG(cFNDFBIBMJE, -2);
		int kOGPPAADLEM3 = LLANKJMNOPG(cFNDFBIBMJE, -1);
		int kOGPPAADLEM4 = LLANKJMNOPG(cFNDFBIBMJE, -3);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "__index");
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, kOGPPAADLEM2);
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, kOGPPAADLEM);
		AMAAGLKOCEL.DKFGGMGIDHM(KAMIBMCMPJA, PAPJDGEPNMB.DMHPJOGJPNP());
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "LuaClassIndexs");
		HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		HPOICJENMAH.FAOIDFECLLO(KAMIBMCMPJA);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "LuaClassIndexs");
		HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		AMAAGLKOCEL.DKFGGMGIDHM(KAMIBMCMPJA, PAPJDGEPNMB);
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, -3);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, kOGPPAADLEM4);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "__newindex");
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, kOGPPAADLEM3);
		AMAAGLKOCEL.DKFGGMGIDHM(KAMIBMCMPJA, PAPJDGEPNMB.DMHPJOGJPNP());
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "LuaClassNewIndexs");
		HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		HPOICJENMAH.CBAGHCLEIKE(KAMIBMCMPJA);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "LuaClassNewIndexs");
		HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		AMAAGLKOCEL.DKFGGMGIDHM(KAMIBMCMPJA, PAPJDGEPNMB);
		HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, -3);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, kOGPPAADLEM4);
		HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 4);
	}

	private static int LLANKJMNOPG(int CFNDFBIBMJE, int OGDJMLEPNMA)
	{
		if (OGDJMLEPNMA <= 0)
		{
			return CFNDFBIBMJE + OGDJMLEPNMA + 1;
		}
		return OGDJMLEPNMA;
	}

	public static void ODJCGJKKACM(IntPtr KAMIBMCMPJA, Type PAPJDGEPNMB)
	{
		HPOICJENMAH.FPJDDKDMIBM(KAMIBMCMPJA, 20);
		int kOGPPAADLEM = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		HPOICJENMAH.BCNMPIIDEFH(KAMIBMCMPJA, PAPJDGEPNMB.FullName);
		if (HPOICJENMAH.KJPICIIOLOE(KAMIBMCMPJA, -1))
		{
			HPOICJENMAH.OEIKCAOKJNI(KAMIBMCMPJA, kOGPPAADLEM);
			throw new Exception("can not find the metatable for " + PAPJDGEPNMB);
		}
		int fMPGPGGHDOE = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		BFCKMGPAFJB(KAMIBMCMPJA, PAPJDGEPNMB);
		if (HPOICJENMAH.KJPICIIOLOE(KAMIBMCMPJA, -1))
		{
			HPOICJENMAH.OEIKCAOKJNI(KAMIBMCMPJA, kOGPPAADLEM);
			throw new Exception("can not find the class for " + PAPJDGEPNMB);
		}
		int dCAHALMJMAM = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		IKHHDHCOHAD(KAMIBMCMPJA, PAPJDGEPNMB, "LuaIndexs", 2);
		int pOCBGCACOCH = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		IKHHDHCOHAD(KAMIBMCMPJA, PAPJDGEPNMB, "LuaIndexs", 1);
		int lMLIIGIMMDJ = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		IKHHDHCOHAD(KAMIBMCMPJA, PAPJDGEPNMB, "LuaNewIndexs", 1);
		int aKDDNCHPMMD = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		IKHHDHCOHAD(KAMIBMCMPJA, PAPJDGEPNMB, "LuaClassIndexs", 1);
		int fLLADAKBNFF = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		IKHHDHCOHAD(KAMIBMCMPJA, PAPJDGEPNMB, "LuaClassNewIndexs", 1);
		int oPDNDPJCKEH = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		BBNBBIIECLE(KAMIBMCMPJA, PAPJDGEPNMB, dCAHALMJMAM, fLLADAKBNFF, oPDNDPJCKEH, lMLIIGIMMDJ, pOCBGCACOCH, aKDDNCHPMMD, fMPGPGGHDOE, out var _, out var _, BindingFlags.NonPublic);
		HPOICJENMAH.OEIKCAOKJNI(KAMIBMCMPJA, kOGPPAADLEM);
		Type[] nestedTypes = PAPJDGEPNMB.GetNestedTypes(BindingFlags.NonPublic);
		foreach (Type type in nestedTypes)
		{
			if ((type.GBMNLAHHMMH() || !typeof(Delegate).IsAssignableFrom(type)) && !type.GDJDHNJEEAI())
			{
				OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA).CNAEOGFKGJC(KAMIBMCMPJA, type);
				ODJCGJKKACM(KAMIBMCMPJA, type);
			}
		}
	}

	public static void DLFDEINKKCK(Type PAPJDGEPNMB, IntPtr KAMIBMCMPJA, BOBHLFMFMNG AMAAGLKOCEL, int MGFPNJMDDLK, int GCGCAFKPHOD, int LPKEGFCCKIF, int LKLGKHAJCMC, int LKKDKMMMOKM = -1)
	{
		if (PAPJDGEPNMB == null)
		{
			if (LKKDKMMMOKM == -1)
			{
				throw new Exception("Fatal: must provide a type of type_id");
			}
			HPOICJENMAH.ABLCLDHKKFF(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE, LKKDKMMMOKM);
		}
		else
		{
			HPOICJENMAH.BCNMPIIDEFH(KAMIBMCMPJA, PAPJDGEPNMB.FullName);
			if (HPOICJENMAH.KJPICIIOLOE(KAMIBMCMPJA, -1))
			{
				HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
				HPOICJENMAH.LKMFMDNABJN(KAMIBMCMPJA, PAPJDGEPNMB.FullName);
			}
		}
		HPOICJENMAH.JENOLLFBEJP(KAMIBMCMPJA, HPOICJENMAH.INEAPHMNMNM());
		HPOICJENMAH.PDKHMDEMGCI(KAMIBMCMPJA, 1.0);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		if ((PAPJDGEPNMB == null || !AMAAGLKOCEL.HAFIMKLPKPA(PAPJDGEPNMB)) && PAPJDGEPNMB != typeof(decimal))
		{
			HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "__gc");
			HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, AMAAGLKOCEL.FNGOIFLOGFO.OADGLEOGING);
			HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		}
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "__tostring");
		HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, AMAAGLKOCEL.FNGOIFLOGFO.HCMONGIJPNH);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		if (GCGCAFKPHOD == 0)
		{
			HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
		}
		else
		{
			HPOICJENMAH.APHGMBGPMNN(KAMIBMCMPJA, 0, GCGCAFKPHOD);
		}
		if (LPKEGFCCKIF == 0)
		{
			HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
		}
		else
		{
			HPOICJENMAH.APHGMBGPMNN(KAMIBMCMPJA, 0, LPKEGFCCKIF);
		}
		if (LKLGKHAJCMC == 0)
		{
			HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
		}
		else
		{
			HPOICJENMAH.APHGMBGPMNN(KAMIBMCMPJA, 0, LKLGKHAJCMC);
		}
	}

	public static bool NPNDCIAPMCK(MethodInfo FGEAAFIPBCE)
	{
		if (!FGEAAFIPBCE.ContainsGenericParameters)
		{
			return true;
		}
		ParameterInfo[] parameters = FGEAAFIPBCE.GetParameters();
		Type returnType = FGEAAFIPBCE.ReturnType;
		bool flag = false;
		bool flag2 = !returnType.IsGenericParameter;
		for (int i = 0; i < parameters.Length; i++)
		{
			Type parameterType = parameters[i].ParameterType;
			if (!parameterType.IsGenericParameter)
			{
				continue;
			}
			Type[] genericParameterConstraints = parameterType.GetGenericParameterConstraints();
			if (genericParameterConstraints.Length == 0)
			{
				return false;
			}
			Type[] array = genericParameterConstraints;
			foreach (Type type in array)
			{
				if (!type.MGOPGJFCLBJ() || type == typeof(IGBOMAGPHLB))
				{
					return false;
				}
			}
			flag = true;
			if (!flag2 && parameterType == returnType)
			{
				flag2 = true;
			}
		}
		return flag & flag2;
	}

	public static MethodInfo LMAKHAKOLMK(MethodInfo FGEAAFIPBCE)
	{
		try
		{
			Type[] genericArguments = FGEAAFIPBCE.GetGenericArguments();
			Type[] array = new Type[genericArguments.Length];
			for (int i = 0; i < genericArguments.Length; i++)
			{
				Type[] genericParameterConstraints = genericArguments[i].GetGenericParameterConstraints();
				array[i] = genericParameterConstraints[0];
			}
			return FGEAAFIPBCE.MakeGenericMethod(array);
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static lua_CSFunction CPJPJGPPKDJ(Type PAPJDGEPNMB, FieldInfo JGKAHBPHPFO)
	{
		CMLGCCDLPNE CS_0024_003C_003E8__locals8 = new CMLGCCDLPNE();
		CS_0024_003C_003E8__locals8.field = JGKAHBPHPFO;
		CS_0024_003C_003E8__locals8.type = PAPJDGEPNMB;
		if (CS_0024_003C_003E8__locals8.field.IsStatic)
		{
			return (IntPtr L) =>
			{
				OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(L).BMMKCGPJIJK(L, CS_0024_003C_003E8__locals8.field.GetValue(null));
				return 1;
			};
		}
		return (IntPtr L) =>
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(L);
			object obj = bOBHLFMFMNG.LAJPFDEADNI(L, 1);
			if (obj == null || !CS_0024_003C_003E8__locals8.type.IsInstanceOfType(obj))
			{
				return HPOICJENMAH.DOCFKMDDCJI(L, string.Concat("Expected type ", CS_0024_003C_003E8__locals8.type, ", but got ", (obj == null) ? "null" : obj.GetType().ToString(), ", while get field ", CS_0024_003C_003E8__locals8.field));
			}
			bOBHLFMFMNG.BMMKCGPJIJK(L, CS_0024_003C_003E8__locals8.field.GetValue(obj));
			return 1;
		};
	}

	public static void EDACDPEMPGL(IntPtr KAMIBMCMPJA, Type PAPJDGEPNMB)
	{
		BOBHLFMFMNG aMAAGLKOCEL = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
		string[] names = Enum.GetNames(PAPJDGEPNMB);
		foreach (string text in names)
		{
			BCDPANMFBLB(KAMIBMCMPJA, aMAAGLKOCEL, -4, text, Enum.Parse(PAPJDGEPNMB, text));
		}
	}
}
