using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TearlessGateGameStartReq : IMessage<TearlessGateGameStartReq>, IMessage, IEquatable<TearlessGateGameStartReq>, IDeepCloneable<TearlessGateGameStartReq>
{
	private static readonly MessageParser<TearlessGateGameStartReq> _parser = new MessageParser<TearlessGateGameStartReq>(() => new TearlessGateGameStartReq());

	private UnknownFieldSet _unknownFields;

	public const int GameConfIdFieldNumber = 1;

	private int GameConfId_;

	public const int UsedFaBaoListFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_UsedFaBaoList_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> UsedFaBaoList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<TearlessGateGameStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int GameConfId
	{
		get
		{
			return GameConfId_;
		}
		set
		{
			GameConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> UsedFaBaoList => UsedFaBaoList_;

	[DebuggerNonUserCode]
	public TearlessGateGameStartReq()
	{
	}

	[DebuggerNonUserCode]
	public TearlessGateGameStartReq(TearlessGateGameStartReq p1)
		: this()
	{
		GameConfId_ = p1.GameConfId_;
		UsedFaBaoList_ = p1.UsedFaBaoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateGameStartReq Clone()
	{
		return new TearlessGateGameStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TearlessGateGameStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateGameStartReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GameConfId != p1.GameConfId)
		{
			return false;
		}
		if (!UsedFaBaoList_.Equals(p1.UsedFaBaoList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GameConfId != 0)
		{
			num ^= GameConfId.GetHashCode();
		}
		num ^= UsedFaBaoList_.GetHashCode();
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
		if (GameConfId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(GameConfId);
		}
		UsedFaBaoList_.WriteTo(p1, _repeated_UsedFaBaoList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GameConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameConfId);
		}
		num += UsedFaBaoList_.CalculateSize(_repeated_UsedFaBaoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TearlessGateGameStartReq p1)
	{
		if (p1 != null)
		{
			if (p1.GameConfId != 0)
			{
				GameConfId = p1.GameConfId;
			}
			UsedFaBaoList_.Add(p1.UsedFaBaoList_);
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
				GameConfId = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				UsedFaBaoList_.AddEntriesFrom(p1, _repeated_UsedFaBaoList_codec);
				break;
			}
		}
	}
}
