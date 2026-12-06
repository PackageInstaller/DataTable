using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LMEJAOKABPF : IMessage<LMEJAOKABPF>, IMessage, IEquatable<LMEJAOKABPF>, IDeepCloneable<LMEJAOKABPF>, IBufferMessage
{
	private static readonly MessageParser<LMEJAOKABPF> MMNJJHHIGGP = new MessageParser<LMEJAOKABPF>(() => new LMEJAOKABPF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ANMHDHEOICH = 1;

	private uint LACDDELCCFI;

	public const int ECPJMFBGJKI = 2;

	private static readonly FieldCodec<uint> AMJCMHOIBOH = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> IBBDFEBKCAG = new RepeatedField<uint>();

	public const int EAJAAJCJIPE = 3;

	private uint JAGCAKOHMGF;

	public const int MGFBHAMEFGN = 4;

	private uint JFNCNLLOBAA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LMEJAOKABPF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(13);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public uint PHFCPKNENHD
	{
		get
		{
			return LACDDELCCFI;
		}
		set
		{
			LACDDELCCFI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> FLAMOBEPOGN => IBBDFEBKCAG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BMEIDPOBFAE
	{
		get
		{
			return JAGCAKOHMGF;
		}
		set
		{
			JAGCAKOHMGF = value;
		}
	}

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LMEJAOKABPF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PHFCPKNENHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PHFCPKNENHD);
		}
		IBBDFEBKCAG.WriteTo(ref PIDKCNDGKEF, AMJCMHOIBOH);
		if (BMEIDPOBFAE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BMEIDPOBFAE);
		}
		if (LMCKFHOGJDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PHFCPKNENHD != 0)
		{
			num ^= PHFCPKNENHD.GetHashCode();
		}
		num ^= IBBDFEBKCAG.GetHashCode();
		if (BMEIDPOBFAE != 0)
		{
			num ^= BMEIDPOBFAE.GetHashCode();
		}
		if (LMCKFHOGJDO != 0)
		{
			num ^= LMCKFHOGJDO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
				PHFCPKNENHD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				IBBDFEBKCAG.AddEntriesFrom(ref NJLELAOLJLP, AMJCMHOIBOH);
				break;
			case 24u:
				BMEIDPOBFAE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LMEJAOKABPF Clone()
	{
		return new LMEJAOKABPF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LMEJAOKABPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PHFCPKNENHD != 0)
			{
				PHFCPKNENHD = FAGMGGJEEDO.PHFCPKNENHD;
			}
			IBBDFEBKCAG.Add(FAGMGGJEEDO.IBBDFEBKCAG);
			if (FAGMGGJEEDO.BMEIDPOBFAE != 0)
			{
				BMEIDPOBFAE = FAGMGGJEEDO.BMEIDPOBFAE;
			}
			if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
			{
				LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PHFCPKNENHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PHFCPKNENHD);
		}
		num += IBBDFEBKCAG.CalculateSize(AMJCMHOIBOH);
		if (BMEIDPOBFAE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMEIDPOBFAE);
		}
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LMEJAOKABPF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LMEJAOKABPF(LMEJAOKABPF FAGMGGJEEDO)
		: this()
	{
		LACDDELCCFI = FAGMGGJEEDO.LACDDELCCFI;
		IBBDFEBKCAG = FAGMGGJEEDO.IBBDFEBKCAG.Clone();
		JAGCAKOHMGF = FAGMGGJEEDO.JAGCAKOHMGF;
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LMEJAOKABPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PHFCPKNENHD != FAGMGGJEEDO.PHFCPKNENHD)
		{
			return false;
		}
		if (!IBBDFEBKCAG.Equals(FAGMGGJEEDO.IBBDFEBKCAG))
		{
			return false;
		}
		if (BMEIDPOBFAE != FAGMGGJEEDO.BMEIDPOBFAE)
		{
			return false;
		}
		if (LMCKFHOGJDO != FAGMGGJEEDO.LMCKFHOGJDO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
