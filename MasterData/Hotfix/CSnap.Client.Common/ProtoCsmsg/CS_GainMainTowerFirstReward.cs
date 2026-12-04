using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_GainMainTowerFirstReward : IMessage<CS_GainMainTowerFirstReward>, IMessage, IEquatable<CS_GainMainTowerFirstReward>, IDeepCloneable<CS_GainMainTowerFirstReward>
{
	private static readonly MessageParser<CS_GainMainTowerFirstReward> _parser = new MessageParser<CS_GainMainTowerFirstReward>(() => new CS_GainMainTowerFirstReward());

	private UnknownFieldSet _unknownFields;

	public const int MainTowerIdFieldNumber = 1;

	private int mainTowerId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_GainMainTowerFirstReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleTowerReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MainTowerId
	{
		get
		{
			return mainTowerId_;
		}
		set
		{
			mainTowerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_GainMainTowerFirstReward()
	{
	}

	[DebuggerNonUserCode]
	public CS_GainMainTowerFirstReward(CS_GainMainTowerFirstReward other)
		: this()
	{
		mainTowerId_ = other.mainTowerId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_GainMainTowerFirstReward Clone()
	{
		return new CS_GainMainTowerFirstReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_GainMainTowerFirstReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_GainMainTowerFirstReward other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MainTowerId != other.MainTowerId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MainTowerId != 0)
		{
			num ^= MainTowerId.GetHashCode();
		}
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
		if (MainTowerId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(MainTowerId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MainTowerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MainTowerId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_GainMainTowerFirstReward other)
	{
		if (other != null)
		{
			if (other.MainTowerId != 0)
			{
				MainTowerId = other.MainTowerId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				MainTowerId = input.ReadInt32();
			}
		}
	}
}
