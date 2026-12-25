using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomeSceneObjectGiftRefreshNtf : IMessage<HomeSceneObjectGiftRefreshNtf>, IMessage, IEquatable<HomeSceneObjectGiftRefreshNtf>, IDeepCloneable<HomeSceneObjectGiftRefreshNtf>
{
	private static readonly MessageParser<HomeSceneObjectGiftRefreshNtf> _parser = new MessageParser<HomeSceneObjectGiftRefreshNtf>(() => new HomeSceneObjectGiftRefreshNtf());

	private UnknownFieldSet _unknownFields;

	public const int PosTypesFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_PosTypes_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> PosTypes_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<HomeSceneObjectGiftRefreshNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(57);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> PosTypes => PosTypes_;

	[DebuggerNonUserCode]
	public HomeSceneObjectGiftRefreshNtf()
	{
	}

	[DebuggerNonUserCode]
	public HomeSceneObjectGiftRefreshNtf(HomeSceneObjectGiftRefreshNtf p1)
		: this()
	{
		PosTypes_ = p1.PosTypes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeSceneObjectGiftRefreshNtf Clone()
	{
		return new HomeSceneObjectGiftRefreshNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HomeSceneObjectGiftRefreshNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeSceneObjectGiftRefreshNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!PosTypes_.Equals(p1.PosTypes_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PosTypes_.GetHashCode();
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
		PosTypes_.WriteTo(p1, _repeated_PosTypes_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += PosTypes_.CalculateSize(_repeated_PosTypes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomeSceneObjectGiftRefreshNtf p1)
	{
		if (p1 != null)
		{
			PosTypes_.Add(p1.PosTypes_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				PosTypes_.AddEntriesFrom(p1, _repeated_PosTypes_codec);
			}
		}
	}
}
