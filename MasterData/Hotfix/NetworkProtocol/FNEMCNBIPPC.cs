using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FNEMCNBIPPC : IMessage<FNEMCNBIPPC>, IMessage, IEquatable<FNEMCNBIPPC>, IDeepCloneable<FNEMCNBIPPC>, IBufferMessage
{
	private static readonly MessageParser<FNEMCNBIPPC> MMNJJHHIGGP = new MessageParser<FNEMCNBIPPC>(() => new FNEMCNBIPPC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NOBNAFHDAJJ = 1;

	private KIBHIIEOPFP BFBJFDBPJJO;

	public const int EAOCPIOAAIL = 2;

	private KIBHIIEOPFP BOMOCDMIHJH;

	public const int FACMNGAHMFJ = 3;

	private static readonly FieldCodec<MECEKLKGAAF> EDFBPFGFIKL = FieldCodec.ForMessage(26u, MECEKLKGAAF.IDHIIDONIOL);

	private readonly RepeatedField<MECEKLKGAAF> AJAGMKHJFPD = new RepeatedField<MECEKLKGAAF>();

	public const int IHOFHBCLHKP = 4;

	private static readonly FieldCodec<MECEKLKGAAF> OBAJCAPKHEO = FieldCodec.ForMessage(34u, MECEKLKGAAF.IDHIIDONIOL);

	private readonly RepeatedField<MECEKLKGAAF> OHBHIBINDEE = new RepeatedField<MECEKLKGAAF>();

	public const int GBECBDGGJMF = 5;

	private HCCDCKNOLEH GIBNBHGLICC;

	public const int BMBNLNGBDME = 6;

	private KIBHIIEOPFP GIBDDNJCCEF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FNEMCNBIPPC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(53);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KIBHIIEOPFP OLCCKIFEKOG
	{
		get
		{
			return BFBJFDBPJJO;
		}
		set
		{
			BFBJFDBPJJO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KIBHIIEOPFP ECFJNJHLJDG
	{
		get
		{
			return BOMOCDMIHJH;
		}
		set
		{
			BOMOCDMIHJH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MECEKLKGAAF> CAHAOJIJBCO => AJAGMKHJFPD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MECEKLKGAAF> HEJGMOMGFHI => OHBHIBINDEE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HCCDCKNOLEH EPPABEKNHEO
	{
		get
		{
			return GIBNBHGLICC;
		}
		set
		{
			GIBNBHGLICC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KIBHIIEOPFP DNNMFAAIABN
	{
		get
		{
			return GIBDDNJCCEF;
		}
		set
		{
			GIBDDNJCCEF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FNEMCNBIPPC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FNEMCNBIPPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(OLCCKIFEKOG, FAGMGGJEEDO.OLCCKIFEKOG))
		{
			return false;
		}
		if (!object.Equals(ECFJNJHLJDG, FAGMGGJEEDO.ECFJNJHLJDG))
		{
			return false;
		}
		if (!AJAGMKHJFPD.Equals(FAGMGGJEEDO.AJAGMKHJFPD))
		{
			return false;
		}
		if (!OHBHIBINDEE.Equals(FAGMGGJEEDO.OHBHIBINDEE))
		{
			return false;
		}
		if (!object.Equals(EPPABEKNHEO, FAGMGGJEEDO.EPPABEKNHEO))
		{
			return false;
		}
		if (!object.Equals(DNNMFAAIABN, FAGMGGJEEDO.DNNMFAAIABN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (BFBJFDBPJJO == null)
				{
					OLCCKIFEKOG = new KIBHIIEOPFP();
				}
				NJLELAOLJLP.ReadMessage(OLCCKIFEKOG);
				break;
			case 18u:
				if (BOMOCDMIHJH == null)
				{
					ECFJNJHLJDG = new KIBHIIEOPFP();
				}
				NJLELAOLJLP.ReadMessage(ECFJNJHLJDG);
				break;
			case 26u:
				AJAGMKHJFPD.AddEntriesFrom(ref NJLELAOLJLP, EDFBPFGFIKL);
				break;
			case 34u:
				OHBHIBINDEE.AddEntriesFrom(ref NJLELAOLJLP, OBAJCAPKHEO);
				break;
			case 42u:
				if (GIBNBHGLICC == null)
				{
					EPPABEKNHEO = new HCCDCKNOLEH();
				}
				NJLELAOLJLP.ReadMessage(EPPABEKNHEO);
				break;
			case 50u:
				if (GIBDDNJCCEF == null)
				{
					DNNMFAAIABN = new KIBHIIEOPFP();
				}
				NJLELAOLJLP.ReadMessage(DNNMFAAIABN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BFBJFDBPJJO != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(OLCCKIFEKOG);
		}
		if (BOMOCDMIHJH != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(ECFJNJHLJDG);
		}
		AJAGMKHJFPD.WriteTo(ref PIDKCNDGKEF, EDFBPFGFIKL);
		OHBHIBINDEE.WriteTo(ref PIDKCNDGKEF, OBAJCAPKHEO);
		if (GIBNBHGLICC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(EPPABEKNHEO);
		}
		if (GIBDDNJCCEF != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(DNNMFAAIABN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FNEMCNBIPPC(FNEMCNBIPPC FAGMGGJEEDO)
		: this()
	{
		BFBJFDBPJJO = ((FAGMGGJEEDO.BFBJFDBPJJO != null) ? FAGMGGJEEDO.BFBJFDBPJJO.Clone() : null);
		BOMOCDMIHJH = ((FAGMGGJEEDO.BOMOCDMIHJH != null) ? FAGMGGJEEDO.BOMOCDMIHJH.Clone() : null);
		AJAGMKHJFPD = FAGMGGJEEDO.AJAGMKHJFPD.Clone();
		OHBHIBINDEE = FAGMGGJEEDO.OHBHIBINDEE.Clone();
		GIBNBHGLICC = ((FAGMGGJEEDO.GIBNBHGLICC != null) ? FAGMGGJEEDO.GIBNBHGLICC.Clone() : null);
		GIBDDNJCCEF = ((FAGMGGJEEDO.GIBDDNJCCEF != null) ? FAGMGGJEEDO.GIBDDNJCCEF.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BFBJFDBPJJO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OLCCKIFEKOG);
		}
		if (BOMOCDMIHJH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ECFJNJHLJDG);
		}
		num += AJAGMKHJFPD.CalculateSize(EDFBPFGFIKL);
		num += OHBHIBINDEE.CalculateSize(OBAJCAPKHEO);
		if (GIBNBHGLICC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EPPABEKNHEO);
		}
		if (GIBDDNJCCEF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DNNMFAAIABN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FNEMCNBIPPC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FNEMCNBIPPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BFBJFDBPJJO != null)
		{
			if (BFBJFDBPJJO == null)
			{
				OLCCKIFEKOG = new KIBHIIEOPFP();
			}
			OLCCKIFEKOG.MergeFrom(FAGMGGJEEDO.OLCCKIFEKOG);
		}
		if (FAGMGGJEEDO.BOMOCDMIHJH != null)
		{
			if (BOMOCDMIHJH == null)
			{
				ECFJNJHLJDG = new KIBHIIEOPFP();
			}
			ECFJNJHLJDG.MergeFrom(FAGMGGJEEDO.ECFJNJHLJDG);
		}
		AJAGMKHJFPD.Add(FAGMGGJEEDO.AJAGMKHJFPD);
		OHBHIBINDEE.Add(FAGMGGJEEDO.OHBHIBINDEE);
		if (FAGMGGJEEDO.GIBNBHGLICC != null)
		{
			if (GIBNBHGLICC == null)
			{
				EPPABEKNHEO = new HCCDCKNOLEH();
			}
			EPPABEKNHEO.MergeFrom(FAGMGGJEEDO.EPPABEKNHEO);
		}
		if (FAGMGGJEEDO.GIBDDNJCCEF != null)
		{
			if (GIBDDNJCCEF == null)
			{
				DNNMFAAIABN = new KIBHIIEOPFP();
			}
			DNNMFAAIABN.MergeFrom(FAGMGGJEEDO.DNNMFAAIABN);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BFBJFDBPJJO != null)
		{
			num ^= OLCCKIFEKOG.GetHashCode();
		}
		if (BOMOCDMIHJH != null)
		{
			num ^= ECFJNJHLJDG.GetHashCode();
		}
		num ^= AJAGMKHJFPD.GetHashCode();
		num ^= OHBHIBINDEE.GetHashCode();
		if (GIBNBHGLICC != null)
		{
			num ^= EPPABEKNHEO.GetHashCode();
		}
		if (GIBDDNJCCEF != null)
		{
			num ^= DNNMFAAIABN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FNEMCNBIPPC Clone()
	{
		return new FNEMCNBIPPC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
