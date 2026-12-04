using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class MailSimplePOD : IPOD
{
	public static readonly Func<MailSimplePOD> FACTORY = () => new MailSimplePOD();

	public static Func<MailSimplePOD> DynamicFactory = FACTORY;

	public long id;

	public int cid;

	public string title;

	public string sender;

	public bool isRead;

	public bool canGetItem;

	public long createTime;

	public long expireTime;

	private List<ItemShowPOD> m_itemList;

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

	public MailSimplePOD()
	{
	}

	public MailSimplePOD(long id, int cid, string title, string sender, bool isRead, bool canGetItem, long createTime, long expireTime, List<ItemShowPOD> itemList)
	{
		this.id = id;
		this.cid = cid;
		this.title = title;
		this.sender = sender;
		this.isRead = isRead;
		this.canGetItem = canGetItem;
		this.createTime = createTime;
		this.expireTime = expireTime;
		m_itemList = itemList;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(id);
		_out.Write_int(cid);
		_out.Write_string(title);
		_out.Write_string(sender);
		_out.Write_boolean(isRead);
		_out.Write_boolean(canGetItem);
		_out.Write_long(createTime);
		_out.Write_long(expireTime);
		_out.Write_list_pod(m_itemList);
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
		canGetItem = _in.Read_boolean();
		if (!_in.HasRemaining())
		{
			return;
		}
		createTime = _in.Read_long();
		if (_in.HasRemaining())
		{
			expireTime = _in.Read_long();
			if (_in.HasRemaining())
			{
				m_itemList = _in.Read_list_pod(ItemShowPOD.DynamicFactory);
			}
		}
	}

	public MailSimplePOD Clone()
	{
		MailSimplePOD mailSimplePOD = DynamicFactory();
		mailSimplePOD.id = id;
		mailSimplePOD.cid = cid;
		mailSimplePOD.title = title;
		mailSimplePOD.sender = sender;
		mailSimplePOD.isRead = isRead;
		mailSimplePOD.canGetItem = canGetItem;
		mailSimplePOD.createTime = createTime;
		mailSimplePOD.expireTime = expireTime;
		if (m_itemList != null)
		{
			mailSimplePOD.m_itemList = m_itemList.ConvertAll((ItemShowPOD o) => o?.Clone());
		}
		return mailSimplePOD;
	}

	public void Clear()
	{
		id = 0L;
		cid = 0;
		title = null;
		sender = null;
		isRead = false;
		canGetItem = false;
		createTime = 0L;
		expireTime = 0L;
		m_itemList = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MailSimplePOD [");
		stringBuilder.Append("id=");
		stringBuilder.Append(id);
		stringBuilder.Append(", cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", title=");
		stringBuilder.Append(title);
		stringBuilder.Append(", sender=");
		stringBuilder.Append(sender);
		stringBuilder.Append(", isRead=");
		stringBuilder.Append(isRead);
		stringBuilder.Append(", canGetItem=");
		stringBuilder.Append(canGetItem);
		stringBuilder.Append(", createTime=");
		stringBuilder.Append(createTime);
		stringBuilder.Append(", expireTime=");
		stringBuilder.Append(expireTime);
		stringBuilder.Append(", itemList=");
		stringBuilder.Append(ListExtensions.ToString(m_itemList));
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
