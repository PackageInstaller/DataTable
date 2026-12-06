using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using Google.Protobuf;

[AKKEFECJKHH]
public class GLDLCAPCLJN : EEOOCJKKFLF
{
	public enum OHEKCOIJCNO : byte
	{
		None,
		Processing,
		Finish
	}

	public struct KFEPDAMMBAA
	{
		public int BMPKMJAHGJB;

		public int OCIPEFDNGOB;
	}

	private BinaryWriter FJMFHKHKFAJ;

	private Dictionary<OGLGGHCHOLG, KFEPDAMMBAA> FJPAHILMIEA = new Dictionary<OGLGGHCHOLG, KFEPDAMMBAA>();

	private Dictionary<object, OGLGGHCHOLG> BPDKGHOIPGK = new Dictionary<object, OGLGGHCHOLG>();

	private Dictionary<OGLGGHCHOLG, object> LIOJFLIACBD = new Dictionary<OGLGGHCHOLG, object>();

	private Dictionary<OGLGGHCHOLG, OHEKCOIJCNO> MDKMLHJLBKK = new Dictionary<OGLGGHCHOLG, OHEKCOIJCNO>();

	private const long KOJPLKBMOMJ = 1L;

	private long AFIEFKMPLDO;

	private DIAOJFJKICD PFMOBBIGEBD;

	private byte[] EFOODHKBNHG;

	private int IGEKOINBNBA;

	private byte[] IMDHHAHCPBO;

	private CodedOutputStream GJPCGFNEPAF;

	private byte[] MHGCEIGFEMF;

	private Dictionary<OGLGGHCHOLG, IMessage> KIOIBKFMMCJ = new Dictionary<OGLGGHCHOLG, IMessage>();

	public Dictionary<OGLGGHCHOLG, KFEPDAMMBAA> FBBPCBFBANC => FJPAHILMIEA;

	private byte[] LFPDFNIKHNM => EFOODHKBNHG;

	private unsafe T DIIELFEDCEA<T>(ReadOnlySpan<byte> FFGNOLPIDLK)
	{
		if (typeof(T).MECLEDEDMPC())
		{
			fixed (byte* source = FFGNOLPIDLK)
			{
				return Unsafe.Read<T>(source);
			}
		}
		fixed (byte* source = FFGNOLPIDLK)
		{
			OGLGGHCHOLG iCHKEFEMKFB = Unsafe.Read<OGLGGHCHOLG>(source);
			return MMFLDNDMPMH<T>(iCHKEFEMKFB);
		}
	}

	public unsafe TL HMAHCAJJIFG<TL, V>(OGLGGHCHOLG ICHKEFEMKFB, bool DNHLBKCLKLM = false) where TL : ICollection<V>
	{
		if (DLFECLPIGGL<TL>(ICHKEFEMKFB, out var GIANBBJADPH))
		{
			return GIANBBJADPH;
		}
		TL val = default;
		if (val == null)
		{
			val = ((!DNHLBKCLKLM) ? PFMOBBIGEBD.GMBACJEEACH<TL>(FKFGFFHPNGD.EHDNNEELLOF(ICHKEFEMKFB.HLIOCEBEBPA)) : PFMOBBIGEBD.GMBACJEEACH<TL>(typeof(TL)));
		}
		LIOJFLIACBD.Add(ICHKEFEMKFB, val);
		FJPAHILMIEA.TryGetValue(ICHKEFEMKFB, out var value);
		ReadOnlySpan<byte> readOnlySpan = new ReadOnlySpan<byte>(LFPDFNIKHNM, IGEKOINBNBA + value.BMPKMJAHGJB, value.OCIPEFDNGOB);
		int num = 0;
		fixed (byte* source = readOnlySpan)
		{
			num = Unsafe.Read<int>(source);
		}
		int num2 = PGCMAAPABCK<V>();
		int num3 = PGCMAAPABCK<int>();
		for (int i = 0; i < num; i++)
		{
			V item = DIIELFEDCEA<V>(readOnlySpan.Slice(num3));
			num3 += num2;
			val.Add(item);
		}
		return val;
	}

