using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_OnlineActivitiesInfo : IMessage<SC_OnlineActivitiesInfo>, IMessage, IEquatable<SC_OnlineActivitiesInfo>, IDeepCloneable<SC_OnlineActivitiesInfo>
{
	private static readonly MessageParser<SC_OnlineActivitiesInfo> _parser = new MessageParser<SC_OnlineActivitiesInfo>(() => new SC_OnlineActivitiesInfo());

	private UnknownFieldSet _unknownFields;

	public const int InfosFieldNumber = 1;

	private static readonly FieldCodec<OnlineRewardInfo> _repeated_infos_codec = FieldCodec.ForMessage(10u, OnlineRewardInfo.Parser);

	private readonly RepeatedField<OnlineRewardInfo> infos_ = new RepeatedField<OnlineRewardInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_OnlineActivitiesInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityOnlineRewardReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<OnlineRewardInfo> Infos => infos_;

	[DebuggerNonUserCode]
	public SC_OnlineActivitiesInfo()
	{
	}

	[DebuggerNonUserCode]
	public SC_OnlineActivitiesInfo(SC_OnlineActivitiesInfo other)
		: this()
	{
		infos_ = other.infos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_OnlineActivitiesInfo Clone()
	{
		return new SC_OnlineActivitiesInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_OnlineActivitiesInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_OnlineActivitiesInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!infos_.Equals(other.infos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= infos_.GetHashCode();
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
		infos_.WriteTo(output, _repeated_infos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += infos_.CalculateSize(_repeated_infos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_OnlineActivitiesInfo other)
	{
		if (other != null)
		{
			infos_.Add(other.infos_);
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
				infos_.AddEntriesFrom(input, _repeated_infos_codec);
			}
		}
	}
}
