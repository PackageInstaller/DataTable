using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessMetamorphosis : ActionProcess
{
	[CompilerGenerated]
	private int _0024uw;

	public int Morph
	{
		[CompilerGenerated]
		get
		{
			return _0024uw;
		}
		[CompilerGenerated]
		set
		{
			_0024uw = value;
		}
	}

	public ActionProcessMetamorphosis(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_Metamorphosis;
	}
}
