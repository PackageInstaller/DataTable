using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HiddenCharacterSkinsChangeNtf : IMessage<HiddenCharacterSkinsChangeNtf>, IMessage, IEquatable<HiddenCharacterSkinsChangeNtf>, IDeepCloneable<HiddenCharacterSkinsChangeNtf>
{
	private static readonly MessageParser<HiddenCharacterSkinsChangeNtf> _parser = new MessageParser<HiddenCharacterSkinsChangeNtf>(() => new HiddenCharacterSkinsChangeNtf());

	private UnknownFieldSet _unknownFields;

	public const int HiddenCharacterSkinsFieldNumber = 1;

	private static readonly FieldCodec<HiddenCharacterSkinInfo> _repeated_HiddenCharacterSkins_codec = FieldCodec.ForMessage(10u, HiddenCharacterSkinInfo.Parser);

	private readonly RepeatedField<HiddenCharacterSkinInfo> HiddenCharacterSkins_ = new RepeatedField<HiddenCharacterSkinInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<HiddenCharacterSkinsChangeNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(100);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<HiddenCharacterSkinInfo> HiddenCharacterSkins => HiddenCharacterSkins_;

	[DebuggerNonUserCode]
	public HiddenCharacterSkinsChangeNtf()
	{
	}

	[DebuggerNonUserCode]
	public HiddenCharacterSkinsChangeNtf(HiddenCharacterSkinsChangeNtf p1)
		: this()
	{
		HiddenCharacterSkins_ = p1.HiddenCharacterSkins_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HiddenCharacterSkinsChangeNtf Clone()
	{
		return new HiddenCharacterSkinsChangeNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HiddenCharacterSkinsChangeNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(HiddenCharacterSkinsChangeNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!HiddenCharacterSkins_.Equals(p1.HiddenCharacterSkins_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HiddenCharacterSkins_.GetHashCode();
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
		HiddenCharacterSkins_.WriteTo(p1, _repeated_HiddenCharacterSkins_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += HiddenCharacterSkins_.CalculateSize(_repeated_HiddenCharacterSkins_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HiddenCharacterSkinsChangeNtf p1)
	{
		if (p1 != null)
		{
			HiddenCharacterSkins_.Add(p1.HiddenCharacterSkins_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			}
			else
			{
				HiddenCharacterSkins_.AddEntriesFrom(p1, _repeated_HiddenCharacterSkins_codec);
			}
		}
	}
}
