using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSwordCompetitionCharacterInfo : IMessage<ConfigDataSwordCompetitionCharacterInfo>, IMessage, IEquatable<ConfigDataSwordCompetitionCharacterInfo>, IDeepCloneable<ConfigDataSwordCompetitionCharacterInfo>
{
	private static readonly MessageParser<ConfigDataSwordCompetitionCharacterInfo> _parser = new MessageParser<ConfigDataSwordCompetitionCharacterInfo>(() => new ConfigDataSwordCompetitionCharacterInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockPointIdsFieldNumber = 3;

	private int UnlockPointIds_;

	public const int HeadImageFieldNumber = 4;

	private string HeadImage_ = "";

	public const int SwordAchievementsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_SwordAchievements_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> SwordAchievements_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 6;

	private string NameStrKey_ = "";

	public const int CharacterTextStrKeyFieldNumber = 7;

	private string CharacterTextStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSwordCompetitionCharacterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSwordCompetitionCharacterInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int UnlockPointIds
	{
		get
		{
			return UnlockPointIds_;
		}
		set
		{
			UnlockPointIds_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string HeadImage
	{
		get
		{
			return HeadImage_;
		}
		set
		{
			HeadImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SwordAchievements => SwordAchievements_;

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
	public string CharacterTextStrKey
	{
		get
		{
			return CharacterTextStrKey_;
		}
		set
		{
			CharacterTextStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CharacterText => ConfigDataUtils._0024Shb(CharacterTextStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSwordCompetitionCharacterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSwordCompetitionCharacterInfo(ConfigDataSwordCompetitionCharacterInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockPointIds_ = p1.UnlockPointIds_;
		HeadImage_ = p1.HeadImage_;
		SwordAchievements_ = p1.SwordAchievements_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		CharacterTextStrKey_ = p1.CharacterTextStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSwordCompetitionCharacterInfo Clone()
	{
		return new ConfigDataSwordCompetitionCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSwordCompetitionCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSwordCompetitionCharacterInfo p1)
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
		if (UnlockPointIds != p1.UnlockPointIds)
		{
			return false;
		}
		if (HeadImage != p1.HeadImage)
		{
			return false;
		}
		if (!SwordAchievements_.Equals(p1.SwordAchievements_))
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (CharacterTextStrKey != p1.CharacterTextStrKey)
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
		if (UnlockPointIds != 0)
		{
			num ^= UnlockPointIds.GetHashCode();
		}
		if (HeadImage.Length != 0)
		{
			num ^= HeadImage.GetHashCode();
		}
		num ^= SwordAchievements_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (CharacterTextStrKey.Length != 0)
		{
			num ^= CharacterTextStrKey.GetHashCode();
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
		if (UnlockPointIds != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(UnlockPointIds);
		}
		if (HeadImage.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(HeadImage);
		}
		SwordAchievements_.WriteTo(p1, _repeated_SwordAchievements_codec);
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(NameStrKey);
		}
		if (CharacterTextStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(CharacterTextStrKey);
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
		if (UnlockPointIds != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockPointIds);
		}
		if (HeadImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HeadImage);
		}
		num += SwordAchievements_.CalculateSize(_repeated_SwordAchievements_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (CharacterTextStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CharacterTextStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSwordCompetitionCharacterInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.UnlockPointIds != 0)
		{
			UnlockPointIds = p1.UnlockPointIds;
		}
		if (p1.HeadImage.Length != 0)
		{
			HeadImage = p1.HeadImage;
		}
		if (SwordAchievements_ == CommonFields.DefaultInts)
		{
			SwordAchievements_ = CommonFields.TempInts;
			SwordAchievements_.Add(p1.SwordAchievements_);
			if (SwordAchievements_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SwordAchievements_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SwordAchievements_.Add(p1.SwordAchievements_);
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.CharacterTextStrKey.Length != 0)
		{
			CharacterTextStrKey = p1.CharacterTextStrKey;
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
				UnlockPointIds = p1.ReadInt32();
				break;
			case 34u:
				HeadImage = string.Intern(p1.ReadString());
				break;
			case 40u:
			case 42u:
				if (SwordAchievements_ == CommonFields.DefaultInts)
				{
					SwordAchievements_ = CommonFields.TempInts;
					SwordAchievements_.AddEntriesFrom(p1, _repeated_SwordAchievements_codec);
					if (SwordAchievements_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SwordAchievements_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SwordAchievements_.AddEntriesFrom(p1, _repeated_SwordAchievements_codec);
				}
				break;
			case 50u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				CharacterTextStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
