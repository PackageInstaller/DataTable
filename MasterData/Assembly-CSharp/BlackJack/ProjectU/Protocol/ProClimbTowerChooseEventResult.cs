using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProClimbTowerChooseEventResult : IMessage<ProClimbTowerChooseEventResult>, IMessage, IEquatable<ProClimbTowerChooseEventResult>, IDeepCloneable<ProClimbTowerChooseEventResult>
{
	private static readonly MessageParser<ProClimbTowerChooseEventResult> _parser = new MessageParser<ProClimbTowerChooseEventResult>(() => new ProClimbTowerChooseEventResult());

	private UnknownFieldSet _unknownFields;

	public const int OptionIndexFieldNumber = 1;

	private int OptionIndex_;

	public const int ReviveCharIdFieldNumber = 2;

	private int ReviveCharId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProClimbTowerChooseEventResult> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ClimbTowerReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int OptionIndex
	{
		get
		{
			return OptionIndex_;
		}
		set
		{
			OptionIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ReviveCharId
	{
		get
		{
			return ReviveCharId_;
		}
		set
		{
			ReviveCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProClimbTowerChooseEventResult()
	{
	}

	[DebuggerNonUserCode]
	public ProClimbTowerChooseEventResult(ProClimbTowerChooseEventResult p1)
		: this()
	{
		OptionIndex_ = p1.OptionIndex_;
		ReviveCharId_ = p1.ReviveCharId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProClimbTowerChooseEventResult Clone()
	{
		return new ProClimbTowerChooseEventResult(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProClimbTowerChooseEventResult);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProClimbTowerChooseEventResult p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (OptionIndex != p1.OptionIndex)
		{
			return false;
		}
		if (ReviveCharId != p1.ReviveCharId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OptionIndex != 0)
		{
			num ^= OptionIndex.GetHashCode();
		}
		if (ReviveCharId != 0)
		{
			num ^= ReviveCharId.GetHashCode();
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
		if (OptionIndex != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(OptionIndex);
		}
		if (ReviveCharId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ReviveCharId);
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
		if (OptionIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OptionIndex);
		}
		if (ReviveCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReviveCharId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProClimbTowerChooseEventResult p1)
	{
		if (p1 != null)
		{
			if (p1.OptionIndex != 0)
			{
				OptionIndex = p1.OptionIndex;
			}
			if (p1.ReviveCharId != 0)
			{
				ReviveCharId = p1.ReviveCharId;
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
				OptionIndex = p1.ReadInt32();
				break;
			case 16u:
				ReviveCharId = p1.ReadInt32();
				break;
			}
		}
	}
}
