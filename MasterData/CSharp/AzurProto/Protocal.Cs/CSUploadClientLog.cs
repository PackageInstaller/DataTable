using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSUploadClientLog : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__url;

	private int? __pbn__buildPipe;

	private string __pbn__clientVersion;

	[ProtoMember(1, Name = "url")]
	[DefaultValue("")]
	public string url
	{
		get
		{
			return __pbn__url ?? "";
		}
		set
		{
			__pbn__url = value;
		}
	}

	[ProtoMember(2, Name = "build_pipe")]
	public int buildPipe
	{
		get
		{
			return __pbn__buildPipe.GetValueOrDefault();
		}
		set
		{
			__pbn__buildPipe = value;
		}
	}

	[ProtoMember(3, Name = "client_version")]
	[DefaultValue("")]
	public string clientVersion
	{
		get
		{
			return __pbn__clientVersion ?? "";
		}
		set
		{
			__pbn__clientVersion = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUrl(string url)
	{
		if (!ProtoPoolBase.CheckDefault(url))
		{
			this.url = url;
		}
	}

	public bool ShouldSerializeUrl()
	{
		return __pbn__url != null;
	}

	public void ResetUrl()
	{
		__pbn__url = null;
	}

	public void SetBuildPipe(int buildPipe)
	{
		if (!ProtoPoolBase.CheckDefault(buildPipe))
		{
			this.buildPipe = buildPipe;
		}
	}

	public bool ShouldSerializeBuildPipe()
	{
		return __pbn__buildPipe.HasValue;
	}

	public void ResetBuildPipe()
	{
		__pbn__buildPipe = null;
	}

	public void SetClientVersion(string clientVersion)
	{
		if (!ProtoPoolBase.CheckDefault(clientVersion))
		{
			this.clientVersion = clientVersion;
		}
	}

	public bool ShouldSerializeClientVersion()
	{
		return __pbn__clientVersion != null;
	}

	public void ResetClientVersion()
	{
		__pbn__clientVersion = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUrl();
		ResetBuildPipe();
		ResetClientVersion();
	}
}
