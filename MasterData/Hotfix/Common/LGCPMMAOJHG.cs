using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

[DefaultMember("Item")]
public class LGCPMMAOJHG<TKey, TValue> : IDictionary, ICollection, IEnumerable, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>> where TKey : Enum
{
	private struct GHIDPPBPEAK<T>
	{
		[CompilerGenerated]
		private bool OGBABNIJBLA__BackingField;

		private T LHIJGCDHJKN;

		public bool LOILLEENKPO
		{
			[CompilerGenerated]
			get
			{
				return OGBABNIJBLA__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				OGBABNIJBLA__BackingField = value;
			}
		}

		public T IMBDBDFDNLH
		{
			get
			{
				if (!LOILLEENKPO)
				{
					throw new Exception("访问了失效的数据");
				}
				return LHIJGCDHJKN;
			}
			set
			{
				LHIJGCDHJKN = value;
				LOILLEENKPO = true;
			}
		}

		public void NIJCKENBIHJ()
		{
			LOILLEENKPO = false;
			IMBDBDFDNLH = default;
		}
	}

	public struct JABNMJDFAAF(global::LGCPMMAOJHG<TKey, TValue> CFFDCACHDKM) : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable, IDictionaryEnumerator
	{
		private GHIDPPBPEAK<TValue>[] FEGEDDDLOBM = CFFDCACHDKM.LLJCFIBNOKM;

		private KeyValuePair<TKey, TValue> JOCLPKEJGPM = default;

		private int JFDBEBMJNEE = 0;

		private int CIKJEHLNBCI = CFFDCACHDKM.CIKJEHLNBCI;

		private global::LGCPMMAOJHG<TKey, TValue> CFFDCACHDKM = CFFDCACHDKM;

		public KeyValuePair<TKey, TValue> CPBCCELOMJJ => JOCLPKEJGPM;

		object IEnumerator.Current => JOCLPKEJGPM;

		public DictionaryEntry GGHLAMLOCNK => new DictionaryEntry(JOCLPKEJGPM.Key, JOCLPKEJGPM.Value);

		public object OMLJOLDNBOE => JOCLPKEJGPM.Key;

		public object DNKINNAGKKE => JOCLPKEJGPM.Value;

		public bool MoveNext()
		{
			if (CIKJEHLNBCI != CFFDCACHDKM.CIKJEHLNBCI)
			{
				throw new InvalidOperationException("Collection was modified; enumeration operation may not execute");
			}
			while ((uint)JFDBEBMJNEE < (uint)FEGEDDDLOBM.Length)
			{
				if (FEGEDDDLOBM[JFDBEBMJNEE].LOILLEENKPO)
				{
					JOCLPKEJGPM = new KeyValuePair<TKey, TValue>(global::LGCPMMAOJHG<TKey, TValue>.NKFDACDFHJO.get_Item(JFDBEBMJNEE), FEGEDDDLOBM[JFDBEBMJNEE].IMBDBDFDNLH);
					JFDBEBMJNEE++;
					return true;
				}
				JFDBEBMJNEE++;
			}
			JFDBEBMJNEE = FEGEDDDLOBM.Length + 1;
			JOCLPKEJGPM = default;
			return false;
		}

		public void Reset()
		{
			JFDBEBMJNEE = 0;
			JOCLPKEJGPM = default;
		}

