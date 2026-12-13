using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenCardEffectInfo : IMessage<ConfigDataSouShenCardEffectInfo>, IMessage, IEquatable<ConfigDataSouShenCardEffectInfo>, IDeepCloneable<ConfigDataSouShenCardEffectInfo>
{
	private static readonly MessageParser<ConfigDataSouShenCardEffectInfo> _parser = new MessageParser<ConfigDataSouShenCardEffectInfo>(() => new ConfigDataSouShenCardEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EffectsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_Effects_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> Effects_ = CommonFields.DefaultInts;

	public const int BindTagFieldNumber = 4;

	private int BindTag_;

	public const int DescriptionStrKeyFieldNumber = 5;

	private string DescriptionStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenCardEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenCardEffectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> Effects => Effects_;

	[DebuggerNonUserCode]
	public int BindTag
	{
		get
		{
			return BindTag_;
		}
		set
		{
			BindTag_ = value;
		}
	}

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
	public ConfigDataSouShenCardEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardEffectInfo(ConfigDataSouShenCardEffectInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Effects_ = _1.Effects_.Clone();
		BindTag_ = _1.BindTag_;
		DescriptionStrKey_ = _1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardEffectInfo Clone()
	{
		return new ConfigDataSouShenCardEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSouShenCardEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenCardEffectInfo _1)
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
		if (!Effects_.Equals(_1.Effects_))
		{
			return false;
		}
		if (BindTag != _1.BindTag)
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
		num ^= Effects_.GetHashCode();
		if (BindTag != 0)
		{
			num ^= BindTag.GetHashCode();
		}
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
		Effects_.WriteTo(_1, _repeated_Effects_codec);
		if (BindTag != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BindTag);
		}
		if (DescriptionStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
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
		num += Effects_.CalculateSize(_repeated_Effects_codec);
		if (BindTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BindTag);
		}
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
	public void MergeFrom(ConfigDataSouShenCardEffectInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (Effects_ == CommonFields.DefaultInts)
		{
			Effects_ = CommonFields.TempInts;
			Effects_.Add(_1.Effects_);
			if (Effects_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Effects_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Effects_.Add(_1.Effects_);
		}
		if (_1.BindTag != 0)
		{
			BindTag = _1.BindTag;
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
				if (Effects_ == CommonFields.DefaultInts)
				{
					Effects_ = CommonFields.TempInts;
					Effects_.AddEntriesFrom(_1, _repeated_Effects_codec);
					if (Effects_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Effects_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Effects_.AddEntriesFrom(_1, _repeated_Effects_codec);
				}
				break;
			case 32u:
				BindTag = _1.ReadInt32();
				break;
			case 42u:
				DescriptionStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
