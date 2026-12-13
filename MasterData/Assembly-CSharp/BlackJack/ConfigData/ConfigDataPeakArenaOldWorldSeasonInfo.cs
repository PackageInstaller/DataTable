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
	public ConfigDataPeakArenaOldWorldSeasonInfo(ConfigDataPeakArenaOldWorldSeasonInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SupportCharIds_ = _1.SupportCharIds_.Clone();
		OldWorldTaskIds_ = _1.OldWorldTaskIds_.Clone();
		OldWorldMailId_ = _1.OldWorldMailId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaOldWorldSeasonInfo Clone()
	{
		return new ConfigDataPeakArenaOldWorldSeasonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPeakArenaOldWorldSeasonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaOldWorldSeasonInfo _1)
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
		if (!SupportCharIds_.Equals(_1.SupportCharIds_))
		{
			return false;
		}
		if (!OldWorldTaskIds_.Equals(_1.OldWorldTaskIds_))
		{
			return false;
		}
		if (OldWorldMailId != _1.OldWorldMailId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		SupportCharIds_.WriteTo(_1, _repeated_SupportCharIds_codec);
		OldWorldTaskIds_.WriteTo(_1, _repeated_OldWorldTaskIds_codec);
		if (OldWorldMailId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(OldWorldMailId);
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
	public void MergeFrom(ConfigDataPeakArenaOldWorldSeasonInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (SupportCharIds_ == CommonFields.DefaultInts)
		{
			SupportCharIds_ = CommonFields.TempInts;
			SupportCharIds_.Add(_1.SupportCharIds_);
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
			SupportCharIds_.Add(_1.SupportCharIds_);
		}
		if (OldWorldTaskIds_ == CommonFields.DefaultInts)
		{
			OldWorldTaskIds_ = CommonFields.TempInts;
			OldWorldTaskIds_.Add(_1.OldWorldTaskIds_);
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
			OldWorldTaskIds_.Add(_1.OldWorldTaskIds_);
		}
		if (_1.OldWorldMailId != 0)
		{
			OldWorldMailId = _1.OldWorldMailId;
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
				if (SupportCharIds_ == CommonFields.DefaultInts)
				{
					SupportCharIds_ = CommonFields.TempInts;
					SupportCharIds_.AddEntriesFrom(_1, _repeated_SupportCharIds_codec);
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
					SupportCharIds_.AddEntriesFrom(_1, _repeated_SupportCharIds_codec);
				}
				break;
			case 32u:
			case 34u:
				if (OldWorldTaskIds_ == CommonFields.DefaultInts)
				{
					OldWorldTaskIds_ = CommonFields.TempInts;
					OldWorldTaskIds_.AddEntriesFrom(_1, _repeated_OldWorldTaskIds_codec);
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
					OldWorldTaskIds_.AddEntriesFrom(_1, _repeated_OldWorldTaskIds_codec);
				}
				break;
			case 40u:
				OldWorldMailId = _1.ReadInt32();
				break;
			}
		}
	}
}
