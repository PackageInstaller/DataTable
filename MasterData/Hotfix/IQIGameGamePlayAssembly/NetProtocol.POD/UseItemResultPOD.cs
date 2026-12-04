using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class UseItemResultPOD : IPOD
{
	public static readonly Func<UseItemResultPOD> FACTORY = () => new UseItemResultPOD();

	public static Func<UseItemResultPOD> DynamicFactory = FACTORY;

	private List<ItemShowPOD> m_addItems;

	private Dictionary<int, long> m_itemCdInfo;

	public List<ItemShowPOD> addItems
	{
		get
		{
			if (m_addItems == null)
			{
				m_addItems = new List<ItemShowPOD>();
			}
			return m_addItems;
		}
		private set
		{
			m_addItems = value;
		}
	}

	public List<ItemShowPOD> unsafe_addItems
	{
		get
		{
			return m_addItems;
		}
		set
		{
			m_addItems = value;
		}
	}

	public Dictionary<int, long> itemCdInfo
	{
		get
		{
			if (m_itemCdInfo == null)
			{
				m_itemCdInfo = new Dictionary<int, long>();
			}
			return m_itemCdInfo;
		}
		private set
		{
			m_itemCdInfo = value;
		}
	}

	public Dictionary<int, long> unsafe_itemCdInfo
	{
		get
		{
			return m_itemCdInfo;
		}
		set
		{
			m_itemCdInfo = value;
		}
	}

	public UseItemResultPOD()
	{
	}

	public UseItemResultPOD(List<ItemShowPOD> addItems, Dictionary<int, long> itemCdInfo)
	{
		m_addItems = addItems;
		m_itemCdInfo = itemCdInfo;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_list_pod(m_addItems);
		_out.Write_map_int_long(m_itemCdInfo);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			m_addItems = _in.Read_list_pod(ItemShowPOD.DynamicFactory);
			if (_in.HasRemaining())
			{
				m_itemCdInfo = _in.Read_map_int_long();
			}
		}
	}

	public UseItemResultPOD Clone()
	{
		UseItemResultPOD useItemResultPOD = DynamicFactory();
		if (m_addItems != null)
		{
			useItemResultPOD.m_addItems = m_addItems.ConvertAll((ItemShowPOD o) => o?.Clone());
		}
		if (m_itemCdInfo != null)
		{
			useItemResultPOD.m_itemCdInfo = new Dictionary<int, long>(m_itemCdInfo);
		}
		return useItemResultPOD;
	}

	public void Clear()
	{
		m_addItems = null;
		m_itemCdInfo = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("UseItemResultPOD [");
		stringBuilder.Append("addItems=");
		stringBuilder.Append(ListExtensions.ToString(m_addItems));
		stringBuilder.Append(", itemCdInfo=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_itemCdInfo));
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
