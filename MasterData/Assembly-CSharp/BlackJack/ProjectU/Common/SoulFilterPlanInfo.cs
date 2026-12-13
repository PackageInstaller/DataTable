using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SoulFilterPlanInfo
{
	[CompilerGenerated]
	private string _0024yRA;

	public List<int> NameIds = new List<int>();

	public Dictionary<uint, byte> FilterInfos = new Dictionary<uint, byte>();

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024yRA;
		}
		[CompilerGenerated]
		set
		{
			_0024yRA = value;
		}
	}
}
