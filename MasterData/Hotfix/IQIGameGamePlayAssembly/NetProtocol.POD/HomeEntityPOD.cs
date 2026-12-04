using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class HomeEntityPOD : IPOD
{
	public static readonly Func<HomeEntityPOD> FACTORY = () => new HomeEntityPOD();

	public static Func<HomeEntityPOD> DynamicFactory = FACTORY;

	public int id;

	public int cid;

	public int parentId;

	public int x;

	public int y;

	public int direction;

	public int floor;

	private Dictionary<int, int> m_customData;

	public Dictionary<int, int> customData
	{
		get
		{
			if (m_customData == null)
			{
				m_customData = new Dictionary<int, int>();
			}
			return m_customData;
		}
		private set
		{
			m_customData = value;
		}
	}

	public Dictionary<int, int> unsafe_customData
	{
		get
		{
			return m_customData;
		}
		set
		{
			m_customData = value;
		}
	}

	public HomeEntityPOD()
	{
	}

	public HomeEntityPOD(int id, int cid, int parentId, int x, int y, int direction, int floor, Dictionary<int, int> customData)
	{
		this.id = id;
		this.cid = cid;
		this.parentId = parentId;
		this.x = x;
		this.y = y;
		this.direction = direction;
		this.floor = floor;
		m_customData = customData;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(id);
		_out.Write_int(cid);
		_out.Write_int(parentId);
		_out.Write_int(x);
		_out.Write_int(y);
		_out.Write_int(direction);
		_out.Write_int(floor);
		_out.Write_map_int_int(m_customData);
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
		cid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		parentId = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		x = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		y = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		direction = _in.Read_int();
		if (_in.HasRemaining())
		{
			floor = _in.Read_int();
			if (_in.HasRemaining())
			{
				m_customData = _in.Read_map_int_int();
			}
		}
	}

	public HomeEntityPOD Clone()
	{
		HomeEntityPOD homeEntityPOD = DynamicFactory();
		homeEntityPOD.id = id;
		homeEntityPOD.cid = cid;
		homeEntityPOD.parentId = parentId;
		homeEntityPOD.x = x;
		homeEntityPOD.y = y;
		homeEntityPOD.direction = direction;
		homeEntityPOD.floor = floor;
		if (m_customData != null)
		{
			homeEntityPOD.m_customData = new Dictionary<int, int>(m_customData);
		}
		return homeEntityPOD;
	}

	public void Clear()
	{
		id = 0;
		cid = 0;
		parentId = 0;
		x = 0;
		y = 0;
		direction = 0;
		floor = 0;
		m_customData = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("HomeEntityPOD [");
		stringBuilder.Append("id=");
		stringBuilder.Append(id);
		stringBuilder.Append(", cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", parentId=");
		stringBuilder.Append(parentId);
		stringBuilder.Append(", x=");
		stringBuilder.Append(x);
		stringBuilder.Append(", y=");
		stringBuilder.Append(y);
		stringBuilder.Append(", direction=");
		stringBuilder.Append(direction);
		stringBuilder.Append(", floor=");
		stringBuilder.Append(floor);
		stringBuilder.Append(", customData=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_customData));
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
