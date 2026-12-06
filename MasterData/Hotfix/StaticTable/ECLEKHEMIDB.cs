using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ECLEKHEMIDB : FNJFJGIKAEC, IMessage<ECLEKHEMIDB>, IMessage, IEquatable<ECLEKHEMIDB>, IDeepCloneable<ECLEKHEMIDB>
{
	private static readonly MessageParser<ECLEKHEMIDB> MMNJJHHIGGP = new MessageParser<ECLEKHEMIDB>(() => new ECLEKHEMIDB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KPKNHBOFNKJ = 2;

	private static readonly FieldCodec<string> MDGGMFNOPBC = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> ICBMAKDANBF = new RepeatedField<string>();

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int GALLJLIGJHH = 4;

	private uint CIDNJHGGBMP;

	[DebuggerNonUserCode]
	public static MessageParser<ECLEKHEMIDB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DropPackageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<string> JJJJFNFNCAI => ICBMAKDANBF;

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
	public uint MHFMKPFAMGD
	{
		get
		{
			return CIDNJHGGBMP;
		}
		set
		{
			CIDNJHGGBMP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<string> FJOHFBDLKDH => JJJJFNFNCAI;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint LDIDNCNMGJL => MHFMKPFAMGD;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= ICBMAKDANBF.GetHashCode();
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (MHFMKPFAMGD != 0)
		{
			num ^= MHFMKPFAMGD.GetHashCode();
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
			case 18u:
				ICBMAKDANBF.AddEntriesFrom(NJLELAOLJLP, MDGGMFNOPBC);
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MHFMKPFAMGD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public ECLEKHEMIDB(ECLEKHEMIDB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF.Clone();
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		CIDNJHGGBMP = FAGMGGJEEDO.CIDNJHGGBMP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ECLEKHEMIDB);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ECLEKHEMIDB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			ICBMAKDANBF.Add(FAGMGGJEEDO.ICBMAKDANBF);
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.MHFMKPFAMGD != 0)
			{
				MHFMKPFAMGD = FAGMGGJEEDO.MHFMKPFAMGD;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ECLEKHEMIDB FAGMGGJEEDO)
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
		if (!ICBMAKDANBF.Equals(FAGMGGJEEDO.ICBMAKDANBF))
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (MHFMKPFAMGD != FAGMGGJEEDO.MHFMKPFAMGD)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public ECLEKHEMIDB()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		ICBMAKDANBF.WriteTo(PIDKCNDGKEF, MDGGMFNOPBC);
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (MHFMKPFAMGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MHFMKPFAMGD);
		}
	}

	[DebuggerNonUserCode]
	public ECLEKHEMIDB Clone()
	{
		return new ECLEKHEMIDB(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += ICBMAKDANBF.CalculateSize(MDGGMFNOPBC);
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (MHFMKPFAMGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHFMKPFAMGD);
		}
		return num;
	}
}
