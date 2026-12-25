using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProEightDiagramFightRecord : IMessage<ProEightDiagramFightRecord>, IMessage, IEquatable<ProEightDiagramFightRecord>, IDeepCloneable<ProEightDiagramFightRecord>
{
	private static readonly MessageParser<ProEightDiagramFightRecord> _parser = new MessageParser<ProEightDiagramFightRecord>(() => new ProEightDiagramFightRecord());

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int LevelId_;

	public const int UsedAssistIdFieldNumber = 2;

	private int UsedAssistId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProEightDiagramFightRecord> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(83);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UsedAssistId
	{
		get
		{
			return UsedAssistId_;
		}
		set
		{
			UsedAssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProEightDiagramFightRecord()
	{
	}

	[DebuggerNonUserCode]
	public ProEightDiagramFightRecord(ProEightDiagramFightRecord p1)
		: this()
	{
		LevelId_ = p1.LevelId_;
		UsedAssistId_ = p1.UsedAssistId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProEightDiagramFightRecord Clone()
	{
		return new ProEightDiagramFightRecord(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProEightDiagramFightRecord);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProEightDiagramFightRecord p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (UsedAssistId != p1.UsedAssistId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (UsedAssistId != 0)
		{
			num ^= UsedAssistId.GetHashCode();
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
		if (LevelId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LevelId);
		}
		if (UsedAssistId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(UsedAssistId);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (UsedAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UsedAssistId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProEightDiagramFightRecord p1)
	{
		if (p1 != null)
		{
			if (p1.LevelId != 0)
			{
				LevelId = p1.LevelId;
			}
			if (p1.UsedAssistId != 0)
			{
				UsedAssistId = p1.UsedAssistId;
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
				LevelId = p1.ReadInt32();
				break;
			case 16u:
				UsedAssistId = p1.ReadInt32();
				break;
			}
		}
	}
}
