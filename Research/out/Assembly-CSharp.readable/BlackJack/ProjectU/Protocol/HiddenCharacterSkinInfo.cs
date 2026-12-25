using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HiddenCharacterSkinInfo : IMessage<HiddenCharacterSkinInfo>, IMessage, IEquatable<HiddenCharacterSkinInfo>, IDeepCloneable<HiddenCharacterSkinInfo>
{
	private static readonly MessageParser<HiddenCharacterSkinInfo> _parser = new MessageParser<HiddenCharacterSkinInfo>(() => new HiddenCharacterSkinInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int SkinIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_SkinIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> SkinIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<HiddenCharacterSkinInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(391);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SkinIds => SkinIds_;

	[DebuggerNonUserCode]
	public HiddenCharacterSkinInfo()
	{
	}

	[DebuggerNonUserCode]
	public HiddenCharacterSkinInfo(HiddenCharacterSkinInfo p1)
		: this()
	{
		CharId_ = p1.CharId_;
		SkinIds_ = p1.SkinIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HiddenCharacterSkinInfo Clone()
	{
		return new HiddenCharacterSkinInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HiddenCharacterSkinInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(HiddenCharacterSkinInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (!SkinIds_.Equals(p1.SkinIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		num ^= SkinIds_.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		SkinIds_.WriteTo(p1, _repeated_SkinIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		num += SkinIds_.CalculateSize(_repeated_SkinIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HiddenCharacterSkinInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			SkinIds_.Add(p1.SkinIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				CharId = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				SkinIds_.AddEntriesFrom(p1, _repeated_SkinIds_codec);
				break;
			}
		}
	}
}
