using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTianDiZhanJiLevelScoreInfo : IMessage<ConfigDataTianDiZhanJiLevelScoreInfo>, IMessage, IEquatable<ConfigDataTianDiZhanJiLevelScoreInfo>, IDeepCloneable<ConfigDataTianDiZhanJiLevelScoreInfo>
{
	private static readonly MessageParser<ConfigDataTianDiZhanJiLevelScoreInfo> _parser = new MessageParser<ConfigDataTianDiZhanJiLevelScoreInfo>(() => new ConfigDataTianDiZhanJiLevelScoreInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ScoreMultiFieldNumber = 3;

	private int ScoreMulti_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTianDiZhanJiLevelScoreInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTianDiZhanJiLevelScoreInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ScoreMulti
	{
		get
		{
			return ScoreMulti_;
		}
		set
		{
			ScoreMulti_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiLevelScoreInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiLevelScoreInfo(ConfigDataTianDiZhanJiLevelScoreInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ScoreMulti_ = _1.ScoreMulti_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiLevelScoreInfo Clone()
	{
		return new ConfigDataTianDiZhanJiLevelScoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTianDiZhanJiLevelScoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianDiZhanJiLevelScoreInfo _1)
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
		if (ScoreMulti != _1.ScoreMulti)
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
		if (ScoreMulti != 0)
		{
			num ^= ScoreMulti.GetHashCode();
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
		if (ScoreMulti != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ScoreMulti);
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
		if (ScoreMulti != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ScoreMulti);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTianDiZhanJiLevelScoreInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ScoreMulti != 0)
			{
				ScoreMulti = _1.ScoreMulti;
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
				ScoreMulti = _1.ReadInt32();
				break;
			}
		}
	}
}
