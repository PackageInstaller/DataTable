using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NNDHHPBNKDM : IMessage<NNDHHPBNKDM>, IMessage, IEquatable<NNDHHPBNKDM>, IDeepCloneable<NNDHHPBNKDM>, IBufferMessage
{
	private static readonly MessageParser<NNDHHPBNKDM> MMNJJHHIGGP = new MessageParser<NNDHHPBNKDM>(() => new NNDHHPBNKDM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private ulong NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int BIBOJALDHHK = 4;

	private uint IMKOFBAJBII;

	public const int JPKNPDLNHFP = 5;

	private uint MNCOAKOCBKF;

	public const int LGJGEALGIBK = 6;

	private ulong JCGGNJMJEHE;

	public const int LAJALFJENKH = 7;

	private uint PIHDDFKBLJN;

	public const int MKIKFMOOHKM = 8;

	private CAEGLBFAMDG PKICACDCCIK;

	public const int BAEJDBMCDMC = 9;

	private bool PODOODAAAON;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NNDHHPBNKDM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong BJHIGAPDGBP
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public uint IEPCNPBNCON
	{
		get
		{
			return IMKOFBAJBII;
		}
		set
		{
			IMKOFBAJBII = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FBNJHONFMOB
	{
		get
		{
			return MNCOAKOCBKF;
		}
		set
		{
			MNCOAKOCBKF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CAEGLBFAMDG JBGLLFEKJMH
	{
		get
		{
			return PKICACDCCIK;
		}
		set
		{
			PKICACDCCIK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool ENPJLKLPABP
	{
		get
		{
			return PODOODAAAON;
		}
		set
		{
			PODOODAAAON = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NNDHHPBNKDM(NNDHHPBNKDM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		IMKOFBAJBII = FAGMGGJEEDO.IMKOFBAJBII;
		MNCOAKOCBKF = FAGMGGJEEDO.MNCOAKOCBKF;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		PKICACDCCIK = ((FAGMGGJEEDO.PKICACDCCIK != null) ? FAGMGGJEEDO.PKICACDCCIK.Clone() : null);
		PODOODAAAON = FAGMGGJEEDO.PODOODAAAON;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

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
	public bool Equals(NNDHHPBNKDM FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (IEPCNPBNCON != FAGMGGJEEDO.IEPCNPBNCON)
		{
			return false;
		}
		if (FBNJHONFMOB != FAGMGGJEEDO.FBNJHONFMOB)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (!object.Equals(JBGLLFEKJMH, FAGMGGJEEDO.JBGLLFEKJMH))
		{
			return false;
		}
		if (ENPJLKLPABP != FAGMGGJEEDO.ENPJLKLPABP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NNDHHPBNKDM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NNDHHPBNKDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
		{
			MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.IEPCNPBNCON != 0)
		{
			IEPCNPBNCON = FAGMGGJEEDO.IEPCNPBNCON;
		}
		if (FAGMGGJEEDO.FBNJHONFMOB != 0)
		{
			FBNJHONFMOB = FAGMGGJEEDO.FBNJHONFMOB;
		}
		if (FAGMGGJEEDO.OOPCDMFNNIE != 0L)
		{
			OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.PKICACDCCIK != null)
		{
			if (PKICACDCCIK == null)
			{
				JBGLLFEKJMH = new CAEGLBFAMDG();
			}
			JBGLLFEKJMH.MergeFrom(FAGMGGJEEDO.JBGLLFEKJMH);
		}
		if (FAGMGGJEEDO.ENPJLKLPABP)
		{
			ENPJLKLPABP = FAGMGGJEEDO.ENPJLKLPABP;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NNDHHPBNKDM Clone()
	{
		return new NNDHHPBNKDM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IEPCNPBNCON = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				FBNJHONFMOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt64();
				break;
			case 56u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				if (PKICACDCCIK == null)
				{
					JBGLLFEKJMH = new CAEGLBFAMDG();
				}
				NJLELAOLJLP.ReadMessage(JBGLLFEKJMH);
				break;
			case 72u:
				ENPJLKLPABP = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (IEPCNPBNCON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IEPCNPBNCON);
		}
		if (FBNJHONFMOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FBNJHONFMOB);
		}
		if (OOPCDMFNNIE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt64(OOPCDMFNNIE);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (PKICACDCCIK != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(JBGLLFEKJMH);
		}
		if (ENPJLKLPABP)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(ENPJLKLPABP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (IEPCNPBNCON != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEPCNPBNCON);
		}
		if (FBNJHONFMOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FBNJHONFMOB);
		}
		if (OOPCDMFNNIE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(OOPCDMFNNIE);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (PKICACDCCIK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JBGLLFEKJMH);
		}
		if (ENPJLKLPABP)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NNDHHPBNKDM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (IEPCNPBNCON != 0)
		{
			num ^= IEPCNPBNCON.GetHashCode();
		}
		if (FBNJHONFMOB != 0)
		{
			num ^= FBNJHONFMOB.GetHashCode();
		}
		if (OOPCDMFNNIE != 0L)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (PKICACDCCIK != null)
		{
			num ^= JBGLLFEKJMH.GetHashCode();
		}
		if (ENPJLKLPABP)
		{
			num ^= ENPJLKLPABP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
