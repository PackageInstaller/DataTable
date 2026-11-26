using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SummonControlData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__opTime;

	private ulong? __pbn__aliveDurationTime;

	[ProtoMember(1, Name = "cli_data")]
	public CliSummonControlData cliData { get; set; }

	[ProtoMember(2, Name = "verify_info")]
	public BattleVerifyInfo verifyInfo { get; set; }

	[ProtoMember(3, Name = "op_time")]
	public ulong opTime
	{
		get
		{
			return __pbn__opTime.GetValueOrDefault();
		}
		set
		{
			__pbn__opTime = value;
		}
	}

	[ProtoMember(4, Name = "alive_duration_time")]
	public ulong aliveDurationTime
	{
		get
		{
			return __pbn__aliveDurationTime.GetValueOrDefault();
		}
		set
		{
			__pbn__aliveDurationTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetOpTime(ulong opTime)
	{
		if (!ProtoPoolBase.CheckDefault(opTime))
		{
			this.opTime = opTime;
		}
	}

	public bool ShouldSerializeOpTime()
	{
		return __pbn__opTime.HasValue;
	}

	public void ResetOpTime()
	{
		__pbn__opTime = null;
	}

	public void SetAliveDurationTime(ulong aliveDurationTime)
	{
		if (!ProtoPoolBase.CheckDefault(aliveDurationTime))
		{
			this.aliveDurationTime = aliveDurationTime;
		}
	}

	public bool ShouldSerializeAliveDurationTime()
	{
		return __pbn__aliveDurationTime.HasValue;
	}

	public void ResetAliveDurationTime()
	{
		__pbn__aliveDurationTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (cliData != null)
		{
			ProtoFactory.Recycle(cliData);
			cliData = null;
		}
		if (verifyInfo != null)
		{
			ProtoFactory.Recycle(verifyInfo);
			verifyInfo = null;
		}
		ResetOpTime();
		ResetAliveDurationTime();
	}
}
