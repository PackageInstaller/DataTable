using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FIBLJOBMEFK : FNJFJGIKAEC, IMessage<FIBLJOBMEFK>, IMessage, IEquatable<FIBLJOBMEFK>, IDeepCloneable<FIBLJOBMEFK>
{
	private static readonly MessageParser<FIBLJOBMEFK> MMNJJHHIGGP = new MessageParser<FIBLJOBMEFK>(() => new FIBLJOBMEFK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KMNKGNGMELK = 2;

	private uint KMKGOMGFNCI;

	public const int OIOIAIJKDPD = 3;

	private static readonly MapField<uint, uint>.Codec DJPIEEKCEPK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> PBIAOLFIJOP = new MapField<uint, uint>();

	public const int GJOCJOLEMPH = 4;

	private string BMPPBIEPKIO = "";

	public const int EMEGLJGEIJN = 5;

	private string MHKDPAPLIDI = "";

	[DebuggerNonUserCode]
	public static MessageParser<FIBLJOBMEFK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityBingoRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint KHFIFEMKFPK
	{
		get
		{
			return KMKGOMGFNCI;
		}
		set
		{
			KMKGOMGFNCI = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> HFECNFHCGGM => PBIAOLFIJOP;

	[DebuggerNonUserCode]
	public string KJNLINGIAFB
	{
		get
		{
			return BMPPBIEPKIO;
		}
		set
		{
			BMPPBIEPKIO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CDDHKLFMIPN
	{
		get
		{
			return MHKDPAPLIDI;
		}
		set
		{
			MHKDPAPLIDI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NGEBGLJKNAL => KHFIFEMKFPK;

	public MapField<uint, uint> CICBJAGANKJ => HFECNFHCGGM;

	public string HFNAEKFMJLN => KJNLINGIAFB;

	public string CCFNHMPLDLO => CDDHKLFMIPN;

	[DebuggerNonUserCode]
	public bool Equals(FIBLJOBMEFK FAGMGGJEEDO)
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
		if (KHFIFEMKFPK != FAGMGGJEEDO.KHFIFEMKFPK)
		{
			return false;
		}
		if (!HFECNFHCGGM.Equals(FAGMGGJEEDO.HFECNFHCGGM))
		{
			return false;
		}
		if (KJNLINGIAFB != FAGMGGJEEDO.KJNLINGIAFB)
		{
			return false;
		}
		if (CDDHKLFMIPN != FAGMGGJEEDO.CDDHKLFMIPN)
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
		if (KHFIFEMKFPK != 0)
		{
			num ^= KHFIFEMKFPK.GetHashCode();
		}
		num ^= HFECNFHCGGM.GetHashCode();
		if (KJNLINGIAFB.Length != 0)
		{
			num ^= KJNLINGIAFB.GetHashCode();
		}
		if (CDDHKLFMIPN.Length != 0)
		{
			num ^= CDDHKLFMIPN.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KHFIFEMKFPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KHFIFEMKFPK);
		}
		PBIAOLFIJOP.WriteTo(PIDKCNDGKEF, DJPIEEKCEPK);
		if (KJNLINGIAFB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(KJNLINGIAFB);
		}
		if (CDDHKLFMIPN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(CDDHKLFMIPN);
		}
	}

	[DebuggerNonUserCode]
	public FIBLJOBMEFK(FIBLJOBMEFK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KMKGOMGFNCI = FAGMGGJEEDO.KMKGOMGFNCI;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP.Clone();
		BMPPBIEPKIO = FAGMGGJEEDO.BMPPBIEPKIO;
		MHKDPAPLIDI = FAGMGGJEEDO.MHKDPAPLIDI;
	}

	[DebuggerNonUserCode]
	public FIBLJOBMEFK()
	{
	}

	[DebuggerNonUserCode]
	public FIBLJOBMEFK Clone()
	{
		return new FIBLJOBMEFK(this);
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
				KHFIFEMKFPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				PBIAOLFIJOP.AddEntriesFrom(NJLELAOLJLP, DJPIEEKCEPK);
				break;
			case 34u:
				KJNLINGIAFB = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				CDDHKLFMIPN = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FIBLJOBMEFK);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (KHFIFEMKFPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KHFIFEMKFPK);
		}
		num += PBIAOLFIJOP.CalculateSize(DJPIEEKCEPK);
		if (KJNLINGIAFB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KJNLINGIAFB);
		}
		if (CDDHKLFMIPN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CDDHKLFMIPN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FIBLJOBMEFK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.KHFIFEMKFPK != 0)
			{
				KHFIFEMKFPK = FAGMGGJEEDO.KHFIFEMKFPK;
			}
			PBIAOLFIJOP.Add(FAGMGGJEEDO.PBIAOLFIJOP);
			if (FAGMGGJEEDO.KJNLINGIAFB.Length != 0)
			{
				KJNLINGIAFB = FAGMGGJEEDO.KJNLINGIAFB;
			}
			if (FAGMGGJEEDO.CDDHKLFMIPN.Length != 0)
			{
				CDDHKLFMIPN = FAGMGGJEEDO.CDDHKLFMIPN;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
