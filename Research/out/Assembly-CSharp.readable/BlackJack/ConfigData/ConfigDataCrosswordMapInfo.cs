using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCrosswordMapInfo : IMessage<ConfigDataCrosswordMapInfo>, IMessage, IEquatable<ConfigDataCrosswordMapInfo>, IDeepCloneable<ConfigDataCrosswordMapInfo>
{
	private static readonly MessageParser<ConfigDataCrosswordMapInfo> _parser = new MessageParser<ConfigDataCrosswordMapInfo>(() => new ConfigDataCrosswordMapInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SizeXFieldNumber = 3;

	private int SizeX_;

	public const int SizeYFieldNumber = 4;

	private int SizeY_;

	public const int DefaultUnlockWordListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_DefaultUnlockWordList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> DefaultUnlockWordList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCrosswordMapInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCrosswordMapInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int SizeX
	{
		get
		{
			return SizeX_;
		}
		set
		{
			SizeX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SizeY
	{
		get
		{
			return SizeY_;
		}
		set
		{
			SizeY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DefaultUnlockWordList => DefaultUnlockWordList_;

	[DebuggerNonUserCode]
	public ConfigDataCrosswordMapInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCrosswordMapInfo(ConfigDataCrosswordMapInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SizeX_ = p1.SizeX_;
		SizeY_ = p1.SizeY_;
		DefaultUnlockWordList_ = p1.DefaultUnlockWordList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCrosswordMapInfo Clone()
	{
		return new ConfigDataCrosswordMapInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCrosswordMapInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCrosswordMapInfo p1)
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
		if (SizeX != p1.SizeX)
		{
			return false;
		}
		if (SizeY != p1.SizeY)
		{
			return false;
		}
		if (!DefaultUnlockWordList_.Equals(p1.DefaultUnlockWordList_))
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
		if (SizeX != 0)
		{
			num ^= SizeX.GetHashCode();
		}
		if (SizeY != 0)
		{
			num ^= SizeY.GetHashCode();
		}
		num ^= DefaultUnlockWordList_.GetHashCode();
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
		if (SizeX != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SizeX);
		}
		if (SizeY != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SizeY);
		}
		DefaultUnlockWordList_.WriteTo(p1, _repeated_DefaultUnlockWordList_codec);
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
		if (SizeX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SizeX);
		}
		if (SizeY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SizeY);
		}
		num += DefaultUnlockWordList_.CalculateSize(_repeated_DefaultUnlockWordList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCrosswordMapInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.SizeX != 0)
		{
			SizeX = p1.SizeX;
		}
		if (p1.SizeY != 0)
		{
			SizeY = p1.SizeY;
		}
		if (DefaultUnlockWordList_ == CommonFields.DefaultInts)
		{
			DefaultUnlockWordList_ = CommonFields.TempInts;
			DefaultUnlockWordList_.Add(p1.DefaultUnlockWordList_);
			if (DefaultUnlockWordList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DefaultUnlockWordList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DefaultUnlockWordList_.Add(p1.DefaultUnlockWordList_);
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
				SizeX = p1.ReadInt32();
				break;
			case 32u:
				SizeY = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (DefaultUnlockWordList_ == CommonFields.DefaultInts)
				{
					DefaultUnlockWordList_ = CommonFields.TempInts;
					DefaultUnlockWordList_.AddEntriesFrom(p1, _repeated_DefaultUnlockWordList_codec);
					if (DefaultUnlockWordList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DefaultUnlockWordList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DefaultUnlockWordList_.AddEntriesFrom(p1, _repeated_DefaultUnlockWordList_codec);
				}
				break;
			}
		}
	}
}
