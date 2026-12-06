using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BLKGMNAIGJP : FNJFJGIKAEC, IMessage<BLKGMNAIGJP>, IMessage, IEquatable<BLKGMNAIGJP>, IDeepCloneable<BLKGMNAIGJP>
{
	private static readonly MessageParser<BLKGMNAIGJP> MMNJJHHIGGP = new MessageParser<BLKGMNAIGJP>(() => new BLKGMNAIGJP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int KPKNHBOFNKJ = 3;

	private static readonly FieldCodec<uint> MDGGMFNOPBC = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> ICBMAKDANBF = new RepeatedField<uint>();

	public const int FLEPMGIBJGC = 4;

	private long DAFFCLJHDBD;

	[DebuggerNonUserCode]
	public static MessageParser<BLKGMNAIGJP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemTutorialRulesReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> JJJJFNFNCAI => ICBMAKDANBF;

	[DebuggerNonUserCode]
	public long MLCOOAOBICE
	{
		get
		{
			return DAFFCLJHDBD;
		}
		set
		{
			DAFFCLJHDBD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<uint> FJOHFBDLKDH => JJJJFNFNCAI;

	public long BJJPOJCNPMP => MLCOOAOBICE;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += ICBMAKDANBF.CalculateSize(MDGGMFNOPBC);
		if (MLCOOAOBICE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MLCOOAOBICE);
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				ICBMAKDANBF.AddEntriesFrom(NJLELAOLJLP, MDGGMFNOPBC);
				break;
			case 32u:
				MLCOOAOBICE = NJLELAOLJLP.ReadInt64();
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
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= ICBMAKDANBF.GetHashCode();
		if (MLCOOAOBICE != 0L)
		{
			num ^= MLCOOAOBICE.GetHashCode();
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
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		ICBMAKDANBF.WriteTo(PIDKCNDGKEF, MDGGMFNOPBC);
		if (MLCOOAOBICE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(MLCOOAOBICE);
		}
	}

	[DebuggerNonUserCode]
	public BLKGMNAIGJP()
	{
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
	public BLKGMNAIGJP(BLKGMNAIGJP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF.Clone();
		DAFFCLJHDBD = FAGMGGJEEDO.DAFFCLJHDBD;
	}

	[DebuggerNonUserCode]
	public bool Equals(BLKGMNAIGJP FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!ICBMAKDANBF.Equals(FAGMGGJEEDO.ICBMAKDANBF))
		{
			return false;
		}
		if (MLCOOAOBICE != FAGMGGJEEDO.MLCOOAOBICE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public BLKGMNAIGJP Clone()
	{
		return new BLKGMNAIGJP(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BLKGMNAIGJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			ICBMAKDANBF.Add(FAGMGGJEEDO.ICBMAKDANBF);
			if (FAGMGGJEEDO.MLCOOAOBICE != 0L)
			{
				MLCOOAOBICE = FAGMGGJEEDO.MLCOOAOBICE;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BLKGMNAIGJP);
	}
}
