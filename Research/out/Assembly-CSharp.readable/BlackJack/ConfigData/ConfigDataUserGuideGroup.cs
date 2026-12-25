using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUserGuideGroup : IMessage<ConfigDataUserGuideGroup>, IMessage, IEquatable<ConfigDataUserGuideGroup>, IDeepCloneable<ConfigDataUserGuideGroup>
{
	private static readonly MessageParser<ConfigDataUserGuideGroup> _parser = new MessageParser<ConfigDataUserGuideGroup>(() => new ConfigDataUserGuideGroup());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StartStepIdFieldNumber = 3;

	private int StartStepId_;

	public const int EndStepIdFieldNumber = 4;

	private int EndStepId_;

	public const int BattleSceneIdFieldNumber = 5;

	private int BattleSceneId_;

	public const int EnabledFieldNumber = 6;

	private bool Enabled_;

	public const int CanSkipFieldNumber = 7;

	private bool CanSkip_;

	public const int SortCharIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_SortCharIds_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> SortCharIds_ = CommonFields.DefaultInts;

	public const int FuncTypeFieldNumber = 9;

	private UserGuideGroupFuncType FuncType_;

	public const int DescStrKeyFieldNumber = 10;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUserGuideGroup> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUserGuideGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int StartStepId
	{
		get
		{
			return StartStepId_;
		}
		set
		{
			StartStepId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndStepId
	{
		get
		{
			return EndStepId_;
		}
		set
		{
			EndStepId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Enabled
	{
		get
		{
			return Enabled_;
		}
		set
		{
			Enabled_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CanSkip
	{
		get
		{
			return CanSkip_;
		}
		set
		{
			CanSkip_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SortCharIds => SortCharIds_;

	[DebuggerNonUserCode]
	public UserGuideGroupFuncType FuncType
	{
		get
		{
			return FuncType_;
		}
		set
		{
			FuncType_ = value;
		}
	}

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
	public ConfigDataUserGuideGroup()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUserGuideGroup(ConfigDataUserGuideGroup p1)
		: this()
	{
		ID_ = p1.ID_;
		StartStepId_ = p1.StartStepId_;
		EndStepId_ = p1.EndStepId_;
		BattleSceneId_ = p1.BattleSceneId_;
		Enabled_ = p1.Enabled_;
		CanSkip_ = p1.CanSkip_;
		SortCharIds_ = p1.SortCharIds_.Clone();
		FuncType_ = p1.FuncType_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUserGuideGroup Clone()
	{
		return new ConfigDataUserGuideGroup(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataUserGuideGroup);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUserGuideGroup p1)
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
		if (StartStepId != p1.StartStepId)
		{
			return false;
		}
		if (EndStepId != p1.EndStepId)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (Enabled != p1.Enabled)
		{
			return false;
		}
		if (CanSkip != p1.CanSkip)
		{
			return false;
		}
		if (!SortCharIds_.Equals(p1.SortCharIds_))
		{
			return false;
		}
		if (FuncType != p1.FuncType)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		if (StartStepId != 0)
		{
			num ^= StartStepId.GetHashCode();
		}
		if (EndStepId != 0)
		{
			num ^= EndStepId.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (Enabled)
		{
			num ^= Enabled.GetHashCode();
		}
		if (CanSkip)
		{
			num ^= CanSkip.GetHashCode();
		}
		num ^= SortCharIds_.GetHashCode();
		if (FuncType != UserGuideGroupFuncType.UserGuideGroupFuncType_Normal)
		{
			num ^= FuncType.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (StartStepId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(StartStepId);
		}
		if (EndStepId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(EndStepId);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(BattleSceneId);
		}
		if (Enabled)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(Enabled);
		}
		if (CanSkip)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(CanSkip);
		}
		SortCharIds_.WriteTo(p1, _repeated_SortCharIds_codec);
		if (FuncType != UserGuideGroupFuncType.UserGuideGroupFuncType_Normal)
		{
			p1.WriteRawTag(72);
			p1.WriteEnum((int)FuncType);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(DescStrKey);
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
		if (StartStepId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartStepId);
		}
		if (EndStepId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndStepId);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (Enabled)
		{
			num += 2;
		}
		if (CanSkip)
		{
			num += 2;
		}
		num += SortCharIds_.CalculateSize(_repeated_SortCharIds_codec);
		if (FuncType != UserGuideGroupFuncType.UserGuideGroupFuncType_Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FuncType);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataUserGuideGroup p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.StartStepId != 0)
		{
			StartStepId = p1.StartStepId;
		}
		if (p1.EndStepId != 0)
		{
			EndStepId = p1.EndStepId;
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
		}
		if (p1.Enabled)
		{
			Enabled = p1.Enabled;
		}
		if (p1.CanSkip)
		{
			CanSkip = p1.CanSkip;
		}
		if (SortCharIds_ == CommonFields.DefaultInts)
		{
			SortCharIds_ = CommonFields.TempInts;
			SortCharIds_.Add(p1.SortCharIds_);
			if (SortCharIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SortCharIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SortCharIds_.Add(p1.SortCharIds_);
		}
		if (p1.FuncType != UserGuideGroupFuncType.UserGuideGroupFuncType_Normal)
		{
			FuncType = p1.FuncType;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
				StartStepId = p1.ReadInt32();
				break;
			case 32u:
				EndStepId = p1.ReadInt32();
				break;
			case 40u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 48u:
				Enabled = p1.ReadBool();
				break;
			case 56u:
				CanSkip = p1.ReadBool();
				break;
			case 64u:
			case 66u:
				if (SortCharIds_ == CommonFields.DefaultInts)
				{
					SortCharIds_ = CommonFields.TempInts;
					SortCharIds_.AddEntriesFrom(p1, _repeated_SortCharIds_codec);
					if (SortCharIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SortCharIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SortCharIds_.AddEntriesFrom(p1, _repeated_SortCharIds_codec);
				}
				break;
			case 72u:
				FuncType_ = (UserGuideGroupFuncType)p1.ReadEnum();
				break;
			case 82u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
