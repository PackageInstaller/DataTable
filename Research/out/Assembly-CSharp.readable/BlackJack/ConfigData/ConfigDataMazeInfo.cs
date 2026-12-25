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
	public ConfigDataMazeInfo(ConfigDataMazeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		WorldGroupID_ = p1.WorldGroupID_;
		MirrortemId_ = p1.MirrortemId_;
		RollEventList_ = p1.RollEventList_.Clone();
		StoneEventList_ = p1.StoneEventList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMazeInfo Clone()
	{
		return new ConfigDataMazeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMazeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMazeInfo p1)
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
		if (WorldGroupID != p1.WorldGroupID)
		{
			return false;
		}
		if (MirrortemId != p1.MirrortemId)
		{
			return false;
		}
		if (!RollEventList_.Equals(p1.RollEventList_))
		{
			return false;
		}
		if (!StoneEventList_.Equals(p1.StoneEventList_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (WorldGroupID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(WorldGroupID);
		}
		if (MirrortemId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MirrortemId);
		}
		RollEventList_.WriteTo(p1, _repeated_RollEventList_codec);
		StoneEventList_.WriteTo(p1, _repeated_StoneEventList_codec);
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
	public void MergeFrom(ConfigDataMazeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.WorldGroupID != 0)
		{
			WorldGroupID = p1.WorldGroupID;
		}
		if (p1.MirrortemId != 0)
		{
			MirrortemId = p1.MirrortemId;
		}
		if (RollEventList_ == CommonFields.DefaultInts)
		{
			RollEventList_ = CommonFields.TempInts;
			RollEventList_.Add(p1.RollEventList_);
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
			RollEventList_.Add(p1.RollEventList_);
		}
		if (StoneEventList_ == CommonFields.DefaultInts)
		{
			StoneEventList_ = CommonFields.TempInts;
			StoneEventList_.Add(p1.StoneEventList_);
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
			StoneEventList_.Add(p1.StoneEventList_);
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
				WorldGroupID = p1.ReadInt32();
				break;
			case 32u:
				MirrortemId = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (RollEventList_ == CommonFields.DefaultInts)
				{
					RollEventList_ = CommonFields.TempInts;
					RollEventList_.AddEntriesFrom(p1, _repeated_RollEventList_codec);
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
					RollEventList_.AddEntriesFrom(p1, _repeated_RollEventList_codec);
				}
				break;
			case 48u:
			case 50u:
				if (StoneEventList_ == CommonFields.DefaultInts)
				{
					StoneEventList_ = CommonFields.TempInts;
					StoneEventList_.AddEntriesFrom(p1, _repeated_StoneEventList_codec);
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
					StoneEventList_.AddEntriesFrom(p1, _repeated_StoneEventList_codec);
				}
				break;
			}
		}
	}
}
