using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouWayPointInfo
{
	[CompilerGenerated]
	private int _0024RWA;

	[CompilerGenerated]
	private int _0024sWA;

	[CompilerGenerated]
	private XiyouWayPointType _0024SWA;

	[CompilerGenerated]
	private bool _0024tWA;

	[CompilerGenerated]
	private XiyouEventInfo _0024TWA;

	public int ConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024RWA;
		}
		[CompilerGenerated]
		set
		{
			_0024RWA = value;
		}
	}

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return _0024sWA;
		}
		[CompilerGenerated]
		set
		{
			_0024sWA = value;
		}
	}

	public XiyouWayPointType Type
	{
		[CompilerGenerated]
		get
		{
			return _0024SWA;
		}
		[CompilerGenerated]
		set
		{
			_0024SWA = value;
		}
	}

	public bool IsLevelPostEventComplete
	{
		[CompilerGenerated]
		get
		{
			return _0024tWA;
		}
		[CompilerGenerated]
		set
		{
			_0024tWA = value;
		}
	}

	public XiyouEventInfo EventInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024TWA;
		}
		[CompilerGenerated]
		set
		{
			_0024TWA = value;
		}
	}
}
