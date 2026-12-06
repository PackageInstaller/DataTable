using System.Collections.Generic;

public class NIIFNJBPFGG<T> where T : class, new()
{
	private Stack<T> JEKBCECGHJP = new Stack<T>();

	private int NNCCABNHDEN;

	private int MMKBGIHLOHM;

	public T JCOAMEFCCJG(bool CKGILCJBPBF = true)
	{
		if (JEKBCECGHJP.Count > 0)
		{
			T val = JEKBCECGHJP.Pop();
			if (val == null && CKGILCJBPBF)
			{
				val = new T();
			}
			MMKBGIHLOHM++;
			return val;
		}
		if (CKGILCJBPBF)
		{
			T result = new T();
			MMKBGIHLOHM++;
			return result;
		}
		return null;
	}

	public NIIFNJBPFGG(int NNCCABNHDEN)
	{
		this.NNCCABNHDEN = NNCCABNHDEN;
		for (int i = 0; i < this.NNCCABNHDEN; i++)
		{
			JEKBCECGHJP.Push(new T());
		}
	}

	public bool HCCMAMLINFC(T BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ == null)
		{
			return false;
		}
		MMKBGIHLOHM--;
		if (JEKBCECGHJP.Count >= NNCCABNHDEN && NNCCABNHDEN > 0)
		{
			BPNAMLNEDMJ = null;
			return false;
		}
		JEKBCECGHJP.Push(BPNAMLNEDMJ);
		return true;
	}
}
