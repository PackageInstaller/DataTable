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
	public ProWaitUnlockDelegateMissionInfo(ProWaitUnlockDelegateMissionInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		UnlockCondProgress_ = _1.UnlockCondProgress_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWaitUnlockDelegateMissionInfo Clone()
	{
		return new ProWaitUnlockDelegateMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProWaitUnlockDelegateMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWaitUnlockDelegateMissionInfo _1)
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
		if (!UnlockCondProgress_.Equals(_1.UnlockCondProgress_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		UnlockCondProgress_.WriteTo(_1, _repeated_UnlockCondProgress_codec);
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
		num += UnlockCondProgress_.CalculateSize(_repeated_UnlockCondProgress_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProWaitUnlockDelegateMissionInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			UnlockCondProgress_.Add(_1.UnlockCondProgress_);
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
				UnlockCondProgress_.AddEntriesFrom(_1, _repeated_UnlockCondProgress_codec);
				break;
			}
		}
	}
}
