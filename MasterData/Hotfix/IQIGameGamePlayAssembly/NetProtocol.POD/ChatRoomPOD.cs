using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class ChatRoomPOD : IPOD
{
	public static readonly Func<ChatRoomPOD> FACTORY = () => new ChatRoomPOD();

	public static Func<ChatRoomPOD> DynamicFactory = FACTORY;

	public int roomNumber;

	public int onlineCount;

	private List<SChatPOD> m_msg;

	public List<SChatPOD> msg
	{
		get
		{
			if (m_msg == null)
			{
				m_msg = new List<SChatPOD>();
			}
			return m_msg;
		}
		private set
		{
			m_msg = value;
		}
	}

	public List<SChatPOD> unsafe_msg
	{
		get
		{
			return m_msg;
		}
		set
		{
			m_msg = value;
		}
	}

	public ChatRoomPOD()
	{
	}

	public ChatRoomPOD(int roomNumber, int onlineCount, List<SChatPOD> msg)
	{
		this.roomNumber = roomNumber;
		this.onlineCount = onlineCount;
		m_msg = msg;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(roomNumber);
		_out.Write_int(onlineCount);
		_out.Write_list_pod(m_msg);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		roomNumber = _in.Read_int();
		if (_in.HasRemaining())
		{
			onlineCount = _in.Read_int();
			if (_in.HasRemaining())
			{
				m_msg = _in.Read_list_pod(SChatPOD.DynamicFactory);
			}
		}
	}

	public ChatRoomPOD Clone()
	{
		ChatRoomPOD chatRoomPOD = DynamicFactory();
		chatRoomPOD.roomNumber = roomNumber;
		chatRoomPOD.onlineCount = onlineCount;
		if (m_msg != null)
		{
			chatRoomPOD.m_msg = m_msg.ConvertAll((SChatPOD o) => o?.Clone());
		}
		return chatRoomPOD;
	}

	public void Clear()
	{
		roomNumber = 0;
		onlineCount = 0;
		m_msg = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ChatRoomPOD [");
		stringBuilder.Append("roomNumber=");
		stringBuilder.Append(roomNumber);
		stringBuilder.Append(", onlineCount=");
		stringBuilder.Append(onlineCount);
		stringBuilder.Append(", msg=");
		stringBuilder.Append(ListExtensions.ToString(m_msg));
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
