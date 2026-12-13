using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRemoveTrigerCD4BufByBufId : ActorBufTriggerable
{
	protected int Mode => m_confInfo.FuncParams.get_Item(2);

	public ActorBufRemoveTrigerCD4BufByBufId(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override bool _0024UFC()
	{
		if (!base._0024UFC())
		{
			return false;
		}
		int num = _0024nr();
		if (num == 0)
		{
			return false;
		}
		foreach (ActorBufBase item in m_owner._0024uBC())
		{
			if (_0024Nr() != item._0024wK())
			{
				continue;
			}
			if (num > 0)
			{
				if (item._0024ml() > 0)
				{
					return true;
				}
			}
			else
			{
				if (num >= 0)
				{
					continue;
				}
				if (Mode == 0)
				{
					if (item._0024ml() > 0)
					{
						return true;
					}
				}
				else if (Mode == 1 && item._0024ml() <= 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void _0024LFC()
	{
		foreach (ActorBufBase item in m_owner._0024uBC())
		{
			if (Mode == 0)
			{
				if (item._0024ml() <= 0)
				{
					continue;
				}
			}
			else if (Mode == 1 && item._0024ml() > 0)
			{
				continue;
			}
			if (_0024Nr() == item._0024wK())
			{
				item._0024ll(_0024nr());
				break;
			}
		}
	}

	protected int _0024nr()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Nr()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
