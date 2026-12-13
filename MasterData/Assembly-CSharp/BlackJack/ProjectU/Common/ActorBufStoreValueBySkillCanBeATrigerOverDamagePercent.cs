using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufStoreValueBySkillCanBeATrigerOverDamagePercent(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufBase(_1, _1, _1, _1), IActorBufStoreValue, IActorBufOverDamage
{
	protected readonly ActorBufStoreValue m_bufStoreValue = new ActorBufStoreValue();

	private int _0024Ij;

	protected int StoreCurrent
	{
		get
		{
			return m_bufStoreValue.m_storeValue1;
		}
		set
		{
			m_bufStoreValue.m_storeValue1 = value;
		}
	}

	protected override void _0024lFC()
	{
		base._0024lFC();
		_0024aS();
	}

	public override void _0024wFC(ActorBufBase _1)
	{
		base._0024wFC(_1);
		if (_1 is ActorBufStoreValueBySkillCanBeATrigerOverDamagePercent actorBufStoreValueBySkillCanBeATrigerOverDamagePercent)
		{
			m_bufStoreValue._0024zs(actorBufStoreValueBySkillCanBeATrigerOverDamagePercent.m_bufStoreValue);
		}
		int num = _0024cS();
		this._0024HU(num);
	}

	public override void _0024ggC(BattleActorChar _1)
	{
		base._0024ggC(_1);
		_0024CS();
	}

	protected void _0024aS()
	{
		switch (_0024bS())
		{
		case 0:
			_0024Ij = (int)(long)(new Fix64(_0024BS()) / Formula.Fix64_10000 * new Fix64(m_owner._0024dBC()));
			break;
		case -1:
			_0024Ij = int.MaxValue;
			break;
		default:
			_0024Ij = 0;
			break;
		}
	}

	protected int _0024AS()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024bS()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024BS()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024cS()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected void _0024CS()
	{
		ActorBufBase actorBufBase = m_owner._0024QBC(_0024cS());
		if (actorBufBase != null)
		{
			m_owner._0024Pab(m_owner, actorBufBase, _0024rHC());
		}
	}

	public ActorBufStoreValue _0024rHC()
	{
		return m_bufStoreValue;
	}

	public void _0024fiC(int _1, DamageInfo _1)
	{
		if (_1 <= 0 || StoreCurrent > _0024Ij)
		{
			return;
		}
		if (_1 != null && _1.m_sourceInfo != null && _1.m_sourceInfo.m_srcType == DamageSourceType.Skill)
		{
			int srcParam = _1.m_sourceInfo.m_srcParam1;
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(srcParam);
			if (configDataSkillInfo == null || !configDataSkillInfo.CanBeATrigerSrc)
			{
				return;
			}
		}
		Fix64 fix = new Fix64(_1) * (new Fix64(_0024AS()) / Formula.Fix64_10000);
		if (fix < Fix64.One)
		{
			fix = Fix64.One;
		}
		StoreCurrent += (int)(long)fix;
		StoreCurrent = ((StoreCurrent > _0024Ij) ? _0024Ij : StoreCurrent);
		_0024CS();
	}
}
