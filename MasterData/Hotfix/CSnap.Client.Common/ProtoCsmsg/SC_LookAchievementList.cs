using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_LookAchievementList : IMessage<SC_LookAchievementList>, IMessage, IEquatable<SC_LookAchievementList>, IDeepCloneable<SC_LookAchievementList>
{
	private static readonly MessageParser<SC_LookAchievementList> _parser = new MessageParser<SC_LookAchievementList>(() => new SC_LookAchievementList());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int AchievementListFieldNumber = 2;

	private static readonly FieldCodec<Achievement> _repeated_achievementList_codec = FieldCodec.ForMessage(18u, Achievement.Parser);

	private readonly RepeatedField<Achievement> achievementList_ = new RepeatedField<Achievement>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_LookAchievementList> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AchievementReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<Achievement> AchievementList => achievementList_;

	[DebuggerNonUserCode]
	public SC_LookAchievementList()
	{
	}

	[DebuggerNonUserCode]
	public SC_LookAchievementList(SC_LookAchievementList other)
		: this()
	{
		errorCode_ = other.errorCode_;
		achievementList_ = other.achievementList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_LookAchievementList Clone()
	{
		return new SC_LookAchievementList(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_LookAchievementList);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_LookAchievementList other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (!achievementList_.Equals(other.achievementList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
		num ^= achievementList_.GetHashCode();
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrorCode);
		}
		achievementList_.WriteTo(output, _repeated_achievementList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		num += achievementList_.CalculateSize(_repeated_achievementList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_LookAchievementList other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			achievementList_.Add(other.achievementList_);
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
				ErrorCode = input.ReadInt32();
				break;
			case 18u:
				achievementList_.AddEntriesFrom(input, _repeated_achievementList_codec);
				break;
			}
		}
	}
}
