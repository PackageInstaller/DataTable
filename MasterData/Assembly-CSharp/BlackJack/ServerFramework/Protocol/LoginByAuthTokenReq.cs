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
	public LoginByAuthTokenReq(LoginByAuthTokenReq _1)
		: this()
	{
		AuthToken_ = _1.AuthToken_;
		ClientVersion_ = _1.ClientVersion_;
		ClientDeviceId_ = _1.ClientDeviceId_;
		Localization_ = _1.Localization_;
		CurrChannelId_ = _1.CurrChannelId_;
		BornChannelId_ = _1.BornChannelId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LoginByAuthTokenReq Clone()
	{
		return new LoginByAuthTokenReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as LoginByAuthTokenReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(LoginByAuthTokenReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (AuthToken != _1.AuthToken)
		{
			return false;
		}
		if (ClientVersion != _1.ClientVersion)
		{
			return false;
		}
		if (ClientDeviceId != _1.ClientDeviceId)
		{
			return false;
		}
		if (Localization != _1.Localization)
		{
			return false;
		}
		if (CurrChannelId != _1.CurrChannelId)
		{
			return false;
		}
		if (BornChannelId != _1.BornChannelId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (AuthToken.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(AuthToken);
		}
		if (ClientVersion.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(ClientVersion);
		}
		if (ClientDeviceId.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(ClientDeviceId);
		}
		if (Localization.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Localization);
		}
		if (CurrChannelId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CurrChannelId);
		}
		if (BornChannelId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BornChannelId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(LoginByAuthTokenReq _1)
	{
		if (_1 != null)
		{
			if (_1.AuthToken.Length != 0)
			{
				AuthToken = _1.AuthToken;
			}
			if (_1.ClientVersion.Length != 0)
			{
				ClientVersion = _1.ClientVersion;
			}
			if (_1.ClientDeviceId.Length != 0)
			{
				ClientDeviceId = _1.ClientDeviceId;
			}
			if (_1.Localization.Length != 0)
			{
				Localization = _1.Localization;
			}
			if (_1.CurrChannelId != 0)
			{
				CurrChannelId = _1.CurrChannelId;
			}
			if (_1.BornChannelId != 0)
			{
				BornChannelId = _1.BornChannelId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 10u:
				AuthToken = _1.ReadString();
				break;
			case 18u:
				ClientVersion = _1.ReadString();
				break;
			case 26u:
				ClientDeviceId = _1.ReadString();
				break;
			case 34u:
				Localization = _1.ReadString();
				break;
			case 40u:
				CurrChannelId = _1.ReadInt32();
				break;
			case 48u:
				BornChannelId = _1.ReadInt32();
				break;
			}
		}
	}
}
