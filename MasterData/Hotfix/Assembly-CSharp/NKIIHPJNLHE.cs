using System.Collections.Generic;

public class NKIIHPJNLHE<T> where T : FGICJGNGFLB
{
	private Queue<T> EDDPMINEOAP = new Queue<T>();

	private HashSet<T> BGAGAHMNMIP = new HashSet<T>();

	public int PLOJGEPEHHL => EDDPMINEOAP.Count;

	public void KGCAKNEOCGF(T AANCOLACKNB)
	{
		if (!BGAGAHMNMIP.Contains(AANCOLACKNB))
		{
			EDDPMINEOAP.Enqueue(AANCOLACKNB);
			BGAGAHMNMIP.Add(AANCOLACKNB);
		}
	}

	public T KMDEGGEEDPL()
	{
		T val = EDDPMINEOAP.Dequeue();
		if (val != null)
		{
			BGAGAHMNMIP.Remove(val);
		}
		return val;
	}
}
