using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProXiyouGetRewardParam : IMessage<ProXiyouGetRewardParam>, IMessage, IEquatable<ProXiyouGetRewardParam>, IDeepCloneable<ProXiyouGetRewardParam>
{
	private static readonly MessageParser<ProXiyouGetRewardParam> _parser = new MessageParser<ProXiyouGetRewardParam>(() => new ProXiyouGetRewardParam());

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int Index_;

	public const int SubIndexFieldNumber = 2;

	private int SubIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<ProXiyouGetRewardParam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return Index_;
		}
		set
		{
			Index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SubIndex
	{
		get
		{
			return SubIndex_;
		}
		set
		{
			SubIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouGetRewardParam()
	{
	}

	[DebuggerNonUserCode]
	public ProXiyouGetRewardParam(ProXiyouGetRewardParam _1)
		: this()
	{
		Index_ = _1.Index_;
		SubIndex_ = _1.SubIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouGetRewardParam Clone()
	{
		return new ProXiyouGetRewardParam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProXiyouGetRewardParam);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouGetRewardParam _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Index != _1.Index)
		{
			return false;
		}
		if (SubIndex != _1.SubIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (SubIndex != 0)
		{
			num ^= SubIndex.GetHashCode();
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
		if (Index != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Index);
		}
		if (SubIndex != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SubIndex);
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
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (SubIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProXiyouGetRewardParam _1)
	{
		if (_1 != null)
		{
			if (_1.Index != 0)
			{
				Index = _1.Index;
			}
			if (_1.SubIndex != 0)
			{
				SubIndex = _1.SubIndex;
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
				Index = _1.ReadInt32();
				break;
			case 16u:
				SubIndex = _1.ReadInt32();
				break;
			}
		}
	}
}
