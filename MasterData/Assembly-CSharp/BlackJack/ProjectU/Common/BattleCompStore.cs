using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.Common;

public class BattleCompStore : BattleCompBase, IBattleCompStore, IBattleCompBase, IBattleStore
{
	private readonly ConfigDataBattleStoreInfo _0024YW;

	private readonly Dictionary<int, int> _0024zW = new Dictionary<int, int>();

	protected IBattleCompSceneActionHandler m_compSceneActionHandler;

	protected IBattleCompAchievement m_compAchievement;

	public BattleCompStore(IBattleCompOwner _1, int _1)
		: base(_1)
	{
		_0024YW = ConfigDataLoader.Instance.GetConfigDataBattleStoreInfo(_1);
	}

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		m_compSceneActionHandler = m_owner._0024VCd();
		m_compAchievement = m_owner._0024YCd();
		return true;
	}

	public bool _0024LGd(BattleActorBase _1, List<int> _1, out int _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			_1 = 0;
			return true;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int value;
		foreach (int item in _1)
		{
			if (!_0024YW.ItemList.Contains(item))
			{
				_1 = 1113;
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
			if (_0024Zed(key))
			{
				_1 = 1118;
				return false;
			}
			ConfigDataBattleStoreItemInfo configDataBattleStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataBattleStoreItemInfo(key);
			if (configDataBattleStoreItemInfo.SellNumMax < 0)
			{
				if (!_0024zW.TryGetValue(key, out value))
				{
					value = 0;
				}
				if (item2.Value + value > configDataBattleStoreItemInfo.SellNumMax)
				{
					_1 = 1114;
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
			ActorBufBase actorBufBase = _1._0024mgC(item3.Key);
			if (actorBufBase == null || actorBufBase._0024xK() < item3.Value)
			{
				_1 = 2008;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024mGd(BattleActorBase _1, List<int> _1, out int _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			_1 = 0;
			return true;
		}
		if (!_0024LGd(_1, _1, out _1))
		{
			return false;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		List<int> list = new List<int>();
		int value;
		foreach (int item in _1)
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
			ActorBufBase actorBufBase = _1._0024mgC(key);
			if (actorBufBase != null)
			{
				_1._0024gGC(actorBufBase, item2.Value);
			}
		}
		foreach (KeyValuePair<int, int> item3 in dictionary2)
		{
			int key2 = item3.Key;
			if (!_0024zW.TryGetValue(key2, out value))
			{
				value = 0;
			}
			_0024zW.set_Item(key2, item3.Value + value);
		}
		m_compSceneActionHandler._0024WAd(list);
		_1 = 0;
		return true;
	}

	public void _0024Yed(out List<int> _1)
	{
		_1 = new List<int>();
		foreach (int item in _0024YW.ItemList)
		{
			if (!_0024Zed(item))
			{
				_1.Add(item);
			}
		}
	}

	public int _0024zed(int _1)
	{
		if (!_0024zW.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value;
	}

	public bool _0024Zed(int _1)
	{
		ConfigDataBattleStoreItemInfo configDataBattleStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataBattleStoreItemInfo(_1);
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
				if (!m_compAchievement._0024icd(unlockParam))
				{
					return true;
				}
			}
		}
		return false;
	}
}
