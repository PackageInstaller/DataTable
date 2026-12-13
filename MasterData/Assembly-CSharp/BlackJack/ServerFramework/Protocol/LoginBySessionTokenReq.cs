using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ServerFramework.Protocol;

[Serializable]
public sealed class LoginBySessionTokenReq : IMessage<LoginBySessionTokenReq>, IMessage, IEquatable<LoginBySessionTokenReq>, IDeepCloneable<LoginBySessionTokenReq>
{
	private static readonly MessageParser<LoginBySessionTokenReq> _parser = new MessageParser<LoginBySessionTokenReq>(() => new LoginBySessionTokenReq());

	private UnknownFieldSet _unknownFields;

	public const int SessionTokenFieldNumber = 1;

	private string SessionToken_ = "";

	public const int ClientVersionFieldNumber = 2;

	private string ClientVersion_ = "";

	public const int LocalizationFieldNumber = 3;

	private string Localization_ = "";

	public const int CurrChannelIdFieldNumber = 4;

	private int CurrChannelId_;

	public const int BornChannelIdFieldNumber = 5;

	private int BornChannelId_;

	public const int ECIDFieldNumber = 6;

	private string ECID_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<LoginBySessionTokenReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LoginBySessionTokenReqReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string SessionToken
	{
		get
		{
			return SessionToken_;
		}
		set
		{
			SessionToken_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string ECID
	{
		get
		{
			return ECID_;
		}
		set
		{
			ECID_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public LoginBySessionTokenReq()
	{
	}

	[DebuggerNonUserCode]
	public LoginBySessionTokenReq(LoginBySessionTokenReq _1)
		: this()
	{
		SessionToken_ = _1.SessionToken_;
		ClientVersion_ = _1.ClientVersion_;
		Localization_ = _1.Localization_;
		CurrChannelId_ = _1.CurrChannelId_;
		BornChannelId_ = _1.BornChannelId_;
		ECID_ = _1.ECID_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LoginBySessionTokenReq Clone()
	{
		return new LoginBySessionTokenReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as LoginBySessionTokenReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(LoginBySessionTokenReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SessionToken != _1.SessionToken)
		{
			return false;
		}
		if (ClientVersion != _1.ClientVersion)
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
		if (ECID != _1.ECID)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SessionToken.Length != 0)
		{
			num ^= SessionToken.GetHashCode();
		}
		if (ClientVersion.Length != 0)
		{
			num ^= ClientVersion.GetHashCode();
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
		if (ECID.Length != 0)
		{
			num ^= ECID.GetHashCode();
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
		if (SessionToken.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(SessionToken);
		}
		if (ClientVersion.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(ClientVersion);
		}
		if (Localization.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Localization);
		}
		if (CurrChannelId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CurrChannelId);
		}
		if (BornChannelId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(BornChannelId);
		}
		if (ECID.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(ECID);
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
		if (SessionToken.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SessionToken);
		}
		if (ClientVersion.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ClientVersion);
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
		if (ECID.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ECID);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LoginBySessionTokenReq _1)
	{
		if (_1 != null)
		{
			if (_1.SessionToken.Length != 0)
			{
				SessionToken = _1.SessionToken;
			}
			if (_1.ClientVersion.Length != 0)
			{
				ClientVersion = _1.ClientVersion;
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
			if (_1.ECID.Length != 0)
			{
				ECID = _1.ECID;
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
				SessionToken = _1.ReadString();
				break;
			case 18u:
				ClientVersion = _1.ReadString();
				break;
			case 26u:
				Localization = _1.ReadString();
				break;
			case 32u:
				CurrChannelId = _1.ReadInt32();
				break;
			case 40u:
				BornChannelId = _1.ReadInt32();
				break;
			case 50u:
				ECID = _1.ReadString();
				break;
			}
		}
	}
}
