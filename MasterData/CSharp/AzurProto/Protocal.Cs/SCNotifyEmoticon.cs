using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCNotifyEmoticon : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private uint? __pbn__emoticonsId;

	[ProtoMember(1, Name = "player_id")]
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

	[ProtoMember(2, Name = "emoticons_id")]
	public uint emoticonsId
	{
		get
		{
			return __pbn__emoticonsId.GetValueOrDefault();
		}
		set
		{
			__pbn__emoticonsId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetEmoticonsId(uint emoticonsId)
	{
		if (!ProtoPoolBase.CheckDefault(emoticonsId))
		{
			this.emoticonsId = emoticonsId;
		}
	}

	public bool ShouldSerializeEmoticonsId()
	{
		return __pbn__emoticonsId.HasValue;
	}

	public void ResetEmoticonsId()
	{
		__pbn__emoticonsId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetEmoticonsId();
	}
}
