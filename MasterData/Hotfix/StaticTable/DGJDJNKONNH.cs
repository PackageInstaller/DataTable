using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DGJDJNKONNH : FNJFJGIKAEC, IMessage<DGJDJNKONNH>, IMessage, IEquatable<DGJDJNKONNH>, IDeepCloneable<DGJDJNKONNH>
{
	private static readonly MessageParser<DGJDJNKONNH> MMNJJHHIGGP = new MessageParser<DGJDJNKONNH>(() => new DGJDJNKONNH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MFEIMPBPFDG = 3;

	private string DANNGMOMDMH = "";

	public const int HPFJDBMKMJL = 4;

	private static readonly FieldCodec<uint> OKJODHJBCKJ = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> HAOLLHCHLLG = new RepeatedField<uint>();

	public const int NPEDAOOKFKG = 5;

	private uint DCJMBCCLLFK;

	[DebuggerNonUserCode]
	public static MessageParser<DGJDJNKONNH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModAutoLockReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public string CGGDBKDMMPF
	{
		get
		{
			return DANNGMOMDMH;
		}
		set
		{
			DANNGMOMDMH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HDCHGNJBKCA => HAOLLHCHLLG;

	[DebuggerNonUserCode]
	public uint EGCOAJNHLFH
	{
		get
		{
			return DCJMBCCLLFK;
		}
		set
		{
			DCJMBCCLLFK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string HOLIGFLIEDK => CGGDBKDMMPF;

	public RepeatedField<uint> IBMBLHCKKJI => HDCHGNJBKCA;

	public uint KPAFIPCEMLO => EGCOAJNHLFH;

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
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				CGGDBKDMMPF = NJLELAOLJLP.ReadString();
				break;
			case 32u:
			case 34u:
				HAOLLHCHLLG.AddEntriesFrom(NJLELAOLJLP, OKJODHJBCKJ);
				break;
			case 40u:
				EGCOAJNHLFH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public DGJDJNKONNH()
	{
	}

	[DebuggerNonUserCode]
	public DGJDJNKONNH Clone()
	{
		return new DGJDJNKONNH(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CGGDBKDMMPF);
		}
		num += HAOLLHCHLLG.CalculateSize(OKJODHJBCKJ);
		if (EGCOAJNHLFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EGCOAJNHLFH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			num ^= CGGDBKDMMPF.GetHashCode();
		}
		num ^= HAOLLHCHLLG.GetHashCode();
		if (EGCOAJNHLFH != 0)
		{
			num ^= EGCOAJNHLFH.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DGJDJNKONNH);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(CGGDBKDMMPF);
		}
		HAOLLHCHLLG.WriteTo(PIDKCNDGKEF, OKJODHJBCKJ);
		if (EGCOAJNHLFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(EGCOAJNHLFH);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DGJDJNKONNH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.CGGDBKDMMPF.Length != 0)
		{
			CGGDBKDMMPF = FAGMGGJEEDO.CGGDBKDMMPF;
		}
		HAOLLHCHLLG.Add(FAGMGGJEEDO.HAOLLHCHLLG);
		if (FAGMGGJEEDO.EGCOAJNHLFH != 0)
		{
			EGCOAJNHLFH = FAGMGGJEEDO.EGCOAJNHLFH;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(DGJDJNKONNH FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (CGGDBKDMMPF != FAGMGGJEEDO.CGGDBKDMMPF)
		{
			return false;
		}
		if (!HAOLLHCHLLG.Equals(FAGMGGJEEDO.HAOLLHCHLLG))
		{
			return false;
		}
		if (EGCOAJNHLFH != FAGMGGJEEDO.EGCOAJNHLFH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DGJDJNKONNH(DGJDJNKONNH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		DANNGMOMDMH = FAGMGGJEEDO.DANNGMOMDMH;
		HAOLLHCHLLG = FAGMGGJEEDO.HAOLLHCHLLG.Clone();
		DCJMBCCLLFK = FAGMGGJEEDO.DCJMBCCLLFK;
	}
}
