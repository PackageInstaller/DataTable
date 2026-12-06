using System.Collections.Generic;

public class APBHBPKEDNI
{
	private List<uint> IMPBLLDDMKO;

	private List<uint> MLFFFNDBDEP;

	public IReadOnlyList<uint> ABPBBBMJECH => IMPBLLDDMKO;

	public IReadOnlyList<uint> LGPDNLMAFJA => MLFFFNDBDEP;

	public APBHBPKEDNI(IReadOnlyList<uint> EFOKJOIOGJI, IReadOnlyList<uint> EFCBAFGHNNN)
	{
		IMPBLLDDMKO = new List<uint>();
		MLFFFNDBDEP = new List<uint>();
		if (EFOKJOIOGJI != null)
		{
			IMPBLLDDMKO.AddRange(EFOKJOIOGJI);
		}
		if (EFCBAFGHNNN != null)
		{
			MLFFFNDBDEP.AddRange(EFCBAFGHNNN);
		}
	}

	public void OHAEKLMFKCA(List<uint> DNBGBAGEJLG)
	{
		foreach (uint item in IMPBLLDDMKO)
		{
			DNBGBAGEJLG.Add(item);
		}
		foreach (uint item2 in MLFFFNDBDEP)
		{
			DNBGBAGEJLG.Add(item2);
		}
	}
}
