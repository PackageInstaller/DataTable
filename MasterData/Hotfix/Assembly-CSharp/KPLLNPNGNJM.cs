using System;
using System.Collections.Generic;

public class KPLLNPNGNJM<T, TId, TValue> where T : global::KMOMHLFNBFB<TId, TValue> where TId : IComparable<TId> where TValue : IComparable<TValue>
{
	private int ILOOFFKPLAL;

	private List<T> BBDDJFOGABC = new List<T>();

	private Dictionary<TId, T> LONPKIPOFEB = new Dictionary<TId, T>();

	public int AOOCDKBNGED => BBDDJFOGABC.Count;

	public int BFJGBLPAOOO => ILOOFFKPLAL;

	public int EHJGHLOHAAP(TId IHCHOJFOAAJ)
	{
		if (LONPKIPOFEB.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value.IILPPJKCLIO;
		}
		return 0;
	}

	public T NIKJICMONLP(int LLHOLOLDGHL)
	{
		if (LLHOLOLDGHL <= 0 || LLHOLOLDGHL > BBDDJFOGABC.Count)
		{
			return default;
		}
		return BBDDJFOGABC.get_Item(LLHOLOLDGHL - 1);
	}

	private void HAEFDILFEJK()
	{
		while (BBDDJFOGABC.Count > ILOOFFKPLAL)
		{
			LONPKIPOFEB.Remove(BBDDJFOGABC.get_Item(ILOOFFKPLAL).BJHIGAPDGBP);
			BBDDJFOGABC.RemoveAt(ILOOFFKPLAL);
		}
	}

	public T PBGCOFCOABG(TId IHCHOJFOAAJ)
	{
		if (LONPKIPOFEB.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		return default;
	}

	public void DGNLHCAMELL(T DMLAAAJAFLL)
	{
		if (ILOOFFKPLAL <= 0)
		{
			return;
		}
		if (LONPKIPOFEB.TryGetValue(DMLAAAJAFLL.BJHIGAPDGBP, out var value))
		{
			int iMBDBDFDNLH = value.IILPPJKCLIO;
			DMLAAAJAFLL.IILPPJKCLIO = iMBDBDFDNLH;
			LONPKIPOFEB.set_Item(DMLAAAJAFLL.BJHIGAPDGBP, DMLAAAJAFLL);
			BBDDJFOGABC.set_Item(DMLAAAJAFLL.IILPPJKCLIO - 1, DMLAAAJAFLL);
		}
		else
		{
			if (ILOOFFKPLAL <= AOOCDKBNGED && DMLAAAJAFLL.ADFLCMPNINC.CompareTo(BBDDJFOGABC.get_Item(AOOCDKBNGED - 1).ADFLCMPNINC) < 0)
			{
				return;
			}
			int iMBDBDFDNLH2 = BBDDJFOGABC.Count + 1;
			DMLAAAJAFLL.IILPPJKCLIO = iMBDBDFDNLH2;
			LONPKIPOFEB.Add(DMLAAAJAFLL.BJHIGAPDGBP, DMLAAAJAFLL);
			BBDDJFOGABC.Add(DMLAAAJAFLL);
		}
		int jFDBEBMJNEE = DMLAAAJAFLL.IILPPJKCLIO - 1;
		OAINPHEGLEO(jFDBEBMJNEE);
		HAEFDILFEJK();
	}

	public void NIJCKENBIHJ()
	{
		BBDDJFOGABC.Clear();
		LONPKIPOFEB.Clear();
	}

	public void DAOJPPHNMNE(TId IHCHOJFOAAJ)
	{
		if (LONPKIPOFEB.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			int num = value.IILPPJKCLIO - 1;
			BBDDJFOGABC.RemoveAt(num);
			LONPKIPOFEB.Remove(IHCHOJFOAAJ);
			for (int i = num; i < BBDDJFOGABC.Count; i++)
			{
				T value2 = BBDDJFOGABC.get_Item(i);
				value2.IILPPJKCLIO = i + 1;
				BBDDJFOGABC.set_Item(i, value2);
			}
		}
	}

	private void KAMCOOFAEHN(int JFDBEBMJNEE)
	{
		T value = BBDDJFOGABC.get_Item(JFDBEBMJNEE);
		while (JFDBEBMJNEE > 0)
		{
			int num = JFDBEBMJNEE - 1;
			T value2 = BBDDJFOGABC.get_Item(num);
			if (value.ADFLCMPNINC.CompareTo(value2.ADFLCMPNINC) <= 0)
			{
				break;
			}
			value.IILPPJKCLIO = num + 1;
			value2.IILPPJKCLIO = JFDBEBMJNEE + 1;
			BBDDJFOGABC.set_Item(JFDBEBMJNEE, value2);
			BBDDJFOGABC.set_Item(num, value);
			JFDBEBMJNEE = num;
		}
	}

	public void MJFFLOGDFGD(int CCFNJIAIHMB)
	{
		ILOOFFKPLAL = CCFNJIAIHMB;
		HAEFDILFEJK();
	}

	private void OAINPHEGLEO(int JFDBEBMJNEE)
	{
		T val = BBDDJFOGABC.get_Item(JFDBEBMJNEE);
		if (JFDBEBMJNEE <= 0)
		{
			INLDPIMLDED(JFDBEBMJNEE);
		}
		else if (JFDBEBMJNEE >= BBDDJFOGABC.Count - 1)
		{
			KAMCOOFAEHN(JFDBEBMJNEE);
		}
		else if (val.ADFLCMPNINC.CompareTo(BBDDJFOGABC.get_Item(JFDBEBMJNEE - 1).ADFLCMPNINC) > 0)
		{
			KAMCOOFAEHN(JFDBEBMJNEE);
		}
		else if (val.ADFLCMPNINC.CompareTo(BBDDJFOGABC.get_Item(JFDBEBMJNEE + 1).ADFLCMPNINC) < 0)
		{
			INLDPIMLDED(JFDBEBMJNEE);
		}
	}

	private void INLDPIMLDED(int JFDBEBMJNEE)
	{
		T value = BBDDJFOGABC.get_Item(JFDBEBMJNEE);
		while (JFDBEBMJNEE < BBDDJFOGABC.Count - 1)
		{
			int num = JFDBEBMJNEE + 1;
			T value2 = BBDDJFOGABC.get_Item(num);
			if (value.ADFLCMPNINC.CompareTo(value2.ADFLCMPNINC) >= 0)
			{
				break;
			}
			value.IILPPJKCLIO = num + 1;
			value2.IILPPJKCLIO = JFDBEBMJNEE + 1;
			BBDDJFOGABC.set_Item(JFDBEBMJNEE, value2);
			BBDDJFOGABC.set_Item(num, value);
			JFDBEBMJNEE = num;
		}
	}
}
