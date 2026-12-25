using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AbyssReappearQueryTopDamageCompletedInfoReq : IMessage<AbyssReappearQueryTopDamageCompletedInfoReq>, IMessage, IEquatable<AbyssReappearQueryTopDamageCompletedInfoReq>, IDeepCloneable<AbyssReappearQueryTopDamageCompletedInfoReq>
{
	private static readonly MessageParser<AbyssReappearQueryTopDamageCompletedInfoReq> _parser = new MessageParser<AbyssReappearQueryTopDamageCompletedInfoReq>(() => new AbyssReappearQueryTopDamageCompletedInfoReq());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int LevelIdFieldNumber = 2;

	private int LevelId_;

	[DebuggerNonUserCode]
	public static MessageParser<AbyssReappearQueryTopDamageCompletedInfoReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AbyssReappearReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public AbyssReappearQueryTopDamageCompletedInfoReq()
	{
	}

	[DebuggerNonUserCode]
	public AbyssReappearQueryTopDamageCompletedInfoReq(AbyssReappearQueryTopDamageCompletedInfoReq p1)
		: this()
	{
		UserId_ = p1.UserId_;
		LevelId_ = p1.LevelId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbyssReappearQueryTopDamageCompletedInfoReq Clone()
	{
		return new AbyssReappearQueryTopDamageCompletedInfoReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AbyssReappearQueryTopDamageCompletedInfoReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbyssReappearQueryTopDamageCompletedInfoReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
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
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(UserId);
		}
		if (LevelId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LevelId);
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
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AbyssReappearQueryTopDamageCompletedInfoReq p1)
	{
		if (p1 != null)
		{
			if (p1.UserId.Length != 0)
			{
				UserId = p1.UserId;
			}
			if (p1.LevelId != 0)
			{
				LevelId = p1.LevelId;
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
				UserId = p1.ReadString();
				break;
			case 16u:
				LevelId = p1.ReadInt32();
				break;
			}
		}
	}
}
