using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CGPMBGDKFIK : FNJFJGIKAEC, IMessage<CGPMBGDKFIK>, IMessage, IEquatable<CGPMBGDKFIK>, IDeepCloneable<CGPMBGDKFIK>
{
	private static readonly MessageParser<CGPMBGDKFIK> MMNJJHHIGGP = new MessageParser<CGPMBGDKFIK>(() => new CGPMBGDKFIK());

	public const int APGLLNPJLJB = 1;

	private uint LNDKFBLPDFA;

	public const int JHHFNKNEPHN = 2;

	private uint CKHLEGBKGNL;

	public const int APGFBHKLNOO = 3;

	private uint IFPNOMJPBLL;

	public const int EJGHOMKODBE = 4;

	private uint LKNOGMCPMCC;

	public const int BNDGMHMJFCH = 5;

	private uint AAIOPMHFJLC;

	[DebuggerNonUserCode]
	public static MessageParser<CGPMBGDKFIK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyFilterConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OJHPNGANHCJ
	{
		get
		{
			return LNDKFBLPDFA;
		}
		set
		{
			LNDKFBLPDFA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ACHEIFFFJGA
	{
		get
		{
			return CKHLEGBKGNL;
		}
		set
		{
			CKHLEGBKGNL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CNEEBFBBAPN
	{
		get
		{
			return IFPNOMJPBLL;
		}
		set
		{
			IFPNOMJPBLL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BJLOJKENODA
	{
		get
		{
			return LKNOGMCPMCC;
		}
		set
		{
			LKNOGMCPMCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JOKDNJGLEEI
	{
		get
		{
			return AAIOPMHFJLC;
		}
		set
		{
			AAIOPMHFJLC = value;
		}
	}

	[DebuggerNonUserCode]
	public CGPMBGDKFIK(CGPMBGDKFIK FAGMGGJEEDO)
		: this()
	{
		LNDKFBLPDFA = FAGMGGJEEDO.LNDKFBLPDFA;
		CKHLEGBKGNL = FAGMGGJEEDO.CKHLEGBKGNL;
		IFPNOMJPBLL = FAGMGGJEEDO.IFPNOMJPBLL;
		LKNOGMCPMCC = FAGMGGJEEDO.LKNOGMCPMCC;
		AAIOPMHFJLC = FAGMGGJEEDO.AAIOPMHFJLC;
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
				OJHPNGANHCJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				ACHEIFFFJGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CNEEBFBBAPN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BJLOJKENODA = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				JOKDNJGLEEI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public CGPMBGDKFIK()
	{
	}

	[DebuggerNonUserCode]
	public CGPMBGDKFIK Clone()
	{
		return new CGPMBGDKFIK(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(CGPMBGDKFIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OJHPNGANHCJ != FAGMGGJEEDO.OJHPNGANHCJ)
		{
			return false;
		}
		if (ACHEIFFFJGA != FAGMGGJEEDO.ACHEIFFFJGA)
		{
			return false;
		}
		if (CNEEBFBBAPN != FAGMGGJEEDO.CNEEBFBBAPN)
		{
			return false;
		}
		if (BJLOJKENODA != FAGMGGJEEDO.BJLOJKENODA)
		{
			return false;
		}
		if (JOKDNJGLEEI != FAGMGGJEEDO.JOKDNJGLEEI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OJHPNGANHCJ != 0)
		{
			num ^= OJHPNGANHCJ.GetHashCode();
		}
		if (ACHEIFFFJGA != 0)
		{
			num ^= ACHEIFFFJGA.GetHashCode();
		}
		if (CNEEBFBBAPN != 0)
		{
			num ^= CNEEBFBBAPN.GetHashCode();
		}
		if (BJLOJKENODA != 0)
		{
			num ^= BJLOJKENODA.GetHashCode();
		}
		if (JOKDNJGLEEI != 0)
		{
			num ^= JOKDNJGLEEI.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return 0L;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OJHPNGANHCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJHPNGANHCJ);
		}
		if (ACHEIFFFJGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACHEIFFFJGA);
		}
		if (CNEEBFBBAPN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNEEBFBBAPN);
		}
		if (BJLOJKENODA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJLOJKENODA);
		}
		if (JOKDNJGLEEI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOKDNJGLEEI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CGPMBGDKFIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OJHPNGANHCJ != 0)
			{
				OJHPNGANHCJ = FAGMGGJEEDO.OJHPNGANHCJ;
			}
			if (FAGMGGJEEDO.ACHEIFFFJGA != 0)
			{
				ACHEIFFFJGA = FAGMGGJEEDO.ACHEIFFFJGA;
			}
			if (FAGMGGJEEDO.CNEEBFBBAPN != 0)
			{
				CNEEBFBBAPN = FAGMGGJEEDO.CNEEBFBBAPN;
			}
			if (FAGMGGJEEDO.BJLOJKENODA != 0)
			{
				BJLOJKENODA = FAGMGGJEEDO.BJLOJKENODA;
			}
			if (FAGMGGJEEDO.JOKDNJGLEEI != 0)
			{
				JOKDNJGLEEI = FAGMGGJEEDO.JOKDNJGLEEI;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CGPMBGDKFIK);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OJHPNGANHCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OJHPNGANHCJ);
		}
		if (ACHEIFFFJGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ACHEIFFFJGA);
		}
		if (CNEEBFBBAPN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CNEEBFBBAPN);
		}
		if (BJLOJKENODA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BJLOJKENODA);
		}
		if (JOKDNJGLEEI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JOKDNJGLEEI);
		}
	}
}
