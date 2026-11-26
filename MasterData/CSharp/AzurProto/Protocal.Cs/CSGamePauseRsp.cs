using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSGamePauseRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__gameTime;

	private bool? __pbn__operate;

	[ProtoMember(1, Name = "game_time")]
	public ulong gameTime
	{
		get
		{
			return __pbn__gameTime.GetValueOrDefault();
		}
		set
		{
			__pbn__gameTime = value;
		}
	}

	[ProtoMember(2, Name = "operate")]
	public bool operate
	{
		get
		{
			return __pbn__operate == true;
		}
		set
		{
			__pbn__operate = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGameTime(ulong gameTime)
	{
		if (!ProtoPoolBase.CheckDefault(gameTime))
		{
			this.gameTime = gameTime;
		}
	}

	public bool ShouldSerializeGameTime()
	{
		return __pbn__gameTime.HasValue;
	}

	public void ResetGameTime()
	{
		__pbn__gameTime = null;
	}

	public void SetOperate(bool operate)
	{
		if (!ProtoPoolBase.CheckDefault(operate))
		{
			this.operate = operate;
		}
	}

	public bool ShouldSerializeOperate()
	{
		return __pbn__operate.HasValue;
	}

	public void ResetOperate()
	{
		__pbn__operate = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGameTime();
		ResetOperate();
	}
}
