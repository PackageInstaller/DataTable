using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateLevelInfo : IMessage<ProTearlessGateLevelInfo>, IMessage, IEquatable<ProTearlessGateLevelInfo>, IDeepCloneable<ProTearlessGateLevelInfo>
{
	private static readonly MessageParser<ProTearlessGateLevelInfo> _parser = new MessageParser<ProTearlessGateLevelInfo>(() => new ProTearlessGateLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelConfIdFieldNumber = 1;

	private int LevelConfId_;

	public const int LevelGenConfIdFieldNumber = 2;

	private int LevelGenConfId_;

	public const int GridsFieldNumber = 3;

	private static readonly FieldCodec<ProTearlessGateGridInfo> _repeated_Grids_codec = FieldCodec.ForMessage(26u, ProTearlessGateGridInfo.Parser);

	private readonly RepeatedField<ProTearlessGateGridInfo> Grids_ = new RepeatedField<ProTearlessGateGridInfo>();

	public const int BufIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_BufIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> BufIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LevelConfId
	{
		get
		{
			return LevelConfId_;
		}
		set
		{
			LevelConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelGenConfId
	{
		get
		{
			return LevelGenConfId_;
		}
		set
		{
			LevelGenConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProTearlessGateGridInfo> Grids => Grids_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BufIds => BufIds_;

	[DebuggerNonUserCode]
	public ProTearlessGateLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateLevelInfo(ProTearlessGateLevelInfo p1)
		: this()
	{
		LevelConfId_ = p1.LevelConfId_;
		LevelGenConfId_ = p1.LevelGenConfId_;
		Grids_ = p1.Grids_.Clone();
		BufIds_ = p1.BufIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateLevelInfo Clone()
	{
		return new ProTearlessGateLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTearlessGateLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LevelConfId != p1.LevelConfId)
		{
			return false;
		}
		if (LevelGenConfId != p1.LevelGenConfId)
		{
			return false;
		}
		if (!Grids_.Equals(p1.Grids_))
		{
			return false;
		}
		if (!BufIds_.Equals(p1.BufIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelConfId != 0)
		{
			num ^= LevelConfId.GetHashCode();
		}
		if (LevelGenConfId != 0)
		{
			num ^= LevelGenConfId.GetHashCode();
		}
		num ^= Grids_.GetHashCode();
		num ^= BufIds_.GetHashCode();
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
		if (LevelConfId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LevelConfId);
		}
		if (LevelGenConfId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LevelGenConfId);
		}
		Grids_.WriteTo(p1, _repeated_Grids_codec);
		BufIds_.WriteTo(p1, _repeated_BufIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LevelConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelConfId);
		}
		if (LevelGenConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelGenConfId);
		}
		num += Grids_.CalculateSize(_repeated_Grids_codec);
		num += BufIds_.CalculateSize(_repeated_BufIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.LevelConfId != 0)
			{
				LevelConfId = p1.LevelConfId;
			}
			if (p1.LevelGenConfId != 0)
			{
				LevelGenConfId = p1.LevelGenConfId;
			}
			Grids_.Add(p1.Grids_);
			BufIds_.Add(p1.BufIds_);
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
				LevelConfId = p1.ReadInt32();
				break;
			case 16u:
				LevelGenConfId = p1.ReadInt32();
				break;
			case 26u:
				Grids_.AddEntriesFrom(p1, _repeated_Grids_codec);
				break;
			case 32u:
			case 34u:
				BufIds_.AddEntriesFrom(p1, _repeated_BufIds_codec);
				break;
			}
		}
	}
}
