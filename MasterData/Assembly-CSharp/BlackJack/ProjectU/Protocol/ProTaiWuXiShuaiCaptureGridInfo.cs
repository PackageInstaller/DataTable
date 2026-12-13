using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTaiWuXiShuaiCaptureGridInfo : IMessage<ProTaiWuXiShuaiCaptureGridInfo>, IMessage, IEquatable<ProTaiWuXiShuaiCaptureGridInfo>, IDeepCloneable<ProTaiWuXiShuaiCaptureGridInfo>
{
	private static readonly MessageParser<ProTaiWuXiShuaiCaptureGridInfo> _parser = new MessageParser<ProTaiWuXiShuaiCaptureGridInfo>(() => new ProTaiWuXiShuaiCaptureGridInfo());

	private UnknownFieldSet _unknownFields;

	public const int GridIndexFieldNumber = 1;

	private int GridIndex_;

	public const int CatchPointIdFieldNumber = 2;

	private int CatchPointId_;

	public const int IsKingGridFieldNumber = 3;

	private bool IsKingGrid_;

	public const int CricketInfoFieldNumber = 4;

	private ProTaiWuXiShuaiCricketInfo CricketInfo_;

	public const int ColorRevealedFieldNumber = 5;

	private bool ColorRevealed_;

	public const int BestRevealedFieldNumber = 6;

	private bool BestRevealed_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTaiWuXiShuaiCaptureGridInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int GridIndex
	{
		get
		{
			return GridIndex_;
		}
		set
		{
			GridIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CatchPointId
	{
		get
		{
			return CatchPointId_;
		}
		set
		{
			CatchPointId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsKingGrid
	{
		get
		{
			return IsKingGrid_;
		}
		set
		{
			IsKingGrid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiCricketInfo CricketInfo
	{
		get
		{
			return CricketInfo_;
		}
		set
		{
			CricketInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ColorRevealed
	{
		get
		{
			return ColorRevealed_;
		}
		set
		{
			ColorRevealed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool BestRevealed
	{
		get
		{
			return BestRevealed_;
		}
		set
		{
			BestRevealed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiCaptureGridInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiCaptureGridInfo(ProTaiWuXiShuaiCaptureGridInfo _1)
		: this()
	{
		GridIndex_ = _1.GridIndex_;
		CatchPointId_ = _1.CatchPointId_;
		IsKingGrid_ = _1.IsKingGrid_;
		CricketInfo_ = ((_1.CricketInfo_ != null) ? _1.CricketInfo_.Clone() : null);
		ColorRevealed_ = _1.ColorRevealed_;
		BestRevealed_ = _1.BestRevealed_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiCaptureGridInfo Clone()
	{
		return new ProTaiWuXiShuaiCaptureGridInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTaiWuXiShuaiCaptureGridInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTaiWuXiShuaiCaptureGridInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GridIndex != _1.GridIndex)
		{
			return false;
		}
		if (CatchPointId != _1.CatchPointId)
		{
			return false;
		}
		if (IsKingGrid != _1.IsKingGrid)
		{
			return false;
		}
		if (!object.Equals(CricketInfo, _1.CricketInfo))
		{
			return false;
		}
		if (ColorRevealed != _1.ColorRevealed)
		{
			return false;
		}
		if (BestRevealed != _1.BestRevealed)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GridIndex != 0)
		{
			num ^= GridIndex.GetHashCode();
		}
		if (CatchPointId != 0)
		{
			num ^= CatchPointId.GetHashCode();
		}
		if (IsKingGrid)
		{
			num ^= IsKingGrid.GetHashCode();
		}
		if (CricketInfo_ != null)
		{
			num ^= CricketInfo.GetHashCode();
		}
		if (ColorRevealed)
		{
			num ^= ColorRevealed.GetHashCode();
		}
		if (BestRevealed)
		{
			num ^= BestRevealed.GetHashCode();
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
		if (GridIndex != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(GridIndex);
		}
		if (CatchPointId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CatchPointId);
		}
		if (IsKingGrid)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsKingGrid);
		}
		if (CricketInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(CricketInfo);
		}
		if (ColorRevealed)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(ColorRevealed);
		}
		if (BestRevealed)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(BestRevealed);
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
		if (GridIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridIndex);
		}
		if (CatchPointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CatchPointId);
		}
		if (IsKingGrid)
		{
			num += 2;
		}
		if (CricketInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CricketInfo);
		}
		if (ColorRevealed)
		{
			num += 2;
		}
		if (BestRevealed)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTaiWuXiShuaiCaptureGridInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.GridIndex != 0)
		{
			GridIndex = _1.GridIndex;
		}
		if (_1.CatchPointId != 0)
		{
			CatchPointId = _1.CatchPointId;
		}
		if (_1.IsKingGrid)
		{
			IsKingGrid = _1.IsKingGrid;
		}
		if (_1.CricketInfo_ != null)
		{
			if (CricketInfo_ == null)
			{
				CricketInfo_ = new ProTaiWuXiShuaiCricketInfo();
			}
			CricketInfo.MergeFrom(_1.CricketInfo);
		}
		if (_1.ColorRevealed)
		{
			ColorRevealed = _1.ColorRevealed;
		}
		if (_1.BestRevealed)
		{
			BestRevealed = _1.BestRevealed;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				GridIndex = _1.ReadInt32();
				break;
			case 16u:
				CatchPointId = _1.ReadInt32();
				break;
			case 24u:
				IsKingGrid = _1.ReadBool();
				break;
			case 34u:
				if (CricketInfo_ == null)
				{
					CricketInfo_ = new ProTaiWuXiShuaiCricketInfo();
				}
				_1.ReadMessage(CricketInfo_);
				break;
			case 40u:
				ColorRevealed = _1.ReadBool();
				break;
			case 48u:
				BestRevealed = _1.ReadBool();
				break;
			}
		}
	}
}
