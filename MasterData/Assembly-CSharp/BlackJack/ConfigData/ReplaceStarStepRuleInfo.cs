using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ReplaceStarStepRuleInfo : IMessage<ReplaceStarStepRuleInfo>, IMessage, IEquatable<ReplaceStarStepRuleInfo>, IDeepCloneable<ReplaceStarStepRuleInfo>
{
	private static readonly MessageParser<ReplaceStarStepRuleInfo> _parser = new MessageParser<ReplaceStarStepRuleInfo>(() => new ReplaceStarStepRuleInfo());

	private UnknownFieldSet _unknownFields;

	public const int SourceStepIdFieldNumber = 1;

	private int SourceStepId_;

	public const int ReplaceStepIdFieldNumber = 2;

	private int ReplaceStepId_;

	[DebuggerNonUserCode]
	public static MessageParser<ReplaceStarStepRuleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(174);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SourceStepId
	{
		get
		{
			return SourceStepId_;
		}
		set
		{
			SourceStepId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ReplaceStepId
	{
		get
		{
			return ReplaceStepId_;
		}
		set
		{
			ReplaceStepId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ReplaceStarStepRuleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ReplaceStarStepRuleInfo(ReplaceStarStepRuleInfo _1)
		: this()
	{
		SourceStepId_ = _1.SourceStepId_;
		ReplaceStepId_ = _1.ReplaceStepId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ReplaceStarStepRuleInfo Clone()
	{
		return new ReplaceStarStepRuleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ReplaceStarStepRuleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ReplaceStarStepRuleInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SourceStepId != _1.SourceStepId)
		{
			return false;
		}
		if (ReplaceStepId != _1.ReplaceStepId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SourceStepId != 0)
		{
			num ^= SourceStepId.GetHashCode();
		}
		if (ReplaceStepId != 0)
		{
			num ^= ReplaceStepId.GetHashCode();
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
		if (SourceStepId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SourceStepId);
		}
		if (ReplaceStepId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ReplaceStepId);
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
		if (SourceStepId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SourceStepId);
		}
		if (ReplaceStepId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReplaceStepId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ReplaceStarStepRuleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.SourceStepId != 0)
			{
				SourceStepId = _1.SourceStepId;
			}
			if (_1.ReplaceStepId != 0)
			{
				ReplaceStepId = _1.ReplaceStepId;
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
				SourceStepId = _1.ReadInt32();
				break;
			case 16u:
				ReplaceStepId = _1.ReadInt32();
				break;
			}
		}
	}
}
