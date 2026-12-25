using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AbyssReappearQueryTopDamageCompletedInfoAck : IMessage<AbyssReappearQueryTopDamageCompletedInfoAck>, IMessage, IEquatable<AbyssReappearQueryTopDamageCompletedInfoAck>, IDeepCloneable<AbyssReappearQueryTopDamageCompletedInfoAck>
{
	private static readonly MessageParser<AbyssReappearQueryTopDamageCompletedInfoAck> _parser = new MessageParser<AbyssReappearQueryTopDamageCompletedInfoAck>(() => new AbyssReappearQueryTopDamageCompletedInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int UserIdFieldNumber = 2;

	private string UserId_ = "";

	public const int LevelIdFieldNumber = 3;

	private int LevelId_;

	public const int LevelCompletedInfoFieldNumber = 4;

	private ProAbyssReappearLevelCompletedInfo LevelCompletedInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<AbyssReappearQueryTopDamageCompletedInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AbyssReappearReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProAbyssReappearLevelCompletedInfo LevelCompletedInfo
	{
		get
		{
			return LevelCompletedInfo_;
		}
		set
		{
			LevelCompletedInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AbyssReappearQueryTopDamageCompletedInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public AbyssReappearQueryTopDamageCompletedInfoAck(AbyssReappearQueryTopDamageCompletedInfoAck p1)
		: this()
	{
		Result_ = p1.Result_;
		UserId_ = p1.UserId_;
		LevelId_ = p1.LevelId_;
		LevelCompletedInfo_ = ((p1.LevelCompletedInfo_ != null) ? p1.LevelCompletedInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbyssReappearQueryTopDamageCompletedInfoAck Clone()
	{
		return new AbyssReappearQueryTopDamageCompletedInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AbyssReappearQueryTopDamageCompletedInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbyssReappearQueryTopDamageCompletedInfoAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (!object.Equals(LevelCompletedInfo, p1.LevelCompletedInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (LevelCompletedInfo_ != null)
		{
			num ^= LevelCompletedInfo.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(UserId);
		}
		if (LevelId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LevelId);
		}
		if (LevelCompletedInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(LevelCompletedInfo);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (LevelCompletedInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LevelCompletedInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AbyssReappearQueryTopDamageCompletedInfoAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.UserId.Length != 0)
		{
			UserId = p1.UserId;
		}
		if (p1.LevelId != 0)
		{
			LevelId = p1.LevelId;
		}
		if (p1.LevelCompletedInfo_ != null)
		{
			if (LevelCompletedInfo_ == null)
			{
				LevelCompletedInfo_ = new ProAbyssReappearLevelCompletedInfo();
			}
			LevelCompletedInfo.MergeFrom(p1.LevelCompletedInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 18u:
				UserId = p1.ReadString();
				break;
			case 24u:
				LevelId = p1.ReadInt32();
				break;
			case 34u:
				if (LevelCompletedInfo_ == null)
				{
					LevelCompletedInfo_ = new ProAbyssReappearLevelCompletedInfo();
				}
				p1.ReadMessage(LevelCompletedInfo_);
				break;
			}
		}
	}
}
