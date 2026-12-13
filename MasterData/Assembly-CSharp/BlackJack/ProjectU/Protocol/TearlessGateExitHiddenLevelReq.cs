using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TearlessGateExitHiddenLevelReq : IMessage<TearlessGateExitHiddenLevelReq>, IMessage, IEquatable<TearlessGateExitHiddenLevelReq>, IDeepCloneable<TearlessGateExitHiddenLevelReq>
{
	private static readonly MessageParser<TearlessGateExitHiddenLevelReq> _parser = new MessageParser<TearlessGateExitHiddenLevelReq>(() => new TearlessGateExitHiddenLevelReq());

	private UnknownFieldSet _unknownFields;

	public const int PosFieldNumber = 1;

	private ProGrid2D Pos_;

	[DebuggerNonUserCode]
	public static MessageParser<TearlessGateExitHiddenLevelReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(48);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public TearlessGateExitHiddenLevelReq()
	{
	}

	[DebuggerNonUserCode]
	public TearlessGateExitHiddenLevelReq(TearlessGateExitHiddenLevelReq _1)
		: this()
	{
		Pos_ = ((_1.Pos_ != null) ? _1.Pos_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateExitHiddenLevelReq Clone()
	{
		return new TearlessGateExitHiddenLevelReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TearlessGateExitHiddenLevelReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateExitHiddenLevelReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (Pos_ != null)
		{
			_1.WriteRawTag(10);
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
	public void MergeFrom(TearlessGateExitHiddenLevelReq _1)
	{
		if (_1 == null)
		{
			return;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				continue;
			}
			if (Pos_ == null)
			{
				Pos_ = new ProGrid2D();
			}
			_1.ReadMessage(Pos_);
		}
	}
}
