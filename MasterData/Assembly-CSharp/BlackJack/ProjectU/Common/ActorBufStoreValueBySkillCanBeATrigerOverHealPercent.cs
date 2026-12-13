using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufStoreValueBySkillCanBeATrigerOverHealPercent(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufBase(_1, _1, _1, _1), IActorBufStoreValue, IActorBufTriggerOnOverHeal
{
	protected readonly ActorBufStoreValue m_bufStoreValue = new ActorBufStoreValue();

	private int _0024jj;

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

	protected override void _0024lFC()
	{
		_0024eS();
	}

	public override void _0024ggC(BattleActorChar _1)
	{
		_0024DS();
	}

	private void _0024dS(int _1)
	{
		if (_1 > 0 && StoreCurrent <= _0024jj)
		{
			Fix64 fix = new Fix64(_1) * (new Fix64(_0024ES()) / Formula.Fix64_10000);
			if (fix < Fix64.One)
			{
				fix = Fix64.One;
			}
			StoreCurrent += (int)(long)fix;
			StoreCurrent = ((StoreCurrent > _0024jj) ? _0024jj : StoreCurrent);
			_0024DS();
		}
	}

	public void _0024DS()
	{
		ActorBufBase actorBufBase = m_owner._0024QBC(_0024gS());
		if (actorBufBase != null)
		{
			m_owner._0024Pab(m_owner, actorBufBase, _0024rHC());
		}
	}

	public void _0024eS()
	{
		switch (_0024fS())
		{
		case 0:
			_0024jj = (int)(long)(new Fix64(_0024FS()) / Formula.Fix64_10000 * new Fix64(m_owner._0024dBC()));
			break;
		case -1:
			_0024jj = int.MaxValue;
			break;
		default:
			_0024jj = 0;
			break;
		}
	}

	public int _0024ES()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public int _0024fS()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	public int _0024FS()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	public int _0024gS()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	public ActorBufStoreValue _0024rHC()
	{
		return m_bufStoreValue;
	}

	public override void _0024wFC(ActorBufBase _1)
	{
		base._0024wFC(_1);
		if (_1 is ActorBufStoreValueBySkillCanBeATrigerOverHealPercent actorBufStoreValueBySkillCanBeATrigerOverHealPercent)
		{
			m_bufStoreValue._0024zs(actorBufStoreValueBySkillCanBeATrigerOverHealPercent.m_bufStoreValue);
		}
		int num = _0024gS();
		this._0024HU(num);
	}

	public void _0024VHC(int _1)
	{
		_0024dS(_1);
	}
}
