using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharacterStargazingStepInfo : IMessage<ProCharacterStargazingStepInfo>, IMessage, IEquatable<ProCharacterStargazingStepInfo>, IDeepCloneable<ProCharacterStargazingStepInfo>
{
	private static readonly MessageParser<ProCharacterStargazingStepInfo> _parser = new MessageParser<ProCharacterStargazingStepInfo>(() => new ProCharacterStargazingStepInfo());

	private UnknownFieldSet _unknownFields;

	public const int StepIdFieldNumber = 1;

	private int StepId_;

	public const int LevelFieldNumber = 2;

	private int Level_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCharacterStargazingStepInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int StepId
	{
		get
		{
			return StepId_;
		}
		set
		{
			StepId_ = value;
		}
	}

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
	public ProCharacterStargazingStepInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCharacterStargazingStepInfo(ProCharacterStargazingStepInfo p1)
		: this()
	{
		StepId_ = p1.StepId_;
		Level_ = p1.Level_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharacterStargazingStepInfo Clone()
	{
		return new ProCharacterStargazingStepInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCharacterStargazingStepInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharacterStargazingStepInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (StepId != p1.StepId)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (StepId != 0)
		{
			num ^= StepId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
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
		if (StepId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(StepId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Level);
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
		if (StepId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StepId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCharacterStargazingStepInfo p1)
	{
		if (p1 != null)
		{
			if (p1.StepId != 0)
			{
				StepId = p1.StepId;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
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
				StepId = p1.ReadInt32();
				break;
			case 16u:
				Level = p1.ReadInt32();
				break;
			}
		}
	}
}
