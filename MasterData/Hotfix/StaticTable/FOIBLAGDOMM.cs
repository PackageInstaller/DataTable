using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FOIBLAGDOMM : FNJFJGIKAEC, IMessage<FOIBLAGDOMM>, IMessage, IEquatable<FOIBLAGDOMM>, IDeepCloneable<FOIBLAGDOMM>
{
	private static readonly MessageParser<FOIBLAGDOMM> MMNJJHHIGGP = new MessageParser<FOIBLAGDOMM>(() => new FOIBLAGDOMM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KEDDPBDOCNE = 2;

	private int NLFDODMMIBJ;

	public const int BANDJOGGGDM = 3;

	private int LOACKLAHLPE;

	[DebuggerNonUserCode]
	public static MessageParser<FOIBLAGDOMM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzonePropertyDescReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int HLIKJPEPKBB
	{
		get
		{
			return NLFDODMMIBJ;
		}
		set
		{
			NLFDODMMIBJ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EBPEEBMBNHP
	{
		get
		{
			return LOACKLAHLPE;
		}
		set
		{
			LOACKLAHLPE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int HEJBEHCPKGO => HLIKJPEPKBB;

	public int OFCCBGCGFKG => EBPEEBMBNHP;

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
				HLIKJPEPKBB = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				EBPEEBMBNHP = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FOIBLAGDOMM);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FOIBLAGDOMM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HLIKJPEPKBB != 0)
			{
				HLIKJPEPKBB = FAGMGGJEEDO.HLIKJPEPKBB;
			}
			if (FAGMGGJEEDO.EBPEEBMBNHP != 0)
			{
				EBPEEBMBNHP = FAGMGGJEEDO.EBPEEBMBNHP;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FOIBLAGDOMM FAGMGGJEEDO)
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
		if (HLIKJPEPKBB != FAGMGGJEEDO.HLIKJPEPKBB)
		{
			return false;
		}
		if (EBPEEBMBNHP != FAGMGGJEEDO.EBPEEBMBNHP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FOIBLAGDOMM Clone()
	{
		return new FOIBLAGDOMM(this);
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
		if (HLIKJPEPKBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(HLIKJPEPKBB);
		}
		if (EBPEEBMBNHP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(EBPEEBMBNHP);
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
		if (HLIKJPEPKBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HLIKJPEPKBB);
		}
		if (EBPEEBMBNHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EBPEEBMBNHP);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FOIBLAGDOMM(FOIBLAGDOMM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NLFDODMMIBJ = FAGMGGJEEDO.NLFDODMMIBJ;
		LOACKLAHLPE = FAGMGGJEEDO.LOACKLAHLPE;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HLIKJPEPKBB != 0)
		{
			num ^= HLIKJPEPKBB.GetHashCode();
		}
		if (EBPEEBMBNHP != 0)
		{
			num ^= EBPEEBMBNHP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FOIBLAGDOMM()
	{
	}
}
