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
	public AbyssReappearQueryTopDamageCompletedInfoAck(AbyssReappearQueryTopDamageCompletedInfoAck _1)
		: this()
	{
		Result_ = _1.Result_;
		UserId_ = _1.UserId_;
		LevelId_ = _1.LevelId_;
		LevelCompletedInfo_ = ((_1.LevelCompletedInfo_ != null) ? _1.LevelCompletedInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbyssReappearQueryTopDamageCompletedInfoAck Clone()
	{
		return new AbyssReappearQueryTopDamageCompletedInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AbyssReappearQueryTopDamageCompletedInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbyssReappearQueryTopDamageCompletedInfoAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (!object.Equals(LevelCompletedInfo, _1.LevelCompletedInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(UserId);
		}
		if (LevelId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LevelId);
		}
		if (LevelCompletedInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(LevelCompletedInfo);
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
	public void MergeFrom(AbyssReappearQueryTopDamageCompletedInfoAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.UserId.Length != 0)
		{
			UserId = _1.UserId;
		}
		if (_1.LevelId != 0)
		{
			LevelId = _1.LevelId;
		}
		if (_1.LevelCompletedInfo_ != null)
		{
			if (LevelCompletedInfo_ == null)
			{
				LevelCompletedInfo_ = new ProAbyssReappearLevelCompletedInfo();
			}
			LevelCompletedInfo.MergeFrom(_1.LevelCompletedInfo);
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
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 18u:
				UserId = _1.ReadString();
				break;
			case 24u:
				LevelId = _1.ReadInt32();
				break;
			case 34u:
				if (LevelCompletedInfo_ == null)
				{
					LevelCompletedInfo_ = new ProAbyssReappearLevelCompletedInfo();
				}
				_1.ReadMessage(LevelCompletedInfo_);
				break;
			}
		}
	}
}
