using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FengShenTrainingExecInstructionInfo
{
	[CompilerGenerated]
	private int _0024PfA;

	[CompilerGenerated]
	private int _0024qfA;

	[CompilerGenerated]
	private bool _0024QfA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024PfA;
		}
		[CompilerGenerated]
		set
		{
			_0024PfA = value;
		}
	}

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return _0024qfA;
		}
		[CompilerGenerated]
		set
		{
			_0024qfA = value;
		}
	}

	public bool IsTrainingEvent
	{
		[CompilerGenerated]
		get
		{
			return _0024QfA;
		}
		[CompilerGenerated]
		set
		{
			_0024QfA = value;
		}
	}

	public ConfigDataFengShenTrainingInstructionInfo _0024cHb()
	{
		return ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(Id);
	}
}
