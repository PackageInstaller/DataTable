using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleSouShenNpcCardActionInfo
{
	[CompilerGenerated]
	private int _0024Gr;

	[CompilerGenerated]
	private bool _0024hr;

	public ConfigDataSouShenBattlePlayerCardActionInfo Conf;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024Gr;
		}
		[CompilerGenerated]
		private set
		{
			_0024Gr = value;
		}
	}

	public bool Triggered
	{
		[CompilerGenerated]
		get
		{
			return _0024hr;
		}
		[CompilerGenerated]
		set
		{
			_0024hr = value;
		}
	}

	public BattleSouShenNpcCardActionInfo(int p1)
	{
		Id = p1;
		Conf = ConfigDataLoader.Instance.GetConfigDataSouShenBattlePlayerCardActionInfo(p1);
	}

	public SouShenBattlePlayerCardActionType _0024glA()
	{
		return Conf.ActionType;
	}
}
