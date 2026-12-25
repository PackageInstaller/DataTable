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

	public string Description => ConfigDataUtils._0024Shb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardEffectInfo(ConfigDataSouShenCardEffectInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Effects_ = p1.Effects_.Clone();
		BindTag_ = p1.BindTag_;
		DescriptionStrKey_ = p1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardEffectInfo Clone()
	{
		return new ConfigDataSouShenCardEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenCardEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenCardEffectInfo p1)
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
		if (!Effects_.Equals(p1.Effects_))
		{
			return false;
		}
		if (BindTag != p1.BindTag)
		{
			return false;
		}
		if (DescriptionStrKey != p1.DescriptionStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		Effects_.WriteTo(p1, _repeated_Effects_codec);
		if (BindTag != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BindTag);
		}
		if (DescriptionStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(DescriptionStrKey);
		}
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
	public void MergeFrom(ConfigDataSouShenCardEffectInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Effects_ == CommonFields.DefaultInts)
		{
			Effects_ = CommonFields.TempInts;
			Effects_.Add(p1.Effects_);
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
			Effects_.Add(p1.Effects_);
		}
		if (p1.BindTag != 0)
		{
			BindTag = p1.BindTag;
		}
		if (p1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = p1.DescriptionStrKey;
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
				if (Effects_ == CommonFields.DefaultInts)
				{
					Effects_ = CommonFields.TempInts;
					Effects_.AddEntriesFrom(p1, _repeated_Effects_codec);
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
					Effects_.AddEntriesFrom(p1, _repeated_Effects_codec);
				}
				break;
			case 32u:
				BindTag = p1.ReadInt32();
				break;
			case 42u:
				DescriptionStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
