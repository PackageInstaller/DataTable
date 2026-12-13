using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProWuDaoCupChampion : IMessage<ProWuDaoCupChampion>, IMessage, IEquatable<ProWuDaoCupChampion>, IDeepCloneable<ProWuDaoCupChampion>
{
	private static readonly MessageParser<ProWuDaoCupChampion> _parser = new MessageParser<ProWuDaoCupChampion>(() => new ProWuDaoCupChampion());

	private UnknownFieldSet _unknownFields;

	public const int SectIdFieldNumber = 1;

	private int SectId_;

	public const int CharIdFieldNumber = 2;

	private int CharId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProWuDaoCupChampion> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(105);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SectId
	{
		get
		{
			return SectId_;
		}
		set
		{
			SectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProWuDaoCupChampion()
	{
	}

	[DebuggerNonUserCode]
	public ProWuDaoCupChampion(ProWuDaoCupChampion _1)
		: this()
	{
		SectId_ = _1.SectId_;
		CharId_ = _1.CharId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWuDaoCupChampion Clone()
	{
		return new ProWuDaoCupChampion(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProWuDaoCupChampion);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWuDaoCupChampion _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SectId != _1.SectId)
		{
			return false;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SectId != 0)
		{
			num ^= SectId.GetHashCode();
		}
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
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
		if (SectId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SectId);
		}
		if (CharId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CharId);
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
		if (SectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SectId);
		}
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProWuDaoCupChampion _1)
	{
		if (_1 != null)
		{
			if (_1.SectId != 0)
			{
				SectId = _1.SectId;
			}
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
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
				SectId = _1.ReadInt32();
				break;
			case 16u:
				CharId = _1.ReadInt32();
				break;
			}
		}
	}
}
