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
	public CrosswordAnswerInfo(CrosswordAnswerInfo p1)
		: this()
	{
		PosX_ = p1.PosX_;
		PosY_ = p1.PosY_;
		WordId_ = p1.WordId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CrosswordAnswerInfo Clone()
	{
		return new CrosswordAnswerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CrosswordAnswerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(CrosswordAnswerInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PosX != p1.PosX)
		{
			return false;
		}
		if (PosY != p1.PosY)
		{
			return false;
		}
		if (WordId != p1.WordId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (PosX != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(PosX);
		}
		if (PosY != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(PosY);
		}
		if (WordId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(WordId);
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
	public void MergeFrom(CrosswordAnswerInfo p1)
	{
		if (p1 != null)
		{
			if (p1.PosX != 0)
			{
				PosX = p1.PosX;
			}
			if (p1.PosY != 0)
			{
				PosY = p1.PosY;
			}
			if (p1.WordId != 0)
			{
				WordId = p1.WordId;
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
				PosX = p1.ReadInt32();
				break;
			case 16u:
				PosY = p1.ReadInt32();
				break;
			case 24u:
				WordId = p1.ReadInt32();
				break;
			}
		}
	}
}
