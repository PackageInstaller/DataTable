using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class FDBLBEFFIAP<T, T1> where T : class where T1 : IComparer<T>, new()
{
	[CompilerGenerated]
	private List<T> PIMCPNNCOID__BackingField;

	public T1 NGPEIPDJFHH;

	public List<T> FJCKKPPFOEF
	{
		[CompilerGenerated]
		get
		{
			return PIMCPNNCOID__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PIMCPNNCOID__BackingField = value;
		}
	}

	public int PLOJGEPEHHL => FJCKKPPFOEF.Count;

	public bool IFJABGMAMOB(T OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return false;
		}
		return FJCKKPPFOEF.Contains(OIAPNLFMIFI);
	}

	public void BPHECINOEEH(T OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null)
		{
			FJCKKPPFOEF.Remove(OIAPNLFMIFI);
			FJCKKPPFOEF.Sort(NGPEIPDJFHH);
		}
	}

	public void LDLOOKIHCMO(T OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null)
		{
			FJCKKPPFOEF.Add(OIAPNLFMIFI);
			FJCKKPPFOEF.Sort(NGPEIPDJFHH);
		}
	}

	public void NIJCKENBIHJ()
	{
		BOOANDLFHCI();
		FJCKKPPFOEF.Clear();
	}

	public virtual void BOOANDLFHCI()
	{
	}

	public FDBLBEFFIAP(int HGBFLAPDKOG)
	{
		FJCKKPPFOEF = new List<T>(HGBFLAPDKOG);
		NGPEIPDJFHH = new T1();
	}
}
