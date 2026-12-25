using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessMetamorphosis : ActionProcess
{
	[CompilerGenerated]
	private int _0024NW;

	public int Morph
	{
		[CompilerGenerated]
		get
		{
			return _0024NW;
		}
		[CompilerGenerated]
		set
		{
			_0024NW = value;
		}
	}

	public ActionProcessMetamorphosis(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_Metamorphosis;
	}
}
