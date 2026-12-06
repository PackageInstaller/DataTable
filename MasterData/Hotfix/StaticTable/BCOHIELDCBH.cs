using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BCOHIELDCBH : FNJFJGIKAEC, IMessage<BCOHIELDCBH>, IMessage, IEquatable<BCOHIELDCBH>, IDeepCloneable<BCOHIELDCBH>
{
	private static readonly MessageParser<BCOHIELDCBH> MMNJJHHIGGP = new MessageParser<BCOHIELDCBH>(() => new BCOHIELDCBH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int BEHPBBFNDMO = 3;

	private uint LKELOPHJIEH;

	public const int ALODHOIHHLN = 4;

	private uint NJPKMOIPKNI;

	public const int ANMFHBBNCNJ = 5;

	private uint JELBAAGDCMK;

	[DebuggerNonUserCode]
	public static MessageParser<BCOHIELDCBH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougePresetReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GEHDGIPELJC
	{
		get
		{
			return LKELOPHJIEH;
		}
		set
		{
			LKELOPHJIEH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MGHHIKEPMBM
	{
		get
		{
			return NJPKMOIPKNI;
		}
		set
		{
			NJPKMOIPKNI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LJOIKMOOJBD
	{
		get
		{
			return JELBAAGDCMK;
		}
		set
		{
			JELBAAGDCMK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint MFEDIPDEJIO => GEHDGIPELJC;

	public uint BCIJLMDILFL => MGHHIKEPMBM;

	public uint PNBLDENEGLI => LJOIKMOOJBD;

	[DebuggerNonUserCode]
	public BCOHIELDCBH()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BCOHIELDCBH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.GEHDGIPELJC != 0)
			{
				GEHDGIPELJC = FAGMGGJEEDO.GEHDGIPELJC;
			}
			if (FAGMGGJEEDO.MGHHIKEPMBM != 0)
			{
				MGHHIKEPMBM = FAGMGGJEEDO.MGHHIKEPMBM;
			}
			if (FAGMGGJEEDO.LJOIKMOOJBD != 0)
			{
				LJOIKMOOJBD = FAGMGGJEEDO.LJOIKMOOJBD;
			}
		}
	}

	[DebuggerNonUserCode]
	public BCOHIELDCBH Clone()
	{
		return new BCOHIELDCBH(this);
	}

	[DebuggerNonUserCode]
	public BCOHIELDCBH(BCOHIELDCBH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		LKELOPHJIEH = FAGMGGJEEDO.LKELOPHJIEH;
		NJPKMOIPKNI = FAGMGGJEEDO.NJPKMOIPKNI;
		JELBAAGDCMK = FAGMGGJEEDO.JELBAAGDCMK;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BCOHIELDCBH);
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GEHDGIPELJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MGHHIKEPMBM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LJOIKMOOJBD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (GEHDGIPELJC != 0)
		{
			num ^= GEHDGIPELJC.GetHashCode();
		}
		if (MGHHIKEPMBM != 0)
		{
			num ^= MGHHIKEPMBM.GetHashCode();
		}
		if (LJOIKMOOJBD != 0)
		{
			num ^= LJOIKMOOJBD.GetHashCode();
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
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (GEHDGIPELJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEHDGIPELJC);
		}
		if (MGHHIKEPMBM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGHHIKEPMBM);
		}
		if (LJOIKMOOJBD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LJOIKMOOJBD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(BCOHIELDCBH FAGMGGJEEDO)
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
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (GEHDGIPELJC != FAGMGGJEEDO.GEHDGIPELJC)
		{
			return false;
		}
		if (MGHHIKEPMBM != FAGMGGJEEDO.MGHHIKEPMBM)
		{
			return false;
		}
		if (LJOIKMOOJBD != FAGMGGJEEDO.LJOIKMOOJBD)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (GEHDGIPELJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GEHDGIPELJC);
		}
		if (MGHHIKEPMBM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MGHHIKEPMBM);
		}
		if (LJOIKMOOJBD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LJOIKMOOJBD);
		}
	}
}
