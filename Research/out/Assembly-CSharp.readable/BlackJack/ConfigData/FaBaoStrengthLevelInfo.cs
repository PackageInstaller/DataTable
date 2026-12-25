using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class FaBaoStrengthLevelInfo : IMessage<FaBaoStrengthLevelInfo>, IMessage, IEquatable<FaBaoStrengthLevelInfo>, IDeepCloneable<FaBaoStrengthLevelInfo>
{
	private static readonly MessageParser<FaBaoStrengthLevelInfo> _parser = new MessageParser<FaBaoStrengthLevelInfo>(() => new FaBaoStrengthLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelFieldNumber = 1;

	private int Level_;

	public const int NeedPointsFieldNumber = 2;

	private int NeedPoints_;

	public const int EffectNumFieldNumber = 3;

	private int EffectNum_;

	public const int FaBaoLevelFieldNumber = 4;

	private int FaBaoLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<FaBaoStrengthLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(93);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NeedPoints
	{
		get
		{
			return NeedPoints_;
		}
		set
		{
			NeedPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EffectNum
	{
		get
		{
			return EffectNum_;
		}
		set
		{
			EffectNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FaBaoLevel
	{
		get
		{
			return FaBaoLevel_;
		}
		set
		{
			FaBaoLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FaBaoStrengthLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public FaBaoStrengthLevelInfo(FaBaoStrengthLevelInfo p1)
		: this()
	{
		Level_ = p1.Level_;
		NeedPoints_ = p1.NeedPoints_;
		EffectNum_ = p1.EffectNum_;
		FaBaoLevel_ = p1.FaBaoLevel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FaBaoStrengthLevelInfo Clone()
	{
		return new FaBaoStrengthLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FaBaoStrengthLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(FaBaoStrengthLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (NeedPoints != p1.NeedPoints)
		{
			return false;
		}
		if (EffectNum != p1.EffectNum)
		{
			return false;
		}
		if (FaBaoLevel != p1.FaBaoLevel)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (NeedPoints != 0)
		{
			num ^= NeedPoints.GetHashCode();
		}
		if (EffectNum != 0)
		{
			num ^= EffectNum.GetHashCode();
		}
		if (FaBaoLevel != 0)
		{
			num ^= FaBaoLevel.GetHashCode();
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
		if (Level != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Level);
		}
		if (NeedPoints != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(NeedPoints);
		}
		if (EffectNum != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EffectNum);
		}
		if (FaBaoLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(FaBaoLevel);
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
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (NeedPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedPoints);
		}
		if (EffectNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectNum);
		}
		if (FaBaoLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FaBaoStrengthLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.NeedPoints != 0)
			{
				NeedPoints = p1.NeedPoints;
			}
			if (p1.EffectNum != 0)
			{
				EffectNum = p1.EffectNum;
			}
			if (p1.FaBaoLevel != 0)
			{
				FaBaoLevel = p1.FaBaoLevel;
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
				Level = p1.ReadInt32();
				break;
			case 16u:
				NeedPoints = p1.ReadInt32();
				break;
			case 24u:
				EffectNum = p1.ReadInt32();
				break;
			case 32u:
				FaBaoLevel = p1.ReadInt32();
				break;
			}
		}
	}
}
