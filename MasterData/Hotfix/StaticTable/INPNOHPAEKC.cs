using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class INPNOHPAEKC : FNJFJGIKAEC, IMessage<INPNOHPAEKC>, IMessage, IEquatable<INPNOHPAEKC>, IDeepCloneable<INPNOHPAEKC>
{
	private static readonly MessageParser<INPNOHPAEKC> MMNJJHHIGGP = new MessageParser<INPNOHPAEKC>(() => new INPNOHPAEKC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GKGDNFDEENO = 2;

	private uint IAMGMGCNADN;

	public const int HEJDNPFJAJD = 3;

	private static readonly MapField<uint, uint>.Codec EKMDINMFCGK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> OMGJGEFHFGD = new MapField<uint, uint>();

	public const int INGPNDHMMLI = 4;

	private uint KCILNCKNCCP;

	[DebuggerNonUserCode]
	public static MessageParser<INPNOHPAEKC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventFreeSkinGuideRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OCEIGDEEDEI
	{
		get
		{
			return IAMGMGCNADN;
		}
		set
		{
			IAMGMGCNADN = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> BAAFFGEDLBK => OMGJGEFHFGD;

	[DebuggerNonUserCode]
	public uint KCEHAJMGDJI
	{
		get
		{
			return KCILNCKNCCP;
		}
		set
		{
			KCILNCKNCCP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IJHFJNJANJL => OCEIGDEEDEI;

	public MapField<uint, uint> EMPMEEGDDMO => BAAFFGEDLBK;

	public uint IGIJMHFIDOM => KCEHAJMGDJI;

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
				OCEIGDEEDEI = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				OMGJGEFHFGD.AddEntriesFrom(NJLELAOLJLP, EKMDINMFCGK);
				break;
			case 32u:
				KCEHAJMGDJI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public INPNOHPAEKC(INPNOHPAEKC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IAMGMGCNADN = FAGMGGJEEDO.IAMGMGCNADN;
		OMGJGEFHFGD = FAGMGGJEEDO.OMGJGEFHFGD.Clone();
		KCILNCKNCCP = FAGMGGJEEDO.KCILNCKNCCP;
	}

	[DebuggerNonUserCode]
	public INPNOHPAEKC Clone()
	{
		return new INPNOHPAEKC(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OCEIGDEEDEI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OCEIGDEEDEI);
		}
		OMGJGEFHFGD.WriteTo(PIDKCNDGKEF, EKMDINMFCGK);
		if (KCEHAJMGDJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KCEHAJMGDJI);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(INPNOHPAEKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OCEIGDEEDEI != 0)
			{
				OCEIGDEEDEI = FAGMGGJEEDO.OCEIGDEEDEI;
			}
			OMGJGEFHFGD.Add(FAGMGGJEEDO.OMGJGEFHFGD);
			if (FAGMGGJEEDO.KCEHAJMGDJI != 0)
			{
				KCEHAJMGDJI = FAGMGGJEEDO.KCEHAJMGDJI;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(INPNOHPAEKC FAGMGGJEEDO)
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
		if (OCEIGDEEDEI != FAGMGGJEEDO.OCEIGDEEDEI)
		{
			return false;
		}
		if (!BAAFFGEDLBK.Equals(FAGMGGJEEDO.BAAFFGEDLBK))
		{
			return false;
		}
		if (KCEHAJMGDJI != FAGMGGJEEDO.KCEHAJMGDJI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OCEIGDEEDEI != 0)
		{
			num ^= OCEIGDEEDEI.GetHashCode();
		}
		num ^= BAAFFGEDLBK.GetHashCode();
		if (KCEHAJMGDJI != 0)
		{
			num ^= KCEHAJMGDJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as INPNOHPAEKC);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OCEIGDEEDEI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCEIGDEEDEI);
		}
		num += OMGJGEFHFGD.CalculateSize(EKMDINMFCGK);
		if (KCEHAJMGDJI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KCEHAJMGDJI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public INPNOHPAEKC()
	{
	}
}
