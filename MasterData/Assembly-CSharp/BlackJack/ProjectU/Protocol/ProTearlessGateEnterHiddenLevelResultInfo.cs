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
	public ProTearlessGateEnterHiddenLevelResultInfo(ProTearlessGateEnterHiddenLevelResultInfo _1)
		: this()
	{
		BasicResultInfo_ = ((_1.BasicResultInfo_ != null) ? _1.BasicResultInfo_.Clone() : null);
		LevelInfo_ = ((_1.LevelInfo_ != null) ? _1.LevelInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateEnterHiddenLevelResultInfo Clone()
	{
		return new ProTearlessGateEnterHiddenLevelResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTearlessGateEnterHiddenLevelResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateEnterHiddenLevelResultInfo _1)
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
		if (!object.Equals(LevelInfo, _1.LevelInfo))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (BasicResultInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(BasicResultInfo);
		}
		if (LevelInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(LevelInfo);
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
	public void MergeFrom(ProTearlessGateEnterHiddenLevelResultInfo _1)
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
		if (_1.LevelInfo_ != null)
		{
			if (LevelInfo_ == null)
			{
				LevelInfo_ = new ProTearlessGateLevelInfo();
			}
			LevelInfo.MergeFrom(_1.LevelInfo);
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
				if (LevelInfo_ == null)
				{
					LevelInfo_ = new ProTearlessGateLevelInfo();
				}
				_1.ReadMessage(LevelInfo_);
				break;
			}
		}
	}
}
