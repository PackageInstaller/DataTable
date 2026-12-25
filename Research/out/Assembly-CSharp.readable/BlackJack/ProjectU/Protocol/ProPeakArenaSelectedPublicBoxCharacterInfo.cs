using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaSelectedPublicBoxCharacterInfo : IMessage<ProPeakArenaSelectedPublicBoxCharacterInfo>, IMessage, IEquatable<ProPeakArenaSelectedPublicBoxCharacterInfo>, IDeepCloneable<ProPeakArenaSelectedPublicBoxCharacterInfo>
{
	private static readonly MessageParser<ProPeakArenaSelectedPublicBoxCharacterInfo> _parser = new MessageParser<ProPeakArenaSelectedPublicBoxCharacterInfo>(() => new ProPeakArenaSelectedPublicBoxCharacterInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int CharInstanceFieldNumber = 2;

	private ProCharInstanceInfo CharInstance_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaSelectedPublicBoxCharacterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProCharInstanceInfo CharInstance
	{
		get
		{
			return CharInstance_;
		}
		set
		{
			CharInstance_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaSelectedPublicBoxCharacterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaSelectedPublicBoxCharacterInfo(ProPeakArenaSelectedPublicBoxCharacterInfo p1)
		: this()
	{
		UserId_ = p1.UserId_;
		CharInstance_ = ((p1.CharInstance_ != null) ? p1.CharInstance_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaSelectedPublicBoxCharacterInfo Clone()
	{
		return new ProPeakArenaSelectedPublicBoxCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPeakArenaSelectedPublicBoxCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaSelectedPublicBoxCharacterInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (!object.Equals(CharInstance, p1.CharInstance))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (CharInstance_ != null)
		{
			num ^= CharInstance.GetHashCode();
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
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(UserId);
		}
		if (CharInstance_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(CharInstance);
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
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (CharInstance_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CharInstance);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaSelectedPublicBoxCharacterInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.UserId.Length != 0)
		{
			UserId = p1.UserId;
		}
		if (p1.CharInstance_ != null)
		{
			if (CharInstance_ == null)
			{
				CharInstance_ = new ProCharInstanceInfo();
			}
			CharInstance.MergeFrom(p1.CharInstance);
		}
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
			case 10u:
				UserId = p1.ReadString();
				break;
			case 18u:
				if (CharInstance_ == null)
				{
					CharInstance_ = new ProCharInstanceInfo();
				}
				p1.ReadMessage(CharInstance_);
				break;
			}
		}
	}
}
