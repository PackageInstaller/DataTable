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
	public ProJiuruTowerFormationInfo(ProJiuruTowerFormationInfo _1)
		: this()
	{
		SubLevelId_ = _1.SubLevelId_;
		Formations_ = _1.Formations_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProJiuruTowerFormationInfo Clone()
	{
		return new ProJiuruTowerFormationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProJiuruTowerFormationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProJiuruTowerFormationInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SubLevelId != _1.SubLevelId)
		{
			return false;
		}
		if (!Formations_.Equals(_1.Formations_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (SubLevelId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SubLevelId);
		}
		Formations_.WriteTo(_1, _repeated_Formations_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProJiuruTowerFormationInfo _1)
	{
		if (_1 != null)
		{
			if (_1.SubLevelId != 0)
			{
				SubLevelId = _1.SubLevelId;
			}
			Formations_.Add(_1.Formations_);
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
				SubLevelId = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				Formations_.AddEntriesFrom(_1, _repeated_Formations_codec);
				break;
			}
		}
	}
}
