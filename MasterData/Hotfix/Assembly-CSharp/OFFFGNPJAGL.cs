using System.Collections.Generic;

public class OFFFGNPJAGL
{
	protected Dictionary<string, int> DMLAAAJAFLL = new Dictionary<string, int>();

	public Dictionary<string, int> MDOEPDEILIN => DMLAAAJAFLL;

	public string BLFEEBACAFL
	{
		get
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	public bool LHEMLGHEDHP(string GCIJEDLMMLL, int GJDMACJFPDD)
	{
		if (DMLAAAJAFLL.TryGetValue(GCIJEDLMMLL, out var value) && GJDMACJFPDD <= value)
		{
			return true;
		}
		return false;
	}

	public void GHCBKCABENG(string GCIJEDLMMLL, int LHKIBIICEFP)
	{
		if (DMLAAAJAFLL.TryGetValue(GCIJEDLMMLL, out var value))
		{
			if (value < LHKIBIICEFP)
			{
				DMLAAAJAFLL.set_Item(GCIJEDLMMLL, LHKIBIICEFP);
			}
		}
		else
		{
			DMLAAAJAFLL.Add(GCIJEDLMMLL, LHKIBIICEFP);
		}
	}
}
