using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FengShenTrainingExecInstructionInfo
{
	[CompilerGenerated]
	private int _0024SfA;

	[CompilerGenerated]
	private int _0024tfA;

	[CompilerGenerated]
	private bool _0024TfA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024SfA;
		}
		[CompilerGenerated]
		set
		{
			_0024SfA = value;
		}
	}

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return _0024tfA;
		}
		[CompilerGenerated]
		set
		{
			_0024tfA = value;
		}
	}

	public bool IsTrainingEvent
	{
		[CompilerGenerated]
		get
		{
			return _0024TfA;
		}
		[CompilerGenerated]
		set
		{
			_0024TfA = value;
		}
	}

	public ConfigDataFengShenTrainingInstructionInfo _0024EHb()
	{
		return ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(Id);
	}
}
