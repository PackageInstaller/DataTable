using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataChasmClientInfo : IMessage<ConfigDataChasmClientInfo>, IMessage, IEquatable<ConfigDataChasmClientInfo>, IDeepCloneable<ConfigDataChasmClientInfo>
{
	private static readonly MessageParser<ConfigDataChasmClientInfo> _parser = new MessageParser<ConfigDataChasmClientInfo>(() => new ConfigDataChasmClientInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ProgressNodesFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ProgressNodes_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> ProgressNodes_ = CommonFields.DefaultInts;

	public const int InformationNodesFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_InformationNodes_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> InformationNodes_ = CommonFields.DefaultInts;

	public const int BossNodesFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_BossNodes_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> BossNodes_ = CommonFields.DefaultInts;

	public const int MapNodesFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_MapNodes_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> MapNodes_ = CommonFields.DefaultInts;

	public const int DialogNodesFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_DialogNodes_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> DialogNodes_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataChasmClientInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataChasmClientInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> ProgressNodes => ProgressNodes_;

	[DebuggerNonUserCode]
	public RepeatedField<int> InformationNodes => InformationNodes_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BossNodes => BossNodes_;

	[DebuggerNonUserCode]
	public RepeatedField<int> MapNodes => MapNodes_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DialogNodes => DialogNodes_;

	[DebuggerNonUserCode]
	public ConfigDataChasmClientInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataChasmClientInfo(ConfigDataChasmClientInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ProgressNodes_ = p1.ProgressNodes_.Clone();
		InformationNodes_ = p1.InformationNodes_.Clone();
		BossNodes_ = p1.BossNodes_.Clone();
		MapNodes_ = p1.MapNodes_.Clone();
		DialogNodes_ = p1.DialogNodes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataChasmClientInfo Clone()
	{
		return new ConfigDataChasmClientInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataChasmClientInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataChasmClientInfo p1)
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
		if (!ProgressNodes_.Equals(p1.ProgressNodes_))
		{
			return false;
		}
		if (!InformationNodes_.Equals(p1.InformationNodes_))
		{
			return false;
		}
		if (!BossNodes_.Equals(p1.BossNodes_))
		{
			return false;
		}
		if (!MapNodes_.Equals(p1.MapNodes_))
		{
			return false;
		}
		if (!DialogNodes_.Equals(p1.DialogNodes_))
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
		num ^= ProgressNodes_.GetHashCode();
		num ^= InformationNodes_.GetHashCode();
		num ^= BossNodes_.GetHashCode();
		num ^= MapNodes_.GetHashCode();
		num ^= DialogNodes_.GetHashCode();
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
		ProgressNodes_.WriteTo(p1, _repeated_ProgressNodes_codec);
		InformationNodes_.WriteTo(p1, _repeated_InformationNodes_codec);
		BossNodes_.WriteTo(p1, _repeated_BossNodes_codec);
		MapNodes_.WriteTo(p1, _repeated_MapNodes_codec);
		DialogNodes_.WriteTo(p1, _repeated_DialogNodes_codec);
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
		num += ProgressNodes_.CalculateSize(_repeated_ProgressNodes_codec);
		num += InformationNodes_.CalculateSize(_repeated_InformationNodes_codec);
		num += BossNodes_.CalculateSize(_repeated_BossNodes_codec);
		num += MapNodes_.CalculateSize(_repeated_MapNodes_codec);
		num += DialogNodes_.CalculateSize(_repeated_DialogNodes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataChasmClientInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (ProgressNodes_ == CommonFields.DefaultInts)
		{
			ProgressNodes_ = CommonFields.TempInts;
			ProgressNodes_.Add(p1.ProgressNodes_);
			if (ProgressNodes_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ProgressNodes_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ProgressNodes_.Add(p1.ProgressNodes_);
		}
		if (InformationNodes_ == CommonFields.DefaultInts)
		{
			InformationNodes_ = CommonFields.TempInts;
			InformationNodes_.Add(p1.InformationNodes_);
			if (InformationNodes_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InformationNodes_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InformationNodes_.Add(p1.InformationNodes_);
		}
		if (BossNodes_ == CommonFields.DefaultInts)
		{
			BossNodes_ = CommonFields.TempInts;
			BossNodes_.Add(p1.BossNodes_);
			if (BossNodes_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BossNodes_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BossNodes_.Add(p1.BossNodes_);
		}
		if (MapNodes_ == CommonFields.DefaultInts)
		{
			MapNodes_ = CommonFields.TempInts;
			MapNodes_.Add(p1.MapNodes_);
			if (MapNodes_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MapNodes_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MapNodes_.Add(p1.MapNodes_);
		}
		if (DialogNodes_ == CommonFields.DefaultInts)
		{
			DialogNodes_ = CommonFields.TempInts;
			DialogNodes_.Add(p1.DialogNodes_);
			if (DialogNodes_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DialogNodes_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DialogNodes_.Add(p1.DialogNodes_);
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
				if (ProgressNodes_ == CommonFields.DefaultInts)
				{
					ProgressNodes_ = CommonFields.TempInts;
					ProgressNodes_.AddEntriesFrom(p1, _repeated_ProgressNodes_codec);
					if (ProgressNodes_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ProgressNodes_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ProgressNodes_.AddEntriesFrom(p1, _repeated_ProgressNodes_codec);
				}
				break;
			case 32u:
			case 34u:
				if (InformationNodes_ == CommonFields.DefaultInts)
				{
					InformationNodes_ = CommonFields.TempInts;
					InformationNodes_.AddEntriesFrom(p1, _repeated_InformationNodes_codec);
					if (InformationNodes_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InformationNodes_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InformationNodes_.AddEntriesFrom(p1, _repeated_InformationNodes_codec);
				}
				break;
			case 40u:
			case 42u:
				if (BossNodes_ == CommonFields.DefaultInts)
				{
					BossNodes_ = CommonFields.TempInts;
					BossNodes_.AddEntriesFrom(p1, _repeated_BossNodes_codec);
					if (BossNodes_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BossNodes_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BossNodes_.AddEntriesFrom(p1, _repeated_BossNodes_codec);
				}
				break;
			case 48u:
			case 50u:
				if (MapNodes_ == CommonFields.DefaultInts)
				{
					MapNodes_ = CommonFields.TempInts;
					MapNodes_.AddEntriesFrom(p1, _repeated_MapNodes_codec);
					if (MapNodes_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MapNodes_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MapNodes_.AddEntriesFrom(p1, _repeated_MapNodes_codec);
				}
				break;
			case 56u:
			case 58u:
				if (DialogNodes_ == CommonFields.DefaultInts)
				{
					DialogNodes_ = CommonFields.TempInts;
					DialogNodes_.AddEntriesFrom(p1, _repeated_DialogNodes_codec);
					if (DialogNodes_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DialogNodes_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DialogNodes_.AddEntriesFrom(p1, _repeated_DialogNodes_codec);
				}
				break;
			}
		}
	}
}
