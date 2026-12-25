using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCelebrifyStoryDecorationInfo : IMessage<ConfigDataCelebrifyStoryDecorationInfo>, IMessage, IEquatable<ConfigDataCelebrifyStoryDecorationInfo>, IDeepCloneable<ConfigDataCelebrifyStoryDecorationInfo>
{
	private static readonly MessageParser<ConfigDataCelebrifyStoryDecorationInfo> _parser = new MessageParser<ConfigDataCelebrifyStoryDecorationInfo>(() => new ConfigDataCelebrifyStoryDecorationInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DecorationTypeFieldNumber = 3;

	private CelebrifyStoryOriginPropType DecorationType_;

	public const int RequiredPointsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_RequiredPoints_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> RequiredPoints_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCelebrifyStoryDecorationInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCelebrifyStoryDecorationInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public CelebrifyStoryOriginPropType DecorationType
	{
		get
		{
			return DecorationType_;
		}
		set
		{
			DecorationType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RequiredPoints => RequiredPoints_;

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryDecorationInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryDecorationInfo(ConfigDataCelebrifyStoryDecorationInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		DecorationType_ = p1.DecorationType_;
		RequiredPoints_ = p1.RequiredPoints_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryDecorationInfo Clone()
	{
		return new ConfigDataCelebrifyStoryDecorationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCelebrifyStoryDecorationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCelebrifyStoryDecorationInfo p1)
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
		if (DecorationType != p1.DecorationType)
		{
			return false;
		}
		if (!RequiredPoints_.Equals(p1.RequiredPoints_))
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
		if (DecorationType != CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_Unknow)
		{
			num ^= DecorationType.GetHashCode();
		}
		num ^= RequiredPoints_.GetHashCode();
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
		if (DecorationType != CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)DecorationType);
		}
		RequiredPoints_.WriteTo(p1, _repeated_RequiredPoints_codec);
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
		if (DecorationType != CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DecorationType);
		}
		num += RequiredPoints_.CalculateSize(_repeated_RequiredPoints_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCelebrifyStoryDecorationInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.DecorationType != CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_Unknow)
		{
			DecorationType = p1.DecorationType;
		}
		if (RequiredPoints_ == CommonFields.DefaultInts)
		{
			RequiredPoints_ = CommonFields.TempInts;
			RequiredPoints_.Add(p1.RequiredPoints_);
			if (RequiredPoints_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RequiredPoints_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RequiredPoints_.Add(p1.RequiredPoints_);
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
				DecorationType_ = (CelebrifyStoryOriginPropType)p1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (RequiredPoints_ == CommonFields.DefaultInts)
				{
					RequiredPoints_ = CommonFields.TempInts;
					RequiredPoints_.AddEntriesFrom(p1, _repeated_RequiredPoints_codec);
					if (RequiredPoints_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RequiredPoints_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RequiredPoints_.AddEntriesFrom(p1, _repeated_RequiredPoints_codec);
				}
				break;
			}
		}
	}
}
