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
	public ConfigDataDunHuangMuralInfo(ConfigDataDunHuangMuralInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PaintList_ = p1.PaintList_.Clone();
		ShareMail_ = p1.ShareMail_;
		ActivityId_ = p1.ActivityId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDunHuangMuralInfo Clone()
	{
		return new ConfigDataDunHuangMuralInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataDunHuangMuralInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDunHuangMuralInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (!PaintList_.Equals(p1.PaintList_))
		{
			return false;
		}
		if (ShareMail != p1.ShareMail)
		{
			return false;
		}
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		PaintList_.WriteTo(p1, _repeated_PaintList_codec);
		if (ShareMail != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ShareMail);
		}
		if (ActivityId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ActivityId);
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
	public void MergeFrom(ConfigDataDunHuangMuralInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (PaintList_ == CommonFields.DefaultInts)
		{
			PaintList_ = CommonFields.TempInts;
			PaintList_.Add(p1.PaintList_);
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
			PaintList_.Add(p1.PaintList_);
		}
		if (p1.ShareMail != 0)
		{
			ShareMail = p1.ShareMail;
		}
		if (p1.ActivityId != 0)
		{
			ActivityId = p1.ActivityId;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				if (PaintList_ == CommonFields.DefaultInts)
				{
					PaintList_ = CommonFields.TempInts;
					PaintList_.AddEntriesFrom(p1, _repeated_PaintList_codec);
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
					PaintList_.AddEntriesFrom(p1, _repeated_PaintList_codec);
				}
				break;
			case 32u:
				ShareMail = p1.ReadInt32();
				break;
			case 40u:
				ActivityId = p1.ReadInt32();
				break;
			}
		}
	}
}
