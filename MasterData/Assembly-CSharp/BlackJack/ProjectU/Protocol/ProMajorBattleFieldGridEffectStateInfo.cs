using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMajorBattleFieldGridEffectStateInfo : IMessage<ProMajorBattleFieldGridEffectStateInfo>, IMessage, IEquatable<ProMajorBattleFieldGridEffectStateInfo>, IDeepCloneable<ProMajorBattleFieldGridEffectStateInfo>
{
	private static readonly MessageParser<ProMajorBattleFieldGridEffectStateInfo> _parser = new MessageParser<ProMajorBattleFieldGridEffectStateInfo>(() => new ProMajorBattleFieldGridEffectStateInfo());

	private UnknownFieldSet _unknownFields;

	public const int SourceGridIdFieldNumber = 1;

	private int SourceGridId_;

	public const int GridEffectConfIdFieldNumber = 2;

	private int GridEffectConfId_;

	public const int ActivationOrderFieldNumber = 3;

	private long ActivationOrder_;

	[DebuggerNonUserCode]
	public static MessageParser<ProMajorBattleFieldGridEffectStateInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MajorBattleFieldReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SourceGridId
	{
		get
		{
			return SourceGridId_;
		}
		set
		{
			SourceGridId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GridEffectConfId
	{
		get
		{
			return GridEffectConfId_;
		}
		set
		{
			GridEffectConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ActivationOrder
	{
		get
		{
			return ActivationOrder_;
		}
		set
		{
			ActivationOrder_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProMajorBattleFieldGridEffectStateInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProMajorBattleFieldGridEffectStateInfo(ProMajorBattleFieldGridEffectStateInfo p1)
		: this()
	{
		SourceGridId_ = p1.SourceGridId_;
		GridEffectConfId_ = p1.GridEffectConfId_;
		ActivationOrder_ = p1.ActivationOrder_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMajorBattleFieldGridEffectStateInfo Clone()
	{
		return new ProMajorBattleFieldGridEffectStateInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProMajorBattleFieldGridEffectStateInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMajorBattleFieldGridEffectStateInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SourceGridId != p1.SourceGridId)
		{
			return false;
		}
		if (GridEffectConfId != p1.GridEffectConfId)
		{
			return false;
		}
		if (ActivationOrder != p1.ActivationOrder)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SourceGridId != 0)
		{
			num ^= SourceGridId.GetHashCode();
		}
		if (GridEffectConfId != 0)
		{
			num ^= GridEffectConfId.GetHashCode();
		}
		if (ActivationOrder != 0L)
		{
			num ^= ActivationOrder.GetHashCode();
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
		if (SourceGridId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SourceGridId);
		}
		if (GridEffectConfId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(GridEffectConfId);
		}
		if (ActivationOrder != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(ActivationOrder);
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
		if (SourceGridId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SourceGridId);
		}
		if (GridEffectConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridEffectConfId);
		}
		if (ActivationOrder != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ActivationOrder);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProMajorBattleFieldGridEffectStateInfo p1)
	{
		if (p1 != null)
		{
			if (p1.SourceGridId != 0)
			{
				SourceGridId = p1.SourceGridId;
			}
			if (p1.GridEffectConfId != 0)
			{
				GridEffectConfId = p1.GridEffectConfId;
			}
			if (p1.ActivationOrder != 0L)
			{
				ActivationOrder = p1.ActivationOrder;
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
				SourceGridId = p1.ReadInt32();
				break;
			case 16u:
				GridEffectConfId = p1.ReadInt32();
				break;
			case 24u:
				ActivationOrder = p1.ReadInt64();
				break;
			}
		}
	}
}