	private void AGPLCGLMAEF(Stream MLJAAIOBKGA, int MICLJJNHJEA)
	{
		long position = MLJAAIOBKGA.Position;
		if (MLJAAIOBKGA.Length - position < MICLJJNHJEA)
		{
			MLJAAIOBKGA.SetLength(position + MICLJJNHJEA);
		}
		MLJAAIOBKGA.Position = position;
	}

	public (byte[] buffer, int length) LLINGPAECFD(OGLGGHCHOLG ICHKEFEMKFB)
	{
		if (FJPAHILMIEA.TryGetValue(ICHKEFEMKFB, out var value))
		{
			int oCIPEFDNGOB = value.OCIPEFDNGOB;
			if (IMDHHAHCPBO == null || IMDHHAHCPBO.Length < oCIPEFDNGOB)
			{
				IMDHHAHCPBO = new byte[oCIPEFDNGOB];
			}
			Buffer.BlockCopy(LFPDFNIKHNM, IGEKOINBNBA + value.BMPKMJAHGJB, IMDHHAHCPBO, 0, oCIPEFDNGOB);
			return (buffer: IMDHHAHCPBO, length: oCIPEFDNGOB);
		}
		return (buffer: null, length: 0);
	}

	private T MMFLDNDMPMH<T>(OGLGGHCHOLG ICHKEFEMKFB)
	{
		if (LIOJFLIACBD.TryGetValue(ICHKEFEMKFB, out var value))
		{
			object obj;
			if ((obj = value) is T)
			{
				return (T)obj;
			}
			return default;
		}
		Type type = FKFGFFHPNGD.EHDNNEELLOF(ICHKEFEMKFB.HLIOCEBEBPA);
		if (type == typeof(string))
		{
			(byte[] buffer, int length) tuple = LLINGPAECFD(ICHKEFEMKFB);
			byte[] item = tuple.buffer;
			int item2 = tuple.length;
			string text = Encoding.UTF8.GetString(item, 0, item2);
			LIOJFLIACBD.Add(ICHKEFEMKFB, text);
			return (T)(object)text;
		}
		T val = PFMOBBIGEBD.GMBACJEEACH<T>(type);
		LIOJFLIACBD.Add(ICHKEFEMKFB, val);
		if (val != null)
		{
			if (val is AGJJAJMOEEO aGJJAJMOEEO)
			{
				aGJJAJMOEEO.DCJHOMEMMIE(ICHKEFEMKFB, this);
			}
			else if (val is IMessage message)
			{
				var (array, length) = LLINGPAECFD(ICHKEFEMKFB);
				if (array != null)
				{
					message.MergeFrom(array, 0, length);
				}
			}
		}
		return val;
	}

	private unsafe T DIIELFEDCEA<T>(byte* FFGNOLPIDLK, bool OIMLJPKDMLJ)
	{
		if (OIMLJPKDMLJ)
		{
			T val = Unsafe.Read<T>(FFGNOLPIDLK);
			if (val is OGLGGHCHOLG iCHKEFEMKFB)
			{
				return MMFLDNDMPMH<T>(iCHKEFEMKFB);
			}
			return val;
		}
		OGLGGHCHOLG iCHKEFEMKFB2 = Unsafe.Read<OGLGGHCHOLG>(FFGNOLPIDLK);
		return MMFLDNDMPMH<T>(iCHKEFEMKFB2);
	}

	public void HPDIIICELKI()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public unsafe T[] CDEJIAMDCKB<T>(OGLGGHCHOLG ICHKEFEMKFB)
	{
		if (DLFECLPIGGL<T[]>(ICHKEFEMKFB, out var GIANBBJADPH))
		{
			return GIANBBJADPH;
		}
		FJPAHILMIEA.TryGetValue(ICHKEFEMKFB, out var value);
		ReadOnlySpan<byte> readOnlySpan = new ReadOnlySpan<byte>(LFPDFNIKHNM, IGEKOINBNBA + value.BMPKMJAHGJB, value.OCIPEFDNGOB);
		int num = 0;
		fixed (byte* source = readOnlySpan)
		{
			num = Unsafe.Read<int>(source);
		}
		T[] array = PFMOBBIGEBD.GMBACJEEACH<T>(FKFGFFHPNGD.EHDNNEELLOF(ICHKEFEMKFB.HLIOCEBEBPA), num);
		LIOJFLIACBD.Add(ICHKEFEMKFB, array);
		int num2 = PGCMAAPABCK<T>();
		int num3 = PGCMAAPABCK<int>();
		fixed (byte* ptr = readOnlySpan)
		{
			for (int i = 0; i < num; i++)
			{
				T val = DIIELFEDCEA<T>(ptr + num3, OIMLJPKDMLJ: false);
				num3 += num2;
				array[i] = val;
			}
		}
		return array;
	}

