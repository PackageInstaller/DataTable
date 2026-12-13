using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TearlessGateUseItemReq : IMessage<TearlessGateUseItemReq>, IMessage, IEquatable<TearlessGateUseItemReq>, IDeepCloneable<TearlessGateUseItemReq>
{
	private static readonly MessageParser<TearlessGateUseItemReq> _parser = new MessageParser<TearlessGateUseItemReq>(() => new TearlessGateUseItemReq());

	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 1;

	private int ItemId_;

	public const int PosFieldNumber = 2;

	private ProGrid2D Pos_;

	[DebuggerNonUserCode]
	public static MessageParser<TearlessGateUseItemReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(53);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ItemId
	{
		get
		{
			return ItemId_;
		}
		set
		{
			ItemId_ = value;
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
	public TearlessGateUseItemReq()
	{
	}

	[DebuggerNonUserCode]
	public TearlessGateUseItemReq(TearlessGateUseItemReq _1)
		: this()
	{
		ItemId_ = _1.ItemId_;
		Pos_ = ((_1.Pos_ != null) ? _1.Pos_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateUseItemReq Clone()
	{
		return new TearlessGateUseItemReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TearlessGateUseItemReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateUseItemReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ItemId != _1.ItemId)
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
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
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
		if (ItemId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ItemId);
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
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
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
	public void MergeFrom(TearlessGateUseItemReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ItemId != 0)
		{
			ItemId = _1.ItemId;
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
				ItemId = _1.ReadInt32();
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
