using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TearlessGateUseFaBaoItemReq : IMessage<TearlessGateUseFaBaoItemReq>, IMessage, IEquatable<TearlessGateUseFaBaoItemReq>, IDeepCloneable<TearlessGateUseFaBaoItemReq>
{
	private static readonly MessageParser<TearlessGateUseFaBaoItemReq> _parser = new MessageParser<TearlessGateUseFaBaoItemReq>(() => new TearlessGateUseFaBaoItemReq());

	private UnknownFieldSet _unknownFields;

	public const int FaBaoIdFieldNumber = 1;

	private int FaBaoId_;

	public const int PosFieldNumber = 2;

	private ProGrid2D Pos_;

	[DebuggerNonUserCode]
	public static MessageParser<TearlessGateUseFaBaoItemReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(68);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int FaBaoId
	{
		get
		{
			return FaBaoId_;
		}
		set
		{
			FaBaoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGrid2D Pos
	{
		get
		{
			return Pos_;
		}
		set
		{
			Pos_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TearlessGateUseFaBaoItemReq()
	{
	}

	[DebuggerNonUserCode]
	public TearlessGateUseFaBaoItemReq(TearlessGateUseFaBaoItemReq _1)
		: this()
	{
		FaBaoId_ = _1.FaBaoId_;
		Pos_ = ((_1.Pos_ != null) ? _1.Pos_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateUseFaBaoItemReq Clone()
	{
		return new TearlessGateUseFaBaoItemReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TearlessGateUseFaBaoItemReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateUseFaBaoItemReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (FaBaoId != _1.FaBaoId)
		{
			return false;
		}
		if (!object.Equals(Pos, _1.Pos))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FaBaoId != 0)
		{
			num ^= FaBaoId.GetHashCode();
		}
		if (Pos_ != null)
		{
			num ^= Pos.GetHashCode();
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
		if (FaBaoId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(FaBaoId);
		}
		if (Pos_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(Pos);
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
		if (FaBaoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoId);
		}
		if (Pos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Pos);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TearlessGateUseFaBaoItemReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.FaBaoId != 0)
		{
			FaBaoId = _1.FaBaoId;
		}
		if (_1.Pos_ != null)
		{
			if (Pos_ == null)
			{
				Pos_ = new ProGrid2D();
			}
			Pos.MergeFrom(_1.Pos);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				FaBaoId = _1.ReadInt32();
				break;
			case 18u:
				if (Pos_ == null)
				{
					Pos_ = new ProGrid2D();
				}
				_1.ReadMessage(Pos_);
				break;
			}
		}
	}
}
