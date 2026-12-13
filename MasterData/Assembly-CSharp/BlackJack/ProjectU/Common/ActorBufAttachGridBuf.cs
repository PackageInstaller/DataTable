using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachGridBuf : ActorBufBase, IActorBufWithDir
{
	private BattleDir? _0024fH;

	public ActorBufAttachGridBuf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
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
		IBattleActorEnv battleActorEnv = owner._0024qsC();
		if (battleActorEnv != null)
		{
			FightCtx fightCtx = m_owner._0024kgC();
			if (fightCtx != null)
			{
				int num = _0024aK();
				battleActorEnv._0024Nfd(num, fightCtx.ActionInitiatorActiveSkill._0024aEA(), m_srcActorChar, m_srcSkill, _0024fH, _0024bK());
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

	public void _0024xkC(BattleDir _1)
	{
		if (!_0024AK())
		{
			DebugUtility._0024rdb("SetBufDir not with dir, id:{0}", _0024wK());
		}
		else
		{
			_0024fH = _1;
			_0024Zk();
		}
	}

	private BattleDir? _0024XkC()
	{
		return _0024fH;
	}

	BattleDir? IActorBufWithDir._0024IlC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XkC
		return this._0024XkC();
	}
}
