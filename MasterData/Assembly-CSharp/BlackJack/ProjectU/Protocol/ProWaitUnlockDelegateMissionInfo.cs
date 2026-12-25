using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProWaitUnlockDelegateMissionInfo : IMessage<ProWaitUnlockDelegateMissionInfo>, IMessage, IEquatable<ProWaitUnlockDelegateMissionInfo>, IDeepCloneable<ProWaitUnlockDelegateMissionInfo>
{
	private static readonly MessageParser<ProWaitUnlockDelegateMissionInfo> _parser = new MessageParser<ProWaitUnlockDelegateMissionInfo>(() => new ProWaitUnlockDelegateMissionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int UnlockCondProgressFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_UnlockCondProgress_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> UnlockCondProgress_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProWaitUnlockDelegateMissionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(93);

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
	public RepeatedField<int> UnlockCondProgress => UnlockCondProgress_;

	[DebuggerNonUserCode]
	public ProWaitUnlockDelegateMissionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProWaitUnlockDelegateMissionInfo(ProWaitUnlockDelegateMissionInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		UnlockCondProgress_ = p1.UnlockCondProgress_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWaitUnlockDelegateMissionInfo Clone()
	{
		return new ProWaitUnlockDelegateMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProWaitUnlockDelegateMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWaitUnlockDelegateMissionInfo p1)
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
		if (!UnlockCondProgress_.Equals(p1.UnlockCondProgress_))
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
		num ^= UnlockCondProgress_.GetHashCode();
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
		UnlockCondProgress_.WriteTo(p1, _repeated_UnlockCondProgress_codec);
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
		num += UnlockCondProgress_.CalculateSize(_repeated_UnlockCondProgress_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProWaitUnlockDelegateMissionInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			UnlockCondProgress_.Add(p1.UnlockCondProgress_);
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
				UnlockCondProgress_.AddEntriesFrom(p1, _repeated_UnlockCondProgress_codec);
				break;
			}
		}
	}
}
