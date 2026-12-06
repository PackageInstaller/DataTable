using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ENKCOEEPNNN : IMessage<ENKCOEEPNNN>, IMessage, IEquatable<ENKCOEEPNNN>, IDeepCloneable<ENKCOEEPNNN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ENKCOEEPNNN> MMNJJHHIGGP = new MessageParser<ENKCOEEPNNN>(() => new ENKCOEEPNNN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IEONNGOEKJH = 1;

	private CEMEIDDNKAK BILDLHBIMOP;

	public const int HMEABKCMPAA = 2;

	private string GMLCIOKKEDM = "";

	public const int MHLCLKAEJCJ = 3;

	private string LLFMHLNFECH = "";

	public const int PJONMCCCBBM = 4;

	private uint APJLOOIEFKI;

	public const int OKCEFEFAJHM = 5;

	private uint HJIJHLMCOFG;

	public const int HFAODOKLFNG = 6;

	private string KCKBHDMGJIJ = "";

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ENKCOEEPNNN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StoreReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CEMEIDDNKAK LGMGHANPOHD
	{
		get
		{
			return BILDLHBIMOP;
		}
		set
		{
			BILDLHBIMOP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string COJBKELKCPM
	{
		get
		{
			return GMLCIOKKEDM;
		}
		set
		{
			GMLCIOKKEDM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string DFLCFMGBANB
	{
		get
		{
			return LLFMHLNFECH;
		}
		set
		{
			LLFMHLNFECH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MFBEFLKHIHE
	{
		get
		{
			return APJLOOIEFKI;
		}
		set
		{
			APJLOOIEFKI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HGBCGAFFGLN
	{
		get
		{
			return HJIJHLMCOFG;
		}
		set
		{
			HJIJHLMCOFG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string JFDOOOPJLKG
	{
		get
		{
			return KCKBHDMGJIJ;
		}
		set
		{
			KCKBHDMGJIJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 10u:
				if (BILDLHBIMOP == null)
				{
					LGMGHANPOHD = new CEMEIDDNKAK();
				}
				NJLELAOLJLP.ReadMessage(LGMGHANPOHD);
				break;
			case 18u:
				COJBKELKCPM = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				DFLCFMGBANB = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				MFBEFLKHIHE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				HGBCGAFFGLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				JFDOOOPJLKG = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENKCOEEPNNN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ENKCOEEPNNN Clone()
	{
		return new ENKCOEEPNNN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ENKCOEEPNNN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(LGMGHANPOHD, FAGMGGJEEDO.LGMGHANPOHD))
		{
			return false;
		}
		if (COJBKELKCPM != FAGMGGJEEDO.COJBKELKCPM)
		{
			return false;
		}
		if (DFLCFMGBANB != FAGMGGJEEDO.DFLCFMGBANB)
		{
			return false;
		}
		if (MFBEFLKHIHE != FAGMGGJEEDO.MFBEFLKHIHE)
		{
			return false;
		}
		if (HGBCGAFFGLN != FAGMGGJEEDO.HGBCGAFFGLN)
		{
			return false;
		}
		if (JFDOOOPJLKG != FAGMGGJEEDO.JFDOOOPJLKG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ENKCOEEPNNN(ENKCOEEPNNN FAGMGGJEEDO)
		: this()
	{
		BILDLHBIMOP = ((FAGMGGJEEDO.BILDLHBIMOP != null) ? FAGMGGJEEDO.BILDLHBIMOP.Clone() : null);
		GMLCIOKKEDM = FAGMGGJEEDO.GMLCIOKKEDM;
		LLFMHLNFECH = FAGMGGJEEDO.LLFMHLNFECH;
		APJLOOIEFKI = FAGMGGJEEDO.APJLOOIEFKI;
		HJIJHLMCOFG = FAGMGGJEEDO.HJIJHLMCOFG;
		KCKBHDMGJIJ = FAGMGGJEEDO.KCKBHDMGJIJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BILDLHBIMOP != null)
		{
			num ^= LGMGHANPOHD.GetHashCode();
		}
		if (COJBKELKCPM.Length != 0)
		{
			num ^= COJBKELKCPM.GetHashCode();
		}
		if (DFLCFMGBANB.Length != 0)
		{
			num ^= DFLCFMGBANB.GetHashCode();
		}
		if (MFBEFLKHIHE != 0)
		{
			num ^= MFBEFLKHIHE.GetHashCode();
		}
		if (HGBCGAFFGLN != 0)
		{
			num ^= HGBCGAFFGLN.GetHashCode();
		}
		if (JFDOOOPJLKG.Length != 0)
		{
			num ^= JFDOOOPJLKG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BILDLHBIMOP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LGMGHANPOHD);
		}
		if (COJBKELKCPM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(COJBKELKCPM);
		}
		if (DFLCFMGBANB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DFLCFMGBANB);
		}
		if (MFBEFLKHIHE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFBEFLKHIHE);
		}
		if (HGBCGAFFGLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGBCGAFFGLN);
		}
		if (JFDOOOPJLKG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JFDOOOPJLKG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 10520u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BILDLHBIMOP != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(LGMGHANPOHD);
		}
		if (COJBKELKCPM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(COJBKELKCPM);
		}
		if (DFLCFMGBANB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(DFLCFMGBANB);
		}
		if (MFBEFLKHIHE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MFBEFLKHIHE);
		}
		if (HGBCGAFFGLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HGBCGAFFGLN);
		}
		if (JFDOOOPJLKG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(JFDOOOPJLKG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ENKCOEEPNNN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BILDLHBIMOP != null)
		{
			if (BILDLHBIMOP == null)
			{
				LGMGHANPOHD = new CEMEIDDNKAK();
			}
			LGMGHANPOHD.MergeFrom(FAGMGGJEEDO.LGMGHANPOHD);
		}
		if (FAGMGGJEEDO.COJBKELKCPM.Length != 0)
		{
			COJBKELKCPM = FAGMGGJEEDO.COJBKELKCPM;
		}
		if (FAGMGGJEEDO.DFLCFMGBANB.Length != 0)
		{
			DFLCFMGBANB = FAGMGGJEEDO.DFLCFMGBANB;
		}
		if (FAGMGGJEEDO.MFBEFLKHIHE != 0)
		{
			MFBEFLKHIHE = FAGMGGJEEDO.MFBEFLKHIHE;
		}
		if (FAGMGGJEEDO.HGBCGAFFGLN != 0)
		{
			HGBCGAFFGLN = FAGMGGJEEDO.HGBCGAFFGLN;
		}
		if (FAGMGGJEEDO.JFDOOOPJLKG.Length != 0)
		{
			JFDOOOPJLKG = FAGMGGJEEDO.JFDOOOPJLKG;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ENKCOEEPNNN);
	}
}
