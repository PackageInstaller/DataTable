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
	public ProShareOperationalActivity(ProShareOperationalActivity p1)
		: this()
	{
		IsAlreadyShared_ = p1.IsAlreadyShared_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProShareOperationalActivity Clone()
	{
		return new ProShareOperationalActivity(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProShareOperationalActivity);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProShareOperationalActivity p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (IsAlreadyShared != p1.IsAlreadyShared)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (IsAlreadyShared)
		{
			p1.WriteRawTag(8);
			p1.WriteBool(IsAlreadyShared);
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
	public void MergeFrom(ProShareOperationalActivity p1)
	{
		if (p1 != null)
		{
			if (p1.IsAlreadyShared)
			{
				IsAlreadyShared = p1.IsAlreadyShared;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				IsAlreadyShared = p1.ReadBool();
			}
		}
	}
}
