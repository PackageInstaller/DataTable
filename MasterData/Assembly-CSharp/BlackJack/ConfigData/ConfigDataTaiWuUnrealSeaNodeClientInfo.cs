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
	public ConfigDataTaiWuUnrealSeaNodeClientInfo(ConfigDataTaiWuUnrealSeaNodeClientInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MapId_ = _1.MapId_;
		UnrealSeaInfoId_ = _1.UnrealSeaInfoId_;
		GridX_ = _1.GridX_;
		GridY_ = _1.GridY_;
		ActorIds_ = _1.ActorIds_.Clone();
		Gridlist_ = _1.Gridlist_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuUnrealSeaNodeClientInfo Clone()
	{
		return new ConfigDataTaiWuUnrealSeaNodeClientInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTaiWuUnrealSeaNodeClientInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuUnrealSeaNodeClientInfo _1)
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
		if (MapId != _1.MapId)
		{
			return false;
		}
		if (UnrealSeaInfoId != _1.UnrealSeaInfoId)
		{
			return false;
		}
		if (GridX != _1.GridX)
		{
			return false;
		}
		if (GridY != _1.GridY)
		{
			return false;
		}
		if (!ActorIds_.Equals(_1.ActorIds_))
		{
			return false;
		}
		if (!Gridlist_.Equals(_1.Gridlist_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (MapId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MapId);
		}
		if (UnrealSeaInfoId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(UnrealSeaInfoId);
		}
		if (GridX != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(GridX);
		}
		if (GridY != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(GridY);
		}
		ActorIds_.WriteTo(_1, _repeated_ActorIds_codec);
		Gridlist_.WriteTo(_1, _repeated_Gridlist_codec);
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
	public void MergeFrom(ConfigDataTaiWuUnrealSeaNodeClientInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.MapId != 0)
		{
			MapId = _1.MapId;
		}
		if (_1.UnrealSeaInfoId != 0)
		{
			UnrealSeaInfoId = _1.UnrealSeaInfoId;
		}
		if (_1.GridX != 0)
		{
			GridX = _1.GridX;
		}
		if (_1.GridY != 0)
		{
			GridY = _1.GridY;
		}
		if (ActorIds_ == CommonFields.DefaultInts)
		{
			ActorIds_ = CommonFields.TempInts;
			ActorIds_.Add(_1.ActorIds_);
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
			ActorIds_.Add(_1.ActorIds_);
		}
		if (Gridlist_ == CommonFields.DefaultInts)
		{
			Gridlist_ = CommonFields.TempInts;
			Gridlist_.Add(_1.Gridlist_);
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
			Gridlist_.Add(_1.Gridlist_);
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
				MapId = _1.ReadInt32();
				break;
			case 32u:
				UnrealSeaInfoId = _1.ReadInt32();
				break;
			case 40u:
				GridX = _1.ReadInt32();
				break;
			case 48u:
				GridY = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (ActorIds_ == CommonFields.DefaultInts)
				{
					ActorIds_ = CommonFields.TempInts;
					ActorIds_.AddEntriesFrom(_1, _repeated_ActorIds_codec);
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
					ActorIds_.AddEntriesFrom(_1, _repeated_ActorIds_codec);
				}
				break;
			case 64u:
			case 66u:
				if (Gridlist_ == CommonFields.DefaultInts)
				{
					Gridlist_ = CommonFields.TempInts;
					Gridlist_.AddEntriesFrom(_1, _repeated_Gridlist_codec);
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
					Gridlist_.AddEntriesFrom(_1, _repeated_Gridlist_codec);
				}
				break;
			}
		}
	}
}
