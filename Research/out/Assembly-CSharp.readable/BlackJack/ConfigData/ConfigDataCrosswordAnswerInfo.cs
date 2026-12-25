using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCrosswordAnswerInfo : IMessage<ConfigDataCrosswordAnswerInfo>, IMessage, IEquatable<ConfigDataCrosswordAnswerInfo>, IDeepCloneable<ConfigDataCrosswordAnswerInfo>
{
	private static readonly MessageParser<ConfigDataCrosswordAnswerInfo> _parser = new MessageParser<ConfigDataCrosswordAnswerInfo>(() => new ConfigDataCrosswordAnswerInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MapIdFieldNumber = 3;

	private int MapId_;

	public const int AnswerListFieldNumber = 4;

	private static readonly FieldCodec<CrosswordAnswerInfo> _repeated_AnswerList_codec = FieldCodec.ForMessage(34u, CrosswordAnswerInfo.Parser);

	private RepeatedField<CrosswordAnswerInfo> AnswerList_ = CommonFields.DefaultCrosswordAnswerInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCrosswordAnswerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCrosswordAnswerInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<CrosswordAnswerInfo> AnswerList => AnswerList_;

	[DebuggerNonUserCode]
	public ConfigDataCrosswordAnswerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCrosswordAnswerInfo(ConfigDataCrosswordAnswerInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MapId_ = p1.MapId_;
		AnswerList_ = p1.AnswerList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCrosswordAnswerInfo Clone()
	{
		return new ConfigDataCrosswordAnswerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCrosswordAnswerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCrosswordAnswerInfo p1)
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
		if (!AnswerList_.Equals(p1.AnswerList_))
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
		num ^= AnswerList_.GetHashCode();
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
		AnswerList_.WriteTo(p1, _repeated_AnswerList_codec);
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
		num += AnswerList_.CalculateSize(_repeated_AnswerList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCrosswordAnswerInfo p1)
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
		if (AnswerList_ == CommonFields.DefaultCrosswordAnswerInfos)
		{
			AnswerList_ = CommonFields.TempCrosswordAnswerInfos;
			AnswerList_.Add(p1.AnswerList_);
			if (AnswerList_.Count != 0)
			{
				CommonFields.TempCrosswordAnswerInfos = new RepeatedField<CrosswordAnswerInfo>();
			}
			else
			{
				AnswerList_ = CommonFields.DefaultCrosswordAnswerInfos;
			}
		}
		else
		{
			AnswerList_.Add(p1.AnswerList_);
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
			case 34u:
				if (AnswerList_ == CommonFields.DefaultCrosswordAnswerInfos)
				{
					AnswerList_ = CommonFields.TempCrosswordAnswerInfos;
					AnswerList_.AddEntriesFrom(p1, _repeated_AnswerList_codec);
					if (AnswerList_.Count != 0)
					{
						CommonFields.TempCrosswordAnswerInfos = new RepeatedField<CrosswordAnswerInfo>();
					}
					else
					{
						AnswerList_ = CommonFields.DefaultCrosswordAnswerInfos;
					}
				}
				else
				{
					AnswerList_.AddEntriesFrom(p1, _repeated_AnswerList_codec);
				}
				break;
			}
		}
	}
}
