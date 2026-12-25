using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharacterSkinReClaimActivityInfo : IMessage<ProCharacterSkinReClaimActivityInfo>, IMessage, IEquatable<ProCharacterSkinReClaimActivityInfo>, IDeepCloneable<ProCharacterSkinReClaimActivityInfo>
{
	private static readonly MessageParser<ProCharacterSkinReClaimActivityInfo> _parser = new MessageParser<ProCharacterSkinReClaimActivityInfo>(() => new ProCharacterSkinReClaimActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int ClaimedFieldNumber = 1;

	private bool Claimed_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCharacterSkinReClaimActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(168);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool Claimed
	{
		get
		{
			return Claimed_;
		}
		set
		{
			Claimed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCharacterSkinReClaimActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCharacterSkinReClaimActivityInfo(ProCharacterSkinReClaimActivityInfo p1)
		: this()
	{
		Claimed_ = p1.Claimed_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharacterSkinReClaimActivityInfo Clone()
	{
		return new ProCharacterSkinReClaimActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCharacterSkinReClaimActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharacterSkinReClaimActivityInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Claimed != p1.Claimed)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Claimed)
		{
			num ^= Claimed.GetHashCode();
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
		if (Claimed)
		{
			p1.WriteRawTag(8);
			p1.WriteBool(Claimed);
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
		if (Claimed)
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
	public void MergeFrom(ProCharacterSkinReClaimActivityInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Claimed)
			{
				Claimed = p1.Claimed;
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
				Claimed = p1.ReadBool();
			}
		}
	}
}
