using System.Collections.Generic;

internal sealed class CBAJAHIJCKN
{
	internal const int OILOEBEBFEC = 8;

	internal const int OIONPMGFGGK = 512;

	private readonly Dictionary<(string Stage, string Name, long Target, long Player, long Epoch), (string Value, long Sequence)> BJFADKFHDDO = new Dictionary<(string, string, long, long, long), (string, long)>();

	internal void NIJCKENBIHJ()
	{
		BJFADKFHDDO.Clear();
	}

	internal long JICBBPKPFFC((string Stage, string Name, long Target, long Player, long Epoch) JJHIEGJDPCP, string IMBDBDFDNLH)
	{
		if (!BJFADKFHDDO.TryGetValue(JJHIEGJDPCP, out (string, long) value) || !(value.Item1 == IMBDBDFDNLH))
		{
			return 0L;
		}
		return value.Item2;
	}

	internal void CGAAIDPJBGO((string Stage, string Name, long Target, long Player, long Epoch) JJHIEGJDPCP, string IMBDBDFDNLH, long CKGCAOMHEGM)
	{
		if (CKGCAOMHEGM > 0)
		{
			if (BJFADKFHDDO.Count >= 512 && !BJFADKFHDDO.ContainsKey(JJHIEGJDPCP))
			{
				BJFADKFHDDO.Clear();
			}
			BJFADKFHDDO.set_Item(JJHIEGJDPCP, (IMBDBDFDNLH, CKGCAOMHEGM));
		}
	}
}
