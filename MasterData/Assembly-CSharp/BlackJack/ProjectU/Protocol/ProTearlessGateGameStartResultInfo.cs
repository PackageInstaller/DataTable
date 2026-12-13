using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateGameStartResultInfo : IMessage<ProTearlessGateGameStartResultInfo>, IMessage, IEquatable<ProTearlessGateGameStartResultInfo>, IDeepCloneable<ProTearlessGateGameStartResultInfo>
{
	private static readonly MessageParser<ProTearlessGateGameStartResultInfo> _parser = new MessageParser<ProTearlessGateGameStartResultInfo>(() => new ProTearlessGateGameStartResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int BasicResultInfoFieldNumber = 1;

	private ProTearlessGateResultInfo BasicResultInfo_;

	public const int GameInfoFieldNumber = 2;

	private ProTearlessGateGameInfo GameInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateGameStartResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(26);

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
	public ProTearlessGateGameInfo GameInfo
	{
		get
		{
			return GameInfo_;
		}
		set
		{
			GameInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateGameStartResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateGameStartResultInfo(ProTearlessGateGameStartResultInfo _1)
		: this()
	{
		BasicResultInfo_ = ((_1.BasicResultInfo_ != null) ? _1.BasicResultInfo_.Clone() : null);
		GameInfo_ = ((_1.GameInfo_ != null) ? _1.GameInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateGameStartResultInfo Clone()
	{
		return new ProTearlessGateGameStartResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTearlessGateGameStartResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateGameStartResultInfo _1)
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
		if (!object.Equals(GameInfo, _1.GameInfo))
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
		if (GameInfo_ != null)
		{
			num ^= GameInfo.GetHashCode();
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
		if (GameInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(GameInfo);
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
		if (GameInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GameInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateGameStartResultInfo _1)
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
		if (_1.GameInfo_ != null)
		{
			if (GameInfo_ == null)
			{
				GameInfo_ = new ProTearlessGateGameInfo();
			}
			GameInfo.MergeFrom(_1.GameInfo);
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
				if (GameInfo_ == null)
				{
					GameInfo_ = new ProTearlessGateGameInfo();
				}
				_1.ReadMessage(GameInfo_);
				break;
			}
		}
	}
}
