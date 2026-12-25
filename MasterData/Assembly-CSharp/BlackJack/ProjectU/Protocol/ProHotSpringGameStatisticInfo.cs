using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProHotSpringGameStatisticInfo : IMessage<ProHotSpringGameStatisticInfo>, IMessage, IEquatable<ProHotSpringGameStatisticInfo>, IDeepCloneable<ProHotSpringGameStatisticInfo>
{
	private static readonly MessageParser<ProHotSpringGameStatisticInfo> _parser = new MessageParser<ProHotSpringGameStatisticInfo>(() => new ProHotSpringGameStatisticInfo());

	private UnknownFieldSet _unknownFields;

	public const int ScoreFieldNumber = 1;

	private int Score_;

	public const int RoleInfosFieldNumber = 2;

	private static readonly FieldCodec<ProHotSpringRoleInteractInfo> _repeated_RoleInfos_codec = FieldCodec.ForMessage(18u, ProHotSpringRoleInteractInfo.Parser);

	private readonly RepeatedField<ProHotSpringRoleInteractInfo> RoleInfos_ = new RepeatedField<ProHotSpringRoleInteractInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProHotSpringGameStatisticInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HotSpringReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProHotSpringRoleInteractInfo> RoleInfos => RoleInfos_;

	[DebuggerNonUserCode]
	public ProHotSpringGameStatisticInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProHotSpringGameStatisticInfo(ProHotSpringGameStatisticInfo p1)
		: this()
	{
		Score_ = p1.Score_;
		RoleInfos_ = p1.RoleInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHotSpringGameStatisticInfo Clone()
	{
		return new ProHotSpringGameStatisticInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProHotSpringGameStatisticInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHotSpringGameStatisticInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (!RoleInfos_.Equals(p1.RoleInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		num ^= RoleInfos_.GetHashCode();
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
		if (Score != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Score);
		}
		RoleInfos_.WriteTo(p1, _repeated_RoleInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		num += RoleInfos_.CalculateSize(_repeated_RoleInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProHotSpringGameStatisticInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Score != 0)
			{
				Score = p1.Score;
			}
			RoleInfos_.Add(p1.RoleInfos_);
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
				Score = p1.ReadInt32();
				break;
			case 18u:
				RoleInfos_.AddEntriesFrom(p1, _repeated_RoleInfos_codec);
				break;
			}
		}
	}
}
