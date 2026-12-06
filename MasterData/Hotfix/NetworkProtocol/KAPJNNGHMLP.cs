using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KAPJNNGHMLP : IMessage<KAPJNNGHMLP>, IMessage, IEquatable<KAPJNNGHMLP>, IDeepCloneable<KAPJNNGHMLP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KAPJNNGHMLP> MMNJJHHIGGP = new MessageParser<KAPJNNGHMLP>(() => new KAPJNNGHMLP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGFBHAMEFGN = 1;

	private uint JFNCNLLOBAA;

	public const int IHILEHLCADF = 2;

	private JMMDAPJDKHB.JFIHFKOCMFJ.LIJBIIBDFIH AALNFNGBMLP;

	public const int MCDBKDNPABM = 3;

	private static readonly FieldCodec<JMMDAPJDKHB> NIHFGGMFNAC = FieldCodec.ForMessage(26u, JMMDAPJDKHB.IDHIIDONIOL);

	private readonly RepeatedField<JMMDAPJDKHB> BKEJNPEHMGP = new RepeatedField<JMMDAPJDKHB>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KAPJNNGHMLP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarV2Reflection.Descriptor.MessageTypes.get_Item(29);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LMCKFHOGJDO
	{
		get
		{
			return JFNCNLLOBAA;
		}
		set
		{
			JFNCNLLOBAA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMMDAPJDKHB.JFIHFKOCMFJ.LIJBIIBDFIH FKDGELDHGHP
	{
		get
		{
			return AALNFNGBMLP;
		}
		set
		{
			AALNFNGBMLP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<JMMDAPJDKHB> CPCEHLFOJDP => BKEJNPEHMGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
			case 8u:
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FKDGELDHGHP = (JMMDAPJDKHB.JFIHFKOCMFJ.LIJBIIBDFIH)NJLELAOLJLP.ReadEnum();
				break;
			case 26u:
				BKEJNPEHMGP.AddEntriesFrom(ref NJLELAOLJLP, NIHFGGMFNAC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KAPJNNGHMLP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LMCKFHOGJDO != FAGMGGJEEDO.LMCKFHOGJDO)
		{
			return false;
		}
		if (FKDGELDHGHP != FAGMGGJEEDO.FKDGELDHGHP)
		{
			return false;
		}
		if (!BKEJNPEHMGP.Equals(FAGMGGJEEDO.BKEJNPEHMGP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		if (FKDGELDHGHP != JMMDAPJDKHB.JFIHFKOCMFJ.LIJBIIBDFIH.Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FKDGELDHGHP);
		}
		num += BKEJNPEHMGP.CalculateSize(NIHFGGMFNAC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMCKFHOGJDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
		}
		if (FKDGELDHGHP != JMMDAPJDKHB.JFIHFKOCMFJ.LIJBIIBDFIH.Normal)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)FKDGELDHGHP);
		}
		BKEJNPEHMGP.WriteTo(ref PIDKCNDGKEF, NIHFGGMFNAC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 22092u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KAPJNNGHMLP(KAPJNNGHMLP FAGMGGJEEDO)
		: this()
	{
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		AALNFNGBMLP = FAGMGGJEEDO.AALNFNGBMLP;
		BKEJNPEHMGP = FAGMGGJEEDO.BKEJNPEHMGP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KAPJNNGHMLP Clone()
	{
		return new KAPJNNGHMLP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KAPJNNGHMLP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KAPJNNGHMLP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
			{
				LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
			}
			if (FAGMGGJEEDO.FKDGELDHGHP != JMMDAPJDKHB.JFIHFKOCMFJ.LIJBIIBDFIH.Normal)
			{
				FKDGELDHGHP = FAGMGGJEEDO.FKDGELDHGHP;
			}
			BKEJNPEHMGP.Add(FAGMGGJEEDO.BKEJNPEHMGP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KAPJNNGHMLP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LMCKFHOGJDO != 0)
		{
			num ^= LMCKFHOGJDO.GetHashCode();
		}
		if (FKDGELDHGHP != JMMDAPJDKHB.JFIHFKOCMFJ.LIJBIIBDFIH.Normal)
		{
			num ^= FKDGELDHGHP.GetHashCode();
		}
		num ^= BKEJNPEHMGP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
