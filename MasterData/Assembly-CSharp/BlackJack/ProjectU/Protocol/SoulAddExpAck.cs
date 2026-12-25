using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulAddExpAck : IMessage<SoulAddExpAck>, IMessage, IEquatable<SoulAddExpAck>, IDeepCloneable<SoulAddExpAck>
{
	private static readonly MessageParser<SoulAddExpAck> _parser = new MessageParser<SoulAddExpAck>(() => new SoulAddExpAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int PrincipalSoulFieldNumber = 2;

	private ProBagItemInfo PrincipalSoul_;

	public const int CommonMaterialsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_CommonMaterials_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> CommonMaterials_ = new RepeatedField<ProBagItemInfo>();

	public const int SoulMaterialInstanceIdsFieldNumber = 4;

	private static readonly FieldCodec<long> _repeated_SoulMaterialInstanceIds_codec = FieldCodec.ForInt64(34u);

	private readonly RepeatedField<long> SoulMaterialInstanceIds_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	public static MessageParser<SoulAddExpAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(3);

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
	public ProBagItemInfo PrincipalSoul
	{
		get
		{
			return PrincipalSoul_;
		}
		set
		{
			PrincipalSoul_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> CommonMaterials => CommonMaterials_;

	[DebuggerNonUserCode]
	public RepeatedField<long> SoulMaterialInstanceIds => SoulMaterialInstanceIds_;

	[DebuggerNonUserCode]
	public SoulAddExpAck()
	{
	}

	[DebuggerNonUserCode]
	public SoulAddExpAck(SoulAddExpAck p1)
		: this()
	{
		Result_ = p1.Result_;
		PrincipalSoul_ = ((p1.PrincipalSoul_ != null) ? p1.PrincipalSoul_.Clone() : null);
		CommonMaterials_ = p1.CommonMaterials_.Clone();
		SoulMaterialInstanceIds_ = p1.SoulMaterialInstanceIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulAddExpAck Clone()
	{
		return new SoulAddExpAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulAddExpAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulAddExpAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (!object.Equals(PrincipalSoul, p1.PrincipalSoul))
		{
			return false;
		}
		if (!CommonMaterials_.Equals(p1.CommonMaterials_))
		{
			return false;
		}
		if (!SoulMaterialInstanceIds_.Equals(p1.SoulMaterialInstanceIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (PrincipalSoul_ != null)
		{
			num ^= PrincipalSoul.GetHashCode();
		}
		num ^= CommonMaterials_.GetHashCode();
		num ^= SoulMaterialInstanceIds_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (PrincipalSoul_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(PrincipalSoul);
		}
		CommonMaterials_.WriteTo(p1, _repeated_CommonMaterials_codec);
		SoulMaterialInstanceIds_.WriteTo(p1, _repeated_SoulMaterialInstanceIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
		if (PrincipalSoul_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PrincipalSoul);
		}
		num += CommonMaterials_.CalculateSize(_repeated_CommonMaterials_codec);
		num += SoulMaterialInstanceIds_.CalculateSize(_repeated_SoulMaterialInstanceIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulAddExpAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.PrincipalSoul_ != null)
		{
			if (PrincipalSoul_ == null)
			{
				PrincipalSoul_ = new ProBagItemInfo();
			}
			PrincipalSoul.MergeFrom(p1.PrincipalSoul);
		}
		CommonMaterials_.Add(p1.CommonMaterials_);
		SoulMaterialInstanceIds_.Add(p1.SoulMaterialInstanceIds_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				Result = p1.ReadInt32();
				break;
			case 18u:
				if (PrincipalSoul_ == null)
				{
					PrincipalSoul_ = new ProBagItemInfo();
				}
				p1.ReadMessage(PrincipalSoul_);
				break;
			case 26u:
				CommonMaterials_.AddEntriesFrom(p1, _repeated_CommonMaterials_codec);
				break;
			case 32u:
			case 34u:
				SoulMaterialInstanceIds_.AddEntriesFrom(p1, _repeated_SoulMaterialInstanceIds_codec);
				break;
			}
		}
	}
}
