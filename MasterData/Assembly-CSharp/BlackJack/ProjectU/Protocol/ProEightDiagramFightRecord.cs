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
	public ProEightDiagramFightRecord(ProEightDiagramFightRecord _1)
		: this()
	{
		LevelId_ = _1.LevelId_;
		UsedAssistId_ = _1.UsedAssistId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProEightDiagramFightRecord Clone()
	{
		return new ProEightDiagramFightRecord(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProEightDiagramFightRecord);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProEightDiagramFightRecord _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (UsedAssistId != _1.UsedAssistId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (LevelId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(LevelId);
		}
		if (UsedAssistId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(UsedAssistId);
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
	public void MergeFrom(ProEightDiagramFightRecord _1)
	{
		if (_1 != null)
		{
			if (_1.LevelId != 0)
			{
				LevelId = _1.LevelId;
			}
			if (_1.UsedAssistId != 0)
			{
				UsedAssistId = _1.UsedAssistId;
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
				LevelId = _1.ReadInt32();
				break;
			case 16u:
				UsedAssistId = _1.ReadInt32();
				break;
			}
		}
	}
}
