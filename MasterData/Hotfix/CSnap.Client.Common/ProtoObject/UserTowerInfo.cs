using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserTowerInfo : IMessage<UserTowerInfo>, IMessage, IEquatable<UserTowerInfo>, IDeepCloneable<UserTowerInfo>
{
	private static readonly MessageParser<UserTowerInfo> _parser = new MessageParser<UserTowerInfo>(() => new UserTowerInfo());

	private UnknownFieldSet _unknownFields;

	public const int MainTowerIdFieldNumber = 1;

	private int mainTowerId_;

	public const int LayerInfoFieldNumber = 2;

	private static readonly FieldCodec<UserTowerLayerInfo> _repeated_layerInfo_codec = FieldCodec.ForMessage(18u, UserTowerLayerInfo.Parser);

	private readonly RepeatedField<UserTowerLayerInfo> layerInfo_ = new RepeatedField<UserTowerLayerInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<UserTowerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleTowerReflection.Descriptor.MessageTypes.get_Item(2);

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
	public RepeatedField<UserTowerLayerInfo> LayerInfo => layerInfo_;

	[DebuggerNonUserCode]
	public UserTowerInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserTowerInfo(UserTowerInfo other)
		: this()
	{
		mainTowerId_ = other.mainTowerId_;
		layerInfo_ = other.layerInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserTowerInfo Clone()
	{
		return new UserTowerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserTowerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserTowerInfo other)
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
		if (!layerInfo_.Equals(other.layerInfo_))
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
		num ^= layerInfo_.GetHashCode();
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
		layerInfo_.WriteTo(output, _repeated_layerInfo_codec);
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
		num += layerInfo_.CalculateSize(_repeated_layerInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserTowerInfo other)
	{
		if (other != null)
		{
			if (other.MainTowerId != 0)
			{
				MainTowerId = other.MainTowerId;
			}
			layerInfo_.Add(other.layerInfo_);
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
				layerInfo_.AddEntriesFrom(input, _repeated_layerInfo_codec);
				break;
			}
		}
	}
}
