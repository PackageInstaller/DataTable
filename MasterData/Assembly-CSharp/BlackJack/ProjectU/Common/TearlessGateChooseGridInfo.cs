using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateChooseGridInfo : TearlessGateGridInfo
{
	[CompilerGenerated]
	private int _0024NTA;

	public int ChosenIdx
	{
		[CompilerGenerated]
		get
		{
			return _0024NTA;
		}
		[CompilerGenerated]
		set
		{
			_0024NTA = value;
		}
	}
}
