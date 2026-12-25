using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharSimplestInfo : IMessage<ProCharSimplestInfo>, IMessage, IEquatable<ProCharSimplestInfo>, IDeepCloneable<ProCharSimplestInfo>
{
	private static readonly MessageParser<ProCharSimplestInfo> _parser = new MessageParser<ProCharSimplestInfo>(() => new ProCharSimplestInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int BattlePowerFieldNumber = 2;

	private int BattlePower_;

	public const int WeaponGradeFieldNumber = 3;

	private int WeaponGrade_;

	public const int SkinIdFieldNumber = 4;

	private int SkinId_;

	public const int StarFieldNumber = 5;

	private int Star_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCharSimplestInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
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
	public int WeaponGrade
	{
		get
		{
			return WeaponGrade_;
		}
		set
		{
			WeaponGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkinId
	{
		get
		{
			return SkinId_;
		}
		set
		{
			SkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Star
	{
		get
		{
			return Star_;
		}
		set
		{
			Star_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCharSimplestInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCharSimplestInfo(ProCharSimplestInfo p1)
		: this()
	{
		CharId_ = p1.CharId_;
		BattlePower_ = p1.BattlePower_;
		WeaponGrade_ = p1.WeaponGrade_;
		SkinId_ = p1.SkinId_;
		Star_ = p1.Star_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharSimplestInfo Clone()
	{
		return new ProCharSimplestInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCharSimplestInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharSimplestInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (BattlePower != p1.BattlePower)
		{
			return false;
		}
		if (WeaponGrade != p1.WeaponGrade)
		{
			return false;
		}
		if (SkinId != p1.SkinId)
		{
			return false;
		}
		if (Star != p1.Star)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (BattlePower != 0)
		{
			num ^= BattlePower.GetHashCode();
		}
		if (WeaponGrade != 0)
		{
			num ^= WeaponGrade.GetHashCode();
		}
		if (SkinId != 0)
		{
			num ^= SkinId.GetHashCode();
		}
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		if (BattlePower != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BattlePower);
		}
		if (WeaponGrade != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(WeaponGrade);
		}
		if (SkinId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SkinId);
		}
		if (Star != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Star);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (BattlePower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattlePower);
		}
		if (WeaponGrade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponGrade);
		}
		if (SkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkinId);
		}
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCharSimplestInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.BattlePower != 0)
			{
				BattlePower = p1.BattlePower;
			}
			if (p1.WeaponGrade != 0)
			{
				WeaponGrade = p1.WeaponGrade;
			}
			if (p1.SkinId != 0)
			{
				SkinId = p1.SkinId;
			}
			if (p1.Star != 0)
			{
				Star = p1.Star;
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
				CharId = p1.ReadInt32();
				break;
			case 16u:
				BattlePower = p1.ReadInt32();
				break;
			case 24u:
				WeaponGrade = p1.ReadInt32();
				break;
			case 32u:
				SkinId = p1.ReadInt32();
				break;
			case 40u:
				Star = p1.ReadInt32();
				break;
			}
		}
	}
}
