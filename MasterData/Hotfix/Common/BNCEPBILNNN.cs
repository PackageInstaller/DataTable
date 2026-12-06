using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

[DefaultMember("Item")]
public class BNCEPBILNNN<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IDictionary, ICollection, IList<KeyValuePair<TKey, TValue>>
{
	public struct OKOALALABEE : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable
	{
		private readonly List<global::EPBMDMDBJPH<TKey, TValue>> NJCPAAGCFIA;

		private int GBFDGLCHEBG;

		private KeyValuePair<TKey, TValue> IAOGLLPHLGP;

		public KeyValuePair<TKey, TValue> CPBCCELOMJJ => IAOGLLPHLGP;

		object IEnumerator.Current => IAOGLLPHLGP;

		internal OKOALALABEE(global::BNCEPBILNNN<TKey, TValue> CFFDCACHDKM)
		{
			NJCPAAGCFIA = CFFDCACHDKM.EALMAOLEMPB;
			GBFDGLCHEBG = 0;
			IAOGLLPHLGP = default;
		}

		public bool MoveNext()
		{
			if (GBFDGLCHEBG < NJCPAAGCFIA.Count)
			{
				global::EPBMDMDBJPH<TKey, TValue> ePBMDMDBJPH = NJCPAAGCFIA.get_Item(GBFDGLCHEBG);
				IAOGLLPHLGP = new KeyValuePair<TKey, TValue>(ePBMDMDBJPH.OMLJOLDNBOE, ePBMDMDBJPH.DNKINNAGKKE);
				GBFDGLCHEBG++;
				return true;
			}
			IAOGLLPHLGP = default;
			return false;
		}

		public void Dispose()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		public void Reset()
		{
			GBFDGLCHEBG = 0;
			IAOGLLPHLGP = default;
		}
	}

	private sealed class IJOJNEOLJFH : ICollection<TKey>, IEnumerable<TKey>, IEnumerable
	{
		private struct ONLKDAAHGHM(global::BNCEPBILNNN<TKey, TValue> GCDPFPAPGKE) : IEnumerator<TKey>, IEnumerator, IDisposable
		{
			private IEnumerator<KeyValuePair<TKey, TValue>> NAKAJGEGJLN = GCDPFPAPGKE.GGGLCIHLBOA();

			public TKey CPBCCELOMJJ => NAKAJGEGJLN.Current.Key;

			object IEnumerator.Current => CPBCCELOMJJ;

			public void Reset()
			{
				NAKAJGEGJLN.Reset();
			}

			void IDisposable.Dispose()
			{
				NAKAJGEGJLN.Dispose();
			}

			public bool MoveNext()
			{
				return NAKAJGEGJLN.MoveNext();
			}
		}

		private global::BNCEPBILNNN<TKey, TValue> FPMALDHDGGE;

		public int PLOJGEPEHHL => FPMALDHDGGE.PLOJGEPEHHL;

		bool ICollection<TKey>.EEFOAFNFHJL
		{
			get
			{
				/*Error: Unknown opcode: 0x24*/;
			}
		}

		public IJOJNEOLJFH(global::BNCEPBILNNN<TKey, TValue> GCDPFPAPGKE)
		{
			FPMALDHDGGE = GCDPFPAPGKE;
		}

		public bool Contains(TKey JJHIEGJDPCP)
		{
			if (JJHIEGJDPCP != null)
			{
				return FPMALDHDGGE.ContainsKey(JJHIEGJDPCP);
			}
			return false;
		}

		public void CopyTo(TKey[] GNCIPBELLEF, int JFDBEBMJNEE)
		{
			int count = FPMALDHDGGE.PLOJGEPEHHL;
			if (GNCIPBELLEF == null)
			{
				throw new ArgumentNullException("array");
			}
			if (1 != GNCIPBELLEF.Rank || GNCIPBELLEF.GetLowerBound(0) != 0)
			{
				throw new ArgumentException("The array is not an SZArray", "array");
			}
			if (0 > JFDBEBMJNEE)
			{
				throw new ArgumentOutOfRangeException("index", "The index cannot be less than zero.");
			}
			if (GNCIPBELLEF.Length <= JFDBEBMJNEE)
			{
				throw new ArgumentOutOfRangeException("index", "The index cannot be greater than the length of the array.");
			}
			if (count > GNCIPBELLEF.Length + JFDBEBMJNEE)
			{
				throw new ArgumentException("The array is not big enough to hold the collection entries.", "array");
			}
			for (int i = 0; i < count; i++)
			{
				GNCIPBELLEF[i + JFDBEBMJNEE] = FPMALDHDGGE.EALMAOLEMPB.get_Item(i).OMLJOLDNBOE;
			}
		}

