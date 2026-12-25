using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTaiWuUnrealSeaNodeClientInfo : IMessage<ConfigDataTaiWuUnrealSeaNodeClientInfo>, IMessage, IEquatable<ConfigDataTaiWuUnrealSeaNodeClientInfo>, IDeepCloneable<ConfigDataTaiWuUnrealSeaNodeClientInfo>
{
	private static readonly MessageParser<ConfigDataTaiWuUnrealSeaNodeClientInfo> _parser = new MessageParser<ConfigDataTaiWuUnrealSeaNodeClientInfo>(() => new ConfigDataTaiWuUnrealSeaNodeClientInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MapIdFieldNumber = 3;

	private int MapId_;

	public const int UnrealSeaInfoIdFieldNumber = 4;

	private int UnrealSeaInfoId_;

	public const int GridXFieldNumber = 5;

	private int GridX_;

	public const int GridYFieldNumber = 6;

	private int GridY_;

	public const int ActorIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_ActorIds_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> ActorIds_ = CommonFields.DefaultInts;

	public const int GridlistFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_Gridlist_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> Gridlist_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTaiWuUnrealSeaNodeClientInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTaiWuUnrealSeaNodeClientInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MapId
	{
		get
		{
			return MapId_;
		}
		set
		{
			MapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnrealSeaInfoId
	{
		get
		{
			return UnrealSeaInfoId_;
		}
		set
		{
			UnrealSeaInfoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GridX
	{
		get
		{
			return GridX_;
		}
		set
		{
			GridX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GridY
	{
		get
		{
			return GridY_;
		}
		set
		{
			GridY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ActorIds => ActorIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Gridlist => Gridlist_;

	[DebuggerNonUserCode]
	public ConfigDataTaiWuUnrealSeaNodeClientInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuUnrealSeaNodeClientInfo(ConfigDataTaiWuUnrealSeaNodeClientInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MapId_ = p1.MapId_;
		UnrealSeaInfoId_ = p1.UnrealSeaInfoId_;
		GridX_ = p1.GridX_;
		GridY_ = p1.GridY_;
		ActorIds_ = p1.ActorIds_.Clone();
		Gridlist_ = p1.Gridlist_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuUnrealSeaNodeClientInfo Clone()
	{
		return new ConfigDataTaiWuUnrealSeaNodeClientInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTaiWuUnrealSeaNodeClientInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuUnrealSeaNodeClientInfo p1)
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
		if (MapId != p1.MapId)
		{
			return false;
		}
		if (UnrealSeaInfoId != p1.UnrealSeaInfoId)
		{
			return false;
		}
		if (GridX != p1.GridX)
		{
			return false;
		}
		if (GridY != p1.GridY)
		{
			return false;
		}
		if (!ActorIds_.Equals(p1.ActorIds_))
		{
			return false;
		}
		if (!Gridlist_.Equals(p1.Gridlist_))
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
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
		}
		if (UnrealSeaInfoId != 0)
		{
			num ^= UnrealSeaInfoId.GetHashCode();
		}
		if (GridX != 0)
		{
			num ^= GridX.GetHashCode();
		}
		if (GridY != 0)
		{
			num ^= GridY.GetHashCode();
		}
		num ^= ActorIds_.GetHashCode();
		num ^= Gridlist_.GetHashCode();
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
		if (MapId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MapId);
		}
		if (UnrealSeaInfoId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(UnrealSeaInfoId);
		}
		if (GridX != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(GridX);
		}
		if (GridY != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(GridY);
		}
		ActorIds_.WriteTo(p1, _repeated_ActorIds_codec);
		Gridlist_.WriteTo(p1, _repeated_Gridlist_codec);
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
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (UnrealSeaInfoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnrealSeaInfoId);
		}
		if (GridX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridX);
		}
		if (GridY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridY);
		}
		num += ActorIds_.CalculateSize(_repeated_ActorIds_codec);
		num += Gridlist_.CalculateSize(_repeated_Gridlist_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTaiWuUnrealSeaNodeClientInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.MapId != 0)
		{
			MapId = p1.MapId;
		}
		if (p1.UnrealSeaInfoId != 0)
		{
			UnrealSeaInfoId = p1.UnrealSeaInfoId;
		}
		if (p1.GridX != 0)
		{
			GridX = p1.GridX;
		}
		if (p1.GridY != 0)
		{
			GridY = p1.GridY;
		}
		if (ActorIds_ == CommonFields.DefaultInts)
		{
			ActorIds_ = CommonFields.TempInts;
			ActorIds_.Add(p1.ActorIds_);
			if (ActorIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ActorIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ActorIds_.Add(p1.ActorIds_);
		}
		if (Gridlist_ == CommonFields.DefaultInts)
		{
			Gridlist_ = CommonFields.TempInts;
			Gridlist_.Add(p1.Gridlist_);
			if (Gridlist_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Gridlist_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Gridlist_.Add(p1.Gridlist_);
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
			case 24u:
				MapId = p1.ReadInt32();
				break;
			case 32u:
				UnrealSeaInfoId = p1.ReadInt32();
				break;
			case 40u:
				GridX = p1.ReadInt32();
				break;
			case 48u:
				GridY = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (ActorIds_ == CommonFields.DefaultInts)
				{
					ActorIds_ = CommonFields.TempInts;
					ActorIds_.AddEntriesFrom(p1, _repeated_ActorIds_codec);
					if (ActorIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ActorIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ActorIds_.AddEntriesFrom(p1, _repeated_ActorIds_codec);
				}
				break;
			case 64u:
			case 66u:
				if (Gridlist_ == CommonFields.DefaultInts)
				{
					Gridlist_ = CommonFields.TempInts;
					Gridlist_.AddEntriesFrom(p1, _repeated_Gridlist_codec);
					if (Gridlist_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Gridlist_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Gridlist_.AddEntriesFrom(p1, _repeated_Gridlist_codec);
				}
				break;
			}
		}
	}
}
