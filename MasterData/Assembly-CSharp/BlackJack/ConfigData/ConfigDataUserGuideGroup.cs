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

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataUserGuideGroup()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUserGuideGroup(ConfigDataUserGuideGroup _1)
		: this()
	{
		ID_ = _1.ID_;
		StartStepId_ = _1.StartStepId_;
		EndStepId_ = _1.EndStepId_;
		BattleSceneId_ = _1.BattleSceneId_;
		Enabled_ = _1.Enabled_;
		CanSkip_ = _1.CanSkip_;
		SortCharIds_ = _1.SortCharIds_.Clone();
		FuncType_ = _1.FuncType_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUserGuideGroup Clone()
	{
		return new ConfigDataUserGuideGroup(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataUserGuideGroup);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUserGuideGroup _1)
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
		if (StartStepId != _1.StartStepId)
		{
			return false;
		}
		if (EndStepId != _1.EndStepId)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (Enabled != _1.Enabled)
		{
			return false;
		}
		if (CanSkip != _1.CanSkip)
		{
			return false;
		}
		if (!SortCharIds_.Equals(_1.SortCharIds_))
		{
			return false;
		}
		if (FuncType != _1.FuncType)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (StartStepId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(StartStepId);
		}
		if (EndStepId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(EndStepId);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(BattleSceneId);
		}
		if (Enabled)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(Enabled);
		}
		if (CanSkip)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(CanSkip);
		}
		SortCharIds_.WriteTo(_1, _repeated_SortCharIds_codec);
		if (FuncType != UserGuideGroupFuncType.UserGuideGroupFuncType_Normal)
		{
			_1.WriteRawTag(72);
			_1.WriteEnum((int)FuncType);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(DescStrKey);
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
	public void MergeFrom(ConfigDataUserGuideGroup _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.StartStepId != 0)
		{
			StartStepId = _1.StartStepId;
		}
		if (_1.EndStepId != 0)
		{
			EndStepId = _1.EndStepId;
		}
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
		}
		if (_1.Enabled)
		{
			Enabled = _1.Enabled;
		}
		if (_1.CanSkip)
		{
			CanSkip = _1.CanSkip;
		}
		if (SortCharIds_ == CommonFields.DefaultInts)
		{
			SortCharIds_ = CommonFields.TempInts;
			SortCharIds_.Add(_1.SortCharIds_);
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
			SortCharIds_.Add(_1.SortCharIds_);
		}
		if (_1.FuncType != UserGuideGroupFuncType.UserGuideGroupFuncType_Normal)
		{
			FuncType = _1.FuncType;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				StartStepId = _1.ReadInt32();
				break;
			case 32u:
				EndStepId = _1.ReadInt32();
				break;
			case 40u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 48u:
				Enabled = _1.ReadBool();
				break;
			case 56u:
				CanSkip = _1.ReadBool();
				break;
			case 64u:
			case 66u:
				if (SortCharIds_ == CommonFields.DefaultInts)
				{
					SortCharIds_ = CommonFields.TempInts;
					SortCharIds_.AddEntriesFrom(_1, _repeated_SortCharIds_codec);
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
					SortCharIds_.AddEntriesFrom(_1, _repeated_SortCharIds_codec);
				}
				break;
			case 72u:
				FuncType_ = (UserGuideGroupFuncType)_1.ReadEnum();
				break;
			case 82u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
