using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateReplaceGridResultInfo : IMessage<ProTearlessGateReplaceGridResultInfo>, IMessage, IEquatable<ProTearlessGateReplaceGridResultInfo>, IDeepCloneable<ProTearlessGateReplaceGridResultInfo>
{
	private static readonly MessageParser<ProTearlessGateReplaceGridResultInfo> _parser = new MessageParser<ProTearlessGateReplaceGridResultInfo>(() => new ProTearlessGateReplaceGridResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int BasicResultInfoFieldNumber = 1;

	private ProTearlessGateResultInfo BasicResultInfo_;

	public const int GridInfoFieldNumber = 2;

	private ProTearlessGateGridInfo GridInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateReplaceGridResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(34);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProTearlessGateResultInfo BasicResultInfo
	{
		get
		{
			return BasicResultInfo_;
		}
		set
		{
			BasicResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateGridInfo GridInfo
	{
		get
		{
			return GridInfo_;
		}
		set
		{
			GridInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateReplaceGridResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateReplaceGridResultInfo(ProTearlessGateReplaceGridResultInfo p1)
		: this()
	{
		BasicResultInfo_ = ((p1.BasicResultInfo_ != null) ? p1.BasicResultInfo_.Clone() : null);
		GridInfo_ = ((p1.GridInfo_ != null) ? p1.GridInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateReplaceGridResultInfo Clone()
	{
		return new ProTearlessGateReplaceGridResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTearlessGateReplaceGridResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateReplaceGridResultInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(BasicResultInfo, p1.BasicResultInfo))
		{
			return false;
		}
		if (!object.Equals(GridInfo, p1.GridInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BasicResultInfo_ != null)
		{
			num ^= BasicResultInfo.GetHashCode();
		}
		if (GridInfo_ != null)
		{
			num ^= GridInfo.GetHashCode();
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
		if (BasicResultInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(BasicResultInfo);
		}
		if (GridInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(GridInfo);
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
		if (BasicResultInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BasicResultInfo);
		}
		if (GridInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GridInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateReplaceGridResultInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.BasicResultInfo_ != null)
		{
			if (BasicResultInfo_ == null)
			{
				BasicResultInfo_ = new ProTearlessGateResultInfo();
			}
			BasicResultInfo.MergeFrom(p1.BasicResultInfo);
		}
		if (p1.GridInfo_ != null)
		{
			if (GridInfo_ == null)
			{
				GridInfo_ = new ProTearlessGateGridInfo();
			}
			GridInfo.MergeFrom(p1.GridInfo);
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
			case 10u:
				if (BasicResultInfo_ == null)
				{
					BasicResultInfo_ = new ProTearlessGateResultInfo();
				}
				p1.ReadMessage(BasicResultInfo_);
				break;
			case 18u:
				if (GridInfo_ == null)
				{
					GridInfo_ = new ProTearlessGateGridInfo();
				}
				p1.ReadMessage(GridInfo_);
				break;
			}
		}
	}
}
