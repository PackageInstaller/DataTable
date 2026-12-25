using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWeaponGradeInfo : IMessage<ConfigDataWeaponGradeInfo>, IMessage, IEquatable<ConfigDataWeaponGradeInfo>, IDeepCloneable<ConfigDataWeaponGradeInfo>
{
	public static bool AllHasInit = false;

	public bool HasInit;

	public int CharId;

	public int Grade;

	private static readonly MessageParser<ConfigDataWeaponGradeInfo> _parser = new MessageParser<ConfigDataWeaponGradeInfo>(() => new ConfigDataWeaponGradeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int RarityFieldNumber = 4;

	private Rarity Rarity_;

	public const int NextFieldNumber = 5;

	private int Next_;

	public const int NeedRecipeIdFieldNumber = 6;

	private int NeedRecipeId_;

	public const int NeedItemsFieldNumber = 7;

	private static readonly FieldCodec<ItemInfo> _repeated_NeedItems_codec = FieldCodec.ForMessage(58u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> NeedItems_ = CommonFields.DefaultItemInfos;

	public const int NeedCharLevelFieldNumber = 8;

	private int NeedCharLevel_;

	public const int PorpertiesFieldNumber = 9;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_Porperties_codec = FieldCodec.ForMessage(74u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> Porperties_ = CommonFields.DefaultCommonPropertyInfos;

	public const int ActorBuffIdFieldNumber = 10;

	private int ActorBuffId_;

	public const int ActorBuffId1FieldNumber = 11;

	private int ActorBuffId1_;

	public const int ActorBuffId2FieldNumber = 12;

	private int ActorBuffId2_;

	public const int ActorBuffId3FieldNumber = 13;

	private int ActorBuffId3_;

	public const int ReplaceSkillIdFieldNumber = 14;

	private int ReplaceSkillId_;

	public const int ReplaceIsActiveFieldNumber = 15;

	private bool ReplaceIsActive_;

	public const int BeReplaceSkillIdFieldNumber = 16;

	private int BeReplaceSkillId_;

	public const int BeReplaceIsActiveFieldNumber = 17;

	private bool BeReplaceIsActive_;

	public const int BattlePowerFieldNumber = 18;

	private int BattlePower_;

	public const int WeaponResIndexFieldNumber = 19;

	private int WeaponResIndex_;

	public const int EffectFieldNumber = 20;

	private string Effect_ = "";

	public const int IconFieldNumber = 21;

	private string Icon_ = "";

	public const int ImageFieldNumber = 22;

	private string Image_ = "";

	public const int NameStrKeyFieldNumber = 23;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 24;

	private string DescStrKey_ = "";

	public const int BuffId1DesStrKeyFieldNumber = 25;

	private string BuffId1DesStrKey_ = "";

	public const int BuffId2DesStrKeyFieldNumber = 26;

	private string BuffId2DesStrKey_ = "";

	public const int BuffId3DesStrKeyFieldNumber = 27;

	private string BuffId3DesStrKey_ = "";

	public const int StoryStrKeyFieldNumber = 28;

	private string StoryStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWeaponGradeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWeaponGradeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int VersionTag
	{
		get
		{
			return VersionTag_;
		}
		set
		{
			VersionTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public Rarity Rarity
	{
		get
		{
			return Rarity_;
		}
		set
		{
			Rarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Next
	{
		get
		{
			return Next_;
		}
		set
		{
			Next_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NeedRecipeId
	{
		get
		{
			return NeedRecipeId_;
		}
		set
		{
			NeedRecipeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> NeedItems => NeedItems_;

	[DebuggerNonUserCode]
	public int NeedCharLevel
	{
		get
		{
			return NeedCharLevel_;
		}
		set
		{
			NeedCharLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> Porperties => Porperties_;

	[DebuggerNonUserCode]
	public int ActorBuffId
	{
		get
		{
			return ActorBuffId_;
		}
		set
		{
			ActorBuffId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActorBuffId1
	{
		get
		{
			return ActorBuffId1_;
		}
		set
		{
			ActorBuffId1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActorBuffId2
	{
		get
		{
			return ActorBuffId2_;
		}
		set
		{
			ActorBuffId2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActorBuffId3
	{
		get
		{
			return ActorBuffId3_;
		}
		set
		{
			ActorBuffId3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ReplaceSkillId
	{
		get
		{
			return ReplaceSkillId_;
		}
		set
		{
			ReplaceSkillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ReplaceIsActive
	{
		get
		{
			return ReplaceIsActive_;
		}
		set
		{
			ReplaceIsActive_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BeReplaceSkillId
	{
		get
		{
			return BeReplaceSkillId_;
		}
		set
		{
			BeReplaceSkillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool BeReplaceIsActive
	{
		get
		{
			return BeReplaceIsActive_;
		}
		set
		{
			BeReplaceIsActive_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattlePower
	{
		get
		{
			return BattlePower_;
		}
		set
		{
			BattlePower_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeaponResIndex
	{
		get
		{
			return WeaponResIndex_;
		}
		set
		{
			WeaponResIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Effect
	{
		get
		{
			return Effect_;
		}
		set
		{
			Effect_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Image
	{
		get
		{
			return Image_;
		}
		set
		{
			Image_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public string BuffId1DesStrKey
	{
		get
		{
			return BuffId1DesStrKey_;
		}
		set
		{
			BuffId1DesStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BuffId1Des => ConfigDataUtils._0024Shb(BuffId1DesStrKey);

	[DebuggerNonUserCode]
	public string BuffId2DesStrKey
	{
		get
		{
			return BuffId2DesStrKey_;
		}
		set
		{
			BuffId2DesStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BuffId2Des => ConfigDataUtils._0024Shb(BuffId2DesStrKey);

	[DebuggerNonUserCode]
	public string BuffId3DesStrKey
	{
		get
		{
			return BuffId3DesStrKey_;
		}
		set
		{
			BuffId3DesStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BuffId3Des => ConfigDataUtils._0024Shb(BuffId3DesStrKey);

	[DebuggerNonUserCode]
	public string StoryStrKey
	{
		get
		{
			return StoryStrKey_;
		}
		set
		{
			StoryStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Story => ConfigDataUtils._0024Shb(StoryStrKey);

	[DebuggerNonUserCode]
	public ConfigDataWeaponGradeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWeaponGradeInfo(ConfigDataWeaponGradeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		VersionTag_ = p1.VersionTag_;
		Rarity_ = p1.Rarity_;
		Next_ = p1.Next_;
		NeedRecipeId_ = p1.NeedRecipeId_;
		NeedItems_ = p1.NeedItems_.Clone();
		NeedCharLevel_ = p1.NeedCharLevel_;
		Porperties_ = p1.Porperties_.Clone();
		ActorBuffId_ = p1.ActorBuffId_;
		ActorBuffId1_ = p1.ActorBuffId1_;
		ActorBuffId2_ = p1.ActorBuffId2_;
		ActorBuffId3_ = p1.ActorBuffId3_;
		ReplaceSkillId_ = p1.ReplaceSkillId_;
		ReplaceIsActive_ = p1.ReplaceIsActive_;
		BeReplaceSkillId_ = p1.BeReplaceSkillId_;
		BeReplaceIsActive_ = p1.BeReplaceIsActive_;
		BattlePower_ = p1.BattlePower_;
		WeaponResIndex_ = p1.WeaponResIndex_;
		Effect_ = p1.Effect_;
		Icon_ = p1.Icon_;
		Image_ = p1.Image_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		BuffId1DesStrKey_ = p1.BuffId1DesStrKey_;
		BuffId2DesStrKey_ = p1.BuffId2DesStrKey_;
		BuffId3DesStrKey_ = p1.BuffId3DesStrKey_;
		StoryStrKey_ = p1.StoryStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWeaponGradeInfo Clone()
	{
		return new ConfigDataWeaponGradeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataWeaponGradeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWeaponGradeInfo p1)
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
		if (VersionTag != p1.VersionTag)
		{
			return false;
		}
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		if (Next != p1.Next)
		{
			return false;
		}
		if (NeedRecipeId != p1.NeedRecipeId)
		{
			return false;
		}
		if (!NeedItems_.Equals(p1.NeedItems_))
		{
			return false;
		}
		if (NeedCharLevel != p1.NeedCharLevel)
		{
			return false;
		}
		if (!Porperties_.Equals(p1.Porperties_))
		{
			return false;
		}
		if (ActorBuffId != p1.ActorBuffId)
		{
			return false;
		}
		if (ActorBuffId1 != p1.ActorBuffId1)
		{
			return false;
		}
		if (ActorBuffId2 != p1.ActorBuffId2)
		{
			return false;
		}
		if (ActorBuffId3 != p1.ActorBuffId3)
		{
			return false;
		}
		if (ReplaceSkillId != p1.ReplaceSkillId)
		{
			return false;
		}
		if (ReplaceIsActive != p1.ReplaceIsActive)
		{
			return false;
		}
		if (BeReplaceSkillId != p1.BeReplaceSkillId)
		{
			return false;
		}
		if (BeReplaceIsActive != p1.BeReplaceIsActive)
		{
			return false;
		}
		if (BattlePower != p1.BattlePower)
		{
			return false;
		}
		if (WeaponResIndex != p1.WeaponResIndex)
		{
			return false;
		}
		if (Effect != p1.Effect)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (Image != p1.Image)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
		{
			return false;
		}
		if (BuffId1DesStrKey != p1.BuffId1DesStrKey)
		{
			return false;
		}
		if (BuffId2DesStrKey != p1.BuffId2DesStrKey)
		{
			return false;
		}
		if (BuffId3DesStrKey != p1.BuffId3DesStrKey)
		{
			return false;
		}
		if (StoryStrKey != p1.StoryStrKey)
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
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num ^= Rarity.GetHashCode();
		}
		if (Next != 0)
		{
			num ^= Next.GetHashCode();
		}
		if (NeedRecipeId != 0)
		{
			num ^= NeedRecipeId.GetHashCode();
		}
		num ^= NeedItems_.GetHashCode();
		if (NeedCharLevel != 0)
		{
			num ^= NeedCharLevel.GetHashCode();
		}
		num ^= Porperties_.GetHashCode();
		if (ActorBuffId != 0)
		{
			num ^= ActorBuffId.GetHashCode();
		}
		if (ActorBuffId1 != 0)
		{
			num ^= ActorBuffId1.GetHashCode();
		}
		if (ActorBuffId2 != 0)
		{
			num ^= ActorBuffId2.GetHashCode();
		}
		if (ActorBuffId3 != 0)
		{
			num ^= ActorBuffId3.GetHashCode();
		}
		if (ReplaceSkillId != 0)
		{
			num ^= ReplaceSkillId.GetHashCode();
		}
		if (ReplaceIsActive)
		{
			num ^= ReplaceIsActive.GetHashCode();
		}
		if (BeReplaceSkillId != 0)
		{
			num ^= BeReplaceSkillId.GetHashCode();
		}
		if (BeReplaceIsActive)
		{
			num ^= BeReplaceIsActive.GetHashCode();
		}
		if (BattlePower != 0)
		{
			num ^= BattlePower.GetHashCode();
		}
		if (WeaponResIndex != 0)
		{
			num ^= WeaponResIndex.GetHashCode();
		}
		if (Effect.Length != 0)
		{
			num ^= Effect.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (Image.Length != 0)
		{
			num ^= Image.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (BuffId1DesStrKey.Length != 0)
		{
			num ^= BuffId1DesStrKey.GetHashCode();
		}
		if (BuffId2DesStrKey.Length != 0)
		{
			num ^= BuffId2DesStrKey.GetHashCode();
		}
		if (BuffId3DesStrKey.Length != 0)
		{
			num ^= BuffId3DesStrKey.GetHashCode();
		}
		if (StoryStrKey.Length != 0)
		{
			num ^= StoryStrKey.GetHashCode();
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
		if (VersionTag != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(VersionTag);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)Rarity);
		}
		if (Next != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Next);
		}
		if (NeedRecipeId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(NeedRecipeId);
		}
		NeedItems_.WriteTo(p1, _repeated_NeedItems_codec);
		if (NeedCharLevel != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(NeedCharLevel);
		}
		Porperties_.WriteTo(p1, _repeated_Porperties_codec);
		if (ActorBuffId != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(ActorBuffId);
		}
		if (ActorBuffId1 != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(ActorBuffId1);
		}
		if (ActorBuffId2 != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(ActorBuffId2);
		}
		if (ActorBuffId3 != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(ActorBuffId3);
		}
		if (ReplaceSkillId != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(ReplaceSkillId);
		}
		if (ReplaceIsActive)
		{
			p1.WriteRawTag(120);
			p1.WriteBool(ReplaceIsActive);
		}
		if (BeReplaceSkillId != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(BeReplaceSkillId);
		}
		if (BeReplaceIsActive)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteBool(BeReplaceIsActive);
		}
		if (BattlePower != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(BattlePower);
		}
		if (WeaponResIndex != 0)
		{
			p1.WriteRawTag(152, 1);
			p1.WriteInt32(WeaponResIndex);
		}
		if (Effect.Length != 0)
		{
			p1.WriteRawTag(162, 1);
			p1.WriteString(Effect);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(170, 1);
			p1.WriteString(Icon);
		}
		if (Image.Length != 0)
		{
			p1.WriteRawTag(178, 1);
			p1.WriteString(Image);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(186, 1);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(194, 1);
			p1.WriteString(DescStrKey);
		}
		if (BuffId1DesStrKey.Length != 0)
		{
			p1.WriteRawTag(202, 1);
			p1.WriteString(BuffId1DesStrKey);
		}
		if (BuffId2DesStrKey.Length != 0)
		{
			p1.WriteRawTag(210, 1);
			p1.WriteString(BuffId2DesStrKey);
		}
		if (BuffId3DesStrKey.Length != 0)
		{
			p1.WriteRawTag(218, 1);
			p1.WriteString(BuffId3DesStrKey);
		}
		if (StoryStrKey.Length != 0)
		{
			p1.WriteRawTag(226, 1);
			p1.WriteString(StoryStrKey);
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
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rarity);
		}
		if (Next != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Next);
		}
		if (NeedRecipeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedRecipeId);
		}
		num += NeedItems_.CalculateSize(_repeated_NeedItems_codec);
		if (NeedCharLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedCharLevel);
		}
		num += Porperties_.CalculateSize(_repeated_Porperties_codec);
		if (ActorBuffId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorBuffId);
		}
		if (ActorBuffId1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorBuffId1);
		}
		if (ActorBuffId2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorBuffId2);
		}
		if (ActorBuffId3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorBuffId3);
		}
		if (ReplaceSkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReplaceSkillId);
		}
		if (ReplaceIsActive)
		{
			num += 2;
		}
		if (BeReplaceSkillId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BeReplaceSkillId);
		}
		if (BeReplaceIsActive)
		{
			num += 3;
		}
		if (BattlePower != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BattlePower);
		}
		if (WeaponResIndex != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(WeaponResIndex);
		}
		if (Effect.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Effect);
		}
		if (Icon.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (Image.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Image);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (BuffId1DesStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BuffId1DesStrKey);
		}
		if (BuffId2DesStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BuffId2DesStrKey);
		}
		if (BuffId3DesStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BuffId3DesStrKey);
		}
		if (StoryStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(StoryStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataWeaponGradeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.VersionTag != 0)
		{
			VersionTag = p1.VersionTag;
		}
		if (p1.Rarity != Rarity.Rarity_None)
		{
			Rarity = p1.Rarity;
		}
		if (p1.Next != 0)
		{
			Next = p1.Next;
		}
		if (p1.NeedRecipeId != 0)
		{
			NeedRecipeId = p1.NeedRecipeId;
		}
		if (NeedItems_ == CommonFields.DefaultItemInfos)
		{
			NeedItems_ = CommonFields.TempItemInfos;
			NeedItems_.Add(p1.NeedItems_);
			if (NeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				NeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			NeedItems_.Add(p1.NeedItems_);
		}
		if (p1.NeedCharLevel != 0)
		{
			NeedCharLevel = p1.NeedCharLevel;
		}
		if (Porperties_ == CommonFields.DefaultCommonPropertyInfos)
		{
			Porperties_ = CommonFields.TempCommonPropertyInfos;
			Porperties_.Add(p1.Porperties_);
			if (Porperties_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				Porperties_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			Porperties_.Add(p1.Porperties_);
		}
		if (p1.ActorBuffId != 0)
		{
			ActorBuffId = p1.ActorBuffId;
		}
		if (p1.ActorBuffId1 != 0)
		{
			ActorBuffId1 = p1.ActorBuffId1;
		}
		if (p1.ActorBuffId2 != 0)
		{
			ActorBuffId2 = p1.ActorBuffId2;
		}
		if (p1.ActorBuffId3 != 0)
		{
			ActorBuffId3 = p1.ActorBuffId3;
		}
		if (p1.ReplaceSkillId != 0)
		{
			ReplaceSkillId = p1.ReplaceSkillId;
		}
		if (p1.ReplaceIsActive)
		{
			ReplaceIsActive = p1.ReplaceIsActive;
		}
		if (p1.BeReplaceSkillId != 0)
		{
			BeReplaceSkillId = p1.BeReplaceSkillId;
		}
		if (p1.BeReplaceIsActive)
		{
			BeReplaceIsActive = p1.BeReplaceIsActive;
		}
		if (p1.BattlePower != 0)
		{
			BattlePower = p1.BattlePower;
		}
		if (p1.WeaponResIndex != 0)
		{
			WeaponResIndex = p1.WeaponResIndex;
		}
		if (p1.Effect.Length != 0)
		{
			Effect = p1.Effect;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.Image.Length != 0)
		{
			Image = p1.Image;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
		}
		if (p1.BuffId1DesStrKey.Length != 0)
		{
			BuffId1DesStrKey = p1.BuffId1DesStrKey;
		}
		if (p1.BuffId2DesStrKey.Length != 0)
		{
			BuffId2DesStrKey = p1.BuffId2DesStrKey;
		}
		if (p1.BuffId3DesStrKey.Length != 0)
		{
			BuffId3DesStrKey = p1.BuffId3DesStrKey;
		}
		if (p1.StoryStrKey.Length != 0)
		{
			StoryStrKey = p1.StoryStrKey;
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
				VersionTag = p1.ReadInt32();
				break;
			case 32u:
				Rarity_ = (Rarity)p1.ReadEnum();
				break;
			case 40u:
				Next = p1.ReadInt32();
				break;
			case 48u:
				NeedRecipeId = p1.ReadInt32();
				break;
			case 58u:
				if (NeedItems_ == CommonFields.DefaultItemInfos)
				{
					NeedItems_ = CommonFields.TempItemInfos;
					NeedItems_.AddEntriesFrom(p1, _repeated_NeedItems_codec);
					if (NeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						NeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					NeedItems_.AddEntriesFrom(p1, _repeated_NeedItems_codec);
				}
				break;
			case 64u:
				NeedCharLevel = p1.ReadInt32();
				break;
			case 74u:
				if (Porperties_ == CommonFields.DefaultCommonPropertyInfos)
				{
					Porperties_ = CommonFields.TempCommonPropertyInfos;
					Porperties_.AddEntriesFrom(p1, _repeated_Porperties_codec);
					if (Porperties_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						Porperties_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					Porperties_.AddEntriesFrom(p1, _repeated_Porperties_codec);
				}
				break;
			case 80u:
				ActorBuffId = p1.ReadInt32();
				break;
			case 88u:
				ActorBuffId1 = p1.ReadInt32();
				break;
			case 96u:
				ActorBuffId2 = p1.ReadInt32();
				break;
			case 104u:
				ActorBuffId3 = p1.ReadInt32();
				break;
			case 112u:
				ReplaceSkillId = p1.ReadInt32();
				break;
			case 120u:
				ReplaceIsActive = p1.ReadBool();
				break;
			case 128u:
				BeReplaceSkillId = p1.ReadInt32();
				break;
			case 136u:
				BeReplaceIsActive = p1.ReadBool();
				break;
			case 144u:
				BattlePower = p1.ReadInt32();
				break;
			case 152u:
				WeaponResIndex = p1.ReadInt32();
				break;
			case 162u:
				Effect = string.Intern(p1.ReadString());
				break;
			case 170u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 178u:
				Image = string.Intern(p1.ReadString());
				break;
			case 186u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 194u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 202u:
				BuffId1DesStrKey = string.Intern(p1.ReadString());
				break;
			case 210u:
				BuffId2DesStrKey = string.Intern(p1.ReadString());
				break;
			case 218u:
				BuffId3DesStrKey = string.Intern(p1.ReadString());
				break;
			case 226u:
				StoryStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
