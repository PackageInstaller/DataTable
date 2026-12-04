using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class AchievementList : IMessage<AchievementList>, IMessage, IEquatable<AchievementList>, IDeepCloneable<AchievementList>
{
	private static readonly MessageParser<AchievementList> _parser = new MessageParser<AchievementList>(() => new AchievementList());

	private UnknownFieldSet _unknownFields;

	public const int AchievementsFieldNumber = 1;

	private static readonly FieldCodec<Achievement> _repeated_achievements_codec = FieldCodec.ForMessage(10u, Achievement.Parser);

	private readonly RepeatedField<Achievement> achievements_ = new RepeatedField<Achievement>();

	[DebuggerNonUserCode]
	public static MessageParser<AchievementList> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AchievementReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<Achievement> Achievements => achievements_;

	[DebuggerNonUserCode]
	public AchievementList()
	{
	}

	[DebuggerNonUserCode]
	public AchievementList(AchievementList other)
		: this()
	{
		achievements_ = other.achievements_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public AchievementList Clone()
	{
		return new AchievementList(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as AchievementList);
	}

	[DebuggerNonUserCode]
	public bool Equals(AchievementList other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!achievements_.Equals(other.achievements_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= achievements_.GetHashCode();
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
		achievements_.WriteTo(output, _repeated_achievements_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += achievements_.CalculateSize(_repeated_achievements_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AchievementList other)
	{
		if (other != null)
		{
			achievements_.Add(other.achievements_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				achievements_.AddEntriesFrom(input, _repeated_achievements_codec);
			}
		}
	}
}
