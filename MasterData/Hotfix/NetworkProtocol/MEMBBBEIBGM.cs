using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MEMBBBEIBGM : IMessage<MEMBBBEIBGM>, IMessage, IEquatable<MEMBBBEIBGM>, IDeepCloneable<MEMBBBEIBGM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MEMBBBEIBGM> MMNJJHHIGGP = new MessageParser<MEMBBBEIBGM>(() => new MEMBBBEIBGM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MMBJPADDAAN = 1;

	private uint JCLIPHBEHAN;

	public const int FFOOOMJMCIH = 2;

	private static readonly FieldCodec<uint> PCNKBJBCHBH = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> JFPAFIAMLCJ = new RepeatedField<uint>();

	public const int PNOFBLHLOIM = 3;

	private MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB ENGLNJNNAOJ;

	public const int PNIJODPOANO = 4;

	private uint OEOAFAFMBPD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MEMBBBEIBGM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(38);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MDKKOGGBLHG
	{
		get
		{
			return JCLIPHBEHAN;
		}
		set
		{
			JCLIPHBEHAN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FDKLJEDEHJB => JFPAFIAMLCJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB OFCHBADIANN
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
	public uint EAGMCKIKIIG
	{
		get
		{
			return OEOAFAFMBPD;
		}
		set
		{
			OEOAFAFMBPD = value;
		}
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
				MDKKOGGBLHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				JFPAFIAMLCJ.AddEntriesFrom(ref NJLELAOLJLP, PCNKBJBCHBH);
				break;
			case 24u:
				OFCHBADIANN = (MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB)NJLELAOLJLP.ReadEnum();
				break;
			case 32u:
				EAGMCKIKIIG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MDKKOGGBLHG != 0)
		{
			num ^= MDKKOGGBLHG.GetHashCode();
		}
		num ^= JFPAFIAMLCJ.GetHashCode();
		if (OFCHBADIANN != MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.None)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		if (EAGMCKIKIIG != 0)
		{
			num ^= EAGMCKIKIIG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MEMBBBEIBGM()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 11932u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MEMBBBEIBGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MDKKOGGBLHG != FAGMGGJEEDO.MDKKOGGBLHG)
		{
			return false;
		}
		if (!JFPAFIAMLCJ.Equals(FAGMGGJEEDO.JFPAFIAMLCJ))
		{
			return false;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (EAGMCKIKIIG != FAGMGGJEEDO.EAGMCKIKIIG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MEMBBBEIBGM(MEMBBBEIBGM FAGMGGJEEDO)
		: this()
	{
		JCLIPHBEHAN = FAGMGGJEEDO.JCLIPHBEHAN;
		JFPAFIAMLCJ = FAGMGGJEEDO.JFPAFIAMLCJ.Clone();
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		OEOAFAFMBPD = FAGMGGJEEDO.OEOAFAFMBPD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MDKKOGGBLHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MDKKOGGBLHG);
		}
		num += JFPAFIAMLCJ.CalculateSize(PCNKBJBCHBH);
		if (OFCHBADIANN != MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		if (EAGMCKIKIIG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EAGMCKIKIIG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MEMBBBEIBGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MDKKOGGBLHG != 0)
			{
				MDKKOGGBLHG = FAGMGGJEEDO.MDKKOGGBLHG;
			}
			JFPAFIAMLCJ.Add(FAGMGGJEEDO.JFPAFIAMLCJ);
			if (FAGMGGJEEDO.OFCHBADIANN != MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.None)
			{
				OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
			}
			if (FAGMGGJEEDO.EAGMCKIKIIG != 0)
			{
				EAGMCKIKIIG = FAGMGGJEEDO.EAGMCKIKIIG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MEMBBBEIBGM Clone()
	{
		return new MEMBBBEIBGM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MDKKOGGBLHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MDKKOGGBLHG);
		}
		JFPAFIAMLCJ.WriteTo(ref PIDKCNDGKEF, PCNKBJBCHBH);
		if (OFCHBADIANN != MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.None)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		if (EAGMCKIKIIG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EAGMCKIKIIG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MEMBBBEIBGM);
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
}
