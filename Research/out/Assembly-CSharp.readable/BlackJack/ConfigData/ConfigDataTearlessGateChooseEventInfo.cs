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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateChooseEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateChooseEventInfo(ConfigDataTearlessGateChooseEventInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ChooseEffectList_ = p1.ChooseEffectList_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateChooseEventInfo Clone()
	{
		return new ConfigDataTearlessGateChooseEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTearlessGateChooseEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateChooseEventInfo p1)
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
		if (!ChooseEffectList_.Equals(p1.ChooseEffectList_))
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		ChooseEffectList_.WriteTo(p1, _repeated_ChooseEffectList_codec);
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(DescStrKey);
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
	public void MergeFrom(ConfigDataTearlessGateChooseEventInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (ChooseEffectList_ == CommonFields.DefaultInts)
		{
			ChooseEffectList_ = CommonFields.TempInts;
			ChooseEffectList_.Add(p1.ChooseEffectList_);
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
			ChooseEffectList_.Add(p1.ChooseEffectList_);
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
				if (ChooseEffectList_ == CommonFields.DefaultInts)
				{
					ChooseEffectList_ = CommonFields.TempInts;
					ChooseEffectList_.AddEntriesFrom(p1, _repeated_ChooseEffectList_codec);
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
					ChooseEffectList_.AddEntriesFrom(p1, _repeated_ChooseEffectList_codec);
				}
				break;
			case 34u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 42u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
