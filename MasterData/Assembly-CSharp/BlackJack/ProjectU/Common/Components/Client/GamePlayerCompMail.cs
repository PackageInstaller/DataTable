using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompMail : GamePlayerCompMailBase, IGamePlayerCompMail, IGamePlayerMail, IGamePlayerMailBase, IGamePlayerCompMailBase, IGamePlayerComp
{
	public GamePlayerCompMail(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public void _0024vYd(List<Mail> p1)
	{
		m_dcBase.ClearInitedData();
		foreach (Mail item in p1)
		{
			m_dcBase.AddMail(item);
		}
		_0024mZB();
	}

	public void _0024VYd()
	{
		foreach (Mail mail in m_dcBase.GetMails())
		{
			if (_0024IyD(mail.InstanceId, out var _))
			{
				_0024jyD(mail.InstanceId);
			}
		}
	}

	public bool _0024wYd(out int p1)
	{
		foreach (Mail mail in m_dcBase.GetMails())
		{
			if (_0024IyD(mail.InstanceId, out var _))
			{
				p1 = 0;
				return true;
			}
		}
		p1 = 3806;
		return false;
	}

	public void _0024WYd(List<ulong> p1)
	{
		foreach (ulong item in p1)
		{
			m_dcBase.RemoveMail(item);
		}
	}
}
