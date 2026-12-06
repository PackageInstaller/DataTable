using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class CLOIODFBNAO : IMessage<CLOIODFBNAO>, IMessage, IEquatable<CLOIODFBNAO>, IDeepCloneable<CLOIODFBNAO>, IBufferMessage
{
	private static readonly MessageParser<CLOIODFBNAO> MMNJJHHIGGP = new MessageParser<CLOIODFBNAO>(() => new CLOIODFBNAO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MMIGOOOAHJJ = 1;

	private uint NFENNBKCHNL;

	public const int GGKFBHKANLA = 2;

	private uint ANIGEPFCIAD;

	public const int EEGCGMNDBCA = 3;

	private static readonly MapField<uint, uint>.Codec FFOKMOFBPBB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> GJDOJJKBIMN = new MapField<uint, uint>();

	public const int LGIFEMJGNBH = 4;

	private long KIBCCGDADFP;

	public const int CDADLPDONMA = 5;

	private uint HMECMODNMGM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CLOIODFBNAO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(18);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AMFEFLPODLP
	{
		get
		{
			return NFENNBKCHNL;
		}
		set
		{
			NFENNBKCHNL = value;
		}
	}

	[Obsolete]
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> GINDIPDEPBD => GJDOJJKBIMN;

	[DebuggerNonUserCode]
	[Obsolete]
	[GeneratedCode("protoc", null)]
	public long EMJGIPHKJNN
	{
		get
		{
			return KIBCCGDADFP;
		}
		set
		{
			KIBCCGDADFP = value;
		}
	}

	[DebuggerNonUserCode]
	[Obsolete]
	[GeneratedCode("protoc", null)]
	public uint BNOBKODHGGC
	{
		get
		{
			return HMECMODNMGM;
		}
		set
		{
			HMECMODNMGM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CLOIODFBNAO()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CLOIODFBNAO Clone()
	{
		return new CLOIODFBNAO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CLOIODFBNAO(CLOIODFBNAO FAGMGGJEEDO)
		: this()
	{
		NFENNBKCHNL = FAGMGGJEEDO.NFENNBKCHNL;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		GJDOJJKBIMN = FAGMGGJEEDO.GJDOJJKBIMN.Clone();
		KIBCCGDADFP = FAGMGGJEEDO.KIBCCGDADFP;
		HMECMODNMGM = FAGMGGJEEDO.HMECMODNMGM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (AMFEFLPODLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(AMFEFLPODLP);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		GJDOJJKBIMN.WriteTo(ref PIDKCNDGKEF, FFOKMOFBPBB);
		if (EMJGIPHKJNN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(EMJGIPHKJNN);
		}
		if (BNOBKODHGGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BNOBKODHGGC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CLOIODFBNAO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.AMFEFLPODLP != 0)
			{
				AMFEFLPODLP = FAGMGGJEEDO.AMFEFLPODLP;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			GJDOJJKBIMN.Add(FAGMGGJEEDO.GJDOJJKBIMN);
			if (FAGMGGJEEDO.EMJGIPHKJNN != 0L)
			{
				EMJGIPHKJNN = FAGMGGJEEDO.EMJGIPHKJNN;
			}
			if (FAGMGGJEEDO.BNOBKODHGGC != 0)
			{
				BNOBKODHGGC = FAGMGGJEEDO.BNOBKODHGGC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (AMFEFLPODLP != 0)
		{
			num ^= AMFEFLPODLP.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		num ^= GINDIPDEPBD.GetHashCode();
		if (EMJGIPHKJNN != 0L)
		{
			num ^= EMJGIPHKJNN.GetHashCode();
		}
		if (BNOBKODHGGC != 0)
		{
			num ^= BNOBKODHGGC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (AMFEFLPODLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMFEFLPODLP);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		num += GJDOJJKBIMN.CalculateSize(FFOKMOFBPBB);
		if (EMJGIPHKJNN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EMJGIPHKJNN);
		}
		if (BNOBKODHGGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BNOBKODHGGC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CLOIODFBNAO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (AMFEFLPODLP != FAGMGGJEEDO.AMFEFLPODLP)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (!GINDIPDEPBD.Equals(FAGMGGJEEDO.GINDIPDEPBD))
		{
			return false;
		}
		if (EMJGIPHKJNN != FAGMGGJEEDO.EMJGIPHKJNN)
		{
			return false;
		}
		if (BNOBKODHGGC != FAGMGGJEEDO.BNOBKODHGGC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CLOIODFBNAO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				AMFEFLPODLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				GJDOJJKBIMN.AddEntriesFrom(ref NJLELAOLJLP, FFOKMOFBPBB);
				break;
			case 32u:
				EMJGIPHKJNN = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				BNOBKODHGGC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
