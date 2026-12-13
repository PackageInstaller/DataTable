using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompMail : GamePlayerCompMailBase, IGamePlayerCompMail, IGamePlayerMail, IGamePlayerMailBase, IGamePlayerCompMailBase, IGamePlayerComp
{
	public GamePlayerCompMail(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public void _0024Otd(List<Mail> _1)
	{
		m_dcBase.ClearInitedData();
		foreach (Mail item in _1)
		{
			m_dcBase.AddMail(item);
		}
		_0024AyB();
	}

	public void _0024ptd()
	{
		foreach (Mail mail in m_dcBase.GetMails())
		{
			if (_0024pRD(mail.InstanceId, out var _))
			{
				_0024PRD(mail.InstanceId);
			}
		}
	}

	public bool _0024Ptd(out int _1)
	{
		foreach (Mail mail in m_dcBase.GetMails())
		{
			if (_0024pRD(mail.InstanceId, out var _))
			{
				_1 = 0;
				return true;
			}
		}
		_1 = 3806;
		return false;
	}

	public void _0024qtd(List<ulong> _1)
	{
		foreach (ulong item in _1)
		{
			m_dcBase.RemoveMail(item);
		}
	}
}
