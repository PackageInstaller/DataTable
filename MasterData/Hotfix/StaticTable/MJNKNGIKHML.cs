using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MJNKNGIKHML : FNJFJGIKAEC, IMessage<MJNKNGIKHML>, IMessage, IEquatable<MJNKNGIKHML>, IDeepCloneable<MJNKNGIKHML>
{
	private static readonly MessageParser<MJNKNGIKHML> MMNJJHHIGGP = new MessageParser<MJNKNGIKHML>(() => new MJNKNGIKHML());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int CABMFABGCBA = 3;

	private uint GBKOOPDCDJM;

	public const int OKMLHDAHKMB = 4;

	private static readonly MapField<uint, uint>.Codec JEHNMJICHEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> NGCHFKAFNBN = new MapField<uint, uint>();

	public const int MJKOOOBKBDP = 5;

	private JPKBLHJDOAI KCBCLDAGKAK;

	[DebuggerNonUserCode]
	public static MessageParser<MJNKNGIKHML> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventWorldbossVoucherRewardsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OHPINKDIPNB
	{
		get
		{
			return GBKOOPDCDJM;
		}
		set
		{
			GBKOOPDCDJM = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> CDLGLPAMBLK => NGCHFKAFNBN;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint EHDNIIBHCKE => OHPINKDIPNB;

	public MapField<uint, uint> MJBEIBBKNIN => CDLGLPAMBLK;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	[DebuggerNonUserCode]
	public MJNKNGIKHML Clone()
	{
		return new MJNKNGIKHML(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MJNKNGIKHML FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.OHPINKDIPNB != 0)
		{
			OHPINKDIPNB = FAGMGGJEEDO.OHPINKDIPNB;
		}
		NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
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
		if (OHPINKDIPNB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OHPINKDIPNB);
		}
		NGCHFKAFNBN.WriteTo(PIDKCNDGKEF, JEHNMJICHEL);
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
	}

	[DebuggerNonUserCode]
	public MJNKNGIKHML(MJNKNGIKHML FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		GBKOOPDCDJM = FAGMGGJEEDO.GBKOOPDCDJM;
		NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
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
				OHPINKDIPNB = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				NGCHFKAFNBN.AddEntriesFrom(NJLELAOLJLP, JEHNMJICHEL);
				break;
			case 42u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MJNKNGIKHML FAGMGGJEEDO)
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
		if (OHPINKDIPNB != FAGMGGJEEDO.OHPINKDIPNB)
		{
			return false;
		}
		if (!CDLGLPAMBLK.Equals(FAGMGGJEEDO.CDLGLPAMBLK))
		{
			return false;
		}
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public MJNKNGIKHML()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MJNKNGIKHML);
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
		if (OHPINKDIPNB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHPINKDIPNB);
		}
		num += NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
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
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (OHPINKDIPNB != 0)
		{
			num ^= OHPINKDIPNB.GetHashCode();
		}
		num ^= CDLGLPAMBLK.GetHashCode();
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		return num;
	}
}
