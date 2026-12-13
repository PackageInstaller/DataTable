using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class JRProJumpDiedInfo : IMessage<JRProJumpDiedInfo>, IMessage, IEquatable<JRProJumpDiedInfo>, IDeepCloneable<JRProJumpDiedInfo>
{
	private static readonly MessageParser<JRProJumpDiedInfo> _parser = new MessageParser<JRProJumpDiedInfo>(() => new JRProJumpDiedInfo());

	private UnknownFieldSet _unknownFields;

	public const int DiedNumFieldNumber = 1;

	private int DiedNum_;

	public const int LevelIncMaxFieldNumber = 2;

	private int LevelIncMax_;

	[DebuggerNonUserCode]
	public static MessageParser<JRProJumpDiedInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(130);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int DiedNum
	{
		get
		{
			return DiedNum_;
		}
		set
		{
			DiedNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelIncMax
	{
		get
		{
			return LevelIncMax_;
		}
		set
		{
			LevelIncMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public JRProJumpDiedInfo()
	{
	}

	[DebuggerNonUserCode]
	public JRProJumpDiedInfo(JRProJumpDiedInfo _1)
		: this()
	{
		DiedNum_ = _1.DiedNum_;
		LevelIncMax_ = _1.LevelIncMax_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JRProJumpDiedInfo Clone()
	{
		return new JRProJumpDiedInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as JRProJumpDiedInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(JRProJumpDiedInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (DiedNum != _1.DiedNum)
		{
			return false;
		}
		if (LevelIncMax != _1.LevelIncMax)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DiedNum != 0)
		{
			num ^= DiedNum.GetHashCode();
		}
		if (LevelIncMax != 0)
		{
			num ^= LevelIncMax.GetHashCode();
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
		if (DiedNum != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(DiedNum);
		}
		if (LevelIncMax != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LevelIncMax);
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
		if (DiedNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DiedNum);
		}
		if (LevelIncMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelIncMax);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JRProJumpDiedInfo _1)
	{
		if (_1 != null)
		{
			if (_1.DiedNum != 0)
			{
				DiedNum = _1.DiedNum;
			}
			if (_1.LevelIncMax != 0)
			{
				LevelIncMax = _1.LevelIncMax;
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
				DiedNum = _1.ReadInt32();
				break;
			case 16u:
				LevelIncMax = _1.ReadInt32();
				break;
			}
		}
	}
}
