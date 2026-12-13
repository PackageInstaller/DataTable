using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProDunHuangMuralInfo : IMessage<ProDunHuangMuralInfo>, IMessage, IEquatable<ProDunHuangMuralInfo>, IDeepCloneable<ProDunHuangMuralInfo>
{
	private static readonly MessageParser<ProDunHuangMuralInfo> _parser = new MessageParser<ProDunHuangMuralInfo>(() => new ProDunHuangMuralInfo());

	private UnknownFieldSet _unknownFields;

	public const int UnlockedColorsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_UnlockedColors_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> UnlockedColors_ = new RepeatedField<int>();

	public const int PaintRegionInfosFieldNumber = 2;

	private static readonly FieldCodec<ProDunHuangMuralRegionInfo> _repeated_PaintRegionInfos_codec = FieldCodec.ForMessage(18u, ProDunHuangMuralRegionInfo.Parser);

	private readonly RepeatedField<ProDunHuangMuralRegionInfo> PaintRegionInfos_ = new RepeatedField<ProDunHuangMuralRegionInfo>();

	public const int SharedMuralIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_SharedMuralIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> SharedMuralIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProDunHuangMuralInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DunHuangMuralReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockedColors => UnlockedColors_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDunHuangMuralRegionInfo> PaintRegionInfos => PaintRegionInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SharedMuralIds => SharedMuralIds_;

	[DebuggerNonUserCode]
	public ProDunHuangMuralInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProDunHuangMuralInfo(ProDunHuangMuralInfo _1)
		: this()
	{
		UnlockedColors_ = _1.UnlockedColors_.Clone();
		PaintRegionInfos_ = _1.PaintRegionInfos_.Clone();
		SharedMuralIds_ = _1.SharedMuralIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProDunHuangMuralInfo Clone()
	{
		return new ProDunHuangMuralInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProDunHuangMuralInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProDunHuangMuralInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!UnlockedColors_.Equals(_1.UnlockedColors_))
		{
			return false;
		}
		if (!PaintRegionInfos_.Equals(_1.PaintRegionInfos_))
		{
			return false;
		}
		if (!SharedMuralIds_.Equals(_1.SharedMuralIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= UnlockedColors_.GetHashCode();
		num ^= PaintRegionInfos_.GetHashCode();
		num ^= SharedMuralIds_.GetHashCode();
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
		UnlockedColors_.WriteTo(_1, _repeated_UnlockedColors_codec);
		PaintRegionInfos_.WriteTo(_1, _repeated_PaintRegionInfos_codec);
		SharedMuralIds_.WriteTo(_1, _repeated_SharedMuralIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += UnlockedColors_.CalculateSize(_repeated_UnlockedColors_codec);
		num += PaintRegionInfos_.CalculateSize(_repeated_PaintRegionInfos_codec);
		num += SharedMuralIds_.CalculateSize(_repeated_SharedMuralIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProDunHuangMuralInfo _1)
	{
		if (_1 != null)
		{
			UnlockedColors_.Add(_1.UnlockedColors_);
			PaintRegionInfos_.Add(_1.PaintRegionInfos_);
			SharedMuralIds_.Add(_1.SharedMuralIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
			case 10u:
				UnlockedColors_.AddEntriesFrom(_1, _repeated_UnlockedColors_codec);
				break;
			case 18u:
				PaintRegionInfos_.AddEntriesFrom(_1, _repeated_PaintRegionInfos_codec);
				break;
			case 24u:
			case 26u:
				SharedMuralIds_.AddEntriesFrom(_1, _repeated_SharedMuralIds_codec);
				break;
			}
		}
	}
}
