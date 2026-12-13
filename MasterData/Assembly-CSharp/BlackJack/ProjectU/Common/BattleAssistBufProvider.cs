using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleAssistBufProvider : IBufProvider, IGetIdentity
{
	private int _0024bv;

	private BattleActorChar _0024Bv;

	public BattleAssistBufProvider(int _1, BattleActorChar _1)
	{
		_0024bv = _1;
		_0024Bv = _1;
	}

	public BufSrcType _0024KnC()
	{
		return BufSrcType.BattleAssist;
	}

	public IEnumerable<int> _0024lnC()
	{
		List<int> list = new List<int>();
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_0024bv);
		if (configDataBattleAssistInfo != null && _0024JwA(configDataBattleAssistInfo, _0024Bv))
		{
			foreach (BattleAssistEffectInfo item in configDataBattleAssistInfo.AssistEffect)
			{
				if (_0024kwA(item, _0024Bv))
				{
					list.Add(item.BuffId);
				}
			}
		}
		return list;
	}

	private bool _0024JwA(ConfigDataBattleAssistInfo _1, BattleActorChar _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1.EffectCareer == CareerType.CareerType_All)
		{
			return true;
		}
		return _1.EffectCareer == _1._0024eFC();
	}

	private bool _0024kwA(BattleAssistEffectInfo _1, BattleActorChar _1)
	{
		switch (_1.BuffTarget)
		{
		case BattleAssistBufTargetType.BattleAssistBufTargetType_PlayerAndNPC:
			if (!_1._0024jIC())
			{
				return _1._0024IIC();
			}
			return true;
		case BattleAssistBufTargetType.BattleAssistBufTargetType_OnlyPlayer:
			return _1._0024jIC();
		case BattleAssistBufTargetType.BattleAssistBufTargetType_OnlyFaBao:
			return _1._0024kIC();
		default:
			return false;
		}
	}

	public int _0024Pcd()
	{
		return _0024bv;
	}
}
