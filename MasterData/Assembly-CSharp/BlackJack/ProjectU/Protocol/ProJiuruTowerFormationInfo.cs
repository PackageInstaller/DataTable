using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProJiuruTowerFormationInfo : IMessage<ProJiuruTowerFormationInfo>, IMessage, IEquatable<ProJiuruTowerFormationInfo>, IDeepCloneable<ProJiuruTowerFormationInfo>
{
	private static readonly MessageParser<ProJiuruTowerFormationInfo> _parser = new MessageParser<ProJiuruTowerFormationInfo>(() => new ProJiuruTowerFormationInfo());

	private UnknownFieldSet _unknownFields;

	public const int SubLevelIdFieldNumber = 1;

	private int SubLevelId_;

	public const int FormationsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_Formations_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> Formations_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProJiuruTowerFormationInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(220);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SubLevelId
	{
		get
		{
			return SubLevelId_;
		}
		set
		{
			SubLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Formations => Formations_;

	[DebuggerNonUserCode]
	public ProJiuruTowerFormationInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProJiuruTowerFormationInfo(ProJiuruTowerFormationInfo p1)
		: this()
	{
		SubLevelId_ = p1.SubLevelId_;
		Formations_ = p1.Formations_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProJiuruTowerFormationInfo Clone()
	{
		return new ProJiuruTowerFormationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProJiuruTowerFormationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProJiuruTowerFormationInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SubLevelId != p1.SubLevelId)
		{
			return false;
		}
		if (!Formations_.Equals(p1.Formations_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SubLevelId != 0)
		{
			num ^= SubLevelId.GetHashCode();
		}
		num ^= Formations_.GetHashCode();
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
		if (SubLevelId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SubLevelId);
		}
		Formations_.WriteTo(p1, _repeated_Formations_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (SubLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubLevelId);
		}
		num += Formations_.CalculateSize(_repeated_Formations_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProJiuruTowerFormationInfo p1)
	{
		if (p1 != null)
		{
			if (p1.SubLevelId != 0)
			{
				SubLevelId = p1.SubLevelId;
			}
			Formations_.Add(p1.Formations_);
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
				SubLevelId = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				Formations_.AddEntriesFrom(p1, _repeated_Formations_codec);
				break;
			}
		}
	}
}
