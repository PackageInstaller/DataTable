using System;
using LitJson;

public sealed class BBCOJODONEI : CBMJPGFPLMM
{
	private readonly Func<IServiceProvider, JsonData, BPIGECPAGPF> FMGFKFCNEGN;

	public BPIGECPAGPF CPHAJOBJLKL(IServiceProvider HPAFDLBKJEA, JsonData EANBKMBGOBJ)
	{
		return FMGFKFCNEGN(HPAFDLBKJEA, EANBKMBGOBJ);
	}

	public BBCOJODONEI(Func<IServiceProvider, JsonData, BPIGECPAGPF> LGAKHOFBHKD)
	{
		FMGFKFCNEGN = LGAKHOFBHKD ?? throw new ArgumentNullException("create");
	}
}
