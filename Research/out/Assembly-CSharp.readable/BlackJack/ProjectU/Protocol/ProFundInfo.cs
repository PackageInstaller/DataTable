using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFundInfo : IMessage<ProFundInfo>, IMessage, IEquatable<ProFundInfo>, IDeepCloneable<ProFundInfo>
{
	private static readonly MessageParser<ProFundInfo> _parser = new MessageParser<ProFundInfo>(() => new ProFundInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 2;

	private int Id_;

	public const int IsActiveFieldNumber = 3;

	private bool IsActive_;

	public const int SignDayCountFieldNumber = 4;

	private int SignDayCount_;

	public const int AlreadyGotRewardIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_AlreadyGotRewardIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> AlreadyGotRewardIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProFundInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(230);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsActive
	{
		get
		{
			return IsActive_;
		}
		set
		{
			IsActive_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SignDayCount
	{
		get
		{
			return SignDayCount_;
		}
		set
		{
			SignDayCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AlreadyGotRewardIds => AlreadyGotRewardIds_;

	[DebuggerNonUserCode]
	public ProFundInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFundInfo(ProFundInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		IsActive_ = p1.IsActive_;
		SignDayCount_ = p1.SignDayCount_;
		AlreadyGotRewardIds_ = p1.AlreadyGotRewardIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFundInfo Clone()
	{
		return new ProFundInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFundInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFundInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (IsActive != p1.IsActive)
		{
			return false;
		}
		if (SignDayCount != p1.SignDayCount)
		{
			return false;
		}
		if (!AlreadyGotRewardIds_.Equals(p1.AlreadyGotRewardIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (IsActive)
		{
			num ^= IsActive.GetHashCode();
		}
		if (SignDayCount != 0)
		{
			num ^= SignDayCount.GetHashCode();
		}
		num ^= AlreadyGotRewardIds_.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Id);
		}
		if (IsActive)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsActive);
		}
		if (SignDayCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SignDayCount);
		}
		AlreadyGotRewardIds_.WriteTo(p1, _repeated_AlreadyGotRewardIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (IsActive)
		{
			num += 2;
		}
		if (SignDayCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SignDayCount);
		}
		num += AlreadyGotRewardIds_.CalculateSize(_repeated_AlreadyGotRewardIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFundInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.IsActive)
			{
				IsActive = p1.IsActive;
			}
			if (p1.SignDayCount != 0)
			{
				SignDayCount = p1.SignDayCount;
			}
			AlreadyGotRewardIds_.Add(p1.AlreadyGotRewardIds_);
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
			case 16u:
				Id = p1.ReadInt32();
				break;
			case 24u:
				IsActive = p1.ReadBool();
				break;
			case 32u:
				SignDayCount = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				AlreadyGotRewardIds_.AddEntriesFrom(p1, _repeated_AlreadyGotRewardIds_codec);
				break;
			}
		}
	}
}
