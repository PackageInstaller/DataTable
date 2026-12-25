using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBuddhaAffixUnlockDependGroupInfo : IMessage<ConfigDataBuddhaAffixUnlockDependGroupInfo>, IMessage, IEquatable<ConfigDataBuddhaAffixUnlockDependGroupInfo>, IDeepCloneable<ConfigDataBuddhaAffixUnlockDependGroupInfo>
{
	private static readonly MessageParser<ConfigDataBuddhaAffixUnlockDependGroupInfo> _parser = new MessageParser<ConfigDataBuddhaAffixUnlockDependGroupInfo>(() => new ConfigDataBuddhaAffixUnlockDependGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockAffixIdFieldNumber = 3;

	private int UnlockAffixId_;

	public const int OwnedAffixIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_OwnedAffixIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> OwnedAffixIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBuddhaAffixUnlockDependGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBuddhaAffixUnlockDependGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int UnlockAffixId
	{
		get
		{
			return UnlockAffixId_;
		}
		set
		{
			UnlockAffixId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> OwnedAffixIds => OwnedAffixIds_;

	[DebuggerNonUserCode]
	public ConfigDataBuddhaAffixUnlockDependGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaAffixUnlockDependGroupInfo(ConfigDataBuddhaAffixUnlockDependGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockAffixId_ = p1.UnlockAffixId_;
		OwnedAffixIds_ = p1.OwnedAffixIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaAffixUnlockDependGroupInfo Clone()
	{
		return new ConfigDataBuddhaAffixUnlockDependGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBuddhaAffixUnlockDependGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBuddhaAffixUnlockDependGroupInfo p1)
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
		if (UnlockAffixId != p1.UnlockAffixId)
		{
			return false;
		}
		if (!OwnedAffixIds_.Equals(p1.OwnedAffixIds_))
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
		if (UnlockAffixId != 0)
		{
			num ^= UnlockAffixId.GetHashCode();
		}
		num ^= OwnedAffixIds_.GetHashCode();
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
		if (UnlockAffixId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(UnlockAffixId);
		}
		OwnedAffixIds_.WriteTo(p1, _repeated_OwnedAffixIds_codec);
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
		if (UnlockAffixId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockAffixId);
		}
		num += OwnedAffixIds_.CalculateSize(_repeated_OwnedAffixIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBuddhaAffixUnlockDependGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.UnlockAffixId != 0)
		{
			UnlockAffixId = p1.UnlockAffixId;
		}
		if (OwnedAffixIds_ == CommonFields.DefaultInts)
		{
			OwnedAffixIds_ = CommonFields.TempInts;
			OwnedAffixIds_.Add(p1.OwnedAffixIds_);
			if (OwnedAffixIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				OwnedAffixIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			OwnedAffixIds_.Add(p1.OwnedAffixIds_);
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
				UnlockAffixId = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (OwnedAffixIds_ == CommonFields.DefaultInts)
				{
					OwnedAffixIds_ = CommonFields.TempInts;
					OwnedAffixIds_.AddEntriesFrom(p1, _repeated_OwnedAffixIds_codec);
					if (OwnedAffixIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						OwnedAffixIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					OwnedAffixIds_.AddEntriesFrom(p1, _repeated_OwnedAffixIds_codec);
				}
				break;
			}
		}
	}
}
