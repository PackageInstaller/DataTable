using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ProjectU.Common.OperatorLog;
using ProjectU.LogicComp.DC.Base;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompMailBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompMailBase, IGamePlayerMailBase, IGamePlayerComp
{
	protected GamePlayerCompBasicCtxBase m_compBasicBase;

	protected GamePlayerCompBagBase m_compBagBase;

	protected IOperateLog m_operateLog;

	protected IMailDataContainerBase m_dcBase;

	[CompilerGenerated]
	private Action<List<ulong>> _0024jMb;

	private List<ulong> _0024JMb = new List<ulong>();

	protected DateTime m_mailNearestExpireTime = DateTime.MaxValue;

	public event Action<List<ulong>> EventOnRemoveMail
	{
		[CompilerGenerated]
		add
		{
			Action<List<ulong>> action = _0024jMb;
			Action<List<ulong>> action2;
			do
			{
				action2 = action;
				Action<List<ulong>> value2 = (Action<List<ulong>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024jMb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<List<ulong>> action = _0024jMb;
			Action<List<ulong>> action2;
			do
			{
				action2 = action;
				Action<List<ulong>> value2 = (Action<List<ulong>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024jMb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override string GetName()
	{
		return "Mail";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024fQB()._0024yPd();
		m_compBasicBase = _0024fQB()._0024ypD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024fQB()._0024ypD<GamePlayerCompBagBase>("Bag");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024bzB();
		return true;
	}

	public override void _0024DUd(uint _1)
	{
		base._0024DUd(_1);
		_0024AzB();
	}

	public List<Mail> _0024fxD()
	{
		_0024AzB();
		return m_dcBase.GetMails();
	}

	public Mail _0024FxD(ulong _1)
	{
		return m_dcBase.FindMail(_1);
	}

	public virtual bool _0024fhe(Mail _1, out int _1)
	{
		if (_1 == null)
		{
			_1 = 3802;
			return false;
		}
		if (_0024FxD(_1.InstanceId) != null)
		{
			_1 = 3809;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024NTd();
		if (_1._0024njb(dateTime))
		{
			_1 = 3801;
			return false;
		}
		_1 = 0;
		return true;
	}

	public virtual bool _0024ExD(Mail _1, out int _1)
	{
		if (_0024zYB())
		{
			_0024YYB();
		}
		m_dcBase.AddMail(_1);
		_0024AzB();
		_0024bzB();
		_0024gQB("AddMail ok,userId={0} {1}", m_compBasicBase._0024ojD(), _1._0024Kjb());
		_1 = 0;
		return true;
	}

	private void _0024YYB()
	{
		Mail firstMail = m_dcBase.GetFirstMail();
		if (firstMail != null)
		{
			m_dcBase.RemoveMail(firstMail.InstanceId);
			_0024gQB("GamePlayerCompMailBase::RemoveEarliestMail remove mail Ok, userId={0} instanceId={1}", m_compBasicBase._0024ojD(), firstMail.InstanceId);
		}
	}

	public bool _0024zYB()
	{
		return m_dcBase.GetMailBoxSize() == 100;
	}

	public bool _0024ZYB(ulong _1, out int _1)
	{
		if (m_dcBase.FindMail(_1) == null)
		{
			_1 = 3802;
			return false;
		}
		m_dcBase.RemoveMail(_1);
		_0024gQB("GamePlayerCompMailBase::RemoveMail remove mail Ok, userId={0} instanceId={1}", m_compBasicBase._0024ojD(), _1);
		_0024bzB();
		_1 = 0;
		return true;
	}

	public bool _0024azB(ulong _1, out int _1)
	{
		Mail mail = m_dcBase.FindMail(_1);
		if (mail == null)
		{
			_1 = 3802;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024NTd();
		if (mail._0024njb(dateTime))
		{
			m_dcBase.RemoveMail(_1);
			_0024gQB("GamePlayerCompMailBase::CanReadMail remove mail Ok, userId={0} instanceId={1}", m_compBasicBase._0024ojD(), _1);
			_1 = 3801;
			return false;
		}
		if (mail._0024mjb())
		{
			_1 = 3807;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024gxD(ulong _1, out int _1)
	{
		if (!_0024azB(_1, out _1))
		{
			return false;
		}
		m_dcBase.FindMail(_1);
		m_dcBase.ReadMail(_1, m_compBasicBase._0024NTd());
		_0024AzB();
		_0024bzB();
		_1 = 0;
		return true;
	}

	public bool _0024GxD(ulong _1, out int _1, bool _1 = true)
	{
		Mail mail = m_dcBase.FindMail(_1);
		if (mail == null)
		{
			_1 = 3802;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024NTd();
		if (mail._0024njb(dateTime))
		{
			_1 = 3801;
			return false;
		}
		if (!mail._0024QHd())
		{
			_1 = 3804;
			return false;
		}
		if (mail._0024ljb())
		{
			_1 = 3805;
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024hxD(ulong _1)
	{
		Mail mail = m_dcBase.FindMail(_1);
		if (mail != null)
		{
			if (mail._0024tHd())
			{
				_0024gQB("GamePlayerCompMailBase::OnReceiveAttachments remove mail Ok, userId={0} instanceId={1}", m_compBasicBase._0024ojD(), _1);
				m_dcBase.RemoveMail(_1);
			}
			else
			{
				m_dcBase.SetGotAttachments(_1);
				_0024bzB();
			}
		}
	}

	public bool _0024HxD(out int _1)
	{
		bool flag = false;
		foreach (Mail mail in m_dcBase.GetMails())
		{
			if (mail != null && mail._0024mjb() && (!mail._0024QHd() || mail._0024ljb()))
			{
				m_dcBase.RemoveMail(mail.InstanceId);
				_0024gQB("GamePlayerCompMailBase::RemoveAllReadMail remove mail Ok, userId={0} instanceId={1}", m_compBasicBase._0024ojD(), mail.InstanceId);
				flag = true;
			}
		}
		if (!flag)
		{
			_1 = 3811;
			return false;
		}
		_0024bzB();
		_1 = 0;
		return true;
	}

	protected int _0024AzB()
	{
		if (m_compBasicBase._0024NTd() < m_mailNearestExpireTime)
		{
			return 0;
		}
		_0024JMb.Clear();
		int num = 0;
		DateTime dateTime = m_compBasicBase._0024NTd();
		foreach (Mail mail in m_dcBase.GetMails())
		{
			if (mail._0024njb(dateTime))
			{
				m_dcBase.RemoveMail(mail.InstanceId);
				_0024gQB("GamePlayerCompMailBase::RemoveExpiredMails remove mail Ok, userId={0} instanceId={1}", m_compBasicBase._0024ojD(), mail.InstanceId);
				_0024JMb.Add(mail.InstanceId);
				num++;
			}
		}
		if (_0024JMb.Count > 0 && _0024jMb != null)
		{
			_0024jMb(_0024JMb);
		}
		_0024bzB();
		return num;
	}

	private void _0024bzB()
	{
		m_mailNearestExpireTime = DateTime.MaxValue;
		DateTime dateTime = m_compBasicBase._0024NTd();
		foreach (Mail mail in m_dcBase.GetMails())
		{
			TimeSpan timeSpan = mail._0024RHd(dateTime);
			DateTime dateTime2 = ((!(timeSpan > DateTime.MaxValue - dateTime)) ? dateTime.Add(timeSpan) : DateTime.MaxValue);
			if (m_mailNearestExpireTime > dateTime2)
			{
				m_mailNearestExpireTime = dateTime2;
			}
		}
	}
}
