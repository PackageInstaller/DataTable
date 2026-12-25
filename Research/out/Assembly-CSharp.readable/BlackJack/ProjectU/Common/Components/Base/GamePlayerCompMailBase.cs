using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ProjectU.Common.OperatorLog;
using ProjectU.LogicComp.DC.Base;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompMailBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompMailBase, IGamePlayerMailBase, IGamePlayerComp
{
	protected GamePlayerCompBasicCtxBase m_compBasicBase;

	protected GamePlayerCompBagBase m_compBagBase;

	protected IOperateLog m_operateLog;

	protected IMailDataContainerBase m_dcBase;

	[CompilerGenerated]
	private Action<List<ulong>> _0024Gnb;

	private List<ulong> _0024hnb = new List<ulong>();

	protected DateTime m_mailNearestExpireTime = DateTime.MaxValue;

	public event Action<List<ulong>> EventOnRemoveMail
	{
		[CompilerGenerated]
		add
		{
			Action<List<ulong>> action = _0024Gnb;
			Action<List<ulong>> action2;
			do
			{
				action2 = action;
				Action<List<ulong>> value2 = (Action<List<ulong>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Gnb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<List<ulong>> action = _0024Gnb;
			Action<List<ulong>> action2;
			do
			{
				action2 = action;
				Action<List<ulong>> value2 = (Action<List<ulong>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Gnb, value2, action2);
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
		m_dcBase = _0024NrB()._0024ard();
		m_compBasicBase = _0024NrB()._0024aQD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024NrB()._0024aQD<GamePlayerCompBagBase>("Bag");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024MZB();
		return true;
	}

	public override void _0024FVd(uint p1)
	{
		base._0024FVd(p1);
		_0024mZB();
	}

	public List<Mail> _0024hyD()
	{
		_0024mZB();
		return m_dcBase.GetMails();
	}

	public Mail _0024HyD(ulong p1)
	{
		return m_dcBase.FindMail(p1);
	}

	public virtual bool _0024Pie(Mail p1, out int p2)
	{
		if (p1 == null)
		{
			p2 = 3802;
			return false;
		}
		if (_0024HyD(p1.InstanceId) != null)
		{
			p2 = 3809;
			return false;
		}
		DateTime p3 = m_compBasicBase._0024PUd();
		if (p1._0024tJb(p3))
		{
			p2 = 3801;
			return false;
		}
		p2 = 0;
		return true;
	}

	public virtual bool _0024GyD(Mail p1, out int p2)
	{
		if (_0024KZB())
		{
			_0024kZB();
		}
		m_dcBase.AddMail(p1);
		_0024mZB();
		_0024MZB();
		_0024OrB("AddMail ok,userId={0} {1}", m_compBasicBase._0024qkD(), p1._0024QJb());
		p2 = 0;
		return true;
	}

	private void _0024kZB()
	{
		Mail firstMail = m_dcBase.GetFirstMail();
		if (firstMail != null)
		{
			m_dcBase.RemoveMail(firstMail.InstanceId);
			_0024OrB("GamePlayerCompMailBase::RemoveEarliestMail remove mail Ok, userId={0} instanceId={1}", m_compBasicBase._0024qkD(), firstMail.InstanceId);
		}
	}

	public bool _0024KZB()
	{
		return m_dcBase.GetMailBoxSize() == 100;
	}

	public bool _0024lZB(ulong p1, out int p2)
	{
		if (m_dcBase.FindMail(p1) == null)
		{
			p2 = 3802;
			return false;
		}
		m_dcBase.RemoveMail(p1);
		_0024OrB("GamePlayerCompMailBase::RemoveMail remove mail Ok, userId={0} instanceId={1}", m_compBasicBase._0024qkD(), p1);
		_0024MZB();
		p2 = 0;
		return true;
	}

	public bool _0024LZB(ulong p1, out int p2)
	{
		Mail mail = m_dcBase.FindMail(p1);
		if (mail == null)
		{
			p2 = 3802;
			return false;
		}
		DateTime p3 = m_compBasicBase._0024PUd();
		if (mail._0024tJb(p3))
		{
			m_dcBase.RemoveMail(p1);
			_0024OrB("GamePlayerCompMailBase::CanReadMail remove mail Ok, userId={0} instanceId={1}", m_compBasicBase._0024qkD(), p1);
			p2 = 3801;
			return false;
		}
		if (mail._0024sJb())
		{
			p2 = 3807;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024iyD(ulong p1, out int p2)
	{
		if (!_0024LZB(p1, out p2))
		{
			return false;
		}
		m_dcBase.FindMail(p1);
		m_dcBase.ReadMail(p1, m_compBasicBase._0024PUd());
		_0024mZB();
		_0024MZB();
		p2 = 0;
		return true;
	}

	public bool _0024IyD(ulong p1, out int p2, bool p3 = true)
	{
		Mail mail = m_dcBase.FindMail(p1);
		if (mail == null)
		{
			p2 = 3802;
			return false;
		}
		DateTime p4 = m_compBasicBase._0024PUd();
		if (mail._0024tJb(p4))
		{
			p2 = 3801;
			return false;
		}
		if (!mail._0024SId())
		{
			p2 = 3804;
			return false;
		}
		if (mail._0024rJb())
		{
			p2 = 3805;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p2 = 3001;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024jyD(ulong p1)
	{
		Mail mail = m_dcBase.FindMail(p1);
		if (mail != null)
		{
			if (mail._0024vId())
			{
				_0024OrB("GamePlayerCompMailBase::OnReceiveAttachments remove mail Ok, userId={0} instanceId={1}", m_compBasicBase._0024qkD(), p1);
				m_dcBase.RemoveMail(p1);
			}
			else
			{
				m_dcBase.SetGotAttachments(p1);
				_0024MZB();
			}
		}
	}

	public bool _0024JyD(out int p1)
	{
		bool flag = false;
		foreach (Mail mail in m_dcBase.GetMails())
		{
			if (mail != null && mail._0024sJb() && (!mail._0024SId() || mail._0024rJb()))
			{
				m_dcBase.RemoveMail(mail.InstanceId);
				_0024OrB("GamePlayerCompMailBase::RemoveAllReadMail remove mail Ok, userId={0} instanceId={1}", m_compBasicBase._0024qkD(), mail.InstanceId);
				flag = true;
			}
		}
		if (!flag)
		{
			p1 = 3811;
			return false;
		}
		_0024MZB();
		p1 = 0;
		return true;
	}

	protected int _0024mZB()
	{
		if (m_compBasicBase._0024PUd() < m_mailNearestExpireTime)
		{
			return 0;
		}
		_0024hnb.Clear();
		int num = 0;
		DateTime p = m_compBasicBase._0024PUd();
		foreach (Mail mail in m_dcBase.GetMails())
		{
			if (mail._0024tJb(p))
			{
				m_dcBase.RemoveMail(mail.InstanceId);
				_0024OrB("GamePlayerCompMailBase::RemoveExpiredMails remove mail Ok, userId={0} instanceId={1}", m_compBasicBase._0024qkD(), mail.InstanceId);
				_0024hnb.Add(mail.InstanceId);
				num++;
			}
		}
		if (_0024hnb.Count > 0 && _0024Gnb != null)
		{
			_0024Gnb(_0024hnb);
		}
		_0024MZB();
		return num;
	}

	private void _0024MZB()
	{
		m_mailNearestExpireTime = DateTime.MaxValue;
		DateTime dateTime = m_compBasicBase._0024PUd();
		foreach (Mail mail in m_dcBase.GetMails())
		{
			TimeSpan timeSpan = mail._0024TId(dateTime);
			DateTime dateTime2 = ((!(timeSpan > DateTime.MaxValue - dateTime)) ? dateTime.Add(timeSpan) : DateTime.MaxValue);
			if (m_mailNearestExpireTime > dateTime2)
			{
				m_mailNearestExpireTime = dateTime2;
			}
		}
	}
}
