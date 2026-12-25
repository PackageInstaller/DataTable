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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTaiWuLinkageMapClientInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuLinkageMapClientInfo(ConfigDataTaiWuLinkageMapClientInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MapPrefabPath_ = p1.MapPrefabPath_;
		EffectIds_ = p1.EffectIds_.Clone();
		GridCenterOffX_ = p1.GridCenterOffX_;
		GridCenterOffY_ = p1.GridCenterOffY_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuLinkageMapClientInfo Clone()
	{
		return new ConfigDataTaiWuLinkageMapClientInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTaiWuLinkageMapClientInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuLinkageMapClientInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (MapPrefabPath != p1.MapPrefabPath)
		{
			return false;
		}
		if (!EffectIds_.Equals(p1.EffectIds_))
		{
			return false;
		}
		if (GridCenterOffX != p1.GridCenterOffX)
		{
			return false;
		}
		if (GridCenterOffY != p1.GridCenterOffY)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (MapPrefabPath.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(MapPrefabPath);
		}
		EffectIds_.WriteTo(p1, _repeated_EffectIds_codec);
		if (GridCenterOffX != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(GridCenterOffX);
		}
		if (GridCenterOffY != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(GridCenterOffY);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(NameStrKey);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ConfigDataTaiWuLinkageMapClientInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.MapPrefabPath.Length != 0)
		{
			MapPrefabPath = p1.MapPrefabPath;
		}
		if (EffectIds_ == CommonFields.DefaultInts)
		{
			EffectIds_ = CommonFields.TempInts;
			EffectIds_.Add(p1.EffectIds_);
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
			EffectIds_.Add(p1.EffectIds_);
		}
		if (p1.GridCenterOffX != 0)
		{
			GridCenterOffX = p1.GridCenterOffX;
		}
		if (p1.GridCenterOffY != 0)
		{
			GridCenterOffY = p1.GridCenterOffY;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 26u:
				MapPrefabPath = string.Intern(p1.ReadString());
				break;
			case 32u:
			case 34u:
				if (EffectIds_ == CommonFields.DefaultInts)
				{
					EffectIds_ = CommonFields.TempInts;
					EffectIds_.AddEntriesFrom(p1, _repeated_EffectIds_codec);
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
					EffectIds_.AddEntriesFrom(p1, _repeated_EffectIds_codec);
				}
				break;
			case 40u:
				GridCenterOffX = p1.ReadInt32();
				break;
			case 48u:
				GridCenterOffY = p1.ReadInt32();
				break;
			case 58u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
