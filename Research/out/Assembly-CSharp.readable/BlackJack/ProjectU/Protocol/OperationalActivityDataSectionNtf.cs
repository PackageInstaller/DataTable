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
	public OperationalActivityDataSectionNtf(OperationalActivityDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		Infos_ = p1.Infos_.Clone();
		CompletedDisposableActivitiesConfIds_ = p1.CompletedDisposableActivitiesConfIds_.Clone();
		IsBackFlowClosed_ = p1.IsBackFlowClosed_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public OperationalActivityDataSectionNtf Clone()
	{
		return new OperationalActivityDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as OperationalActivityDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(OperationalActivityDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (!Infos_.Equals(p1.Infos_))
		{
			return false;
		}
		if (!CompletedDisposableActivitiesConfIds_.Equals(p1.CompletedDisposableActivitiesConfIds_))
		{
			return false;
		}
		if (IsBackFlowClosed != p1.IsBackFlowClosed)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Version);
		}
		Infos_.WriteTo(p1, _repeated_Infos_codec);
		CompletedDisposableActivitiesConfIds_.WriteTo(p1, _repeated_CompletedDisposableActivitiesConfIds_codec);
		if (IsBackFlowClosed)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsBackFlowClosed);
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
	public void MergeFrom(OperationalActivityDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			Infos_.Add(p1.Infos_);
			CompletedDisposableActivitiesConfIds_.Add(p1.CompletedDisposableActivitiesConfIds_);
			if (p1.IsBackFlowClosed)
			{
				IsBackFlowClosed = p1.IsBackFlowClosed;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Version = p1.ReadInt32();
				break;
			case 18u:
				Infos_.AddEntriesFrom(p1, _repeated_Infos_codec);
				break;
			case 24u:
			case 26u:
				CompletedDisposableActivitiesConfIds_.AddEntriesFrom(p1, _repeated_CompletedDisposableActivitiesConfIds_codec);
				break;
			case 32u:
				IsBackFlowClosed = p1.ReadBool();
				break;
			}
		}
	}
}
