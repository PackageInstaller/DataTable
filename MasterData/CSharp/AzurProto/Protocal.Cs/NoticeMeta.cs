using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class NoticeMeta : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__title;

	private string __pbn__content;

	private string __pbn__language;

	[ProtoMember(1, Name = "title")]
	[DefaultValue("")]
	public string title
	{
		get
		{
			return __pbn__title ?? "";
		}
		set
		{
			__pbn__title = value;
		}
	}

	[ProtoMember(2, Name = "content")]
	[DefaultValue("")]
	public string content
	{
		get
		{
			return __pbn__content ?? "";
		}
		set
		{
			__pbn__content = value;
		}
	}

	[ProtoMember(3, Name = "language")]
	[DefaultValue("")]
	public string language
	{
		get
		{
			return __pbn__language ?? "";
		}
		set
		{
			__pbn__language = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTitle(string title)
	{
		if (!ProtoPoolBase.CheckDefault(title))
		{
			this.title = title;
		}
	}

	public bool ShouldSerializeTitle()
	{
		return __pbn__title != null;
	}

	public void ResetTitle()
	{
		__pbn__title = null;
	}

	public void SetContent(string content)
	{
		if (!ProtoPoolBase.CheckDefault(content))
		{
			this.content = content;
		}
	}

	public bool ShouldSerializeContent()
	{
		return __pbn__content != null;
	}

	public void ResetContent()
	{
		__pbn__content = null;
	}

	public void SetLanguage(string language)
	{
		if (!ProtoPoolBase.CheckDefault(language))
		{
			this.language = language;
		}
	}

	public bool ShouldSerializeLanguage()
	{
		return __pbn__language != null;
	}

	public void ResetLanguage()
	{
		__pbn__language = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTitle();
		ResetContent();
		ResetLanguage();
	}
}
