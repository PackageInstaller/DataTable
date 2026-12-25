using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProChasmInfo : IMessage<ProChasmInfo>, IMessage, IEquatable<ProChasmInfo>, IDeepCloneable<ProChasmInfo>
{
	private static readonly MessageParser<ProChasmInfo> _parser = new MessageParser<ProChasmInfo>(() => new ProChasmInfo());

	private UnknownFieldSet _unknownFields;

	public const int ChasmIdFieldNumber = 1;

	private int ChasmId_;

	public const int CurrentPointFieldNumber = 2;

	private long CurrentPoint_;

	public const int NodesFieldNumber = 3;

	private static readonly FieldCodec<ProChasmNodeInfo> _repeated_Nodes_codec = FieldCodec.ForMessage(26u, ProChasmNodeInfo.Parser);

	private readonly RepeatedField<ProChasmNodeInfo> Nodes_ = new RepeatedField<ProChasmNodeInfo>();

	public const int StartTimeFieldNumber = 4;

	private long StartTime_;

	public const int EndTimeFieldNumber = 5;

	private long EndTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProChasmInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GlobalEventReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ChasmId
	{
		get
		{
			return ChasmId_;
		}
		set
		{
			ChasmId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long CurrentPoint
	{
		get
		{
			return CurrentPoint_;
		}
		set
		{
			CurrentPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProChasmNodeInfo> Nodes => Nodes_;

	[DebuggerNonUserCode]
	public long StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProChasmInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProChasmInfo(ProChasmInfo p1)
		: this()
	{
		ChasmId_ = p1.ChasmId_;
		CurrentPoint_ = p1.CurrentPoint_;
		Nodes_ = p1.Nodes_.Clone();
		StartTime_ = p1.StartTime_;
		EndTime_ = p1.EndTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProChasmInfo Clone()
	{
		return new ProChasmInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProChasmInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProChasmInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ChasmId != p1.ChasmId)
		{
			return false;
		}
		if (CurrentPoint != p1.CurrentPoint)
		{
			return false;
		}
		if (!Nodes_.Equals(p1.Nodes_))
		{
			return false;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		if (EndTime != p1.EndTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ChasmId != 0)
		{
			num ^= ChasmId.GetHashCode();
		}
		if (CurrentPoint != 0L)
		{
			num ^= CurrentPoint.GetHashCode();
		}
		num ^= Nodes_.GetHashCode();
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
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
		if (ChasmId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ChasmId);
		}
		if (CurrentPoint != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(CurrentPoint);
		}
		Nodes_.WriteTo(p1, _repeated_Nodes_codec);
		if (StartTime != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			p1.WriteRawTag(40);
			p1.WriteInt64(EndTime);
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
		if (ChasmId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChasmId);
		}
		if (CurrentPoint != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CurrentPoint);
		}
		num += Nodes_.CalculateSize(_repeated_Nodes_codec);
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProChasmInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ChasmId != 0)
			{
				ChasmId = p1.ChasmId;
			}
			if (p1.CurrentPoint != 0L)
			{
				CurrentPoint = p1.CurrentPoint;
			}
			Nodes_.Add(p1.Nodes_);
			if (p1.StartTime != 0L)
			{
				StartTime = p1.StartTime;
			}
			if (p1.EndTime != 0L)
			{
				EndTime = p1.EndTime;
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
				ChasmId = p1.ReadInt32();
				break;
			case 16u:
				CurrentPoint = p1.ReadInt64();
				break;
			case 26u:
				Nodes_.AddEntriesFrom(p1, _repeated_Nodes_codec);
				break;
			case 32u:
				StartTime = p1.ReadInt64();
				break;
			case 40u:
				EndTime = p1.ReadInt64();
				break;
			}
		}
	}
}
