using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ServerFramework.Protocol;

[Serializable]
public sealed class LoginByAuthTokenReq : IMessage<LoginByAuthTokenReq>, IMessage, IEquatable<LoginByAuthTokenReq>, IDeepCloneable<LoginByAuthTokenReq>
{
	private static readonly MessageParser<LoginByAuthTokenReq> _parser = new MessageParser<LoginByAuthTokenReq>(() => new LoginByAuthTokenReq());

	private UnknownFieldSet _unknownFields;

	public const int AuthTokenFieldNumber = 1;

	private string AuthToken_ = "";

	public const int ClientVersionFieldNumber = 2;

	private string ClientVersion_ = "";

	public const int ClientDeviceIdFieldNumber = 3;

	private string ClientDeviceId_ = "";

	public const int LocalizationFieldNumber = 4;

	private string Localization_ = "";

	public const int CurrChannelIdFieldNumber = 5;

	private int CurrChannelId_;

	public const int BornChannelIdFieldNumber = 6;

	private int BornChannelId_;

	[DebuggerNonUserCode]
	public static MessageParser<LoginByAuthTokenReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LoginByAuthTokenReqReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string AuthToken
	{
		get
		{
			return AuthToken_;
		}
		set
		{
			AuthToken_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ClientVersion
	{
		get
		{
			return ClientVersion_;
		}
		set
		{
			ClientVersion_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ClientDeviceId
	{
		get
		{
			return ClientDeviceId_;
		}
		set
		{
			ClientDeviceId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Localization
	{
		get
		{
			return Localization_;
		}
		set
		{
			Localization_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int CurrChannelId
	{
		get
		{
			return CurrChannelId_;
		}
		set
		{
			CurrChannelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BornChannelId
	{
		get
		{
			return BornChannelId_;
		}
		set
		{
			BornChannelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public LoginByAuthTokenReq()
	{
	}

	[DebuggerNonUserCode]
	public LoginByAuthTokenReq(LoginByAuthTokenReq p1)
		: this()
	{
		AuthToken_ = p1.AuthToken_;
		ClientVersion_ = p1.ClientVersion_;
		ClientDeviceId_ = p1.ClientDeviceId_;
		Localization_ = p1.Localization_;
		CurrChannelId_ = p1.CurrChannelId_;
		BornChannelId_ = p1.BornChannelId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LoginByAuthTokenReq Clone()
	{
		return new LoginByAuthTokenReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as LoginByAuthTokenReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(LoginByAuthTokenReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (AuthToken != p1.AuthToken)
		{
			return false;
		}
		if (ClientVersion != p1.ClientVersion)
		{
			return false;
		}
		if (ClientDeviceId != p1.ClientDeviceId)
		{
			return false;
		}
		if (Localization != p1.Localization)
		{
			return false;
		}
		if (CurrChannelId != p1.CurrChannelId)
		{
			return false;
		}
		if (BornChannelId != p1.BornChannelId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AuthToken.Length != 0)
		{
			num ^= AuthToken.GetHashCode();
		}
		if (ClientVersion.Length != 0)
		{
			num ^= ClientVersion.GetHashCode();
		}
		if (ClientDeviceId.Length != 0)
		{
			num ^= ClientDeviceId.GetHashCode();
		}
		if (Localization.Length != 0)
		{
			num ^= Localization.GetHashCode();
		}
		if (CurrChannelId != 0)
		{
			num ^= CurrChannelId.GetHashCode();
		}
		if (BornChannelId != 0)
		{
			num ^= BornChannelId.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream p1)
	{
		if (AuthToken.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(AuthToken);
		}
		if (ClientVersion.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(ClientVersion);
		}
		if (ClientDeviceId.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(ClientDeviceId);
		}
		if (Localization.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Localization);
		}
		if (CurrChannelId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CurrChannelId);
		}
		if (BornChannelId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BornChannelId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (AuthToken.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AuthToken);
		}
		if (ClientVersion.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ClientVersion);
		}
		if (ClientDeviceId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ClientDeviceId);
		}
		if (Localization.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Localization);
		}
		if (CurrChannelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrChannelId);
		}
		if (BornChannelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BornChannelId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LoginByAuthTokenReq p1)
	{
		if (p1 != null)
		{
			if (p1.AuthToken.Length != 0)
			{
				AuthToken = p1.AuthToken;
			}
			if (p1.ClientVersion.Length != 0)
			{
				ClientVersion = p1.ClientVersion;
			}
			if (p1.ClientDeviceId.Length != 0)
			{
				ClientDeviceId = p1.ClientDeviceId;
			}
			if (p1.Localization.Length != 0)
			{
				Localization = p1.Localization;
			}
			if (p1.CurrChannelId != 0)
			{
				CurrChannelId = p1.CurrChannelId;
			}
			if (p1.BornChannelId != 0)
			{
				BornChannelId = p1.BornChannelId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 10u:
				AuthToken = p1.ReadString();
				break;
			case 18u:
				ClientVersion = p1.ReadString();
				break;
			case 26u:
				ClientDeviceId = p1.ReadString();
				break;
			case 34u:
				Localization = p1.ReadString();
				break;
			case 40u:
				CurrChannelId = p1.ReadInt32();
				break;
			case 48u:
				BornChannelId = p1.ReadInt32();
				break;
			}
		}
	}
}
