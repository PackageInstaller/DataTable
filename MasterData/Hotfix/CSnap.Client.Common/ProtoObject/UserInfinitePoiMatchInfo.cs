using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserInfinitePoiMatchInfo : IMessage<UserInfinitePoiMatchInfo>, IMessage, IEquatable<UserInfinitePoiMatchInfo>, IDeepCloneable<UserInfinitePoiMatchInfo>
{
	private static readonly MessageParser<UserInfinitePoiMatchInfo> _parser = new MessageParser<UserInfinitePoiMatchInfo>(() => new UserInfinitePoiMatchInfo());

	private UnknownFieldSet _unknownFields;

	public const int PassedCfgIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_passedCfgIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> passedCfgIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<UserInfinitePoiMatchInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleInfinitePoiReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> PassedCfgIds => passedCfgIds_;

	[DebuggerNonUserCode]
	public UserInfinitePoiMatchInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserInfinitePoiMatchInfo(UserInfinitePoiMatchInfo other)
		: this()
	{
		passedCfgIds_ = other.passedCfgIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserInfinitePoiMatchInfo Clone()
	{
		return new UserInfinitePoiMatchInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserInfinitePoiMatchInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserInfinitePoiMatchInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!passedCfgIds_.Equals(other.passedCfgIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= passedCfgIds_.GetHashCode();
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
		passedCfgIds_.WriteTo(output, _repeated_passedCfgIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += passedCfgIds_.CalculateSize(_repeated_passedCfgIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserInfinitePoiMatchInfo other)
	{
		if (other != null)
		{
			passedCfgIds_.Add(other.passedCfgIds_);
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
				passedCfgIds_.AddEntriesFrom(input, _repeated_passedCfgIds_codec);
			}
		}
	}
}
