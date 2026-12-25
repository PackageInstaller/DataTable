using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FengShenTrainingExecInstructionInfo
{
	[CompilerGenerated]
	private int _0024KFA;

	[CompilerGenerated]
	private int _0024lFA;

	[CompilerGenerated]
	private bool _0024LFA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024KFA;
		}
		[CompilerGenerated]
		set
		{
			_0024KFA = value;
		}
	}

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return _0024lFA;
		}
		[CompilerGenerated]
		set
		{
			_0024lFA = value;
		}
	}

	public bool IsTrainingEvent
	{
		[CompilerGenerated]
		get
		{
			return _0024LFA;
		}
		[CompilerGenerated]
		set
		{
			_0024LFA = value;
		}
	}

	public ConfigDataFengShenTrainingInstructionInfo _0024Kib()
	{
		return ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(Id);
	}
}
