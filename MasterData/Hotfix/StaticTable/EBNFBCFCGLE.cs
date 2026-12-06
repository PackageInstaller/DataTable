using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EBNFBCFCGLE : FNJFJGIKAEC, IMessage<EBNFBCFCGLE>, IMessage, IEquatable<EBNFBCFCGLE>, IDeepCloneable<EBNFBCFCGLE>
{
	private static readonly MessageParser<EBNFBCFCGLE> MMNJJHHIGGP = new MessageParser<EBNFBCFCGLE>(() => new EBNFBCFCGLE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int GMIJBHMMJPH = 3;

	private uint JCBGFDPAJJD;

	public const int HNPGJLBJCIO = 4;

	private static readonly MapField<uint, uint>.Codec IEGIEHDPBKB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> FDFLNENFINM = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EBNFBCFCGLE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsRefreshPriceReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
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
	public MapField<uint, uint> FDGIKCFGPLB => FDFLNENFINM;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint INBEPFFJIJG => DLNMMODBIIJ;

	public MapField<uint, uint> LJIKGLFJAPD => FDGIKCFGPLB;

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
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (DLNMMODBIIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLNMMODBIIJ);
		}
		return num + FDFLNENFINM.CalculateSize(IEGIEHDPBKB);
	}

	[DebuggerNonUserCode]
	public EBNFBCFCGLE Clone()
	{
		return new EBNFBCFCGLE(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (DLNMMODBIIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DLNMMODBIIJ);
		}
		FDFLNENFINM.WriteTo(PIDKCNDGKEF, IEGIEHDPBKB);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EBNFBCFCGLE);
	}

	[DebuggerNonUserCode]
	public EBNFBCFCGLE(EBNFBCFCGLE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		JCBGFDPAJJD = FAGMGGJEEDO.JCBGFDPAJJD;
		FDFLNENFINM = FAGMGGJEEDO.FDFLNENFINM.Clone();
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DLNMMODBIIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				FDFLNENFINM.AddEntriesFrom(NJLELAOLJLP, IEGIEHDPBKB);
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (DLNMMODBIIJ != 0)
		{
			num ^= DLNMMODBIIJ.GetHashCode();
		}
		return num ^ FDGIKCFGPLB.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EBNFBCFCGLE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			if (FAGMGGJEEDO.DLNMMODBIIJ != 0)
			{
				DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
			}
			FDFLNENFINM.Add(FAGMGGJEEDO.FDFLNENFINM);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EBNFBCFCGLE FAGMGGJEEDO)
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
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (DLNMMODBIIJ != FAGMGGJEEDO.DLNMMODBIIJ)
		{
			return false;
		}
		if (!FDGIKCFGPLB.Equals(FAGMGGJEEDO.FDGIKCFGPLB))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public EBNFBCFCGLE()
	{
	}
}
