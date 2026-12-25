using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateEnterHiddenLevelResultInfo : IMessage<ProTearlessGateEnterHiddenLevelResultInfo>, IMessage, IEquatable<ProTearlessGateEnterHiddenLevelResultInfo>, IDeepCloneable<ProTearlessGateEnterHiddenLevelResultInfo>
{
	private static readonly MessageParser<ProTearlessGateEnterHiddenLevelResultInfo> _parser = new MessageParser<ProTearlessGateEnterHiddenLevelResultInfo>(() => new ProTearlessGateEnterHiddenLevelResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int BasicResultInfoFieldNumber = 1;

	private ProTearlessGateResultInfo BasicResultInfo_;

	public const int LevelInfoFieldNumber = 2;

	private ProTearlessGateLevelInfo LevelInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateEnterHiddenLevelResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(27);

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
	public ProTearlessGateLevelInfo LevelInfo
	{
		get
		{
			return LevelInfo_;
		}
		set
		{
			LevelInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateEnterHiddenLevelResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateEnterHiddenLevelResultInfo(ProTearlessGateEnterHiddenLevelResultInfo p1)
		: this()
	{
		BasicResultInfo_ = ((p1.BasicResultInfo_ != null) ? p1.BasicResultInfo_.Clone() : null);
		LevelInfo_ = ((p1.LevelInfo_ != null) ? p1.LevelInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateEnterHiddenLevelResultInfo Clone()
	{
		return new ProTearlessGateEnterHiddenLevelResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTearlessGateEnterHiddenLevelResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateEnterHiddenLevelResultInfo p1)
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
		if (!object.Equals(LevelInfo, p1.LevelInfo))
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
		if (LevelInfo_ != null)
		{
			num ^= LevelInfo.GetHashCode();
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
		if (LevelInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(LevelInfo);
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
		if (LevelInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LevelInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateEnterHiddenLevelResultInfo p1)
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
		if (p1.LevelInfo_ != null)
		{
			if (LevelInfo_ == null)
			{
				LevelInfo_ = new ProTearlessGateLevelInfo();
			}
			LevelInfo.MergeFrom(p1.LevelInfo);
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
				if (LevelInfo_ == null)
				{
					LevelInfo_ = new ProTearlessGateLevelInfo();
				}
				p1.ReadMessage(LevelInfo_);
				break;
			}
		}
	}
}
