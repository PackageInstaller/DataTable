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
	public ConfigDataAbysslChallengeDamageInfo(ConfigDataAbysslChallengeDamageInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		DamageGroupId_ = p1.DamageGroupId_;
		StageIndex_ = p1.StageIndex_;
		StageDamage_ = p1.StageDamage_;
		FirstCompletedDropId_ = p1.FirstCompletedDropId_;
		DropId_ = p1.DropId_;
		DamageEvaluate_ = p1.DamageEvaluate_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeDamageInfo Clone()
	{
		return new ConfigDataAbysslChallengeDamageInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataAbysslChallengeDamageInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAbysslChallengeDamageInfo p1)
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
		if (DamageGroupId != p1.DamageGroupId)
		{
			return false;
		}
		if (StageIndex != p1.StageIndex)
		{
			return false;
		}
		if (StageDamage != p1.StageDamage)
		{
			return false;
		}
		if (FirstCompletedDropId != p1.FirstCompletedDropId)
		{
			return false;
		}
		if (DropId != p1.DropId)
		{
			return false;
		}
		if (DamageEvaluate != p1.DamageEvaluate)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (DamageGroupId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(DamageGroupId);
		}
		if (StageIndex != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(StageIndex);
		}
		if (StageDamage != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(StageDamage);
		}
		if (FirstCompletedDropId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(FirstCompletedDropId);
		}
		if (DropId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(DropId);
		}
		if (DamageEvaluate.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(DamageEvaluate);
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
	public void MergeFrom(ConfigDataAbysslChallengeDamageInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.DamageGroupId != 0)
			{
				DamageGroupId = p1.DamageGroupId;
			}
			if (p1.StageIndex != 0)
			{
				StageIndex = p1.StageIndex;
			}
			if (p1.StageDamage != 0)
			{
				StageDamage = p1.StageDamage;
			}
			if (p1.FirstCompletedDropId != 0)
			{
				FirstCompletedDropId = p1.FirstCompletedDropId;
			}
			if (p1.DropId != 0)
			{
				DropId = p1.DropId;
			}
			if (p1.DamageEvaluate.Length != 0)
			{
				DamageEvaluate = p1.DamageEvaluate;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				DamageGroupId = p1.ReadInt32();
				break;
			case 32u:
				StageIndex = p1.ReadInt32();
				break;
			case 40u:
				StageDamage = p1.ReadInt32();
				break;
			case 48u:
				FirstCompletedDropId = p1.ReadInt32();
				break;
			case 56u:
				DropId = p1.ReadInt32();
				break;
			case 66u:
				DamageEvaluate = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
