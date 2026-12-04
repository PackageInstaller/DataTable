using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_NotifyAchievementList : IMessage<SC_NotifyAchievementList>, IMessage, IEquatable<SC_NotifyAchievementList>, IDeepCloneable<SC_NotifyAchievementList>
{
	private static readonly MessageParser<SC_NotifyAchievementList> _parser = new MessageParser<SC_NotifyAchievementList>(() => new SC_NotifyAchievementList());

	private UnknownFieldSet _unknownFields;

	public const int AchievementIdListFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_achievementIdList_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> achievementIdList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyAchievementList> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AchievementReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> AchievementIdList => achievementIdList_;

	[DebuggerNonUserCode]
	public SC_NotifyAchievementList()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyAchievementList(SC_NotifyAchievementList other)
		: this()
	{
		achievementIdList_ = other.achievementIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyAchievementList Clone()
	{
		return new SC_NotifyAchievementList(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyAchievementList);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyAchievementList other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!achievementIdList_.Equals(other.achievementIdList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= achievementIdList_.GetHashCode();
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
		achievementIdList_.WriteTo(output, _repeated_achievementIdList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += achievementIdList_.CalculateSize(_repeated_achievementIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyAchievementList other)
	{
		if (other != null)
		{
			achievementIdList_.Add(other.achievementIdList_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				achievementIdList_.AddEntriesFrom(input, _repeated_achievementIdList_codec);
			}
		}
	}
}
