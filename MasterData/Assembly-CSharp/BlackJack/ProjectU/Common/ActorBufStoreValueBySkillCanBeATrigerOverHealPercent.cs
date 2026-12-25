using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufStoreValueBySkillCanBeATrigerOverHealPercent(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufBase(p1, p2, p3, p4), IActorBufStoreValue, IActorBufTriggerOnOverHeal
{
	protected readonly ActorBufStoreValue m_bufStoreValue = new ActorBufStoreValue();

	private int _0024Jj;

	public int StoreCurrent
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

	protected override void _0024flC()
	{
		_0024ES();
	}

	public override void _0024aLC(BattleActorChar p1)
	{
		_0024eS();
	}

	private void _0024DS(int p1)
	{
		if (p1 > 0 && StoreCurrent <= _0024Jj)
		{
			Fix64 fix = new Fix64(p1) * (new Fix64(_0024fS()) / Formula.Fix64_10000);
			if (fix < Fix64.One)
			{
				fix = Fix64.One;
			}
			StoreCurrent += (int)(long)fix;
			StoreCurrent = ((StoreCurrent > _0024Jj) ? _0024Jj : StoreCurrent);
			_0024eS();
		}
	}

	public void _0024eS()
	{
		ActorBufBase actorBufBase = m_owner._0024ihC(_0024GS());
		if (actorBufBase != null)
		{
			m_owner._0024VAb(m_owner, actorBufBase, _0024lnC());
		}
	}

	public void _0024ES()
	{
		switch (_0024FS())
		{
		case 0:
			_0024Jj = (int)(long)(new Fix64(_0024gS()) / Formula.Fix64_10000 * new Fix64(m_owner._0024UGC()));
			break;
		case -1:
			_0024Jj = int.MaxValue;
			break;
		default:
			_0024Jj = 0;
			break;
		}
	}

	public int _0024fS()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public int _0024FS()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	public int _0024gS()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	public int _0024GS()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	public ActorBufStoreValue _0024lnC()
	{
		return m_bufStoreValue;
	}

	public override void _0024qlC(ActorBufBase p1)
	{
		base._0024qlC(p1);
		if (p1 is ActorBufStoreValueBySkillCanBeATrigerOverHealPercent actorBufStoreValueBySkillCanBeATrigerOverHealPercent)
		{
			m_bufStoreValue._0024Zs(actorBufStoreValueBySkillCanBeATrigerOverHealPercent.m_bufStoreValue);
		}
		int p2 = _0024GS();
		this._0024IU(p2);
	}

	public void _0024PnC(int p1)
	{
		_0024DS(p1);
	}
}
