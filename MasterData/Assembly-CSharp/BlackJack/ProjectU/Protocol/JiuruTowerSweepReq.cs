using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class JiuruTowerSweepReq : IMessage<JiuruTowerSweepReq>, IMessage, IEquatable<JiuruTowerSweepReq>, IDeepCloneable<JiuruTowerSweepReq>
{
	private static readonly MessageParser<JiuruTowerSweepReq> _parser = new MessageParser<JiuruTowerSweepReq>(() => new JiuruTowerSweepReq());

	private UnknownFieldSet _unknownFields;

	public const int TowerTypeFieldNumber = 1;

	private int TowerType_;

	public const int MaterialIdxFieldNumber = 2;

	private int MaterialIdx_;

	[DebuggerNonUserCode]
	public static MessageParser<JiuruTowerSweepReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => JiuruTowerReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public JiuruTowerSweepReq()
	{
	}

	[DebuggerNonUserCode]
	public JiuruTowerSweepReq(JiuruTowerSweepReq _1)
		: this()
	{
		TowerType_ = _1.TowerType_;
		MaterialIdx_ = _1.MaterialIdx_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JiuruTowerSweepReq Clone()
	{
		return new JiuruTowerSweepReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as JiuruTowerSweepReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(JiuruTowerSweepReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TowerType != _1.TowerType)
		{
			return false;
		}
		if (MaterialIdx != _1.MaterialIdx)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TowerType != 0)
		{
			num ^= TowerType.GetHashCode();
		}
		if (MaterialIdx != 0)
		{
			num ^= MaterialIdx.GetHashCode();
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
		if (TowerType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TowerType);
		}
		if (MaterialIdx != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(MaterialIdx);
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
		if (TowerType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TowerType);
		}
		if (MaterialIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaterialIdx);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JiuruTowerSweepReq _1)
	{
		if (_1 != null)
		{
			if (_1.TowerType != 0)
			{
				TowerType = _1.TowerType;
			}
			if (_1.MaterialIdx != 0)
			{
				MaterialIdx = _1.MaterialIdx;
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
				TowerType = _1.ReadInt32();
				break;
			case 16u:
				MaterialIdx = _1.ReadInt32();
				break;
			}
		}
	}
}