		public IEnumerator<TKey> GetEnumerator()
		{
			return new ONLKDAAHGHM(FPMALDHDGGE);
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		unsafe void ICollection<TKey>.Add(TKey JJHIEGJDPCP)
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(uint*)(nint)/*Error near IL_0006: Stack underflow*/;
			/*Error near IL_0006: Invalid field token*/;
		}

		unsafe bool ICollection<TKey>.Remove(TKey JJHIEGJDPCP)
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(uint*)(nint)/*Error near IL_0006: Stack underflow*/;
			/*Error near IL_0006: Invalid field token*/;
		}

		unsafe void ICollection<TKey>.Clear()
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(uint*)(nint)/*Error near IL_0006: Stack underflow*/;
			/*Error near IL_0006: Invalid field token*/;
		}
	}

	private sealed class DJPHHFMMJDA : ICollection<TValue>, IEnumerable<TValue>, IEnumerable
	{
		private struct DDGMIHILLAA(global::BNCEPBILNNN<TKey, TValue> GCDPFPAPGKE) : IEnumerator<TValue>, IEnumerator, IDisposable
		{
			private IEnumerator<KeyValuePair<TKey, TValue>> NAKAJGEGJLN = GCDPFPAPGKE.GGGLCIHLBOA();

			public TValue CPBCCELOMJJ => NAKAJGEGJLN.Current.Value;

			object IEnumerator.Current => CPBCCELOMJJ;

			public void Reset()
			{
				NAKAJGEGJLN.Reset();
			}

			void IDisposable.Dispose()
			{
				NAKAJGEGJLN.Dispose();
			}

			public bool MoveNext()
			{
				return NAKAJGEGJLN.MoveNext();
			}
		}

		private global::BNCEPBILNNN<TKey, TValue> FPMALDHDGGE;

		public int PLOJGEPEHHL => FPMALDHDGGE.PLOJGEPEHHL;

		bool ICollection<TValue>.BLMOKLFPADP
		{
			get
			{
				/*Error: Unknown opcode: 0x24*/;
			}
		}

		public DJPHHFMMJDA(global::BNCEPBILNNN<TKey, TValue> GCDPFPAPGKE)
		{
			FPMALDHDGGE = GCDPFPAPGKE;
		}

		public bool Contains(TValue IMBDBDFDNLH)
		{
			int count = PLOJGEPEHHL;
			for (int i = 0; i < count; i++)
			{
				if (object.Equals(FPMALDHDGGE.EALMAOLEMPB.get_Item(i).DNKINNAGKKE, IMBDBDFDNLH))
				{
					return true;
				}
			}
			return false;
		}

		public void CopyTo(TValue[] GNCIPBELLEF, int JFDBEBMJNEE)
		{
			int count = FPMALDHDGGE.PLOJGEPEHHL;
			if (GNCIPBELLEF == null)
			{
				throw new ArgumentNullException("array");
			}
			if (1 != GNCIPBELLEF.Rank || GNCIPBELLEF.GetLowerBound(0) != 0)
			{
				throw new ArgumentException("The array is not an SZArray", "array");
			}
			if (0 > JFDBEBMJNEE)
			{
				throw new ArgumentOutOfRangeException("index", "The index cannot be less than zero.");
			}
			if (GNCIPBELLEF.Length <= JFDBEBMJNEE)
			{
				throw new ArgumentOutOfRangeException("index", "The index cannot be greater than the length of the array.");
			}
			if (count > GNCIPBELLEF.Length + JFDBEBMJNEE)
			{
				throw new ArgumentException("The array is not big enough to hold the collection entries.", "array");
			}
			for (int i = 0; i < count; i++)
			{
				GNCIPBELLEF[i + JFDBEBMJNEE] = FPMALDHDGGE.EALMAOLEMPB.get_Item(i).DNKINNAGKKE;
			}
		}

		public IEnumerator<TValue> GetEnumerator()
		{
			return new DDGMIHILLAA(FPMALDHDGGE);
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		unsafe void ICollection<TValue>.Add(TValue IMBDBDFDNLH)
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(uint*)(nint)/*Error near IL_0006: Stack underflow*/;
			/*Error near IL_0006: Invalid field token*/;
		}

		unsafe bool ICollection<TValue>.Remove(TValue IMBDBDFDNLH)
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(uint*)(nint)/*Error near IL_0006: Stack underflow*/;
			/*Error near IL_0006: Invalid field token*/;
		}

		unsafe void ICollection<TValue>.Clear()
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(uint*)(nint)/*Error near IL_0006: Stack underflow*/;
			/*Error near IL_0006: Invalid field token*/;
		}
	}

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	private List<global::EPBMDMDBJPH<TKey, TValue>> EALMAOLEMPB;

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	private Dictionary<TKey, TValue> PBMBEPMMFLJ;

	public int PLOJGEPEHHL => EALMAOLEMPB.Count;

	bool ICollection<KeyValuePair<TKey, TValue>>.LCEDMBIFEEB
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
		return PBMBEPMMFLJ.get_Item(JJHIEGJDPCP);
	}

	public void set_Item(TKey JJHIEGJDPCP, TValue IMBDBDFDNLH)
	{
		if (PBMBEPMMFLJ.TryGetValue(JJHIEGJDPCP, out var value2))
		{
			PBMBEPMMFLJ.set_Item(JJHIEGJDPCP, value);
			int num = EALMAOLEMPB.IndexOf(new global::EPBMDMDBJPH<TKey, TValue>(JJHIEGJDPCP, value2));
			if (num >= 0)
			{
				EALMAOLEMPB.set_Item(num, new global::EPBMDMDBJPH<TKey, TValue>(JJHIEGJDPCP, value));
			}
		}
		else
		{
			PBMBEPMMFLJ.Add(JJHIEGJDPCP, value);
			EALMAOLEMPB.Add(new global::EPBMDMDBJPH<TKey, TValue>(JJHIEGJDPCP, value));
		}
	}

	IEnumerable<TKey> IReadOnlyDictionary<TKey, TValue>.KJHLLOHGDMD => FIEDCPEEAPO;

	IEnumerable<TValue> IReadOnlyDictionary<TKey, TValue>.GFFALEFJDIG => EEJDOMEICDN;

	bool IDictionary.KDJLFKKDGNB
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	bool IDictionary.NPFMGIMKHDP
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public object get_Item(object JJHIEGJDPCP)
	{
		if (JJHIEGJDPCP is TKey jJHIEGJDPCP)
		{
			return this.get_Item(jJHIEGJDPCP);
		}
		return null;
	}

	public void set_Item(object JJHIEGJDPCP, object IMBDBDFDNLH)
	{
		if (JJHIEGJDPCP is TKey jJHIEGJDPCP && value is TValue iMBDBDFDNLH)
		{
			this.set_Item(jJHIEGJDPCP, iMBDBDFDNLH);
		}
	}

	public ICollection<TKey> FIEDCPEEAPO => new IJOJNEOLJFH(this);

	ICollection IDictionary.OLABAGHPICM => (ICollection)EEJDOMEICDN;

	ICollection IDictionary.FJFNAEHFBJK => (ICollection)FIEDCPEEAPO;

	public ICollection<TValue> EEJDOMEICDN => new DJPHHFMMJDA(this);

	bool ICollection.JCJKNELJHDG
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	object ICollection.AFPLIMLOKAP => ((ICollection)EALMAOLEMPB).SyncRoot;

	// C# has no syntax for parameterized property 'MNOHGEONAPJ'.
	KeyValuePair<TKey, TValue> IList<KeyValuePair<TKey, TValue>>.get_Item(int JFDBEBMJNEE)
	{
		global::EPBMDMDBJPH<TKey, TValue> ePBMDMDBJPH = EALMAOLEMPB.get_Item(JFDBEBMJNEE);
		return new KeyValuePair<TKey, TValue>(ePBMDMDBJPH.OMLJOLDNBOE, ePBMDMDBJPH.DNKINNAGKKE);
	}

	void IList<KeyValuePair<TKey, TValue>>.set_Item(int JFDBEBMJNEE, KeyValuePair<TKey, TValue> IMBDBDFDNLH)
	{
		TKey oMLJOLDNBOE = EALMAOLEMPB.get_Item(JFDBEBMJNEE).OMLJOLDNBOE;
		if (!EqualityComparer<TKey>.Default.Equals(oMLJOLDNBOE, value.Key))
		{
			PBMBEPMMFLJ.Remove(oMLJOLDNBOE);
			PBMBEPMMFLJ.Add(value.Key, value.Value);
		}
		else
		{
			PBMBEPMMFLJ.set_Item(value.Key, value.Value);
		}
		EALMAOLEMPB.set_Item(JFDBEBMJNEE, new global::EPBMDMDBJPH<TKey, TValue>(value.Key, value.Value));
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		//IL_0004: Invalid comparison between Unknown and Obj
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((object)/*Error near IL_0002: ldarg 1 (out-of-bounds)*/ != null)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (uint)/*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0007: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
	}

	public bool Remove(TKey JJHIEGJDPCP)
	{
		if (PBMBEPMMFLJ.TryGetValue(JJHIEGJDPCP, out var value))
		{
			PBMBEPMMFLJ.Remove(JJHIEGJDPCP);
			EALMAOLEMPB.Remove(new global::EPBMDMDBJPH<TKey, TValue>(JJHIEGJDPCP, value));
			return true;
		}
		return false;
	}

	public bool Contains(object JJHIEGJDPCP)
	{
		if (JJHIEGJDPCP is TKey val)
		{
			return Contains(val);
		}
		return false;
	}

	public BNCEPBILNNN(IEqualityComparer<TKey> JJEBDHHFPMK)
	{
		PBMBEPMMFLJ = new Dictionary<TKey, TValue>(JJEBDHHFPMK);
		EALMAOLEMPB = new List<global::EPBMDMDBJPH<TKey, TValue>>();
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> OIAPNLFMIFI)
	{
		if (PBMBEPMMFLJ.TryGetValue(OIAPNLFMIFI.Key, out var value))
		{
			return EqualityComparer<TValue>.Default.Equals(value, OIAPNLFMIFI.Value);
		}
		return false;
	}

	public void CopyTo(Array GNCIPBELLEF, int JFDBEBMJNEE)
	{
		int count = PLOJGEPEHHL;
		if (GNCIPBELLEF == null)
		{
			throw new ArgumentNullException("array");
		}
		if (1 != GNCIPBELLEF.Rank || GNCIPBELLEF.GetLowerBound(0) != 0)
		{
			throw new ArgumentException("The array is not an SZArray", "array");
		}
		if (0 > JFDBEBMJNEE)
		{
			throw new ArgumentOutOfRangeException("index", "The index cannot be less than zero.");
		}
		if (GNCIPBELLEF.Length <= JFDBEBMJNEE)
		{
			throw new ArgumentOutOfRangeException("index", "The index cannot be greater than the length of the array.");
		}
		if (count > GNCIPBELLEF.Length + JFDBEBMJNEE)
		{
			throw new ArgumentException("The array is not big enough to hold the collection entries.", "array");
		}
		for (int i = 0; i < count; i++)
		{
			((IList)GNCIPBELLEF).set_Item(i + JFDBEBMJNEE, (object)EALMAOLEMPB.get_Item(i).DNKINNAGKKE);
		}
	}

	public BNCEPBILNNN(IEnumerable<KeyValuePair<TKey, TValue>> OLHOLPKHIEI)
	{
		PBMBEPMMFLJ = new Dictionary<TKey, TValue>();
		EALMAOLEMPB = new List<global::EPBMDMDBJPH<TKey, TValue>>();
		PDLKLNGLBPE(OLHOLPKHIEI);
	}

	public BNCEPBILNNN(int HGBFLAPDKOG, IEqualityComparer<TKey> JJEBDHHFPMK)
	{
		PBMBEPMMFLJ = new Dictionary<TKey, TValue>(HGBFLAPDKOG, JJEBDHHFPMK);
		EALMAOLEMPB = new List<global::EPBMDMDBJPH<TKey, TValue>>(HGBFLAPDKOG);
	}

	public BNCEPBILNNN(IEnumerable<KeyValuePair<TKey, TValue>> OLHOLPKHIEI, IEqualityComparer<TKey> JJEBDHHFPMK)
	{
		PBMBEPMMFLJ = new Dictionary<TKey, TValue>(JJEBDHHFPMK);
		EALMAOLEMPB = new List<global::EPBMDMDBJPH<TKey, TValue>>();
		PDLKLNGLBPE(OLHOLPKHIEI);
	}

	void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> OIAPNLFMIFI)
	{
		PBMBEPMMFLJ.Add(OIAPNLFMIFI.Key, OIAPNLFMIFI.Value);
		EALMAOLEMPB.Add(new global::EPBMDMDBJPH<TKey, TValue>(OIAPNLFMIFI.Key, OIAPNLFMIFI.Value));
	}

	public void CGELKGCFOLG(int JFDBEBMJNEE, TValue IMBDBDFDNLH)
	{
		TKey oMLJOLDNBOE = EALMAOLEMPB.get_Item(JFDBEBMJNEE).OMLJOLDNBOE;
		EALMAOLEMPB.set_Item(JFDBEBMJNEE, new global::EPBMDMDBJPH<TKey, TValue>(oMLJOLDNBOE, IMBDBDFDNLH));
		PBMBEPMMFLJ.set_Item(oMLJOLDNBOE, IMBDBDFDNLH);
	}

	public BNCEPBILNNN()
	{
		PBMBEPMMFLJ = new Dictionary<TKey, TValue>();
		EALMAOLEMPB = new List<global::EPBMDMDBJPH<TKey, TValue>>();
	}

	public void Remove(object JJHIEGJDPCP)
	{
		if (JJHIEGJDPCP is TKey jJHIEGJDPCP)
		{
			Remove(jJHIEGJDPCP);
		}
	}

	internal List<global::EPBMDMDBJPH<TKey, TValue>>.Enumerator IIKNCLOHEHD()
	{
		return EALMAOLEMPB.GetEnumerator();
	}

	IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
	{
		//IL_0004: Invalid comparison between Unknown and Obj
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((object)/*Error near IL_0002: ldarg 1 (out-of-bounds)*/ != null)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (uint)/*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0007: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
	}

	public bool ContainsKey(TKey JJHIEGJDPCP)
	{
		return PBMBEPMMFLJ.ContainsKey(JJHIEGJDPCP);
	}

	private void PDLKLNGLBPE(IEnumerable<KeyValuePair<TKey, TValue>> OLHOLPKHIEI)
	{
		foreach (KeyValuePair<TKey, TValue> item in OLHOLPKHIEI)
		{
			PBMBEPMMFLJ.Add(item.Key, item.Value);
			EALMAOLEMPB.Add(new global::EPBMDMDBJPH<TKey, TValue>(item.Key, item.Value));
		}
	}

	void IList<KeyValuePair<TKey, TValue>>.Insert(int JFDBEBMJNEE, KeyValuePair<TKey, TValue> OIAPNLFMIFI)
	{
		PBMBEPMMFLJ.Add(OIAPNLFMIFI.Key, OIAPNLFMIFI.Value);
		EALMAOLEMPB.Insert(JFDBEBMJNEE, new global::EPBMDMDBJPH<TKey, TValue>(OIAPNLFMIFI.Key, OIAPNLFMIFI.Value));
	}

	public BNCEPBILNNN(int HGBFLAPDKOG)
	{
		PBMBEPMMFLJ = new Dictionary<TKey, TValue>(HGBFLAPDKOG);
		EALMAOLEMPB = new List<global::EPBMDMDBJPH<TKey, TValue>>(HGBFLAPDKOG);
	}

	public bool TryGetValue(TKey JJHIEGJDPCP, out TValue IMBDBDFDNLH)
	{
		return PBMBEPMMFLJ.TryGetValue(JJHIEGJDPCP, out IMBDBDFDNLH);
	}

	public void Add(object JJHIEGJDPCP, object IMBDBDFDNLH)
	{
		if (JJHIEGJDPCP is TKey jJHIEGJDPCP && IMBDBDFDNLH is TValue iMBDBDFDNLH)
		{
			Add(jJHIEGJDPCP, iMBDBDFDNLH);
		}
	}

	int IList<KeyValuePair<TKey, TValue>>.IndexOf(KeyValuePair<TKey, TValue> OIAPNLFMIFI)
	{
		return EALMAOLEMPB.IndexOf(new global::EPBMDMDBJPH<TKey, TValue>(OIAPNLFMIFI.Key, OIAPNLFMIFI.Value));
	}

	public OKOALALABEE GGGLCIHLBOA()
	{
		return new OKOALALABEE(this);
	}

	public void Add(TKey JJHIEGJDPCP, TValue IMBDBDFDNLH)
	{
		PBMBEPMMFLJ.Add(JJHIEGJDPCP, IMBDBDFDNLH);
		EALMAOLEMPB.Add(new global::EPBMDMDBJPH<TKey, TValue>(JJHIEGJDPCP, IMBDBDFDNLH));
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return PBMBEPMMFLJ.GetEnumerator();
	}

	public void LANOHJBHLHJ(int JFDBEBMJNEE, TKey JJHIEGJDPCP, TValue IMBDBDFDNLH)
	{
		PBMBEPMMFLJ.Add(JJHIEGJDPCP, IMBDBDFDNLH);
		EALMAOLEMPB.Insert(JFDBEBMJNEE, new global::EPBMDMDBJPH<TKey, TValue>(JJHIEGJDPCP, IMBDBDFDNLH));
	}

	public void Clear()
	{
		PBMBEPMMFLJ.Clear();
		EALMAOLEMPB.Clear();
	}

	public void RemoveAt(int JFDBEBMJNEE)
	{
		TKey oMLJOLDNBOE = EALMAOLEMPB.get_Item(JFDBEBMJNEE).OMLJOLDNBOE;
		PBMBEPMMFLJ.Remove(oMLJOLDNBOE);
		EALMAOLEMPB.RemoveAt(JFDBEBMJNEE);
	}

	public TValue KAHJNIKAIKE(int JFDBEBMJNEE)
	{
		return EALMAOLEMPB.get_Item(JFDBEBMJNEE).DNKINNAGKKE;
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] GNCIPBELLEF, int DAAGIBFCMMN)
	{
		if (GNCIPBELLEF == null)
		{
			throw new ArgumentNullException("array");
		}
		if (DAAGIBFCMMN < 0)
		{
			throw new ArgumentOutOfRangeException("arrayIndex");
		}
		if (GNCIPBELLEF.Length - DAAGIBFCMMN < EALMAOLEMPB.Count)
		{
			throw new ArgumentException("The number of elements in the source ICollection<T> is greater than the available space from arrayIndex to the end of the destination array.");
		}
		for (int i = 0; i < EALMAOLEMPB.Count; i++)
		{
			global::EPBMDMDBJPH<TKey, TValue> ePBMDMDBJPH = EALMAOLEMPB.get_Item(i);
			GNCIPBELLEF[DAAGIBFCMMN + i] = new KeyValuePair<TKey, TValue>(ePBMDMDBJPH.OMLJOLDNBOE, ePBMDMDBJPH.DNKINNAGKKE);
		}
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> OIAPNLFMIFI)
	{
		if (PBMBEPMMFLJ.TryGetValue(OIAPNLFMIFI.Key, out var value) && EqualityComparer<TValue>.Default.Equals(value, OIAPNLFMIFI.Value))
		{
			PBMBEPMMFLJ.Remove(OIAPNLFMIFI.Key);
			return EALMAOLEMPB.Remove(new global::EPBMDMDBJPH<TKey, TValue>(OIAPNLFMIFI.Key, OIAPNLFMIFI.Value));
		}
		return false;
	}
}
