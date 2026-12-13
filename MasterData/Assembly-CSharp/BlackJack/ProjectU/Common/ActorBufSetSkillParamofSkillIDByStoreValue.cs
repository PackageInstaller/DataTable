using System.Linq;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufSetSkillParamofSkillIDByStoreValue(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1), IActorBufStoreValue
{
	protected readonly ActorBufStoreValue m_bufStoreValue = new ActorBufStoreValue();

	protected override void _0024LFC()
	{
		if (!(m_owner._0024wBC(BufFuncType.BufFuncType_StoreValueofSpecialActorSkillParamImm).FirstOrDefault() is ActorBufStoreValueofSpecialActorSkillParamImm actorBufStoreValueofSpecialActorSkillParamImm) || actorBufStoreValueofSpecialActorSkillParamImm._0024qS() != _0024wK())
		{
			return;
		}
		ActorSkillBase actorSkillBase = _0024TR();
		if (actorSkillBase != null)
		{
			int num = actorBufStoreValueofSpecialActorSkillParamImm._0024rS();
			if (num == 0)
			{
				num = _0024uR();
			}
			else if (num < _0024UR())
			{
				num = _0024UR();
			}
			else if (num > _0024vR())
			{
				num = _0024vR();
			}
			Fix64 fix = new Fix64(num) / Formula.Fix64_10000;
			m_bufStoreValue.m_storeValue5 = (float)fix;
			actorSkillBase._0024VeA(_0024WR(), num);
		}
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		_0024WFC();
	}

	public override void _0024ggC(BattleActorChar _1)
	{
		_0024SR();
	}

	public void _0024SR()
	{
		ActorBufBase actorBufBase = m_owner._0024QBC(_0024VR());
		if (actorBufBase != null)
		{
			m_owner._0024Pab(m_owner, actorBufBase, _0024rHC());
		}
	}

	private int _0024tR()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private ActorSkillBase _0024TR()
	{
		int num = _0024tR();
		ActorSkillBase actorSkillBase = m_owner._0024XCC(num);
		if (actorSkillBase != null)
		{
			return actorSkillBase;
		}
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(num);
		if (configDataSkillInfo != null)
		{
			if (configDataSkillInfo.SkillSwap > 0)
			{
				ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(configDataSkillInfo.SkillSwap);
				if (configDataSkillSwapInfo != null)
				{
					actorSkillBase = m_owner._0024XCC(configDataSkillSwapInfo.SwapSkill);
					DebugUtility._0024Odb("ActorBufSetSkillParamofSkillIDByStoreValue use swap skill:{0}", configDataSkillSwapInfo.SwapSkill);
				}
			}
			else if (configDataSkillInfo.SkillSwapList.Count > 0)
			{
				foreach (int skillSwap in configDataSkillInfo.SkillSwapList)
				{
					ConfigDataSkillSwapInfo configDataSkillSwapInfo2 = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(skillSwap);
					if (configDataSkillSwapInfo2 != null)
					{
						actorSkillBase = m_owner._0024XCC(configDataSkillSwapInfo2.SwapSkill);
						if (actorSkillBase != null)
						{
							DebugUtility._0024Odb("ActorBufSetSkillParamofSkillIDByStoreValue use swap skill list:{0}", skillSwap);
							break;
						}
					}
				}
			}
		}
		return actorSkillBase;
	}

	private int _0024uR()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024UR()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024vR()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024VR()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	private int _0024wR()
	{
		if (m_confInfo.FuncParams.Count >= 6)
		{
			return m_confInfo.FuncParams.get_Item(5);
		}
		return 0;
	}

	private PropertiesId _0024WR()
	{
		return _0024wR() switch
		{
			1 => PropertiesId.PropertiesId_SkillDamagePropAddParam1, 
			3 => PropertiesId.PropertiesId_SkillDamagePropAddParam3, 
			4 => PropertiesId.PropertiesId_SkillDamagePropAddParam4, 
			_ => PropertiesId.PropertiesId_SkillDamagePropAddParam2, 
		};
	}

	public ActorBufStoreValue _0024rHC()
	{
		return m_bufStoreValue;
	}

	public override void _0024wFC(ActorBufBase _1)
	{
		base._0024wFC(_1);
		if (_1 is ActorBufSetSkillParamofSkillIDByStoreValue actorBufSetSkillParamofSkillIDByStoreValue)
		{
			m_bufStoreValue._0024zs(actorBufSetSkillParamofSkillIDByStoreValue.m_bufStoreValue);
		}
		int num = _0024VR();
		this._0024HU(num);
	}
}
