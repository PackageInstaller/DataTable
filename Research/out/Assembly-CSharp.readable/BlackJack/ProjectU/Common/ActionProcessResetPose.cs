using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessResetPose : ActionProcess
{
	[CompilerGenerated]
	private Grid2D _0024oW;

	public Grid2D Location
	{
		[CompilerGenerated]
		get
		{
			return _0024oW;
		}
		[CompilerGenerated]
		set
		{
			_0024oW = value;
		}
	}

	public ActionProcessResetPose(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ResetPose;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, loc:{Location}";
	}
}
