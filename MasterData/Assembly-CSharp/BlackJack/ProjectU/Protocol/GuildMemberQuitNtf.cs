using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildMemberQuitNtf : IMessage<GuildMemberQuitNtf>, IMessage, IEquatable<GuildMemberQuitNtf>, IDeepCloneable<GuildMemberQuitNtf>
{
	private static readonly MessageParser<GuildMemberQuitNtf> _parser = new MessageParser<GuildMemberQuitNtf>(() => new GuildMemberQuitNtf());

	private UnknownFieldSet _unknownFields;

	public const int QuitUserIdFieldNumber = 1;

	private string QuitUserId_ = "";

	public const int ReasonTypeFieldNumber = 2;

	private int ReasonType_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildMemberQuitNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(77);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string QuitUserId
	{
		get
		{
			return QuitUserId_;
		}
		set
		{
			QuitUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int ReasonType
	{
		get
		{
			return ReasonType_;
		}
		set
		{
			ReasonType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildMemberQuitNtf()
	{
	}

	[DebuggerNonUserCode]
	public GuildMemberQuitNtf(GuildMemberQuitNtf _1)
		: this()
	{
		QuitUserId_ = _1.QuitUserId_;
		ReasonType_ = _1.ReasonType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildMemberQuitNtf Clone()
	{
		return new GuildMemberQuitNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildMemberQuitNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildMemberQuitNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (QuitUserId != _1.QuitUserId)
		{
			return false;
		}
		if (ReasonType != _1.ReasonType)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (QuitUserId.Length != 0)
		{
			num ^= QuitUserId.GetHashCode();
		}
		if (ReasonType != 0)
		{
			num ^= ReasonType.GetHashCode();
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
		if (QuitUserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(QuitUserId);
		}
		if (ReasonType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ReasonType);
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
		if (QuitUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(QuitUserId);
		}
		if (ReasonType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReasonType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildMemberQuitNtf _1)
	{
		if (_1 != null)
		{
			if (_1.QuitUserId.Length != 0)
			{
				QuitUserId = _1.QuitUserId;
			}
			if (_1.ReasonType != 0)
			{
				ReasonType = _1.ReasonType;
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
				QuitUserId = _1.ReadString();
				break;
			case 16u:
				ReasonType = _1.ReadInt32();
				break;
			}
		}
	}
}
