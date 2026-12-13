using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaPlusSeasonInfo : IMessage<ConfigDataPeakArenaPlusSeasonInfo>, IMessage, IEquatable<ConfigDataPeakArenaPlusSeasonInfo>, IDeepCloneable<ConfigDataPeakArenaPlusSeasonInfo>
{
	private static readonly MessageParser<ConfigDataPeakArenaPlusSeasonInfo> _parser = new MessageParser<ConfigDataPeakArenaPlusSeasonInfo>(() => new ConfigDataPeakArenaPlusSeasonInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PlusTaskIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_PlusTaskIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> PlusTaskIds_ = CommonFields.DefaultInts;

	public const int PlusMailIdFieldNumber = 4;

	private int PlusMailId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaPlusSeasonInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaPlusSeasonInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> PlusTaskIds => PlusTaskIds_;

	[DebuggerNonUserCode]
	public int PlusMailId
	{
		get
		{
			return PlusMailId_;
		}
		set
		{
			PlusMailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaPlusSeasonInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaPlusSeasonInfo(ConfigDataPeakArenaPlusSeasonInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PlusTaskIds_ = _1.PlusTaskIds_.Clone();
		PlusMailId_ = _1.PlusMailId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaPlusSeasonInfo Clone()
	{
		return new ConfigDataPeakArenaPlusSeasonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPeakArenaPlusSeasonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaPlusSeasonInfo _1)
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
		if (!PlusTaskIds_.Equals(_1.PlusTaskIds_))
		{
			return false;
		}
		if (PlusMailId != _1.PlusMailId)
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
		num ^= PlusTaskIds_.GetHashCode();
		if (PlusMailId != 0)
		{
			num ^= PlusMailId.GetHashCode();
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
		PlusTaskIds_.WriteTo(_1, _repeated_PlusTaskIds_codec);
		if (PlusMailId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(PlusMailId);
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
		num += PlusTaskIds_.CalculateSize(_repeated_PlusTaskIds_codec);
		if (PlusMailId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlusMailId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaPlusSeasonInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (PlusTaskIds_ == CommonFields.DefaultInts)
		{
			PlusTaskIds_ = CommonFields.TempInts;
			PlusTaskIds_.Add(_1.PlusTaskIds_);
			if (PlusTaskIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PlusTaskIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PlusTaskIds_.Add(_1.PlusTaskIds_);
		}
		if (_1.PlusMailId != 0)
		{
			PlusMailId = _1.PlusMailId;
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
				if (PlusTaskIds_ == CommonFields.DefaultInts)
				{
					PlusTaskIds_ = CommonFields.TempInts;
					PlusTaskIds_.AddEntriesFrom(_1, _repeated_PlusTaskIds_codec);
					if (PlusTaskIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PlusTaskIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PlusTaskIds_.AddEntriesFrom(_1, _repeated_PlusTaskIds_codec);
				}
				break;
			case 32u:
				PlusMailId = _1.ReadInt32();
				break;
			}
		}
	}
}
