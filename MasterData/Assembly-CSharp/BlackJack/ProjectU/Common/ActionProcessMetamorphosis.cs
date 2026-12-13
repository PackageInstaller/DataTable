using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessMetamorphosis : ActionProcess
{
	[CompilerGenerated]
	private int _0024xw;

	public int Morph
	{
		[CompilerGenerated]
		get
		{
			return _0024xw;
		}
		[CompilerGenerated]
		set
		{
			_0024xw = value;
		}
	}

	public ActionProcessMetamorphosis(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_Metamorphosis;
	}
}
