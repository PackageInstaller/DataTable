using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProAskWordInfo : IMessage<ProAskWordInfo>, IMessage, IEquatable<ProAskWordInfo>, IDeepCloneable<ProAskWordInfo>
{
	private static readonly MessageParser<ProAskWordInfo> _parser = new MessageParser<ProAskWordInfo>(() => new ProAskWordInfo());

	private UnknownFieldSet _unknownFields;

	public const int PlayerUserIdFieldNumber = 1;

	private string PlayerUserId_ = "";

	public const int UserSummaryFieldNumber = 2;

	private ProUserSummary UserSummary_;

	public const int AskWordIdFieldNumber = 3;

	private int AskWordId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProAskWordInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(227);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string PlayerUserId
	{
		get
		{
			return PlayerUserId_;
		}
		set
		{
			PlayerUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProUserSummary UserSummary
	{
		get
		{
			return UserSummary_;
		}
		set
		{
			UserSummary_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AskWordId
	{
		get
		{
			return AskWordId_;
		}
		set
		{
			AskWordId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProAskWordInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProAskWordInfo(ProAskWordInfo _1)
		: this()
	{
		PlayerUserId_ = _1.PlayerUserId_;
		UserSummary_ = ((_1.UserSummary_ != null) ? _1.UserSummary_.Clone() : null);
		AskWordId_ = _1.AskWordId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAskWordInfo Clone()
	{
		return new ProAskWordInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProAskWordInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAskWordInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PlayerUserId != _1.PlayerUserId)
		{
			return false;
		}
		if (!object.Equals(UserSummary, _1.UserSummary))
		{
			return false;
		}
		if (AskWordId != _1.AskWordId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PlayerUserId.Length != 0)
		{
			num ^= PlayerUserId.GetHashCode();
		}
		if (UserSummary_ != null)
		{
			num ^= UserSummary.GetHashCode();
		}
		if (AskWordId != 0)
		{
			num ^= AskWordId.GetHashCode();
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
		if (PlayerUserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(PlayerUserId);
		}
		if (UserSummary_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(UserSummary);
		}
		if (AskWordId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(AskWordId);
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
		if (PlayerUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PlayerUserId);
		}
		if (UserSummary_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserSummary);
		}
		if (AskWordId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AskWordId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProAskWordInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.PlayerUserId.Length != 0)
		{
			PlayerUserId = _1.PlayerUserId;
		}
		if (_1.UserSummary_ != null)
		{
			if (UserSummary_ == null)
			{
				UserSummary_ = new ProUserSummary();
			}
			UserSummary.MergeFrom(_1.UserSummary);
		}
		if (_1.AskWordId != 0)
		{
			AskWordId = _1.AskWordId;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				PlayerUserId = _1.ReadString();
				break;
			case 18u:
				if (UserSummary_ == null)
				{
					UserSummary_ = new ProUserSummary();
				}
				_1.ReadMessage(UserSummary_);
				break;
			case 24u:
				AskWordId = _1.ReadInt32();
				break;
			}
		}
	}
}
