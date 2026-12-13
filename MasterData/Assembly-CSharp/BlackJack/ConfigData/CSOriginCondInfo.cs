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
	public CSOriginCondInfo(CSOriginCondInfo _1)
		: this()
	{
		OriginId_ = _1.OriginId_;
		Selected_ = _1.Selected_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CSOriginCondInfo Clone()
	{
		return new CSOriginCondInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CSOriginCondInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(CSOriginCondInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (OriginId != _1.OriginId)
		{
			return false;
		}
		if (Selected != _1.Selected)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (OriginId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(OriginId);
		}
		if (Selected)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(Selected);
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
	public void MergeFrom(CSOriginCondInfo _1)
	{
		if (_1 != null)
		{
			if (_1.OriginId != 0)
			{
				OriginId = _1.OriginId;
			}
			if (_1.Selected)
			{
				Selected = _1.Selected;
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
				OriginId = _1.ReadInt32();
				break;
			case 16u:
				Selected = _1.ReadBool();
				break;
			}
		}
	}
}
