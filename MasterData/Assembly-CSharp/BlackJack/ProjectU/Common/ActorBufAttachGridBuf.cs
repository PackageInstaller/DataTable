using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachGridBuf : ActorBufBase, IActorBufWithDir
{
	private BattleDir? _0024FH;

	public ActorBufAttachGridBuf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		if (!_0024AK())
		{
			_0024Zk();
		}
	}

	private void _0024Zk()
	{
		IBattleActorCompOwner owner = m_owner;
		if (owner == null)
		{
			return;
		}
		IBattleActorEnv battleActorEnv = owner._0024OtC();
		if (battleActorEnv != null)
		{
			FightCtx fightCtx = m_owner._0024ghC();
			if (fightCtx != null)
			{
				int p = _0024aK();
				battleActorEnv._0024Pgd(p, fightCtx.ActionInitiatorActiveSkill._0024EEA(), m_srcActorChar, m_srcSkill, _0024FH, _0024bK());
			}
		}
	}

	private int _0024aK()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private bool _0024AK()
	{
		if (m_confInfo.FuncParams.Count > 1)
		{
			return m_confInfo.FuncParams.get_Item(1) > 0;
		}
		return false;
	}

	private bool _0024bK()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2) > 0;
		}
		return false;
	}

	public void _0024UlC(BattleDir p1)
	{
		if (!_0024AK())
		{
			DebugUtility._0024WDb("SetBufDir not with dir, id:{0}", _0024wK());
		}
		else
		{
			_0024FH = p1;
			_0024Zk();
		}
	}

	private BattleDir? _0024vlC()
	{
		return _0024FH;
	}

	BattleDir? IActorBufWithDir._0024gmC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vlC
		return this._0024vlC();
	}
}
