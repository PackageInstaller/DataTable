using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCEnterGameToken : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__serverParam1;

	private byte[] __pbn__rc4Key;

	private string __pbn__serverParam2;

	private uint? __pbn__crytype;

	private uint? __pbn__cryptoVersion;

	private byte[] __pbn__serverPublicKey;

	[ProtoMember(1, Name = "server_param1")]
	[DefaultValue("")]
	public string serverParam1
	{
		get
		{
			return __pbn__serverParam1 ?? "";
		}
		set
		{
			__pbn__serverParam1 = value;
		}
	}

	[ProtoMember(2, Name = "rc4_key")]
	public byte[] rc4Key
	{
		get
		{
			return __pbn__rc4Key;
		}
		set
		{
			__pbn__rc4Key = value;
		}
	}

	[ProtoMember(3, Name = "server_param2")]
	[DefaultValue("")]
	public string serverParam2
	{
		get
		{
			return __pbn__serverParam2 ?? "";
		}
		set
		{
			__pbn__serverParam2 = value;
		}
	}

	[ProtoMember(4, Name = "crytype")]
	public uint crytype
	{
		get
		{
			return __pbn__crytype.GetValueOrDefault();
		}
		set
		{
			__pbn__crytype = value;
		}
	}

	[ProtoMember(5, Name = "crypto_version")]
	public uint cryptoVersion
	{
		get
		{
			return __pbn__cryptoVersion.GetValueOrDefault();
		}
		set
		{
			__pbn__cryptoVersion = value;
		}
	}

	[ProtoMember(7, Name = "server_public_key")]
	public byte[] serverPublicKey
	{
		get
		{
			return __pbn__serverPublicKey;
		}
		set
		{
			__pbn__serverPublicKey = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetServerParam1(string serverParam1)
	{
		if (!ProtoPoolBase.CheckDefault(serverParam1))
		{
			this.serverParam1 = serverParam1;
		}
	}

	public bool ShouldSerializeServerParam1()
	{
		return __pbn__serverParam1 != null;
	}

	public void ResetServerParam1()
	{
		__pbn__serverParam1 = null;
	}

	public void SetRc4Key(byte[] rc4Key)
	{
		if (!ProtoPoolBase.CheckDefault(rc4Key))
		{
			this.rc4Key = rc4Key;
		}
	}

	public bool ShouldSerializeRc4Key()
	{
		return __pbn__rc4Key != null;
	}

	public void ResetRc4Key()
	{
		__pbn__rc4Key = null;
	}

	public void SetServerParam2(string serverParam2)
	{
		if (!ProtoPoolBase.CheckDefault(serverParam2))
		{
			this.serverParam2 = serverParam2;
		}
	}

	public bool ShouldSerializeServerParam2()
	{
		return __pbn__serverParam2 != null;
	}

	public void ResetServerParam2()
	{
		__pbn__serverParam2 = null;
	}

	public void SetCrytype(uint crytype)
	{
		if (!ProtoPoolBase.CheckDefault(crytype))
		{
			this.crytype = crytype;
		}
	}

	public bool ShouldSerializeCrytype()
	{
		return __pbn__crytype.HasValue;
	}

	public void ResetCrytype()
	{
		__pbn__crytype = null;
	}

	public void SetCryptoVersion(uint cryptoVersion)
	{
		if (!ProtoPoolBase.CheckDefault(cryptoVersion))
		{
			this.cryptoVersion = cryptoVersion;
		}
	}

	public bool ShouldSerializeCryptoVersion()
	{
		return __pbn__cryptoVersion.HasValue;
	}

	public void ResetCryptoVersion()
	{
		__pbn__cryptoVersion = null;
	}

	public void SetServerPublicKey(byte[] serverPublicKey)
	{
		if (!ProtoPoolBase.CheckDefault(serverPublicKey))
		{
			this.serverPublicKey = serverPublicKey;
		}
	}

	public bool ShouldSerializeServerPublicKey()
	{
		return __pbn__serverPublicKey != null;
	}

	public void ResetServerPublicKey()
	{
		__pbn__serverPublicKey = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetServerParam1();
		ResetRc4Key();
		ResetServerParam2();
		ResetCrytype();
		ResetCryptoVersion();
		ResetServerPublicKey();
	}
}
