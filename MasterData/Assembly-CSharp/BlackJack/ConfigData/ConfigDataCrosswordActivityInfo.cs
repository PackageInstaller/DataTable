using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCrosswordActivityInfo : IMessage<ConfigDataCrosswordActivityInfo>, IMessage, IEquatable<ConfigDataCrosswordActivityInfo>, IDeepCloneable<ConfigDataCrosswordActivityInfo>
{
	private static readonly MessageParser<ConfigDataCrosswordActivityInfo> _parser = new MessageParser<ConfigDataCrosswordActivityInfo>(() => new ConfigDataCrosswordActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_LevelIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> LevelIds_ = CommonFields.DefaultInts;

	public const int MapIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_MapIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> MapIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCrosswordActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCrosswordActivityInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> LevelIds => LevelIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> MapIds => MapIds_;

	[DebuggerNonUserCode]
	public ConfigDataCrosswordActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCrosswordActivityInfo(ConfigDataCrosswordActivityInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LevelIds_ = p1.LevelIds_.Clone();
		MapIds_ = p1.MapIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCrosswordActivityInfo Clone()
	{
		return new ConfigDataCrosswordActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCrosswordActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCrosswordActivityInfo p1)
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
		if (!LevelIds_.Equals(p1.LevelIds_))
		{
			return false;
		}
		if (!MapIds_.Equals(p1.MapIds_))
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
		num ^= LevelIds_.GetHashCode();
		num ^= MapIds_.GetHashCode();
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
		LevelIds_.WriteTo(p1, _repeated_LevelIds_codec);
		MapIds_.WriteTo(p1, _repeated_MapIds_codec);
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
		num += LevelIds_.CalculateSize(_repeated_LevelIds_codec);
		num += MapIds_.CalculateSize(_repeated_MapIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCrosswordActivityInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (LevelIds_ == CommonFields.DefaultInts)
		{
			LevelIds_ = CommonFields.TempInts;
			LevelIds_.Add(p1.LevelIds_);
			if (LevelIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LevelIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LevelIds_.Add(p1.LevelIds_);
		}
		if (MapIds_ == CommonFields.DefaultInts)
		{
			MapIds_ = CommonFields.TempInts;
			MapIds_.Add(p1.MapIds_);
			if (MapIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MapIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MapIds_.Add(p1.MapIds_);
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
			case 26u:
				if (LevelIds_ == CommonFields.DefaultInts)
				{
					LevelIds_ = CommonFields.TempInts;
					LevelIds_.AddEntriesFrom(p1, _repeated_LevelIds_codec);
					if (LevelIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LevelIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LevelIds_.AddEntriesFrom(p1, _repeated_LevelIds_codec);
				}
				break;
			case 32u:
			case 34u:
				if (MapIds_ == CommonFields.DefaultInts)
				{
					MapIds_ = CommonFields.TempInts;
					MapIds_.AddEntriesFrom(p1, _repeated_MapIds_codec);
					if (MapIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MapIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MapIds_.AddEntriesFrom(p1, _repeated_MapIds_codec);
				}
				break;
			}
		}
	}
}
