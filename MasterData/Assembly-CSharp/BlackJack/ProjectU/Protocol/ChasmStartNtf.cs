using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ChasmStartNtf : IMessage<ChasmStartNtf>, IMessage, IEquatable<ChasmStartNtf>, IDeepCloneable<ChasmStartNtf>
{
	private static readonly MessageParser<ChasmStartNtf> _parser = new MessageParser<ChasmStartNtf>(() => new ChasmStartNtf());

	private UnknownFieldSet _unknownFields;

	public const int ChasmInfoFieldNumber = 1;

	private ProChasmInfo ChasmInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ChasmStartNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GlobalEventReflection.Descriptor.MessageTypes.get_Item(13);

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
	public ChasmStartNtf()
	{
	}

	[DebuggerNonUserCode]
	public ChasmStartNtf(ChasmStartNtf p1)
		: this()
	{
		ChasmInfo_ = ((p1.ChasmInfo_ != null) ? p1.ChasmInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChasmStartNtf Clone()
	{
		return new ChasmStartNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ChasmStartNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChasmStartNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(ChasmInfo, p1.ChasmInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ChasmInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(ChasmInfo);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ChasmStartNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ChasmInfo_ != null)
		{
			if (ChasmInfo_ == null)
			{
				ChasmInfo_ = new ProChasmInfo();
			}
			ChasmInfo.MergeFrom(p1.ChasmInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				continue;
			}
			if (ChasmInfo_ == null)
			{
				ChasmInfo_ = new ProChasmInfo();
			}
			p1.ReadMessage(ChasmInfo_);
		}
	}
}
