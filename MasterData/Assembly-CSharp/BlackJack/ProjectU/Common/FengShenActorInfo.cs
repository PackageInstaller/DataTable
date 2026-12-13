using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FengShenActorInfo
{
	[CompilerGenerated]
	private int _0024TfA;

	public List<int> Skills = new List<int>();

	public List<int> PassiveSkills = new List<int>();

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024TfA;
		}
		[CompilerGenerated]
		set
		{
			_0024TfA = value;
		}
	}
}
