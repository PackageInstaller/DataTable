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
	public ProWuDaoCupSectPassRecord(ProWuDaoCupSectPassRecord p1)
		: this()
	{
		SectId_ = p1.SectId_;
		Difficulty_ = p1.Difficulty_;
		ProsperityLevel_ = p1.ProsperityLevel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWuDaoCupSectPassRecord Clone()
	{
		return new ProWuDaoCupSectPassRecord(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProWuDaoCupSectPassRecord);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWuDaoCupSectPassRecord p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SectId != p1.SectId)
		{
			return false;
		}
		if (Difficulty != p1.Difficulty)
		{
			return false;
		}
		if (ProsperityLevel != p1.ProsperityLevel)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (SectId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SectId);
		}
		if (Difficulty != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Difficulty);
		}
		if (ProsperityLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ProsperityLevel);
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
	public void MergeFrom(ProWuDaoCupSectPassRecord p1)
	{
		if (p1 != null)
		{
			if (p1.SectId != 0)
			{
				SectId = p1.SectId;
			}
			if (p1.Difficulty != 0)
			{
				Difficulty = p1.Difficulty;
			}
			if (p1.ProsperityLevel != 0)
			{
				ProsperityLevel = p1.ProsperityLevel;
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
				SectId = p1.ReadInt32();
				break;
			case 16u:
				Difficulty = p1.ReadInt32();
				break;
			case 24u:
				ProsperityLevel = p1.ReadInt32();
				break;
			}
		}
	}
}
