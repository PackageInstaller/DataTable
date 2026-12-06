using System;
using Google.Protobuf;

public class EDJMHAOGPIK<TResult> : DNFPBNCFJND where TResult : IMessage
{
	private readonly Type NIBPJNFAFLJ = typeof(TResult);

	public override void JKBEFNANLKD(IMessage DKMPBDOFJNA, OOBABDMOAKP FKIIPJDABHC)
	{
		if (FKIIPJDABHC != OOBABDMOAKP.Success || DKMPBDOFJNA == null || NIBPJNFAFLJ.IsInstanceOfType(DKMPBDOFJNA))
		{
			base.JKBEFNANLKD(DKMPBDOFJNA, FKIIPJDABHC);
		}
	}
}
