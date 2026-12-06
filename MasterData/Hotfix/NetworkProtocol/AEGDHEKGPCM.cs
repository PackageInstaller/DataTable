using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class AEGDHEKGPCM : IMessage<AEGDHEKGPCM>, IMessage, IEquatable<AEGDHEKGPCM>, IDeepCloneable<AEGDHEKGPCM>, IBufferMessage
{
	private static readonly MessageParser<AEGDHEKGPCM> MMNJJHHIGGP = new MessageParser<AEGDHEKGPCM>(() => new AEGDHEKGPCM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ANACKJICPCA = 1;

	private static readonly MapField<uint, CGKPJLJNBHK>.Codec NDGPEMHKIBL = new MapField<uint, CGKPJLJNBHK>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CGKPJLJNBHK.IDHIIDONIOL), 10u);

	private readonly MapField<uint, CGKPJLJNBHK> DFBJCKDIBJI = new MapField<uint, CGKPJLJNBHK>();

	public const int HINKGPMEOMP = 3;

	private KCIDFDCAJMH DOEHBOONIDA;

	public const int LGGHMEGCALN = 4;

	private uint MJLALMLBKDN;

	public const int JJKDANJPDPL = 5;

	private GKKIPOHPDKA JGEPHLNKFPF;

	public const int AOBABHBAJCM = 7;

	private DFGKALDILPN BHBLMIKHIKF;

	public const int GMDKKDGPOGG = 8;

	private static readonly MapField<uint, uint>.Codec GINICHNEIJC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 66u);

	private readonly MapField<uint, uint> OADNPKNNOHI = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AEGDHEKGPCM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, CGKPJLJNBHK> JBNDEGIEHME => DFBJCKDIBJI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KCIDFDCAJMH OMKMEFEFCGA
	{
		get
		{
			return DOEHBOONIDA;
		}
		set
		{
			DOEHBOONIDA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GKKIPOHPDKA AOMCNIGLHCH
	{
		get
		{
			return JGEPHLNKFPF;
		}
		set
		{
			JGEPHLNKFPF = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DFGKALDILPN DOBPJKAEKBP
	{
		get
		{
			return BHBLMIKHIKF;
		}
		set
		{
			BHBLMIKHIKF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> NHABACGAELM => OADNPKNNOHI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AEGDHEKGPCM(AEGDHEKGPCM FAGMGGJEEDO)
		: this()
	{
		DFBJCKDIBJI = FAGMGGJEEDO.DFBJCKDIBJI.Clone();
		DOEHBOONIDA = ((FAGMGGJEEDO.DOEHBOONIDA != null) ? FAGMGGJEEDO.DOEHBOONIDA.Clone() : null);
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		JGEPHLNKFPF = ((FAGMGGJEEDO.JGEPHLNKFPF != null) ? FAGMGGJEEDO.JGEPHLNKFPF.Clone() : null);
		BHBLMIKHIKF = ((FAGMGGJEEDO.BHBLMIKHIKF != null) ? FAGMGGJEEDO.BHBLMIKHIKF.Clone() : null);
		OADNPKNNOHI = FAGMGGJEEDO.OADNPKNNOHI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JBNDEGIEHME.GetHashCode();
		if (DOEHBOONIDA != null)
		{
			num ^= OMKMEFEFCGA.GetHashCode();
		}
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (JGEPHLNKFPF != null)
		{
			num ^= AOMCNIGLHCH.GetHashCode();
		}
		if (BHBLMIKHIKF != null)
		{
			num ^= DOBPJKAEKBP.GetHashCode();
		}
		num ^= NHABACGAELM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		DFBJCKDIBJI.WriteTo(ref PIDKCNDGKEF, NDGPEMHKIBL);
		if (DOEHBOONIDA != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(OMKMEFEFCGA);
		}
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (JGEPHLNKFPF != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(AOMCNIGLHCH);
		}
		if (BHBLMIKHIKF != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(DOBPJKAEKBP);
		}
		OADNPKNNOHI.WriteTo(ref PIDKCNDGKEF, GINICHNEIJC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AEGDHEKGPCM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JBNDEGIEHME.Equals(FAGMGGJEEDO.JBNDEGIEHME))
		{
			return false;
		}
		if (!object.Equals(OMKMEFEFCGA, FAGMGGJEEDO.OMKMEFEFCGA))
		{
			return false;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (!object.Equals(AOMCNIGLHCH, FAGMGGJEEDO.AOMCNIGLHCH))
		{
			return false;
		}
		if (!object.Equals(DOBPJKAEKBP, FAGMGGJEEDO.DOBPJKAEKBP))
		{
			return false;
		}
		if (!NHABACGAELM.Equals(FAGMGGJEEDO.NHABACGAELM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				DFBJCKDIBJI.AddEntriesFrom(ref NJLELAOLJLP, NDGPEMHKIBL);
				break;
			case 26u:
				if (DOEHBOONIDA == null)
				{
					OMKMEFEFCGA = new KCIDFDCAJMH();
				}
				NJLELAOLJLP.ReadMessage(OMKMEFEFCGA);
				break;
			case 32u:
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (JGEPHLNKFPF == null)
				{
					AOMCNIGLHCH = new GKKIPOHPDKA();
				}
				NJLELAOLJLP.ReadMessage(AOMCNIGLHCH);
				break;
			case 58u:
				if (BHBLMIKHIKF == null)
				{
					DOBPJKAEKBP = new DFGKALDILPN();
				}
				NJLELAOLJLP.ReadMessage(DOBPJKAEKBP);
				break;
			case 66u:
				OADNPKNNOHI.AddEntriesFrom(ref NJLELAOLJLP, GINICHNEIJC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AEGDHEKGPCM Clone()
	{
		return new AEGDHEKGPCM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += DFBJCKDIBJI.CalculateSize(NDGPEMHKIBL);
		if (DOEHBOONIDA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMKMEFEFCGA);
		}
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (JGEPHLNKFPF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AOMCNIGLHCH);
		}
		if (BHBLMIKHIKF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DOBPJKAEKBP);
		}
		num += OADNPKNNOHI.CalculateSize(GINICHNEIJC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AEGDHEKGPCM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AEGDHEKGPCM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		DFBJCKDIBJI.Add(FAGMGGJEEDO.DFBJCKDIBJI);
		if (FAGMGGJEEDO.DOEHBOONIDA != null)
		{
			if (DOEHBOONIDA == null)
			{
				OMKMEFEFCGA = new KCIDFDCAJMH();
			}
			OMKMEFEFCGA.MergeFrom(FAGMGGJEEDO.OMKMEFEFCGA);
		}
		if (FAGMGGJEEDO.OBABGIKACIM != 0)
		{
			OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
		}
		if (FAGMGGJEEDO.JGEPHLNKFPF != null)
		{
			if (JGEPHLNKFPF == null)
			{
				AOMCNIGLHCH = new GKKIPOHPDKA();
			}
			AOMCNIGLHCH.MergeFrom(FAGMGGJEEDO.AOMCNIGLHCH);
		}
		if (FAGMGGJEEDO.BHBLMIKHIKF != null)
		{
			if (BHBLMIKHIKF == null)
			{
				DOBPJKAEKBP = new DFGKALDILPN();
			}
			DOBPJKAEKBP.MergeFrom(FAGMGGJEEDO.DOBPJKAEKBP);
		}
		OADNPKNNOHI.Add(FAGMGGJEEDO.OADNPKNNOHI);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AEGDHEKGPCM);
	}
}
