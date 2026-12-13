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
	public ConfigDataCelebrifyStoryDecorationInfo(ConfigDataCelebrifyStoryDecorationInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		DecorationType_ = _1.DecorationType_;
		RequiredPoints_ = _1.RequiredPoints_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCelebrifyStoryDecorationInfo Clone()
	{
		return new ConfigDataCelebrifyStoryDecorationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCelebrifyStoryDecorationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCelebrifyStoryDecorationInfo _1)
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
		if (DecorationType != _1.DecorationType)
		{
			return false;
		}
		if (!RequiredPoints_.Equals(_1.RequiredPoints_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (DecorationType != CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)DecorationType);
		}
		RequiredPoints_.WriteTo(_1, _repeated_RequiredPoints_codec);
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
	public void MergeFrom(ConfigDataCelebrifyStoryDecorationInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.DecorationType != CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_Unknow)
		{
			DecorationType = _1.DecorationType;
		}
		if (RequiredPoints_ == CommonFields.DefaultInts)
		{
			RequiredPoints_ = CommonFields.TempInts;
			RequiredPoints_.Add(_1.RequiredPoints_);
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
			RequiredPoints_.Add(_1.RequiredPoints_);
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
				DecorationType_ = (CelebrifyStoryOriginPropType)_1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (RequiredPoints_ == CommonFields.DefaultInts)
				{
					RequiredPoints_ = CommonFields.TempInts;
					RequiredPoints_.AddEntriesFrom(_1, _repeated_RequiredPoints_codec);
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
					RequiredPoints_.AddEntriesFrom(_1, _repeated_RequiredPoints_codec);
				}
				break;
			}
		}
	}
}
