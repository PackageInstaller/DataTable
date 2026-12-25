using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulAddExpReq : IMessage<SoulAddExpReq>, IMessage, IEquatable<SoulAddExpReq>, IDeepCloneable<SoulAddExpReq>
{
	private static readonly MessageParser<SoulAddExpReq> _parser = new MessageParser<SoulAddExpReq>(() => new SoulAddExpReq());

	private UnknownFieldSet _unknownFields;

	public const int PrincipalSoulInstanceIdFieldNumber = 1;

	private long PrincipalSoulInstanceId_;

	public const int CommonMaterialsFieldNumber = 2;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_CommonMaterials_codec = FieldCodec.ForMessage(18u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> CommonMaterials_ = new RepeatedField<ProBagItemInfo>();

	public const int SoulMaterialInstanceIdsFieldNumber = 3;

	private static readonly FieldCodec<long> _repeated_SoulMaterialInstanceIds_codec = FieldCodec.ForInt64(26u);

	private readonly RepeatedField<long> SoulMaterialInstanceIds_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	public static MessageParser<SoulAddExpReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long PrincipalSoulInstanceId
	{
		get
		{
			return PrincipalSoulInstanceId_;
		}
		set
		{
			PrincipalSoulInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> CommonMaterials => CommonMaterials_;

	[DebuggerNonUserCode]
	public RepeatedField<long> SoulMaterialInstanceIds => SoulMaterialInstanceIds_;

	[DebuggerNonUserCode]
	public SoulAddExpReq()
	{
	}

	[DebuggerNonUserCode]
	public SoulAddExpReq(SoulAddExpReq p1)
		: this()
	{
		PrincipalSoulInstanceId_ = p1.PrincipalSoulInstanceId_;
		CommonMaterials_ = p1.CommonMaterials_.Clone();
		SoulMaterialInstanceIds_ = p1.SoulMaterialInstanceIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulAddExpReq Clone()
	{
		return new SoulAddExpReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulAddExpReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulAddExpReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PrincipalSoulInstanceId != p1.PrincipalSoulInstanceId)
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
		if (PrincipalSoulInstanceId != 0L)
		{
			num ^= PrincipalSoulInstanceId.GetHashCode();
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
		if (PrincipalSoulInstanceId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteInt64(PrincipalSoulInstanceId);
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
		if (PrincipalSoulInstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PrincipalSoulInstanceId);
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
	public void MergeFrom(SoulAddExpReq p1)
	{
		if (p1 != null)
		{
			if (p1.PrincipalSoulInstanceId != 0L)
			{
				PrincipalSoulInstanceId = p1.PrincipalSoulInstanceId;
			}
			CommonMaterials_.Add(p1.CommonMaterials_);
			SoulMaterialInstanceIds_.Add(p1.SoulMaterialInstanceIds_);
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
				PrincipalSoulInstanceId = p1.ReadInt64();
				break;
			case 18u:
				CommonMaterials_.AddEntriesFrom(p1, _repeated_CommonMaterials_codec);
				break;
			case 24u:
			case 26u:
				SoulMaterialInstanceIds_.AddEntriesFrom(p1, _repeated_SoulMaterialInstanceIds_codec);
				break;
			}
		}
	}
}
