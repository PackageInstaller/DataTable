using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBuddhaAffixMutexGroupInfo : IMessage<ConfigDataBuddhaAffixMutexGroupInfo>, IMessage, IEquatable<ConfigDataBuddhaAffixMutexGroupInfo>, IDeepCloneable<ConfigDataBuddhaAffixMutexGroupInfo>
{
	private static readonly MessageParser<ConfigDataBuddhaAffixMutexGroupInfo> _parser = new MessageParser<ConfigDataBuddhaAffixMutexGroupInfo>(() => new ConfigDataBuddhaAffixMutexGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MutexAffixIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_MutexAffixIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> MutexAffixIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBuddhaAffixMutexGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBuddhaAffixMutexGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> MutexAffixIds => MutexAffixIds_;

	[DebuggerNonUserCode]
	public ConfigDataBuddhaAffixMutexGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaAffixMutexGroupInfo(ConfigDataBuddhaAffixMutexGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MutexAffixIds_ = _1.MutexAffixIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaAffixMutexGroupInfo Clone()
	{
		return new ConfigDataBuddhaAffixMutexGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBuddhaAffixMutexGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBuddhaAffixMutexGroupInfo _1)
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
		if (!MutexAffixIds_.Equals(_1.MutexAffixIds_))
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
		num ^= MutexAffixIds_.GetHashCode();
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
		MutexAffixIds_.WriteTo(_1, _repeated_MutexAffixIds_codec);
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
		num += MutexAffixIds_.CalculateSize(_repeated_MutexAffixIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBuddhaAffixMutexGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (MutexAffixIds_ == CommonFields.DefaultInts)
		{
			MutexAffixIds_ = CommonFields.TempInts;
			MutexAffixIds_.Add(_1.MutexAffixIds_);
			if (MutexAffixIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MutexAffixIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MutexAffixIds_.Add(_1.MutexAffixIds_);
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
				if (MutexAffixIds_ == CommonFields.DefaultInts)
				{
					MutexAffixIds_ = CommonFields.TempInts;
					MutexAffixIds_.AddEntriesFrom(_1, _repeated_MutexAffixIds_codec);
					if (MutexAffixIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MutexAffixIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MutexAffixIds_.AddEntriesFrom(_1, _repeated_MutexAffixIds_codec);
				}
				break;
			}
		}
	}
}
