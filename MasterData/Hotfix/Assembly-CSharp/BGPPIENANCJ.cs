using System;
using System.Collections.Generic;

public class BGPPIENANCJ<T>
{
	public LinkedList<T> JPFCMHEDDEJ = new LinkedList<T>();

	public int PLOJGEPEHHL => JPFCMHEDDEJ.Count;

	public void PHCIFHAPACC(T OIAPNLFMIFI)
	{
		JPFCMHEDDEJ.AddFirst(OIAPNLFMIFI);
	}

	public T KMDEGGEEDPL()
	{
		if (JPFCMHEDDEJ.Count == 0)
		{
			throw new InvalidOperationException("Queue is empty");
		}
		T value = JPFCMHEDDEJ.First.Value;
		JPFCMHEDDEJ.RemoveFirst();
		return value;
	}

	public void JACKMCMBFEM(T OIAPNLFMIFI)
	{
		JPFCMHEDDEJ.AddLast(OIAPNLFMIFI);
	}
}
