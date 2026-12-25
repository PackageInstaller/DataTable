using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GetSpringFestivalDecorateBoxRewardReq : IMessage<GetSpringFestivalDecorateBoxRewardReq>, IMessage, IEquatable<GetSpringFestivalDecorateBoxRewardReq>, IDeepCloneable<GetSpringFestivalDecorateBoxRewardReq>
{
	private static readonly MessageParser<GetSpringFestivalDecorateBoxRewardReq> _parser = new MessageParser<GetSpringFestivalDecorateBoxRewardReq>(() => new GetSpringFestivalDecorateBoxRewardReq());

	private UnknownFieldSet _unknownFields;

	[DebuggerNonUserCode]
	public static MessageParser<GetSpringFestivalDecorateBoxRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OperationalActivityReflection.Descriptor.MessageTypes.get_Item(27);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public GetSpringFestivalDecorateBoxRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public GetSpringFestivalDecorateBoxRewardReq(GetSpringFestivalDecorateBoxRewardReq p1)
		: this()
	{
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetSpringFestivalDecorateBoxRewardReq Clone()
	{
		return new GetSpringFestivalDecorateBoxRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GetSpringFestivalDecorateBoxRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetSpringFestivalDecorateBoxRewardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetSpringFestivalDecorateBoxRewardReq p1)
	{
		if (p1 != null)
		{
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		while (p1.ReadTag() != 0)
		{
			_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
		}
	}
}
