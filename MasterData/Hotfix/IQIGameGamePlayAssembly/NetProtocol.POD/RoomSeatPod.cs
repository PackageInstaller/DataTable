using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class RoomSeatPod : IPOD
{
	public static readonly Func<RoomSeatPod> FACTORY = () => new RoomSeatPod();

	public static Func<RoomSeatPod> DynamicFactory = FACTORY;

	public int seatNum;

	public bool closed;

	public PlayerSimplePOD player;

	public RoomSeatPod()
	{
	}

	public RoomSeatPod(int seatNum, bool closed, PlayerSimplePOD player)
	{
		this.seatNum = seatNum;
		this.closed = closed;
		this.player = player;
	}

	public void Serial(SOutputStream _out)
	{
		if (seatNum != 0)
		{
			_out.WriteByte(1);
			_out.Write_int(seatNum);
		}
		if (closed)
		{
			_out.WriteByte(2);
			_out.Write_boolean(closed);
		}
		if (player != null)
		{
			_out.WriteByte(3);
			_out.Write_pod(player);
		}
	}

	public void UnSerial(SInputStream _in)
	{
		while (_in.HasRemaining())
		{
			switch ((int)_in.ReadByte())
			{
			case 1:
				seatNum = _in.Read_int();
				break;
			case 2:
				closed = _in.Read_boolean();
				break;
			case 3:
				player = _in.Read_pod(PlayerSimplePOD.DynamicFactory);
				break;
			default:
				_in.SkipBinary();
				break;
			}
		}
	}

	public RoomSeatPod Clone()
	{
		RoomSeatPod roomSeatPod = DynamicFactory();
		roomSeatPod.seatNum = seatNum;
		roomSeatPod.closed = closed;
		if (player != null)
		{
			roomSeatPod.player = player.Clone();
		}
		return roomSeatPod;
	}

	public void Clear()
	{
		seatNum = 0;
		closed = false;
		player = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RoomSeatPod [");
		stringBuilder.Append("seatNum=");
		stringBuilder.Append(seatNum);
		stringBuilder.Append(", closed=");
		stringBuilder.Append(closed);
		stringBuilder.Append(", player=");
		stringBuilder.Append(player);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
