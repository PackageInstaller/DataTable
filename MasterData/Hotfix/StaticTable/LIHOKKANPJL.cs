using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LIHOKKANPJL : FNJFJGIKAEC, IMessage<LIHOKKANPJL>, IMessage, IEquatable<LIHOKKANPJL>, IDeepCloneable<LIHOKKANPJL>
{
	private static readonly MessageParser<LIHOKKANPJL> MMNJJHHIGGP = new MessageParser<LIHOKKANPJL>(() => new LIHOKKANPJL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HCOHDKJEGLB = 2;

	private uint KDMHOCADNGI;

	public const int PJMDAACLLLI = 3;

	private uint BOIFIBIGJHD;

	public const int HGDPAEDOMCG = 4;

	private uint NPLJLMHKGDE;

	[DebuggerNonUserCode]
	public static MessageParser<LIHOKKANPJL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeChipPackageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HHPLEHHLHJN
	{
		get
		{
			return KDMHOCADNGI;
		}
		set
		{
			KDMHOCADNGI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CDMPNDFNAMH
	{
		get
		{
			return BOIFIBIGJHD;
		}
		set
		{
			BOIFIBIGJHD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OIHOGHDOJED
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OFKJHKMEIFI => HHPLEHHLHJN;

	public uint EJPAFNHIGIC => CDMPNDFNAMH;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public LIHOKKANPJL Clone()
	{
		return new LIHOKKANPJL(this);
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
				HHPLEHHLHJN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CDMPNDFNAMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LIHOKKANPJL()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LIHOKKANPJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HHPLEHHLHJN != 0)
			{
				HHPLEHHLHJN = FAGMGGJEEDO.HHPLEHHLHJN;
			}
			if (FAGMGGJEEDO.CDMPNDFNAMH != 0)
			{
				CDMPNDFNAMH = FAGMGGJEEDO.CDMPNDFNAMH;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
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
		if (HHPLEHHLHJN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HHPLEHHLHJN);
		}
		if (CDMPNDFNAMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CDMPNDFNAMH);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LIHOKKANPJL FAGMGGJEEDO)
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
		if (HHPLEHHLHJN != FAGMGGJEEDO.HHPLEHHLHJN)
		{
			return false;
		}
		if (CDMPNDFNAMH != FAGMGGJEEDO.CDMPNDFNAMH)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HHPLEHHLHJN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HHPLEHHLHJN);
		}
		if (CDMPNDFNAMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CDMPNDFNAMH);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LIHOKKANPJL);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HHPLEHHLHJN != 0)
		{
			num ^= HHPLEHHLHJN.GetHashCode();
		}
		if (CDMPNDFNAMH != 0)
		{
			num ^= CDMPNDFNAMH.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LIHOKKANPJL(LIHOKKANPJL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KDMHOCADNGI = FAGMGGJEEDO.KDMHOCADNGI;
		BOIFIBIGJHD = FAGMGGJEEDO.BOIFIBIGJHD;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
	}
}
