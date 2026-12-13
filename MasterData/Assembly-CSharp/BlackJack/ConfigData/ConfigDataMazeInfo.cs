using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMazeInfo : IMessage<ConfigDataMazeInfo>, IMessage, IEquatable<ConfigDataMazeInfo>, IDeepCloneable<ConfigDataMazeInfo>
{
	private static readonly MessageParser<ConfigDataMazeInfo> _parser = new MessageParser<ConfigDataMazeInfo>(() => new ConfigDataMazeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int WorldGroupIDFieldNumber = 3;

	private int WorldGroupID_;

	public const int MirrortemIdFieldNumber = 4;

	private int MirrortemId_;

	public const int RollEventListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_RollEventList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> RollEventList_ = CommonFields.DefaultInts;

	public const int StoneEventListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_StoneEventList_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> StoneEventList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMazeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMazeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int WorldGroupID
	{
		get
		{
			return WorldGroupID_;
		}
		set
		{
			WorldGroupID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MirrortemId
	{
		get
		{
			return MirrortemId_;
		}
		set
		{
			MirrortemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RollEventList => RollEventList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> StoneEventList => StoneEventList_;

	[DebuggerNonUserCode]
	public ConfigDataMazeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMazeInfo(ConfigDataMazeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		WorldGroupID_ = _1.WorldGroupID_;
		MirrortemId_ = _1.MirrortemId_;
		RollEventList_ = _1.RollEventList_.Clone();
		StoneEventList_ = _1.StoneEventList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMazeInfo Clone()
	{
		return new ConfigDataMazeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMazeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMazeInfo _1)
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
		if (WorldGroupID != _1.WorldGroupID)
		{
			return false;
		}
		if (MirrortemId != _1.MirrortemId)
		{
			return false;
		}
		if (!RollEventList_.Equals(_1.RollEventList_))
		{
			return false;
		}
		if (!StoneEventList_.Equals(_1.StoneEventList_))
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
		if (WorldGroupID != 0)
		{
			num ^= WorldGroupID.GetHashCode();
		}
		if (MirrortemId != 0)
		{
			num ^= MirrortemId.GetHashCode();
		}
		num ^= RollEventList_.GetHashCode();
		num ^= StoneEventList_.GetHashCode();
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
		if (WorldGroupID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(WorldGroupID);
		}
		if (MirrortemId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MirrortemId);
		}
		RollEventList_.WriteTo(_1, _repeated_RollEventList_codec);
		StoneEventList_.WriteTo(_1, _repeated_StoneEventList_codec);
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
		if (WorldGroupID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WorldGroupID);
		}
		if (MirrortemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MirrortemId);
		}
		num += RollEventList_.CalculateSize(_repeated_RollEventList_codec);
		num += StoneEventList_.CalculateSize(_repeated_StoneEventList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMazeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.WorldGroupID != 0)
		{
			WorldGroupID = _1.WorldGroupID;
		}
		if (_1.MirrortemId != 0)
		{
			MirrortemId = _1.MirrortemId;
		}
		if (RollEventList_ == CommonFields.DefaultInts)
		{
			RollEventList_ = CommonFields.TempInts;
			RollEventList_.Add(_1.RollEventList_);
			if (RollEventList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RollEventList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RollEventList_.Add(_1.RollEventList_);
		}
		if (StoneEventList_ == CommonFields.DefaultInts)
		{
			StoneEventList_ = CommonFields.TempInts;
			StoneEventList_.Add(_1.StoneEventList_);
			if (StoneEventList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				StoneEventList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			StoneEventList_.Add(_1.StoneEventList_);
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
				WorldGroupID = _1.ReadInt32();
				break;
			case 32u:
				MirrortemId = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (RollEventList_ == CommonFields.DefaultInts)
				{
					RollEventList_ = CommonFields.TempInts;
					RollEventList_.AddEntriesFrom(_1, _repeated_RollEventList_codec);
					if (RollEventList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RollEventList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RollEventList_.AddEntriesFrom(_1, _repeated_RollEventList_codec);
				}
				break;
			case 48u:
			case 50u:
				if (StoneEventList_ == CommonFields.DefaultInts)
				{
					StoneEventList_ = CommonFields.TempInts;
					StoneEventList_.AddEntriesFrom(_1, _repeated_StoneEventList_codec);
					if (StoneEventList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						StoneEventList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					StoneEventList_.AddEntriesFrom(_1, _repeated_StoneEventList_codec);
				}
				break;
			}
		}
	}
}
