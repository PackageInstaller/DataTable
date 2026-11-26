using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WorldMapPoseResult : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__errorCode;

	private string __pbn__playerName;

	[ProtoMember(1, Name = "error_code")]
	public uint errorCode
	{
		get
		{
			return __pbn__errorCode.GetValueOrDefault();
		}
		set
		{
			__pbn__errorCode = value;
		}
	}

	[ProtoMember(2, Name = "player_name")]
	[DefaultValue("")]
	public string playerName
	{
		get
		{
			return __pbn__playerName ?? "";
		}
		set
		{
			__pbn__playerName = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetErrorCode(uint errorCode)
	{
		if (!ProtoPoolBase.CheckDefault(errorCode))
		{
			this.errorCode = errorCode;
		}
	}

	public bool ShouldSerializeErrorCode()
	{
		return __pbn__errorCode.HasValue;
	}

	public void ResetErrorCode()
	{
		__pbn__errorCode = null;
	}

	public void SetPlayerName(string playerName)
	{
		if (!ProtoPoolBase.CheckDefault(playerName))
		{
			this.playerName = playerName;
		}
	}

	public bool ShouldSerializePlayerName()
	{
		return __pbn__playerName != null;
	}

	public void ResetPlayerName()
	{
		__pbn__playerName = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetErrorCode();
		ResetPlayerName();
	}
}
