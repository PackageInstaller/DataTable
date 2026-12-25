using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFoodInfo : IMessage<ProFoodInfo>, IMessage, IEquatable<ProFoodInfo>, IDeepCloneable<ProFoodInfo>
{
	private static readonly MessageParser<ProFoodInfo> _parser = new MessageParser<ProFoodInfo>(() => new ProFoodInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int KnackCountFieldNumber = 2;

	private int KnackCount_;

	public const int IsPreviousUnlockedDeliciousFieldNumber = 3;

	private bool IsPreviousUnlockedDelicious_;

	public const int CorrectSelectSeasoningIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_CorrectSelectSeasoningIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> CorrectSelectSeasoningIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProFoodInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(275);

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
	public int KnackCount
	{
		get
		{
			return KnackCount_;
		}
		set
		{
			KnackCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsPreviousUnlockedDelicious
	{
		get
		{
			return IsPreviousUnlockedDelicious_;
		}
		set
		{
			IsPreviousUnlockedDelicious_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CorrectSelectSeasoningIds => CorrectSelectSeasoningIds_;

	[DebuggerNonUserCode]
	public ProFoodInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFoodInfo(ProFoodInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		KnackCount_ = p1.KnackCount_;
		IsPreviousUnlockedDelicious_ = p1.IsPreviousUnlockedDelicious_;
		CorrectSelectSeasoningIds_ = p1.CorrectSelectSeasoningIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFoodInfo Clone()
	{
		return new ProFoodInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFoodInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFoodInfo p1)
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
		if (KnackCount != p1.KnackCount)
		{
			return false;
		}
		if (IsPreviousUnlockedDelicious != p1.IsPreviousUnlockedDelicious)
		{
			return false;
		}
		if (!CorrectSelectSeasoningIds_.Equals(p1.CorrectSelectSeasoningIds_))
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
		if (KnackCount != 0)
		{
			num ^= KnackCount.GetHashCode();
		}
		if (IsPreviousUnlockedDelicious)
		{
			num ^= IsPreviousUnlockedDelicious.GetHashCode();
		}
		num ^= CorrectSelectSeasoningIds_.GetHashCode();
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
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (KnackCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(KnackCount);
		}
		if (IsPreviousUnlockedDelicious)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsPreviousUnlockedDelicious);
		}
		CorrectSelectSeasoningIds_.WriteTo(p1, _repeated_CorrectSelectSeasoningIds_codec);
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
		if (KnackCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KnackCount);
		}
		if (IsPreviousUnlockedDelicious)
		{
			num += 2;
		}
		num += CorrectSelectSeasoningIds_.CalculateSize(_repeated_CorrectSelectSeasoningIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFoodInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.KnackCount != 0)
			{
				KnackCount = p1.KnackCount;
			}
			if (p1.IsPreviousUnlockedDelicious)
			{
				IsPreviousUnlockedDelicious = p1.IsPreviousUnlockedDelicious;
			}
			CorrectSelectSeasoningIds_.Add(p1.CorrectSelectSeasoningIds_);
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
			case 8u:
				Id = p1.ReadInt32();
				break;
			case 16u:
				KnackCount = p1.ReadInt32();
				break;
			case 24u:
				IsPreviousUnlockedDelicious = p1.ReadBool();
				break;
			case 32u:
			case 34u:
				CorrectSelectSeasoningIds_.AddEntriesFrom(p1, _repeated_CorrectSelectSeasoningIds_codec);
				break;
			}
		}
	}
}
