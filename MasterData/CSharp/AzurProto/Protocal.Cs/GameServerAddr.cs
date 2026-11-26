using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GameServerAddr : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__serverId;

	private string __pbn__serverIp;

	private uint? __pbn__serverPort;

	[ProtoMember(1, Name = "server_id")]
	public uint serverId
	{
		get
		{
			return __pbn__serverId.GetValueOrDefault();
		}
		set
		{
			__pbn__serverId = value;
		}
	}

	[ProtoMember(2, Name = "server_ip")]
	[DefaultValue("")]
	public string serverIp
	{
		get
		{
			return __pbn__serverIp ?? "";
		}
		set
		{
			__pbn__serverIp = value;
		}
	}

	[ProtoMember(4, Name = "server_port")]
	public uint serverPort
	{
		get
		{
			return __pbn__serverPort.GetValueOrDefault();
		}
		set
		{
			__pbn__serverPort = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetServerId(uint serverId)
	{
		if (!ProtoPoolBase.CheckDefault(serverId))
		{
			this.serverId = serverId;
		}
	}

	public bool ShouldSerializeServerId()
	{
		return __pbn__serverId.HasValue;
	}

	public void ResetServerId()
	{
		__pbn__serverId = null;
	}

	public void SetServerIp(string serverIp)
	{
		if (!ProtoPoolBase.CheckDefault(serverIp))
		{
			this.serverIp = serverIp;
		}
	}

	public bool ShouldSerializeServerIp()
	{
		return __pbn__serverIp != null;
	}

	public void ResetServerIp()
	{
		__pbn__serverIp = null;
	}

	public void SetServerPort(uint serverPort)
	{
		if (!ProtoPoolBase.CheckDefault(serverPort))
		{
			this.serverPort = serverPort;
		}
	}

	public bool ShouldSerializeServerPort()
	{
		return __pbn__serverPort.HasValue;
	}

	public void ResetServerPort()
	{
		__pbn__serverPort = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetServerId();
		ResetServerIp();
		ResetServerPort();
	}
}
