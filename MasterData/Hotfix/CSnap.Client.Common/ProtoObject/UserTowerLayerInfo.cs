using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserTowerLayerInfo : IMessage<UserTowerLayerInfo>, IMessage, IEquatable<UserTowerLayerInfo>, IDeepCloneable<UserTowerLayerInfo>
{
	private static readonly MessageParser<UserTowerLayerInfo> _parser = new MessageParser<UserTowerLayerInfo>(() => new UserTowerLayerInfo());

	private UnknownFieldSet _unknownFields;

	public const int LayerCfgIdFieldNumber = 1;

	private int layerCfgId_;

	public const int PassFieldNumber = 2;

	private bool pass_;

	public const int HasGainFirstRewardFieldNumber = 3;

	private bool hasGainFirstReward_;

	public const int CollectFieldNumber = 4;

	private static readonly MapField<int, int>.Codec _map_collect_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 34u);

	private readonly MapField<int, int> collect_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<UserTowerLayerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleTowerReflection.Descriptor.MessageTypes.get_Item(1);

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
	public bool HasGainFirstReward
	{
		get
		{
			return hasGainFirstReward_;
		}
		set
		{
			hasGainFirstReward_ = value;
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
		hasGainFirstReward_ = other.hasGainFirstReward_;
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
		if (HasGainFirstReward != other.HasGainFirstReward)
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
		if (HasGainFirstReward)
		{
			num ^= HasGainFirstReward.GetHashCode();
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
		if (HasGainFirstReward)
		{
			output.WriteRawTag(24);
			output.WriteBool(HasGainFirstReward);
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
		if (HasGainFirstReward)
		{
			num += 2;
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
			if (other.HasGainFirstReward)
			{
				HasGainFirstReward = other.HasGainFirstReward;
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
				HasGainFirstReward = input.ReadBool();
				break;
			case 34u:
				collect_.AddEntriesFrom(input, _map_collect_codec);
				break;
			}
		}
	}
}
