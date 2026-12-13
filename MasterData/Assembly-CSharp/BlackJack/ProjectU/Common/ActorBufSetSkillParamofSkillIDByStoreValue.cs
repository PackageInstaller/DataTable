using System.Linq;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufSetSkillParamofSkillIDByStoreValue(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1), IActorBufStoreValue
{
	protected readonly ActorBufStoreValue m_bufStoreValue = new ActorBufStoreValue();

	protected override void _0024ikC()
	{
		if (!(m_owner._0024RgC(BufFuncType.BufFuncType_StoreValueofSpecialActorSkillParamImm).FirstOrDefault() is ActorBufStoreValueofSpecialActorSkillParamImm actorBufStoreValueofSpecialActorSkillParamImm) || actorBufStoreValueofSpecialActorSkillParamImm._0024PS() != _0024wK())
		{
			return;
		}
		ActorSkillBase actorSkillBase = _0024tR();
		if (actorSkillBase != null)
		{
			int num = actorBufStoreValueofSpecialActorSkillParamImm._0024QS();
			if (num == 0)
			{
				num = _0024TR();
			}
			else if (num < _0024uR())
			{
				num = _0024uR();
			}
			else if (num > _0024UR())
			{
				num = _0024UR();
			}
			Fix64 fix = new Fix64(num) / Formula.Fix64_10000;
			m_bufStoreValue.m_storeValue5 = (float)fix;
			actorSkillBase._0024TeA(_0024wR(), num);
		}
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		_0024tkC();
	}

	public override void _0024CKC(BattleActorChar _1)
	{
		_0024sR();
	}

	public void _0024sR()
	{
		ActorBufBase actorBufBase = m_owner._0024mgC(_0024vR());
		if (actorBufBase != null)
		{
			m_owner._0024rab(m_owner, actorBufBase, _0024NmC());
		}
	}

	private int _0024SR()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private ActorSkillBase _0024tR()
	{
		int num = _0024SR();
		ActorSkillBase actorSkillBase = m_owner._0024thC(num);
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
					actorSkillBase = m_owner._0024thC(configDataSkillSwapInfo.SwapSkill);
					DebugUtility._0024qdb("ActorBufSetSkillParamofSkillIDByStoreValue use swap skill:{0}", configDataSkillSwapInfo.SwapSkill);
				}
			}
			else if (configDataSkillInfo.SkillSwapList.Count > 0)
			{
				foreach (int skillSwap in configDataSkillInfo.SkillSwapList)
				{
					ConfigDataSkillSwapInfo configDataSkillSwapInfo2 = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(skillSwap);
					if (configDataSkillSwapInfo2 != null)
					{
						actorSkillBase = m_owner._0024thC(configDataSkillSwapInfo2.SwapSkill);
						if (actorSkillBase != null)
						{
							DebugUtility._0024qdb("ActorBufSetSkillParamofSkillIDByStoreValue use swap skill list:{0}", skillSwap);
							break;
						}
					}
				}
			}
		}
		return actorSkillBase;
	}

	private int _0024TR()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024uR()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024UR()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024vR()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	private int _0024VR()
	{
		if (m_confInfo.FuncParams.Count >= 6)
		{
			return m_confInfo.FuncParams.get_Item(5);
		}
		return 0;
	}

	private PropertiesId _0024wR()
	{
		return _0024VR() switch
		{
			1 => PropertiesId.PropertiesId_SkillDamagePropAddParam1, 
			3 => PropertiesId.PropertiesId_SkillDamagePropAddParam3, 
			4 => PropertiesId.PropertiesId_SkillDamagePropAddParam4, 
			_ => PropertiesId.PropertiesId_SkillDamagePropAddParam2, 
		};
	}

	public ActorBufStoreValue _0024NmC()
	{
		return m_bufStoreValue;
	}

	public override void _0024SkC(ActorBufBase _1)
	{
		base._0024SkC(_1);
		if (_1 is ActorBufSetSkillParamofSkillIDByStoreValue actorBufSetSkillParamofSkillIDByStoreValue)
		{
			m_bufStoreValue._0024Ys(actorBufSetSkillParamofSkillIDByStoreValue.m_bufStoreValue);
		}
		int num = _0024vR();
		this._0024hU(num);
	}
}
