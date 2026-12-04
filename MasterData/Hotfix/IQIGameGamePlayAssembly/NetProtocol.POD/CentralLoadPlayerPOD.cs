using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class CentralLoadPlayerPOD : IPOD
{
	public static readonly Func<CentralLoadPlayerPOD> FACTORY = () => new CentralLoadPlayerPOD();

	public static Func<CentralLoadPlayerPOD> DynamicFactory = FACTORY;

	public ChatRoomPOD chatRoom;

	private List<FriendPOD> m_friends;

	public string playerName;

	public LoadOperationEventDataPOD loadOpEventDataPOD;

	public int messagesCount;

	public List<FriendPOD> friends
	{
		get
		{
			if (m_friends == null)
			{
				m_friends = new List<FriendPOD>();
			}
			return m_friends;
		}
		private set
		{
			m_friends = value;
		}
	}

	public List<FriendPOD> unsafe_friends
	{
		get
		{
			return m_friends;
		}
		set
		{
			m_friends = value;
		}
	}

	public CentralLoadPlayerPOD()
	{
	}

	public CentralLoadPlayerPOD(ChatRoomPOD chatRoom, List<FriendPOD> friends, string playerName, LoadOperationEventDataPOD loadOpEventDataPOD, int messagesCount)
	{
		this.chatRoom = chatRoom;
		m_friends = friends;
		this.playerName = playerName;
		this.loadOpEventDataPOD = loadOpEventDataPOD;
		this.messagesCount = messagesCount;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_pod(chatRoom);
		_out.Write_list_pod(m_friends);
		_out.Write_string(playerName);
		_out.Write_pod(loadOpEventDataPOD);
		_out.Write_int(messagesCount);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		chatRoom = _in.Read_pod(ChatRoomPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		m_friends = _in.Read_list_pod(FriendPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		playerName = _in.Read_string();
		if (_in.HasRemaining())
		{
			loadOpEventDataPOD = _in.Read_pod(LoadOperationEventDataPOD.DynamicFactory);
			if (_in.HasRemaining())
			{
				messagesCount = _in.Read_int();
			}
		}
	}

	public CentralLoadPlayerPOD Clone()
	{
		CentralLoadPlayerPOD centralLoadPlayerPOD = DynamicFactory();
		if (chatRoom != null)
		{
			centralLoadPlayerPOD.chatRoom = chatRoom.Clone();
		}
		if (m_friends != null)
		{
			centralLoadPlayerPOD.m_friends = m_friends.ConvertAll((FriendPOD o) => o?.Clone());
		}
		centralLoadPlayerPOD.playerName = playerName;
		if (loadOpEventDataPOD != null)
		{
			centralLoadPlayerPOD.loadOpEventDataPOD = loadOpEventDataPOD.Clone();
		}
		centralLoadPlayerPOD.messagesCount = messagesCount;
		return centralLoadPlayerPOD;
	}

	public void Clear()
	{
		chatRoom = null;
		m_friends = null;
		playerName = null;
		loadOpEventDataPOD = null;
		messagesCount = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CentralLoadPlayerPOD [");
		stringBuilder.Append("chatRoom=");
		stringBuilder.Append(chatRoom);
		stringBuilder.Append(", friends=");
		stringBuilder.Append(ListExtensions.ToString(m_friends));
		stringBuilder.Append(", playerName=");
		stringBuilder.Append(playerName);
		stringBuilder.Append(", loadOpEventDataPOD=");
		stringBuilder.Append(loadOpEventDataPOD);
		stringBuilder.Append(", messagesCount=");
		stringBuilder.Append(messagesCount);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
