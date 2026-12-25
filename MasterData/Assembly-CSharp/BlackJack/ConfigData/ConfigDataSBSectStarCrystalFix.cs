using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSectStarCrystalFix : IMessage<ConfigDataSBSectStarCrystalFix>, IMessage, IEquatable<ConfigDataSBSectStarCrystalFix>, IDeepCloneable<ConfigDataSBSectStarCrystalFix>
{
	private static readonly MessageParser<ConfigDataSBSectStarCrystalFix> _parser = new MessageParser<ConfigDataSBSectStarCrystalFix>(() => new ConfigDataSBSectStarCrystalFix());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CrystalIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CrystalIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> CrystalIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSectStarCrystalFix> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSectStarCrystalFixReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> CrystalIds => CrystalIds_;

	[DebuggerNonUserCode]
	public ConfigDataSBSectStarCrystalFix()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectStarCrystalFix(ConfigDataSBSectStarCrystalFix p1)
		: this()
	{
		ID_ = p1.ID_;
		CrystalIds_ = p1.CrystalIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectStarCrystalFix Clone()
	{
		return new ConfigDataSBSectStarCrystalFix(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSBSectStarCrystalFix);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectStarCrystalFix p1)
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
		if (!CrystalIds_.Equals(p1.CrystalIds_))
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
		num ^= CrystalIds_.GetHashCode();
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
		CrystalIds_.WriteTo(p1, _repeated_CrystalIds_codec);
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
		num += CrystalIds_.CalculateSize(_repeated_CrystalIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSectStarCrystalFix p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (CrystalIds_ == CommonFields.DefaultInts)
		{
			CrystalIds_ = CommonFields.TempInts;
			CrystalIds_.Add(p1.CrystalIds_);
			if (CrystalIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CrystalIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CrystalIds_.Add(p1.CrystalIds_);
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
				if (CrystalIds_ == CommonFields.DefaultInts)
				{
					CrystalIds_ = CommonFields.TempInts;
					CrystalIds_.AddEntriesFrom(p1, _repeated_CrystalIds_codec);
					if (CrystalIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CrystalIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CrystalIds_.AddEntriesFrom(p1, _repeated_CrystalIds_codec);
				}
				break;
			}
		}
	}
}
