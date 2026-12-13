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
	public ProHotSpringGameStatisticInfo(ProHotSpringGameStatisticInfo _1)
		: this()
	{
		Score_ = _1.Score_;
		RoleInfos_ = _1.RoleInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHotSpringGameStatisticInfo Clone()
	{
		return new ProHotSpringGameStatisticInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProHotSpringGameStatisticInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHotSpringGameStatisticInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		if (!RoleInfos_.Equals(_1.RoleInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Score != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Score);
		}
		RoleInfos_.WriteTo(_1, _repeated_RoleInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProHotSpringGameStatisticInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Score != 0)
			{
				Score = _1.Score;
			}
			RoleInfos_.Add(_1.RoleInfos_);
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
				Score = _1.ReadInt32();
				break;
			case 18u:
				RoleInfos_.AddEntriesFrom(_1, _repeated_RoleInfos_codec);
				break;
			}
		}
	}
}
