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
	public ProChasmInfo(ProChasmInfo _1)
		: this()
	{
		ChasmId_ = _1.ChasmId_;
		CurrentPoint_ = _1.CurrentPoint_;
		Nodes_ = _1.Nodes_.Clone();
		StartTime_ = _1.StartTime_;
		EndTime_ = _1.EndTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProChasmInfo Clone()
	{
		return new ProChasmInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProChasmInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProChasmInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ChasmId != _1.ChasmId)
		{
			return false;
		}
		if (CurrentPoint != _1.CurrentPoint)
		{
			return false;
		}
		if (!Nodes_.Equals(_1.Nodes_))
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (EndTime != _1.EndTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ChasmId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ChasmId);
		}
		if (CurrentPoint != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(CurrentPoint);
		}
		Nodes_.WriteTo(_1, _repeated_Nodes_codec);
		if (StartTime != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			_1.WriteRawTag(40);
			_1.WriteInt64(EndTime);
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
	public void MergeFrom(ProChasmInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ChasmId != 0)
			{
				ChasmId = _1.ChasmId;
			}
			if (_1.CurrentPoint != 0L)
			{
				CurrentPoint = _1.CurrentPoint;
			}
			Nodes_.Add(_1.Nodes_);
			if (_1.StartTime != 0L)
			{
				StartTime = _1.StartTime;
			}
			if (_1.EndTime != 0L)
			{
				EndTime = _1.EndTime;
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
				ChasmId = _1.ReadInt32();
				break;
			case 16u:
				CurrentPoint = _1.ReadInt64();
				break;
			case 26u:
				Nodes_.AddEntriesFrom(_1, _repeated_Nodes_codec);
				break;
			case 32u:
				StartTime = _1.ReadInt64();
				break;
			case 40u:
				EndTime = _1.ReadInt64();
				break;
			}
		}
	}
}
