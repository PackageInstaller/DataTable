using System.Collections.Generic;

namespace CSnap.Client;

public class ComFilterL1Data
{
	public int id;

	public ulong title;

	public Dictionary<int, ComFilterL2Data> L2Datas = new Dictionary<int, ComFilterL2Data>();

	public ComFilterL1Data(int id, ulong title)
	{
		this.id = id;
		this.title = title;
	}
}
