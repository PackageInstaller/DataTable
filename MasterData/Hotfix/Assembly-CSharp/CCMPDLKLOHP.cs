using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

[DefaultMember("Item")]
public class CCMPDLKLOHP<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	private T[] DMLAAAJAFLL = new T[16];

	private int CCFNJIAIHMB;

	public int PLOJGEPEHHL => CCFNJIAIHMB;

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
	public T get_Item(int JFDBEBMJNEE)
	{
		return DMLAAAJAFLL[JFDBEBMJNEE];
	}

	public void set_Item(int JFDBEBMJNEE, T IMBDBDFDNLH)
	{
		DMLAAAJAFLL[JFDBEBMJNEE] = value;
	}

	public T[] MDOEPDEILIN => DMLAAAJAFLL;

	public void MGHPALGAPKG()
	{
		int num = 0;
		int num2 = CCFNJIAIHMB - 1;
		while (num < num2)
		{
			T val = DMLAAAJAFLL[num];
			DMLAAAJAFLL[num++] = DMLAAAJAFLL[num2];
			DMLAAAJAFLL[num2--] = val;
		}
	}

	public void LCHJLCDMFAE(int HGBFLAPDKOG)
	{
		if (HGBFLAPDKOG >= DMLAAAJAFLL.Length)
		{
			Array.Resize(ref DMLAAAJAFLL, HGBFLAPDKOG * 2);
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(T OIAPNLFMIFI)
	{
		LCHJLCDMFAE(CCFNJIAIHMB + 1);
		DMLAAAJAFLL[CCFNJIAIHMB++] = OIAPNLFMIFI;
	}

	public IEnumerator<T> GetEnumerator()
	{
		int i = 0;
		while (i < CCFNJIAIHMB)
		{
			yield return DMLAAAJAFLL[i];
			int num = i + 1;
			i = num;
		}
	}

	public bool Contains(T OIAPNLFMIFI)
	{
		for (int i = 0; i < CCFNJIAIHMB; i++)
		{
			if (DMLAAAJAFLL[i].Equals(OIAPNLFMIFI))
			{
				return true;
			}
		}
		return false;
	}

	public bool Remove(T OIAPNLFMIFI)
	{
		bool flag = false;
		for (int i = 0; i < CCFNJIAIHMB; i++)
		{
			if (!flag && DMLAAAJAFLL[i].Equals(OIAPNLFMIFI))
			{
				flag = true;
			}
			if (flag && i < CCFNJIAIHMB - 1)
			{
				DMLAAAJAFLL[i] = DMLAAAJAFLL[i + 1];
			}
		}
		if (flag)
		{
			CCFNJIAIHMB--;
		}
		return flag;
	}

	public void Insert(int JFDBEBMJNEE, T OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE > CCFNJIAIHMB)
		{
			throw new ArgumentOutOfRangeException();
		}
		LCHJLCDMFAE(++CCFNJIAIHMB);
		for (int i = CCFNJIAIHMB - 1; i > JFDBEBMJNEE; i++)
		{
			DMLAAAJAFLL[i] = DMLAAAJAFLL[i - 1];
		}
		DMLAAAJAFLL[JFDBEBMJNEE] = OIAPNLFMIFI;
	}

	public void BFIMKEGFBBE(int CCFNJIAIHMB)
	{
		LCHJLCDMFAE(CCFNJIAIHMB);
		this.CCFNJIAIHMB = CCFNJIAIHMB;
	}

	public void CopyTo(T[] GNCIPBELLEF, int DAAGIBFCMMN)
	{
		if (GNCIPBELLEF == null)
		{
			throw new ArgumentNullException();
		}
		if (GNCIPBELLEF.Length - DAAGIBFCMMN < CCFNJIAIHMB)
		{
			throw new ArgumentException();
		}
		Array.Copy(DMLAAAJAFLL, 0, GNCIPBELLEF, DAAGIBFCMMN, CCFNJIAIHMB);
	}

	public int IndexOf(T OIAPNLFMIFI)
	{
		return Array.IndexOf(DMLAAAJAFLL, OIAPNLFMIFI);
	}

	public void Clear()
	{
		CCFNJIAIHMB = 0;
	}

	public void RemoveAt(int JFDBEBMJNEE)
	{
		for (int i = JFDBEBMJNEE; i < CCFNJIAIHMB; i++)
		{
			if (i < CCFNJIAIHMB - 1)
			{
				DMLAAAJAFLL[i] = DMLAAAJAFLL[i + 1];
			}
		}
		CCFNJIAIHMB--;
	}
}
