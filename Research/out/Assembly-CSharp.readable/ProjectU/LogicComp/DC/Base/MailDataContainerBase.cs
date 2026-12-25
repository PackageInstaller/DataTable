using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace ProjectU.LogicComp.DC.Base;

public class MailDataContainerBase : IMailDataContainerBase
{
	protected List<Mail> m_mailCache = new List<Mail>(100);

	protected MailDataSectionBase m_ds;

	public void Init(MailDataSectionBase p1)
	{
		m_ds = p1;
	}

	public void ClearInitedData()
	{
		m_ds.m_mailCache._0024KNb();
		m_ds.m_instanceId2CacheIndex.Clear();
	}

	public Mail AddMail(Mail p1)
	{
		int value = m_ds.m_mailCache._0024HNb(p1);
		m_ds.m_instanceId2CacheIndex.Add(p1.InstanceId, value);
		m_ds._0024wHd();
		return p1;
	}

	public void RemoveMail(ulong p1)
	{
		if (m_ds.m_instanceId2CacheIndex.ContainsKey(p1))
		{
			int p2 = m_ds.m_instanceId2CacheIndex.get_Item(p1);
			m_ds.m_mailCache._0024INb(p2);
			m_ds._0024wHd();
		}
	}

	public void ClearMailBox()
	{
		m_ds.m_mailCache._0024KNb();
		m_ds.m_instanceId2CacheIndex.Clear();
		m_ds._0024wHd();
	}

	public Mail FindMailByTemplateId(int p1)
	{
		foreach (Mail item in m_ds.m_mailCache._0024LNb())
		{
			if (item._0024VId() == p1)
			{
				return item;
			}
		}
		return null;
	}

	public Mail FindMail(ulong p1)
	{
		if (m_ds.m_instanceId2CacheIndex.ContainsKey(p1))
		{
			int p2 = m_ds.m_instanceId2CacheIndex.get_Item(p1);
			return m_ds.m_mailCache._0024kNb(p2).Data;
		}
		return null;
	}

	public void ReadMail(ulong p1, DateTime p2)
	{
		if (m_ds.m_instanceId2CacheIndex.ContainsKey(p1))
		{
			int p3 = m_ds.m_instanceId2CacheIndex.get_Item(p1);
			UpdateCache<Mail> updateCache = m_ds.m_mailCache._0024kNb(p3);
			updateCache.Data._0024SJb();
			updateCache.Data.ReadTime = p2;
			updateCache.Dirty = true;
			m_ds._0024wHd();
		}
	}

	public void SetGotAttachments(ulong p1)
	{
		if (m_ds.m_instanceId2CacheIndex.ContainsKey(p1))
		{
			int p2 = m_ds.m_instanceId2CacheIndex.get_Item(p1);
			UpdateCache<Mail> updateCache = m_ds.m_mailCache._0024kNb(p2);
			updateCache.Data._0024RJb();
			updateCache.Dirty = true;
			m_ds._0024wHd();
		}
	}

	public void SetGlobalMailId(int p1)
	{
		m_ds.m_globalMailId = p1;
		m_ds._0024wHd();
	}

	public int GlobalMailId()
	{
		return m_ds.m_globalMailId;
	}

	public Mail GetFirstMail()
	{
		Mail mail = null;
		foreach (Mail item in m_ds.m_mailCache._0024LNb())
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
		return m_ds.m_mailCache._0024lNb();
	}
}
