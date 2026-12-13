using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDunHuangMuralInfo : IMessage<ConfigDataDunHuangMuralInfo>, IMessage, IEquatable<ConfigDataDunHuangMuralInfo>, IDeepCloneable<ConfigDataDunHuangMuralInfo>
{
	private static readonly MessageParser<ConfigDataDunHuangMuralInfo> _parser = new MessageParser<ConfigDataDunHuangMuralInfo>(() => new ConfigDataDunHuangMuralInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PaintListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_PaintList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> PaintList_ = CommonFields.DefaultInts;

	public const int ShareMailFieldNumber = 4;

	private int ShareMail_;

	public const int ActivityIdFieldNumber = 5;

	private int ActivityId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDunHuangMuralInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDunHuangMuralInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> PaintList => PaintList_;

	[DebuggerNonUserCode]
	public int ShareMail
	{
		get
		{
			return ShareMail_;
		}
		set
		{
			ShareMail_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataDunHuangMuralInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDunHuangMuralInfo(ConfigDataDunHuangMuralInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PaintList_ = _1.PaintList_.Clone();
		ShareMail_ = _1.ShareMail_;
		ActivityId_ = _1.ActivityId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDunHuangMuralInfo Clone()
	{
		return new ConfigDataDunHuangMuralInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDunHuangMuralInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDunHuangMuralInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (!PaintList_.Equals(_1.PaintList_))
		{
			return false;
		}
		if (ShareMail != _1.ShareMail)
		{
			return false;
		}
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		num ^= PaintList_.GetHashCode();
		if (ShareMail != 0)
		{
			num ^= ShareMail.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		PaintList_.WriteTo(_1, _repeated_PaintList_codec);
		if (ShareMail != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ShareMail);
		}
		if (ActivityId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ActivityId);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		num += PaintList_.CalculateSize(_repeated_PaintList_codec);
		if (ShareMail != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShareMail);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDunHuangMuralInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (PaintList_ == CommonFields.DefaultInts)
		{
			PaintList_ = CommonFields.TempInts;
			PaintList_.Add(_1.PaintList_);
			if (PaintList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PaintList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PaintList_.Add(_1.PaintList_);
		}
		if (_1.ShareMail != 0)
		{
			ShareMail = _1.ShareMail;
		}
		if (_1.ActivityId != 0)
		{
			ActivityId = _1.ActivityId;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				if (PaintList_ == CommonFields.DefaultInts)
				{
					PaintList_ = CommonFields.TempInts;
					PaintList_.AddEntriesFrom(_1, _repeated_PaintList_codec);
					if (PaintList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PaintList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PaintList_.AddEntriesFrom(_1, _repeated_PaintList_codec);
				}
				break;
			case 32u:
				ShareMail = _1.ReadInt32();
				break;
			case 40u:
				ActivityId = _1.ReadInt32();
				break;
			}
		}
	}
}
