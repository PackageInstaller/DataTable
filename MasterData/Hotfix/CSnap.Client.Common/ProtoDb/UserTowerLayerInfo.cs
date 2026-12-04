using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserTowerLayerInfo : IMessage<UserTowerLayerInfo>, IMessage, IEquatable<UserTowerLayerInfo>, IDeepCloneable<UserTowerLayerInfo>
{
	private static readonly MessageParser<UserTowerLayerInfo> _parser = new MessageParser<UserTowerLayerInfo>(() => new UserTowerLayerInfo());

	private UnknownFieldSet _unknownFields;

	public const int LayerCfgIdFieldNumber = 1;

	private int layerCfgId_;

	public const int PassFieldNumber = 2;

	private bool pass_;

	public const int LastGradeFieldNumber = 3;

	private int lastGrade_;

	public const int LastPassTimeFieldNumber = 4;

	private int lastPassTime_;

	public const int FirstPassRewardTimeFieldNumber = 5;

	private long firstPassRewardTime_;

	public const int CollectFieldNumber = 6;

	private static readonly MapField<int, int>.Codec _map_collect_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 50u);

	private readonly MapField<int, int> collect_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<UserTowerLayerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleTowerReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LayerCfgId
	{
		get
		{
			return layerCfgId_;
		}
		set
		{
			layerCfgId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Pass
	{
		get
		{
			return pass_;
		}
		set
		{
			pass_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LastGrade
	{
		get
		{
			return lastGrade_;
		}
		set
		{
			lastGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LastPassTime
	{
		get
		{
			return lastPassTime_;
		}
		set
		{
			lastPassTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long FirstPassRewardTime
	{
		get
		{
			return firstPassRewardTime_;
		}
		set
		{
			firstPassRewardTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> Collect => collect_;

	[DebuggerNonUserCode]
	public UserTowerLayerInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserTowerLayerInfo(UserTowerLayerInfo other)
		: this()
	{
		layerCfgId_ = other.layerCfgId_;
		pass_ = other.pass_;
		lastGrade_ = other.lastGrade_;
		lastPassTime_ = other.lastPassTime_;
		firstPassRewardTime_ = other.firstPassRewardTime_;
		collect_ = other.collect_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserTowerLayerInfo Clone()
	{
		return new UserTowerLayerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserTowerLayerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserTowerLayerInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LayerCfgId != other.LayerCfgId)
		{
			return false;
		}
		if (Pass != other.Pass)
		{
			return false;
		}
		if (LastGrade != other.LastGrade)
		{
			return false;
		}
		if (LastPassTime != other.LastPassTime)
		{
			return false;
		}
		if (FirstPassRewardTime != other.FirstPassRewardTime)
		{
			return false;
		}
		if (!Collect.Equals(other.Collect))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LayerCfgId != 0)
		{
			num ^= LayerCfgId.GetHashCode();
		}
		if (Pass)
		{
			num ^= Pass.GetHashCode();
		}
		if (LastGrade != 0)
		{
			num ^= LastGrade.GetHashCode();
		}
		if (LastPassTime != 0)
		{
			num ^= LastPassTime.GetHashCode();
		}
		if (FirstPassRewardTime != 0L)
		{
			num ^= FirstPassRewardTime.GetHashCode();
		}
		num ^= Collect.GetHashCode();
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
		if (LayerCfgId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(LayerCfgId);
		}
		if (Pass)
		{
			output.WriteRawTag(16);
			output.WriteBool(Pass);
		}
		if (LastGrade != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(LastGrade);
		}
		if (LastPassTime != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(LastPassTime);
		}
		if (FirstPassRewardTime != 0L)
		{
			output.WriteRawTag(40);
			output.WriteInt64(FirstPassRewardTime);
		}
		collect_.WriteTo(output, _map_collect_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LayerCfgId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LayerCfgId);
		}
		if (Pass)
		{
			num += 2;
		}
		if (LastGrade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastGrade);
		}
		if (LastPassTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastPassTime);
		}
		if (FirstPassRewardTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FirstPassRewardTime);
		}
		num += collect_.CalculateSize(_map_collect_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserTowerLayerInfo other)
	{
		if (other != null)
		{
			if (other.LayerCfgId != 0)
			{
				LayerCfgId = other.LayerCfgId;
			}
			if (other.Pass)
			{
				Pass = other.Pass;
			}
			if (other.LastGrade != 0)
			{
				LastGrade = other.LastGrade;
			}
			if (other.LastPassTime != 0)
			{
				LastPassTime = other.LastPassTime;
			}
			if (other.FirstPassRewardTime != 0L)
			{
				FirstPassRewardTime = other.FirstPassRewardTime;
			}
			collect_.Add(other.collect_);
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
				LayerCfgId = input.ReadInt32();
				break;
			case 16u:
				Pass = input.ReadBool();
				break;
			case 24u:
				LastGrade = input.ReadInt32();
				break;
			case 32u:
				LastPassTime = input.ReadInt32();
				break;
			case 40u:
				FirstPassRewardTime = input.ReadInt64();
				break;
			case 50u:
				collect_.AddEntriesFrom(input, _map_collect_codec);
				break;
			}
		}
	}
}
