using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFengShenStoreUIComplement : IMessage<ConfigDataFengShenStoreUIComplement>, IMessage, IEquatable<ConfigDataFengShenStoreUIComplement>, IDeepCloneable<ConfigDataFengShenStoreUIComplement>
{
	private static readonly MessageParser<ConfigDataFengShenStoreUIComplement> _parser = new MessageParser<ConfigDataFengShenStoreUIComplement>(() => new ConfigDataFengShenStoreUIComplement());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ShowTimeFieldNumber = 3;

	private float ShowTime_;

	public const int ChapterDescStrKeyFieldNumber = 4;

	private string ChapterDescStrKey_ = "";

	public const int TipsStrKeyFieldNumber = 5;

	private string TipsStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFengShenStoreUIComplement> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFengShenStoreUIComplementReflection.Descriptor.MessageTypes.get_Item(0);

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
	public float ShowTime
	{
		get
		{
			return ShowTime_;
		}
		set
		{
			ShowTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ChapterDescStrKey
	{
		get
		{
			return ChapterDescStrKey_;
		}
		set
		{
			ChapterDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ChapterDesc => ConfigDataUtils._0024MGb(ChapterDescStrKey);

	[DebuggerNonUserCode]
	public string TipsStrKey
	{
		get
		{
			return TipsStrKey_;
		}
		set
		{
			TipsStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Tips => ConfigDataUtils._0024MGb(TipsStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFengShenStoreUIComplement()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenStoreUIComplement(ConfigDataFengShenStoreUIComplement _1)
		: this()
	{
		ID_ = _1.ID_;
		ShowTime_ = _1.ShowTime_;
		ChapterDescStrKey_ = _1.ChapterDescStrKey_;
		TipsStrKey_ = _1.TipsStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenStoreUIComplement Clone()
	{
		return new ConfigDataFengShenStoreUIComplement(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFengShenStoreUIComplement);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFengShenStoreUIComplement _1)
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
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ShowTime, _1.ShowTime))
		{
			return false;
		}
		if (ChapterDescStrKey != _1.ChapterDescStrKey)
		{
			return false;
		}
		if (TipsStrKey != _1.TipsStrKey)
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
		if (ShowTime != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ShowTime);
		}
		if (ChapterDescStrKey.Length != 0)
		{
			num ^= ChapterDescStrKey.GetHashCode();
		}
		if (TipsStrKey.Length != 0)
		{
			num ^= TipsStrKey.GetHashCode();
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
		if (ShowTime != 0f)
		{
			_1.WriteRawTag(29);
			_1.WriteFloat(ShowTime);
		}
		if (ChapterDescStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(ChapterDescStrKey);
		}
		if (TipsStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(TipsStrKey);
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
		if (ShowTime != 0f)
		{
			num += 5;
		}
		if (ChapterDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ChapterDescStrKey);
		}
		if (TipsStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TipsStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFengShenStoreUIComplement _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ShowTime != 0f)
			{
				ShowTime = _1.ShowTime;
			}
			if (_1.ChapterDescStrKey.Length != 0)
			{
				ChapterDescStrKey = _1.ChapterDescStrKey;
			}
			if (_1.TipsStrKey.Length != 0)
			{
				TipsStrKey = _1.TipsStrKey;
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
			case 29u:
				ShowTime = _1.ReadFloat();
				break;
			case 34u:
				ChapterDescStrKey = string.Intern(_1.ReadString());
				break;
			case 42u:
				TipsStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