	private bool DLFECLPIGGL<T>(OGLGGHCHOLG ICHKEFEMKFB, out T GIANBBJADPH)
	{
		if (LIOJFLIACBD.TryGetValue(ICHKEFEMKFB, out var value))
		{
			GIANBBJADPH = ((value is T val) ? val : default(T));
			return true;
		}
		GIANBBJADPH = default;
		if (OGLGGHCHOLG.DPCKPIFHMEG(ICHKEFEMKFB, OGLGGHCHOLG.EKFGGKADCED))
		{
			return true;
		}
		if (!FJPAHILMIEA.ContainsKey(ICHKEFEMKFB))
		{
			NKPCJIMOOLG.NHADPLDNKPF("SamplePtr not zero,But not in samplePtrMap");
			return true;
		}
		return false;
	}

	private unsafe Dictionary<OGLGGHCHOLG, KFEPDAMMBAA> JDKHOOCKEJI(byte[] GGMPPFNCGMB)
	{
		Dictionary<OGLGGHCHOLG, KFEPDAMMBAA> dictionary = FJPAHILMIEA;
		ReadOnlySpan<byte> readOnlySpan = new ReadOnlySpan<byte>(GGMPPFNCGMB, 0, GGMPPFNCGMB.Length);
		int num = 0;
		fixed (byte* source = readOnlySpan)
		{
			num = Unsafe.Read<int>(source);
		}
		if (dictionary == null)
		{
			dictionary = new Dictionary<OGLGGHCHOLG, KFEPDAMMBAA>(num);
		}
		int num2 = PGCMAAPABCK<OGLGGHCHOLG>();
		int num3 = PGCMAAPABCK<KFEPDAMMBAA>();
		int num4 = PGCMAAPABCK<int>();
		for (int i = 0; i < num; i++)
		{
			OGLGGHCHOLG key = DIIELFEDCEA<OGLGGHCHOLG>(readOnlySpan.Slice(num4));
			num4 += num2;
			KFEPDAMMBAA value = DIIELFEDCEA<KFEPDAMMBAA>(readOnlySpan.Slice(num4));
			num4 += num3;
			dictionary.Add(key, value);
		}
		return dictionary;
	}

	public unsafe T[] DILACAFPPLJ<T>(OGLGGHCHOLG ICHKEFEMKFB) where T : unmanaged
	{
		if (DLFECLPIGGL<T[]>(ICHKEFEMKFB, out var GIANBBJADPH))
		{
			return GIANBBJADPH;
		}
		FJPAHILMIEA.TryGetValue(ICHKEFEMKFB, out var value);
		ReadOnlySpan<byte> readOnlySpan = new ReadOnlySpan<byte>(LFPDFNIKHNM, IGEKOINBNBA + value.BMPKMJAHGJB, value.OCIPEFDNGOB);
		int num = 0;
		fixed (byte* source = readOnlySpan)
		{
			num = Unsafe.Read<int>(source);
		}
		T[] array = PFMOBBIGEBD.GMBACJEEACH<T>(FKFGFFHPNGD.EHDNNEELLOF(ICHKEFEMKFB.HLIOCEBEBPA), num);
		LIOJFLIACBD.Add(ICHKEFEMKFB, array);
		int num2 = PGCMAAPABCK<T>();
		int num3 = PGCMAAPABCK<int>();
		fixed (byte* ptr = readOnlySpan)
		{
			fixed (T* ptr2 = array)
			{
				void* destination = ptr2;
				Unsafe.CopyBlock(destination, ptr + num3, (uint)(num * num2));
			}
		}
		return array;
	}

