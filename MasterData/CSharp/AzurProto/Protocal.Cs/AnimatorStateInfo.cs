using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AnimatorStateInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private int? __pbn__layerIndex;

	private int? __pbn__stateHash;

	private float? __pbn__normalizedTime;

	[ProtoMember(1)]
	public int layerIndex
	{
		get
		{
			return __pbn__layerIndex.GetValueOrDefault();
		}
		set
		{
			__pbn__layerIndex = value;
		}
	}

	[ProtoMember(2)]
	public int stateHash
	{
		get
		{
			return __pbn__stateHash.GetValueOrDefault();
		}
		set
		{
			__pbn__stateHash = value;
		}
	}

	[ProtoMember(3)]
	public float normalizedTime
	{
		get
		{
			return __pbn__normalizedTime.GetValueOrDefault();
		}
		set
		{
			__pbn__normalizedTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetLayerIndex(int layerIndex)
	{
		if (!ProtoPoolBase.CheckDefault(layerIndex))
		{
			this.layerIndex = layerIndex;
		}
	}

	public bool ShouldSerializeLayerIndex()
	{
		return __pbn__layerIndex.HasValue;
	}

	public void ResetLayerIndex()
	{
		__pbn__layerIndex = null;
	}

	public void SetStateHash(int stateHash)
	{
		if (!ProtoPoolBase.CheckDefault(stateHash))
		{
			this.stateHash = stateHash;
		}
	}

	public bool ShouldSerializeStateHash()
	{
		return __pbn__stateHash.HasValue;
	}

	public void ResetStateHash()
	{
		__pbn__stateHash = null;
	}

	public void SetNormalizedTime(float normalizedTime)
	{
		if (!ProtoPoolBase.CheckDefault(normalizedTime))
		{
			this.normalizedTime = normalizedTime;
		}
	}

	public bool ShouldSerializeNormalizedTime()
	{
		return __pbn__normalizedTime.HasValue;
	}

	public void ResetNormalizedTime()
	{
		__pbn__normalizedTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetLayerIndex();
		ResetStateHash();
		ResetNormalizedTime();
	}
}
