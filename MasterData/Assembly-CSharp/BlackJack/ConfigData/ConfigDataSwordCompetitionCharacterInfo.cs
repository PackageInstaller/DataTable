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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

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

	public string CharacterText => ConfigDataUtils._0024kGb(CharacterTextStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSwordCompetitionCharacterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSwordCompetitionCharacterInfo(ConfigDataSwordCompetitionCharacterInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UnlockPointIds_ = _1.UnlockPointIds_;
		HeadImage_ = _1.HeadImage_;
		SwordAchievements_ = _1.SwordAchievements_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		CharacterTextStrKey_ = _1.CharacterTextStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSwordCompetitionCharacterInfo Clone()
	{
		return new ConfigDataSwordCompetitionCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSwordCompetitionCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSwordCompetitionCharacterInfo _1)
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
		if (UnlockPointIds != _1.UnlockPointIds)
		{
			return false;
		}
		if (HeadImage != _1.HeadImage)
		{
			return false;
		}
		if (!SwordAchievements_.Equals(_1.SwordAchievements_))
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (CharacterTextStrKey != _1.CharacterTextStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (UnlockPointIds != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(UnlockPointIds);
		}
		if (HeadImage.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(HeadImage);
		}
		SwordAchievements_.WriteTo(_1, _repeated_SwordAchievements_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(NameStrKey);
		}
		if (CharacterTextStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(CharacterTextStrKey);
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
	public void MergeFrom(ConfigDataSwordCompetitionCharacterInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.UnlockPointIds != 0)
		{
			UnlockPointIds = _1.UnlockPointIds;
		}
		if (_1.HeadImage.Length != 0)
		{
			HeadImage = _1.HeadImage;
		}
		if (SwordAchievements_ == CommonFields.DefaultInts)
		{
			SwordAchievements_ = CommonFields.TempInts;
			SwordAchievements_.Add(_1.SwordAchievements_);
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
			SwordAchievements_.Add(_1.SwordAchievements_);
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.CharacterTextStrKey.Length != 0)
		{
			CharacterTextStrKey = _1.CharacterTextStrKey;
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
				UnlockPointIds = _1.ReadInt32();
				break;
			case 34u:
				HeadImage = string.Intern(_1.ReadString());
				break;
			case 40u:
			case 42u:
				if (SwordAchievements_ == CommonFields.DefaultInts)
				{
					SwordAchievements_ = CommonFields.TempInts;
					SwordAchievements_.AddEntriesFrom(_1, _repeated_SwordAchievements_codec);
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
					SwordAchievements_.AddEntriesFrom(_1, _repeated_SwordAchievements_codec);
				}
				break;
			case 50u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 58u:
				CharacterTextStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
