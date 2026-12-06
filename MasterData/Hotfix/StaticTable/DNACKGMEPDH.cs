using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DNACKGMEPDH : FNJFJGIKAEC, IMessage<DNACKGMEPDH>, IMessage, IEquatable<DNACKGMEPDH>, IDeepCloneable<DNACKGMEPDH>
{
	private static readonly MessageParser<DNACKGMEPDH> MMNJJHHIGGP = new MessageParser<DNACKGMEPDH>(() => new DNACKGMEPDH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int IJPJPAMDJNE = 3;

	private static readonly FieldCodec<uint> CEHGDLGOBEM = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> BCKPJAIENMK = new RepeatedField<uint>();

	public const int NDBAOOJHMOK = 4;

	private string NADPBGIAMCD = "";

	[DebuggerNonUserCode]
	public static MessageParser<DNACKGMEPDH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponPartTypeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> AGOJPOMBPDK => BCKPJAIENMK;

	[DebuggerNonUserCode]
	public string HNBAJOBBJHJ
	{
		get
		{
			return NADPBGIAMCD;
		}
		set
		{
			NADPBGIAMCD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public RepeatedField<uint> CFMHCDOJPNJ => AGOJPOMBPDK;

	public string PEFKNNBECBM => HNBAJOBBJHJ;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DNACKGMEPDH);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		BCKPJAIENMK.WriteTo(PIDKCNDGKEF, CEHGDLGOBEM);
		if (HNBAJOBBJHJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(HNBAJOBBJHJ);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		num += BCKPJAIENMK.CalculateSize(CEHGDLGOBEM);
		if (HNBAJOBBJHJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HNBAJOBBJHJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DNACKGMEPDH()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DNACKGMEPDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			BCKPJAIENMK.Add(FAGMGGJEEDO.BCKPJAIENMK);
			if (FAGMGGJEEDO.HNBAJOBBJHJ.Length != 0)
			{
				HNBAJOBBJHJ = FAGMGGJEEDO.HNBAJOBBJHJ;
			}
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
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		num ^= BCKPJAIENMK.GetHashCode();
		if (HNBAJOBBJHJ.Length != 0)
		{
			num ^= HNBAJOBBJHJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DNACKGMEPDH(DNACKGMEPDH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		BCKPJAIENMK = FAGMGGJEEDO.BCKPJAIENMK.Clone();
		NADPBGIAMCD = FAGMGGJEEDO.NADPBGIAMCD;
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
			case 18u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 24u:
			case 26u:
				BCKPJAIENMK.AddEntriesFrom(NJLELAOLJLP, CEHGDLGOBEM);
				break;
			case 34u:
				HNBAJOBBJHJ = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(DNACKGMEPDH FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (!BCKPJAIENMK.Equals(FAGMGGJEEDO.BCKPJAIENMK))
		{
			return false;
		}
		if (HNBAJOBBJHJ != FAGMGGJEEDO.HNBAJOBBJHJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DNACKGMEPDH Clone()
	{
		return new DNACKGMEPDH(this);
	}
}
