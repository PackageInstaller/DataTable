using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTaiWuXiShuaiMasterNodeState : IMessage<ProTaiWuXiShuaiMasterNodeState>, IMessage, IEquatable<ProTaiWuXiShuaiMasterNodeState>, IDeepCloneable<ProTaiWuXiShuaiMasterNodeState>
{
	private static readonly MessageParser<ProTaiWuXiShuaiMasterNodeState> _parser = new MessageParser<ProTaiWuXiShuaiMasterNodeState>(() => new ProTaiWuXiShuaiMasterNodeState());

	private UnknownFieldSet _unknownFields;

	public const int MasterNodeIdFieldNumber = 1;

	private int MasterNodeId_;

	public const int PassedFieldNumber = 2;

	private bool Passed_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTaiWuXiShuaiMasterNodeState> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MasterNodeId
	{
		get
		{
			return MasterNodeId_;
		}
		set
		{
			MasterNodeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Passed
	{
		get
		{
			return Passed_;
		}
		set
		{
			Passed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiMasterNodeState()
	{
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiMasterNodeState(ProTaiWuXiShuaiMasterNodeState p1)
		: this()
	{
		MasterNodeId_ = p1.MasterNodeId_;
		Passed_ = p1.Passed_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiMasterNodeState Clone()
	{
		return new ProTaiWuXiShuaiMasterNodeState(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTaiWuXiShuaiMasterNodeState);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTaiWuXiShuaiMasterNodeState p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (MasterNodeId != p1.MasterNodeId)
		{
			return false;
		}
		if (Passed != p1.Passed)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MasterNodeId != 0)
		{
			num ^= MasterNodeId.GetHashCode();
		}
		if (Passed)
		{
			num ^= Passed.GetHashCode();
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
		if (MasterNodeId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(MasterNodeId);
		}
		if (Passed)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(Passed);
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
		if (MasterNodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MasterNodeId);
		}
		if (Passed)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTaiWuXiShuaiMasterNodeState p1)
	{
		if (p1 != null)
		{
			if (p1.MasterNodeId != 0)
			{
				MasterNodeId = p1.MasterNodeId;
			}
			if (p1.Passed)
			{
				Passed = p1.Passed;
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
				MasterNodeId = p1.ReadInt32();
				break;
			case 16u:
				Passed = p1.ReadBool();
				break;
			}
		}
	}
}
