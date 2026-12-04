using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class MailPOD : IPOD
{
	public static readonly Func<MailPOD> FACTORY = () => new MailPOD();

	public static Func<MailPOD> DynamicFactory = FACTORY;

	public long id;

	public int cid;

	public string title;

	public string content;

	public string sender;

	public bool isRead;

	public bool isGotItem;

	private List<ItemShowPOD> m_itemList;

	public long createTime;

	public long expireTime;

	public List<ItemShowPOD> itemList
	{
		get
		{
			if (m_itemList == null)
			{
				m_itemList = new List<ItemShowPOD>();
			}
			return m_itemList;
		}
		private set
		{
			m_itemList = value;
		}
	}

	public List<ItemShowPOD> unsafe_itemList
	{
		get
		{
			return m_itemList;
		}
		set
		{
			m_itemList = value;
		}
	}

	public MailPOD()
	{
	}

	public MailPOD(long id, int cid, string title, string content, string sender, bool isRead, bool isGotItem, List<ItemShowPOD> itemList, long createTime, long expireTime)
	{
		this.id = id;
		this.cid = cid;
		this.title = title;
		this.content = content;
		this.sender = sender;
		this.isRead = isRead;
		this.isGotItem = isGotItem;
		m_itemList = itemList;
		this.createTime = createTime;
		this.expireTime = expireTime;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(id);
		_out.Write_int(cid);
		_out.Write_string(title);
		_out.Write_string(content);
		_out.Write_string(sender);
		_out.Write_boolean(isRead);
		_out.Write_boolean(isGotItem);
		_out.Write_list_pod(m_itemList);
		_out.Write_long(createTime);
		_out.Write_long(expireTime);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		id = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		cid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		title = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		content = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		sender = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		isRead = _in.Read_boolean();
		if (!_in.HasRemaining())
		{
			return;
		}
		isGotItem = _in.Read_boolean();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_itemList = _in.Read_list_pod(ItemShowPOD.DynamicFactory);
		if (_in.HasRemaining())
		{
			createTime = _in.Read_long();
			if (_in.HasRemaining())
			{
				expireTime = _in.Read_long();
			}
		}
	}

	public MailPOD Clone()
	{
		MailPOD mailPOD = DynamicFactory();
		mailPOD.id = id;
		mailPOD.cid = cid;
		mailPOD.title = title;
		mailPOD.content = content;
		mailPOD.sender = sender;
		mailPOD.isRead = isRead;
		mailPOD.isGotItem = isGotItem;
		if (m_itemList != null)
		{
			mailPOD.m_itemList = m_itemList.ConvertAll((ItemShowPOD o) => o?.Clone());
		}
		mailPOD.createTime = createTime;
		mailPOD.expireTime = expireTime;
		return mailPOD;
	}

	public void Clear()
	{
		id = 0L;
		cid = 0;
		title = null;
		content = null;
		sender = null;
		isRead = false;
		isGotItem = false;
		m_itemList = null;
		createTime = 0L;
		expireTime = 0L;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MailPOD [");
		stringBuilder.Append("id=");
		stringBuilder.Append(id);
		stringBuilder.Append(", cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", title=");
		stringBuilder.Append(title);
		stringBuilder.Append(", content=");
		stringBuilder.Append(content);
		stringBuilder.Append(", sender=");
		stringBuilder.Append(sender);
		stringBuilder.Append(", isRead=");
		stringBuilder.Append(isRead);
		stringBuilder.Append(", isGotItem=");
		stringBuilder.Append(isGotItem);
		stringBuilder.Append(", itemList=");
		stringBuilder.Append(ListExtensions.ToString(m_itemList));
		stringBuilder.Append(", createTime=");
		stringBuilder.Append(createTime);
		stringBuilder.Append(", expireTime=");
		stringBuilder.Append(expireTime);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
