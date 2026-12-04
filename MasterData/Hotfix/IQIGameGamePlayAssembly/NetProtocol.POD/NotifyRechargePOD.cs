using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class NotifyRechargePOD : IPOD
{
	public static readonly Func<NotifyRechargePOD> FACTORY = () => new NotifyRechargePOD();

	public static Func<NotifyRechargePOD> DynamicFactory = FACTORY;

	public string order_id;

	public string game_order_id;

	public int getPayPoint;

	private List<ItemShowPOD> m_exBonus;

	public int goodsId;

	public double amount;

	public List<ItemShowPOD> exBonus
	{
		get
		{
			if (m_exBonus == null)
			{
				m_exBonus = new List<ItemShowPOD>();
			}
			return m_exBonus;
		}
		private set
		{
			m_exBonus = value;
		}
	}

	public List<ItemShowPOD> unsafe_exBonus
	{
		get
		{
			return m_exBonus;
		}
		set
		{
			m_exBonus = value;
		}
	}

	public NotifyRechargePOD()
	{
	}

	public NotifyRechargePOD(string order_id, string game_order_id, int getPayPoint, List<ItemShowPOD> exBonus, int goodsId, double amount)
	{
		this.order_id = order_id;
		this.game_order_id = game_order_id;
		this.getPayPoint = getPayPoint;
		m_exBonus = exBonus;
		this.goodsId = goodsId;
		this.amount = amount;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_string(order_id);
		_out.Write_string(game_order_id);
		_out.Write_int(getPayPoint);
		_out.Write_list_pod(m_exBonus);
		_out.Write_int(goodsId);
		_out.Write_double(amount);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		order_id = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		game_order_id = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		getPayPoint = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_exBonus = _in.Read_list_pod(ItemShowPOD.DynamicFactory);
		if (_in.HasRemaining())
		{
			goodsId = _in.Read_int();
			if (_in.HasRemaining())
			{
				amount = _in.Read_double();
			}
		}
	}

	public NotifyRechargePOD Clone()
	{
		NotifyRechargePOD notifyRechargePOD = DynamicFactory();
		notifyRechargePOD.order_id = order_id;
		notifyRechargePOD.game_order_id = game_order_id;
		notifyRechargePOD.getPayPoint = getPayPoint;
		if (m_exBonus != null)
		{
			notifyRechargePOD.m_exBonus = m_exBonus.ConvertAll((ItemShowPOD o) => o?.Clone());
		}
		notifyRechargePOD.goodsId = goodsId;
		notifyRechargePOD.amount = amount;
		return notifyRechargePOD;
	}

	public void Clear()
	{
		order_id = null;
		game_order_id = null;
		getPayPoint = 0;
		m_exBonus = null;
		goodsId = 0;
		amount = 0.0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("NotifyRechargePOD [");
		stringBuilder.Append("order_id=");
		stringBuilder.Append(order_id);
		stringBuilder.Append(", game_order_id=");
		stringBuilder.Append(game_order_id);
		stringBuilder.Append(", getPayPoint=");
		stringBuilder.Append(getPayPoint);
		stringBuilder.Append(", exBonus=");
		stringBuilder.Append(ListExtensions.ToString(m_exBonus));
		stringBuilder.Append(", goodsId=");
		stringBuilder.Append(goodsId);
		stringBuilder.Append(", amount=");
		stringBuilder.Append(amount);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
