using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_UpdateBuffNotify : IMessage<SC_UpdateBuffNotify>, IMessage, IEquatable<SC_UpdateBuffNotify>, IDeepCloneable<SC_UpdateBuffNotify>
{
	private static readonly MessageParser<SC_UpdateBuffNotify> _parser = new MessageParser<SC_UpdateBuffNotify>(() => new SC_UpdateBuffNotify());

	private UnknownFieldSet _unknownFields;

	public const int AddedBuffsFieldNumber = 1;

	private static readonly FieldCodec<Buff> _repeated_addedBuffs_codec = FieldCodec.ForMessage(10u, Buff.Parser);

	private readonly RepeatedField<Buff> addedBuffs_ = new RepeatedField<Buff>();

	public const int RemovedBuffsFieldNumber = 2;

	private static readonly FieldCodec<Buff> _repeated_removedBuffs_codec = FieldCodec.ForMessage(18u, Buff.Parser);

	private readonly RepeatedField<Buff> removedBuffs_ = new RepeatedField<Buff>();

	public const int UpdatedBuffsFieldNumber = 3;

	private static readonly FieldCodec<Buff> _repeated_updatedBuffs_codec = FieldCodec.ForMessage(26u, Buff.Parser);

	private readonly RepeatedField<Buff> updatedBuffs_ = new RepeatedField<Buff>();

	public const int ReasonFieldNumber = 4;

	private BuffUpdateReason reason_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_UpdateBuffNotify> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BuffReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<Buff> AddedBuffs => addedBuffs_;

	[DebuggerNonUserCode]
	public RepeatedField<Buff> RemovedBuffs => removedBuffs_;

	[DebuggerNonUserCode]
	public RepeatedField<Buff> UpdatedBuffs => updatedBuffs_;

	[DebuggerNonUserCode]
	public BuffUpdateReason Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_UpdateBuffNotify()
	{
	}

	[DebuggerNonUserCode]
	public SC_UpdateBuffNotify(SC_UpdateBuffNotify other)
		: this()
	{
		addedBuffs_ = other.addedBuffs_.Clone();
		removedBuffs_ = other.removedBuffs_.Clone();
		updatedBuffs_ = other.updatedBuffs_.Clone();
		reason_ = ((other.reason_ != null) ? other.reason_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UpdateBuffNotify Clone()
	{
		return new SC_UpdateBuffNotify(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UpdateBuffNotify);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UpdateBuffNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!addedBuffs_.Equals(other.addedBuffs_))
		{
			return false;
		}
		if (!removedBuffs_.Equals(other.removedBuffs_))
		{
			return false;
		}
		if (!updatedBuffs_.Equals(other.updatedBuffs_))
		{
			return false;
		}
		if (!object.Equals(Reason, other.Reason))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= addedBuffs_.GetHashCode();
		num ^= removedBuffs_.GetHashCode();
		num ^= updatedBuffs_.GetHashCode();
		if (reason_ != null)
		{
			num ^= Reason.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		addedBuffs_.WriteTo(output, _repeated_addedBuffs_codec);
		removedBuffs_.WriteTo(output, _repeated_removedBuffs_codec);
		updatedBuffs_.WriteTo(output, _repeated_updatedBuffs_codec);
		if (reason_ != null)
		{
			output.WriteRawTag(34);
			output.WriteMessage(Reason);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += addedBuffs_.CalculateSize(_repeated_addedBuffs_codec);
		num += removedBuffs_.CalculateSize(_repeated_removedBuffs_codec);
		num += updatedBuffs_.CalculateSize(_repeated_updatedBuffs_codec);
		if (reason_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Reason);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_UpdateBuffNotify other)
	{
		if (other == null)
		{
			return;
		}
		addedBuffs_.Add(other.addedBuffs_);
		removedBuffs_.Add(other.removedBuffs_);
		updatedBuffs_.Add(other.updatedBuffs_);
		if (other.reason_ != null)
		{
			if (reason_ == null)
			{
				Reason = new BuffUpdateReason();
			}
			Reason.MergeFrom(other.Reason);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 10u:
				addedBuffs_.AddEntriesFrom(input, _repeated_addedBuffs_codec);
				break;
			case 18u:
				removedBuffs_.AddEntriesFrom(input, _repeated_removedBuffs_codec);
				break;
			case 26u:
				updatedBuffs_.AddEntriesFrom(input, _repeated_updatedBuffs_codec);
				break;
			case 34u:
				if (reason_ == null)
				{
					Reason = new BuffUpdateReason();
				}
				input.ReadMessage(Reason);
				break;
			}
		}
	}
}
