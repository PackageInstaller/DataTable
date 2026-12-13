using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProClimbTowerChooseEventParam : IMessage<ProClimbTowerChooseEventParam>, IMessage, IEquatable<ProClimbTowerChooseEventParam>, IDeepCloneable<ProClimbTowerChooseEventParam>
{
	private static readonly MessageParser<ProClimbTowerChooseEventParam> _parser = new MessageParser<ProClimbTowerChooseEventParam>(() => new ProClimbTowerChooseEventParam());

	private UnknownFieldSet _unknownFields;

	public const int OptionIndexFieldNumber = 1;

	private int OptionIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<ProClimbTowerChooseEventParam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ClimbTowerReflection.Descriptor.MessageTypes.get_Item(14);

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
	public ProClimbTowerChooseEventParam()
	{
	}

	[DebuggerNonUserCode]
	public ProClimbTowerChooseEventParam(ProClimbTowerChooseEventParam _1)
		: this()
	{
		OptionIndex_ = _1.OptionIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProClimbTowerChooseEventParam Clone()
	{
		return new ProClimbTowerChooseEventParam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProClimbTowerChooseEventParam);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProClimbTowerChooseEventParam _1)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProClimbTowerChooseEventParam _1)
	{
		if (_1 != null)
		{
			if (_1.OptionIndex != 0)
			{
				OptionIndex = _1.OptionIndex;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				OptionIndex = _1.ReadInt32();
			}
		}
	}
}
