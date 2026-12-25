using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleAssistBufProvider : IBufProvider, IGetIdentity
{
	private int _0024Mv;

	private BattleActorChar _0024nv;

	public BattleAssistBufProvider(int p1, BattleActorChar p2)
	{
		_0024Mv = p1;
		_0024nv = p2;
	}

	public BufSrcType _0024joC()
	{
		return BufSrcType.BattleAssist;
	}

	public IEnumerable<int> _0024JoC()
	{
		List<int> list = new List<int>();
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_0024Mv);
		if (configDataBattleAssistInfo != null && _0024DWA(configDataBattleAssistInfo, _0024nv))
		{
			foreach (BattleAssistEffectInfo item in configDataBattleAssistInfo.AssistEffect)
			{
				if (_0024eWA(item, _0024nv))
				{
					list.Add(item.BuffId);
				}
			}
		}
		return list;
	}

	private bool _0024DWA(ConfigDataBattleAssistInfo p1, BattleActorChar p2)
	{
		if (p2 == null)
		{
			return false;
		}
		if (p1.EffectCareer == CareerType.CareerType_All)
		{
			return true;
		}
		return p1.EffectCareer == p2._0024ZgC();
	}

	private bool _0024eWA(BattleAssistEffectInfo p1, BattleActorChar p2)
	{
		switch (p1.BuffTarget)
		{
		case BattleAssistBufTargetType.BattleAssistBufTargetType_PlayerAndNPC:
			if (!p2._0024fJC())
			{
				return p2._0024EJC();
			}
			return true;
		case BattleAssistBufTargetType.BattleAssistBufTargetType_OnlyPlayer:
			return p2._0024fJC();
		case BattleAssistBufTargetType.BattleAssistBufTargetType_OnlyFaBao:
			return p2._0024gJC();
		default:
			return false;
		}
	}

	public int _0024Qdd()
	{
		return _0024Mv;
	}
}
