using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMomentOfCooperateDelegateMission : IMessage<ProMomentOfCooperateDelegateMission>, IMessage, IEquatable<ProMomentOfCooperateDelegateMission>, IDeepCloneable<ProMomentOfCooperateDelegateMission>
{
	private static readonly MessageParser<ProMomentOfCooperateDelegateMission> _parser = new MessageParser<ProMomentOfCooperateDelegateMission>(() => new ProMomentOfCooperateDelegateMission());

	private UnknownFieldSet _unknownFields;

	public const int DelegateMissionIdFieldNumber = 1;

	private int DelegateMissionId_;

	public const int AssistUserFieldNumber = 2;

	private string AssistUser_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ProMomentOfCooperateDelegateMission> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int DelegateMissionId
	{
		get
		{
			return DelegateMissionId_;
		}
		set
		{
			DelegateMissionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string AssistUser
	{
		get
		{
			return AssistUser_;
		}
		set
		{
			AssistUser_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProMomentOfCooperateDelegateMission()
	{
	}

	[DebuggerNonUserCode]
	public ProMomentOfCooperateDelegateMission(ProMomentOfCooperateDelegateMission _1)
		: this()
	{
		DelegateMissionId_ = _1.DelegateMissionId_;
		AssistUser_ = _1.AssistUser_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMomentOfCooperateDelegateMission Clone()
	{
		return new ProMomentOfCooperateDelegateMission(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProMomentOfCooperateDelegateMission);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMomentOfCooperateDelegateMission _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (DelegateMissionId != _1.DelegateMissionId)
		{
			return false;
		}
		if (AssistUser != _1.AssistUser)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DelegateMissionId != 0)
		{
			num ^= DelegateMissionId.GetHashCode();
		}
		if (AssistUser.Length != 0)
		{
			num ^= AssistUser.GetHashCode();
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
		if (DelegateMissionId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(DelegateMissionId);
		}
		if (AssistUser.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(AssistUser);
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
		if (DelegateMissionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DelegateMissionId);
		}
		if (AssistUser.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AssistUser);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProMomentOfCooperateDelegateMission _1)
	{
		if (_1 != null)
		{
			if (_1.DelegateMissionId != 0)
			{
				DelegateMissionId = _1.DelegateMissionId;
			}
			if (_1.AssistUser.Length != 0)
			{
				AssistUser = _1.AssistUser;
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
				DelegateMissionId = _1.ReadInt32();
				break;
			case 18u:
				AssistUser = _1.ReadString();
				break;
			}
		}
	}
}
