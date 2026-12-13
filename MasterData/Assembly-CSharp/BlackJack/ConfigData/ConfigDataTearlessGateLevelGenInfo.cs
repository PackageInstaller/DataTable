using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateLevelGenInfo : IMessage<ConfigDataTearlessGateLevelGenInfo>, IMessage, IEquatable<ConfigDataTearlessGateLevelGenInfo>, IDeepCloneable<ConfigDataTearlessGateLevelGenInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateLevelGenInfo> _parser = new MessageParser<ConfigDataTearlessGateLevelGenInfo>(() => new ConfigDataTearlessGateLevelGenInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroundIdFieldNumber = 3;

	private int GroundId_;

	public const int GridMaterialFieldNumber = 4;

	private static readonly FieldCodec<GridMatInfo> _repeated_GridMaterial_codec = FieldCodec.ForMessage(34u, GridMatInfo.Parser);

	private RepeatedField<GridMatInfo> GridMaterial_ = CommonFields.DefaultGridMatInfos;

	public ConfigDataTearlessGateLevelGroundInfo GroundConf { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateLevelGenInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateLevelGenInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GroundId
	{
		get
		{
			return GroundId_;
		}
		set
		{
			GroundId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<GridMatInfo> GridMaterial => GridMaterial_;

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateLevelGenInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateLevelGenInfo(ConfigDataTearlessGateLevelGenInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		GroundId_ = _1.GroundId_;
		GridMaterial_ = _1.GridMaterial_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateLevelGenInfo Clone()
	{
		return new ConfigDataTearlessGateLevelGenInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateLevelGenInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateLevelGenInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (GroundId != _1.GroundId)
		{
			return false;
		}
		if (!GridMaterial_.Equals(_1.GridMaterial_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (GroundId != 0)
		{
			num ^= GroundId.GetHashCode();
		}
		num ^= GridMaterial_.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (GroundId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(GroundId);
		}
		GridMaterial_.WriteTo(_1, _repeated_GridMaterial_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (GroundId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroundId);
		}
		num += GridMaterial_.CalculateSize(_repeated_GridMaterial_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateLevelGenInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.GroundId != 0)
		{
			GroundId = _1.GroundId;
		}
		if (GridMaterial_ == CommonFields.DefaultGridMatInfos)
		{
			GridMaterial_ = CommonFields.TempGridMatInfos;
			GridMaterial_.Add(_1.GridMaterial_);
			if (GridMaterial_.Count != 0)
			{
				CommonFields.TempGridMatInfos = new RepeatedField<GridMatInfo>();
			}
			else
			{
				GridMaterial_ = CommonFields.DefaultGridMatInfos;
			}
		}
		else
		{
			GridMaterial_.Add(_1.GridMaterial_);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				GroundId = _1.ReadInt32();
				break;
			case 34u:
				if (GridMaterial_ == CommonFields.DefaultGridMatInfos)
				{
					GridMaterial_ = CommonFields.TempGridMatInfos;
					GridMaterial_.AddEntriesFrom(_1, _repeated_GridMaterial_codec);
					if (GridMaterial_.Count != 0)
					{
						CommonFields.TempGridMatInfos = new RepeatedField<GridMatInfo>();
					}
					else
					{
						GridMaterial_ = CommonFields.DefaultGridMatInfos;
					}
				}
				else
				{
					GridMaterial_.AddEntriesFrom(_1, _repeated_GridMaterial_codec);
				}
				break;
			}
		}
	}
}
