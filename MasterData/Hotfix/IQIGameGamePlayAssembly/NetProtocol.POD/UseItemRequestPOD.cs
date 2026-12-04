using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class UseItemRequestPOD : IPOD
{
	public static readonly Func<UseItemRequestPOD> FACTORY = () => new UseItemRequestPOD();

	public static Func<UseItemRequestPOD> DynamicFactory = FACTORY;

	public long itemId;

	public int itemCid;

	public int num;

	private List<int> m_chooses;

	public List<int> chooses
	{
		get
		{
			if (m_chooses == null)
			{
				m_chooses = new List<int>();
			}
			return m_chooses;
		}
		private set
		{
			m_chooses = value;
		}
	}

	public List<int> unsafe_chooses
	{
		get
		{
			return m_chooses;
		}
		set
		{
			m_chooses = value;
		}
	}

	public UseItemRequestPOD()
	{
	}

	public UseItemRequestPOD(long itemId, int itemCid, int num, List<int> chooses)
	{
		this.itemId = itemId;
		this.itemCid = itemCid;
		this.num = num;
		m_chooses = chooses;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(itemId);
		_out.Write_int(itemCid);
		_out.Write_int(num);
		_out.Write_list_int(m_chooses);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		itemId = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		itemCid = _in.Read_int();
		if (_in.HasRemaining())
		{
			num = _in.Read_int();
			if (_in.HasRemaining())
			{
				m_chooses = _in.Read_list_int();
			}
		}
	}

	public UseItemRequestPOD Clone()
	{
		UseItemRequestPOD useItemRequestPOD = DynamicFactory();
		useItemRequestPOD.itemId = itemId;
		useItemRequestPOD.itemCid = itemCid;
		useItemRequestPOD.num = num;
		if (m_chooses != null)
		{
			useItemRequestPOD.m_chooses = new List<int>(m_chooses);
		}
		return useItemRequestPOD;
	}

	public void Clear()
	{
		itemId = 0L;
		itemCid = 0;
		num = 0;
		m_chooses = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("UseItemRequestPOD [");
		stringBuilder.Append("itemId=");
		stringBuilder.Append(itemId);
		stringBuilder.Append(", itemCid=");
		stringBuilder.Append(itemCid);
		stringBuilder.Append(", num=");
		stringBuilder.Append(num);
		stringBuilder.Append(", chooses=");
		stringBuilder.Append(ListExtensions.ToString(m_chooses));
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
