using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class RoomPOD : IPOD
{
	public static readonly Func<RoomPOD> FACTORY = () => new RoomPOD();

	public static Func<RoomPOD> DynamicFactory = FACTORY;

	public long roomId;

	private List<RoomSeatPod> m_seatInfos;

	public long leaderId;

	public int levelCid;

	public List<RoomSeatPod> seatInfos
	{
		get
		{
			if (m_seatInfos == null)
			{
				m_seatInfos = new List<RoomSeatPod>();
			}
			return m_seatInfos;
		}
		private set
		{
			m_seatInfos = value;
		}
	}

	public List<RoomSeatPod> unsafe_seatInfos
	{
		get
		{
			return m_seatInfos;
		}
		set
		{
			m_seatInfos = value;
		}
	}

	public RoomPOD()
	{
	}

	public RoomPOD(long roomId, List<RoomSeatPod> seatInfos, long leaderId, int levelCid)
	{
		this.roomId = roomId;
		m_seatInfos = seatInfos;
		this.leaderId = leaderId;
		this.levelCid = levelCid;
	}

	public void Serial(SOutputStream _out)
	{
		if (roomId != 0L)
		{
			_out.WriteByte(1);
			_out.Write_long(roomId);
		}
		if (m_seatInfos != null)
		{
			_out.WriteByte(2);
			_out.Write_list_pod(m_seatInfos);
		}
		if (leaderId != 0L)
		{
			_out.WriteByte(3);
			_out.Write_long(leaderId);
		}
		if (levelCid != 0)
		{
			_out.WriteByte(4);
			_out.Write_int(levelCid);
		}
	}

	public void UnSerial(SInputStream _in)
	{
		while (_in.HasRemaining())
		{
			switch ((int)_in.ReadByte())
			{
			case 1:
				roomId = _in.Read_long();
				break;
			case 2:
				m_seatInfos = _in.Read_list_pod(RoomSeatPod.DynamicFactory);
				break;
			case 3:
				leaderId = _in.Read_long();
				break;
			case 4:
				levelCid = _in.Read_int();
				break;
			default:
				_in.SkipBinary();
				break;
			}
		}
	}

	public RoomPOD Clone()
	{
		RoomPOD roomPOD = DynamicFactory();
		roomPOD.roomId = roomId;
		if (m_seatInfos != null)
		{
			roomPOD.m_seatInfos = m_seatInfos.ConvertAll((RoomSeatPod o) => o?.Clone());
		}
		roomPOD.leaderId = leaderId;
		roomPOD.levelCid = levelCid;
		return roomPOD;
	}

	public void Clear()
	{
		roomId = 0L;
		m_seatInfos = null;
		leaderId = 0L;
		levelCid = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RoomPOD [");
		stringBuilder.Append("roomId=");
		stringBuilder.Append(roomId);
		stringBuilder.Append(", seatInfos=");
		stringBuilder.Append(ListExtensions.ToString(m_seatInfos));
		stringBuilder.Append(", leaderId=");
		stringBuilder.Append(leaderId);
		stringBuilder.Append(", levelCid=");
		stringBuilder.Append(levelCid);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
