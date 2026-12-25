using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.Common;

public class BattleCompStore : BattleCompBase, IBattleCompStore, IBattleCompBase, IBattleStore
{
	private readonly ConfigDataBattleStoreInfo _0024px;

	private readonly Dictionary<int, int> _0024Px = new Dictionary<int, int>();

	protected IBattleCompSceneActionHandler m_compSceneActionHandler;

	protected IBattleCompAchievement m_compAchievement;

	public BattleCompStore(IBattleCompOwner p1, int p2)
		: base(p1)
	{
		_0024px = ConfigDataLoader.Instance.GetConfigDataBattleStoreInfo(p2);
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		m_compSceneActionHandler = m_owner._0024XDd();
		m_compAchievement = m_owner._0024Aed();
		return true;
	}

	public bool _0024NHd(BattleActorBase p1, List<int> p2, out int p3)
	{
		if (p2 == null || p2.Count == 0)
		{
			p3 = 0;
			return true;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int value;
		foreach (int item in p2)
		{
			if (!_0024px.ItemList.Contains(item))
			{
				p3 = 1113;
				return false;
			}
			if (!dictionary.TryGetValue(item, out value))
			{
				value = 0;
			}
			dictionary.set_Item(item, value + 1);
		}
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			int key = item2.Key;
			if (_0024BFd(key))
			{
				p3 = 1118;
				return false;
			}
			ConfigDataBattleStoreItemInfo configDataBattleStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataBattleStoreItemInfo(key);
			if (configDataBattleStoreItemInfo.SellNumMax < 0)
			{
				if (!_0024Px.TryGetValue(key, out value))
				{
					value = 0;
				}
				if (item2.Value + value > configDataBattleStoreItemInfo.SellNumMax)
				{
					p3 = 1114;
					return false;
				}
			}
			if (!dictionary2.TryGetValue(configDataBattleStoreItemInfo.NeedBufId, out value))
			{
				value = 0;
			}
			dictionary2.set_Item(configDataBattleStoreItemInfo.NeedBufId, value + configDataBattleStoreItemInfo.NeedBufLevel);
		}
		foreach (KeyValuePair<int, int> item3 in dictionary2)
		{
			ActorBufBase actorBufBase = p1._0024ihC(item3.Key);
			if (actorBufBase == null || actorBufBase._0024xK() < item3.Value)
			{
				p3 = 2008;
				return false;
			}
		}
		p3 = 0;
		return true;
	}

	public bool _0024oHd(BattleActorBase p1, List<int> p2, out int p3)
	{
		if (p2 == null || p2.Count == 0)
		{
			p3 = 0;
			return true;
		}
		if (!_0024NHd(p1, p2, out p3))
		{
			return false;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		List<int> list = new List<int>();
		int value;
		foreach (int item in p2)
		{
			ConfigDataBattleStoreItemInfo configDataBattleStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataBattleStoreItemInfo(item);
			if (!dictionary.TryGetValue(configDataBattleStoreItemInfo.NeedBufId, out value))
			{
				value = 0;
			}
			dictionary.set_Item(configDataBattleStoreItemInfo.NeedBufId, value + configDataBattleStoreItemInfo.NeedBufLevel);
			if (!dictionary2.TryGetValue(item, out value))
			{
				value = 0;
			}
			dictionary2.set_Item(item, value + 1);
			list.Add(configDataBattleStoreItemInfo.GetSceneActionGroup);
		}
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			int key = item2.Key;
			ActorBufBase actorBufBase = p1._0024ihC(key);
			if (actorBufBase != null)
			{
				p1._0024cHC(actorBufBase, item2.Value);
			}
		}
		foreach (KeyValuePair<int, int> item3 in dictionary2)
		{
			int key2 = item3.Key;
			if (!_0024Px.TryGetValue(key2, out value))
			{
				value = 0;
			}
			_0024Px.set_Item(key2, item3.Value + value);
		}
		m_compSceneActionHandler._0024XBd(list);
		p3 = 0;
		return true;
	}

	public void _0024AFd(out List<int> p1)
	{
		p1 = new List<int>();
		foreach (int item in _0024px.ItemList)
		{
			if (!_0024BFd(item))
			{
				p1.Add(item);
			}
		}
	}

	public int _0024bFd(int p1)
	{
		if (!_0024Px.TryGetValue(p1, out var value))
		{
			return 0;
		}
		return value;
	}

	public bool _0024BFd(int p1)
	{
		ConfigDataBattleStoreItemInfo configDataBattleStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataBattleStoreItemInfo(p1);
		if (configDataBattleStoreItemInfo == null)
		{
			return true;
		}
		if (configDataBattleStoreItemInfo.UnlockType == BattleStoreItemUnlockType.BattleStoreItemUnlockType_Achievement)
		{
			if (Singleton<BattleManager>.Instance.isReportReplay)
			{
				return false;
			}
			foreach (int unlockParam in configDataBattleStoreItemInfo.UnlockParamList)
			{
				if (!m_compAchievement._0024jdd(unlockParam))
				{
					return true;
				}
			}
		}
		return false;
	}
}
