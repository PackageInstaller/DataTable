using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class OffsetScale : IMessage<OffsetScale>, IMessage, IEquatable<OffsetScale>, IDeepCloneable<OffsetScale>
{
	private static readonly MessageParser<OffsetScale> _parser = new MessageParser<OffsetScale>(() => new OffsetScale());

	private UnknownFieldSet _unknownFields;

	public const int posXFieldNumber = 1;

	private float posX_;

	public const int posYFieldNumber = 2;

	private float posY_;

	public const int scaleXFieldNumber = 3;

	private float scaleX_;

	public const int scaleYFieldNumber = 4;

	private float scaleY_;

	[DebuggerNonUserCode]
	public static MessageParser<OffsetScale> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(159);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public float posX
	{
		get
		{
			return posX_;
		}
		set
		{
			posX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float posY
	{
		get
		{
			return posY_;
		}
		set
		{
			posY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float scaleX
	{
		get
		{
			return scaleX_;
		}
		set
		{
			scaleX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float scaleY
	{
		get
		{
			return scaleY_;
		}
		set
		{
			scaleY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public OffsetScale()
	{
	}

	[DebuggerNonUserCode]
	public OffsetScale(OffsetScale _1)
		: this()
	{
		posX_ = _1.posX_;
		posY_ = _1.posY_;
		scaleX_ = _1.scaleX_;
		scaleY_ = _1.scaleY_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public OffsetScale Clone()
	{
		return new OffsetScale(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as OffsetScale);
	}

	[DebuggerNonUserCode]
	public bool Equals(OffsetScale _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(posX, _1.posX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(posY, _1.posY))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(scaleX, _1.scaleX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(scaleY, _1.scaleY))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (posX != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(posX);
		}
		if (posY != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(posY);
		}
		if (scaleX != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(scaleX);
		}
		if (scaleY != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(scaleY);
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
		if (posX != 0f)
		{
			_1.WriteRawTag(13);
			_1.WriteFloat(posX);
		}
		if (posY != 0f)
		{
			_1.WriteRawTag(21);
			_1.WriteFloat(posY);
		}
		if (scaleX != 0f)
		{
			_1.WriteRawTag(29);
			_1.WriteFloat(scaleX);
		}
		if (scaleY != 0f)
		{
			_1.WriteRawTag(37);
			_1.WriteFloat(scaleY);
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
		if (posX != 0f)
		{
			num += 5;
		}
		if (posY != 0f)
		{
			num += 5;
		}
		if (scaleX != 0f)
		{
			num += 5;
		}
		if (scaleY != 0f)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OffsetScale _1)
	{
		if (_1 != null)
		{
			if (_1.posX != 0f)
			{
				posX = _1.posX;
			}
			if (_1.posY != 0f)
			{
				posY = _1.posY;
			}
			if (_1.scaleX != 0f)
			{
				scaleX = _1.scaleX;
			}
			if (_1.scaleY != 0f)
			{
				scaleY = _1.scaleY;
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
			case 13u:
				posX = _1.ReadFloat();
				break;
			case 21u:
				posY = _1.ReadFloat();
				break;
			case 29u:
				scaleX = _1.ReadFloat();
				break;
			case 37u:
				scaleY = _1.ReadFloat();
				break;
			}
		}
	}
}
