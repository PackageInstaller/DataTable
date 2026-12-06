using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ECDKGCALJHN : FNJFJGIKAEC, IMessage<ECDKGCALJHN>, IMessage, IEquatable<ECDKGCALJHN>, IDeepCloneable<ECDKGCALJHN>
{
	private static readonly MessageParser<ECDKGCALJHN> MMNJJHHIGGP = new MessageParser<ECDKGCALJHN>(() => new ECDKGCALJHN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int OGGKMPOMEOH = 4;

	private static readonly FieldCodec<uint> NALEKNCGDAF = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> BCMOCLBBOBE = new RepeatedField<uint>();

	public const int OKMLHDAHKMB = 5;

	private static readonly MapField<uint, uint>.Codec JEHNMJICHEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> NGCHFKAFNBN = new MapField<uint, uint>();

	public const int LDBKOBEKJOC = 6;

	private uint BMJEFOFNIJH;

	public const int ENOHJGFBMOJ = 7;

	private JPKBLHJDOAI FIJGNKEPAHO;

	public const int NDLKNPMDJIM = 8;

	private string JIBMPOAPHIH = "";

	[DebuggerNonUserCode]
	public static MessageParser<ECDKGCALJHN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventWorldbossRankRewardsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NNNPBEJJEGB => BCMOCLBBOBE;

	[DebuggerNonUserCode]
	public MapField<uint, uint> CDLGLPAMBLK => NGCHFKAFNBN;

	[DebuggerNonUserCode]
	public uint CAKGAAIOOKB
	{
		get
		{
			return BMJEFOFNIJH;
		}
		set
		{
			BMJEFOFNIJH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LIKDJPIGFAF
	{
		get
		{
			return FIJGNKEPAHO;
		}
		set
		{
			FIJGNKEPAHO = value;
		}
	}

	[DebuggerNonUserCode]
	public string MONHCAFLHEC
	{
		get
		{
			return JIBMPOAPHIH;
		}
		set
		{
			JIBMPOAPHIH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<uint> JJKHNFCHHJJ => NNNPBEJJEGB;

	public MapField<uint, uint> MJBEIBBKNIN => CDLGLPAMBLK;

	public uint PKGIHDBBOEF => CAKGAAIOOKB;

	public JPKBLHJDOAI HPHDIBDIACK => LIKDJPIGFAF;

	public string BAIGLBJKNNF => MONHCAFLHEC;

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
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= BCMOCLBBOBE.GetHashCode();
		num ^= CDLGLPAMBLK.GetHashCode();
		if (CAKGAAIOOKB != 0)
		{
			num ^= CAKGAAIOOKB.GetHashCode();
		}
		if (FIJGNKEPAHO != null)
		{
			num ^= LIKDJPIGFAF.GetHashCode();
		}
		if (MONHCAFLHEC.Length != 0)
		{
			num ^= MONHCAFLHEC.GetHashCode();
		}
		return num;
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				BCMOCLBBOBE.AddEntriesFrom(NJLELAOLJLP, NALEKNCGDAF);
				break;
			case 42u:
				NGCHFKAFNBN.AddEntriesFrom(NJLELAOLJLP, JEHNMJICHEL);
				break;
			case 48u:
				CAKGAAIOOKB = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (FIJGNKEPAHO == null)
				{
					FIJGNKEPAHO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FIJGNKEPAHO);
				break;
			case 66u:
				MONHCAFLHEC = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(ECDKGCALJHN FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!BCMOCLBBOBE.Equals(FAGMGGJEEDO.BCMOCLBBOBE))
		{
			return false;
		}
		if (!CDLGLPAMBLK.Equals(FAGMGGJEEDO.CDLGLPAMBLK))
		{
			return false;
		}
		if (CAKGAAIOOKB != FAGMGGJEEDO.CAKGAAIOOKB)
		{
			return false;
		}
		if (!object.Equals(LIKDJPIGFAF, FAGMGGJEEDO.LIKDJPIGFAF))
		{
			return false;
		}
		if (MONHCAFLHEC != FAGMGGJEEDO.MONHCAFLHEC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public ECDKGCALJHN(ECDKGCALJHN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		BCMOCLBBOBE = FAGMGGJEEDO.BCMOCLBBOBE.Clone();
		NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
		BMJEFOFNIJH = FAGMGGJEEDO.BMJEFOFNIJH;
		LIKDJPIGFAF = ((FAGMGGJEEDO.FIJGNKEPAHO != null) ? FAGMGGJEEDO.LIKDJPIGFAF.Clone() : null);
		JIBMPOAPHIH = FAGMGGJEEDO.JIBMPOAPHIH;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ECDKGCALJHN);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ECDKGCALJHN()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ECDKGCALJHN FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		BCMOCLBBOBE.Add(FAGMGGJEEDO.BCMOCLBBOBE);
		NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
		if (FAGMGGJEEDO.CAKGAAIOOKB != 0)
		{
			CAKGAAIOOKB = FAGMGGJEEDO.CAKGAAIOOKB;
		}
		if (FAGMGGJEEDO.FIJGNKEPAHO != null)
		{
			if (FIJGNKEPAHO == null)
			{
				FIJGNKEPAHO = new JPKBLHJDOAI();
			}
			LIKDJPIGFAF.MergeFrom(FAGMGGJEEDO.LIKDJPIGFAF);
		}
		if (FAGMGGJEEDO.MONHCAFLHEC.Length != 0)
		{
			MONHCAFLHEC = FAGMGGJEEDO.MONHCAFLHEC;
		}
	}

	[DebuggerNonUserCode]
	public ECDKGCALJHN Clone()
	{
		return new ECDKGCALJHN(this);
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
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += BCMOCLBBOBE.CalculateSize(NALEKNCGDAF);
		num += NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
		if (CAKGAAIOOKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CAKGAAIOOKB);
		}
		if (FIJGNKEPAHO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LIKDJPIGFAF);
		}
		if (MONHCAFLHEC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MONHCAFLHEC);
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
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		BCMOCLBBOBE.WriteTo(PIDKCNDGKEF, NALEKNCGDAF);
		NGCHFKAFNBN.WriteTo(PIDKCNDGKEF, JEHNMJICHEL);
		if (CAKGAAIOOKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CAKGAAIOOKB);
		}
		if (FIJGNKEPAHO != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(LIKDJPIGFAF);
		}
		if (MONHCAFLHEC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(MONHCAFLHEC);
		}
	}
}
