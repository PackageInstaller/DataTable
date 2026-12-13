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
	public ProTearlessGateReplaceGridResultInfo(ProTearlessGateReplaceGridResultInfo _1)
		: this()
	{
		BasicResultInfo_ = ((_1.BasicResultInfo_ != null) ? _1.BasicResultInfo_.Clone() : null);
		GridInfo_ = ((_1.GridInfo_ != null) ? _1.GridInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateReplaceGridResultInfo Clone()
	{
		return new ProTearlessGateReplaceGridResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTearlessGateReplaceGridResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateReplaceGridResultInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(BasicResultInfo, _1.BasicResultInfo))
		{
			return false;
		}
		if (!object.Equals(GridInfo, _1.GridInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (BasicResultInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(BasicResultInfo);
		}
		if (GridInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(GridInfo);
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
	public void MergeFrom(ProTearlessGateReplaceGridResultInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.BasicResultInfo_ != null)
		{
			if (BasicResultInfo_ == null)
			{
				BasicResultInfo_ = new ProTearlessGateResultInfo();
			}
			BasicResultInfo.MergeFrom(_1.BasicResultInfo);
		}
		if (_1.GridInfo_ != null)
		{
			if (GridInfo_ == null)
			{
				GridInfo_ = new ProTearlessGateGridInfo();
			}
			GridInfo.MergeFrom(_1.GridInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 10u:
				if (BasicResultInfo_ == null)
				{
					BasicResultInfo_ = new ProTearlessGateResultInfo();
				}
				_1.ReadMessage(BasicResultInfo_);
				break;
			case 18u:
				if (GridInfo_ == null)
				{
					GridInfo_ = new ProTearlessGateGridInfo();
				}
				_1.ReadMessage(GridInfo_);
				break;
			}
		}
	}
}
