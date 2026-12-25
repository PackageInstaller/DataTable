using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMajorBattleFieldTeamBattleInfo : IMessage<ProMajorBattleFieldTeamBattleInfo>, IMessage, IEquatable<ProMajorBattleFieldTeamBattleInfo>, IDeepCloneable<ProMajorBattleFieldTeamBattleInfo>
{
	private static readonly MessageParser<ProMajorBattleFieldTeamBattleInfo> _parser = new MessageParser<ProMajorBattleFieldTeamBattleInfo>(() => new ProMajorBattleFieldTeamBattleInfo());

	private UnknownFieldSet _unknownFields;

	public const int FromGridIdFieldNumber = 1;

	private int FromGridId_;

	public const int TargetGridIdFieldNumber = 2;

	private int TargetGridId_;

	public const int PathGridIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_PathGridIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> PathGridIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProMajorBattleFieldTeamBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MajorBattleFieldReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int FromGridId
	{
		get
		{
			return FromGridId_;
		}
		set
		{
			FromGridId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TargetGridId
	{
		get
		{
			return TargetGridId_;
		}
		set
		{
			TargetGridId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> PathGridIds => PathGridIds_;

	[DebuggerNonUserCode]
	public ProMajorBattleFieldTeamBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProMajorBattleFieldTeamBattleInfo(ProMajorBattleFieldTeamBattleInfo p1)
		: this()
	{
		FromGridId_ = p1.FromGridId_;
		TargetGridId_ = p1.TargetGridId_;
		PathGridIds_ = p1.PathGridIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMajorBattleFieldTeamBattleInfo Clone()
	{
		return new ProMajorBattleFieldTeamBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProMajorBattleFieldTeamBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMajorBattleFieldTeamBattleInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (FromGridId != p1.FromGridId)
		{
			return false;
		}
		if (TargetGridId != p1.TargetGridId)
		{
			return false;
		}
		if (!PathGridIds_.Equals(p1.PathGridIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FromGridId != 0)
		{
			num ^= FromGridId.GetHashCode();
		}
		if (TargetGridId != 0)
		{
			num ^= TargetGridId.GetHashCode();
		}
		num ^= PathGridIds_.GetHashCode();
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
		if (FromGridId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(FromGridId);
		}
		if (TargetGridId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TargetGridId);
		}
		PathGridIds_.WriteTo(p1, _repeated_PathGridIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FromGridId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FromGridId);
		}
		if (TargetGridId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetGridId);
		}
		num += PathGridIds_.CalculateSize(_repeated_PathGridIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProMajorBattleFieldTeamBattleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.FromGridId != 0)
			{
				FromGridId = p1.FromGridId;
			}
			if (p1.TargetGridId != 0)
			{
				TargetGridId = p1.TargetGridId;
			}
			PathGridIds_.Add(p1.PathGridIds_);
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
				FromGridId = p1.ReadInt32();
				break;
			case 16u:
				TargetGridId = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				PathGridIds_.AddEntriesFrom(p1, _repeated_PathGridIds_codec);
				break;
			}
		}
	}
}
