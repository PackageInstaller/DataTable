using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JDGJMNINNHB : FNJFJGIKAEC, IMessage<JDGJMNINNHB>, IMessage, IEquatable<JDGJMNINNHB>, IDeepCloneable<JDGJMNINNHB>
{
	private static readonly MessageParser<JDGJMNINNHB> MMNJJHHIGGP = new MessageParser<JDGJMNINNHB>(() => new JDGJMNINNHB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KHLLKGABKOE = 2;

	private uint DCAHDIFBIOI;

	public const int HCOHDKJEGLB = 3;

	private uint KDMHOCADNGI;

	public const int FOFDDJEKHPL = 4;

	private uint DDLFCIHEKCG;

	public const int HGDPAEDOMCG = 5;

	private uint NPLJLMHKGDE;

	[DebuggerNonUserCode]
	public static MessageParser<JDGJMNINNHB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeShopReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLFJFHKMJDB
	{
		get
		{
			return DCAHDIFBIOI;
		}
		set
		{
			DCAHDIFBIOI = value;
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
	public uint JAFMLMPOJFP
	{
		get
		{
			return DDLFCIHEKCG;
		}
		set
		{
			DDLFCIHEKCG = value;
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

	public uint HEBFFNLBPHH => NLFJFHKMJDB;

	public uint OFKJHKMEIFI => HHPLEHHLHJN;

	public uint OAENOCACJPO => JAFMLMPOJFP;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JDGJMNINNHB Clone()
	{
		return new JDGJMNINNHB(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(JDGJMNINNHB FAGMGGJEEDO)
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
		if (NLFJFHKMJDB != FAGMGGJEEDO.NLFJFHKMJDB)
		{
			return false;
		}
		if (HHPLEHHLHJN != FAGMGGJEEDO.HHPLEHHLHJN)
		{
			return false;
		}
		if (JAFMLMPOJFP != FAGMGGJEEDO.JAFMLMPOJFP)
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
		if (NLFJFHKMJDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLFJFHKMJDB);
		}
		if (HHPLEHHLHJN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HHPLEHHLHJN);
		}
		if (JAFMLMPOJFP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JAFMLMPOJFP);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JDGJMNINNHB()
	{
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
				NLFJFHKMJDB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HHPLEHHLHJN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JAFMLMPOJFP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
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
		if (NLFJFHKMJDB != 0)
		{
			num ^= NLFJFHKMJDB.GetHashCode();
		}
		if (HHPLEHHLHJN != 0)
		{
			num ^= HHPLEHHLHJN.GetHashCode();
		}
		if (JAFMLMPOJFP != 0)
		{
			num ^= JAFMLMPOJFP.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JDGJMNINNHB);
	}

	[DebuggerNonUserCode]
	public JDGJMNINNHB(JDGJMNINNHB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DCAHDIFBIOI = FAGMGGJEEDO.DCAHDIFBIOI;
		KDMHOCADNGI = FAGMGGJEEDO.KDMHOCADNGI;
		DDLFCIHEKCG = FAGMGGJEEDO.DDLFCIHEKCG;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JDGJMNINNHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLFJFHKMJDB != 0)
			{
				NLFJFHKMJDB = FAGMGGJEEDO.NLFJFHKMJDB;
			}
			if (FAGMGGJEEDO.HHPLEHHLHJN != 0)
			{
				HHPLEHHLHJN = FAGMGGJEEDO.HHPLEHHLHJN;
			}
			if (FAGMGGJEEDO.JAFMLMPOJFP != 0)
			{
				JAFMLMPOJFP = FAGMGGJEEDO.JAFMLMPOJFP;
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
		if (NLFJFHKMJDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLFJFHKMJDB);
		}
		if (HHPLEHHLHJN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HHPLEHHLHJN);
		}
		if (JAFMLMPOJFP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JAFMLMPOJFP);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
	}
}
