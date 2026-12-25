using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateChooseGridInfo : IMessage<ProTearlessGateChooseGridInfo>, IMessage, IEquatable<ProTearlessGateChooseGridInfo>, IDeepCloneable<ProTearlessGateChooseGridInfo>
{
	private static readonly MessageParser<ProTearlessGateChooseGridInfo> _parser = new MessageParser<ProTearlessGateChooseGridInfo>(() => new ProTearlessGateChooseGridInfo());

	private UnknownFieldSet _unknownFields;

	public const int ChosenIdxFieldNumber = 1;

	private int ChosenIdx_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateChooseGridInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ChosenIdx
	{
		get
		{
			return ChosenIdx_;
		}
		set
		{
			ChosenIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateChooseGridInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateChooseGridInfo(ProTearlessGateChooseGridInfo p1)
		: this()
	{
		ChosenIdx_ = p1.ChosenIdx_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateChooseGridInfo Clone()
	{
		return new ProTearlessGateChooseGridInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTearlessGateChooseGridInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateChooseGridInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ChosenIdx != p1.ChosenIdx)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ChosenIdx != 0)
		{
			num ^= ChosenIdx.GetHashCode();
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
		if (ChosenIdx != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ChosenIdx);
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
		if (ChosenIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChosenIdx);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateChooseGridInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ChosenIdx != 0)
			{
				ChosenIdx = p1.ChosenIdx;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				ChosenIdx = p1.ReadInt32();
			}
		}
	}
}
