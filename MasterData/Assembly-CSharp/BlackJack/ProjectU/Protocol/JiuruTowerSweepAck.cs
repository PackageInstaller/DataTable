using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class JiuruTowerSweepAck : IMessage<JiuruTowerSweepAck>, IMessage, IEquatable<JiuruTowerSweepAck>, IDeepCloneable<JiuruTowerSweepAck>
{
	private static readonly MessageParser<JiuruTowerSweepAck> _parser = new MessageParser<JiuruTowerSweepAck>(() => new JiuruTowerSweepAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TowerTypeFieldNumber = 2;

	private int TowerType_;

	public const int MaterialIdxFieldNumber = 3;

	private int MaterialIdx_;

	public const int CompletedRewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_CompletedRewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> CompletedRewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<JiuruTowerSweepAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => JiuruTowerReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TowerType
	{
		get
		{
			return TowerType_;
		}
		set
		{
			TowerType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaterialIdx
	{
		get
		{
			return MaterialIdx_;
		}
		set
		{
			MaterialIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> CompletedRewards => CompletedRewards_;

	[DebuggerNonUserCode]
	public JiuruTowerSweepAck()
	{
	}

	[DebuggerNonUserCode]
	public JiuruTowerSweepAck(JiuruTowerSweepAck p1)
		: this()
	{
		Result_ = p1.Result_;
		TowerType_ = p1.TowerType_;
		MaterialIdx_ = p1.MaterialIdx_;
		CompletedRewards_ = p1.CompletedRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JiuruTowerSweepAck Clone()
	{
		return new JiuruTowerSweepAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as JiuruTowerSweepAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(JiuruTowerSweepAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (TowerType != p1.TowerType)
		{
			return false;
		}
		if (MaterialIdx != p1.MaterialIdx)
		{
			return false;
		}
		if (!CompletedRewards_.Equals(p1.CompletedRewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (TowerType != 0)
		{
			num ^= TowerType.GetHashCode();
		}
		if (MaterialIdx != 0)
		{
			num ^= MaterialIdx.GetHashCode();
		}
		num ^= CompletedRewards_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (TowerType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TowerType);
		}
		if (MaterialIdx != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MaterialIdx);
		}
		CompletedRewards_.WriteTo(p1, _repeated_CompletedRewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (TowerType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TowerType);
		}
		if (MaterialIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaterialIdx);
		}
		num += CompletedRewards_.CalculateSize(_repeated_CompletedRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JiuruTowerSweepAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.TowerType != 0)
			{
				TowerType = p1.TowerType;
			}
			if (p1.MaterialIdx != 0)
			{
				MaterialIdx = p1.MaterialIdx;
			}
			CompletedRewards_.Add(p1.CompletedRewards_);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				TowerType = p1.ReadInt32();
				break;
			case 24u:
				MaterialIdx = p1.ReadInt32();
				break;
			case 34u:
				CompletedRewards_.AddEntriesFrom(p1, _repeated_CompletedRewards_codec);
				break;
			}
		}
	}
}
