using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class CSOriginCondInfo : IMessage<CSOriginCondInfo>, IMessage, IEquatable<CSOriginCondInfo>, IDeepCloneable<CSOriginCondInfo>
{
	private static readonly MessageParser<CSOriginCondInfo> _parser = new MessageParser<CSOriginCondInfo>(() => new CSOriginCondInfo());

	private UnknownFieldSet _unknownFields;

	public const int OriginIdFieldNumber = 1;

	private int OriginId_;

	public const int SelectedFieldNumber = 2;

	private bool Selected_;

	[DebuggerNonUserCode]
	public static MessageParser<CSOriginCondInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(67);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int OriginId
	{
		get
		{
			return OriginId_;
		}
		set
		{
			OriginId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Selected
	{
		get
		{
			return Selected_;
		}
		set
		{
			Selected_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CSOriginCondInfo()
	{
	}

	[DebuggerNonUserCode]
	public CSOriginCondInfo(CSOriginCondInfo p1)
		: this()
	{
		OriginId_ = p1.OriginId_;
		Selected_ = p1.Selected_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CSOriginCondInfo Clone()
	{
		return new CSOriginCondInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CSOriginCondInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(CSOriginCondInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (OriginId != p1.OriginId)
		{
			return false;
		}
		if (Selected != p1.Selected)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OriginId != 0)
		{
			num ^= OriginId.GetHashCode();
		}
		if (Selected)
		{
			num ^= Selected.GetHashCode();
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
		if (OriginId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(OriginId);
		}
		if (Selected)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(Selected);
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
		if (OriginId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OriginId);
		}
		if (Selected)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CSOriginCondInfo p1)
	{
		if (p1 != null)
		{
			if (p1.OriginId != 0)
			{
				OriginId = p1.OriginId;
			}
			if (p1.Selected)
			{
				Selected = p1.Selected;
			}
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
				OriginId = p1.ReadInt32();
				break;
			case 16u:
				Selected = p1.ReadBool();
				break;
			}
		}
	}
}
