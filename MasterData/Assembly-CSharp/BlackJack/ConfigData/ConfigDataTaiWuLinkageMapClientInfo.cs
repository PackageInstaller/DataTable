using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTaiWuLinkageMapClientInfo : IMessage<ConfigDataTaiWuLinkageMapClientInfo>, IMessage, IEquatable<ConfigDataTaiWuLinkageMapClientInfo>, IDeepCloneable<ConfigDataTaiWuLinkageMapClientInfo>
{
	private static readonly MessageParser<ConfigDataTaiWuLinkageMapClientInfo> _parser = new MessageParser<ConfigDataTaiWuLinkageMapClientInfo>(() => new ConfigDataTaiWuLinkageMapClientInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MapPrefabPathFieldNumber = 3;

	private string MapPrefabPath_ = "";

	public const int EffectIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_EffectIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> EffectIds_ = CommonFields.DefaultInts;

	public const int GridCenterOffXFieldNumber = 5;

	private int GridCenterOffX_;

	public const int GridCenterOffYFieldNumber = 6;

	private int GridCenterOffY_;

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTaiWuLinkageMapClientInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTaiWuLinkageMapClientInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MapPrefabPath
	{
		get
		{
			return MapPrefabPath_;
		}
		set
		{
			MapPrefabPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> EffectIds => EffectIds_;

	[DebuggerNonUserCode]
	public int GridCenterOffX
	{
		get
		{
			return GridCenterOffX_;
		}
		set
		{
			GridCenterOffX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GridCenterOffY
	{
		get
		{
			return GridCenterOffY_;
		}
		set
		{
			GridCenterOffY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTaiWuLinkageMapClientInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuLinkageMapClientInfo(ConfigDataTaiWuLinkageMapClientInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MapPrefabPath_ = _1.MapPrefabPath_;
		EffectIds_ = _1.EffectIds_.Clone();
		GridCenterOffX_ = _1.GridCenterOffX_;
		GridCenterOffY_ = _1.GridCenterOffY_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuLinkageMapClientInfo Clone()
	{
		return new ConfigDataTaiWuLinkageMapClientInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTaiWuLinkageMapClientInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuLinkageMapClientInfo _1)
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
		if (MapPrefabPath != _1.MapPrefabPath)
		{
			return false;
		}
		if (!EffectIds_.Equals(_1.EffectIds_))
		{
			return false;
		}
		if (GridCenterOffX != _1.GridCenterOffX)
		{
			return false;
		}
		if (GridCenterOffY != _1.GridCenterOffY)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		if (MapPrefabPath.Length != 0)
		{
			num ^= MapPrefabPath.GetHashCode();
		}
		num ^= EffectIds_.GetHashCode();
		if (GridCenterOffX != 0)
		{
			num ^= GridCenterOffX.GetHashCode();
		}
		if (GridCenterOffY != 0)
		{
			num ^= GridCenterOffY.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (MapPrefabPath.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(MapPrefabPath);
		}
		EffectIds_.WriteTo(_1, _repeated_EffectIds_codec);
		if (GridCenterOffX != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(GridCenterOffX);
		}
		if (GridCenterOffY != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(GridCenterOffY);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(NameStrKey);
		}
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
		if (MapPrefabPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MapPrefabPath);
		}
		num += EffectIds_.CalculateSize(_repeated_EffectIds_codec);
		if (GridCenterOffX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridCenterOffX);
		}
		if (GridCenterOffY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridCenterOffY);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTaiWuLinkageMapClientInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.MapPrefabPath.Length != 0)
		{
			MapPrefabPath = _1.MapPrefabPath;
		}
		if (EffectIds_ == CommonFields.DefaultInts)
		{
			EffectIds_ = CommonFields.TempInts;
			EffectIds_.Add(_1.EffectIds_);
			if (EffectIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EffectIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EffectIds_.Add(_1.EffectIds_);
		}
		if (_1.GridCenterOffX != 0)
		{
			GridCenterOffX = _1.GridCenterOffX;
		}
		if (_1.GridCenterOffY != 0)
		{
			GridCenterOffY = _1.GridCenterOffY;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
			case 26u:
				MapPrefabPath = string.Intern(_1.ReadString());
				break;
			case 32u:
			case 34u:
				if (EffectIds_ == CommonFields.DefaultInts)
				{
					EffectIds_ = CommonFields.TempInts;
					EffectIds_.AddEntriesFrom(_1, _repeated_EffectIds_codec);
					if (EffectIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EffectIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EffectIds_.AddEntriesFrom(_1, _repeated_EffectIds_codec);
				}
				break;
			case 40u:
				GridCenterOffX = _1.ReadInt32();
				break;
			case 48u:
				GridCenterOffY = _1.ReadInt32();
				break;
			case 58u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
