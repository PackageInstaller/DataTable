using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_GainMainTowerFirstReward : IMessage<SC_GainMainTowerFirstReward>, IMessage, IEquatable<SC_GainMainTowerFirstReward>, IDeepCloneable<SC_GainMainTowerFirstReward>
{
	private static readonly MessageParser<SC_GainMainTowerFirstReward> _parser = new MessageParser<SC_GainMainTowerFirstReward>(() => new SC_GainMainTowerFirstReward());

	private UnknownFieldSet _unknownFields;

	public const int MainTowerIdFieldNumber = 1;

	private int mainTowerId_;

	public const int ItemMapFieldNumber = 2;

	private static readonly MapField<int, long>.Codec _map_itemMap_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 18u);

	private readonly MapField<int, long> itemMap_ = new MapField<int, long>();

	public const int ErrorCodeFieldNumber = 3;

	private int errorCode_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_GainMainTowerFirstReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleTowerReflection.Descriptor.MessageTypes.get_Item(8);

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
	public MapField<int, long> ItemMap => itemMap_;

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
	public SC_GainMainTowerFirstReward()
	{
	}

	[DebuggerNonUserCode]
	public SC_GainMainTowerFirstReward(SC_GainMainTowerFirstReward other)
		: this()
	{
		mainTowerId_ = other.mainTowerId_;
		itemMap_ = other.itemMap_.Clone();
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_GainMainTowerFirstReward Clone()
	{
		return new SC_GainMainTowerFirstReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_GainMainTowerFirstReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_GainMainTowerFirstReward other)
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
		if (!ItemMap.Equals(other.ItemMap))
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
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
		num ^= ItemMap.GetHashCode();
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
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
		itemMap_.WriteTo(output, _map_itemMap_codec);
		if (ErrorCode != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(ErrorCode);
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
		num += itemMap_.CalculateSize(_map_itemMap_codec);
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_GainMainTowerFirstReward other)
	{
		if (other != null)
		{
			if (other.MainTowerId != 0)
			{
				MainTowerId = other.MainTowerId;
			}
			itemMap_.Add(other.itemMap_);
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				MainTowerId = input.ReadInt32();
				break;
			case 18u:
				itemMap_.AddEntriesFrom(input, _map_itemMap_codec);
				break;
			case 24u:
				ErrorCode = input.ReadInt32();
				break;
			}
		}
	}
}
