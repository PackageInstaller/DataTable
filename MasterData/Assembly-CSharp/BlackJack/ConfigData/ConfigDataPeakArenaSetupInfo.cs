using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaSetupInfo : IMessage<ConfigDataPeakArenaSetupInfo>, IMessage, IEquatable<ConfigDataPeakArenaSetupInfo>, IDeepCloneable<ConfigDataPeakArenaSetupInfo>
{
	private static readonly MessageParser<ConfigDataPeakArenaSetupInfo> _parser = new MessageParser<ConfigDataPeakArenaSetupInfo>(() => new ConfigDataPeakArenaSetupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BoxExclusiveCharIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_BoxExclusiveCharIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> BoxExclusiveCharIds_ = CommonFields.DefaultInts;

	public const int BoxExclusiveReinforceIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_BoxExclusiveReinforceIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> BoxExclusiveReinforceIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaSetupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaSetupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> BoxExclusiveCharIds => BoxExclusiveCharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BoxExclusiveReinforceIds => BoxExclusiveReinforceIds_;

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaSetupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaSetupInfo(ConfigDataPeakArenaSetupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BoxExclusiveCharIds_ = p1.BoxExclusiveCharIds_.Clone();
		BoxExclusiveReinforceIds_ = p1.BoxExclusiveReinforceIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaSetupInfo Clone()
	{
		return new ConfigDataPeakArenaSetupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPeakArenaSetupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaSetupInfo p1)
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
		if (!BoxExclusiveCharIds_.Equals(p1.BoxExclusiveCharIds_))
		{
			return false;
		}
		if (!BoxExclusiveReinforceIds_.Equals(p1.BoxExclusiveReinforceIds_))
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
		num ^= BoxExclusiveCharIds_.GetHashCode();
		num ^= BoxExclusiveReinforceIds_.GetHashCode();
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
		BoxExclusiveCharIds_.WriteTo(p1, _repeated_BoxExclusiveCharIds_codec);
		BoxExclusiveReinforceIds_.WriteTo(p1, _repeated_BoxExclusiveReinforceIds_codec);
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
		num += BoxExclusiveCharIds_.CalculateSize(_repeated_BoxExclusiveCharIds_codec);
		num += BoxExclusiveReinforceIds_.CalculateSize(_repeated_BoxExclusiveReinforceIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaSetupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (BoxExclusiveCharIds_ == CommonFields.DefaultInts)
		{
			BoxExclusiveCharIds_ = CommonFields.TempInts;
			BoxExclusiveCharIds_.Add(p1.BoxExclusiveCharIds_);
			if (BoxExclusiveCharIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BoxExclusiveCharIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BoxExclusiveCharIds_.Add(p1.BoxExclusiveCharIds_);
		}
		if (BoxExclusiveReinforceIds_ == CommonFields.DefaultInts)
		{
			BoxExclusiveReinforceIds_ = CommonFields.TempInts;
			BoxExclusiveReinforceIds_.Add(p1.BoxExclusiveReinforceIds_);
			if (BoxExclusiveReinforceIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BoxExclusiveReinforceIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BoxExclusiveReinforceIds_.Add(p1.BoxExclusiveReinforceIds_);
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
				if (BoxExclusiveCharIds_ == CommonFields.DefaultInts)
				{
					BoxExclusiveCharIds_ = CommonFields.TempInts;
					BoxExclusiveCharIds_.AddEntriesFrom(p1, _repeated_BoxExclusiveCharIds_codec);
					if (BoxExclusiveCharIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BoxExclusiveCharIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BoxExclusiveCharIds_.AddEntriesFrom(p1, _repeated_BoxExclusiveCharIds_codec);
				}
				break;
			case 32u:
			case 34u:
				if (BoxExclusiveReinforceIds_ == CommonFields.DefaultInts)
				{
					BoxExclusiveReinforceIds_ = CommonFields.TempInts;
					BoxExclusiveReinforceIds_.AddEntriesFrom(p1, _repeated_BoxExclusiveReinforceIds_codec);
					if (BoxExclusiveReinforceIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BoxExclusiveReinforceIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BoxExclusiveReinforceIds_.AddEntriesFrom(p1, _repeated_BoxExclusiveReinforceIds_codec);
				}
				break;
			}
		}
	}
}
