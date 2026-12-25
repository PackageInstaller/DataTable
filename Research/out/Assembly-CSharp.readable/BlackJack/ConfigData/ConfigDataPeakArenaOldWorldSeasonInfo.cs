using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaOldWorldSeasonInfo : IMessage<ConfigDataPeakArenaOldWorldSeasonInfo>, IMessage, IEquatable<ConfigDataPeakArenaOldWorldSeasonInfo>, IDeepCloneable<ConfigDataPeakArenaOldWorldSeasonInfo>
{
	private static readonly MessageParser<ConfigDataPeakArenaOldWorldSeasonInfo> _parser = new MessageParser<ConfigDataPeakArenaOldWorldSeasonInfo>(() => new ConfigDataPeakArenaOldWorldSeasonInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SupportCharIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_SupportCharIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> SupportCharIds_ = CommonFields.DefaultInts;

	public const int OldWorldTaskIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_OldWorldTaskIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> OldWorldTaskIds_ = CommonFields.DefaultInts;

	public const int OldWorldMailIdFieldNumber = 5;

	private int OldWorldMailId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaOldWorldSeasonInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaOldWorldSeasonInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> SupportCharIds => SupportCharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> OldWorldTaskIds => OldWorldTaskIds_;

	[DebuggerNonUserCode]
	public int OldWorldMailId
	{
		get
		{
			return OldWorldMailId_;
		}
		set
		{
			OldWorldMailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaOldWorldSeasonInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaOldWorldSeasonInfo(ConfigDataPeakArenaOldWorldSeasonInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SupportCharIds_ = p1.SupportCharIds_.Clone();
		OldWorldTaskIds_ = p1.OldWorldTaskIds_.Clone();
		OldWorldMailId_ = p1.OldWorldMailId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaOldWorldSeasonInfo Clone()
	{
		return new ConfigDataPeakArenaOldWorldSeasonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPeakArenaOldWorldSeasonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaOldWorldSeasonInfo p1)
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
		if (!SupportCharIds_.Equals(p1.SupportCharIds_))
		{
			return false;
		}
		if (!OldWorldTaskIds_.Equals(p1.OldWorldTaskIds_))
		{
			return false;
		}
		if (OldWorldMailId != p1.OldWorldMailId)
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
		num ^= SupportCharIds_.GetHashCode();
		num ^= OldWorldTaskIds_.GetHashCode();
		if (OldWorldMailId != 0)
		{
			num ^= OldWorldMailId.GetHashCode();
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
		SupportCharIds_.WriteTo(p1, _repeated_SupportCharIds_codec);
		OldWorldTaskIds_.WriteTo(p1, _repeated_OldWorldTaskIds_codec);
		if (OldWorldMailId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(OldWorldMailId);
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
		num += SupportCharIds_.CalculateSize(_repeated_SupportCharIds_codec);
		num += OldWorldTaskIds_.CalculateSize(_repeated_OldWorldTaskIds_codec);
		if (OldWorldMailId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OldWorldMailId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaOldWorldSeasonInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (SupportCharIds_ == CommonFields.DefaultInts)
		{
			SupportCharIds_ = CommonFields.TempInts;
			SupportCharIds_.Add(p1.SupportCharIds_);
			if (SupportCharIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SupportCharIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SupportCharIds_.Add(p1.SupportCharIds_);
		}
		if (OldWorldTaskIds_ == CommonFields.DefaultInts)
		{
			OldWorldTaskIds_ = CommonFields.TempInts;
			OldWorldTaskIds_.Add(p1.OldWorldTaskIds_);
			if (OldWorldTaskIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				OldWorldTaskIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			OldWorldTaskIds_.Add(p1.OldWorldTaskIds_);
		}
		if (p1.OldWorldMailId != 0)
		{
			OldWorldMailId = p1.OldWorldMailId;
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
				if (SupportCharIds_ == CommonFields.DefaultInts)
				{
					SupportCharIds_ = CommonFields.TempInts;
					SupportCharIds_.AddEntriesFrom(p1, _repeated_SupportCharIds_codec);
					if (SupportCharIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SupportCharIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SupportCharIds_.AddEntriesFrom(p1, _repeated_SupportCharIds_codec);
				}
				break;
			case 32u:
			case 34u:
				if (OldWorldTaskIds_ == CommonFields.DefaultInts)
				{
					OldWorldTaskIds_ = CommonFields.TempInts;
					OldWorldTaskIds_.AddEntriesFrom(p1, _repeated_OldWorldTaskIds_codec);
					if (OldWorldTaskIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						OldWorldTaskIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					OldWorldTaskIds_.AddEntriesFrom(p1, _repeated_OldWorldTaskIds_codec);
				}
				break;
			case 40u:
				OldWorldMailId = p1.ReadInt32();
				break;
			}
		}
	}
}
