using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateChooseGridInfo : TearlessGateGridInfo
{
	[CompilerGenerated]
	private int _0024GuA;

	public int ChosenIdx
	{
		[CompilerGenerated]
		get
		{
			return _0024GuA;
		}
		[CompilerGenerated]
		set
		{
			_0024GuA = value;
		}
	}
}
