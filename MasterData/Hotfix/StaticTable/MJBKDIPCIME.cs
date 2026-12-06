using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MJBKDIPCIME : FNJFJGIKAEC, IMessage<MJBKDIPCIME>, IMessage, IEquatable<MJBKDIPCIME>, IDeepCloneable<MJBKDIPCIME>
{
	private static readonly MessageParser<MJBKDIPCIME> MMNJJHHIGGP = new MessageParser<MJBKDIPCIME>(() => new MJBKDIPCIME());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GLLIEGCFEOO = 2;

	private bool OIOCEDHIGOK;

	public const int PIIJAADGGIC = 3;

	private uint LJMOIDMGNIN;

	public const int HGDPAEDOMCG = 4;

	private int NPLJLMHKGDE;

	public const int GNNAMBPMCIL = 5;

	private uint JEPPCKFIIBP;

	[DebuggerNonUserCode]
	public static MessageParser<MJBKDIPCIME> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponPolarityReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool FALHHIGPGNG
	{
		get
		{
			return OIOCEDHIGOK;
		}
		set
		{
			OIOCEDHIGOK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MLOIMHAEOCG
	{
		get
		{
			return LJMOIDMGNIN;
		}
		set
		{
			LJMOIDMGNIN = value;
		}
	}

	[DebuggerNonUserCode]
	public int OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JEDIJJMKOEK
	{
		get
		{
			return JEPPCKFIIBP;
		}
		set
		{
			JEPPCKFIIBP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public bool HIHMBAKNBMH => FALHHIGPGNG;

	public uint FPNHOGPOMNO => MLOIMHAEOCG;

	public int HKBKMKOIBMD => OIHOGHDOJED;

	public uint HEOCPCPJNIE => JEDIJJMKOEK;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FALHHIGPGNG)
		{
			num ^= FALHHIGPGNG.GetHashCode();
		}
		if (MLOIMHAEOCG != 0)
		{
			num ^= MLOIMHAEOCG.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		if (JEDIJJMKOEK != 0)
		{
			num ^= JEDIJJMKOEK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FALHHIGPGNG)
		{
			num += 2;
		}
		if (MLOIMHAEOCG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MLOIMHAEOCG);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OIHOGHDOJED);
		}
		if (JEDIJJMKOEK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JEDIJJMKOEK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (FALHHIGPGNG)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(FALHHIGPGNG);
		}
		if (MLOIMHAEOCG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MLOIMHAEOCG);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(OIHOGHDOJED);
		}
		if (JEDIJJMKOEK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JEDIJJMKOEK);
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
				FALHHIGPGNG = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				MLOIMHAEOCG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OIHOGHDOJED = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				JEDIJJMKOEK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public MJBKDIPCIME Clone()
	{
		return new MJBKDIPCIME(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MJBKDIPCIME FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FALHHIGPGNG)
			{
				FALHHIGPGNG = FAGMGGJEEDO.FALHHIGPGNG;
			}
			if (FAGMGGJEEDO.MLOIMHAEOCG != 0)
			{
				MLOIMHAEOCG = FAGMGGJEEDO.MLOIMHAEOCG;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
			if (FAGMGGJEEDO.JEDIJJMKOEK != 0)
			{
				JEDIJJMKOEK = FAGMGGJEEDO.JEDIJJMKOEK;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MJBKDIPCIME);
	}

	[DebuggerNonUserCode]
	public bool Equals(MJBKDIPCIME FAGMGGJEEDO)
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
		if (FALHHIGPGNG != FAGMGGJEEDO.FALHHIGPGNG)
		{
			return false;
		}
		if (MLOIMHAEOCG != FAGMGGJEEDO.MLOIMHAEOCG)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		if (JEDIJJMKOEK != FAGMGGJEEDO.JEDIJJMKOEK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public MJBKDIPCIME(MJBKDIPCIME FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OIOCEDHIGOK = FAGMGGJEEDO.OIOCEDHIGOK;
		LJMOIDMGNIN = FAGMGGJEEDO.LJMOIDMGNIN;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		JEPPCKFIIBP = FAGMGGJEEDO.JEPPCKFIIBP;
	}

	[DebuggerNonUserCode]
	public MJBKDIPCIME()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
