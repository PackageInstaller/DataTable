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
	private Action<List<ulong>> _0024HKb;

	private List<ulong> _0024iKb = new List<ulong>();

	protected DateTime m_mailNearestExpireTime = DateTime.MaxValue;

	public event Action<List<ulong>> EventOnRemoveMail
	{
		[CompilerGenerated]
		add
		{
			Action<List<ulong>> action = _0024HKb;
			Action<List<ulong>> action2;
			do
			{
				action2 = action;
				Action<List<ulong>> value2 = (Action<List<ulong>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024HKb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<List<ulong>> action = _0024HKb;
			Action<List<ulong>> action2;
			do
			{
				action2 = action;
				Action<List<ulong>> value2 = (Action<List<ulong>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024HKb, value2, action2);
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
		m_dcBase = _0024kPB()._0024vld();
		m_compBasicBase = _0024kPB()._0024ikD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024kPB()._0024ikD<GamePlayerCompBagBase>("Bag");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024byB();
		return true;
	}

	public override void _0024ZPd(uint _1)
	{
		base._0024ZPd(_1);
		_0024AyB();
	}

	public List<Mail> _0024NRD()
	{
		_0024AyB();
		return m_dcBase.GetMails();
	}

	public Mail _0024oRD(ulong _1)
	{
		return m_dcBase.FindMail(_1);
	}

	public virtual bool _0024Hbe(Mail _1, out int _1)
	{
		if (_1 == null)
		{
			_1 = 3802;
			return false;
		}
		if (_0024oRD(_1.InstanceId) != null)
		{
			_1 = 3809;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024Jpd();
		if (_1._0024Kjb(dateTime))
		{
			_1 = 3801;
			return false;
		}
		_1 = 0;
		return true;
	}

	public virtual bool _0024nRD(Mail _1, out int _1)
	{
		if (_0024zXB())
		{
			_0024YXB();
		}
		m_dcBase.AddMail(_1);
		_0024AyB();
		_0024byB();
		_0024lPB("AddMail ok,userId={0} {1}", m_compBasicBase._0024PeD(), _1._0024ijb());
		_1 = 0;
		return true;
	}

	private void _0024YXB()
	{
		Mail firstMail = m_dcBase.GetFirstMail();
		if (firstMail != null)
		{
			m_dcBase.RemoveMail(firstMail.InstanceId);
			_0024lPB("GamePlayerCompMailBase::RemoveEarliestMail remove mail Ok, userId={0} instanceId={1}", m_compBasicBase._0024PeD(), firstMail.InstanceId);
		}
	}

	public bool _0024zXB()
	{
		return m_dcBase.GetMailBoxSize() == 100;
	}

	public bool _0024ZXB(ulong _1, out int _1)
	{
		if (m_dcBase.FindMail(_1) == null)
		{
			_1 = 3802;
			return false;
		}
		m_dcBase.RemoveMail(_1);
		_0024lPB("GamePlayerCompMailBase::RemoveMail remove mail Ok, userId={0} instanceId={1}", m_compBasicBase._0024PeD(), _1);
		_0024byB();
		_1 = 0;
		return true;
	}

	public bool _0024ayB(ulong _1, out int _1)
	{
		Mail mail = m_dcBase.FindMail(_1);
		if (mail == null)
		{
			_1 = 3802;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024Jpd();
		if (mail._0024Kjb(dateTime))
		{
			m_dcBase.RemoveMail(_1);
			_0024lPB("GamePlayerCompMailBase::CanReadMail remove mail Ok, userId={0} instanceId={1}", m_compBasicBase._0024PeD(), _1);
			_1 = 3801;
			return false;
		}
		if (mail._0024Jjb())
		{
			_1 = 3807;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024ORD(ulong _1, out int _1)
	{
		if (!_0024ayB(_1, out _1))
		{
			return false;
		}
		m_dcBase.FindMail(_1);
		m_dcBase.ReadMail(_1, m_compBasicBase._0024Jpd());
		_0024AyB();
		_0024byB();
		_1 = 0;
		return true;
	}

	public bool _0024pRD(ulong _1, out int _1, bool _1 = true)
	{
		Mail mail = m_dcBase.FindMail(_1);
		if (mail == null)
		{
			_1 = 3802;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024Jpd();
		if (mail._0024Kjb(dateTime))
		{
			_1 = 3801;
			return false;
		}
		if (!mail._0024Odd())
		{
			_1 = 3804;
			return false;
		}
		if (mail._0024Ijb())
		{
			_1 = 3805;
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024PRD(ulong _1)
	{
		Mail mail = m_dcBase.FindMail(_1);
		if (mail != null)
		{
			if (mail._0024rdd())
			{
				_0024lPB("GamePlayerCompMailBase::OnReceiveAttachments remove mail Ok, userId={0} instanceId={1}", m_compBasicBase._0024PeD(), _1);
				m_dcBase.RemoveMail(_1);
			}
			else
			{
				m_dcBase.SetGotAttachments(_1);
				_0024byB();
			}
		}
	}

	public bool _0024qRD(out int _1)
	{
		bool flag = false;
		foreach (Mail mail in m_dcBase.GetMails())
		{
			if (mail != null && mail._0024Jjb() && (!mail._0024Odd() || mail._0024Ijb()))
			{
				m_dcBase.RemoveMail(mail.InstanceId);
				_0024lPB("GamePlayerCompMailBase::RemoveAllReadMail remove mail Ok, userId={0} instanceId={1}", m_compBasicBase._0024PeD(), mail.InstanceId);
				flag = true;
			}
		}
		if (!flag)
		{
			_1 = 3811;
			return false;
		}
		_0024byB();
		_1 = 0;
		return true;
	}

	protected int _0024AyB()
	{
		if (m_compBasicBase._0024Jpd() < m_mailNearestExpireTime)
		{
			return 0;
		}
		_0024iKb.Clear();
		int num = 0;
		DateTime dateTime = m_compBasicBase._0024Jpd();
		foreach (Mail mail in m_dcBase.GetMails())
		{
			if (mail._0024Kjb(dateTime))
			{
				m_dcBase.RemoveMail(mail.InstanceId);
				_0024lPB("GamePlayerCompMailBase::RemoveExpiredMails remove mail Ok, userId={0} instanceId={1}", m_compBasicBase._0024PeD(), mail.InstanceId);
				_0024iKb.Add(mail.InstanceId);
				num++;
			}
		}
		if (_0024iKb.Count > 0 && _0024HKb != null)
		{
			_0024HKb(_0024iKb);
		}
		_0024byB();
		return num;
	}

	private void _0024byB()
	{
		m_mailNearestExpireTime = DateTime.MaxValue;
		DateTime dateTime = m_compBasicBase._0024Jpd();
		foreach (Mail mail in m_dcBase.GetMails())
		{
			TimeSpan timeSpan = mail._0024Pdd(dateTime);
			DateTime dateTime2 = ((!(timeSpan > DateTime.MaxValue - dateTime)) ? dateTime.Add(timeSpan) : DateTime.MaxValue);
			if (m_mailNearestExpireTime > dateTime2)
			{
				m_mailNearestExpireTime = dateTime2;
			}
		}
	}
}
