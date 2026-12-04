using System;
using System.Text;
using IQIGame.Onigao.Framework;
using NetProtocol.Enum;

namespace NetProtocol.POD;

public class OperationEventInfoPOD : IPOD
{
	public static readonly Func<OperationEventInfoPOD> FACTORY = () => new OperationEventInfoPOD();

	public static Func<OperationEventInfoPOD> DynamicFactory = FACTORY;

	public int eventCfgId;

	public int dataCfgId;

	public OperationEventStatus status;

	public int startTime;

	public int endTime;

	public int closeTime;

	public string extJsonData;

	public string eventUid;

	public int totalOpenCount;

	public CentralWorldBossPOD centralWorldBossPOD;

	public OperationEventInfoPOD()
	{
	}

	public OperationEventInfoPOD(int eventCfgId, int dataCfgId, OperationEventStatus status, int startTime, int endTime, int closeTime, string extJsonData, string eventUid, int totalOpenCount, CentralWorldBossPOD centralWorldBossPOD)
	{
		this.eventCfgId = eventCfgId;
		this.dataCfgId = dataCfgId;
		this.status = status;
		this.startTime = startTime;
		this.endTime = endTime;
		this.closeTime = closeTime;
		this.extJsonData = extJsonData;
		this.eventUid = eventUid;
		this.totalOpenCount = totalOpenCount;
		this.centralWorldBossPOD = centralWorldBossPOD;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(eventCfgId);
		_out.Write_int(dataCfgId);
		_out.Write_byte((sbyte)status);
		_out.Write_int(startTime);
		_out.Write_int(endTime);
		_out.Write_int(closeTime);
		_out.Write_string(extJsonData);
		_out.Write_string(eventUid);
		_out.Write_int(totalOpenCount);
		_out.Write_pod(centralWorldBossPOD);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		eventCfgId = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		dataCfgId = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		status = (OperationEventStatus)_in.Read_byte();
		if (!_in.HasRemaining())
		{
			return;
		}
		startTime = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		endTime = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		closeTime = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		extJsonData = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		eventUid = _in.Read_string();
		if (_in.HasRemaining())
		{
			totalOpenCount = _in.Read_int();
			if (_in.HasRemaining())
			{
				centralWorldBossPOD = _in.Read_pod(CentralWorldBossPOD.DynamicFactory);
			}
		}
	}

	public OperationEventInfoPOD Clone()
	{
		OperationEventInfoPOD operationEventInfoPOD = DynamicFactory();
		operationEventInfoPOD.eventCfgId = eventCfgId;
		operationEventInfoPOD.dataCfgId = dataCfgId;
		operationEventInfoPOD.status = status;
		operationEventInfoPOD.startTime = startTime;
		operationEventInfoPOD.endTime = endTime;
		operationEventInfoPOD.closeTime = closeTime;
		operationEventInfoPOD.extJsonData = extJsonData;
		operationEventInfoPOD.eventUid = eventUid;
		operationEventInfoPOD.totalOpenCount = totalOpenCount;
		if (centralWorldBossPOD != null)
		{
			operationEventInfoPOD.centralWorldBossPOD = centralWorldBossPOD.Clone();
		}
		return operationEventInfoPOD;
	}

	public void Clear()
	{
		eventCfgId = 0;
		dataCfgId = 0;
		status = OperationEventStatus.PREPARE;
		startTime = 0;
		endTime = 0;
		closeTime = 0;
		extJsonData = null;
		eventUid = null;
		totalOpenCount = 0;
		centralWorldBossPOD = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("OperationEventInfoPOD [");
		stringBuilder.Append("eventCfgId=");
		stringBuilder.Append(eventCfgId);
		stringBuilder.Append(", dataCfgId=");
		stringBuilder.Append(dataCfgId);
		stringBuilder.Append(", status=");
		stringBuilder.Append(status);
		stringBuilder.Append(", startTime=");
		stringBuilder.Append(startTime);
		stringBuilder.Append(", endTime=");
		stringBuilder.Append(endTime);
		stringBuilder.Append(", closeTime=");
		stringBuilder.Append(closeTime);
		stringBuilder.Append(", extJsonData=");
		stringBuilder.Append(extJsonData);
		stringBuilder.Append(", eventUid=");
		stringBuilder.Append(eventUid);
		stringBuilder.Append(", totalOpenCount=");
		stringBuilder.Append(totalOpenCount);
		stringBuilder.Append(", centralWorldBossPOD=");
		stringBuilder.Append(centralWorldBossPOD);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
