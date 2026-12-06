using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class DOODBFKECMN : IMessage<DOODBFKECMN>, IMessage, IEquatable<DOODBFKECMN>, IDeepCloneable<DOODBFKECMN>, IBufferMessage
{
	private static readonly MessageParser<DOODBFKECMN> MMNJJHHIGGP = new MessageParser<DOODBFKECMN>(() => new DOODBFKECMN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NNBHPLPAOIN = 1;

	private static readonly FieldCodec<CLOIODFBNAO> HLEEDNADCDD = FieldCodec.ForMessage(10u, CLOIODFBNAO.IDHIIDONIOL);

	private readonly RepeatedField<CLOIODFBNAO> BLBJKHPCBDJ = new RepeatedField<CLOIODFBNAO>();

	public const int FJIEBOKKKNF = 2;

	private static readonly MapField<uint, HHEKKKLEKIO>.Codec PPIKEPGAMKF = new MapField<uint, HHEKKKLEKIO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HHEKKKLEKIO.IDHIIDONIOL), 18u);

	private readonly MapField<uint, HHEKKKLEKIO> FBCHFDHMFBG = new MapField<uint, HHEKKKLEKIO>();

	public const int FMFOJHMGIDM = 3;

	private ICJGGFDCDGO FIPFMMEOPMO;

	public const int KOEKHLLMOEM = 4;

	private bool NPMIBIPPELG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DOODBFKECMN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(19);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public RepeatedField<CLOIODFBNAO> MHBKGNCBDFG => BLBJKHPCBDJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, HHEKKKLEKIO> FMJJAKMNOAN => FBCHFDHMFBG;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICJGGFDCDGO FBFOBKHPHCN
	{
		get
		{
			return FIPFMMEOPMO;
		}
		set
		{
			FIPFMMEOPMO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HKNGEJDDNOD
	{
		get
		{
			return NPMIBIPPELG;
		}
		set
		{
			NPMIBIPPELG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DOODBFKECMN Clone()
	{
		return new DOODBFKECMN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DOODBFKECMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		BLBJKHPCBDJ.Add(FAGMGGJEEDO.BLBJKHPCBDJ);
		FBCHFDHMFBG.Add(FAGMGGJEEDO.FBCHFDHMFBG);
		if (FAGMGGJEEDO.FIPFMMEOPMO != null)
		{
			if (FIPFMMEOPMO == null)
			{
				FBFOBKHPHCN = new ICJGGFDCDGO();
			}
			FBFOBKHPHCN.MergeFrom(FAGMGGJEEDO.FBFOBKHPHCN);
		}
		if (FAGMGGJEEDO.HKNGEJDDNOD)
		{
			HKNGEJDDNOD = FAGMGGJEEDO.HKNGEJDDNOD;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DOODBFKECMN(DOODBFKECMN FAGMGGJEEDO)
		: this()
	{
		BLBJKHPCBDJ = FAGMGGJEEDO.BLBJKHPCBDJ.Clone();
		FBCHFDHMFBG = FAGMGGJEEDO.FBCHFDHMFBG.Clone();
		FIPFMMEOPMO = ((FAGMGGJEEDO.FIPFMMEOPMO != null) ? FAGMGGJEEDO.FIPFMMEOPMO.Clone() : null);
		NPMIBIPPELG = FAGMGGJEEDO.NPMIBIPPELG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DOODBFKECMN()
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
				BLBJKHPCBDJ.AddEntriesFrom(ref NJLELAOLJLP, HLEEDNADCDD);
				break;
			case 18u:
				FBCHFDHMFBG.AddEntriesFrom(ref NJLELAOLJLP, PPIKEPGAMKF);
				break;
			case 26u:
				if (FIPFMMEOPMO == null)
				{
					FBFOBKHPHCN = new ICJGGFDCDGO();
				}
				NJLELAOLJLP.ReadMessage(FBFOBKHPHCN);
				break;
			case 32u:
				HKNGEJDDNOD = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DOODBFKECMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BLBJKHPCBDJ.Equals(FAGMGGJEEDO.BLBJKHPCBDJ))
		{
			return false;
		}
		if (!FMJJAKMNOAN.Equals(FAGMGGJEEDO.FMJJAKMNOAN))
		{
			return false;
		}
		if (!object.Equals(FBFOBKHPHCN, FAGMGGJEEDO.FBFOBKHPHCN))
		{
			return false;
		}
		if (HKNGEJDDNOD != FAGMGGJEEDO.HKNGEJDDNOD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BLBJKHPCBDJ.GetHashCode();
		num ^= FMJJAKMNOAN.GetHashCode();
		if (FIPFMMEOPMO != null)
		{
			num ^= FBFOBKHPHCN.GetHashCode();
		}
		if (HKNGEJDDNOD)
		{
			num ^= HKNGEJDDNOD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DOODBFKECMN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += BLBJKHPCBDJ.CalculateSize(HLEEDNADCDD);
		num += FBCHFDHMFBG.CalculateSize(PPIKEPGAMKF);
		if (FIPFMMEOPMO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FBFOBKHPHCN);
		}
		if (HKNGEJDDNOD)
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BLBJKHPCBDJ.WriteTo(ref PIDKCNDGKEF, HLEEDNADCDD);
		FBCHFDHMFBG.WriteTo(ref PIDKCNDGKEF, PPIKEPGAMKF);
		if (FIPFMMEOPMO != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(FBFOBKHPHCN);
		}
		if (HKNGEJDDNOD)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(HKNGEJDDNOD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