	public void NKMEFIFKECJ(byte[] EJAPKFKLGAL, int KKIBKBEDBPH)
	{
		MDKMLHJLBKK.Clear();
		BPDKGHOIPGK.Clear();
		LIOJFLIACBD.Clear();
		FJPAHILMIEA.Clear();
		FJPAHILMIEA = JDKHOOCKEJI(EJAPKFKLGAL);
		int iGEKOINBNBA = Unsafe.SizeOf<int>() + FJPAHILMIEA.Count * (Unsafe.SizeOf<OGLGGHCHOLG>() + Unsafe.SizeOf<KFEPDAMMBAA>());
		EFOODHKBNHG = EJAPKFKLGAL;
		IGEKOINBNBA = iGEKOINBNBA;
	}

	public OGLGGHCHOLG LCFLIKEAFNJ<K, V>(IDictionary<K, V> GIANBBJADPH)
	{
		OGLGGHCHOLG oGLGGHCHOLG = FEJLDANENEL(GIANBBJADPH);
		if (MCIPEJLHPDO(oGLGGHCHOLG))
		{
			return oGLGGHCHOLG;
		}
		MDKMLHJLBKK.set_Item(oGLGGHCHOLG, OHEKCOIJCNO.Processing);
		bool isValueType = typeof(K).IsValueType;
		bool isValueType2 = typeof(V).IsValueType;
		foreach (KeyValuePair<K, V> item in GIANBBJADPH)
		{
			if (!isValueType)
			{
				if (item.Key is AGJJAJMOEEO aGJJAJMOEEO)
				{
					aGJJAJMOEEO.AOKHNOKFMIC(this);
				}
				if (item.Key is IMessage dKMPBDOFJNA)
				{
					NLNBKPFBHOE(dKMPBDOFJNA);
				}
				if (item.Key is string eFBNCCHMFCE)
				{
					APOMGADGAOA(eFBNCCHMFCE);
				}
			}
			if (!isValueType2)
			{
				if (item.Value is AGJJAJMOEEO aGJJAJMOEEO2)
				{
					aGJJAJMOEEO2.AOKHNOKFMIC(this);
				}
				if (item.Value is IMessage dKMPBDOFJNA2)
				{
					NLNBKPFBHOE(dKMPBDOFJNA2);
				}
				if (item.Value is string eFBNCCHMFCE2)
				{
					APOMGADGAOA(eFBNCCHMFCE2);
				}
			}
		}
		KFEPDAMMBAA value = new KFEPDAMMBAA
		{
			BMPKMJAHGJB = (int)FJMFHKHKFAJ.BaseStream.Position
		};
		int num = PGCMAAPABCK<K>();
		int num2 = PGCMAAPABCK<V>();
		value.OCIPEFDNGOB = Unsafe.SizeOf<int>() + (num + num2) * GIANBBJADPH.Count;
		FJPAHILMIEA.Add(oGLGGHCHOLG, value);
		FJMFHKHKFAJ.Write(GIANBBJADPH.Count);
		foreach (KeyValuePair<K, V> item2 in GIANBBJADPH)
		{
			CDLIIBOCLDG(num, item2.Key);
			CDLIIBOCLDG(num2, item2.Value);
		}
		MDKMLHJLBKK.set_Item(oGLGGHCHOLG, OHEKCOIJCNO.Finish);
		return oGLGGHCHOLG;
	}

	public void HEFNMPNECFI<T>(T GIANBBJADPH, OGLGGHCHOLG ICHKEFEMKFB) where T : IMessage
	{
		if (!KIOIBKFMMCJ.TryGetValue(ICHKEFEMKFB, out var _))
		{
			KIOIBKFMMCJ.Add(ICHKEFEMKFB, GIANBBJADPH);
		}
	}

	private unsafe T DIIELFEDCEA<T>(byte* FFGNOLPIDLK)
	{
		if (typeof(T).MECLEDEDMPC())
		{
			T val = Unsafe.Read<T>(FFGNOLPIDLK);
			if (val is OGLGGHCHOLG iCHKEFEMKFB)
			{
				return MMFLDNDMPMH<T>(iCHKEFEMKFB);
			}
			return val;
		}
		OGLGGHCHOLG iCHKEFEMKFB2 = Unsafe.Read<OGLGGHCHOLG>(FFGNOLPIDLK);
		return MMFLDNDMPMH<T>(iCHKEFEMKFB2);
	}

