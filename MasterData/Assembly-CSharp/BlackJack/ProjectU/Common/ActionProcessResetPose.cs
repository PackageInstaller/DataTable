using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessResetPose : ActionProcess
{
	[CompilerGenerated]
	private Grid2D _0024Xw;

	public Grid2D Location
	{
		[CompilerGenerated]
		get
		{
			return _0024Xw;
		}
		[CompilerGenerated]
		set
		{
			_0024Xw = value;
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
