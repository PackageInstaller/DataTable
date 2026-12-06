using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JAJPAGIEILM : IMessage<JAJPAGIEILM>, IMessage, IEquatable<JAJPAGIEILM>, IDeepCloneable<JAJPAGIEILM>, IBufferMessage
{
	private static readonly MessageParser<JAJPAGIEILM> MMNJJHHIGGP = new MessageParser<JAJPAGIEILM>(() => new JAJPAGIEILM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CFGHCIIPFNJ = 1;

	private uint LHDAJFJDNGB;

	public const int HOFEIGJJBHE = 2;

	private static readonly FieldCodec<JMIFFHFICEO> ONJGKLGKAOI = FieldCodec.ForMessage(18u, JMIFFHFICEO.IDHIIDONIOL);

	private readonly RepeatedField<JMIFFHFICEO> HELJGCENGLP = new RepeatedField<JMIFFHFICEO>();

	public const int IGFIFPCMLMN = 3;

	private static readonly FieldCodec<FNMEMOPNLLJ> DFEFPELHKHE = FieldCodec.ForMessage(26u, FNMEMOPNLLJ.IDHIIDONIOL);

	private readonly RepeatedField<FNMEMOPNLLJ> GJMHOOKCBNC = new RepeatedField<FNMEMOPNLLJ>();

	public const int CIOIMHNLEAA = 4;

	private JFMJPOGGDGO LFGCFDAFCAH;

	public const int NPKAJJOFGMC = 5;

	private int DOIFLMFAFNM;

	public const int BNPMIKNOMOO = 6;

	private int JKJNACFOMCH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JAJPAGIEILM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GLNBLEOKKKC.AJBGJDMNCDO.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FDGBMNHFJAL
	{
		get
		{
			return LHDAJFJDNGB;
		}
		set
		{
			LHDAJFJDNGB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<JMIFFHFICEO> CPKAEMIMMKK => HELJGCENGLP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FNMEMOPNLLJ> JIGJBMGEHKN => GJMHOOKCBNC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JFMJPOGGDGO AKMIHLBIKOH
	{
		get
		{
			return LFGCFDAFCAH;
		}
		set
		{
			LFGCFDAFCAH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KBOAENIGFPA
	{
		get
		{
			return DOIFLMFAFNM;
		}
		set
		{
			DOIFLMFAFNM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ELJOPMMGKAH
	{
		get
		{
			return JKJNACFOMCH;
		}
		set
		{
			JKJNACFOMCH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FDGBMNHFJAL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FDGBMNHFJAL);
		}
		num += HELJGCENGLP.CalculateSize(ONJGKLGKAOI);
		num += GJMHOOKCBNC.CalculateSize(DFEFPELHKHE);
		if (LFGCFDAFCAH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AKMIHLBIKOH);
		}
		if (KBOAENIGFPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KBOAENIGFPA);
		}
		if (ELJOPMMGKAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ELJOPMMGKAH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JAJPAGIEILM(JAJPAGIEILM FAGMGGJEEDO)
		: this()
	{
		LHDAJFJDNGB = FAGMGGJEEDO.LHDAJFJDNGB;
		HELJGCENGLP = FAGMGGJEEDO.HELJGCENGLP.Clone();
		GJMHOOKCBNC = FAGMGGJEEDO.GJMHOOKCBNC.Clone();
		LFGCFDAFCAH = ((FAGMGGJEEDO.LFGCFDAFCAH != null) ? FAGMGGJEEDO.LFGCFDAFCAH.Clone() : null);
		DOIFLMFAFNM = FAGMGGJEEDO.DOIFLMFAFNM;
		JKJNACFOMCH = FAGMGGJEEDO.JKJNACFOMCH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JAJPAGIEILM Clone()
	{
		return new JAJPAGIEILM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JAJPAGIEILM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				FDGBMNHFJAL = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				HELJGCENGLP.AddEntriesFrom(ref NJLELAOLJLP, ONJGKLGKAOI);
				break;
			case 26u:
				GJMHOOKCBNC.AddEntriesFrom(ref NJLELAOLJLP, DFEFPELHKHE);
				break;
			case 34u:
				if (LFGCFDAFCAH == null)
				{
					AKMIHLBIKOH = new JFMJPOGGDGO();
				}
				NJLELAOLJLP.ReadMessage(AKMIHLBIKOH);
				break;
			case 40u:
				KBOAENIGFPA = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				ELJOPMMGKAH = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JAJPAGIEILM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FDGBMNHFJAL != FAGMGGJEEDO.FDGBMNHFJAL)
		{
			return false;
		}
		if (!HELJGCENGLP.Equals(FAGMGGJEEDO.HELJGCENGLP))
		{
			return false;
		}
		if (!GJMHOOKCBNC.Equals(FAGMGGJEEDO.GJMHOOKCBNC))
		{
			return false;
		}
		if (!object.Equals(AKMIHLBIKOH, FAGMGGJEEDO.AKMIHLBIKOH))
		{
			return false;
		}
		if (KBOAENIGFPA != FAGMGGJEEDO.KBOAENIGFPA)
		{
			return false;
		}
		if (ELJOPMMGKAH != FAGMGGJEEDO.ELJOPMMGKAH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FDGBMNHFJAL != 0)
		{
			num ^= FDGBMNHFJAL.GetHashCode();
		}
		num ^= HELJGCENGLP.GetHashCode();
		num ^= GJMHOOKCBNC.GetHashCode();
		if (LFGCFDAFCAH != null)
		{
			num ^= AKMIHLBIKOH.GetHashCode();
		}
		if (KBOAENIGFPA != 0)
		{
			num ^= KBOAENIGFPA.GetHashCode();
		}
		if (ELJOPMMGKAH != 0)
		{
			num ^= ELJOPMMGKAH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JAJPAGIEILM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FDGBMNHFJAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FDGBMNHFJAL);
		}
		HELJGCENGLP.WriteTo(ref PIDKCNDGKEF, ONJGKLGKAOI);
		GJMHOOKCBNC.WriteTo(ref PIDKCNDGKEF, DFEFPELHKHE);
		if (LFGCFDAFCAH != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(AKMIHLBIKOH);
		}
		if (KBOAENIGFPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(KBOAENIGFPA);
		}
		if (ELJOPMMGKAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(ELJOPMMGKAH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JAJPAGIEILM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FDGBMNHFJAL != 0)
		{
			FDGBMNHFJAL = FAGMGGJEEDO.FDGBMNHFJAL;
		}
		HELJGCENGLP.Add(FAGMGGJEEDO.HELJGCENGLP);
		GJMHOOKCBNC.Add(FAGMGGJEEDO.GJMHOOKCBNC);
		if (FAGMGGJEEDO.LFGCFDAFCAH != null)
		{
			if (LFGCFDAFCAH == null)
			{
				AKMIHLBIKOH = new JFMJPOGGDGO();
			}
			AKMIHLBIKOH.MergeFrom(FAGMGGJEEDO.AKMIHLBIKOH);
		}
		if (FAGMGGJEEDO.KBOAENIGFPA != 0)
		{
			KBOAENIGFPA = FAGMGGJEEDO.KBOAENIGFPA;
		}
		if (FAGMGGJEEDO.ELJOPMMGKAH != 0)
		{
			ELJOPMMGKAH = FAGMGGJEEDO.ELJOPMMGKAH;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
