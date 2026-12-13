using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class CrosswordAnswerInfo : IMessage<CrosswordAnswerInfo>, IMessage, IEquatable<CrosswordAnswerInfo>, IDeepCloneable<CrosswordAnswerInfo>
{
	private static readonly MessageParser<CrosswordAnswerInfo> _parser = new MessageParser<CrosswordAnswerInfo>(() => new CrosswordAnswerInfo());

	private UnknownFieldSet _unknownFields;

	public const int PosXFieldNumber = 1;

	private int PosX_;

	public const int PosYFieldNumber = 2;

	private int PosY_;

	public const int WordIdFieldNumber = 3;

	private int WordId_;

	[DebuggerNonUserCode]
	public static MessageParser<CrosswordAnswerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(63);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PosX
	{
		get
		{
			return PosX_;
		}
		set
		{
			PosX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PosY
	{
		get
		{
			return PosY_;
		}
		set
		{
			PosY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WordId
	{
		get
		{
			return WordId_;
		}
		set
		{
			WordId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CrosswordAnswerInfo()
	{
	}

	[DebuggerNonUserCode]
	public CrosswordAnswerInfo(CrosswordAnswerInfo _1)
		: this()
	{
		PosX_ = _1.PosX_;
		PosY_ = _1.PosY_;
		WordId_ = _1.WordId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CrosswordAnswerInfo Clone()
	{
		return new CrosswordAnswerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CrosswordAnswerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(CrosswordAnswerInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PosX != _1.PosX)
		{
			return false;
		}
		if (PosY != _1.PosY)
		{
			return false;
		}
		if (WordId != _1.WordId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PosX != 0)
		{
			num ^= PosX.GetHashCode();
		}
		if (PosY != 0)
		{
			num ^= PosY.GetHashCode();
		}
		if (WordId != 0)
		{
			num ^= WordId.GetHashCode();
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
		if (PosX != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(PosX);
		}
		if (PosY != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(PosY);
		}
		if (WordId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(WordId);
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
		if (PosX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PosX);
		}
		if (PosY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PosY);
		}
		if (WordId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WordId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CrosswordAnswerInfo _1)
	{
		if (_1 != null)
		{
			if (_1.PosX != 0)
			{
				PosX = _1.PosX;
			}
			if (_1.PosY != 0)
			{
				PosY = _1.PosY;
			}
			if (_1.WordId != 0)
			{
				WordId = _1.WordId;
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
				PosX = _1.ReadInt32();
				break;
			case 16u:
				PosY = _1.ReadInt32();
				break;
			case 24u:
				WordId = _1.ReadInt32();
				break;
			}
		}
	}
}
