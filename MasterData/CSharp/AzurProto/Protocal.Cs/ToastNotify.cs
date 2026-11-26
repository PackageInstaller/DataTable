using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ToastNotify : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__key;

	[ProtoMember(1, Name = "key")]
	[DefaultValue("")]
	public string key
	{
		get
		{
			return __pbn__key ?? "";
		}
		set
		{
			__pbn__key = value;
		}
	}

	[ProtoMember(2, Name = "arg_list")]
	public List<string> argLists { get; } = new List<string>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetKey(string key)
	{
		if (!ProtoPoolBase.CheckDefault(key))
		{
			this.key = key;
		}
	}

	public bool ShouldSerializeKey()
	{
		return __pbn__key != null;
	}

	public void ResetKey()
	{
		__pbn__key = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetKey();
		argLists.Clear();
	}
}
