using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProOperationalActivityEmbedMission : IMessage<ProOperationalActivityEmbedMission>, IMessage, IEquatable<ProOperationalActivityEmbedMission>, IDeepCloneable<ProOperationalActivityEmbedMission>
{
	private static readonly MessageParser<ProOperationalActivityEmbedMission> _parser = new MessageParser<ProOperationalActivityEmbedMission>(() => new ProOperationalActivityEmbedMission());

	private UnknownFieldSet _unknownFields;

	public const int ProgressFieldNumber = 1;

	private int Progress_;

	public const int StatusFieldNumber = 2;

	private int Status_;

	[DebuggerNonUserCode]
	public static MessageParser<ProOperationalActivityEmbedMission> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(146);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Progress
	{
		get
		{
			return Progress_;
		}
		set
		{
			Progress_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Status
	{
		get
		{
			return Status_;
		}
		set
		{
			Status_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProOperationalActivityEmbedMission()
	{
	}

	[DebuggerNonUserCode]
	public ProOperationalActivityEmbedMission(ProOperationalActivityEmbedMission p1)
		: this()
	{
		Progress_ = p1.Progress_;
		Status_ = p1.Status_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProOperationalActivityEmbedMission Clone()
	{
		return new ProOperationalActivityEmbedMission(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProOperationalActivityEmbedMission);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProOperationalActivityEmbedMission p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Progress != p1.Progress)
		{
			return false;
		}
		if (Status != p1.Status)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Progress != 0)
		{
			num ^= Progress.GetHashCode();
		}
		if (Status != 0)
		{
			num ^= Status.GetHashCode();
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
		if (Progress != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Progress);
		}
		if (Status != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Status);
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
		if (Progress != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Progress);
		}
		if (Status != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Status);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProOperationalActivityEmbedMission p1)
	{
		if (p1 != null)
		{
			if (p1.Progress != 0)
			{
				Progress = p1.Progress;
			}
			if (p1.Status != 0)
			{
				Status = p1.Status;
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
				Progress = p1.ReadInt32();
				break;
			case 16u:
				Status = p1.ReadInt32();
				break;
			}
		}
	}
}
