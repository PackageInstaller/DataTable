using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateChooseEventInfo : IMessage<ConfigDataTearlessGateChooseEventInfo>, IMessage, IEquatable<ConfigDataTearlessGateChooseEventInfo>, IDeepCloneable<ConfigDataTearlessGateChooseEventInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateChooseEventInfo> _parser = new MessageParser<ConfigDataTearlessGateChooseEventInfo>(() => new ConfigDataTearlessGateChooseEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ChooseEffectListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ChooseEffectList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> ChooseEffectList_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 4;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 5;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateChooseEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateChooseEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> ChooseEffectList => ChooseEffectList_;

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateChooseEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateChooseEventInfo(ConfigDataTearlessGateChooseEventInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ChooseEffectList_ = _1.ChooseEffectList_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateChooseEventInfo Clone()
	{
		return new ConfigDataTearlessGateChooseEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateChooseEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateChooseEventInfo _1)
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
		if (!ChooseEffectList_.Equals(_1.ChooseEffectList_))
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		num ^= ChooseEffectList_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		ChooseEffectList_.WriteTo(_1, _repeated_ChooseEffectList_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(DescStrKey);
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
		num += ChooseEffectList_.CalculateSize(_repeated_ChooseEffectList_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateChooseEventInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (ChooseEffectList_ == CommonFields.DefaultInts)
		{
			ChooseEffectList_ = CommonFields.TempInts;
			ChooseEffectList_.Add(_1.ChooseEffectList_);
			if (ChooseEffectList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ChooseEffectList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ChooseEffectList_.Add(_1.ChooseEffectList_);
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				if (ChooseEffectList_ == CommonFields.DefaultInts)
				{
					ChooseEffectList_ = CommonFields.TempInts;
					ChooseEffectList_.AddEntriesFrom(_1, _repeated_ChooseEffectList_codec);
					if (ChooseEffectList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ChooseEffectList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ChooseEffectList_.AddEntriesFrom(_1, _repeated_ChooseEffectList_codec);
				}
				break;
			case 34u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 42u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
