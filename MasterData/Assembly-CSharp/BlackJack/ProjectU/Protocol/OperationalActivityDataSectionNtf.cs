using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class OperationalActivityDataSectionNtf : IMessage<OperationalActivityDataSectionNtf>, IMessage, IEquatable<OperationalActivityDataSectionNtf>, IDeepCloneable<OperationalActivityDataSectionNtf>
{
	private static readonly MessageParser<OperationalActivityDataSectionNtf> _parser = new MessageParser<OperationalActivityDataSectionNtf>(() => new OperationalActivityDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	public const int InfosFieldNumber = 2;

	private static readonly FieldCodec<ProOperationalActivityInfo> _repeated_Infos_codec = FieldCodec.ForMessage(18u, ProOperationalActivityInfo.Parser);

	private readonly RepeatedField<ProOperationalActivityInfo> Infos_ = new RepeatedField<ProOperationalActivityInfo>();

	public const int CompletedDisposableActivitiesConfIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CompletedDisposableActivitiesConfIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> CompletedDisposableActivitiesConfIds_ = new RepeatedField<int>();

	public const int IsBackFlowClosedFieldNumber = 4;

	private bool IsBackFlowClosed_;

	[DebuggerNonUserCode]
	public static MessageParser<OperationalActivityDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProOperationalActivityInfo> Infos => Infos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CompletedDisposableActivitiesConfIds => CompletedDisposableActivitiesConfIds_;

	[DebuggerNonUserCode]
	public bool IsBackFlowClosed
	{
		get
		{
			return IsBackFlowClosed_;
		}
		set
		{
			IsBackFlowClosed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public OperationalActivityDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public OperationalActivityDataSectionNtf(OperationalActivityDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		Infos_ = _1.Infos_.Clone();
		CompletedDisposableActivitiesConfIds_ = _1.CompletedDisposableActivitiesConfIds_.Clone();
		IsBackFlowClosed_ = _1.IsBackFlowClosed_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public OperationalActivityDataSectionNtf Clone()
	{
		return new OperationalActivityDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as OperationalActivityDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(OperationalActivityDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (!Infos_.Equals(_1.Infos_))
		{
			return false;
		}
		if (!CompletedDisposableActivitiesConfIds_.Equals(_1.CompletedDisposableActivitiesConfIds_))
		{
			return false;
		}
		if (IsBackFlowClosed != _1.IsBackFlowClosed)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		num ^= Infos_.GetHashCode();
		num ^= CompletedDisposableActivitiesConfIds_.GetHashCode();
		if (IsBackFlowClosed)
		{
			num ^= IsBackFlowClosed.GetHashCode();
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
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Version);
		}
		Infos_.WriteTo(_1, _repeated_Infos_codec);
		CompletedDisposableActivitiesConfIds_.WriteTo(_1, _repeated_CompletedDisposableActivitiesConfIds_codec);
		if (IsBackFlowClosed)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsBackFlowClosed);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		num += Infos_.CalculateSize(_repeated_Infos_codec);
		num += CompletedDisposableActivitiesConfIds_.CalculateSize(_repeated_CompletedDisposableActivitiesConfIds_codec);
		if (IsBackFlowClosed)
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
	public void MergeFrom(OperationalActivityDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			Infos_.Add(_1.Infos_);
			CompletedDisposableActivitiesConfIds_.Add(_1.CompletedDisposableActivitiesConfIds_);
			if (_1.IsBackFlowClosed)
			{
				IsBackFlowClosed = _1.IsBackFlowClosed;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Version = _1.ReadInt32();
				break;
			case 18u:
				Infos_.AddEntriesFrom(_1, _repeated_Infos_codec);
				break;
			case 24u:
			case 26u:
				CompletedDisposableActivitiesConfIds_.AddEntriesFrom(_1, _repeated_CompletedDisposableActivitiesConfIds_codec);
				break;
			case 32u:
				IsBackFlowClosed = _1.ReadBool();
				break;
			}
		}
	}
}
