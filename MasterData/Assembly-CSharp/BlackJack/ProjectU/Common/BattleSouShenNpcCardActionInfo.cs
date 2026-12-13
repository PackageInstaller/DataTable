using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleSouShenNpcCardActionInfo
{
	[CompilerGenerated]
	private int _0024WQ;

	[CompilerGenerated]
	private bool _0024xQ;

	public ConfigDataSouShenBattlePlayerCardActionInfo Conf;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024WQ;
		}
		[CompilerGenerated]
		private set
		{
			_0024WQ = value;
		}
	}

	public bool Triggered
	{
		[CompilerGenerated]
		get
		{
			return _0024xQ;
		}
		[CompilerGenerated]
		set
		{
			_0024xQ = value;
		}
	}

	public BattleSouShenNpcCardActionInfo(int _1)
	{
		Id = _1;
		Conf = ConfigDataLoader.Instance.GetConfigDataSouShenBattlePlayerCardActionInfo(_1);
	}

	public SouShenBattlePlayerCardActionType _0024qKA()
	{
		return Conf.ActionType;
	}
}
