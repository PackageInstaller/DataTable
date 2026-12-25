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
	public JiuruTowerSweepReq(JiuruTowerSweepReq p1)
		: this()
	{
		TowerType_ = p1.TowerType_;
		MaterialIdx_ = p1.MaterialIdx_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JiuruTowerSweepReq Clone()
	{
		return new JiuruTowerSweepReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as JiuruTowerSweepReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(JiuruTowerSweepReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TowerType != p1.TowerType)
		{
			return false;
		}
		if (MaterialIdx != p1.MaterialIdx)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (TowerType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TowerType);
		}
		if (MaterialIdx != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MaterialIdx);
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
	public void MergeFrom(JiuruTowerSweepReq p1)
	{
		if (p1 != null)
		{
			if (p1.TowerType != 0)
			{
				TowerType = p1.TowerType;
			}
			if (p1.MaterialIdx != 0)
			{
				MaterialIdx = p1.MaterialIdx;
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
				TowerType = p1.ReadInt32();
				break;
			case 16u:
				MaterialIdx = p1.ReadInt32();
				break;
			}
		}
	}
}
