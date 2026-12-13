using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace ProjectU.LogicComp.DC.Base;

public class MailDataContainerBase : IMailDataContainerBase
{
	protected List<Mail> m_mailCache = new List<Mail>(100);

	protected MailDataSectionBase m_ds;

	public void Init(MailDataSectionBase _1)
	{
		m_ds = _1;
	}

	public void ClearInitedData()
	{
		m_ds.m_mailCache._0024bnb();
		m_ds.m_instanceId2CacheIndex.Clear();
	}

	public Mail AddMail(Mail _1)
	{
		int value = m_ds.m_mailCache._0024yMb(_1);
		m_ds.m_instanceId2CacheIndex.Add(_1.InstanceId, value);
		m_ds._0024scd();
		return _1;
	}

	public void RemoveMail(ulong _1)
	{
		if (m_ds.m_instanceId2CacheIndex.ContainsKey(_1))
		{
			int num = m_ds.m_instanceId2CacheIndex.get_Item(_1);
			m_ds.m_mailCache._0024zMb(num);
			m_ds._0024scd();
		}
	}

	public void ClearMailBox()
	{
		m_ds.m_mailCache._0024bnb();
		m_ds.m_instanceId2CacheIndex.Clear();
		m_ds._0024scd();
	}

	public Mail FindMailByTemplateId(int _1)
	{
		foreach (Mail item in m_ds.m_mailCache._0024cnb())
		{
			if (item._0024Rdd() == _1)
			{
				return item;
			}
		}
		return null;
	}

	public Mail FindMail(ulong _1)
	{
		if (m_ds.m_instanceId2CacheIndex.ContainsKey(_1))
		{
			int num = m_ds.m_instanceId2CacheIndex.get_Item(_1);
			return m_ds.m_mailCache._0024Anb(num).Data;
		}
		return null;
	}

	public void ReadMail(ulong _1, DateTime _1)
	{
		if (m_ds.m_instanceId2CacheIndex.ContainsKey(_1))
		{
			int num = m_ds.m_instanceId2CacheIndex.get_Item(_1);
			UpdateCache<Mail> updateCache = m_ds.m_mailCache._0024Anb(num);
			updateCache.Data._0024kjb();
			updateCache.Data.ReadTime = _1;
			updateCache.Dirty = true;
			m_ds._0024scd();
		}
	}

	public void SetGotAttachments(ulong _1)
	{
		if (m_ds.m_instanceId2CacheIndex.ContainsKey(_1))
		{
			int num = m_ds.m_instanceId2CacheIndex.get_Item(_1);
			UpdateCache<Mail> updateCache = m_ds.m_mailCache._0024Anb(num);
			updateCache.Data._0024jjb();
			updateCache.Dirty = true;
			m_ds._0024scd();
		}
	}

	public void SetGlobalMailId(int _1)
	{
		m_ds.m_globalMailId = _1;
		m_ds._0024scd();
	}

	public int GlobalMailId()
	{
		return m_ds.m_globalMailId;
	}

	public Mail GetFirstMail()
	{
		Mail mail = null;
		foreach (Mail item in m_ds.m_mailCache._0024cnb())
		{
			if (mail == null)
			{
				mail = item;
			}
			else if (mail.SendTime > item.SendTime)
			{
				mail = item;
			}
		}
		return mail;
	}

	public int GetMailBoxSize()
	{
		return m_ds.m_mailCache.ValidCount;
	}

	public List<Mail> GetMails()
	{
		return m_ds.m_mailCache._0024Bnb();
	}
}
