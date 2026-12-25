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
	public ConfigDataPeakArenaPublicHeroPoolGodDemonInfo(ConfigDataPeakArenaPublicHeroPoolGodDemonInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		AttackLinkSlotList_ = p1.AttackLinkSlotList_.Clone();
		DefendLinkSlotList_ = p1.DefendLinkSlotList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaPublicHeroPoolGodDemonInfo Clone()
	{
		return new ConfigDataPeakArenaPublicHeroPoolGodDemonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPeakArenaPublicHeroPoolGodDemonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaPublicHeroPoolGodDemonInfo p1)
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
		if (!AttackLinkSlotList_.Equals(p1.AttackLinkSlotList_))
		{
			return false;
		}
		if (!DefendLinkSlotList_.Equals(p1.DefendLinkSlotList_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		AttackLinkSlotList_.WriteTo(p1, _repeated_AttackLinkSlotList_codec);
		DefendLinkSlotList_.WriteTo(p1, _repeated_DefendLinkSlotList_codec);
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
		num += AttackLinkSlotList_.CalculateSize(_repeated_AttackLinkSlotList_codec);
		num += DefendLinkSlotList_.CalculateSize(_repeated_DefendLinkSlotList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaPublicHeroPoolGodDemonInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (AttackLinkSlotList_ == CommonFields.DefaultLinkSlotCharInfos)
		{
			AttackLinkSlotList_ = CommonFields.TempLinkSlotCharInfos;
			AttackLinkSlotList_.Add(p1.AttackLinkSlotList_);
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
			AttackLinkSlotList_.Add(p1.AttackLinkSlotList_);
		}
		if (DefendLinkSlotList_ == CommonFields.DefaultLinkSlotCharInfos)
		{
			DefendLinkSlotList_ = CommonFields.TempLinkSlotCharInfos;
			DefendLinkSlotList_.Add(p1.DefendLinkSlotList_);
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
			DefendLinkSlotList_.Add(p1.DefendLinkSlotList_);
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
			case 26u:
				if (AttackLinkSlotList_ == CommonFields.DefaultLinkSlotCharInfos)
				{
					AttackLinkSlotList_ = CommonFields.TempLinkSlotCharInfos;
					AttackLinkSlotList_.AddEntriesFrom(p1, _repeated_AttackLinkSlotList_codec);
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
					AttackLinkSlotList_.AddEntriesFrom(p1, _repeated_AttackLinkSlotList_codec);
				}
				break;
			case 34u:
				if (DefendLinkSlotList_ == CommonFields.DefaultLinkSlotCharInfos)
				{
					DefendLinkSlotList_ = CommonFields.TempLinkSlotCharInfos;
					DefendLinkSlotList_.AddEntriesFrom(p1, _repeated_DefendLinkSlotList_codec);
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
					DefendLinkSlotList_.AddEntriesFrom(p1, _repeated_DefendLinkSlotList_codec);
				}
				break;
			}
		}
	}
}
