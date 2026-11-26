using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GeneralDirtyCheckInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__dataInfo;

	[ProtoMember(1, Name = "data_info")]
	[DefaultValue("")]
	public string dataInfo
	{
		get
		{
			return __pbn__dataInfo ?? "";
		}
		set
		{
			__pbn__dataInfo = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetDataInfo(string dataInfo)
	{
		if (!ProtoPoolBase.CheckDefault(dataInfo))
		{
			this.dataInfo = dataInfo;
		}
	}

	public bool ShouldSerializeDataInfo()
	{
		return __pbn__dataInfo != null;
	}

	public void ResetDataInfo()
	{
		__pbn__dataInfo = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDataInfo();
	}
}
