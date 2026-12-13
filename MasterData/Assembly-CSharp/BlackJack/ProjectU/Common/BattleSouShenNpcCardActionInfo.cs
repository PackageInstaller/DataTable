using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleSouShenNpcCardActionInfo
{
	[CompilerGenerated]
	private int _0024SQ;

	[CompilerGenerated]
	private bool _0024tQ;

	public ConfigDataSouShenBattlePlayerCardActionInfo Conf;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024SQ;
		}
		[CompilerGenerated]
		private set
		{
			_0024SQ = value;
		}
	}

	public bool Triggered
	{
		[CompilerGenerated]
		get
		{
			return _0024tQ;
		}
		[CompilerGenerated]
		set
		{
			_0024tQ = value;
		}
	}

	public BattleSouShenNpcCardActionInfo(int _1)
	{
		Id = _1;
		Conf = ConfigDataLoader.Instance.GetConfigDataSouShenBattlePlayerCardActionInfo(_1);
	}

	public SouShenBattlePlayerCardActionType _0024LKA()
	{
		return Conf.ActionType;
	}
}
