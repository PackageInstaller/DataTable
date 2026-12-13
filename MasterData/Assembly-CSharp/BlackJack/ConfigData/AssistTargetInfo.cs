using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class AssistTargetInfo : IMessage<AssistTargetInfo>, IMessage, IEquatable<AssistTargetInfo>, IDeepCloneable<AssistTargetInfo>
{
	private static readonly MessageParser<AssistTargetInfo> _parser = new MessageParser<AssistTargetInfo>(() => new AssistTargetInfo());

	private UnknownFieldSet _unknownFields;

	public const int TargetFieldNumber = 1;

	private AssistEffectTarget Target_;

	public const int AssistIdFieldNumber = 2;

	private int AssistId_;

	[DebuggerNonUserCode]
	public static MessageParser<AssistTargetInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public AssistEffectTarget Target
	{
		get
		{
			return Target_;
		}
		set
		{
			Target_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AssistId
	{
		get
		{
			return AssistId_;
		}
		set
		{
			AssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AssistTargetInfo()
	{
	}

	[DebuggerNonUserCode]
	public AssistTargetInfo(AssistTargetInfo _1)
		: this()
	{
		Target_ = _1.Target_;
		AssistId_ = _1.AssistId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AssistTargetInfo Clone()
	{
		return new AssistTargetInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AssistTargetInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(AssistTargetInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Target != _1.Target)
		{
			return false;
		}
		if (AssistId != _1.AssistId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Target != AssistEffectTarget.AssistEffectTarget_Unknow)
		{
			num ^= Target.GetHashCode();
		}
		if (AssistId != 0)
		{
			num ^= AssistId.GetHashCode();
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
		if (Target != AssistEffectTarget.AssistEffectTarget_Unknow)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)Target);
		}
		if (AssistId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(AssistId);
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
		if (Target != AssistEffectTarget.AssistEffectTarget_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Target);
		}
		if (AssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AssistId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AssistTargetInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Target != AssistEffectTarget.AssistEffectTarget_Unknow)
			{
				Target = _1.Target;
			}
			if (_1.AssistId != 0)
			{
				AssistId = _1.AssistId;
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
				Target_ = (AssistEffectTarget)_1.ReadEnum();
				break;
			case 16u:
				AssistId = _1.ReadInt32();
				break;
			}
		}
	}
}
