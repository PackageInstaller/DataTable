using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class BattleUpdatesPOD : IPOD
{
	public static readonly Func<BattleUpdatesPOD> FACTORY = () => new BattleUpdatesPOD();

	public static Func<BattleUpdatesPOD> DynamicFactory = FACTORY;

	private List<BattleUpdatePOD> m_updates;

	public bool prepareEnd;

	public List<BattleUpdatePOD> updates
	{
		get
		{
			if (m_updates == null)
			{
				m_updates = new List<BattleUpdatePOD>();
			}
			return m_updates;
		}
		private set
		{
			m_updates = value;
		}
	}

	public List<BattleUpdatePOD> unsafe_updates
	{
		get
		{
			return m_updates;
		}
		set
		{
			m_updates = value;
		}
	}

	public BattleUpdatesPOD()
	{
	}

	public BattleUpdatesPOD(List<BattleUpdatePOD> updates, bool prepareEnd)
	{
		m_updates = updates;
		this.prepareEnd = prepareEnd;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_list_pod(m_updates);
		_out.Write_boolean(prepareEnd);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			m_updates = _in.Read_list_pod(BattleUpdatePOD.DynamicFactory);
			if (_in.HasRemaining())
			{
				prepareEnd = _in.Read_boolean();
			}
		}
	}

	public BattleUpdatesPOD Clone()
	{
		BattleUpdatesPOD battleUpdatesPOD = DynamicFactory();
		if (m_updates != null)
		{
			battleUpdatesPOD.m_updates = m_updates.ConvertAll((BattleUpdatePOD o) => o?.Clone());
		}
		battleUpdatesPOD.prepareEnd = prepareEnd;
		return battleUpdatesPOD;
	}

	public void Clear()
	{
		m_updates = null;
		prepareEnd = false;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattleUpdatesPOD [");
		stringBuilder.Append("updates=");
		stringBuilder.Append(ListExtensions.ToString(m_updates));
		stringBuilder.Append(", prepareEnd=");
		stringBuilder.Append(prepareEnd);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
