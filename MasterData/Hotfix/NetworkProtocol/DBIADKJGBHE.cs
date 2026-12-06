using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DBIADKJGBHE : IMessage<DBIADKJGBHE>, IMessage, IEquatable<DBIADKJGBHE>, IDeepCloneable<DBIADKJGBHE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DBIADKJGBHE> MMNJJHHIGGP = new MessageParser<DBIADKJGBHE>(() => new DBIADKJGBHE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PNOFBLHLOIM = 1;

	private NGGGPEKFGBN ENGLNJNNAOJ;

	public const int IBFJPMMBKOK = 2;

	private static readonly FieldCodec<GFMHELGNDJN> KKHMGJBANGC = FieldCodec.ForMessage(18u, GFMHELGNDJN.IDHIIDONIOL);

	private readonly RepeatedField<GFMHELGNDJN> DFLPEJMDCEA = new RepeatedField<GFMHELGNDJN>();

	public const int MGOBGABJPAH = 3;

	private int ECDFHGINCPC;

	public const int NEJDAPNKDBB = 4;

	private int AFGNKBAMKGA;

	public const int IECOMIAPDLH = 5;

	private int FNLKGBOMIJG;

	public const int LJJEJOGAODC = 6;

	private uint MPLHAJLOHJH;

	public const int BEKCJJOGGGG = 7;

	private static readonly FieldCodec<HKFJCDFKNEE> DNMAINBCGEJ = FieldCodec.ForMessage(58u, HKFJCDFKNEE.IDHIIDONIOL);

	private readonly RepeatedField<HKFJCDFKNEE> OGDJLEOMLHM = new RepeatedField<HKFJCDFKNEE>();

	public const int HODDJGAOBKC = 8;

	private FJMFBIAHIAA CHBDDEBPJDI;

	public const int LKMFBFFEDAK = 9;

	private uint JIBLHLBHOCC;

	public const int GNCFBEDNGBI = 11;

	private uint EGANBPIPPPL;

	public const int LKPBJFDBGIJ = 10;

	private static readonly FieldCodec<GLHJJIHKCFG> CDJAKNNAJPL = FieldCodec.ForMessage(82u, GLHJJIHKCFG.IDHIIDONIOL);

	private readonly RepeatedField<GLHJJIHKCFG> BBNALJPIKLN = new RepeatedField<GLHJJIHKCFG>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DBIADKJGBHE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NGGGPEKFGBN OFCHBADIANN
	{
		get
		{
			return ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GFMHELGNDJN> FJAMJGDPNMH => DFLPEJMDCEA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int JAJFNHGFEDC
	{
		get
		{
			return AFGNKBAMKGA;
		}
		set
		{
			AFGNKBAMKGA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int FFMHGFAJGPP
	{
		get
		{
			return FNLKGBOMIJG;
		}
		set
		{
			FNLKGBOMIJG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LAJLGLBEMCL
	{
		get
		{
			return MPLHAJLOHJH;
		}
		set
		{
			MPLHAJLOHJH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<HKFJCDFKNEE> PIIDNCONMFJ => OGDJLEOMLHM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FJMFBIAHIAA AJAHIPPEKMO
	{
		get
		{
			return CHBDDEBPJDI;
		}
		set
		{
			CHBDDEBPJDI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HPCDKENPEDD
	{
		get
		{
			return EGANBPIPPPL;
		}
		set
		{
			EGANBPIPPPL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GLHJJIHKCFG> NNLNCDFHMCM => BBNALJPIKLN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DBIADKJGBHE Clone()
	{
		return new DBIADKJGBHE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OFCHBADIANN != NGGGPEKFGBN.DarkovFinishNone)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		DFLPEJMDCEA.WriteTo(ref PIDKCNDGKEF, KKHMGJBANGC);
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(LDGIGHCJCIM);
		}
		if (JAJFNHGFEDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(JAJFNHGFEDC);
		}
		if (FFMHGFAJGPP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(FFMHGFAJGPP);
		}
		if (LAJLGLBEMCL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LAJLGLBEMCL);
		}
		OGDJLEOMLHM.WriteTo(ref PIDKCNDGKEF, DNMAINBCGEJ);
		if (CHBDDEBPJDI != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(AJAHIPPEKMO);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
		if (HPCDKENPEDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(HPCDKENPEDD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 26014u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DBIADKJGBHE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DBIADKJGBHE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (!DFLPEJMDCEA.Equals(FAGMGGJEEDO.DFLPEJMDCEA))
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (JAJFNHGFEDC != FAGMGGJEEDO.JAJFNHGFEDC)
		{
			return false;
		}
		if (FFMHGFAJGPP != FAGMGGJEEDO.FFMHGFAJGPP)
		{
			return false;
		}
		if (LAJLGLBEMCL != FAGMGGJEEDO.LAJLGLBEMCL)
		{
			return false;
		}
		if (!OGDJLEOMLHM.Equals(FAGMGGJEEDO.OGDJLEOMLHM))
		{
			return false;
		}
		if (!object.Equals(AJAHIPPEKMO, FAGMGGJEEDO.AJAHIPPEKMO))
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (HPCDKENPEDD != FAGMGGJEEDO.HPCDKENPEDD)
		{
			return false;
		}
		if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DBIADKJGBHE()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OFCHBADIANN != NGGGPEKFGBN.DarkovFinishNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		num += DFLPEJMDCEA.CalculateSize(KKHMGJBANGC);
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LDGIGHCJCIM);
		}
		if (JAJFNHGFEDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JAJFNHGFEDC);
		}
		if (FFMHGFAJGPP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FFMHGFAJGPP);
		}
		if (LAJLGLBEMCL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LAJLGLBEMCL);
		}
		num += OGDJLEOMLHM.CalculateSize(DNMAINBCGEJ);
		if (CHBDDEBPJDI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AJAHIPPEKMO);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (HPCDKENPEDD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HPCDKENPEDD);
		}
		num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
			case 8u:
				OFCHBADIANN = (NGGGPEKFGBN)NJLELAOLJLP.ReadEnum();
				break;
			case 18u:
				DFLPEJMDCEA.AddEntriesFrom(ref NJLELAOLJLP, KKHMGJBANGC);
				break;
			case 24u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				JAJFNHGFEDC = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				FFMHGFAJGPP = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				LAJLGLBEMCL = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				OGDJLEOMLHM.AddEntriesFrom(ref NJLELAOLJLP, DNMAINBCGEJ);
				break;
			case 66u:
				if (CHBDDEBPJDI == null)
				{
					AJAHIPPEKMO = new FJMFBIAHIAA();
				}
				NJLELAOLJLP.ReadMessage(AJAHIPPEKMO);
				break;
			case 72u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
				break;
			case 88u:
				HPCDKENPEDD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DBIADKJGBHE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OFCHBADIANN != NGGGPEKFGBN.DarkovFinishNone)
		{
			OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
		}
		DFLPEJMDCEA.Add(FAGMGGJEEDO.DFLPEJMDCEA);
		if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
		{
			LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
		}
		if (FAGMGGJEEDO.JAJFNHGFEDC != 0)
		{
			JAJFNHGFEDC = FAGMGGJEEDO.JAJFNHGFEDC;
		}
		if (FAGMGGJEEDO.FFMHGFAJGPP != 0)
		{
			FFMHGFAJGPP = FAGMGGJEEDO.FFMHGFAJGPP;
		}
		if (FAGMGGJEEDO.LAJLGLBEMCL != 0)
		{
			LAJLGLBEMCL = FAGMGGJEEDO.LAJLGLBEMCL;
		}
		OGDJLEOMLHM.Add(FAGMGGJEEDO.OGDJLEOMLHM);
		if (FAGMGGJEEDO.CHBDDEBPJDI != null)
		{
			if (CHBDDEBPJDI == null)
			{
				AJAHIPPEKMO = new FJMFBIAHIAA();
			}
			AJAHIPPEKMO.MergeFrom(FAGMGGJEEDO.AJAHIPPEKMO);
		}
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		if (FAGMGGJEEDO.HPCDKENPEDD != 0)
		{
			HPCDKENPEDD = FAGMGGJEEDO.HPCDKENPEDD;
		}
		BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OFCHBADIANN != NGGGPEKFGBN.DarkovFinishNone)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		num ^= DFLPEJMDCEA.GetHashCode();
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (JAJFNHGFEDC != 0)
		{
			num ^= JAJFNHGFEDC.GetHashCode();
		}
		if (FFMHGFAJGPP != 0)
		{
			num ^= FFMHGFAJGPP.GetHashCode();
		}
		if (LAJLGLBEMCL != 0)
		{
			num ^= LAJLGLBEMCL.GetHashCode();
		}
		num ^= OGDJLEOMLHM.GetHashCode();
		if (CHBDDEBPJDI != null)
		{
			num ^= AJAHIPPEKMO.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (HPCDKENPEDD != 0)
		{
			num ^= HPCDKENPEDD.GetHashCode();
		}
		num ^= BBNALJPIKLN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DBIADKJGBHE(DBIADKJGBHE FAGMGGJEEDO)
		: this()
	{
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		DFLPEJMDCEA = FAGMGGJEEDO.DFLPEJMDCEA.Clone();
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		AFGNKBAMKGA = FAGMGGJEEDO.AFGNKBAMKGA;
		FNLKGBOMIJG = FAGMGGJEEDO.FNLKGBOMIJG;
		MPLHAJLOHJH = FAGMGGJEEDO.MPLHAJLOHJH;
		OGDJLEOMLHM = FAGMGGJEEDO.OGDJLEOMLHM.Clone();
		CHBDDEBPJDI = ((FAGMGGJEEDO.CHBDDEBPJDI != null) ? FAGMGGJEEDO.CHBDDEBPJDI.Clone() : null);
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		EGANBPIPPPL = FAGMGGJEEDO.EGANBPIPPPL;
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
