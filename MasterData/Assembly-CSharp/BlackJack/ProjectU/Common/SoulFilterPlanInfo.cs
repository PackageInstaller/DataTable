using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SoulFilterPlanInfo
{
	[CompilerGenerated]
	private string _0024BtA;

	public List<int> NameIds = new List<int>();

	public Dictionary<uint, byte> FilterInfos = new Dictionary<uint, byte>();

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024BtA;
		}
		[CompilerGenerated]
		set
		{
			_0024BtA = value;
		}
	}
}
