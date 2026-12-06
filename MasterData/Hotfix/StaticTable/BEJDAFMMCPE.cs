using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BEJDAFMMCPE : FNJFJGIKAEC, IMessage<BEJDAFMMCPE>, IMessage, IEquatable<BEJDAFMMCPE>, IDeepCloneable<BEJDAFMMCPE>
{
	private static readonly MessageParser<BEJDAFMMCPE> MMNJJHHIGGP = new MessageParser<BEJDAFMMCPE>(() => new BEJDAFMMCPE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int BHGIMEDNMGF = 3;

	private static readonly FieldCodec<uint> BNOOLKHMGBP = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> AENLJGIBGBD = new RepeatedField<uint>();

	public const int DKEAOHNMMAG = 4;

	private static readonly FieldCodec<uint> BEPFFCDPBAM = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> AMBMGBLLAHH = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BEJDAFMMCPE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NCharmDefinitionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> MMBCFEFAGDD => AENLJGIBGBD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> GNKDFAMDBGI => AMBMGBLLAHH;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public RepeatedField<uint> DIIFLCCPMPN => MMBCFEFAGDD;

	public RepeatedField<uint> AJIFDKDCGAP => GNKDFAMDBGI;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BEJDAFMMCPE);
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
		AENLJGIBGBD.WriteTo(PIDKCNDGKEF, BNOOLKHMGBP);
		AMBMGBLLAHH.WriteTo(PIDKCNDGKEF, BEPFFCDPBAM);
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
	public BEJDAFMMCPE(BEJDAFMMCPE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		AENLJGIBGBD = FAGMGGJEEDO.AENLJGIBGBD.Clone();
		AMBMGBLLAHH = FAGMGGJEEDO.AMBMGBLLAHH.Clone();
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
				AENLJGIBGBD.AddEntriesFrom(NJLELAOLJLP, BNOOLKHMGBP);
				break;
			case 32u:
			case 34u:
				AMBMGBLLAHH.AddEntriesFrom(NJLELAOLJLP, BEPFFCDPBAM);
				break;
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
		num ^= AENLJGIBGBD.GetHashCode();
		return num ^ AMBMGBLLAHH.GetHashCode();
	}

	[DebuggerNonUserCode]
	public BEJDAFMMCPE()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(BEJDAFMMCPE FAGMGGJEEDO)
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
		if (!AENLJGIBGBD.Equals(FAGMGGJEEDO.AENLJGIBGBD))
		{
			return false;
		}
		if (!AMBMGBLLAHH.Equals(FAGMGGJEEDO.AMBMGBLLAHH))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BEJDAFMMCPE FAGMGGJEEDO)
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
			AENLJGIBGBD.Add(FAGMGGJEEDO.AENLJGIBGBD);
			AMBMGBLLAHH.Add(FAGMGGJEEDO.AMBMGBLLAHH);
		}
	}

	[DebuggerNonUserCode]
	public BEJDAFMMCPE Clone()
	{
		return new BEJDAFMMCPE(this);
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
		num += AENLJGIBGBD.CalculateSize(BNOOLKHMGBP);
		return num + AMBMGBLLAHH.CalculateSize(BEPFFCDPBAM);
	}
}
