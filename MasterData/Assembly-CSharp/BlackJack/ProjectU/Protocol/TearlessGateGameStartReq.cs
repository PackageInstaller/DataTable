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
	public TearlessGateGameStartReq(TearlessGateGameStartReq _1)
		: this()
	{
		GameConfId_ = _1.GameConfId_;
		UsedFaBaoList_ = _1.UsedFaBaoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateGameStartReq Clone()
	{
		return new TearlessGateGameStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TearlessGateGameStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateGameStartReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GameConfId != _1.GameConfId)
		{
			return false;
		}
		if (!UsedFaBaoList_.Equals(_1.UsedFaBaoList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (GameConfId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(GameConfId);
		}
		UsedFaBaoList_.WriteTo(_1, _repeated_UsedFaBaoList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(TearlessGateGameStartReq _1)
	{
		if (_1 != null)
		{
			if (_1.GameConfId != 0)
			{
				GameConfId = _1.GameConfId;
			}
			UsedFaBaoList_.Add(_1.UsedFaBaoList_);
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
				GameConfId = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				UsedFaBaoList_.AddEntriesFrom(_1, _repeated_UsedFaBaoList_codec);
				break;
			}
		}
	}
}
