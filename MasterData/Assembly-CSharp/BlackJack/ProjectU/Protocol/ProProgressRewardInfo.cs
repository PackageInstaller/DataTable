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
	public ProProgressRewardInfo(ProProgressRewardInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		ReceivedProgressList_ = _1.ReceivedProgressList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProProgressRewardInfo Clone()
	{
		return new ProProgressRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProProgressRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProProgressRewardInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (!ReceivedProgressList_.Equals(_1.ReceivedProgressList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		ReceivedProgressList_.WriteTo(_1, _repeated_ReceivedProgressList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProProgressRewardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			ReceivedProgressList_.Add(_1.ReceivedProgressList_);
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
				Id = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				ReceivedProgressList_.AddEntriesFrom(_1, _repeated_ReceivedProgressList_codec);
				break;
			}
		}
	}
}
