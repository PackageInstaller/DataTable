using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRemoveTrigerCD4BufByBufId : ActorBufTriggerable
{
	protected int Mode => m_confInfo.FuncParams.get_Item(2);

	public ActorBufRemoveTrigerCD4BufByBufId(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override bool _0024OlC()
	{
		if (!base._0024OlC())
		{
			return false;
		}
		int num = _0024Nr();
		if (num == 0)
		{
			return false;
		}
		foreach (ActorBufBase item in m_owner._0024LhC())
		{
			if (_0024or() != item._0024wK())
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

	protected override void _0024FlC()
	{
		foreach (ActorBufBase item in m_owner._0024LhC())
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
			if (_0024or() == item._0024wK())
			{
				item._0024ll(_0024Nr());
				break;
			}
		}
	}

	protected int _0024Nr()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024or()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
