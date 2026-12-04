using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_UpdateBdUnlockLevel : IMessage<SC_UpdateBdUnlockLevel>, IMessage, IEquatable<SC_UpdateBdUnlockLevel>, IDeepCloneable<SC_UpdateBdUnlockLevel>
{
	private static readonly MessageParser<SC_UpdateBdUnlockLevel> _parser = new MessageParser<SC_UpdateBdUnlockLevel>(() => new SC_UpdateBdUnlockLevel());

	private UnknownFieldSet _unknownFields;

	public const int LevelBdGroupFieldNumber = 3;

	private static readonly MapField<int, int>.Codec _map_levelBdGroup_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<int, int> levelBdGroup_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_UpdateBdUnlockLevel> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BdUnlockReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, int> LevelBdGroup => levelBdGroup_;

	[DebuggerNonUserCode]
	public SC_UpdateBdUnlockLevel()
	{
	}

	[DebuggerNonUserCode]
	public SC_UpdateBdUnlockLevel(SC_UpdateBdUnlockLevel other)
		: this()
	{
		levelBdGroup_ = other.levelBdGroup_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UpdateBdUnlockLevel Clone()
	{
		return new SC_UpdateBdUnlockLevel(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UpdateBdUnlockLevel);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UpdateBdUnlockLevel other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!LevelBdGroup.Equals(other.LevelBdGroup))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LevelBdGroup.GetHashCode();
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
		levelBdGroup_.WriteTo(output, _map_levelBdGroup_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += levelBdGroup_.CalculateSize(_map_levelBdGroup_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_UpdateBdUnlockLevel other)
	{
		if (other != null)
		{
			levelBdGroup_.Add(other.levelBdGroup_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 26)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				levelBdGroup_.AddEntriesFrom(input, _map_levelBdGroup_codec);
			}
		}
	}
}
