using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleAssistBufProvider : IBufProvider, IGetIdentity
{
	private int _0024XU;

	private BattleActorChar _0024yU;

	public BattleAssistBufProvider(int _1, BattleActorChar _1)
	{
		_0024XU = _1;
		_0024yU = _1;
	}

	public BufSrcType _0024oIC()
	{
		return BufSrcType.BattleAssist;
	}

	public IEnumerable<int> _0024OIC()
	{
		List<int> list = new List<int>();
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_0024XU);
		if (configDataBattleAssistInfo != null && _0024iwA(configDataBattleAssistInfo, _0024yU))
		{
			foreach (BattleAssistEffectInfo item in configDataBattleAssistInfo.AssistEffect)
			{
				if (_0024IwA(item, _0024yU))
				{
					list.Add(item.BuffId);
				}
			}
		}
		return list;
	}

	private bool _0024iwA(ConfigDataBattleAssistInfo _1, BattleActorChar _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1.EffectCareer == CareerType.CareerType_All)
		{
			return true;
		}
		return _1.EffectCareer == _1._0024ibC();
	}

	private bool _0024IwA(BattleAssistEffectInfo _1, BattleActorChar _1)
	{
		switch (_1.BuffTarget)
		{
		case BattleAssistBufTargetType.BattleAssistBufTargetType_PlayerAndNPC:
			if (!_1._0024NeC())
			{
				return _1._0024neC();
			}
			return true;
		case BattleAssistBufTargetType.BattleAssistBufTargetType_OnlyPlayer:
			return _1._0024NeC();
		case BattleAssistBufTargetType.BattleAssistBufTargetType_OnlyFaBao:
			return _1._0024OeC();
		default:
			return false;
		}
	}

	public int _0024NXC()
	{
		return _0024XU;
	}
}
