using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TearlessGateSyncDataNtf : IMessage<TearlessGateSyncDataNtf>, IMessage, IEquatable<TearlessGateSyncDataNtf>, IDeepCloneable<TearlessGateSyncDataNtf>
{
	private static readonly MessageParser<TearlessGateSyncDataNtf> _parser = new MessageParser<TearlessGateSyncDataNtf>(() => new TearlessGateSyncDataNtf());

	private UnknownFieldSet _unknownFields;

	public const int GameInfoFieldNumber = 1;

	private ProTearlessGateGameInfo GameInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<TearlessGateSyncDataNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(57);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public TearlessGateSyncDataNtf()
	{
	}

	[DebuggerNonUserCode]
	public TearlessGateSyncDataNtf(TearlessGateSyncDataNtf p1)
		: this()
	{
		GameInfo_ = ((p1.GameInfo_ != null) ? p1.GameInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateSyncDataNtf Clone()
	{
		return new TearlessGateSyncDataNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TearlessGateSyncDataNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateSyncDataNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(GameInfo, p1.GameInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (GameInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(GameInfo);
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
	public void MergeFrom(TearlessGateSyncDataNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.GameInfo_ != null)
		{
			if (GameInfo_ == null)
			{
				GameInfo_ = new ProTearlessGateGameInfo();
			}
			GameInfo.MergeFrom(p1.GameInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				continue;
			}
			if (GameInfo_ == null)
			{
				GameInfo_ = new ProTearlessGateGameInfo();
			}
			p1.ReadMessage(GameInfo_);
		}
	}
}
