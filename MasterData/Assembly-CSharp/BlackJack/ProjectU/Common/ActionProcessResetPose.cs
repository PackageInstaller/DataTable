using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessResetPose : ActionProcess
{
	[CompilerGenerated]
	private Grid2D _0024Uw;

	public Grid2D Location
	{
		[CompilerGenerated]
		get
		{
			return _0024Uw;
		}
		[CompilerGenerated]
		set
		{
			_0024Uw = value;
		}
	}

	public ActionProcessResetPose(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ResetPose;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, loc:{Location}";
	}
}
