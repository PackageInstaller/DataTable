using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAbysslChallengeDamageInfo : IMessage<ConfigDataAbysslChallengeDamageInfo>, IMessage, IEquatable<ConfigDataAbysslChallengeDamageInfo>, IDeepCloneable<ConfigDataAbysslChallengeDamageInfo>
{
	private static readonly MessageParser<ConfigDataAbysslChallengeDamageInfo> _parser = new MessageParser<ConfigDataAbysslChallengeDamageInfo>(() => new ConfigDataAbysslChallengeDamageInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DamageGroupIdFieldNumber = 3;

	private int DamageGroupId_;

	public const int StageIndexFieldNumber = 4;

	private int StageIndex_;

	public const int StageDamageFieldNumber = 5;

	private int StageDamage_;

	public const int FirstCompletedDropIdFieldNumber = 6;

	private int FirstCompletedDropId_;

	public const int DropIdFieldNumber = 7;

	private int DropId_;

	public const int DamageEvaluateFieldNumber = 8;

	private string DamageEvaluate_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAbysslChallengeDamageInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAbysslChallengeDamageInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int DamageGroupId
	{
		get
		{
			return DamageGroupId_;
		}
		set
		{
			DamageGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StageIndex
	{
		get
		{
			return StageIndex_;
		}
		set
		{
			StageIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StageDamage
	{
		get
		{
			return StageDamage_;
		}
		set
		{
			StageDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstCompletedDropId
	{
		get
		{
			return FirstCompletedDropId_;
		}
		set
		{
			FirstCompletedDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropId
	{
		get
		{
			return DropId_;
		}
		set
		{
			DropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DamageEvaluate
	{
		get
		{
			return DamageEvaluate_;
		}
		set
		{
			DamageEvaluate_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeDamageInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeDamageInfo(ConfigDataAbysslChallengeDamageInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		DamageGroupId_ = _1.DamageGroupId_;
		StageIndex_ = _1.StageIndex_;
		StageDamage_ = _1.StageDamage_;
		FirstCompletedDropId_ = _1.FirstCompletedDropId_;
		DropId_ = _1.DropId_;
		DamageEvaluate_ = _1.DamageEvaluate_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeDamageInfo Clone()
	{
		return new ConfigDataAbysslChallengeDamageInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAbysslChallengeDamageInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAbysslChallengeDamageInfo _1)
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
		if (DamageGroupId != _1.DamageGroupId)
		{
			return false;
		}
		if (StageIndex != _1.StageIndex)
		{
			return false;
		}
		if (StageDamage != _1.StageDamage)
		{
			return false;
		}
		if (FirstCompletedDropId != _1.FirstCompletedDropId)
		{
			return false;
		}
		if (DropId != _1.DropId)
		{
			return false;
		}
		if (DamageEvaluate != _1.DamageEvaluate)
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
		if (DamageGroupId != 0)
		{
			num ^= DamageGroupId.GetHashCode();
		}
		if (StageIndex != 0)
		{
			num ^= StageIndex.GetHashCode();
		}
		if (StageDamage != 0)
		{
			num ^= StageDamage.GetHashCode();
		}
		if (FirstCompletedDropId != 0)
		{
			num ^= FirstCompletedDropId.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
		}
		if (DamageEvaluate.Length != 0)
		{
			num ^= DamageEvaluate.GetHashCode();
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
		if (DamageGroupId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(DamageGroupId);
		}
		if (StageIndex != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(StageIndex);
		}
		if (StageDamage != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(StageDamage);
		}
		if (FirstCompletedDropId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(FirstCompletedDropId);
		}
		if (DropId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(DropId);
		}
		if (DamageEvaluate.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(DamageEvaluate);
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
		if (DamageGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DamageGroupId);
		}
		if (StageIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StageIndex);
		}
		if (StageDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StageDamage);
		}
		if (FirstCompletedDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstCompletedDropId);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (DamageEvaluate.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DamageEvaluate);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAbysslChallengeDamageInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.DamageGroupId != 0)
			{
				DamageGroupId = _1.DamageGroupId;
			}
			if (_1.StageIndex != 0)
			{
				StageIndex = _1.StageIndex;
			}
			if (_1.StageDamage != 0)
			{
				StageDamage = _1.StageDamage;
			}
			if (_1.FirstCompletedDropId != 0)
			{
				FirstCompletedDropId = _1.FirstCompletedDropId;
			}
			if (_1.DropId != 0)
			{
				DropId = _1.DropId;
			}
			if (_1.DamageEvaluate.Length != 0)
			{
				DamageEvaluate = _1.DamageEvaluate;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				DamageGroupId = _1.ReadInt32();
				break;
			case 32u:
				StageIndex = _1.ReadInt32();
				break;
			case 40u:
				StageDamage = _1.ReadInt32();
				break;
			case 48u:
				FirstCompletedDropId = _1.ReadInt32();
				break;
			case 56u:
				DropId = _1.ReadInt32();
				break;
			case 66u:
				DamageEvaluate = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
