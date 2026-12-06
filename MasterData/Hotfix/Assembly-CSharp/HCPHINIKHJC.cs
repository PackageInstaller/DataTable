using System.Collections.Generic;

internal sealed class HCPHINIKHJC<T>
{
	public readonly HashSet<T> OLDCFFCHHMK = new HashSet<T>();

	private readonly HashSet<T> LKJKEMOBAAG = new HashSet<T>();

	private readonly HashSet<T> DGLHCCLHGCM = new HashSet<T>();

	public void NIJCKENBIHJ()
	{
		OLDCFFCHHMK.Clear();
		LKJKEMOBAAG.Clear();
		DGLHCCLHGCM.Clear();
	}

	public bool KHHAIAPMDAF(List<T> DIAJGPNDGOE)
	{
		bool result = LKJKEMOBAAG.Count > 0 || DGLHCCLHGCM.Count > 0;
		foreach (T item in LKJKEMOBAAG)
		{
			OLDCFFCHHMK.Add(item);
		}
		DIAJGPNDGOE?.Clear();
		foreach (T item2 in DGLHCCLHGCM)
		{
			OLDCFFCHHMK.Remove(item2);
			DIAJGPNDGOE?.Add(item2);
		}
		LKJKEMOBAAG.Clear();
		DGLHCCLHGCM.Clear();
		return result;
	}

	public void BPHECINOEEH(T OIAPNLFMIFI)
	{
		DGLHCCLHGCM.Add(OIAPNLFMIFI);
	}

	public void LDLOOKIHCMO(T OIAPNLFMIFI)
	{
		LKJKEMOBAAG.Add(OIAPNLFMIFI);
	}
}
