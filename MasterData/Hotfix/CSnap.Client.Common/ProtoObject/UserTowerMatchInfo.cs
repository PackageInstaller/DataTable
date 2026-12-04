using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserTowerMatchInfo : IMessage<UserTowerMatchInfo>, IMessage, IEquatable<UserTowerMatchInfo>, IDeepCloneable<UserTowerMatchInfo>
{
	private static readonly MessageParser<UserTowerMatchInfo> _parser = new MessageParser<UserTowerMatchInfo>(() => new UserTowerMatchInfo());

	private UnknownFieldSet _unknownFields;

	public const int PassedTowerLayerCfgIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_passedTowerLayerCfgIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> passedTowerLayerCfgIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<UserTowerMatchInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleTowerReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> PassedTowerLayerCfgIds => passedTowerLayerCfgIds_;

	[DebuggerNonUserCode]
	public UserTowerMatchInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserTowerMatchInfo(UserTowerMatchInfo other)
		: this()
	{
		passedTowerLayerCfgIds_ = other.passedTowerLayerCfgIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserTowerMatchInfo Clone()
	{
		return new UserTowerMatchInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserTowerMatchInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserTowerMatchInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!passedTowerLayerCfgIds_.Equals(other.passedTowerLayerCfgIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= passedTowerLayerCfgIds_.GetHashCode();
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
		passedTowerLayerCfgIds_.WriteTo(output, _repeated_passedTowerLayerCfgIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += passedTowerLayerCfgIds_.CalculateSize(_repeated_passedTowerLayerCfgIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserTowerMatchInfo other)
	{
		if (other != null)
		{
			passedTowerLayerCfgIds_.Add(other.passedTowerLayerCfgIds_);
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
				passedTowerLayerCfgIds_.AddEntriesFrom(input, _repeated_passedTowerLayerCfgIds_codec);
			}
		}
	}
}
