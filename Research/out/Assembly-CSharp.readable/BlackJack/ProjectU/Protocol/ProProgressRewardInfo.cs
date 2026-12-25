using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProProgressRewardInfo : IMessage<ProProgressRewardInfo>, IMessage, IEquatable<ProProgressRewardInfo>, IDeepCloneable<ProProgressRewardInfo>
{
	private static readonly MessageParser<ProProgressRewardInfo> _parser = new MessageParser<ProProgressRewardInfo>(() => new ProProgressRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int ReceivedProgressListFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_ReceivedProgressList_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> ReceivedProgressList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProProgressRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(336);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ReceivedProgressList => ReceivedProgressList_;

	[DebuggerNonUserCode]
	public ProProgressRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProProgressRewardInfo(ProProgressRewardInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		ReceivedProgressList_ = p1.ReceivedProgressList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProProgressRewardInfo Clone()
	{
		return new ProProgressRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProProgressRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProProgressRewardInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (!ReceivedProgressList_.Equals(p1.ReceivedProgressList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		num ^= ReceivedProgressList_.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		ReceivedProgressList_.WriteTo(p1, _repeated_ReceivedProgressList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		num += ReceivedProgressList_.CalculateSize(_repeated_ReceivedProgressList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProProgressRewardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			ReceivedProgressList_.Add(p1.ReceivedProgressList_);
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
				Id = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				ReceivedProgressList_.AddEntriesFrom(p1, _repeated_ReceivedProgressList_codec);
				break;
			}
		}
	}
}
