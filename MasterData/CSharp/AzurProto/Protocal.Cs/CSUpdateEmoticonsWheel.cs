using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSUpdateEmoticonsWheel : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__delAll;

	[ProtoMember(1, Name = "wheel_data")]
	public List<SocialWheel> wheelDatas { get; } = new List<SocialWheel>();

	[ProtoMember(2, Name = "del_all")]
	public bool delAll
	{
		get
		{
			return __pbn__delAll == true;
		}
		set
		{
			__pbn__delAll = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetDelAll(bool delAll)
	{
		if (!ProtoPoolBase.CheckDefault(delAll))
		{
			this.delAll = delAll;
		}
	}

	public bool ShouldSerializeDelAll()
	{
		return __pbn__delAll.HasValue;
	}

	public void ResetDelAll()
	{
		__pbn__delAll = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (SocialWheel wheelData in wheelDatas)
		{
			if (wheelData != null)
			{
				ProtoFactory.Recycle(wheelData);
			}
		}
		wheelDatas.Clear();
		ResetDelAll();
	}
}
