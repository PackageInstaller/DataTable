using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProShareOperationalActivity : IMessage<ProShareOperationalActivity>, IMessage, IEquatable<ProShareOperationalActivity>, IDeepCloneable<ProShareOperationalActivity>
{
	private static readonly MessageParser<ProShareOperationalActivity> _parser = new MessageParser<ProShareOperationalActivity>(() => new ProShareOperationalActivity());

	private UnknownFieldSet _unknownFields;

	public const int IsAlreadySharedFieldNumber = 1;

	private bool IsAlreadyShared_;

	[DebuggerNonUserCode]
	public static MessageParser<ProShareOperationalActivity> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(152);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool IsAlreadyShared
	{
		get
		{
			return IsAlreadyShared_;
		}
		set
		{
			IsAlreadyShared_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProShareOperationalActivity()
	{
	}

	[DebuggerNonUserCode]
	public ProShareOperationalActivity(ProShareOperationalActivity _1)
		: this()
	{
		IsAlreadyShared_ = _1.IsAlreadyShared_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProShareOperationalActivity Clone()
	{
		return new ProShareOperationalActivity(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProShareOperationalActivity);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProShareOperationalActivity _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (IsAlreadyShared != _1.IsAlreadyShared)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IsAlreadyShared)
		{
			num ^= IsAlreadyShared.GetHashCode();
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
		if (IsAlreadyShared)
		{
			_1.WriteRawTag(8);
			_1.WriteBool(IsAlreadyShared);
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
		if (IsAlreadyShared)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProShareOperationalActivity _1)
	{
		if (_1 != null)
		{
			if (_1.IsAlreadyShared)
			{
				IsAlreadyShared = _1.IsAlreadyShared;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				IsAlreadyShared = _1.ReadBool();
			}
		}
	}
}
