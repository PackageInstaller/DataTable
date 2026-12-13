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
	public ProCharacterSkinReClaimActivityInfo(ProCharacterSkinReClaimActivityInfo _1)
		: this()
	{
		Claimed_ = _1.Claimed_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharacterSkinReClaimActivityInfo Clone()
	{
		return new ProCharacterSkinReClaimActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCharacterSkinReClaimActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharacterSkinReClaimActivityInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Claimed != _1.Claimed)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Claimed)
		{
			_1.WriteRawTag(8);
			_1.WriteBool(Claimed);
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
	public void MergeFrom(ProCharacterSkinReClaimActivityInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Claimed)
			{
				Claimed = _1.Claimed;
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
				Claimed = _1.ReadBool();
			}
		}
	}
}
