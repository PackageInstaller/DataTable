using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulPlanUpdateReq : IMessage<SoulPlanUpdateReq>, IMessage, IEquatable<SoulPlanUpdateReq>, IDeepCloneable<SoulPlanUpdateReq>
{
	private static readonly MessageParser<SoulPlanUpdateReq> _parser = new MessageParser<SoulPlanUpdateReq>(() => new SoulPlanUpdateReq());

	private UnknownFieldSet _unknownFields;

	public const int SoulPlanInfoFieldNumber = 1;

	private ProSoulPlanInfo SoulPlanInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SoulPlanUpdateReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SoulPlanReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProSoulPlanInfo SoulPlanInfo
	{
		get
		{
			return SoulPlanInfo_;
		}
		set
		{
			SoulPlanInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SoulPlanUpdateReq()
	{
	}

	[DebuggerNonUserCode]
	public SoulPlanUpdateReq(SoulPlanUpdateReq _1)
		: this()
	{
		SoulPlanInfo_ = ((_1.SoulPlanInfo_ != null) ? _1.SoulPlanInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulPlanUpdateReq Clone()
	{
		return new SoulPlanUpdateReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SoulPlanUpdateReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulPlanUpdateReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(SoulPlanInfo, _1.SoulPlanInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SoulPlanInfo_ != null)
		{
			num ^= SoulPlanInfo.GetHashCode();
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
		if (SoulPlanInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(SoulPlanInfo);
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
		if (SoulPlanInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SoulPlanInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulPlanUpdateReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.SoulPlanInfo_ != null)
		{
			if (SoulPlanInfo_ == null)
			{
				SoulPlanInfo_ = new ProSoulPlanInfo();
			}
			SoulPlanInfo.MergeFrom(_1.SoulPlanInfo);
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
			if (SoulPlanInfo_ == null)
			{
				SoulPlanInfo_ = new ProSoulPlanInfo();
			}
			_1.ReadMessage(SoulPlanInfo_);
		}
	}
}
