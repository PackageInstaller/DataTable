using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CrossStringReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__data;

	[ProtoMember(1, Name = "data")]
	[DefaultValue("")]
	public string data
	{
		get
		{
			return __pbn__data ?? "";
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

	public void SetData(string data)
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
		ResetData();
	}
}
