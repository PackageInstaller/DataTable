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
	public ProCharacterStargazingStepInfo(ProCharacterStargazingStepInfo _1)
		: this()
	{
		StepId_ = _1.StepId_;
		Level_ = _1.Level_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharacterStargazingStepInfo Clone()
	{
		return new ProCharacterStargazingStepInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCharacterStargazingStepInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharacterStargazingStepInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (StepId != _1.StepId)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (StepId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(StepId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Level);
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
	public void MergeFrom(ProCharacterStargazingStepInfo _1)
	{
		if (_1 != null)
		{
			if (_1.StepId != 0)
			{
				StepId = _1.StepId;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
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
			case 8u:
				StepId = _1.ReadInt32();
				break;
			case 16u:
				Level = _1.ReadInt32();
				break;
			}
		}
	}
}
