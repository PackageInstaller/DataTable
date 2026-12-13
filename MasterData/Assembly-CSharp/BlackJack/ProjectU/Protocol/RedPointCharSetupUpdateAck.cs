using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RedPointCharSetupUpdateAck : IMessage<RedPointCharSetupUpdateAck>, IMessage, IEquatable<RedPointCharSetupUpdateAck>, IDeepCloneable<RedPointCharSetupUpdateAck>
{
	private static readonly MessageParser<RedPointCharSetupUpdateAck> _parser = new MessageParser<RedPointCharSetupUpdateAck>(() => new RedPointCharSetupUpdateAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int UpdateInfoFieldNumber = 2;

	private ProRedPointCharSetUpInfo UpdateInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<RedPointCharSetupUpdateAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RedPointReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRedPointCharSetUpInfo UpdateInfo
	{
		get
		{
			return UpdateInfo_;
		}
		set
		{
			UpdateInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RedPointCharSetupUpdateAck()
	{
	}

	[DebuggerNonUserCode]
	public RedPointCharSetupUpdateAck(RedPointCharSetupUpdateAck _1)
		: this()
	{
		Result_ = _1.Result_;
		UpdateInfo_ = ((_1.UpdateInfo_ != null) ? _1.UpdateInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RedPointCharSetupUpdateAck Clone()
	{
		return new RedPointCharSetupUpdateAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RedPointCharSetupUpdateAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(RedPointCharSetupUpdateAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (!object.Equals(UpdateInfo, _1.UpdateInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (UpdateInfo_ != null)
		{
			num ^= UpdateInfo.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (UpdateInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(UpdateInfo);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (UpdateInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UpdateInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RedPointCharSetupUpdateAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.UpdateInfo_ != null)
		{
			if (UpdateInfo_ == null)
			{
				UpdateInfo_ = new ProRedPointCharSetUpInfo();
			}
			UpdateInfo.MergeFrom(_1.UpdateInfo);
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
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 18u:
				if (UpdateInfo_ == null)
				{
					UpdateInfo_ = new ProRedPointCharSetUpInfo();
				}
				_1.ReadMessage(UpdateInfo_);
				break;
			}
		}
	}
}
