using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProDelegateMissionGuildCooperateInfo : IMessage<ProDelegateMissionGuildCooperateInfo>, IMessage, IEquatable<ProDelegateMissionGuildCooperateInfo>, IDeepCloneable<ProDelegateMissionGuildCooperateInfo>
{
	private static readonly MessageParser<ProDelegateMissionGuildCooperateInfo> _parser = new MessageParser<ProDelegateMissionGuildCooperateInfo>(() => new ProDelegateMissionGuildCooperateInfo());

	private UnknownFieldSet _unknownFields;

	public const int SeqFieldNumber = 1;

	private ulong Seq_;

	public const int CooperateAssistNameFieldNumber = 2;

	private string CooperateAssistName_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ProDelegateMissionGuildCooperateInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(95);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong Seq
	{
		get
		{
			return Seq_;
		}
		set
		{
			Seq_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string CooperateAssistName
	{
		get
		{
			return CooperateAssistName_;
		}
		set
		{
			CooperateAssistName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProDelegateMissionGuildCooperateInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProDelegateMissionGuildCooperateInfo(ProDelegateMissionGuildCooperateInfo p1)
		: this()
	{
		Seq_ = p1.Seq_;
		CooperateAssistName_ = p1.CooperateAssistName_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProDelegateMissionGuildCooperateInfo Clone()
	{
		return new ProDelegateMissionGuildCooperateInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProDelegateMissionGuildCooperateInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProDelegateMissionGuildCooperateInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Seq != p1.Seq)
		{
			return false;
		}
		if (CooperateAssistName != p1.CooperateAssistName)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Seq != 0L)
		{
			num ^= Seq.GetHashCode();
		}
		if (CooperateAssistName.Length != 0)
		{
			num ^= CooperateAssistName.GetHashCode();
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
		if (Seq != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(Seq);
		}
		if (CooperateAssistName.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(CooperateAssistName);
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
		if (Seq != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(Seq);
		}
		if (CooperateAssistName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CooperateAssistName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProDelegateMissionGuildCooperateInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Seq != 0L)
			{
				Seq = p1.Seq;
			}
			if (p1.CooperateAssistName.Length != 0)
			{
				CooperateAssistName = p1.CooperateAssistName;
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
				Seq = p1.ReadUInt64();
				break;
			case 18u:
				CooperateAssistName = p1.ReadString();
				break;
			}
		}
	}
}
