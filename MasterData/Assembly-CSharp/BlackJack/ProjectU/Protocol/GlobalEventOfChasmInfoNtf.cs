using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GlobalEventOfChasmInfoNtf : IMessage<GlobalEventOfChasmInfoNtf>, IMessage, IEquatable<GlobalEventOfChasmInfoNtf>, IDeepCloneable<GlobalEventOfChasmInfoNtf>
{
	private static readonly MessageParser<GlobalEventOfChasmInfoNtf> _parser = new MessageParser<GlobalEventOfChasmInfoNtf>(() => new GlobalEventOfChasmInfoNtf());

	private UnknownFieldSet _unknownFields;

	public const int ChasmInfoFieldNumber = 2;

	private ProChasmInfo ChasmInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<GlobalEventOfChasmInfoNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GlobalEventReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProChasmInfo ChasmInfo
	{
		get
		{
			return ChasmInfo_;
		}
		set
		{
			ChasmInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GlobalEventOfChasmInfoNtf()
	{
	}

	[DebuggerNonUserCode]
	public GlobalEventOfChasmInfoNtf(GlobalEventOfChasmInfoNtf _1)
		: this()
	{
		ChasmInfo_ = ((_1.ChasmInfo_ != null) ? _1.ChasmInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GlobalEventOfChasmInfoNtf Clone()
	{
		return new GlobalEventOfChasmInfoNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GlobalEventOfChasmInfoNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(GlobalEventOfChasmInfoNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(ChasmInfo, _1.ChasmInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ChasmInfo_ != null)
		{
			num ^= ChasmInfo.GetHashCode();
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
		if (ChasmInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(ChasmInfo);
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
		if (ChasmInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ChasmInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GlobalEventOfChasmInfoNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ChasmInfo_ != null)
		{
			if (ChasmInfo_ == null)
			{
				ChasmInfo_ = new ProChasmInfo();
			}
			ChasmInfo.MergeFrom(_1.ChasmInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 18)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				continue;
			}
			if (ChasmInfo_ == null)
			{
				ChasmInfo_ = new ProChasmInfo();
			}
			_1.ReadMessage(ChasmInfo_);
		}
	}
}
