using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KLKIEHEGEMD : IMessage<KLKIEHEGEMD>, IMessage, IEquatable<KLKIEHEGEMD>, IDeepCloneable<KLKIEHEGEMD>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KLKIEHEGEMD> MMNJJHHIGGP = new MessageParser<KLKIEHEGEMD>(() => new KLKIEHEGEMD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int DLBKJPPCCOB = 2;

	private OMOMHONAKNK LOMMLHFDEBO;

	public const int OKMLHDAHKMB = 3;

	private static readonly MapField<uint, uint>.Codec JEHNMJICHEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> NGCHFKAFNBN = new MapField<uint, uint>();

	public const int LFDMKHBDOGK = 4;

	private static readonly FieldCodec<uint> CFNLJIOINNF = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> AIKCKPBIHFL = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KLKIEHEGEMD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(124);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OMOMHONAKNK MDOEPDEILIN
	{
		get
		{
			return LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> CDLGLPAMBLK => NGCHFKAFNBN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> BJJKNIFBDJK => AIKCKPBIHFL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (LOMMLHFDEBO != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MDOEPDEILIN);
		}
		NGCHFKAFNBN.WriteTo(ref PIDKCNDGKEF, JEHNMJICHEL);
		AIKCKPBIHFL.WriteTo(ref PIDKCNDGKEF, CFNLJIOINNF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KLKIEHEGEMD()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KLKIEHEGEMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (!object.Equals(MDOEPDEILIN, FAGMGGJEEDO.MDOEPDEILIN))
		{
			return false;
		}
		if (!CDLGLPAMBLK.Equals(FAGMGGJEEDO.CDLGLPAMBLK))
		{
			return false;
		}
		if (!AIKCKPBIHFL.Equals(FAGMGGJEEDO.AIKCKPBIHFL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KLKIEHEGEMD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KLKIEHEGEMD(KLKIEHEGEMD FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		LOMMLHFDEBO = ((FAGMGGJEEDO.LOMMLHFDEBO != null) ? FAGMGGJEEDO.LOMMLHFDEBO.Clone() : null);
		NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
		AIKCKPBIHFL = FAGMGGJEEDO.AIKCKPBIHFL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 29205u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KLKIEHEGEMD Clone()
	{
		return new KLKIEHEGEMD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (LOMMLHFDEBO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MDOEPDEILIN);
		}
		num += NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
		num += AIKCKPBIHFL.CalculateSize(CFNLJIOINNF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (LOMMLHFDEBO != null)
		{
			num ^= MDOEPDEILIN.GetHashCode();
		}
		num ^= CDLGLPAMBLK.GetHashCode();
		num ^= AIKCKPBIHFL.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KLKIEHEGEMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
		{
			FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
		}
		if (FAGMGGJEEDO.LOMMLHFDEBO != null)
		{
			if (LOMMLHFDEBO == null)
			{
				MDOEPDEILIN = new OMOMHONAKNK();
			}
			MDOEPDEILIN.MergeFrom(FAGMGGJEEDO.MDOEPDEILIN);
		}
		NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
		AIKCKPBIHFL.Add(FAGMGGJEEDO.AIKCKPBIHFL);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (LOMMLHFDEBO == null)
				{
					MDOEPDEILIN = new OMOMHONAKNK();
				}
				NJLELAOLJLP.ReadMessage(MDOEPDEILIN);
				break;
			case 26u:
				NGCHFKAFNBN.AddEntriesFrom(ref NJLELAOLJLP, JEHNMJICHEL);
				break;
			case 32u:
			case 34u:
				AIKCKPBIHFL.AddEntriesFrom(ref NJLELAOLJLP, CFNLJIOINNF);
				break;
			}
		}
	}
}
