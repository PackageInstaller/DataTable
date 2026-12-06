using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BKLBFOEOLBJ : FNJFJGIKAEC, IMessage<BKLBFOEOLBJ>, IMessage, IEquatable<BKLBFOEOLBJ>, IDeepCloneable<BKLBFOEOLBJ>
{
	private static readonly MessageParser<BKLBFOEOLBJ> MMNJJHHIGGP = new MessageParser<BKLBFOEOLBJ>(() => new BKLBFOEOLBJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PEGNEMNOHGA = 2;

	private JPKBLHJDOAI KJKOEFDOEJP;

	public const int ONIJDECLODL = 3;

	private JPKBLHJDOAI GHMIGHEINLI;

	public const int AIDHKEPLBND = 4;

	private uint CHKECKGGNML;

	public const int JFGCFIKHGCG = 5;

	private string HOCPPMJILGA = "";

	public const int IFDGBIKAIDP = 6;

	private uint ECGNGHNHPJI;

	[DebuggerNonUserCode]
	public static MessageParser<BKLBFOEOLBJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OrderStrongholdTypeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI MPHGKGEJIPO
	{
		get
		{
			return KJKOEFDOEJP;
		}
		set
		{
			KJKOEFDOEJP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DDEDHAEBICA
	{
		get
		{
			return GHMIGHEINLI;
		}
		set
		{
			GHMIGHEINLI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HLANEGFNPPP
	{
		get
		{
			return CHKECKGGNML;
		}
		set
		{
			CHKECKGGNML = value;
		}
	}

	[DebuggerNonUserCode]
	public string OPGMMCKPDLJ
	{
		get
		{
			return HOCPPMJILGA;
		}
		set
		{
			HOCPPMJILGA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint BOEJKPDMCBH
	{
		get
		{
			return ECGNGHNHPJI;
		}
		set
		{
			ECGNGHNHPJI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI FHJHFJMLOMD => MPHGKGEJIPO;

	public JPKBLHJDOAI CJKCGLDBPCJ => DDEDHAEBICA;

	public uint HMKHCNMGKPB => HLANEGFNPPP;

	public string FGKOPCBALLI => OPGMMCKPDLJ;

	public uint EOCGNKMMAPK => BOEJKPDMCBH;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BKLBFOEOLBJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KJKOEFDOEJP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MPHGKGEJIPO);
		}
		if (GHMIGHEINLI != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(DDEDHAEBICA);
		}
		if (HLANEGFNPPP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HLANEGFNPPP);
		}
		if (OPGMMCKPDLJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(OPGMMCKPDLJ);
		}
		if (BOEJKPDMCBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				if (KJKOEFDOEJP == null)
				{
					KJKOEFDOEJP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KJKOEFDOEJP);
				break;
			case 26u:
				if (GHMIGHEINLI == null)
				{
					GHMIGHEINLI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GHMIGHEINLI);
				break;
			case 32u:
				HLANEGFNPPP = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				OPGMMCKPDLJ = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BKLBFOEOLBJ(BKLBFOEOLBJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MPHGKGEJIPO = ((FAGMGGJEEDO.KJKOEFDOEJP != null) ? FAGMGGJEEDO.MPHGKGEJIPO.Clone() : null);
		DDEDHAEBICA = ((FAGMGGJEEDO.GHMIGHEINLI != null) ? FAGMGGJEEDO.DDEDHAEBICA.Clone() : null);
		CHKECKGGNML = FAGMGGJEEDO.CHKECKGGNML;
		HOCPPMJILGA = FAGMGGJEEDO.HOCPPMJILGA;
		ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (KJKOEFDOEJP != null)
		{
			num ^= MPHGKGEJIPO.GetHashCode();
		}
		if (GHMIGHEINLI != null)
		{
			num ^= DDEDHAEBICA.GetHashCode();
		}
		if (HLANEGFNPPP != 0)
		{
			num ^= HLANEGFNPPP.GetHashCode();
		}
		if (OPGMMCKPDLJ.Length != 0)
		{
			num ^= OPGMMCKPDLJ.GetHashCode();
		}
		if (BOEJKPDMCBH != 0)
		{
			num ^= BOEJKPDMCBH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(BKLBFOEOLBJ FAGMGGJEEDO)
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
		if (!object.Equals(MPHGKGEJIPO, FAGMGGJEEDO.MPHGKGEJIPO))
		{
			return false;
		}
		if (!object.Equals(DDEDHAEBICA, FAGMGGJEEDO.DDEDHAEBICA))
		{
			return false;
		}
		if (HLANEGFNPPP != FAGMGGJEEDO.HLANEGFNPPP)
		{
			return false;
		}
		if (OPGMMCKPDLJ != FAGMGGJEEDO.OPGMMCKPDLJ)
		{
			return false;
		}
		if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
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
		if (KJKOEFDOEJP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MPHGKGEJIPO);
		}
		if (GHMIGHEINLI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DDEDHAEBICA);
		}
		if (HLANEGFNPPP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HLANEGFNPPP);
		}
		if (OPGMMCKPDLJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OPGMMCKPDLJ);
		}
		if (BOEJKPDMCBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BKLBFOEOLBJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.KJKOEFDOEJP != null)
		{
			if (KJKOEFDOEJP == null)
			{
				KJKOEFDOEJP = new JPKBLHJDOAI();
			}
			MPHGKGEJIPO.MergeFrom(FAGMGGJEEDO.MPHGKGEJIPO);
		}
		if (FAGMGGJEEDO.GHMIGHEINLI != null)
		{
			if (GHMIGHEINLI == null)
			{
				GHMIGHEINLI = new JPKBLHJDOAI();
			}
			DDEDHAEBICA.MergeFrom(FAGMGGJEEDO.DDEDHAEBICA);
		}
		if (FAGMGGJEEDO.HLANEGFNPPP != 0)
		{
			HLANEGFNPPP = FAGMGGJEEDO.HLANEGFNPPP;
		}
		if (FAGMGGJEEDO.OPGMMCKPDLJ.Length != 0)
		{
			OPGMMCKPDLJ = FAGMGGJEEDO.OPGMMCKPDLJ;
		}
		if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
		{
			BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
		}
	}

	[DebuggerNonUserCode]
	public BKLBFOEOLBJ()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BKLBFOEOLBJ Clone()
	{
		return new BKLBFOEOLBJ(this);
	}
}
