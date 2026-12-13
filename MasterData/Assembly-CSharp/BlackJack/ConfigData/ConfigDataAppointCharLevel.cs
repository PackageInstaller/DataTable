using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAppointCharLevel : IMessage<ConfigDataAppointCharLevel>, IMessage, IEquatable<ConfigDataAppointCharLevel>, IDeepCloneable<ConfigDataAppointCharLevel>
{
	private static readonly MessageParser<ConfigDataAppointCharLevel> _parser = new MessageParser<ConfigDataAppointCharLevel>(() => new ConfigDataAppointCharLevel());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_LevelList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> LevelList_ = CommonFields.DefaultInts;

	public const int DescriptionStrKeyFieldNumber = 4;

	private string DescriptionStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAppointCharLevel> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAppointCharLevelReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> LevelList => LevelList_;

	[DebuggerNonUserCode]
	public string DescriptionStrKey
	{
		get
		{
			return DescriptionStrKey_;
		}
		set
		{
			DescriptionStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Description => ConfigDataUtils._0024MGb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataAppointCharLevel()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAppointCharLevel(ConfigDataAppointCharLevel _1)
		: this()
	{
		ID_ = _1.ID_;
		LevelList_ = _1.LevelList_.Clone();
		DescriptionStrKey_ = _1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAppointCharLevel Clone()
	{
		return new ConfigDataAppointCharLevel(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAppointCharLevel);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAppointCharLevel _1)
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
		if (!LevelList_.Equals(_1.LevelList_))
		{
			return false;
		}
		if (DescriptionStrKey != _1.DescriptionStrKey)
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
		num ^= LevelList_.GetHashCode();
		if (DescriptionStrKey.Length != 0)
		{
			num ^= DescriptionStrKey.GetHashCode();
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
		LevelList_.WriteTo(_1, _repeated_LevelList_codec);
		if (DescriptionStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(DescriptionStrKey);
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
		num += LevelList_.CalculateSize(_repeated_LevelList_codec);
		if (DescriptionStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescriptionStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAppointCharLevel _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (LevelList_ == CommonFields.DefaultInts)
		{
			LevelList_ = CommonFields.TempInts;
			LevelList_.Add(_1.LevelList_);
			if (LevelList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LevelList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LevelList_.Add(_1.LevelList_);
		}
		if (_1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = _1.DescriptionStrKey;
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
			case 26u:
				if (LevelList_ == CommonFields.DefaultInts)
				{
					LevelList_ = CommonFields.TempInts;
					LevelList_.AddEntriesFrom(_1, _repeated_LevelList_codec);
					if (LevelList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LevelList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LevelList_.AddEntriesFrom(_1, _repeated_LevelList_codec);
				}
				break;
			case 34u:
				DescriptionStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
