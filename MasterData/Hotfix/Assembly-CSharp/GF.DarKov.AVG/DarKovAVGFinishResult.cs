using System;

namespace GF.DarKov.AVG;

[Serializable]
public sealed class DarKovAVGFinishResult
{
	public JOLFJKEJHFD Reason;

	public string PlotId;

	public string Error;

	public CFIGJCCHPIM InterruptReason;

	public DarKovAVGFinishResult(JOLFJKEJHFD MOCNOCHBIGD, string BHOGADKFOCF, string PGJKIKKCAPJ = "", CFIGJCCHPIM BLHBIODBDMD = CFIGJCCHPIM.None)
	{
		Reason = MOCNOCHBIGD;
		PlotId = BHOGADKFOCF ?? string.Empty;
		Error = PGJKIKKCAPJ ?? string.Empty;
		InterruptReason = BLHBIODBDMD;
	}
}
