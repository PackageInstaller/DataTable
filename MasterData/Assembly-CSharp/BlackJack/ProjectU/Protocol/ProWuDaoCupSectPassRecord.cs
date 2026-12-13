using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProWuDaoCupSectPassRecord : IMessage<ProWuDaoCupSectPassRecord>, IMessage, IEquatable<ProWuDaoCupSectPassRecord>, IDeepCloneable<ProWuDaoCupSectPassRecord>
{
	private static readonly MessageParser<ProWuDaoCupSectPassRecord> _parser = new MessageParser<ProWuDaoCupSectPassRecord>(() => new ProWuDaoCupSectPassRecord());

	private UnknownFieldSet _unknownFields;

	public const int SectIdFieldNumber = 1;

	private int SectId_;

	public const int DifficultyFieldNumber = 2;

	private int Difficulty_;

	public const int ProsperityLevelFieldNumber = 3;

	private int ProsperityLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<ProWuDaoCupSectPassRecord> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(104);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SectId
	{
		get
		{
			return SectId_;
		}
		set
		{
			SectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Difficulty
	{
		get
		{
			return Difficulty_;
		}
		set
		{
			Difficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ProsperityLevel
	{
		get
		{
			return ProsperityLevel_;
		}
		set
		{
			ProsperityLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProWuDaoCupSectPassRecord()
	{
	}

	[DebuggerNonUserCode]
	public ProWuDaoCupSectPassRecord(ProWuDaoCupSectPassRecord _1)
		: this()
	{
		SectId_ = _1.SectId_;
		Difficulty_ = _1.Difficulty_;
		ProsperityLevel_ = _1.ProsperityLevel_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWuDaoCupSectPassRecord Clone()
	{
		return new ProWuDaoCupSectPassRecord(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProWuDaoCupSectPassRecord);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWuDaoCupSectPassRecord _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SectId != _1.SectId)
		{
			return false;
		}
		if (Difficulty != _1.Difficulty)
		{
			return false;
		}
		if (ProsperityLevel != _1.ProsperityLevel)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SectId != 0)
		{
			num ^= SectId.GetHashCode();
		}
		if (Difficulty != 0)
		{
			num ^= Difficulty.GetHashCode();
		}
		if (ProsperityLevel != 0)
		{
			num ^= ProsperityLevel.GetHashCode();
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
		if (SectId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SectId);
		}
		if (Difficulty != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Difficulty);
		}
		if (ProsperityLevel != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ProsperityLevel);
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
		if (SectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SectId);
		}
		if (Difficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Difficulty);
		}
		if (ProsperityLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ProsperityLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProWuDaoCupSectPassRecord _1)
	{
		if (_1 != null)
		{
			if (_1.SectId != 0)
			{
				SectId = _1.SectId;
			}
			if (_1.Difficulty != 0)
			{
				Difficulty = _1.Difficulty;
			}
			if (_1.ProsperityLevel != 0)
			{
				ProsperityLevel = _1.ProsperityLevel;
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
				SectId = _1.ReadInt32();
				break;
			case 16u:
				Difficulty = _1.ReadInt32();
				break;
			case 24u:
				ProsperityLevel = _1.ReadInt32();
				break;
			}
		}
	}
}
