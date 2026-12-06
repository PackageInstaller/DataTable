using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AJNHOJIODBH : FNJFJGIKAEC, IMessage<AJNHOJIODBH>, IMessage, IEquatable<AJNHOJIODBH>, IDeepCloneable<AJNHOJIODBH>
{
	private static readonly MessageParser<AJNHOJIODBH> MMNJJHHIGGP = new MessageParser<AJNHOJIODBH>(() => new AJNHOJIODBH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GMIJBHMMJPH = 2;

	private uint JCBGFDPAJJD;

	public const int AKONMIAHIAD = 3;

	private static readonly MapField<uint, uint>.Codec GPDLPDBPDJI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> EKOLAANGPJK = new MapField<uint, uint>();

	public const int MBMJFJEAHBL = 4;

	private static readonly MapField<uint, uint>.Codec GMOBGDBIEBF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> DEOPPPBJKIP = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<AJNHOJIODBH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackUpActReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DLNMMODBIIJ
	{
		get
		{
			return JCBGFDPAJJD;
		}
		set
		{
			JCBGFDPAJJD = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> BCMGLEJMOKJ => EKOLAANGPJK;

	[DebuggerNonUserCode]
	public MapField<uint, uint> LAKPPLJHENN => DEOPPPBJKIP;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint INBEPFFJIJG => DLNMMODBIIJ;

	public MapField<uint, uint> FMIIJLHHLHJ => BCMGLEJMOKJ;

	public MapField<uint, uint> INKIHDIHNHJ => LAKPPLJHENN;

	[DebuggerNonUserCode]
	public AJNHOJIODBH()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (DLNMMODBIIJ != 0)
		{
			num ^= DLNMMODBIIJ.GetHashCode();
		}
		num ^= BCMGLEJMOKJ.GetHashCode();
		return num ^ LAKPPLJHENN.GetHashCode();
	}

	[DebuggerNonUserCode]
	public AJNHOJIODBH(AJNHOJIODBH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCBGFDPAJJD = FAGMGGJEEDO.JCBGFDPAJJD;
		EKOLAANGPJK = FAGMGGJEEDO.EKOLAANGPJK.Clone();
		DEOPPPBJKIP = FAGMGGJEEDO.DEOPPPBJKIP.Clone();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(AJNHOJIODBH FAGMGGJEEDO)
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
		if (DLNMMODBIIJ != FAGMGGJEEDO.DLNMMODBIIJ)
		{
			return false;
		}
		if (!BCMGLEJMOKJ.Equals(FAGMGGJEEDO.BCMGLEJMOKJ))
		{
			return false;
		}
		if (!LAKPPLJHENN.Equals(FAGMGGJEEDO.LAKPPLJHENN))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AJNHOJIODBH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DLNMMODBIIJ != 0)
			{
				DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
			}
			EKOLAANGPJK.Add(FAGMGGJEEDO.EKOLAANGPJK);
			DEOPPPBJKIP.Add(FAGMGGJEEDO.DEOPPPBJKIP);
		}
	}

	[DebuggerNonUserCode]
	public AJNHOJIODBH Clone()
	{
		return new AJNHOJIODBH(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (DLNMMODBIIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLNMMODBIIJ);
		}
		num += EKOLAANGPJK.CalculateSize(GPDLPDBPDJI);
		return num + DEOPPPBJKIP.CalculateSize(GMOBGDBIEBF);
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
				DLNMMODBIIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				EKOLAANGPJK.AddEntriesFrom(NJLELAOLJLP, GPDLPDBPDJI);
				break;
			case 34u:
				DEOPPPBJKIP.AddEntriesFrom(NJLELAOLJLP, GMOBGDBIEBF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DLNMMODBIIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DLNMMODBIIJ);
		}
		EKOLAANGPJK.WriteTo(PIDKCNDGKEF, GPDLPDBPDJI);
		DEOPPPBJKIP.WriteTo(PIDKCNDGKEF, GMOBGDBIEBF);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AJNHOJIODBH);
	}
}
