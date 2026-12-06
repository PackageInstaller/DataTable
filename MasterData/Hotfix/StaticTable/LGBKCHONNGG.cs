using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LGBKCHONNGG : FNJFJGIKAEC, IMessage<LGBKCHONNGG>, IMessage, IEquatable<LGBKCHONNGG>, IDeepCloneable<LGBKCHONNGG>
{
	private static readonly MessageParser<LGBKCHONNGG> MMNJJHHIGGP = new MessageParser<LGBKCHONNGG>(() => new LGBKCHONNGG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BNMDEAHMEAN = 2;

	private uint JBNBOIGABIF;

	public const int BNIPBDAPHNK = 3;

	private uint HIGNPBFLPID;

	public const int OHHKMGNDMCF = 4;

	private uint KMJEGIBGAKM;

	[DebuggerNonUserCode]
	public static MessageParser<LGBKCHONNGG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeOpeningItemReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HBFDJDMDBBH
	{
		get
		{
			return JBNBOIGABIF;
		}
		set
		{
			JBNBOIGABIF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MPBEGGOGKOH
	{
		get
		{
			return HIGNPBFLPID;
		}
		set
		{
			HIGNPBFLPID = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ABDDAFNOMHJ
	{
		get
		{
			return KMJEGIBGAKM;
		}
		set
		{
			KMJEGIBGAKM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JMJDKEBCHOH => HBFDJDMDBBH;

	public uint PLDOCPIKIBF => MPBEGGOGKOH;

	public uint ELGAKMLMMOA => ABDDAFNOMHJ;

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
				HBFDJDMDBBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MPBEGGOGKOH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				ABDDAFNOMHJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HBFDJDMDBBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBFDJDMDBBH);
		}
		if (MPBEGGOGKOH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MPBEGGOGKOH);
		}
		if (ABDDAFNOMHJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABDDAFNOMHJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LGBKCHONNGG(LGBKCHONNGG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JBNBOIGABIF = FAGMGGJEEDO.JBNBOIGABIF;
		HIGNPBFLPID = FAGMGGJEEDO.HIGNPBFLPID;
		KMJEGIBGAKM = FAGMGGJEEDO.KMJEGIBGAKM;
	}

	[DebuggerNonUserCode]
	public LGBKCHONNGG Clone()
	{
		return new LGBKCHONNGG(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HBFDJDMDBBH != 0)
		{
			num ^= HBFDJDMDBBH.GetHashCode();
		}
		if (MPBEGGOGKOH != 0)
		{
			num ^= MPBEGGOGKOH.GetHashCode();
		}
		if (ABDDAFNOMHJ != 0)
		{
			num ^= ABDDAFNOMHJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LGBKCHONNGG);
	}

	[DebuggerNonUserCode]
	public bool Equals(LGBKCHONNGG FAGMGGJEEDO)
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
		if (HBFDJDMDBBH != FAGMGGJEEDO.HBFDJDMDBBH)
		{
			return false;
		}
		if (MPBEGGOGKOH != FAGMGGJEEDO.MPBEGGOGKOH)
		{
			return false;
		}
		if (ABDDAFNOMHJ != FAGMGGJEEDO.ABDDAFNOMHJ)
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
		if (HBFDJDMDBBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HBFDJDMDBBH);
		}
		if (MPBEGGOGKOH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MPBEGGOGKOH);
		}
		if (ABDDAFNOMHJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ABDDAFNOMHJ);
		}
	}

	[DebuggerNonUserCode]
	public LGBKCHONNGG()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LGBKCHONNGG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HBFDJDMDBBH != 0)
			{
				HBFDJDMDBBH = FAGMGGJEEDO.HBFDJDMDBBH;
			}
			if (FAGMGGJEEDO.MPBEGGOGKOH != 0)
			{
				MPBEGGOGKOH = FAGMGGJEEDO.MPBEGGOGKOH;
			}
			if (FAGMGGJEEDO.ABDDAFNOMHJ != 0)
			{
				ABDDAFNOMHJ = FAGMGGJEEDO.ABDDAFNOMHJ;
			}
		}
	}
}
