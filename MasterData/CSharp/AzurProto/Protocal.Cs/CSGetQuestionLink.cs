using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSGetQuestionLink : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__link;

	[ProtoMember(1, Name = "link")]
	[DefaultValue("")]
	public string link
	{
		get
		{
			return __pbn__link ?? "";
		}
		set
		{
			__pbn__link = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetLink(string link)
	{
		if (!ProtoPoolBase.CheckDefault(link))
		{
			this.link = link;
		}
	}

	public bool ShouldSerializeLink()
	{
		return __pbn__link != null;
	}

	public void ResetLink()
	{
		__pbn__link = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetLink();
	}
}
