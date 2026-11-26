using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSWorldMapPointTransport : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__pointId;

	private uint? __pbn__transType;

	private bool? __pbn__isStuck;

	private uint? __pbn__clientTransData;

	private bool? __pbn__isKeepPlayable;

	[ProtoMember(1, Name = "point_id")]
	public uint pointId
	{
		get
		{
			return __pbn__pointId.GetValueOrDefault();
		}
		set
		{
			__pbn__pointId = value;
		}
	}

	[ProtoMember(2, Name = "trans_type")]
	public uint transType
	{
		get
		{
			return __pbn__transType.GetValueOrDefault();
		}
		set
		{
			__pbn__transType = value;
		}
	}

	[ProtoMember(3, Name = "is_stuck")]
	public bool isStuck
	{
		get
		{
			return __pbn__isStuck == true;
		}
		set
		{
			__pbn__isStuck = value;
		}
	}

	[ProtoMember(4, Name = "client_trans_data")]
	public uint clientTransData
	{
		get
		{
			return __pbn__clientTransData.GetValueOrDefault();
		}
		set
		{
			__pbn__clientTransData = value;
		}
	}

	[ProtoMember(5, Name = "is_keep_playable")]
	public bool isKeepPlayable
	{
		get
		{
			return __pbn__isKeepPlayable == true;
		}
		set
		{
			__pbn__isKeepPlayable = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPointId(uint pointId)
	{
		if (!ProtoPoolBase.CheckDefault(pointId))
		{
			this.pointId = pointId;
		}
	}

	public bool ShouldSerializePointId()
	{
		return __pbn__pointId.HasValue;
	}

	public void ResetPointId()
	{
		__pbn__pointId = null;
	}

	public void SetTransType(uint transType)
	{
		if (!ProtoPoolBase.CheckDefault(transType))
		{
			this.transType = transType;
		}
	}

	public bool ShouldSerializeTransType()
	{
		return __pbn__transType.HasValue;
	}

	public void ResetTransType()
	{
		__pbn__transType = null;
	}

	public void SetIsStuck(bool isStuck)
	{
		if (!ProtoPoolBase.CheckDefault(isStuck))
		{
			this.isStuck = isStuck;
		}
	}

	public bool ShouldSerializeIsStuck()
	{
		return __pbn__isStuck.HasValue;
	}

	public void ResetIsStuck()
	{
		__pbn__isStuck = null;
	}

	public void SetClientTransData(uint clientTransData)
	{
		if (!ProtoPoolBase.CheckDefault(clientTransData))
		{
			this.clientTransData = clientTransData;
		}
	}

	public bool ShouldSerializeClientTransData()
	{
		return __pbn__clientTransData.HasValue;
	}

	public void ResetClientTransData()
	{
		__pbn__clientTransData = null;
	}

	public void SetIsKeepPlayable(bool isKeepPlayable)
	{
		if (!ProtoPoolBase.CheckDefault(isKeepPlayable))
		{
			this.isKeepPlayable = isKeepPlayable;
		}
	}

	public bool ShouldSerializeIsKeepPlayable()
	{
		return __pbn__isKeepPlayable.HasValue;
	}

	public void ResetIsKeepPlayable()
	{
		__pbn__isKeepPlayable = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPointId();
		ResetTransType();
		ResetIsStuck();
		ResetClientTransData();
		ResetIsKeepPlayable();
	}
}
