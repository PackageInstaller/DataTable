using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AceData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private byte[] __pbn__data;

	private bool? __pbn__gameClientEnable;

	[ProtoMember(1, Name = "data")]
	public byte[] data
	{
		get
		{
			return __pbn__data;
		}
		set
		{
			__pbn__data = value;
		}
	}

	[ProtoMember(2, Name = "game_client_enable")]
	public bool gameClientEnable
	{
		get
		{
			return __pbn__gameClientEnable == true;
		}
		set
		{
			__pbn__gameClientEnable = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetData(byte[] data)
	{
		if (!ProtoPoolBase.CheckDefault(data))
		{
			this.data = data;
		}
	}

	public bool ShouldSerializeData()
	{
		return __pbn__data != null;
	}

	public void ResetData()
	{
		__pbn__data = null;
	}

	public void SetGameClientEnable(bool gameClientEnable)
	{
		if (!ProtoPoolBase.CheckDefault(gameClientEnable))
		{
			this.gameClientEnable = gameClientEnable;
		}
	}

	public bool ShouldSerializeGameClientEnable()
	{
		return __pbn__gameClientEnable.HasValue;
	}

	public void ResetGameClientEnable()
	{
		__pbn__gameClientEnable = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetData();
		ResetGameClientEnable();
	}
}
