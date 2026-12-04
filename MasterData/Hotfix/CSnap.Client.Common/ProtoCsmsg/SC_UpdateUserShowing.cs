using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_UpdateUserShowing : IMessage<SC_UpdateUserShowing>, IMessage, IEquatable<SC_UpdateUserShowing>, IDeepCloneable<SC_UpdateUserShowing>
{
	private static readonly MessageParser<SC_UpdateUserShowing> _parser = new MessageParser<SC_UpdateUserShowing>(() => new SC_UpdateUserShowing());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int AchievementMedalShowingFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_achievementMedalShowing_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> achievementMedalShowing_ = new RepeatedField<int>();

	public const int RoleShowingFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_roleShowing_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> roleShowing_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_UpdateUserShowing> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DecorationReflection.Descriptor.MessageTypes.get_Item(5);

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
	public RepeatedField<int> AchievementMedalShowing => achievementMedalShowing_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RoleShowing => roleShowing_;

	[DebuggerNonUserCode]
	public SC_UpdateUserShowing()
	{
	}

	[DebuggerNonUserCode]
	public SC_UpdateUserShowing(SC_UpdateUserShowing other)
		: this()
	{
		errorCode_ = other.errorCode_;
		achievementMedalShowing_ = other.achievementMedalShowing_.Clone();
		roleShowing_ = other.roleShowing_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UpdateUserShowing Clone()
	{
		return new SC_UpdateUserShowing(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UpdateUserShowing);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UpdateUserShowing other)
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
		if (!achievementMedalShowing_.Equals(other.achievementMedalShowing_))
		{
			return false;
		}
		if (!roleShowing_.Equals(other.roleShowing_))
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
		num ^= achievementMedalShowing_.GetHashCode();
		num ^= roleShowing_.GetHashCode();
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
		achievementMedalShowing_.WriteTo(output, _repeated_achievementMedalShowing_codec);
		roleShowing_.WriteTo(output, _repeated_roleShowing_codec);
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
		num += achievementMedalShowing_.CalculateSize(_repeated_achievementMedalShowing_codec);
		num += roleShowing_.CalculateSize(_repeated_roleShowing_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_UpdateUserShowing other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			achievementMedalShowing_.Add(other.achievementMedalShowing_);
			roleShowing_.Add(other.roleShowing_);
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
			case 16u:
			case 18u:
				achievementMedalShowing_.AddEntriesFrom(input, _repeated_achievementMedalShowing_codec);
				break;
			case 24u:
			case 26u:
				roleShowing_.AddEntriesFrom(input, _repeated_roleShowing_codec);
				break;
			}
		}
	}
}
