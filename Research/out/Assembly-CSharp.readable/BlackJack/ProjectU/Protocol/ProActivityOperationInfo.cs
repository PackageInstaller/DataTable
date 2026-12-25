using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProActivityOperationInfo : IMessage<ProActivityOperationInfo>, IMessage, IEquatable<ProActivityOperationInfo>, IDeepCloneable<ProActivityOperationInfo>
{
	private static readonly MessageParser<ProActivityOperationInfo> _parser = new MessageParser<ProActivityOperationInfo>(() => new ProActivityOperationInfo());

	private UnknownFieldSet _unknownFields;

	public const int OperationIdFieldNumber = 1;

	private int OperationId_;

	public const int CharInCampIdFieldNumber = 2;

	private int CharInCampId_;

	public const int SelectIndexFieldNumber = 3;

	private int SelectIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<ProActivityOperationInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityCampReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int OperationId
	{
		get
		{
			return OperationId_;
		}
		set
		{
			OperationId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharInCampId
	{
		get
		{
			return CharInCampId_;
		}
		set
		{
			CharInCampId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SelectIndex
	{
		get
		{
			return SelectIndex_;
		}
		set
		{
			SelectIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProActivityOperationInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProActivityOperationInfo(ProActivityOperationInfo p1)
		: this()
	{
		OperationId_ = p1.OperationId_;
		CharInCampId_ = p1.CharInCampId_;
		SelectIndex_ = p1.SelectIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProActivityOperationInfo Clone()
	{
		return new ProActivityOperationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProActivityOperationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProActivityOperationInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (OperationId != p1.OperationId)
		{
			return false;
		}
		if (CharInCampId != p1.CharInCampId)
		{
			return false;
		}
		if (SelectIndex != p1.SelectIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OperationId != 0)
		{
			num ^= OperationId.GetHashCode();
		}
		if (CharInCampId != 0)
		{
			num ^= CharInCampId.GetHashCode();
		}
		if (SelectIndex != 0)
		{
			num ^= SelectIndex.GetHashCode();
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
		if (OperationId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(OperationId);
		}
		if (CharInCampId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CharInCampId);
		}
		if (SelectIndex != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SelectIndex);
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
		if (OperationId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OperationId);
		}
		if (CharInCampId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharInCampId);
		}
		if (SelectIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProActivityOperationInfo p1)
	{
		if (p1 != null)
		{
			if (p1.OperationId != 0)
			{
				OperationId = p1.OperationId;
			}
			if (p1.CharInCampId != 0)
			{
				CharInCampId = p1.CharInCampId;
			}
			if (p1.SelectIndex != 0)
			{
				SelectIndex = p1.SelectIndex;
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
				OperationId = p1.ReadInt32();
				break;
			case 16u:
				CharInCampId = p1.ReadInt32();
				break;
			case 24u:
				SelectIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
