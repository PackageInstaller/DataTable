using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMajorBattleFieldSceneOverrideInfo : IMessage<ConfigDataMajorBattleFieldSceneOverrideInfo>, IMessage, IEquatable<ConfigDataMajorBattleFieldSceneOverrideInfo>, IDeepCloneable<ConfigDataMajorBattleFieldSceneOverrideInfo>
{
	private static readonly MessageParser<ConfigDataMajorBattleFieldSceneOverrideInfo> _parser = new MessageParser<ConfigDataMajorBattleFieldSceneOverrideInfo>(() => new ConfigDataMajorBattleFieldSceneOverrideInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleSceneIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_BattleSceneIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> BattleSceneIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMajorBattleFieldSceneOverrideInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMajorBattleFieldSceneOverrideInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> BattleSceneIds => BattleSceneIds_;

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldSceneOverrideInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldSceneOverrideInfo(ConfigDataMajorBattleFieldSceneOverrideInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BattleSceneIds_ = p1.BattleSceneIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldSceneOverrideInfo Clone()
	{
		return new ConfigDataMajorBattleFieldSceneOverrideInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMajorBattleFieldSceneOverrideInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMajorBattleFieldSceneOverrideInfo p1)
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
		if (!BattleSceneIds_.Equals(p1.BattleSceneIds_))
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
		num ^= BattleSceneIds_.GetHashCode();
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
		BattleSceneIds_.WriteTo(p1, _repeated_BattleSceneIds_codec);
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
		num += BattleSceneIds_.CalculateSize(_repeated_BattleSceneIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMajorBattleFieldSceneOverrideInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (BattleSceneIds_ == CommonFields.DefaultInts)
		{
			BattleSceneIds_ = CommonFields.TempInts;
			BattleSceneIds_.Add(p1.BattleSceneIds_);
			if (BattleSceneIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BattleSceneIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BattleSceneIds_.Add(p1.BattleSceneIds_);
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
			case 26u:
				if (BattleSceneIds_ == CommonFields.DefaultInts)
				{
					BattleSceneIds_ = CommonFields.TempInts;
					BattleSceneIds_.AddEntriesFrom(p1, _repeated_BattleSceneIds_codec);
					if (BattleSceneIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BattleSceneIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BattleSceneIds_.AddEntriesFrom(p1, _repeated_BattleSceneIds_codec);
				}
				break;
			}
		}
	}
}
