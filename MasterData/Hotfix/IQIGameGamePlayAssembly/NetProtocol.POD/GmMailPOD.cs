using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class GmMailPOD : IPOD
{
	public static readonly Func<GmMailPOD> FACTORY = () => new GmMailPOD();

	public static Func<GmMailPOD> DynamicFactory = FACTORY;

	public int id;

	public string title;

	public string content;

	public string sender;

	public long createTime;

	public long endTime;

	private List<int> m_itemList;

	public bool isAllPlayer;

	public bool isAllTime;

	private List<long> m_target;

	public int levelLimit;

	public int payPoint;

	public string channelIds;

	public List<int> itemList
	{
		get
		{
			if (m_itemList == null)
			{
				m_itemList = new List<int>();
			}
			return m_itemList;
		}
		private set
		{
			m_itemList = value;
		}
	}

	public List<int> unsafe_itemList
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

	public List<long> target
	{
		get
		{
			if (m_target == null)
			{
				m_target = new List<long>();
			}
			return m_target;
		}
		private set
		{
			m_target = value;
		}
	}

	public List<long> unsafe_target
	{
		get
		{
			return m_target;
		}
		set
		{
			m_target = value;
		}
	}

	public GmMailPOD()
	{
	}

	public GmMailPOD(int id, string title, string content, string sender, long createTime, long endTime, List<int> itemList, bool isAllPlayer, bool isAllTime, List<long> target, int levelLimit, int payPoint, string channelIds)
	{
		this.id = id;
		this.title = title;
		this.content = content;
		this.sender = sender;
		this.createTime = createTime;
		this.endTime = endTime;
		m_itemList = itemList;
		this.isAllPlayer = isAllPlayer;
		this.isAllTime = isAllTime;
		m_target = target;
		this.levelLimit = levelLimit;
		this.payPoint = payPoint;
		this.channelIds = channelIds;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(id);
		_out.Write_string(title);
		_out.Write_string(content);
		_out.Write_string(sender);
		_out.Write_long(createTime);
		_out.Write_long(endTime);
		_out.Write_list_int(m_itemList);
		_out.Write_boolean(isAllPlayer);
		_out.Write_boolean(isAllTime);
		_out.Write_list_long(m_target);
		_out.Write_int(levelLimit);
		_out.Write_int(payPoint);
		_out.Write_string(channelIds);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		id = _in.Read_int();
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
		createTime = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		endTime = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_itemList = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		isAllPlayer = _in.Read_boolean();
		if (!_in.HasRemaining())
		{
			return;
		}
		isAllTime = _in.Read_boolean();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_target = _in.Read_list_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		levelLimit = _in.Read_int();
		if (_in.HasRemaining())
		{
			payPoint = _in.Read_int();
			if (_in.HasRemaining())
			{
				channelIds = _in.Read_string();
			}
		}
	}

	public GmMailPOD Clone()
	{
		GmMailPOD gmMailPOD = DynamicFactory();
		gmMailPOD.id = id;
		gmMailPOD.title = title;
		gmMailPOD.content = content;
		gmMailPOD.sender = sender;
		gmMailPOD.createTime = createTime;
		gmMailPOD.endTime = endTime;
		if (m_itemList != null)
		{
			gmMailPOD.m_itemList = new List<int>(m_itemList);
		}
		gmMailPOD.isAllPlayer = isAllPlayer;
		gmMailPOD.isAllTime = isAllTime;
		if (m_target != null)
		{
			gmMailPOD.m_target = new List<long>(m_target);
		}
		gmMailPOD.levelLimit = levelLimit;
		gmMailPOD.payPoint = payPoint;
		gmMailPOD.channelIds = channelIds;
		return gmMailPOD;
	}

	public void Clear()
	{
		id = 0;
		title = null;
		content = null;
		sender = null;
		createTime = 0L;
		endTime = 0L;
		m_itemList = null;
		isAllPlayer = false;
		isAllTime = false;
		m_target = null;
		levelLimit = 0;
		payPoint = 0;
		channelIds = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("GmMailPOD [");
		stringBuilder.Append("id=");
		stringBuilder.Append(id);
		stringBuilder.Append(", title=");
		stringBuilder.Append(title);
		stringBuilder.Append(", content=");
		stringBuilder.Append(content);
		stringBuilder.Append(", sender=");
		stringBuilder.Append(sender);
		stringBuilder.Append(", createTime=");
		stringBuilder.Append(createTime);
		stringBuilder.Append(", endTime=");
		stringBuilder.Append(endTime);
		stringBuilder.Append(", itemList=");
		stringBuilder.Append(ListExtensions.ToString(m_itemList));
		stringBuilder.Append(", isAllPlayer=");
		stringBuilder.Append(isAllPlayer);
		stringBuilder.Append(", isAllTime=");
		stringBuilder.Append(isAllTime);
		stringBuilder.Append(", target=");
		stringBuilder.Append(ListExtensions.ToString(m_target));
		stringBuilder.Append(", levelLimit=");
		stringBuilder.Append(levelLimit);
		stringBuilder.Append(", payPoint=");
		stringBuilder.Append(payPoint);
		stringBuilder.Append(", channelIds=");
		stringBuilder.Append(channelIds);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
