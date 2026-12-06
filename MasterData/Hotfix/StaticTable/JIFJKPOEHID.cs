using System;
using System.Collections.Generic;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JIFJKPOEHID : FNJFJGIKAEC, IMessage<JIFJKPOEHID>, IMessage, IEquatable<JIFJKPOEHID>, IDeepCloneable<JIFJKPOEHID>, OCKHJIPBLAO
{
	private static readonly MessageParser<JIFJKPOEHID> MMNJJHHIGGP = new MessageParser<JIFJKPOEHID>(() => new JIFJKPOEHID());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OCGHPKAEPFL = 2;

	private uint AADOIBGMNHK;

	public const int HEJDNPFJAJD = 3;

	private static readonly MapField<uint, uint>.Codec EKMDINMFCGK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> OMGJGEFHFGD = new MapField<uint, uint>();

	public List<MPCAEBJJGFD> KGGHFKLHGOH;

	[DebuggerNonUserCode]
	public static MessageParser<JIFJKPOEHID> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeeklyRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DNKINNAGKKE
	{
		get
		{
			return AADOIBGMNHK;
		}
		set
		{
			AADOIBGMNHK = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> BAAFFGEDLBK => OMGJGEFHFGD;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IMBDBDFDNLH => DNKINNAGKKE;

	public MapField<uint, uint> EMPMEEGDDMO => BAAFFGEDLBK;

	[DebuggerNonUserCode]
	public bool Equals(JIFJKPOEHID FAGMGGJEEDO)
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
		if (DNKINNAGKKE != FAGMGGJEEDO.DNKINNAGKKE)
		{
			return false;
		}
		if (!BAAFFGEDLBK.Equals(FAGMGGJEEDO.BAAFFGEDLBK))
		{
			return false;
		}
		return true;
	}

	public void Init()
	{
		KGGHFKLHGOH = new List<MPCAEBJJGFD>();
		foreach (KeyValuePair<uint, uint> item in EMPMEEGDDMO)
		{
			MPCAEBJJGFD mPCAEBJJGFD = new MPCAEBJJGFD();
			mPCAEBJJGFD.INBEPFFJIJG = (int)item.Value;
			mPCAEBJJGFD.IMJMMNPMIEH = (int)item.Key;
			KGGHFKLHGOH.Add(mPCAEBJJGFD);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JIFJKPOEHID FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DNKINNAGKKE != 0)
			{
				DNKINNAGKKE = FAGMGGJEEDO.DNKINNAGKKE;
			}
			OMGJGEFHFGD.Add(FAGMGGJEEDO.OMGJGEFHFGD);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (DNKINNAGKKE != 0)
		{
			num ^= DNKINNAGKKE.GetHashCode();
		}
		return num ^ BAAFFGEDLBK.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JIFJKPOEHID);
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
				DNKINNAGKKE = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				OMGJGEFHFGD.AddEntriesFrom(NJLELAOLJLP, EKMDINMFCGK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JIFJKPOEHID()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JIFJKPOEHID(JIFJKPOEHID FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK;
		OMGJGEFHFGD = FAGMGGJEEDO.OMGJGEFHFGD.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DNKINNAGKKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DNKINNAGKKE);
		}
		OMGJGEFHFGD.WriteTo(PIDKCNDGKEF, EKMDINMFCGK);
	}

	[DebuggerNonUserCode]
	public JIFJKPOEHID Clone()
	{
		return new JIFJKPOEHID(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (DNKINNAGKKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DNKINNAGKKE);
		}
		return num + OMGJGEFHFGD.CalculateSize(EKMDINMFCGK);
	}
}
