using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GKAFHNNNOMC : FNJFJGIKAEC, IMessage<GKAFHNNNOMC>, IMessage, IEquatable<GKAFHNNNOMC>, IDeepCloneable<GKAFHNNNOMC>
{
	private static readonly MessageParser<GKAFHNNNOMC> MMNJJHHIGGP = new MessageParser<GKAFHNNNOMC>(() => new GKAFHNNNOMC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KODPJJEPFAD = 2;

	private uint HKCOBFLGPMC;

	public const int NCINFPFKICI = 3;

	private string JIOBJNKOKNA = "";

	public const int LOJLPBCLEEE = 4;

	private uint GMAAPPPGENC;

	public const int LBBEMGJJHLM = 5;

	private static readonly FieldCodec<uint> NIAOECLBELJ = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> KMCCMJPHPIK = new RepeatedField<uint>();

	public const int PBKKAPBDBFI = 6;

	private uint IGAFJHFGGJO;

	public const int EKILJKBCHCB = 7;

	private static readonly FieldCodec<uint> OCHJJMAFDHJ = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> EGBAOMEGOEF = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<GKAFHNNNOMC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DormPathpointReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IGANCIMPHNK
	{
		get
		{
			return HKCOBFLGPMC;
		}
		set
		{
			HKCOBFLGPMC = value;
		}
	}

	[DebuggerNonUserCode]
	public string BMPKMJAHGJB
	{
		get
		{
			return JIOBJNKOKNA;
		}
		set
		{
			JIOBJNKOKNA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint EELJEEBNBBA
	{
		get
		{
			return GMAAPPPGENC;
		}
		set
		{
			GMAAPPPGENC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PJMKGJAFDGA => KMCCMJPHPIK;

	[DebuggerNonUserCode]
	public uint KJEPOIGHMHB
	{
		get
		{
			return IGAFJHFGGJO;
		}
		set
		{
			IGAFJHFGGJO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CCDPMGIJCPG => EGBAOMEGOEF;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FHPEIBHNCNJ => IGANCIMPHNK;

	public string OPADFCOKLIM => BMPKMJAHGJB;

	public uint IJLIDEHFADE => EELJEEBNBBA;

	public RepeatedField<uint> GJIJBDJINBP => PJMKGJAFDGA;

	public uint KLDEHINPKLB => KJEPOIGHMHB;

	public RepeatedField<uint> HLFHLOEMFAF => CCDPMGIJCPG;

	[DebuggerNonUserCode]
	public bool Equals(GKAFHNNNOMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (IGANCIMPHNK != FAGMGGJEEDO.IGANCIMPHNK)
		{
			return false;
		}
		if (BMPKMJAHGJB != FAGMGGJEEDO.BMPKMJAHGJB)
		{
			return false;
		}
		if (EELJEEBNBBA != FAGMGGJEEDO.EELJEEBNBBA)
		{
			return false;
		}
		if (!KMCCMJPHPIK.Equals(FAGMGGJEEDO.KMCCMJPHPIK))
		{
			return false;
		}
		if (KJEPOIGHMHB != FAGMGGJEEDO.KJEPOIGHMHB)
		{
			return false;
		}
		if (!EGBAOMEGOEF.Equals(FAGMGGJEEDO.EGBAOMEGOEF))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IGANCIMPHNK = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				BMPKMJAHGJB = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				EELJEEBNBBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				KMCCMJPHPIK.AddEntriesFrom(NJLELAOLJLP, NIAOECLBELJ);
				break;
			case 48u:
				KJEPOIGHMHB = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				EGBAOMEGOEF.AddEntriesFrom(NJLELAOLJLP, OCHJJMAFDHJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GKAFHNNNOMC);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IGANCIMPHNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IGANCIMPHNK);
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(BMPKMJAHGJB);
		}
		if (EELJEEBNBBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EELJEEBNBBA);
		}
		KMCCMJPHPIK.WriteTo(PIDKCNDGKEF, NIAOECLBELJ);
		if (KJEPOIGHMHB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KJEPOIGHMHB);
		}
		EGBAOMEGOEF.WriteTo(PIDKCNDGKEF, OCHJJMAFDHJ);
	}

	[DebuggerNonUserCode]
	public GKAFHNNNOMC()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IGANCIMPHNK != 0)
		{
			num ^= IGANCIMPHNK.GetHashCode();
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			num ^= BMPKMJAHGJB.GetHashCode();
		}
		if (EELJEEBNBBA != 0)
		{
			num ^= EELJEEBNBBA.GetHashCode();
		}
		num ^= KMCCMJPHPIK.GetHashCode();
		if (KJEPOIGHMHB != 0)
		{
			num ^= KJEPOIGHMHB.GetHashCode();
		}
		return num ^ EGBAOMEGOEF.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GKAFHNNNOMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IGANCIMPHNK != 0)
			{
				IGANCIMPHNK = FAGMGGJEEDO.IGANCIMPHNK;
			}
			if (FAGMGGJEEDO.BMPKMJAHGJB.Length != 0)
			{
				BMPKMJAHGJB = FAGMGGJEEDO.BMPKMJAHGJB;
			}
			if (FAGMGGJEEDO.EELJEEBNBBA != 0)
			{
				EELJEEBNBBA = FAGMGGJEEDO.EELJEEBNBBA;
			}
			KMCCMJPHPIK.Add(FAGMGGJEEDO.KMCCMJPHPIK);
			if (FAGMGGJEEDO.KJEPOIGHMHB != 0)
			{
				KJEPOIGHMHB = FAGMGGJEEDO.KJEPOIGHMHB;
			}
			EGBAOMEGOEF.Add(FAGMGGJEEDO.EGBAOMEGOEF);
		}
	}

	[DebuggerNonUserCode]
	public GKAFHNNNOMC(GKAFHNNNOMC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HKCOBFLGPMC = FAGMGGJEEDO.HKCOBFLGPMC;
		JIOBJNKOKNA = FAGMGGJEEDO.JIOBJNKOKNA;
		GMAAPPPGENC = FAGMGGJEEDO.GMAAPPPGENC;
		KMCCMJPHPIK = FAGMGGJEEDO.KMCCMJPHPIK.Clone();
		IGAFJHFGGJO = FAGMGGJEEDO.IGAFJHFGGJO;
		EGBAOMEGOEF = FAGMGGJEEDO.EGBAOMEGOEF.Clone();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IGANCIMPHNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGANCIMPHNK);
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BMPKMJAHGJB);
		}
		if (EELJEEBNBBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EELJEEBNBBA);
		}
		num += KMCCMJPHPIK.CalculateSize(NIAOECLBELJ);
		if (KJEPOIGHMHB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJEPOIGHMHB);
		}
		return num + EGBAOMEGOEF.CalculateSize(OCHJJMAFDHJ);
	}

	[DebuggerNonUserCode]
	public GKAFHNNNOMC Clone()
	{
		return new GKAFHNNNOMC(this);
	}
}
