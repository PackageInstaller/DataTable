using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OGIKAMFKNII : FNJFJGIKAEC, IMessage<OGIKAMFKNII>, IMessage, IEquatable<OGIKAMFKNII>, IDeepCloneable<OGIKAMFKNII>
{
	private static readonly MessageParser<OGIKAMFKNII> MMNJJHHIGGP = new MessageParser<OGIKAMFKNII>(() => new OGIKAMFKNII());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int OEJODKMGLDO = 4;

	private uint LOPEJALLJGG;

	public const int KCONLHGGNNB = 5;

	private static readonly FieldCodec<uint> JHBDFLADKNC = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> AAEBHPINAEH = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<OGIKAMFKNII> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleWeaponReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FHNOPIJEJMA
	{
		get
		{
			return LOPEJALLJGG;
		}
		set
		{
			LOPEJALLJGG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GNOOOOPEJOF => AAEBHPINAEH;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint FBGGANHPOHP => FHNOPIJEJMA;

	public RepeatedField<uint> KJCHMMEBAEE => GNOOOOPEJOF;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (FHNOPIJEJMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FHNOPIJEJMA);
		}
		AAEBHPINAEH.WriteTo(PIDKCNDGKEF, JHBDFLADKNC);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OGIKAMFKNII FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BJHCINKIEBB != 0)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.FHNOPIJEJMA != 0)
			{
				FHNOPIJEJMA = FAGMGGJEEDO.FHNOPIJEJMA;
			}
			AAEBHPINAEH.Add(FAGMGGJEEDO.AAEBHPINAEH);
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
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (FHNOPIJEJMA != 0)
		{
			num ^= FHNOPIJEJMA.GetHashCode();
		}
		return num ^ AAEBHPINAEH.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OGIKAMFKNII);
	}

	[DebuggerNonUserCode]
	public OGIKAMFKNII()
	{
	}

	[DebuggerNonUserCode]
	public OGIKAMFKNII(OGIKAMFKNII FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		LOPEJALLJGG = FAGMGGJEEDO.LOPEJALLJGG;
		AAEBHPINAEH = FAGMGGJEEDO.AAEBHPINAEH.Clone();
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				FHNOPIJEJMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				AAEBHPINAEH.AddEntriesFrom(NJLELAOLJLP, JHBDFLADKNC);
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
	public OGIKAMFKNII Clone()
	{
		return new OGIKAMFKNII(this);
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
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (FHNOPIJEJMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHNOPIJEJMA);
		}
		return num + AAEBHPINAEH.CalculateSize(JHBDFLADKNC);
	}

	[DebuggerNonUserCode]
	public bool Equals(OGIKAMFKNII FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (FHNOPIJEJMA != FAGMGGJEEDO.FHNOPIJEJMA)
		{
			return false;
		}
		if (!AAEBHPINAEH.Equals(FAGMGGJEEDO.AAEBHPINAEH))
		{
			return false;
		}
		return true;
	}
}
