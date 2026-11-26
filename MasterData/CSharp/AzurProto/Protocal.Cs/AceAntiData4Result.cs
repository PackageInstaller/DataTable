using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AceAntiData4Result : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__openId;

	private uint? __pbn__playerId;

	private byte[] __pbn__data;

	[ProtoMember(1, Name = "open_id")]
	[DefaultValue("")]
	public string openId
	{
		get
		{
			return __pbn__openId ?? "";
		}
		set
		{
			__pbn__openId = value;
		}
	}

	[ProtoMember(2, Name = "player_id")]
	public uint playerId
	{
		get
		{
			return __pbn__playerId.GetValueOrDefault();
		}
		set
		{
			__pbn__playerId = value;
		}
	}

	[ProtoMember(3, Name = "data")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetOpenId(string openId)
	{
		if (!ProtoPoolBase.CheckDefault(openId))
		{
			this.openId = openId;
		}
	}

	public bool ShouldSerializeOpenId()
	{
		return __pbn__openId != null;
	}

	public void ResetOpenId()
	{
		__pbn__openId = null;
	}

	public void SetPlayerId(uint playerId)
	{
		if (!ProtoPoolBase.CheckDefault(playerId))
		{
			this.playerId = playerId;
		}
	}

	public bool ShouldSerializePlayerId()
	{
		return __pbn__playerId.HasValue;
	}

	public void ResetPlayerId()
	{
		__pbn__playerId = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetOpenId();
		ResetPlayerId();
		ResetData();
	}
}
