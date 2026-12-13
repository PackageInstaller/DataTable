using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompMail : GamePlayerCompMailBase, IGamePlayerCompMail, IGamePlayerMail, IGamePlayerMailBase, IGamePlayerCompMailBase, IGamePlayerComp
{
	public GamePlayerCompMail(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public void _0024tXd(List<Mail> _1)
	{
		m_dcBase.ClearInitedData();
		foreach (Mail item in _1)
		{
			m_dcBase.AddMail(item);
		}
		_0024AzB();
	}

	public void _0024TXd()
	{
		foreach (Mail mail in m_dcBase.GetMails())
		{
			if (_0024GxD(mail.InstanceId, out var _))
			{
				_0024hxD(mail.InstanceId);
			}
		}
	}

	public bool _0024uXd(out int _1)
	{
		foreach (Mail mail in m_dcBase.GetMails())
		{
			if (_0024GxD(mail.InstanceId, out var _))
			{
				_1 = 0;
				return true;
			}
		}
		_1 = 3806;
		return false;
	}

	public void _0024UXd(List<ulong> _1)
	{
		foreach (ulong item in _1)
		{
			m_dcBase.RemoveMail(item);
		}
	}
}
