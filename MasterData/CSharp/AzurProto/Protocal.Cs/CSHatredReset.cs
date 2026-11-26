using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSHatredReset : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__isPlayer;

	private ulong? __pbn__objId;

	private bool? __pbn__forceReset;

	[ProtoMember(1, Name = "is_player")]
	public bool isPlayer
	{
		get
		{
			return __pbn__isPlayer == true;
		}
		set
		{
			__pbn__isPlayer = value;
		}
	}

	[ProtoMember(2, Name = "obj_id")]
	public ulong objId
	{
		get
		{
			return __pbn__objId.GetValueOrDefault();
		}
		set
		{
			__pbn__objId = value;
		}
	}

	[ProtoMember(3, Name = "force_reset")]
	public bool forceReset
	{
		get
		{
			return __pbn__forceReset == true;
		}
		set
		{
			__pbn__forceReset = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetIsPlayer(bool isPlayer)
	{
		if (!ProtoPoolBase.CheckDefault(isPlayer))
		{
			this.isPlayer = isPlayer;
		}
	}

	public bool ShouldSerializeIsPlayer()
	{
		return __pbn__isPlayer.HasValue;
	}

	public void ResetIsPlayer()
	{
		__pbn__isPlayer = null;
	}

	public void SetObjId(ulong objId)
	{
		if (!ProtoPoolBase.CheckDefault(objId))
		{
			this.objId = objId;
		}
	}

	public bool ShouldSerializeObjId()
	{
		return __pbn__objId.HasValue;
	}

	public void ResetObjId()
	{
		__pbn__objId = null;
	}

	public void SetForceReset(bool forceReset)
	{
		if (!ProtoPoolBase.CheckDefault(forceReset))
		{
			this.forceReset = forceReset;
		}
	}

	public bool ShouldSerializeForceReset()
	{
		return __pbn__forceReset.HasValue;
	}

	public void ResetForceReset()
	{
		__pbn__forceReset = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetIsPlayer();
		ResetObjId();
		ResetForceReset();
	}
}
