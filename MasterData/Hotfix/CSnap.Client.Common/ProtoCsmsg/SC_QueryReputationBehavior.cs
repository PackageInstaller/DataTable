using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_QueryReputationBehavior : IMessage<SC_QueryReputationBehavior>, IMessage, IEquatable<SC_QueryReputationBehavior>, IDeepCloneable<SC_QueryReputationBehavior>
{
	private static readonly MessageParser<SC_QueryReputationBehavior> _parser = new MessageParser<SC_QueryReputationBehavior>(() => new SC_QueryReputationBehavior());

	private UnknownFieldSet _unknownFields;

	public const int StartIndexFieldNumber = 1;

	private int startIndex_;

	public const int EndIndexFieldNumber = 2;

	private int endIndex_;

	public const int TotalCountFieldNumber = 3;

	private int totalCount_;

	public const int ReputationBehaviorsFieldNumber = 4;

	private static readonly FieldCodec<UserReputationBehavior> _repeated_reputationBehaviors_codec = FieldCodec.ForMessage(34u, UserReputationBehavior.Parser);

	private readonly RepeatedField<UserReputationBehavior> reputationBehaviors_ = new RepeatedField<UserReputationBehavior>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_QueryReputationBehavior> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ReputationReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int StartIndex
	{
		get
		{
			return startIndex_;
		}
		set
		{
			startIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndIndex
	{
		get
		{
			return endIndex_;
		}
		set
		{
			endIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalCount
	{
		get
		{
			return totalCount_;
		}
		set
		{
			totalCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<UserReputationBehavior> ReputationBehaviors => reputationBehaviors_;

	[DebuggerNonUserCode]
	public SC_QueryReputationBehavior()
	{
	}

	[DebuggerNonUserCode]
	public SC_QueryReputationBehavior(SC_QueryReputationBehavior other)
		: this()
	{
		startIndex_ = other.startIndex_;
		endIndex_ = other.endIndex_;
		totalCount_ = other.totalCount_;
		reputationBehaviors_ = other.reputationBehaviors_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_QueryReputationBehavior Clone()
	{
		return new SC_QueryReputationBehavior(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_QueryReputationBehavior);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_QueryReputationBehavior other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (StartIndex != other.StartIndex)
		{
			return false;
		}
		if (EndIndex != other.EndIndex)
		{
			return false;
		}
		if (TotalCount != other.TotalCount)
		{
			return false;
		}
		if (!reputationBehaviors_.Equals(other.reputationBehaviors_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (StartIndex != 0)
		{
			num ^= StartIndex.GetHashCode();
		}
		if (EndIndex != 0)
		{
			num ^= EndIndex.GetHashCode();
		}
		if (TotalCount != 0)
		{
			num ^= TotalCount.GetHashCode();
		}
		num ^= reputationBehaviors_.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (StartIndex != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(StartIndex);
		}
		if (EndIndex != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(EndIndex);
		}
		if (TotalCount != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(TotalCount);
		}
		reputationBehaviors_.WriteTo(output, _repeated_reputationBehaviors_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (StartIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartIndex);
		}
		if (EndIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndIndex);
		}
		if (TotalCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalCount);
		}
		num += reputationBehaviors_.CalculateSize(_repeated_reputationBehaviors_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_QueryReputationBehavior other)
	{
		if (other != null)
		{
			if (other.StartIndex != 0)
			{
				StartIndex = other.StartIndex;
			}
			if (other.EndIndex != 0)
			{
				EndIndex = other.EndIndex;
			}
			if (other.TotalCount != 0)
			{
				TotalCount = other.TotalCount;
			}
			reputationBehaviors_.Add(other.reputationBehaviors_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				StartIndex = input.ReadInt32();
				break;
			case 16u:
				EndIndex = input.ReadInt32();
				break;
			case 24u:
				TotalCount = input.ReadInt32();
				break;
			case 34u:
				reputationBehaviors_.AddEntriesFrom(input, _repeated_reputationBehaviors_codec);
				break;
			}
		}
	}
}
