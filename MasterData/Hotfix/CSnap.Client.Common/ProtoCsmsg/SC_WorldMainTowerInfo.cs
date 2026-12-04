using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_WorldMainTowerInfo : IMessage<SC_WorldMainTowerInfo>, IMessage, IEquatable<SC_WorldMainTowerInfo>, IDeepCloneable<SC_WorldMainTowerInfo>
{
	private static readonly MessageParser<SC_WorldMainTowerInfo> _parser = new MessageParser<SC_WorldMainTowerInfo>(() => new SC_WorldMainTowerInfo());

	private UnknownFieldSet _unknownFields;

	public const int MainTowerIdFieldNumber = 1;

	private int mainTowerId_;

	public const int DataFieldNumber = 2;

	private static readonly FieldCodec<WorldTowerLayerInfo> _repeated_data_codec = FieldCodec.ForMessage(18u, WorldTowerLayerInfo.Parser);

	private readonly RepeatedField<WorldTowerLayerInfo> data_ = new RepeatedField<WorldTowerLayerInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_WorldMainTowerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleTowerReflection.Descriptor.MessageTypes.get_Item(4);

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
	public RepeatedField<WorldTowerLayerInfo> Data => data_;

	[DebuggerNonUserCode]
	public SC_WorldMainTowerInfo()
	{
	}

	[DebuggerNonUserCode]
	public SC_WorldMainTowerInfo(SC_WorldMainTowerInfo other)
		: this()
	{
		mainTowerId_ = other.mainTowerId_;
		data_ = other.data_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_WorldMainTowerInfo Clone()
	{
		return new SC_WorldMainTowerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_WorldMainTowerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_WorldMainTowerInfo other)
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
		if (!data_.Equals(other.data_))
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
		num ^= data_.GetHashCode();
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
		data_.WriteTo(output, _repeated_data_codec);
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
		num += data_.CalculateSize(_repeated_data_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_WorldMainTowerInfo other)
	{
		if (other != null)
		{
			if (other.MainTowerId != 0)
			{
				MainTowerId = other.MainTowerId;
			}
			data_.Add(other.data_);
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
				data_.AddEntriesFrom(input, _repeated_data_codec);
				break;
			}
		}
	}
}
