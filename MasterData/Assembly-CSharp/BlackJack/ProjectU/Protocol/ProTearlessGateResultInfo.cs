using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateResultInfo : IMessage<ProTearlessGateResultInfo>, IMessage, IEquatable<ProTearlessGateResultInfo>, IDeepCloneable<ProTearlessGateResultInfo>
{
	private static readonly MessageParser<ProTearlessGateResultInfo> _parser = new MessageParser<ProTearlessGateResultInfo>(() => new ProTearlessGateResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int ResultTypeFieldNumber = 1;

	private int ResultType_;

	public const int PosFieldNumber = 2;

	private ProGrid2D Pos_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ResultType
	{
		get
		{
			return ResultType_;
		}
		set
		{
			ResultType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGrid2D Pos
	{
		get
		{
			return Pos_;
		}
		set
		{
			Pos_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateResultInfo(ProTearlessGateResultInfo p1)
		: this()
	{
		ResultType_ = p1.ResultType_;
		Pos_ = ((p1.Pos_ != null) ? p1.Pos_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateResultInfo Clone()
	{
		return new ProTearlessGateResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTearlessGateResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateResultInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ResultType != p1.ResultType)
		{
			return false;
		}
		if (!object.Equals(Pos, p1.Pos))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ResultType != 0)
		{
			num ^= ResultType.GetHashCode();
		}
		if (Pos_ != null)
		{
			num ^= Pos.GetHashCode();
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
		if (ResultType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ResultType);
		}
		if (Pos_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(Pos);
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
		if (ResultType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ResultType);
		}
		if (Pos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Pos);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateResultInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ResultType != 0)
		{
			ResultType = p1.ResultType;
		}
		if (p1.Pos_ != null)
		{
			if (Pos_ == null)
			{
				Pos_ = new ProGrid2D();
			}
			Pos.MergeFrom(p1.Pos);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				ResultType = p1.ReadInt32();
				break;
			case 18u:
				if (Pos_ == null)
				{
					Pos_ = new ProGrid2D();
				}
				p1.ReadMessage(Pos_);
				break;
			}
		}
	}
}