		public void Dispose()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}
	}

	private ICollection LJPPCHPGGJF;

	private ICollection MHJJIJFELHB;

	[CompilerGenerated]
	private readonly bool HABMCJMIHDO__BackingField;

	[CompilerGenerated]
	private readonly object DDLMGADFDFB__BackingField;

	[CompilerGenerated]
	private readonly bool LCAECOEMMNJ__BackingField;

	private static Dictionary<TKey, int> LEDBDJBLPAL;

	private static List<TKey> NKFDACDFHJO;

	private int CIKJEHLNBCI;

	private GHIDPPBPEAK<TValue>[] LLJCFIBNOKM;

	private IEqualityComparer<TValue> LGAOOINHNGA;

	private int KDCFEAEAPAM;

	public bool IHPLCHPDIGF
	{
		[CompilerGenerated]
		get
		{
			return HABMCJMIHDO__BackingField;
		}
	}

	public object HDGOOGKEFAH
	{
		[CompilerGenerated]
		get
		{
			return DDLMGADFDFB__BackingField;
		}
	}

	public bool NMCBIBIKGMG
	{
		[CompilerGenerated]
		get
		{
			return LCAECOEMMNJ__BackingField;
		}
	}

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public object get_Item(object JJHIEGJDPCP)
	{
		/*Error: Read out of bounds.*/;
	}

	public void set_Item(object JJHIEGJDPCP, object IMBDBDFDNLH)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	ICollection IDictionary.FJFNAEHFBJK => LJPPCHPGGJF;

	ICollection IDictionary.OLABAGHPICM => MHJJIJFELHB;

	public int PLOJGEPEHHL => KDCFEAEAPAM;

	public bool EDGDNELDKML
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public TValue get_Item(TKey JJHIEGJDPCP)
	{
		ref GHIDPPBPEAK<TValue> reference = ref JICBBPKPFFC(JJHIEGJDPCP);
		if (!reference.LOILLEENKPO)
		{
			throw new KeyNotFoundException();
		}
		return reference.IMBDBDFDNLH;
	}

	public void set_Item(TKey JJHIEGJDPCP, TValue IMBDBDFDNLH)
	{
		ref GHIDPPBPEAK<TValue> reference = ref JICBBPKPFFC(JJHIEGJDPCP);
		if (!reference.LOILLEENKPO || !LGAOOINHNGA.Equals(reference.IMBDBDFDNLH, value))
		{
			if (!reference.LOILLEENKPO)
			{
				KDCFEAEAPAM++;
			}
			reference.IMBDBDFDNLH = value;
			CIKJEHLNBCI++;
		}
	}

	public ICollection<TKey> FIEDCPEEAPO
	{
		get
		{
			TKey[] array = new TKey[KDCFEAEAPAM];
			int num = 0;
			for (int i = 0; i < LLJCFIBNOKM.Length; i++)
			{
				if (LLJCFIBNOKM[i].LOILLEENKPO)
				{
					array[num] = NKFDACDFHJO.get_Item(i);
				}
			}
			return array;
		}
	}

	public ICollection<TValue> EEJDOMEICDN
	{
		get
		{
			TValue[] array = new TValue[KDCFEAEAPAM];
			int num = 0;
			for (int i = 0; i < LLJCFIBNOKM.Length; i++)
			{
				if (LLJCFIBNOKM[i].LOILLEENKPO)
				{
					array[num] = LLJCFIBNOKM[i].IMBDBDFDNLH;
				}
			}
			return array;
		}
	}

	public bool TryGetValue(TKey JJHIEGJDPCP, out TValue IMBDBDFDNLH)
	{
		ref GHIDPPBPEAK<TValue> reference = ref JICBBPKPFFC(JJHIEGJDPCP);
		if (reference.LOILLEENKPO)
		{
			IMBDBDFDNLH = reference.IMBDBDFDNLH;
			return true;
		}
		IMBDBDFDNLH = default;
		return false;
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] GNCIPBELLEF, int JFDBEBMJNEE)
	{
		if (GNCIPBELLEF == null)
		{
			throw new Exception("Value cannot be null");
		}
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE > GNCIPBELLEF.Length)
		{
			throw new ArgumentOutOfRangeException($"Index {JFDBEBMJNEE} was out of range. Must be non-negative and less than the size of the collection.");
		}
		if (GNCIPBELLEF.Length - JFDBEBMJNEE < PLOJGEPEHHL)
		{
			throw new ArgumentException("Array plus off too small");
		}
		for (int i = 0; i < LLJCFIBNOKM.Length; i++)
		{
			if (LLJCFIBNOKM[i].LOILLEENKPO)
			{
				GNCIPBELLEF[JFDBEBMJNEE++] = new KeyValuePair<TKey, TValue>(NKFDACDFHJO.get_Item(i), LLJCFIBNOKM[i].IMBDBDFDNLH);
			}
		}
	}

	public void CopyTo(Array GNCIPBELLEF, int JFDBEBMJNEE)
	{
		throw new NotSupportedException("IDictionary.CopyTo do not call");
	}

	public bool Remove(KeyValuePair<TKey, TValue> OIAPNLFMIFI)
	{
		ref GHIDPPBPEAK<TValue> reference = ref JICBBPKPFFC(OIAPNLFMIFI.Key);
		if (!reference.LOILLEENKPO || !LGAOOINHNGA.Equals(reference.IMBDBDFDNLH, OIAPNLFMIFI.Value))
		{
			return false;
		}
		return Remove(OIAPNLFMIFI.Key);
	}

	unsafe IEnumerator IEnumerable.GetEnumerator()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nuint)(nint)(*(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/) > 2)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	void IDictionary.Remove(object JJHIEGJDPCP)
	{
		throw new NotSupportedException("IDictionary.Remove do not call");
	}

	public void Add(KeyValuePair<TKey, TValue> OIAPNLFMIFI)
	{
		Add(OIAPNLFMIFI.Key, OIAPNLFMIFI.Value);
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		throw new NotSupportedException("IDictionary.GetEnumerator do not call");
	}

	public bool ContainsKey(TKey JJHIEGJDPCP)
	{
		return JICBBPKPFFC(JJHIEGJDPCP).LOILLEENKPO;
	}

	public bool Contains(KeyValuePair<TKey, TValue> OIAPNLFMIFI)
	{
		ref GHIDPPBPEAK<TValue> reference = ref JICBBPKPFFC(OIAPNLFMIFI.Key);
		if (reference.LOILLEENKPO)
		{
			return LGAOOINHNGA.Equals(reference.IMBDBDFDNLH, OIAPNLFMIFI.Value);
		}
		return false;
	}

	void IDictionary.Clear()
	{
		throw new NotSupportedException("IDictionary.Clear do not call");
	}

	static LGCPMMAOJHG()
	{
		LEDBDJBLPAL = new Dictionary<TKey, int>();
		NKFDACDFHJO = new List<TKey>();
		int num = 0;
		TKey[] array = global::IJNMPMFMLIE<TKey>.GFJKEOGENKD;
		foreach (TKey val in array)
		{
			NKFDACDFHJO.Add(val);
			LEDBDJBLPAL.Add(val, num++);
		}
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GGGLCIHLBOA()
	{
		return new JABNMJDFAAF(this);
	}

	bool IDictionary.Contains(object JJHIEGJDPCP)
	{
		throw new NotSupportedException("IDictionary.Contains do not call");
	}

	public void Clear()
	{
		GHIDPPBPEAK<TValue>[] lLJCFIBNOKM = LLJCFIBNOKM;
		foreach (GHIDPPBPEAK<TValue> gHIDPPBPEAK in lLJCFIBNOKM)
		{
			gHIDPPBPEAK.NIJCKENBIHJ();
		}
		CIKJEHLNBCI++;
		KDCFEAEAPAM = 0;
	}

	void IDictionary.Add(object JJHIEGJDPCP, object IMBDBDFDNLH)
	{
		throw new NotSupportedException("IDictionary.Add do not call");
	}

	public void Add(TKey JJHIEGJDPCP, TValue IMBDBDFDNLH)
	{
		ref GHIDPPBPEAK<TValue> reference = ref JICBBPKPFFC(JJHIEGJDPCP);
		if (reference.LOILLEENKPO)
		{
			throw new Exception($"Items with the same key {JJHIEGJDPCP} have been added");
		}
		reference.IMBDBDFDNLH = IMBDBDFDNLH;
		CIKJEHLNBCI++;
		KDCFEAEAPAM++;
	}

	unsafe IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nuint)(nint)(*(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/) > 2)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public bool Remove(TKey JJHIEGJDPCP)
	{
		ref GHIDPPBPEAK<TValue> reference = ref JICBBPKPFFC(JJHIEGJDPCP);
		if (reference.LOILLEENKPO)
		{
			reference.NIJCKENBIHJ();
			CIKJEHLNBCI++;
			KDCFEAEAPAM--;
			return true;
		}
		return false;
	}

	private ref GHIDPPBPEAK<TValue> JICBBPKPFFC(TKey JJHIEGJDPCP)
	{
		int num = LEDBDJBLPAL.get_Item(JJHIEGJDPCP);
		return ref LLJCFIBNOKM[num];
	}

	public LGCPMMAOJHG(IEqualityComparer<TValue> JJEBDHHFPMK = null)
	{
		IEqualityComparer<TValue> lGAOOINHNGA;
		if (JJEBDHHFPMK != null)
		{
			lGAOOINHNGA = JJEBDHHFPMK;
		}
		else
		{
			IEqualityComparer<TValue> equalityComparer = EqualityComparer<TValue>.Default;
			lGAOOINHNGA = equalityComparer;
		}
		LGAOOINHNGA = lGAOOINHNGA;
		LLJCFIBNOKM = new GHIDPPBPEAK<TValue>[LEDBDJBLPAL.Count];
		for (int i = 0; i < LLJCFIBNOKM.Length; i++)
		{
			LLJCFIBNOKM[i] = default;
		}
		KDCFEAEAPAM = 0;
	}
}
