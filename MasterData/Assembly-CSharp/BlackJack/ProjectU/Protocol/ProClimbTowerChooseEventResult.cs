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
	public ProClimbTowerChooseEventResult(ProClimbTowerChooseEventResult _1)
		: this()
	{
		OptionIndex_ = _1.OptionIndex_;
		ReviveCharId_ = _1.ReviveCharId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProClimbTowerChooseEventResult Clone()
	{
		return new ProClimbTowerChooseEventResult(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProClimbTowerChooseEventResult);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProClimbTowerChooseEventResult _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (OptionIndex != _1.OptionIndex)
		{
			return false;
		}
		if (ReviveCharId != _1.ReviveCharId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (OptionIndex != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(OptionIndex);
		}
		if (ReviveCharId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ReviveCharId);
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
	public void MergeFrom(ProClimbTowerChooseEventResult _1)
	{
		if (_1 != null)
		{
			if (_1.OptionIndex != 0)
			{
				OptionIndex = _1.OptionIndex;
			}
			if (_1.ReviveCharId != 0)
			{
				ReviveCharId = _1.ReviveCharId;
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
				OptionIndex = _1.ReadInt32();
				break;
			case 16u:
				ReviveCharId = _1.ReadInt32();
				break;
			}
		}
	}
}
