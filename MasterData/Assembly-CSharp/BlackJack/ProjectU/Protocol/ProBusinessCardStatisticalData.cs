using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBusinessCardStatisticalData : IMessage<ProBusinessCardStatisticalData>, IMessage, IEquatable<ProBusinessCardStatisticalData>, IDeepCloneable<ProBusinessCardStatisticalData>
{
	private static readonly MessageParser<ProBusinessCardStatisticalData> _parser = new MessageParser<ProBusinessCardStatisticalData>(() => new ProBusinessCardStatisticalData());

	private UnknownFieldSet _unknownFields;

	public const int CharacterTotalPowerFieldNumber = 1;

	private int CharacterTotalPower_;

	public const int AchievementMissionNumsFieldNumber = 2;

	private int AchievementMissionNums_;

	public const int RiftStarNumsFieldNumber = 3;

	private int RiftStarNums_;

	public const int RiftAchievementNumsFieldNumber = 4;

	private int RiftAchievementNums_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBusinessCardStatisticalData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(89);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharacterTotalPower
	{
		get
		{
			return CharacterTotalPower_;
		}
		set
		{
			CharacterTotalPower_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AchievementMissionNums
	{
		get
		{
			return AchievementMissionNums_;
		}
		set
		{
			AchievementMissionNums_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RiftStarNums
	{
		get
		{
			return RiftStarNums_;
		}
		set
		{
			RiftStarNums_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RiftAchievementNums
	{
		get
		{
			return RiftAchievementNums_;
		}
		set
		{
			RiftAchievementNums_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBusinessCardStatisticalData()
	{
	}

	[DebuggerNonUserCode]
	public ProBusinessCardStatisticalData(ProBusinessCardStatisticalData p1)
		: this()
	{
		CharacterTotalPower_ = p1.CharacterTotalPower_;
		AchievementMissionNums_ = p1.AchievementMissionNums_;
		RiftStarNums_ = p1.RiftStarNums_;
		RiftAchievementNums_ = p1.RiftAchievementNums_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBusinessCardStatisticalData Clone()
	{
		return new ProBusinessCardStatisticalData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBusinessCardStatisticalData);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBusinessCardStatisticalData p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharacterTotalPower != p1.CharacterTotalPower)
		{
			return false;
		}
		if (AchievementMissionNums != p1.AchievementMissionNums)
		{
			return false;
		}
		if (RiftStarNums != p1.RiftStarNums)
		{
			return false;
		}
		if (RiftAchievementNums != p1.RiftAchievementNums)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharacterTotalPower != 0)
		{
			num ^= CharacterTotalPower.GetHashCode();
		}
		if (AchievementMissionNums != 0)
		{
			num ^= AchievementMissionNums.GetHashCode();
		}
		if (RiftStarNums != 0)
		{
			num ^= RiftStarNums.GetHashCode();
		}
		if (RiftAchievementNums != 0)
		{
			num ^= RiftAchievementNums.GetHashCode();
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
		if (CharacterTotalPower != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharacterTotalPower);
		}
		if (AchievementMissionNums != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(AchievementMissionNums);
		}
		if (RiftStarNums != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(RiftStarNums);
		}
		if (RiftAchievementNums != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RiftAchievementNums);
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
		if (CharacterTotalPower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterTotalPower);
		}
		if (AchievementMissionNums != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AchievementMissionNums);
		}
		if (RiftStarNums != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RiftStarNums);
		}
		if (RiftAchievementNums != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RiftAchievementNums);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBusinessCardStatisticalData p1)
	{
		if (p1 != null)
		{
			if (p1.CharacterTotalPower != 0)
			{
				CharacterTotalPower = p1.CharacterTotalPower;
			}
			if (p1.AchievementMissionNums != 0)
			{
				AchievementMissionNums = p1.AchievementMissionNums;
			}
			if (p1.RiftStarNums != 0)
			{
				RiftStarNums = p1.RiftStarNums;
			}
			if (p1.RiftAchievementNums != 0)
			{
				RiftAchievementNums = p1.RiftAchievementNums;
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
			case 8u:
				CharacterTotalPower = p1.ReadInt32();
				break;
			case 16u:
				AchievementMissionNums = p1.ReadInt32();
				break;
			case 24u:
				RiftStarNums = p1.ReadInt32();
				break;
			case 32u:
				RiftAchievementNums = p1.ReadInt32();
				break;
			}
		}
	}
}
