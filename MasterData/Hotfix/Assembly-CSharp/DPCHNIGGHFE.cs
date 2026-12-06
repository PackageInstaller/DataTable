using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;
using XLua;
using XLuaBase;

public class DPCHNIGGHFE
{
	internal lua_CSFunction OADGLEOGING;

	internal lua_CSFunction HCMONGIJPNH;

	internal lua_CSFunction PFLLGGMDIDI;

	internal lua_CSFunction CMCFCGCMLLD;

	internal lua_CSFunction MLNGOJHOMKJ;

	internal lua_CSFunction CECNDELPCNH;

	internal lua_CSFunction OFEGBFNNHKP;

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int APMNAAKLGCF(IntPtr KAMIBMCMPJA)
	{
		try
		{
			return ((lua_CSFunction)OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA).LAJPFDEADNI(KAMIBMCMPJA, HPOICJENMAH.FCOJFNLKKPC(1)))(KAMIBMCMPJA);
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in StaticCSFunction:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int AAHLMJMJLOG(IntPtr KAMIBMCMPJA)
	{
		try
		{
			OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA).GMBACJEEACH(KAMIBMCMPJA, 2, out Type NECKPKCEBJM);
			if (NECKPKCEBJM == null)
			{
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "#2 param[" + HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, 2) + "]is not valid type indicator");
			}
			HPOICJENMAH.BCNMPIIDEFH(KAMIBMCMPJA, NECKPKCEBJM.FullName);
			if (HPOICJENMAH.KJPICIIOLOE(KAMIBMCMPJA, -1))
			{
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "no gen code for " + HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, 2));
			}
			HPOICJENMAH.GLPHBFIGBHJ(KAMIBMCMPJA, 1);
			return 0;
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in xlua.cast:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	internal static int DPGBDPEEBGL(IntPtr KAMIBMCMPJA)
	{
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "xlua_csharp_namespace");
		HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int DJCOELINCBN(IntPtr KAMIBMCMPJA)
	{
		try
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
			Type type = bOBHLFMFMNG.LAJPFDEADNI(KAMIBMCMPJA, (HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, 1) == FMPPFHIOMEA.LUA_TUSERDATA) ? 1 : 2).GetType();
			Delegate obj = bOBHLFMFMNG.FFIDBACBGBP(KAMIBMCMPJA, 1, type) as Delegate;
			Delegate obj2 = bOBHLFMFMNG.FFIDBACBGBP(KAMIBMCMPJA, 2, type) as Delegate;
			if ((object)obj == null || (object)obj2 == null)
			{
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "one parameter must be a delegate, other one must be delegate or function");
			}
			bOBHLFMFMNG.BMMKCGPJIJK(KAMIBMCMPJA, Delegate.Combine(obj, obj2));
			return 1;
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in DelegateCombine:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int AMKJCLAACML(IntPtr KAMIBMCMPJA)
	{
		try
		{
			OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA).KOGFJMOJEEH(KAMIBMCMPJA, 1);
			return 0;
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in ReleaseCsObject: " + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int LIBMOBPCIGJ(IntPtr KAMIBMCMPJA)
	{
		try
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
			object obj = bOBHLFMFMNG.LAJPFDEADNI(KAMIBMCMPJA, 1);
			bOBHLFMFMNG.BMMKCGPJIJK(KAMIBMCMPJA, (obj != null) ? (obj.ToString() + ": " + obj.GetHashCode()) : "<invalid c# object>");
			return 1;
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in ToString:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int JIOCNDFJJKN(IntPtr KAMIBMCMPJA)
	{
		try
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
			bOBHLFMFMNG.GMBACJEEACH(KAMIBMCMPJA, 1, out MethodBase NECKPKCEBJM);
			if (NECKPKCEBJM == null)
			{
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "ToFunction: #1 argument must be a MethodBase");
			}
			bOBHLFMFMNG.FCLLGMHIHIO(KAMIBMCMPJA, bOBHLFMFMNG.OOFLNAINEPA.BNIIIKELIEM(NECKPKCEBJM.DeclaringType, NECKPKCEBJM.Name, new MethodBase[1] { NECKPKCEBJM }).NBEIDALGGAH);
			return 1;
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in ToFunction: " + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int IGLEEFELPOJ(IntPtr KAMIBMCMPJA)
	{
		try
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
			Type type = AKBHANODDHK(KAMIBMCMPJA, bOBHLFMFMNG, 1);
			if (type == null)
			{
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "xlua.private_accessible, can not find c# type");
			}
			while (type != null)
			{
				bOBHLFMFMNG.JPHACMHIPDK(KAMIBMCMPJA, type);
				type = type.DMHPJOGJPNP();
			}
			return 0;
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in xlua.private_accessible: " + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int IMFABDEAJBG(IntPtr KAMIBMCMPJA)
	{
		try
		{
			int num = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
			if (num < 2)
			{
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "import generic type need at lease 2 arguments");
			}
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
			string text = HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, 1);
			if (text.EndsWith("<>"))
			{
				text = text.Substring(0, text.Length - 2);
			}
			Type type = bOBHLFMFMNG.BFPCOEHIMLC(text + "`" + (num - 1));
			if (type == null || !type.GDJDHNJEEAI())
			{
				HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
			}
			else
			{
				Type[] array = new Type[num - 1];
				for (int i = 2; i <= num; i++)
				{
					array[i - 2] = AKBHANODDHK(KAMIBMCMPJA, bOBHLFMFMNG, i);
					if (array[i - 2] == null)
					{
						return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "param need a type");
					}
				}
				Type type2 = type.MakeGenericType(array);
				bOBHLFMFMNG.KEBACILIAGK(KAMIBMCMPJA, type2);
				bOBHLFMFMNG.BMMKCGPJIJK(KAMIBMCMPJA, type2);
			}
			return 1;
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in xlua.import_type:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int MJOPICLDIJB(IntPtr KAMIBMCMPJA)
	{
		try
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
			bOBHLFMFMNG.GMBACJEEACH(KAMIBMCMPJA, HPOICJENMAH.FCOJFNLKKPC(1), out MethodInfo NECKPKCEBJM);
			int num = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
			Type[] array = new Type[num];
			for (int i = 0; i < num; i++)
			{
				Type type = AKBHANODDHK(KAMIBMCMPJA, bOBHLFMFMNG, i + 1);
				if (type == null)
				{
					return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "param #" + (i + 1) + " is not a type");
				}
				array[i] = type;
			}
			MethodInfo methodInfo = NECKPKCEBJM.MakeGenericMethod(array);
			bOBHLFMFMNG.FCLLGMHIHIO(KAMIBMCMPJA, bOBHLFMFMNG.OOFLNAINEPA.BNIIIKELIEM(methodInfo.DeclaringType, methodInfo.Name, new MethodBase[1] { methodInfo }).NBEIDALGGAH);
			return 1;
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in GenericMethodWraper: " + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	internal static int DDGLNKHKPDO(IntPtr KAMIBMCMPJA)
	{
		try
		{
			string text = HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, 1);
			if (OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA).KHMOHFCNBGB.OPLNLHBBJCA.TryGetValue(text, out var value))
			{
				HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, value);
			}
			else
			{
				HPOICJENMAH.KABBFANMKNP(KAMIBMCMPJA, $"\n\tno such builtin lib '{text}'");
			}
			return 1;
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in LoadBuiltinLib:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int FMIBMKNHLEA(IntPtr KAMIBMCMPJA)
	{
		try
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
			if (!(bOBHLFMFMNG.LAJPFDEADNI(KAMIBMCMPJA, 1) is Delegate obj))
			{
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "#1 parameter must be a delegate");
			}
			if (!(bOBHLFMFMNG.FFIDBACBGBP(KAMIBMCMPJA, 2, obj.GetType()) is Delegate value))
			{
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "#2 parameter must be a delegate or a function ");
			}
			bOBHLFMFMNG.BMMKCGPJIJK(KAMIBMCMPJA, Delegate.Remove(obj, value));
			return 1;
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in DelegateRemove:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int JJIBELNOCPK(IntPtr KAMIBMCMPJA)
	{
		try
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
			object obj = bOBHLFMFMNG.LAJPFDEADNI(KAMIBMCMPJA, 1);
			if (obj == null || !(obj is Delegate))
			{
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "trying to invoke a value that is not delegate nor callable");
			}
			return bOBHLFMFMNG.OOFLNAINEPA.NDEDNEKIJPI(obj.GetType())(KAMIBMCMPJA);
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in DelegateCall:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int FJILKMNHDJI(IntPtr KAMIBMCMPJA)
	{
		try
		{
			Array array = (Array)OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA).LAJPFDEADNI(KAMIBMCMPJA, 1);
			HPOICJENMAH.EECGPNBGNEM(KAMIBMCMPJA, array.Length);
			return 1;
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in ArrayLength:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int NEGCFBNOPEP(IntPtr KAMIBMCMPJA)
	{
		try
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
			object obj = bOBHLFMFMNG.LAJPFDEADNI(KAMIBMCMPJA, 1);
			object obj2 = bOBHLFMFMNG.LAJPFDEADNI(KAMIBMCMPJA, 2);
			Type type = obj.GetType();
			if (!IELPCHNHIAE.AAHHAIDKIOP(type) || type != obj2.GetType())
			{
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "invalid argument for Enum BitwiseAnd");
			}
			bOBHLFMFMNG.BMMKCGPJIJK(KAMIBMCMPJA, Enum.ToObject(type, Convert.ToInt64(obj) & Convert.ToInt64(obj2)));
			return 1;
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in Enum BitwiseAnd:" + ex);
		}
	}

	public static bool LCDCDOKMPBA(Type PAPJDGEPNMB, IntPtr KAMIBMCMPJA, object BPNAMLNEDMJ, int DAGEPNKOHOH, int GLHDKJJPPAO)
	{
		bool result = true;
		FMPPFHIOMEA fMPPFHIOMEA = HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, GLHDKJJPPAO);
		if (PAPJDGEPNMB == typeof(int[]) && fMPPFHIOMEA == FMPPFHIOMEA.LUA_TNUMBER)
		{
			(BPNAMLNEDMJ as int[])[DAGEPNKOHOH] = HPOICJENMAH.JKOLGKLPIDM(KAMIBMCMPJA, GLHDKJJPPAO);
		}
		else if (PAPJDGEPNMB == typeof(float[]) && fMPPFHIOMEA == FMPPFHIOMEA.LUA_TNUMBER)
		{
			(BPNAMLNEDMJ as float[])[DAGEPNKOHOH] = (float)HPOICJENMAH.GNNKNPANCNO(KAMIBMCMPJA, GLHDKJJPPAO);
		}
		else if (PAPJDGEPNMB == typeof(double[]) && fMPPFHIOMEA == FMPPFHIOMEA.LUA_TNUMBER)
		{
			(BPNAMLNEDMJ as double[])[DAGEPNKOHOH] = HPOICJENMAH.GNNKNPANCNO(KAMIBMCMPJA, GLHDKJJPPAO);
		}
		else if (PAPJDGEPNMB == typeof(bool[]) && fMPPFHIOMEA == FMPPFHIOMEA.LUA_TBOOLEAN)
		{
			(BPNAMLNEDMJ as bool[])[DAGEPNKOHOH] = HPOICJENMAH.OJCLDAMBFNB(KAMIBMCMPJA, GLHDKJJPPAO);
		}
		else if (PAPJDGEPNMB == typeof(long[]) && HPOICJENMAH.CGMNELMMJAG(KAMIBMCMPJA, GLHDKJJPPAO))
		{
			(BPNAMLNEDMJ as long[])[DAGEPNKOHOH] = HPOICJENMAH.CCBJHMKPEPG(KAMIBMCMPJA, GLHDKJJPPAO);
		}
		else if (PAPJDGEPNMB == typeof(ulong[]) && HPOICJENMAH.ADAODKMLDOH(KAMIBMCMPJA, GLHDKJJPPAO))
		{
			(BPNAMLNEDMJ as ulong[])[DAGEPNKOHOH] = HPOICJENMAH.PPIKBPIBFJN(KAMIBMCMPJA, GLHDKJJPPAO);
		}
		else if (PAPJDGEPNMB == typeof(sbyte[]) && fMPPFHIOMEA == FMPPFHIOMEA.LUA_TNUMBER)
		{
			(BPNAMLNEDMJ as sbyte[])[DAGEPNKOHOH] = (sbyte)HPOICJENMAH.JKOLGKLPIDM(KAMIBMCMPJA, GLHDKJJPPAO);
		}
		else if (PAPJDGEPNMB == typeof(short[]) && fMPPFHIOMEA == FMPPFHIOMEA.LUA_TNUMBER)
		{
			(BPNAMLNEDMJ as short[])[DAGEPNKOHOH] = (short)HPOICJENMAH.JKOLGKLPIDM(KAMIBMCMPJA, GLHDKJJPPAO);
		}
		else if (PAPJDGEPNMB == typeof(ushort[]) && fMPPFHIOMEA == FMPPFHIOMEA.LUA_TNUMBER)
		{
			(BPNAMLNEDMJ as ushort[])[DAGEPNKOHOH] = (ushort)HPOICJENMAH.JKOLGKLPIDM(KAMIBMCMPJA, GLHDKJJPPAO);
		}
		else if (PAPJDGEPNMB == typeof(char[]) && fMPPFHIOMEA == FMPPFHIOMEA.LUA_TNUMBER)
		{
			(BPNAMLNEDMJ as char[])[DAGEPNKOHOH] = (char)HPOICJENMAH.JKOLGKLPIDM(KAMIBMCMPJA, GLHDKJJPPAO);
		}
		else if (PAPJDGEPNMB == typeof(uint[]) && fMPPFHIOMEA == FMPPFHIOMEA.LUA_TNUMBER)
		{
			(BPNAMLNEDMJ as uint[])[DAGEPNKOHOH] = HPOICJENMAH.DADJPMHAEIN(KAMIBMCMPJA, GLHDKJJPPAO);
		}
		else if (PAPJDGEPNMB == typeof(IntPtr[]) && fMPPFHIOMEA == FMPPFHIOMEA.LUA_TLIGHTUSERDATA)
		{
			(BPNAMLNEDMJ as IntPtr[])[DAGEPNKOHOH] = HPOICJENMAH.IHNONBHJFHN(KAMIBMCMPJA, GLHDKJJPPAO);
		}
		else if (PAPJDGEPNMB == typeof(decimal[]))
		{
			decimal[] array = BPNAMLNEDMJ as decimal[];
			if (fMPPFHIOMEA == FMPPFHIOMEA.LUA_TNUMBER)
			{
				array[DAGEPNKOHOH] = (decimal)HPOICJENMAH.GNNKNPANCNO(KAMIBMCMPJA, GLHDKJJPPAO);
			}
			if (fMPPFHIOMEA == FMPPFHIOMEA.LUA_TUSERDATA)
			{
				BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
				if (bOBHLFMFMNG.FNPMCKDJFOE(KAMIBMCMPJA, GLHDKJJPPAO))
				{
					bOBHLFMFMNG.GMBACJEEACH(KAMIBMCMPJA, GLHDKJJPPAO, out array[DAGEPNKOHOH]);
				}
				else
				{
					result = false;
				}
			}
			else
			{
				result = false;
			}
		}
		else if (PAPJDGEPNMB == typeof(string[]) && fMPPFHIOMEA == FMPPFHIOMEA.LUA_TSTRING)
		{
			(BPNAMLNEDMJ as string[])[DAGEPNKOHOH] = HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, GLHDKJJPPAO);
		}
		else
		{
			result = false;
		}
		return result;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int EGJFLJGKOPJ(IntPtr KAMIBMCMPJA)
	{
		try
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
			object obj = bOBHLFMFMNG.LAJPFDEADNI(KAMIBMCMPJA, 1);
			object obj2 = bOBHLFMFMNG.LAJPFDEADNI(KAMIBMCMPJA, 2);
			Type type = obj.GetType();
			if (!IELPCHNHIAE.AAHHAIDKIOP(type) || type != obj2.GetType())
			{
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "invalid argument for Enum BitwiseOr");
			}
			bOBHLFMFMNG.BMMKCGPJIJK(KAMIBMCMPJA, Enum.ToObject(type, Convert.ToInt64(obj) | Convert.ToInt64(obj2)));
			return 1;
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in Enum BitwiseOr:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	internal static int PCIDBHMHJEC(IntPtr KAMIBMCMPJA)
	{
		throw new LuaException($"unprotected error in call to Lua API ({HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, -1)})");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int BBCHJKEBBAF(IntPtr KAMIBMCMPJA)
	{
		try
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
			Type type = AKBHANODDHK(KAMIBMCMPJA, bOBHLFMFMNG, 1);
			if (type == null)
			{
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "xlua.get_generic_method, can not find c# type");
			}
			string text = HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, 2);
			if (string.IsNullOrEmpty(text))
			{
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "xlua.get_generic_method, #2 param need a string");
			}
			List<MethodInfo> list = new List<MethodInfo>();
			MethodInfo[] methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (MethodInfo methodInfo in methods)
			{
				if (methodInfo.Name == text && methodInfo.IsGenericMethodDefinition)
				{
					list.Add(methodInfo);
				}
			}
			int index = 0;
			if (list.Count == 0)
			{
				HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
			}
			else
			{
				if (HPOICJENMAH.HBCBLHFLKHL(KAMIBMCMPJA, 3))
				{
					index = HPOICJENMAH.JKOLGKLPIDM(KAMIBMCMPJA, 3);
				}
				bOBHLFMFMNG.BMMKCGPJIJK(KAMIBMCMPJA, list.get_Item(index));
				HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, MJOPICLDIJB, 1);
			}
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in xlua.get_generic_method: " + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int FLPMHLPBLCD(IntPtr KAMIBMCMPJA)
	{
		try
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
			int jFDBEBMJNEE = HPOICJENMAH.JKOLGKLPIDM(KAMIBMCMPJA, HPOICJENMAH.FCOJFNLKKPC(1));
			return bOBHLFMFMNG.GPFBHMAMKBH(jFDBEBMJNEE)(KAMIBMCMPJA);
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in FixCSFunction:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int PDDEHDDJLCM(IntPtr KAMIBMCMPJA)
	{
		try
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
			Type type = AKBHANODDHK(KAMIBMCMPJA, bOBHLFMFMNG, 1);
			if (type == null)
			{
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "xlua.metatable_operation, can not find c# type");
			}
			bool BNHLNNBFCML = false;
			int num = bOBHLFMFMNG.PAJODOABJAH(KAMIBMCMPJA, type, out BNHLNNBFCML);
			int num2 = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
			switch (num2)
			{
			case 1:
				HPOICJENMAH.ABLCLDHKKFF(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE, num);
				return 1;
			case 2:
				if (HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, 2) != FMPPFHIOMEA.LUA_TTABLE)
				{
					return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "argument #2 must be a table");
				}
				HPOICJENMAH.PDKHMDEMGCI(KAMIBMCMPJA, num);
				HPOICJENMAH.CCIJDFPPPOC(KAMIBMCMPJA, 2, 1L);
				HPOICJENMAH.CCIJDFPPPOC(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE, num);
				return 0;
			default:
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "invalid argument num for xlua.metatable_operation: " + num2);
			}
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in xlua.metatable_operation: " + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int EOJEKPFBIDI(IntPtr KAMIBMCMPJA)
	{
		try
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
			Type type = bOBHLFMFMNG.LAJPFDEADNI(KAMIBMCMPJA, 2) as Type;
			if (type == null)
			{
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "#2 param need a System.Type!");
			}
			bOBHLFMFMNG.KEBACILIAGK(KAMIBMCMPJA, type);
			HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, 2);
			HPOICJENMAH.MPAGJFKMGCI(KAMIBMCMPJA, 1);
			return 1;
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in MetaFuncIndex:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	internal static int BKILAEEHLHF(IntPtr KAMIBMCMPJA)
	{
		try
		{
			string text = HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, 1);
			foreach (APNHOPGJGHN.JPCMFKCJLAO item in OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA).KHMOHFCNBGB.DFNKIIEIEJN)
			{
				string KFOGJENMMGB = text;
				byte[] array = item(ref KFOGJENMMGB);
				if (array != null)
				{
					if (HPOICJENMAH.DCADMICOHEI(KAMIBMCMPJA, array, array.Length, "@" + KFOGJENMMGB) != 0)
					{
						return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, $"error loading module {HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, 1)} from CustomLoader, {HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, -1)}");
					}
					return 1;
				}
			}
			HPOICJENMAH.KABBFANMKNP(KAMIBMCMPJA, $"\n\tno such file '{text}' in CustomLoaders!");
			return 1;
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in LoadFromCustomLoaders:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int POKHKAHPFAF(IntPtr KAMIBMCMPJA)
	{
		try
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
			Type type = AKBHANODDHK(KAMIBMCMPJA, bOBHLFMFMNG, 1);
			object obj = null;
			if (type == null && HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, 1) == FMPPFHIOMEA.LUA_TUSERDATA)
			{
				obj = bOBHLFMFMNG.AAHLDFILEFH(KAMIBMCMPJA, 1);
				if (obj == null)
				{
					return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "xlua.access, #1 parameter must a type/c# object/string");
				}
				type = obj.GetType();
			}
			if (type == null)
			{
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "xlua.access, can not find c# type");
			}
			string text = HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, 2);
			BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
			if (HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA) > 2)
			{
				FieldInfo field = type.GetField(text, bindingAttr);
				if (field != null)
				{
					field.SetValue(obj, bOBHLFMFMNG.FFIDBACBGBP(KAMIBMCMPJA, 3, field.FieldType));
					return 0;
				}
				PropertyInfo property = type.GetProperty(text, bindingAttr);
				if (property != null)
				{
					property.SetValue(obj, bOBHLFMFMNG.FFIDBACBGBP(KAMIBMCMPJA, 3, property.PropertyType), null);
					return 0;
				}
			}
			else
			{
				FieldInfo field2 = type.GetField(text, bindingAttr);
				if (field2 != null)
				{
					bOBHLFMFMNG.BMMKCGPJIJK(KAMIBMCMPJA, field2.GetValue(obj));
					return 1;
				}
				PropertyInfo property2 = type.GetProperty(text, bindingAttr);
				if (property2 != null)
				{
					bOBHLFMFMNG.BMMKCGPJIJK(KAMIBMCMPJA, property2.GetValue(obj, null));
					return 1;
				}
			}
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "xlua.access, no field " + text);
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in xlua.access: " + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	internal static int FNJIODEEJME(IntPtr KAMIBMCMPJA)
	{
		try
		{
			int num = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
			string text = string.Empty;
			if (HPOICJENMAH.MCNJDBMHNMD(KAMIBMCMPJA, "tostring") != 0)
			{
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "can not get tostring in print:");
			}
			for (int i = 1; i <= num; i++)
			{
				HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, -1);
				HPOICJENMAH.PEDBEACJGMG(KAMIBMCMPJA, i);
				if (HPOICJENMAH.EEBHKGOBCGB(KAMIBMCMPJA, 1, 1, 0) != 0)
				{
					return HPOICJENMAH.HAIAGGIFPDC(KAMIBMCMPJA);
				}
				text += HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, -1);
				if (i != num)
				{
					text += "\t";
				}
				HPOICJENMAH.FAAKKCPBKGO(KAMIBMCMPJA, 1);
			}
			Debug.Log("LUA: " + text);
			return 0;
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in print:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int JOJLNJIGDOH(IntPtr KAMIBMCMPJA)
	{
		try
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
			Type type = AKBHANODDHK(KAMIBMCMPJA, bOBHLFMFMNG, 1);
			if (type == null || !typeof(Delegate).IsAssignableFrom(type))
			{
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "delegate constructor: #1 argument must be a Delegate's type");
			}
			bOBHLFMFMNG.BMMKCGPJIJK(KAMIBMCMPJA, bOBHLFMFMNG.FFIDBACBGBP(KAMIBMCMPJA, 2, type));
			return 1;
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in delegate constructor: " + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int CJHCFDGGMJP(IntPtr KAMIBMCMPJA)
	{
		try
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
			string text = HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, 1);
			Assembly assembly = null;
			try
			{
				assembly = Assembly.Load(text);
			}
			catch (BadImageFormatException)
			{
			}
			if (assembly == null)
			{
				assembly = Assembly.Load(AssemblyName.GetAssemblyName(text));
			}
			if (assembly != null && !bOBHLFMFMNG.KKBFJHIJKJD.Contains(assembly))
			{
				bOBHLFMFMNG.KKBFJHIJKJD.Add(assembly);
			}
			return 0;
		}
		catch (Exception ex2)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in xlua.load_assembly:" + ex2);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int HFLJJKLJCPD(IntPtr KAMIBMCMPJA)
	{
		try
		{
			int num = HPOICJENMAH.IBKLNCHCFAL(KAMIBMCMPJA, 1);
			if (num != -1)
			{
				OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA)?.GOBELMMCBPL(num);
			}
			return 0;
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in LuaGC:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	internal static int JKAFHOAICCK(IntPtr KAMIBMCMPJA)
	{
		return HPOICJENMAH.FLKBBFBIDEE(KAMIBMCMPJA);
	}

	public DPCHNIGGHFE()
	{
		OADGLEOGING = HFLJJKLJCPD;
		HCMONGIJPNH = LIBMOBPCIGJ;
		PFLLGGMDIDI = NEGCFBNOPEP;
		CMCFCGCMLLD = EGJFLJGKOPJ;
		MLNGOJHOMKJ = APMNAAKLGCF;
		CECNDELPCNH = FLPMHLPBLCD;
		OFEGBFNNHKP = JOJLNJIGDOH;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int LKDCNIIOLLE(IntPtr KAMIBMCMPJA)
	{
		try
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
			string nJGLGPFLHEF = HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, 1);
			Type type = bOBHLFMFMNG.BFPCOEHIMLC(nJGLGPFLHEF);
			if (type != null)
			{
				if (bOBHLFMFMNG.KEBACILIAGK(KAMIBMCMPJA, type) < 0)
				{
					return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "can not load type " + type);
				}
				HPOICJENMAH.NAJIEKBPGHP(KAMIBMCMPJA, KOGPPAADLEM: true);
			}
			else
			{
				HPOICJENMAH.NNHPLOJOBFK(KAMIBMCMPJA);
			}
			return 1;
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in xlua.import_type:" + ex);
		}
	}

	private static bool FIODBEOMEFK(Type PAPJDGEPNMB, IntPtr KAMIBMCMPJA, object BPNAMLNEDMJ, int JFDBEBMJNEE)
	{
		bool result = true;
		if (PAPJDGEPNMB == typeof(int[]))
		{
			int[] array = BPNAMLNEDMJ as int[];
			HPOICJENMAH.EECGPNBGNEM(KAMIBMCMPJA, array[JFDBEBMJNEE]);
		}
		else if (PAPJDGEPNMB == typeof(float[]))
		{
			float[] array2 = BPNAMLNEDMJ as float[];
			HPOICJENMAH.PDKHMDEMGCI(KAMIBMCMPJA, array2[JFDBEBMJNEE]);
		}
		else if (PAPJDGEPNMB == typeof(double[]))
		{
			double[] array3 = BPNAMLNEDMJ as double[];
			HPOICJENMAH.PDKHMDEMGCI(KAMIBMCMPJA, array3[JFDBEBMJNEE]);
		}
		else if (PAPJDGEPNMB == typeof(bool[]))
		{
			bool[] array4 = BPNAMLNEDMJ as bool[];
			HPOICJENMAH.NAJIEKBPGHP(KAMIBMCMPJA, array4[JFDBEBMJNEE]);
		}
		else if (PAPJDGEPNMB == typeof(long[]))
		{
			long[] array5 = BPNAMLNEDMJ as long[];
			HPOICJENMAH.LELCMJHGFGP(KAMIBMCMPJA, array5[JFDBEBMJNEE]);
		}
		else if (PAPJDGEPNMB == typeof(ulong[]))
		{
			ulong[] array6 = BPNAMLNEDMJ as ulong[];
			HPOICJENMAH.JCAEAEBPNHF(KAMIBMCMPJA, array6[JFDBEBMJNEE]);
		}
		else if (PAPJDGEPNMB == typeof(sbyte[]))
		{
			sbyte[] array7 = BPNAMLNEDMJ as sbyte[];
			HPOICJENMAH.EECGPNBGNEM(KAMIBMCMPJA, array7[JFDBEBMJNEE]);
		}
		else if (PAPJDGEPNMB == typeof(short[]))
		{
			short[] array8 = BPNAMLNEDMJ as short[];
			HPOICJENMAH.EECGPNBGNEM(KAMIBMCMPJA, array8[JFDBEBMJNEE]);
		}
		else if (PAPJDGEPNMB == typeof(ushort[]))
		{
			ushort[] array9 = BPNAMLNEDMJ as ushort[];
			HPOICJENMAH.EECGPNBGNEM(KAMIBMCMPJA, array9[JFDBEBMJNEE]);
		}
		else if (PAPJDGEPNMB == typeof(char[]))
		{
			char[] array10 = BPNAMLNEDMJ as char[];
			HPOICJENMAH.EECGPNBGNEM(KAMIBMCMPJA, array10[JFDBEBMJNEE]);
		}
		else if (PAPJDGEPNMB == typeof(uint[]))
		{
			uint[] array11 = BPNAMLNEDMJ as uint[];
			HPOICJENMAH.PIKHOFLGJBI(KAMIBMCMPJA, array11[JFDBEBMJNEE]);
		}
		else if (PAPJDGEPNMB == typeof(IntPtr[]))
		{
			IntPtr[] array12 = BPNAMLNEDMJ as IntPtr[];
			HPOICJENMAH.JENOLLFBEJP(KAMIBMCMPJA, array12[JFDBEBMJNEE]);
		}
		else if (PAPJDGEPNMB == typeof(decimal[]))
		{
			decimal[] array13 = BPNAMLNEDMJ as decimal[];
			OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA).BJJGJGHOHPA(KAMIBMCMPJA, array13[JFDBEBMJNEE]);
		}
		else if (PAPJDGEPNMB == typeof(string[]))
		{
			string[] array14 = BPNAMLNEDMJ as string[];
			HPOICJENMAH.KABBFANMKNP(KAMIBMCMPJA, array14[JFDBEBMJNEE]);
		}
		else
		{
			result = false;
		}
		return result;
	}

	private static Type AKBHANODDHK(IntPtr KAMIBMCMPJA, BOBHLFMFMNG AMAAGLKOCEL, int OGDJMLEPNMA)
	{
		if (HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, OGDJMLEPNMA) == FMPPFHIOMEA.LUA_TTABLE)
		{
			AMAAGLKOCEL.GMBACJEEACH(KAMIBMCMPJA, OGDJMLEPNMA, out LACJHPEEBJD NECKPKCEBJM);
			return NECKPKCEBJM.GMBACJEEACH<Type>("UnderlyingSystemType");
		}
		if (HPOICJENMAH.KFCLOMNCKBK(KAMIBMCMPJA, OGDJMLEPNMA) == FMPPFHIOMEA.LUA_TSTRING)
		{
			string nJGLGPFLHEF = HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, OGDJMLEPNMA);
			return AMAAGLKOCEL.BFPCOEHIMLC(nJGLGPFLHEF);
		}
		if (AMAAGLKOCEL.FFIDBACBGBP(KAMIBMCMPJA, OGDJMLEPNMA) is Type)
		{
			return AMAAGLKOCEL.FFIDBACBGBP(KAMIBMCMPJA, OGDJMLEPNMA) as Type;
		}
		return null;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	internal static int EDGGDGHGDAJ(IntPtr KAMIBMCMPJA)
	{
		try
		{
			string text = HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, 1).Replace('.', '/') + ".lua";
			TextAsset textAsset = (TextAsset)Resources.Load(text);
			if (textAsset == null)
			{
				HPOICJENMAH.KABBFANMKNP(KAMIBMCMPJA, $"\n\tno such resource '{text}'");
			}
			else if (HPOICJENMAH.DCADMICOHEI(KAMIBMCMPJA, textAsset.bytes, textAsset.bytes.Length, "@" + text) != 0)
			{
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, $"error loading module {HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, 1)} from resource, {HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, -1)}");
			}
			return 1;
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in LoadFromResource:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int NEFODLOBKCN(IntPtr KAMIBMCMPJA)
	{
		try
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
			Array array = (Array)bOBHLFMFMNG.LAJPFDEADNI(KAMIBMCMPJA, 1);
			if (array == null)
			{
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "#1 parameter is not a array!");
			}
			int num = HPOICJENMAH.JKOLGKLPIDM(KAMIBMCMPJA, 2);
			if (num >= array.Length)
			{
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "index out of range! i =" + num + ", array.Length=" + array.Length);
			}
			Type type = array.GetType();
			if (FIODBEOMEFK(type, KAMIBMCMPJA, array, num))
			{
				return 1;
			}
			if (OFHNDDCDCBL.PMBALEGBJBL != null)
			{
				try
				{
					if (OFHNDDCDCBL.PMBALEGBJBL(type, KAMIBMCMPJA, bOBHLFMFMNG, array, num))
					{
						return 1;
					}
				}
				catch (Exception ex)
				{
					return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception:" + ex.Message + ",stack:" + ex.StackTrace);
				}
			}
			object value = array.GetValue(num);
			bOBHLFMFMNG.BMMKCGPJIJK(KAMIBMCMPJA, value);
			return 1;
		}
		catch (Exception ex2)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in ArrayIndexer:" + ex2);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int DMIBHNKIDIC(IntPtr KAMIBMCMPJA)
	{
		try
		{
			BOBHLFMFMNG bOBHLFMFMNG = OJGKPBGMKKC.IMEHFOJFKKB.JICBBPKPFFC(KAMIBMCMPJA);
			Array array = (Array)bOBHLFMFMNG.LAJPFDEADNI(KAMIBMCMPJA, 1);
			if (array == null)
			{
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "#1 parameter is not a array!");
			}
			int num = HPOICJENMAH.JKOLGKLPIDM(KAMIBMCMPJA, 2);
			if (num >= array.Length)
			{
				return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "index out of range! i =" + num + ", array.Length=" + array.Length);
			}
			Type type = array.GetType();
			if (LCDCDOKMPBA(type, KAMIBMCMPJA, array, num, 3))
			{
				return 0;
			}
			if (OFHNDDCDCBL.MMCPKPHAKFE != null)
			{
				try
				{
					if (OFHNDDCDCBL.MMCPKPHAKFE(type, KAMIBMCMPJA, bOBHLFMFMNG, array, num, 3))
					{
						return 0;
					}
				}
				catch (Exception ex)
				{
					return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception:" + ex.Message + ",stack:" + ex.StackTrace);
				}
			}
			object value = bOBHLFMFMNG.FFIDBACBGBP(KAMIBMCMPJA, 3, type.GetElementType());
			array.SetValue(value, num);
			return 0;
		}
		catch (Exception ex2)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in ArrayNewIndexer:" + ex2);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	internal static int NJBEEAENNOK(IntPtr KAMIBMCMPJA)
	{
		try
		{
			string text = HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, 1).Replace('.', '/') + ".lua";
			string path = Application.streamingAssetsPath + "/" + text;
			if (File.Exists(path))
			{
				byte[] array = File.ReadAllBytes(path);
				if (HPOICJENMAH.DCADMICOHEI(KAMIBMCMPJA, array, array.Length, "@" + text) != 0)
				{
					return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, $"error loading module {HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, 1)} from streamingAssetsPath, {HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, -1)}");
				}
			}
			else
			{
				HPOICJENMAH.KABBFANMKNP(KAMIBMCMPJA, $"\n\tno such file '{text}' in streamingAssetsPath!");
			}
			return 1;
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "c# exception in LoadFromStreamingAssetsPath:" + ex);
		}
	}
}
