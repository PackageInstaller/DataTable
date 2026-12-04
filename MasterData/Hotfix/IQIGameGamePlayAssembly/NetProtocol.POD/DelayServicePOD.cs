using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class DelayServicePOD : IPOD
{
	public static readonly Func<DelayServicePOD> FACTORY = () => new DelayServicePOD();

	public static Func<DelayServicePOD> DynamicFactory = FACTORY;

	public int serviceCid;

	public int unitIndex;

	public int regionCid;

	public long playerId;

	public int entityId;

	public int leftFrame;

	public int conditionState;

	public DelayServicePOD()
	{
	}

	public DelayServicePOD(int serviceCid, int unitIndex, int regionCid, long playerId, int entityId, int leftFrame, int conditionState)
	{
		this.serviceCid = serviceCid;
		this.unitIndex = unitIndex;
		this.regionCid = regionCid;
		this.playerId = playerId;
		this.entityId = entityId;
		this.leftFrame = leftFrame;
		this.conditionState = conditionState;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(serviceCid);
		_out.Write_int(unitIndex);
		_out.Write_int(regionCid);
		_out.Write_long(playerId);
		_out.Write_int(entityId);
		_out.Write_int(leftFrame);
		_out.Write_int(conditionState);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		serviceCid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		unitIndex = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		regionCid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		playerId = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		entityId = _in.Read_int();
		if (_in.HasRemaining())
		{
			leftFrame = _in.Read_int();
			if (_in.HasRemaining())
			{
				conditionState = _in.Read_int();
			}
		}
	}

	public DelayServicePOD Clone()
	{
		DelayServicePOD delayServicePOD = DynamicFactory();
		delayServicePOD.serviceCid = serviceCid;
		delayServicePOD.unitIndex = unitIndex;
		delayServicePOD.regionCid = regionCid;
		delayServicePOD.playerId = playerId;
		delayServicePOD.entityId = entityId;
		delayServicePOD.leftFrame = leftFrame;
		delayServicePOD.conditionState = conditionState;
		return delayServicePOD;
	}

	public void Clear()
	{
		serviceCid = 0;
		unitIndex = 0;
		regionCid = 0;
		playerId = 0L;
		entityId = 0;
		leftFrame = 0;
		conditionState = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("DelayServicePOD [");
		stringBuilder.Append("serviceCid=");
		stringBuilder.Append(serviceCid);
		stringBuilder.Append(", unitIndex=");
		stringBuilder.Append(unitIndex);
		stringBuilder.Append(", regionCid=");
		stringBuilder.Append(regionCid);
		stringBuilder.Append(", playerId=");
		stringBuilder.Append(playerId);
		stringBuilder.Append(", entityId=");
		stringBuilder.Append(entityId);
		stringBuilder.Append(", leftFrame=");
		stringBuilder.Append(leftFrame);
		stringBuilder.Append(", conditionState=");
		stringBuilder.Append(conditionState);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
