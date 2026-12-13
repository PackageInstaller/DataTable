using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TeamCreateReq : IMessage<TeamCreateReq>, IMessage, IEquatable<TeamCreateReq>, IDeepCloneable<TeamCreateReq>
{
	private static readonly MessageParser<TeamCreateReq> _parser = new MessageParser<TeamCreateReq>(() => new TeamCreateReq());

	private UnknownFieldSet _unknownFields;

	public const int GameFunctionTypeFieldNumber = 1;

	private int GameFunctionType_;

	public const int SectionIdFieldNumber = 2;

	private int SectionId_;

	public const int SettingFieldNumber = 3;

	private ProTeamSetting Setting_;

	[DebuggerNonUserCode]
	public static MessageParser<TeamCreateReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int GameFunctionType
	{
		get
		{
			return GameFunctionType_;
		}
		set
		{
			GameFunctionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SectionId
	{
		get
		{
			return SectionId_;
		}
		set
		{
			SectionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTeamSetting Setting
	{
		get
		{
			return Setting_;
		}
		set
		{
			Setting_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TeamCreateReq()
	{
	}

	[DebuggerNonUserCode]
	public TeamCreateReq(TeamCreateReq _1)
		: this()
	{
		GameFunctionType_ = _1.GameFunctionType_;
		SectionId_ = _1.SectionId_;
		Setting_ = ((_1.Setting_ != null) ? _1.Setting_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamCreateReq Clone()
	{
		return new TeamCreateReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TeamCreateReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamCreateReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GameFunctionType != _1.GameFunctionType)
		{
			return false;
		}
		if (SectionId != _1.SectionId)
		{
			return false;
		}
		if (!object.Equals(Setting, _1.Setting))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GameFunctionType != 0)
		{
			num ^= GameFunctionType.GetHashCode();
		}
		if (SectionId != 0)
		{
			num ^= SectionId.GetHashCode();
		}
		if (Setting_ != null)
		{
			num ^= Setting.GetHashCode();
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
		if (GameFunctionType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(GameFunctionType);
		}
		if (SectionId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SectionId);
		}
		if (Setting_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(Setting);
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
		if (GameFunctionType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameFunctionType);
		}
		if (SectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SectionId);
		}
		if (Setting_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Setting);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TeamCreateReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.GameFunctionType != 0)
		{
			GameFunctionType = _1.GameFunctionType;
		}
		if (_1.SectionId != 0)
		{
			SectionId = _1.SectionId;
		}
		if (_1.Setting_ != null)
		{
			if (Setting_ == null)
			{
				Setting_ = new ProTeamSetting();
			}
			Setting.MergeFrom(_1.Setting);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				GameFunctionType = _1.ReadInt32();
				break;
			case 16u:
				SectionId = _1.ReadInt32();
				break;
			case 26u:
				if (Setting_ == null)
				{
					Setting_ = new ProTeamSetting();
				}
				_1.ReadMessage(Setting_);
				break;
			}
		}
	}
}
