using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OCIFEJLGGIK : FNJFJGIKAEC, IMessage<OCIFEJLGGIK>, IMessage, IEquatable<OCIFEJLGGIK>, IDeepCloneable<OCIFEJLGGIK>
{
	private static readonly MessageParser<OCIFEJLGGIK> MMNJJHHIGGP = new MessageParser<OCIFEJLGGIK>(() => new OCIFEJLGGIK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LIMEMMDHFFK = 2;

	private static readonly FieldCodec<uint> LADBLNHEDCA = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> KAIFPOMCAAG = new RepeatedField<uint>();

	public const int OCFMDFJCKNJ = 3;

	private uint MPILACDPBEC;

	public const int IAGGMJGEMEE = 4;

	private uint JBNMFAGLDIC;

	[DebuggerNonUserCode]
	public static MessageParser<OCIFEJLGGIK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageEnemyGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> IHBBCFGAKCH => KAIFPOMCAAG;

	[DebuggerNonUserCode]
	public uint ANNNMMPDFEM
	{
		get
		{
			return MPILACDPBEC;
		}
		set
		{
			MPILACDPBEC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NGDLLKAKAIO
	{
		get
		{
			return JBNMFAGLDIC;
		}
		set
		{
			JBNMFAGLDIC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> CJMNKOPNMGO => IHBBCFGAKCH;

	public uint PINALFCCOBG => ANNNMMPDFEM;

	public uint LHANPFPKDAI => NGDLLKAKAIO;

	[DebuggerNonUserCode]
	public OCIFEJLGGIK Clone()
	{
		return new OCIFEJLGGIK(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += KAIFPOMCAAG.CalculateSize(LADBLNHEDCA);
		if (ANNNMMPDFEM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ANNNMMPDFEM);
		}
		if (NGDLLKAKAIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGDLLKAKAIO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public OCIFEJLGGIK()
	{
	}

	[DebuggerNonUserCode]
	public OCIFEJLGGIK(OCIFEJLGGIK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KAIFPOMCAAG = FAGMGGJEEDO.KAIFPOMCAAG.Clone();
		MPILACDPBEC = FAGMGGJEEDO.MPILACDPBEC;
		JBNMFAGLDIC = FAGMGGJEEDO.JBNMFAGLDIC;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		KAIFPOMCAAG.WriteTo(PIDKCNDGKEF, LADBLNHEDCA);
		if (ANNNMMPDFEM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ANNNMMPDFEM);
		}
		if (NGDLLKAKAIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NGDLLKAKAIO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OCIFEJLGGIK FAGMGGJEEDO)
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
		if (!KAIFPOMCAAG.Equals(FAGMGGJEEDO.KAIFPOMCAAG))
		{
			return false;
		}
		if (ANNNMMPDFEM != FAGMGGJEEDO.ANNNMMPDFEM)
		{
			return false;
		}
		if (NGDLLKAKAIO != FAGMGGJEEDO.NGDLLKAKAIO)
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
		num ^= KAIFPOMCAAG.GetHashCode();
		if (ANNNMMPDFEM != 0)
		{
			num ^= ANNNMMPDFEM.GetHashCode();
		}
		if (NGDLLKAKAIO != 0)
		{
			num ^= NGDLLKAKAIO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OCIFEJLGGIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			KAIFPOMCAAG.Add(FAGMGGJEEDO.KAIFPOMCAAG);
			if (FAGMGGJEEDO.ANNNMMPDFEM != 0)
			{
				ANNNMMPDFEM = FAGMGGJEEDO.ANNNMMPDFEM;
			}
			if (FAGMGGJEEDO.NGDLLKAKAIO != 0)
			{
				NGDLLKAKAIO = FAGMGGJEEDO.NGDLLKAKAIO;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
			case 18u:
				KAIFPOMCAAG.AddEntriesFrom(NJLELAOLJLP, LADBLNHEDCA);
				break;
			case 24u:
				ANNNMMPDFEM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NGDLLKAKAIO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OCIFEJLGGIK);
	}
}
