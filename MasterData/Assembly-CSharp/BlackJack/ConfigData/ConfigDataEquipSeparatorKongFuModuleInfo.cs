using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataEquipSeparatorKongFuModuleInfo : IMessage<ConfigDataEquipSeparatorKongFuModuleInfo>, IMessage, IEquatable<ConfigDataEquipSeparatorKongFuModuleInfo>, IDeepCloneable<ConfigDataEquipSeparatorKongFuModuleInfo>
{
	private static Dictionary<int, Dictionary<int, ConfigDataEquipSeparatorKongFuSetupInfo>> s_kongFuGroups = new Dictionary<int, Dictionary<int, ConfigDataEquipSeparatorKongFuSetupInfo>>();

	private static readonly MessageParser<ConfigDataEquipSeparatorKongFuModuleInfo> _parser = new MessageParser<ConfigDataEquipSeparatorKongFuModuleInfo>(() => new ConfigDataEquipSeparatorKongFuModuleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int KongFuGroupIdFieldNumber = 3;

	private int KongFuGroupId_;

	public const int CharacterIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_CharacterIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> CharacterIds_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 5;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataEquipSeparatorKongFuModuleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataEquipSeparatorKongFuModuleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int KongFuGroupId
	{
		get
		{
			return KongFuGroupId_;
		}
		set
		{
			KongFuGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CharacterIds => CharacterIds_;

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

	public static Dictionary<int, ConfigDataEquipSeparatorKongFuSetupInfo> GetGroupInfoForInit(int p1)
	{
		Dictionary<int, ConfigDataEquipSeparatorKongFuSetupInfo> value = null;
		if (!s_kongFuGroups.TryGetValue(p1, out value))
		{
			value = new Dictionary<int, ConfigDataEquipSeparatorKongFuSetupInfo>();
			s_kongFuGroups.set_Item(p1, value);
		}
		return value;
	}

	public static ConfigDataEquipSeparatorKongFuSetupInfo GetKongFuSetup(int p1, int p2)
	{
		Dictionary<int, ConfigDataEquipSeparatorKongFuSetupInfo> value = null;
		if (!s_kongFuGroups.TryGetValue(p1, out value))
		{
			return null;
		}
		ConfigDataEquipSeparatorKongFuSetupInfo value2 = null;
		if (!value.TryGetValue(p2, out value2))
		{
			return null;
		}
		return value2;
	}

	public static void ClearConfigDataCacheForGM()
	{
		s_kongFuGroups.Clear();
	}

	[DebuggerNonUserCode]
	public ConfigDataEquipSeparatorKongFuModuleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataEquipSeparatorKongFuModuleInfo(ConfigDataEquipSeparatorKongFuModuleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		KongFuGroupId_ = p1.KongFuGroupId_;
		CharacterIds_ = p1.CharacterIds_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataEquipSeparatorKongFuModuleInfo Clone()
	{
		return new ConfigDataEquipSeparatorKongFuModuleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataEquipSeparatorKongFuModuleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataEquipSeparatorKongFuModuleInfo p1)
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
		if (KongFuGroupId != p1.KongFuGroupId)
		{
			return false;
		}
		if (!CharacterIds_.Equals(p1.CharacterIds_))
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (KongFuGroupId != 0)
		{
			num ^= KongFuGroupId.GetHashCode();
		}
		num ^= CharacterIds_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (KongFuGroupId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(KongFuGroupId);
		}
		CharacterIds_.WriteTo(p1, _repeated_CharacterIds_codec);
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(NameStrKey);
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
		if (KongFuGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KongFuGroupId);
		}
		num += CharacterIds_.CalculateSize(_repeated_CharacterIds_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataEquipSeparatorKongFuModuleInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.KongFuGroupId != 0)
		{
			KongFuGroupId = p1.KongFuGroupId;
		}
		if (CharacterIds_ == CommonFields.DefaultInts)
		{
			CharacterIds_ = CommonFields.TempInts;
			CharacterIds_.Add(p1.CharacterIds_);
			if (CharacterIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CharacterIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CharacterIds_.Add(p1.CharacterIds_);
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
				KongFuGroupId = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (CharacterIds_ == CommonFields.DefaultInts)
				{
					CharacterIds_ = CommonFields.TempInts;
					CharacterIds_.AddEntriesFrom(p1, _repeated_CharacterIds_codec);
					if (CharacterIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CharacterIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CharacterIds_.AddEntriesFrom(p1, _repeated_CharacterIds_codec);
				}
				break;
			case 42u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