	public OGLGGHCHOLG FEJLDANENEL(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ == null)
		{
			return OGLGGHCHOLG.EKFGGKADCED;
		}
		if (!BPDKGHOIPGK.TryGetValue(BPNAMLNEDMJ, out var value))
		{
			value = new OGLGGHCHOLG(OGLGGHCHOLG.JMDCJDPOLLM.GENERIC_OBJECT, AFIEFKMPLDO++, FKFGFFHPNGD.MDBNBJCKOIL(BPNAMLNEDMJ.GetType()));
			BPDKGHOIPGK.Add(BPNAMLNEDMJ, value);
		}
		return value;
	}

	public void NIJCKENBIHJ()
	{
		GJPCGFNEPAF.Flush();
		FJPAHILMIEA.Clear();
		LIOJFLIACBD?.Clear();
		FJMFHKHKFAJ.BaseStream.Position = 0L;
		AFIEFKMPLDO = 1L;
		BPDKGHOIPGK.Clear();
		MDKMLHJLBKK.Clear();
		EFOODHKBNHG = null;
		IGEKOINBNBA = 0;
	}

	public void HDLHCJPMEMA(OGLGGHCHOLG ICHKEFEMKFB)
	{
		MDKMLHJLBKK.set_Item(ICHKEFEMKFB, OHEKCOIJCNO.Finish);
	}

	public OGLGGHCHOLG KOHBFOOMFAC(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ == null)
		{
			return OGLGGHCHOLG.EKFGGKADCED;
		}
		if (!BPDKGHOIPGK.TryGetValue(BPNAMLNEDMJ, out var value))
		{
			return OGLGGHCHOLG.EKFGGKADCED;
		}
		return value;
	}

	public OGLGGHCHOLG DCNPFJFDNCK<T>(T BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is AGJJAJMOEEO aGJJAJMOEEO)
		{
			aGJJAJMOEEO.AOKHNOKFMIC(this);
		}
		return FEJLDANENEL(BPNAMLNEDMJ);
	}

	private int PGCMAAPABCK<K>()
	{
		if (typeof(K).MECLEDEDMPC())
		{
			return Unsafe.SizeOf<K>();
		}
		return Unsafe.SizeOf<OGLGGHCHOLG>();
	}

	public void OCIAIGMLLMP(OGLGGHCHOLG OCCJCKJDFNO, object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ != null && !LIOJFLIACBD.ContainsKey(OCCJCKJDFNO))
		{
			LIOJFLIACBD.Add(OCCJCKJDFNO, BPNAMLNEDMJ);
		}
	}

	public OGLGGHCHOLG NLNBKPFBHOE(IMessage DKMPBDOFJNA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = FEJLDANENEL(DKMPBDOFJNA);
		if (!MCIPEJLHPDO(oGLGGHCHOLG))
		{
			ANPFMEEMPGP(oGLGGHCHOLG);
			int oCIPEFDNGOB = DKMPBDOFJNA.CalculateSize();
			KFEPDAMMBAA value = new KFEPDAMMBAA
			{
				BMPKMJAHGJB = (int)FJMFHKHKFAJ.BaseStream.Position,
				OCIPEFDNGOB = oCIPEFDNGOB
			};
			FJPAHILMIEA.Add(oGLGGHCHOLG, value);
			DKMPBDOFJNA.WriteTo(GJPCGFNEPAF);
			GJPCGFNEPAF.Flush();
			HDLHCJPMEMA(oGLGGHCHOLG);
		}
		return oGLGGHCHOLG;
	}

	public OGLGGHCHOLG NBJAIIHOMJG<T>(T[] GIANBBJADPH)
	{
		OGLGGHCHOLG oGLGGHCHOLG = FEJLDANENEL(GIANBBJADPH);
		if (MCIPEJLHPDO(oGLGGHCHOLG))
		{
			return oGLGGHCHOLG;
		}
		MDKMLHJLBKK.set_Item(oGLGGHCHOLG, OHEKCOIJCNO.Processing);
		T[] array;
		if (!typeof(T).IsValueType)
		{
			array = GIANBBJADPH;
			foreach (T val in array)
			{
				if (val is AGJJAJMOEEO aGJJAJMOEEO)
				{
					aGJJAJMOEEO.AOKHNOKFMIC(this);
				}
				if (val is IMessage dKMPBDOFJNA)
				{
					NLNBKPFBHOE(dKMPBDOFJNA);
				}
				if (val is string eFBNCCHMFCE)
				{
					APOMGADGAOA(eFBNCCHMFCE);
				}
			}
		}
		KFEPDAMMBAA value = new KFEPDAMMBAA
		{
			BMPKMJAHGJB = (int)FJMFHKHKFAJ.BaseStream.Position
		};
		int num = PGCMAAPABCK<T>();
		value.OCIPEFDNGOB = Unsafe.SizeOf<int>() + num * GIANBBJADPH.Length;
		FJPAHILMIEA.Add(oGLGGHCHOLG, value);
		FJMFHKHKFAJ.Write(GIANBBJADPH.Length);
		array = GIANBBJADPH;
		foreach (T gIANBBJADPH in array)
		{
			CDLIIBOCLDG(num, gIANBBJADPH);
		}
		MDKMLHJLBKK.set_Item(oGLGGHCHOLG, OHEKCOIJCNO.Finish);
		return oGLGGHCHOLG;
	}

	private unsafe void CDLIIBOCLDG<T>(int MICLJJNHJEA, T GIANBBJADPH)
	{
		MemoryStream memoryStream = (MemoryStream)FJMFHKHKFAJ.BaseStream;
		AGPLCGLMAEF(memoryStream, MICLJJNHJEA);
		fixed (byte* destination = memoryStream.GetBuffer().AsSpan((int)memoryStream.Position))
		{
			if (typeof(T).IsValueType)
			{
				Unsafe.Write(destination, GIANBBJADPH);
			}
			else
			{
				Unsafe.Write(destination, FEJLDANENEL(GIANBBJADPH));
			}
		}
		memoryStream.Seek(MICLJJNHJEA, SeekOrigin.Current);
	}

	public int ANFEPFAHPLN()
	{
		long position = FJMFHKHKFAJ.BaseStream.Position;
		return Unsafe.SizeOf<int>() + FJPAHILMIEA.Count * (Unsafe.SizeOf<OGLGGHCHOLG>() + Unsafe.SizeOf<KFEPDAMMBAA>()) + (int)position;
	}

	public void CPEFIIPJMEP()
	{
		if (LIOJFLIACBD == null)
		{
			LIOJFLIACBD = new Dictionary<OGLGGHCHOLG, object>(FJPAHILMIEA.Count);
		}
	}

	public T DIIELFEDCEA<T>(OGLGGHCHOLG ICHKEFEMKFB)
	{
		if (FJPAHILMIEA.TryGetValue(ICHKEFEMKFB, out var value))
		{
			if (typeof(T).MECLEDEDMPC())
			{
				Span<byte> span = LFPDFNIKHNM.AsSpan(IGEKOINBNBA + value.BMPKMJAHGJB, value.OCIPEFDNGOB);
				return DIIELFEDCEA<T>(span);
			}
			return MMFLDNDMPMH<T>(ICHKEFEMKFB);
		}
		return default;
	}

	public bool ANPFMEEMPGP(OGLGGHCHOLG ICHKEFEMKFB)
	{
		if (MCIPEJLHPDO(ICHKEFEMKFB))
		{
			return false;
		}
		MDKMLHJLBKK.set_Item(ICHKEFEMKFB, OHEKCOIJCNO.Processing);
		return true;
	}

	private unsafe byte[] DMODJBPPPNH(Dictionary<OGLGGHCHOLG, KFEPDAMMBAA> KGGJJDLCIHB, byte[] CBGJPGEAHKH)
	{
		fixed (byte* ptr = CBGJPGEAHKH)
		{
			int num = 0;
			Unsafe.Write(ptr + num, KGGJJDLCIHB.Count);
			num += Unsafe.SizeOf<int>();
			int num2 = Unsafe.SizeOf<OGLGGHCHOLG>();
			int num3 = Unsafe.SizeOf<KFEPDAMMBAA>();
			foreach (KeyValuePair<OGLGGHCHOLG, KFEPDAMMBAA> item in KGGJJDLCIHB)
			{
				Unsafe.Write(ptr + num, item.Key);
				num += num2;
				Unsafe.Write(ptr + num, item.Value);
				num += num3;
			}
		}
		return CBGJPGEAHKH;
	}

	public OGLGGHCHOLG APOMGADGAOA(string EFBNCCHMFCE)
	{
		OGLGGHCHOLG oGLGGHCHOLG = FEJLDANENEL(EFBNCCHMFCE);
		if (!MCIPEJLHPDO(oGLGGHCHOLG))
		{
			ANPFMEEMPGP(oGLGGHCHOLG);
			int byteCount = Encoding.UTF8.GetByteCount(EFBNCCHMFCE);
			if (MHGCEIGFEMF == null || MHGCEIGFEMF.Length < byteCount)
			{
				MHGCEIGFEMF = new byte[byteCount];
			}
			Encoding.UTF8.GetBytes(EFBNCCHMFCE, 0, EFBNCCHMFCE.Length, MHGCEIGFEMF, 0);
			KFEPDAMMBAA value = new KFEPDAMMBAA
			{
				BMPKMJAHGJB = (int)FJMFHKHKFAJ.BaseStream.Position,
				OCIPEFDNGOB = byteCount
			};
			FJPAHILMIEA.Add(oGLGGHCHOLG, value);
			FJMFHKHKFAJ.BaseStream.Write(MHGCEIGFEMF, 0, byteCount);
			HDLHCJPMEMA(oGLGGHCHOLG);
		}
		return oGLGGHCHOLG;
	}

	public void EJMFOJMDFAI<T>(OGLGGHCHOLG ICHKEFEMKFB, T IMBDBDFDNLH) where T : struct
	{
		KFEPDAMMBAA value = new KFEPDAMMBAA
		{
			BMPKMJAHGJB = (int)FJMFHKHKFAJ.BaseStream.Position,
			OCIPEFDNGOB = PGCMAAPABCK<T>()
		};
		FJPAHILMIEA.Add(ICHKEFEMKFB, value);
		CDLIIBOCLDG(value.OCIPEFDNGOB, IMBDBDFDNLH);
	}

	public T BDCJABPHONE<T>(OGLGGHCHOLG ICHKEFEMKFB) where T : IMessage
	{
		KIOIBKFMMCJ.TryGetValue(ICHKEFEMKFB, out var value);
		return (T)value;
	}

	public (byte[], int) OMNGILHGJBB(byte[] LBLBLOIPCMM)
	{
		MemoryStream memoryStream = (MemoryStream)FJMFHKHKFAJ.BaseStream;
		long position = memoryStream.Position;
		int num = Unsafe.SizeOf<int>() + FJPAHILMIEA.Count * (Unsafe.SizeOf<OGLGGHCHOLG>() + Unsafe.SizeOf<KFEPDAMMBAA>());
		long num2 = num + position;
		byte[] array = DMODJBPPPNH(CBGJPGEAHKH: (LBLBLOIPCMM != null && LBLBLOIPCMM.Length >= num2) ? LBLBLOIPCMM : new byte[num2], KGGJJDLCIHB: FJPAHILMIEA);
		Array.Copy(memoryStream.GetBuffer(), 0L, array, num, position);
		return (array, (int)num2);
	}

	public GLDLCAPCLJN(DIAOJFJKICD HNHBCCDGDDP)
	{
		AFIEFKMPLDO = 1L;
		PFMOBBIGEBD = HNHBCCDGDDP;
		FJMFHKHKFAJ = new BinaryWriter(new MemoryStream());
		GJPCGFNEPAF = new CodedOutputStream(FJMFHKHKFAJ.BaseStream, leaveOpen: true);
	}

	public unsafe TD KPDIFGAPCPB<TD, K, V>(OGLGGHCHOLG ICHKEFEMKFB, bool DNHLBKCLKLM = false) where TD : IDictionary<K, V>
	{
		if (DLFECLPIGGL<TD>(ICHKEFEMKFB, out var GIANBBJADPH))
		{
			return GIANBBJADPH;
		}
		TD val = default;
		if (val == null)
		{
			val = ((!DNHLBKCLKLM) ? PFMOBBIGEBD.GMBACJEEACH<TD>(FKFGFFHPNGD.EHDNNEELLOF(ICHKEFEMKFB.HLIOCEBEBPA)) : PFMOBBIGEBD.GMBACJEEACH<TD>(typeof(TD)));
		}
		LIOJFLIACBD.Add(ICHKEFEMKFB, val);
		FJPAHILMIEA.TryGetValue(ICHKEFEMKFB, out var value);
		ReadOnlySpan<byte> readOnlySpan = new ReadOnlySpan<byte>(LFPDFNIKHNM, IGEKOINBNBA + value.BMPKMJAHGJB, value.OCIPEFDNGOB);
		int num = 0;
		fixed (byte* source = readOnlySpan)
		{
			num = Unsafe.Read<int>(source);
		}
		int num2 = PGCMAAPABCK<K>();
		int num3 = PGCMAAPABCK<V>();
		int num4 = PGCMAAPABCK<int>();
		for (int i = 0; i < num; i++)
		{
			K val2 = DIIELFEDCEA<K>(readOnlySpan.Slice(num4));
			num4 += num2;
			V value2 = DIIELFEDCEA<V>(readOnlySpan.Slice(num4));
			num4 += num3;
			if (val2 != null)
			{
				val.Add(val2, value2);
			}
		}
		return val;
	}

	public byte[] OMNGILHGJBB()
	{
		return OMNGILHGJBB(null).Item1;
	}

	public T KPIKFKMDGFC<T>(OGLGGHCHOLG ICHKEFEMKFB) where T : AGJJAJMOEEO
	{
		T result = PFMOBBIGEBD.GMBACJEEACH<T>(FKFGFFHPNGD.EHDNNEELLOF(ICHKEFEMKFB.HLIOCEBEBPA));
		result.DCJHOMEMMIE(ICHKEFEMKFB, this);
		return result;
	}

	public bool MCIPEJLHPDO(OGLGGHCHOLG OCCJCKJDFNO)
	{
		if (OGLGGHCHOLG.DPCKPIFHMEG(OCCJCKJDFNO, OGLGGHCHOLG.EKFGGKADCED))
		{
			return true;
		}
		if (!MDKMLHJLBKK.TryGetValue(OCCJCKJDFNO, out var value))
		{
			return false;
		}
		if (value != OHEKCOIJCNO.Processing)
		{
			return value == OHEKCOIJCNO.Finish;
		}
		return true;
	}

	public OGLGGHCHOLG JFMHLCOKBOA<V>(ICollection<V> GIANBBJADPH)
	{
		OGLGGHCHOLG oGLGGHCHOLG = FEJLDANENEL(GIANBBJADPH);
		if (MCIPEJLHPDO(oGLGGHCHOLG))
		{
			return oGLGGHCHOLG;
		}
		MDKMLHJLBKK.set_Item(oGLGGHCHOLG, OHEKCOIJCNO.Processing);
		if (!typeof(V).IsValueType)
		{
			foreach (V item in GIANBBJADPH)
			{
				if (item is AGJJAJMOEEO aGJJAJMOEEO)
				{
					aGJJAJMOEEO.AOKHNOKFMIC(this);
				}
				if (item is IMessage dKMPBDOFJNA)
				{
					NLNBKPFBHOE(dKMPBDOFJNA);
				}
				if (item is string eFBNCCHMFCE)
				{
					APOMGADGAOA(eFBNCCHMFCE);
				}
			}
		}
		KFEPDAMMBAA value = new KFEPDAMMBAA
		{
			BMPKMJAHGJB = (int)FJMFHKHKFAJ.BaseStream.Position
		};
		int num = PGCMAAPABCK<V>();
		value.OCIPEFDNGOB = Unsafe.SizeOf<int>() + num * GIANBBJADPH.Count;
		FJPAHILMIEA.Add(oGLGGHCHOLG, value);
		FJMFHKHKFAJ.Write(GIANBBJADPH.Count);
		foreach (V item2 in GIANBBJADPH)
		{
			CDLIIBOCLDG(num, item2);
		}
		MDKMLHJLBKK.set_Item(oGLGGHCHOLG, OHEKCOIJCNO.Finish);
		return oGLGGHCHOLG;
	}

	public GLDLCAPCLJN(DIAOJFJKICD HNHBCCDGDDP, int MHNFBMPEBDE)
	{
		AFIEFKMPLDO = 1L;
		PFMOBBIGEBD = HNHBCCDGDDP;
		FJMFHKHKFAJ = new BinaryWriter(new MemoryStream(MHNFBMPEBDE));
		GJPCGFNEPAF = new CodedOutputStream(FJMFHKHKFAJ.BaseStream, leaveOpen: true);
	}
}
