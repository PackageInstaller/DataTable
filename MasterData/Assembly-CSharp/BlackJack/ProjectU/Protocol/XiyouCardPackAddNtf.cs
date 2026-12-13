using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouCardPackAddNtf : IMessage<XiyouCardPackAddNtf>, IMessage, IEquatable<XiyouCardPackAddNtf>, IDeepCloneable<XiyouCardPackAddNtf>
{
	private static readonly MessageParser<XiyouCardPackAddNtf> _parser = new MessageParser<XiyouCardPackAddNtf>(() => new XiyouCardPackAddNtf());

	private UnknownFieldSet _unknownFields;

	public const int PackIdFieldNumber = 1;

	private int PackId_;

	public const int CountFieldNumber = 2;

	private int Count_;

	[DebuggerNonUserCode]
	public static MessageParser<XiyouCardPackAddNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(36);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PackId
	{
		get
		{
			return PackId_;
		}
		set
		{
			PackId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public XiyouCardPackAddNtf()
	{
	}

	[DebuggerNonUserCode]
	public XiyouCardPackAddNtf(XiyouCardPackAddNtf _1)
		: this()
	{
		PackId_ = _1.PackId_;
		Count_ = _1.Count_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouCardPackAddNtf Clone()
	{
		return new XiyouCardPackAddNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as XiyouCardPackAddNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouCardPackAddNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PackId != _1.PackId)
		{
			return false;
		}
		if (Count != _1.Count)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PackId != 0)
		{
			num ^= PackId.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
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
		if (PackId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(PackId);
		}
		if (Count != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Count);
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
		if (PackId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PackId);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(XiyouCardPackAddNtf _1)
	{
		if (_1 != null)
		{
			if (_1.PackId != 0)
			{
				PackId = _1.PackId;
			}
			if (_1.Count != 0)
			{
				Count = _1.Count;
			}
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
				PackId = _1.ReadInt32();
				break;
			case 16u:
				Count = _1.ReadInt32();
				break;
			}
		}
	}
}
