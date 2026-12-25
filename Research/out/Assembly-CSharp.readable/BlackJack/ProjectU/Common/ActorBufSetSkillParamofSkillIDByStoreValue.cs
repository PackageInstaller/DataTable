using System.Linq;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufSetSkillParamofSkillIDByStoreValue(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufTriggerable(p1, p2, p3, p4), IActorBufStoreValue
{
	protected readonly ActorBufStoreValue m_bufStoreValue = new ActorBufStoreValue();

	protected override void _0024FlC()
	{
		if (!(m_owner._0024NhC(BufFuncType.BufFuncType_StoreValueofSpecialActorSkillParamImm).FirstOrDefault() is ActorBufStoreValueofSpecialActorSkillParamImm actorBufStoreValueofSpecialActorSkillParamImm) || actorBufStoreValueofSpecialActorSkillParamImm._0024QS() != _0024wK())
		{
			return;
		}
		ActorSkillBase actorSkillBase = _0024uR();
		if (actorSkillBase != null)
		{
			int num = actorBufStoreValueofSpecialActorSkillParamImm._0024RS();
			if (num == 0)
			{
				num = _0024UR();
			}
			else if (num < _0024vR())
			{
				num = _0024vR();
			}
			else if (num > _0024VR())
			{
				num = _0024VR();
			}
			Fix64 fix = new Fix64(num) / Formula.Fix64_10000;
			m_bufStoreValue.m_storeValue5 = (float)fix;
			actorSkillBase._0024yeA(_0024xR(), num);
		}
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024QlC();
	}

	public override void _0024aLC(BattleActorChar p1)
	{
		_0024tR();
	}

	public void _0024tR()
	{
		ActorBufBase actorBufBase = m_owner._0024ihC(_0024wR());
		if (actorBufBase != null)
		{
			m_owner._0024VAb(m_owner, actorBufBase, _0024lnC());
		}
	}

	private int _0024TR()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private ActorSkillBase _0024uR()
	{
		int p = _0024TR();
		ActorSkillBase actorSkillBase = m_owner._0024piC(p);
		if (actorSkillBase != null)
		{
			return actorSkillBase;
		}
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p);
		if (configDataSkillInfo != null)
		{
			if (configDataSkillInfo.SkillSwap > 0)
			{
				ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(configDataSkillInfo.SkillSwap);
				if (configDataSkillSwapInfo != null)
				{
					actorSkillBase = m_owner._0024piC(configDataSkillSwapInfo.SwapSkill);
					DebugUtility._0024VDb("ActorBufSetSkillParamofSkillIDByStoreValue use swap skill:{0}", configDataSkillSwapInfo.SwapSkill);
				}
			}
			else if (configDataSkillInfo.SkillSwapList.Count > 0)
			{
				foreach (int skillSwap in configDataSkillInfo.SkillSwapList)
				{
					ConfigDataSkillSwapInfo configDataSkillSwapInfo2 = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(skillSwap);
					if (configDataSkillSwapInfo2 != null)
					{
						actorSkillBase = m_owner._0024piC(configDataSkillSwapInfo2.SwapSkill);
						if (actorSkillBase != null)
						{
							DebugUtility._0024VDb("ActorBufSetSkillParamofSkillIDByStoreValue use swap skill list:{0}", skillSwap);
							break;
						}
					}
				}
			}
		}
		return actorSkillBase;
	}

	private int _0024UR()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024vR()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024VR()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024wR()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	private int _0024WR()
	{
		if (m_confInfo.FuncParams.Count >= 6)
		{
			return m_confInfo.FuncParams.get_Item(5);
		}
		return 0;
	}

	private PropertiesId _0024xR()
	{
		return _0024WR() switch
		{
			1 => PropertiesId.PropertiesId_SkillDamagePropAddParam1, 
			3 => PropertiesId.PropertiesId_SkillDamagePropAddParam3, 
			4 => PropertiesId.PropertiesId_SkillDamagePropAddParam4, 
			_ => PropertiesId.PropertiesId_SkillDamagePropAddParam2, 
		};
	}

	public ActorBufStoreValue _0024lnC()
	{
		return m_bufStoreValue;
	}

	public override void _0024qlC(ActorBufBase p1)
	{
		base._0024qlC(p1);
		if (p1 is ActorBufSetSkillParamofSkillIDByStoreValue actorBufSetSkillParamofSkillIDByStoreValue)
		{
			m_bufStoreValue._0024Zs(actorBufSetSkillParamofSkillIDByStoreValue.m_bufStoreValue);
		}
		int p2 = _0024wR();
		this._0024IU(p2);
	}
}
