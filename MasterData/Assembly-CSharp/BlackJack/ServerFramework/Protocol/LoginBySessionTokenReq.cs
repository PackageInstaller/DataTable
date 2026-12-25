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
	public LoginBySessionTokenReq(LoginBySessionTokenReq p1)
		: this()
	{
		SessionToken_ = p1.SessionToken_;
		ClientVersion_ = p1.ClientVersion_;
		Localization_ = p1.Localization_;
		CurrChannelId_ = p1.CurrChannelId_;
		BornChannelId_ = p1.BornChannelId_;
		ECID_ = p1.ECID_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LoginBySessionTokenReq Clone()
	{
		return new LoginBySessionTokenReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as LoginBySessionTokenReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(LoginBySessionTokenReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SessionToken != p1.SessionToken)
		{
			return false;
		}
		if (ClientVersion != p1.ClientVersion)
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
		if (ECID != p1.ECID)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (SessionToken.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(SessionToken);
		}
		if (ClientVersion.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(ClientVersion);
		}
		if (Localization.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Localization);
		}
		if (CurrChannelId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CurrChannelId);
		}
		if (BornChannelId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(BornChannelId);
		}
		if (ECID.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(ECID);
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
	public void MergeFrom(LoginBySessionTokenReq p1)
	{
		if (p1 != null)
		{
			if (p1.SessionToken.Length != 0)
			{
				SessionToken = p1.SessionToken;
			}
			if (p1.ClientVersion.Length != 0)
			{
				ClientVersion = p1.ClientVersion;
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
			if (p1.ECID.Length != 0)
			{
				ECID = p1.ECID;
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
				SessionToken = p1.ReadString();
				break;
			case 18u:
				ClientVersion = p1.ReadString();
				break;
			case 26u:
				Localization = p1.ReadString();
				break;
			case 32u:
				CurrChannelId = p1.ReadInt32();
				break;
			case 40u:
				BornChannelId = p1.ReadInt32();
				break;
			case 50u:
				ECID = p1.ReadString();
				break;
			}
		}
	}
}
