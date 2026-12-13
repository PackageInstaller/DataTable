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
	public ProTaiWuXiShuaiMasterNodeState(ProTaiWuXiShuaiMasterNodeState _1)
		: this()
	{
		MasterNodeId_ = _1.MasterNodeId_;
		Passed_ = _1.Passed_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiMasterNodeState Clone()
	{
		return new ProTaiWuXiShuaiMasterNodeState(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTaiWuXiShuaiMasterNodeState);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTaiWuXiShuaiMasterNodeState _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (MasterNodeId != _1.MasterNodeId)
		{
			return false;
		}
		if (Passed != _1.Passed)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (MasterNodeId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(MasterNodeId);
		}
		if (Passed)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(Passed);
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
	public void MergeFrom(ProTaiWuXiShuaiMasterNodeState _1)
	{
		if (_1 != null)
		{
			if (_1.MasterNodeId != 0)
			{
				MasterNodeId = _1.MasterNodeId;
			}
			if (_1.Passed)
			{
				Passed = _1.Passed;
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
				MasterNodeId = _1.ReadInt32();
				break;
			case 16u:
				Passed = _1.ReadBool();
				break;
			}
		}
	}
}
