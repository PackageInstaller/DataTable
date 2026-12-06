using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MHIONONMECD : IMessage<MHIONONMECD>, IMessage, IEquatable<MHIONONMECD>, IDeepCloneable<MHIONONMECD>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MHIONONMECD> MMNJJHHIGGP = new MessageParser<MHIONONMECD>(() => new MHIONONMECD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KAPEMDIECKF = 1;

	private static readonly MapField<uint, OJGCBKJPDDC>.Codec FCJFMBNNICL = new MapField<uint, OJGCBKJPDDC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, OJGCBKJPDDC.IDHIIDONIOL), 10u);

	private readonly MapField<uint, OJGCBKJPDDC> HEDLDKAGGLE = new MapField<uint, OJGCBKJPDDC>();

	public const int GGKFBHKANLA = 2;

	private uint ANIGEPFCIAD;

	public const int GCNBJAFMHML = 3;

	private static readonly FieldCodec<uint> BOBDFDKAEIK = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> OHCAGDOGIBB = new RepeatedField<uint>();

	public const int MGOBGABJPAH = 4;

	private ulong ECDFHGINCPC;

	public const int HFADNEKCLLP = 5;

	private EKGHDILOPBO CEDMDFMHPLH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MHIONONMECD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(68);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, OJGCBKJPDDC> PHHCLJKEBIO => HEDLDKAGGLE;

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> EKJCMIJMLDO => OHCAGDOGIBB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong LDGIGHCJCIM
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKGHDILOPBO FDGEFGMBABG
	{
		get
		{
			return CEDMDFMHPLH;
		}
		set
		{
			CEDMDFMHPLH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MHIONONMECD(MHIONONMECD FAGMGGJEEDO)
		: this()
	{
		HEDLDKAGGLE = FAGMGGJEEDO.HEDLDKAGGLE.Clone();
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		OHCAGDOGIBB = FAGMGGJEEDO.OHCAGDOGIBB.Clone();
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		CEDMDFMHPLH = ((FAGMGGJEEDO.CEDMDFMHPLH != null) ? FAGMGGJEEDO.CEDMDFMHPLH.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 29016u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
		num += HEDLDKAGGLE.CalculateSize(FCJFMBNNICL);
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		num += OHCAGDOGIBB.CalculateSize(BOBDFDKAEIK);
		if (LDGIGHCJCIM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(LDGIGHCJCIM);
		}
		if (CEDMDFMHPLH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FDGEFGMBABG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MHIONONMECD Clone()
	{
		return new MHIONONMECD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		HEDLDKAGGLE.WriteTo(ref PIDKCNDGKEF, FCJFMBNNICL);
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		OHCAGDOGIBB.WriteTo(ref PIDKCNDGKEF, BOBDFDKAEIK);
		if (LDGIGHCJCIM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt64(LDGIGHCJCIM);
		}
		if (CEDMDFMHPLH != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(FDGEFGMBABG);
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
		return Equals(FAGMGGJEEDO as MHIONONMECD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PHHCLJKEBIO.GetHashCode();
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		num ^= OHCAGDOGIBB.GetHashCode();
		if (LDGIGHCJCIM != 0L)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (CEDMDFMHPLH != null)
		{
			num ^= FDGEFGMBABG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MHIONONMECD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		HEDLDKAGGLE.Add(FAGMGGJEEDO.HEDLDKAGGLE);
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		OHCAGDOGIBB.Add(FAGMGGJEEDO.OHCAGDOGIBB);
		if (FAGMGGJEEDO.LDGIGHCJCIM != 0L)
		{
			LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
		}
		if (FAGMGGJEEDO.CEDMDFMHPLH != null)
		{
			if (CEDMDFMHPLH == null)
			{
				FDGEFGMBABG = new EKGHDILOPBO();
			}
			FDGEFGMBABG.MergeFrom(FAGMGGJEEDO.FDGEFGMBABG);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MHIONONMECD()
	{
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
			case 10u:
				HEDLDKAGGLE.AddEntriesFrom(ref NJLELAOLJLP, FCJFMBNNICL);
				break;
			case 16u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				OHCAGDOGIBB.AddEntriesFrom(ref NJLELAOLJLP, BOBDFDKAEIK);
				break;
			case 32u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt64();
				break;
			case 42u:
				if (CEDMDFMHPLH == null)
				{
					FDGEFGMBABG = new EKGHDILOPBO();
				}
				NJLELAOLJLP.ReadMessage(FDGEFGMBABG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MHIONONMECD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PHHCLJKEBIO.Equals(FAGMGGJEEDO.PHHCLJKEBIO))
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (!OHCAGDOGIBB.Equals(FAGMGGJEEDO.OHCAGDOGIBB))
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (!object.Equals(FDGEFGMBABG, FAGMGGJEEDO.FDGEFGMBABG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
