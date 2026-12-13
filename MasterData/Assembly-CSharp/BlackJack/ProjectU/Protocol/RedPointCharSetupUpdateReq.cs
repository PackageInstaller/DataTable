using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RedPointCharSetupUpdateReq : IMessage<RedPointCharSetupUpdateReq>, IMessage, IEquatable<RedPointCharSetupUpdateReq>, IDeepCloneable<RedPointCharSetupUpdateReq>
{
	private static readonly MessageParser<RedPointCharSetupUpdateReq> _parser = new MessageParser<RedPointCharSetupUpdateReq>(() => new RedPointCharSetupUpdateReq());

	private UnknownFieldSet _unknownFields;

	public const int UpdateInfoFieldNumber = 2;

	private ProRedPointCharSetUpInfo UpdateInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<RedPointCharSetupUpdateReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RedPointReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public RedPointCharSetupUpdateReq()
	{
	}

	[DebuggerNonUserCode]
	public RedPointCharSetupUpdateReq(RedPointCharSetupUpdateReq _1)
		: this()
	{
		UpdateInfo_ = ((_1.UpdateInfo_ != null) ? _1.UpdateInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RedPointCharSetupUpdateReq Clone()
	{
		return new RedPointCharSetupUpdateReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RedPointCharSetupUpdateReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(RedPointCharSetupUpdateReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
	public void MergeFrom(RedPointCharSetupUpdateReq _1)
	{
		if (_1 == null)
		{
			return;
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
			if (num != 18)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				continue;
			}
			if (UpdateInfo_ == null)
			{
				UpdateInfo_ = new ProRedPointCharSetUpInfo();
			}
			_1.ReadMessage(UpdateInfo_);
		}
	}
}
