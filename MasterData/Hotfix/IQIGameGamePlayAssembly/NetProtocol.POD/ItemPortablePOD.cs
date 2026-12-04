using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class ItemPortablePOD : IPOD
{
	public static readonly Func<ItemPortablePOD> FACTORY = () => new ItemPortablePOD();

	public static Func<ItemPortablePOD> DynamicFactory = FACTORY;

	public int level;

	private List<int> m_parts;

	public bool view;

	public List<int> parts
	{
		get
		{
			if (m_parts == null)
			{
				m_parts = new List<int>();
			}
			return m_parts;
		}
		private set
		{
			m_parts = value;
		}
	}

	public List<int> unsafe_parts
	{
		get
		{
			return m_parts;
		}
		set
		{
			m_parts = value;
		}
	}

	public ItemPortablePOD()
	{
	}

	public ItemPortablePOD(int level, List<int> parts, bool view)
	{
		this.level = level;
		m_parts = parts;
		this.view = view;
	}

	public void Serial(SOutputStream _out)
	{
		if (level != 0)
		{
			_out.WriteByte(1);
			_out.Write_int(level);
		}
		if (m_parts != null)
		{
			_out.WriteByte(2);
			_out.Write_list_int(m_parts);
		}
		if (view)
		{
			_out.WriteByte(3);
			_out.Write_boolean(view);
		}
	}

	public void UnSerial(SInputStream _in)
	{
		while (_in.HasRemaining())
		{
			switch ((int)_in.ReadByte())
			{
			case 1:
				level = _in.Read_int();
				break;
			case 2:
				m_parts = _in.Read_list_int();
				break;
			case 3:
				view = _in.Read_boolean();
				break;
			default:
				_in.SkipBinary();
				break;
			}
		}
	}

	public ItemPortablePOD Clone()
	{
		ItemPortablePOD itemPortablePOD = DynamicFactory();
		itemPortablePOD.level = level;
		if (m_parts != null)
		{
			itemPortablePOD.m_parts = new List<int>(m_parts);
		}
		itemPortablePOD.view = view;
		return itemPortablePOD;
	}

	public void Clear()
	{
		level = 0;
		m_parts = null;
		view = false;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ItemPortablePOD [");
		stringBuilder.Append("level=");
		stringBuilder.Append(level);
		stringBuilder.Append(", parts=");
		stringBuilder.Append(ListExtensions.ToString(m_parts));
		stringBuilder.Append(", view=");
		stringBuilder.Append(view);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
