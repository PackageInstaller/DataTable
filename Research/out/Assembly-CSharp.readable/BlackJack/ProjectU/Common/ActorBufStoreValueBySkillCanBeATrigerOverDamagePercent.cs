using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufStoreValueBySkillCanBeATrigerOverDamagePercent(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufBase(p1, p2, p3, p4), IActorBufStoreValue, IActorBufOverDamage
{
	protected readonly ActorBufStoreValue m_bufStoreValue = new ActorBufStoreValue();

	private int _0024jj;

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

	protected override void _0024flC()
	{
		base._0024flC();
		_0024AS();
	}

	public override void _0024qlC(ActorBufBase p1)
	{
		base._0024qlC(p1);
		if (p1 is ActorBufStoreValueBySkillCanBeATrigerOverDamagePercent actorBufStoreValueBySkillCanBeATrigerOverDamagePercent)
		{
			m_bufStoreValue._0024Zs(actorBufStoreValueBySkillCanBeATrigerOverDamagePercent.m_bufStoreValue);
		}
		int p2 = _0024CS();
		this._0024IU(p2);
	}

	public override void _0024aLC(BattleActorChar p1)
	{
		base._0024aLC(p1);
		_0024dS();
	}

	protected void _0024AS()
	{
		switch (_0024BS())
		{
		case 0:
			_0024jj = (int)(long)(new Fix64(_0024cS()) / Formula.Fix64_10000 * new Fix64(m_owner._0024UGC()));
			break;
		case -1:
			_0024jj = int.MaxValue;
			break;
		default:
			_0024jj = 0;
			break;
		}
	}

	protected int _0024bS()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024BS()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024cS()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024CS()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected void _0024dS()
	{
		ActorBufBase actorBufBase = m_owner._0024ihC(_0024CS());
		if (actorBufBase != null)
		{
			m_owner._0024VAb(m_owner, actorBufBase, _0024lnC());
		}
	}

	public ActorBufStoreValue _0024lnC()
	{
		return m_bufStoreValue;
	}

	public void _0024znC(int p1, DamageInfo p2)
	{
		if (p1 <= 0 || StoreCurrent > _0024jj)
		{
			return;
		}
		if (p2 != null && p2.m_sourceInfo != null && p2.m_sourceInfo.m_srcType == DamageSourceType.Skill)
		{
			int srcParam = p2.m_sourceInfo.m_srcParam1;
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(srcParam);
			if (configDataSkillInfo == null || !configDataSkillInfo.CanBeATrigerSrc)
			{
				return;
			}
		}
		Fix64 fix = new Fix64(p1) * (new Fix64(_0024bS()) / Formula.Fix64_10000);
		if (fix < Fix64.One)
		{
			fix = Fix64.One;
		}
		StoreCurrent += (int)(long)fix;
		StoreCurrent = ((StoreCurrent > _0024jj) ? _0024jj : StoreCurrent);
		_0024dS();
	}
}
