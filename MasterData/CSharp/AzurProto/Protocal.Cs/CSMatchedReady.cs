using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSMatchedReady : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__isReady;

	[ProtoMember(1, Name = "is_ready")]
	public bool isReady
	{
		get
		{
			return __pbn__isReady == true;
		}
		set
		{
			__pbn__isReady = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetIsReady(bool isReady)
	{
		if (!ProtoPoolBase.CheckDefault(isReady))
		{
			this.isReady = isReady;
		}
	}

	public bool ShouldSerializeIsReady()
	{
		return __pbn__isReady.HasValue;
	}

	public void ResetIsReady()
	{
		__pbn__isReady = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetIsReady();
	}
}
