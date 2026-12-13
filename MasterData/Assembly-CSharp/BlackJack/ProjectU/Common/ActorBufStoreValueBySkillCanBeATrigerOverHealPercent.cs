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

	protected override void _0024HkC()
	{
		_0024DS();
	}

	public override void _0024CKC(BattleActorChar _1)
	{
		_0024dS();
	}

	private void _0024CS(int _1)
	{
		if (_1 > 0 && StoreCurrent <= _0024jj)
		{
			Fix64 fix = new Fix64(_1) * (new Fix64(_0024eS()) / Formula.Fix64_10000);
			if (fix < Fix64.One)
			{
				fix = Fix64.One;
			}
			StoreCurrent += (int)(long)fix;
			StoreCurrent = ((StoreCurrent > _0024jj) ? _0024jj : StoreCurrent);
			_0024dS();
		}
	}

	public void _0024dS()
	{
		ActorBufBase actorBufBase = m_owner._0024mgC(_0024FS());
		if (actorBufBase != null)
		{
			m_owner._0024rab(m_owner, actorBufBase, _0024NmC());
		}
	}

	public void _0024DS()
	{
		switch (_0024ES())
		{
		case 0:
			_0024jj = (int)(long)(new Fix64(_0024fS()) / Formula.Fix64_10000 * new Fix64(m_owner._0024zFC()));
			break;
		case -1:
			_0024jj = int.MaxValue;
			break;
		default:
			_0024jj = 0;
			break;
		}
	}

	public int _0024eS()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public int _0024ES()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	public int _0024fS()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	public int _0024FS()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	public ActorBufStoreValue _0024NmC()
	{
		return m_bufStoreValue;
	}

	public override void _0024SkC(ActorBufBase _1)
	{
		base._0024SkC(_1);
		if (_1 is ActorBufStoreValueBySkillCanBeATrigerOverHealPercent actorBufStoreValueBySkillCanBeATrigerOverHealPercent)
		{
			m_bufStoreValue._0024Ys(actorBufStoreValueBySkillCanBeATrigerOverHealPercent.m_bufStoreValue);
		}
		int num = _0024FS();
		this._0024hU(num);
	}

	public void _0024smC(int _1)
	{
		_0024CS(_1);
	}
}
