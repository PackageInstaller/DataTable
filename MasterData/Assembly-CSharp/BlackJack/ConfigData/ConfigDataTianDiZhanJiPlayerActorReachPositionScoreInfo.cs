using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo : IMessage<ConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo>, IMessage, IEquatable<ConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo>, IDeepCloneable<ConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo>
{
	private static readonly MessageParser<ConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo> _parser = new MessageParser<ConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo>(() => new ConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ScoreFieldNumber = 3;

	private int Score_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo(ConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Score_ = _1.Score_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo Clone()
	{
		return new ConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo _1)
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
		if (Score != _1.Score)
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
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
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
		if (Score != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Score);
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
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Score != 0)
			{
				Score = _1.Score;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				Score = _1.ReadInt32();
				break;
			}
		}
	}
}
