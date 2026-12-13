using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSimulationGameHallTechInfo : IMessage<ProSimulationGameHallTechInfo>, IMessage, IEquatable<ProSimulationGameHallTechInfo>, IDeepCloneable<ProSimulationGameHallTechInfo>
{
	private static readonly MessageParser<ProSimulationGameHallTechInfo> _parser = new MessageParser<ProSimulationGameHallTechInfo>(() => new ProSimulationGameHallTechInfo());

	private UnknownFieldSet _unknownFields;

	public const int TechIdFieldNumber = 1;

	private int TechId_;

	public const int CurTechFieldNumber = 2;

	private int CurTech_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSimulationGameHallTechInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SimulationGameReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TechId
	{
		get
		{
			return TechId_;
		}
		set
		{
			TechId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurTech
	{
		get
		{
			return CurTech_;
		}
		set
		{
			CurTech_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSimulationGameHallTechInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSimulationGameHallTechInfo(ProSimulationGameHallTechInfo _1)
		: this()
	{
		TechId_ = _1.TechId_;
		CurTech_ = _1.CurTech_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSimulationGameHallTechInfo Clone()
	{
		return new ProSimulationGameHallTechInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSimulationGameHallTechInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSimulationGameHallTechInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TechId != _1.TechId)
		{
			return false;
		}
		if (CurTech != _1.CurTech)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TechId != 0)
		{
			num ^= TechId.GetHashCode();
		}
		if (CurTech != 0)
		{
			num ^= CurTech.GetHashCode();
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
		if (TechId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TechId);
		}
		if (CurTech != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CurTech);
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
		if (TechId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TechId);
		}
		if (CurTech != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurTech);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSimulationGameHallTechInfo _1)
	{
		if (_1 != null)
		{
			if (_1.TechId != 0)
			{
				TechId = _1.TechId;
			}
			if (_1.CurTech != 0)
			{
				CurTech = _1.CurTech;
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
				TechId = _1.ReadInt32();
				break;
			case 16u:
				CurTech = _1.ReadInt32();
				break;
			}
		}
	}
}
