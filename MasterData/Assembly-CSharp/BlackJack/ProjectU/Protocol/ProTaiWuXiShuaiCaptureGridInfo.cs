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
	public ProTaiWuXiShuaiCaptureGridInfo(ProTaiWuXiShuaiCaptureGridInfo p1)
		: this()
	{
		GridIndex_ = p1.GridIndex_;
		CatchPointId_ = p1.CatchPointId_;
		IsKingGrid_ = p1.IsKingGrid_;
		CricketInfo_ = ((p1.CricketInfo_ != null) ? p1.CricketInfo_.Clone() : null);
		ColorRevealed_ = p1.ColorRevealed_;
		BestRevealed_ = p1.BestRevealed_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiCaptureGridInfo Clone()
	{
		return new ProTaiWuXiShuaiCaptureGridInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTaiWuXiShuaiCaptureGridInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTaiWuXiShuaiCaptureGridInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GridIndex != p1.GridIndex)
		{
			return false;
		}
		if (CatchPointId != p1.CatchPointId)
		{
			return false;
		}
		if (IsKingGrid != p1.IsKingGrid)
		{
			return false;
		}
		if (!object.Equals(CricketInfo, p1.CricketInfo))
		{
			return false;
		}
		if (ColorRevealed != p1.ColorRevealed)
		{
			return false;
		}
		if (BestRevealed != p1.BestRevealed)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (GridIndex != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(GridIndex);
		}
		if (CatchPointId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CatchPointId);
		}
		if (IsKingGrid)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsKingGrid);
		}
		if (CricketInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(CricketInfo);
		}
		if (ColorRevealed)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(ColorRevealed);
		}
		if (BestRevealed)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(BestRevealed);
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
	public void MergeFrom(ProTaiWuXiShuaiCaptureGridInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.GridIndex != 0)
		{
			GridIndex = p1.GridIndex;
		}
		if (p1.CatchPointId != 0)
		{
			CatchPointId = p1.CatchPointId;
		}
		if (p1.IsKingGrid)
		{
			IsKingGrid = p1.IsKingGrid;
		}
		if (p1.CricketInfo_ != null)
		{
			if (CricketInfo_ == null)
			{
				CricketInfo_ = new ProTaiWuXiShuaiCricketInfo();
			}
			CricketInfo.MergeFrom(p1.CricketInfo);
		}
		if (p1.ColorRevealed)
		{
			ColorRevealed = p1.ColorRevealed;
		}
		if (p1.BestRevealed)
		{
			BestRevealed = p1.BestRevealed;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				GridIndex = p1.ReadInt32();
				break;
			case 16u:
				CatchPointId = p1.ReadInt32();
				break;
			case 24u:
				IsKingGrid = p1.ReadBool();
				break;
			case 34u:
				if (CricketInfo_ == null)
				{
					CricketInfo_ = new ProTaiWuXiShuaiCricketInfo();
				}
				p1.ReadMessage(CricketInfo_);
				break;
			case 40u:
				ColorRevealed = p1.ReadBool();
				break;
			case 48u:
				BestRevealed = p1.ReadBool();
				break;
			}
		}
	}
}
