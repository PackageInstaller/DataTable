using System;
using LitJson;

public sealed class JDMLKMOMHNP : GKDENDBBCFE
{
	private readonly Func<IServiceProvider, JsonData, KJACHEJHFFE> FMGFKFCNEGN;

	public KJACHEJHFFE CPHAJOBJLKL(IServiceProvider HPAFDLBKJEA, JsonData EANBKMBGOBJ)
	{
		return FMGFKFCNEGN(HPAFDLBKJEA, EANBKMBGOBJ);
	}

	public JDMLKMOMHNP(Func<IServiceProvider, JsonData, KJACHEJHFFE> LGAKHOFBHKD)
	{
		FMGFKFCNEGN = LGAKHOFBHKD ?? throw new ArgumentNullException("create");
	}
}
