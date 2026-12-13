using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaPublicHeroPoolGodDemonInfo : IMessage<ConfigDataPeakArenaPublicHeroPoolGodDemonInfo>, IMessage, IEquatable<ConfigDataPeakArenaPublicHeroPoolGodDemonInfo>, IDeepCloneable<ConfigDataPeakArenaPublicHeroPoolGodDemonInfo>
{
	private static readonly MessageParser<ConfigDataPeakArenaPublicHeroPoolGodDemonInfo> _parser = new MessageParser<ConfigDataPeakArenaPublicHeroPoolGodDemonInfo>(() => new ConfigDataPeakArenaPublicHeroPoolGodDemonInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AttackLinkSlotListFieldNumber = 3;

	private static readonly FieldCodec<LinkSlotCharInfo> _repeated_AttackLinkSlotList_codec = FieldCodec.ForMessage(26u, LinkSlotCharInfo.Parser);

	private RepeatedField<LinkSlotCharInfo> AttackLinkSlotList_ = CommonFields.DefaultLinkSlotCharInfos;

	public const int DefendLinkSlotListFieldNumber = 4;

	private static readonly FieldCodec<LinkSlotCharInfo> _repeated_DefendLinkSlotList_codec = FieldCodec.ForMessage(34u, LinkSlotCharInfo.Parser);

	private RepeatedField<LinkSlotCharInfo> DefendLinkSlotList_ = CommonFields.DefaultLinkSlotCharInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaPublicHeroPoolGodDemonInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaPublicHeroPoolGodDemonInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<LinkSlotCharInfo> AttackLinkSlotList => AttackLinkSlotList_;

	[DebuggerNonUserCode]
	public RepeatedField<LinkSlotCharInfo> DefendLinkSlotList => DefendLinkSlotList_;

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaPublicHeroPoolGodDemonInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaPublicHeroPoolGodDemonInfo(ConfigDataPeakArenaPublicHeroPoolGodDemonInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		AttackLinkSlotList_ = _1.AttackLinkSlotList_.Clone();
		DefendLinkSlotList_ = _1.DefendLinkSlotList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaPublicHeroPoolGodDemonInfo Clone()
	{
		return new ConfigDataPeakArenaPublicHeroPoolGodDemonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPeakArenaPublicHeroPoolGodDemonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaPublicHeroPoolGodDemonInfo _1)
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
		if (!AttackLinkSlotList_.Equals(_1.AttackLinkSlotList_))
		{
			return false;
		}
		if (!DefendLinkSlotList_.Equals(_1.DefendLinkSlotList_))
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
		num ^= AttackLinkSlotList_.GetHashCode();
		num ^= DefendLinkSlotList_.GetHashCode();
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
		AttackLinkSlotList_.WriteTo(_1, _repeated_AttackLinkSlotList_codec);
		DefendLinkSlotList_.WriteTo(_1, _repeated_DefendLinkSlotList_codec);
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
		num += AttackLinkSlotList_.CalculateSize(_repeated_AttackLinkSlotList_codec);
		num += DefendLinkSlotList_.CalculateSize(_repeated_DefendLinkSlotList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaPublicHeroPoolGodDemonInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (AttackLinkSlotList_ == CommonFields.DefaultLinkSlotCharInfos)
		{
			AttackLinkSlotList_ = CommonFields.TempLinkSlotCharInfos;
			AttackLinkSlotList_.Add(_1.AttackLinkSlotList_);
			if (AttackLinkSlotList_.Count != 0)
			{
				CommonFields.TempLinkSlotCharInfos = new RepeatedField<LinkSlotCharInfo>();
			}
			else
			{
				AttackLinkSlotList_ = CommonFields.DefaultLinkSlotCharInfos;
			}
		}
		else
		{
			AttackLinkSlotList_.Add(_1.AttackLinkSlotList_);
		}
		if (DefendLinkSlotList_ == CommonFields.DefaultLinkSlotCharInfos)
		{
			DefendLinkSlotList_ = CommonFields.TempLinkSlotCharInfos;
			DefendLinkSlotList_.Add(_1.DefendLinkSlotList_);
			if (DefendLinkSlotList_.Count != 0)
			{
				CommonFields.TempLinkSlotCharInfos = new RepeatedField<LinkSlotCharInfo>();
			}
			else
			{
				DefendLinkSlotList_ = CommonFields.DefaultLinkSlotCharInfos;
			}
		}
		else
		{
			DefendLinkSlotList_.Add(_1.DefendLinkSlotList_);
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
			case 26u:
				if (AttackLinkSlotList_ == CommonFields.DefaultLinkSlotCharInfos)
				{
					AttackLinkSlotList_ = CommonFields.TempLinkSlotCharInfos;
					AttackLinkSlotList_.AddEntriesFrom(_1, _repeated_AttackLinkSlotList_codec);
					if (AttackLinkSlotList_.Count != 0)
					{
						CommonFields.TempLinkSlotCharInfos = new RepeatedField<LinkSlotCharInfo>();
					}
					else
					{
						AttackLinkSlotList_ = CommonFields.DefaultLinkSlotCharInfos;
					}
				}
				else
				{
					AttackLinkSlotList_.AddEntriesFrom(_1, _repeated_AttackLinkSlotList_codec);
				}
				break;
			case 34u:
				if (DefendLinkSlotList_ == CommonFields.DefaultLinkSlotCharInfos)
				{
					DefendLinkSlotList_ = CommonFields.TempLinkSlotCharInfos;
					DefendLinkSlotList_.AddEntriesFrom(_1, _repeated_DefendLinkSlotList_codec);
					if (DefendLinkSlotList_.Count != 0)
					{
						CommonFields.TempLinkSlotCharInfos = new RepeatedField<LinkSlotCharInfo>();
					}
					else
					{
						DefendLinkSlotList_ = CommonFields.DefaultLinkSlotCharInfos;
					}
				}
				else
				{
					DefendLinkSlotList_.AddEntriesFrom(_1, _repeated_DefendLinkSlotList_codec);
				}
				break;
			}
		}
	}
}
