using System.Collections;
using System.Collections.Generic;

public class PECFOALDFCB<TKey, TValue> : IDictionaryEnumerator, IEnumerator
{
	private readonly IEnumerator<KeyValuePair<TKey, TValue>> NAKAJGEGJLN;

	public object CPBCCELOMJJ => NAKAJGEGJLN.Current;

	public DictionaryEntry GGHLAMLOCNK => new DictionaryEntry(NAKAJGEGJLN.Current.Key, NAKAJGEGJLN.Current.Value);

	public object OMLJOLDNBOE => NAKAJGEGJLN.Current.Key;

	public object DNKINNAGKKE => NAKAJGEGJLN.Current.Value;

	public PECFOALDFCB(IEnumerable<KeyValuePair<TKey, TValue>> OLHOLPKHIEI)
	{
		NAKAJGEGJLN = OLHOLPKHIEI.GetEnumerator();
	}

	public bool MoveNext()
	{
		return NAKAJGEGJLN.MoveNext();
	}

	public void Reset()
	{
		NAKAJGEGJLN.Reset();
	}
}
