using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class ShopPOD : IPOD
{
	public static readonly Func<ShopPOD> FACTORY = () => new ShopPOD();

	public static Func<ShopPOD> DynamicFactory = FACTORY;

	public int cid;

	private List<int> m_goodsList;

	public int nextRefreshTime;

	public int freeRefreshCnt;

	public int itemRefreshCnt;

	public int payRefreshCnt;

	private List<int> m_buyGoodsList;

	public List<int> goodsList
	{
		get
		{
			if (m_goodsList == null)
			{
				m_goodsList = new List<int>();
			}
			return m_goodsList;
		}
		private set
		{
			m_goodsList = value;
		}
	}

	public List<int> unsafe_goodsList
	{
		get
		{
			return m_goodsList;
		}
		set
		{
			m_goodsList = value;
		}
	}

	public List<int> buyGoodsList
	{
		get
		{
			if (m_buyGoodsList == null)
			{
				m_buyGoodsList = new List<int>();
			}
			return m_buyGoodsList;
		}
		private set
		{
			m_buyGoodsList = value;
		}
	}

	public List<int> unsafe_buyGoodsList
	{
		get
		{
			return m_buyGoodsList;
		}
		set
		{
			m_buyGoodsList = value;
		}
	}

	public ShopPOD()
	{
	}

	public ShopPOD(int cid, List<int> goodsList, int nextRefreshTime, int freeRefreshCnt, int itemRefreshCnt, int payRefreshCnt, List<int> buyGoodsList)
	{
		this.cid = cid;
		m_goodsList = goodsList;
		this.nextRefreshTime = nextRefreshTime;
		this.freeRefreshCnt = freeRefreshCnt;
		this.itemRefreshCnt = itemRefreshCnt;
		this.payRefreshCnt = payRefreshCnt;
		m_buyGoodsList = buyGoodsList;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(cid);
		_out.Write_list_int(m_goodsList);
		_out.Write_int(nextRefreshTime);
		_out.Write_int(freeRefreshCnt);
		_out.Write_int(itemRefreshCnt);
		_out.Write_int(payRefreshCnt);
		_out.Write_list_int(m_buyGoodsList);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		cid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_goodsList = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		nextRefreshTime = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		freeRefreshCnt = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		itemRefreshCnt = _in.Read_int();
		if (_in.HasRemaining())
		{
			payRefreshCnt = _in.Read_int();
			if (_in.HasRemaining())
			{
				m_buyGoodsList = _in.Read_list_int();
			}
		}
	}

	public ShopPOD Clone()
	{
		ShopPOD shopPOD = DynamicFactory();
		shopPOD.cid = cid;
		if (m_goodsList != null)
		{
			shopPOD.m_goodsList = new List<int>(m_goodsList);
		}
		shopPOD.nextRefreshTime = nextRefreshTime;
		shopPOD.freeRefreshCnt = freeRefreshCnt;
		shopPOD.itemRefreshCnt = itemRefreshCnt;
		shopPOD.payRefreshCnt = payRefreshCnt;
		if (m_buyGoodsList != null)
		{
			shopPOD.m_buyGoodsList = new List<int>(m_buyGoodsList);
		}
		return shopPOD;
	}

	public void Clear()
	{
		cid = 0;
		m_goodsList = null;
		nextRefreshTime = 0;
		freeRefreshCnt = 0;
		itemRefreshCnt = 0;
		payRefreshCnt = 0;
		m_buyGoodsList = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ShopPOD [");
		stringBuilder.Append("cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", goodsList=");
		stringBuilder.Append(ListExtensions.ToString(m_goodsList));
		stringBuilder.Append(", nextRefreshTime=");
		stringBuilder.Append(nextRefreshTime);
		stringBuilder.Append(", freeRefreshCnt=");
		stringBuilder.Append(freeRefreshCnt);
		stringBuilder.Append(", itemRefreshCnt=");
		stringBuilder.Append(itemRefreshCnt);
		stringBuilder.Append(", payRefreshCnt=");
		stringBuilder.Append(payRefreshCnt);
		stringBuilder.Append(", buyGoodsList=");
		stringBuilder.Append(ListExtensions.ToString(m_buyGoodsList));
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
