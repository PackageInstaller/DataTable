using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ACIEKEPCELH : IMessage<ACIEKEPCELH>, IMessage, IEquatable<ACIEKEPCELH>, IDeepCloneable<ACIEKEPCELH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ACIEKEPCELH> MMNJJHHIGGP = new MessageParser<ACIEKEPCELH>(() => new ACIEKEPCELH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PNOFBLHLOIM = 1;

	private MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB ENGLNJNNAOJ;

	public const int EDEPKCKJCJC = 2;

	private static readonly FieldCodec<CKLBEDHILPO> HCHCJNCPIOD = FieldCodec.ForMessage(18u, CKLBEDHILPO.IDHIIDONIOL);

	private readonly RepeatedField<CKLBEDHILPO> CJHLLCFFFDP = new RepeatedField<CKLBEDHILPO>();

	public const int PNIJODPOANO = 3;

	private uint OEOAFAFMBPD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ACIEKEPCELH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(27);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public RepeatedField<CKLBEDHILPO> AILLJFKNAEJ => CJHLLCFFFDP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ACIEKEPCELH(ACIEKEPCELH FAGMGGJEEDO)
		: this()
	{
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		CJHLLCFFFDP = FAGMGGJEEDO.CJHLLCFFFDP.Clone();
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
		if (OFCHBADIANN != MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		num += CJHLLCFFFDP.CalculateSize(HCHCJNCPIOD);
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
	public void MergeFrom(ACIEKEPCELH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OFCHBADIANN != MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.None)
			{
				OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
			}
			CJHLLCFFFDP.Add(FAGMGGJEEDO.CJHLLCFFFDP);
			if (FAGMGGJEEDO.EAGMCKIKIIG != 0)
			{
				EAGMCKIKIIG = FAGMGGJEEDO.EAGMCKIKIIG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OFCHBADIANN != MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.None)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		num ^= CJHLLCFFFDP.GetHashCode();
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OFCHBADIANN != MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		CJHLLCFFFDP.WriteTo(ref PIDKCNDGKEF, HCHCJNCPIOD);
		if (EAGMCKIKIIG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EAGMCKIKIIG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 11922u;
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
			case 8u:
				OFCHBADIANN = (MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB)NJLELAOLJLP.ReadEnum();
				break;
			case 18u:
				CJHLLCFFFDP.AddEntriesFrom(ref NJLELAOLJLP, HCHCJNCPIOD);
				break;
			case 24u:
				EAGMCKIKIIG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ACIEKEPCELH Clone()
	{
		return new ACIEKEPCELH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ACIEKEPCELH FAGMGGJEEDO)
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
		if (!CJHLLCFFFDP.Equals(FAGMGGJEEDO.CJHLLCFFFDP))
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ACIEKEPCELH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ACIEKEPCELH()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
