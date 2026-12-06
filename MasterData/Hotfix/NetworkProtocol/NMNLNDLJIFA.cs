using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NMNLNDLJIFA : IMessage<NMNLNDLJIFA>, IMessage, IEquatable<NMNLNDLJIFA>, IDeepCloneable<NMNLNDLJIFA>, IBufferMessage
{
	private static readonly MessageParser<NMNLNDLJIFA> MMNJJHHIGGP = new MessageParser<NMNLNDLJIFA>(() => new NMNLNDLJIFA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AIBIMMIBMBL = 1;

	private uint EJNLPCNHJPF;

	public const int PDKABOLHDHK = 2;

	private static readonly MapField<uint, uint>.Codec JKGNDEKBDOF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> JAOMDCLBLIG = new MapField<uint, uint>();

	public const int OEDIFMOMPLC = 3;

	private static readonly MapField<uint, uint>.Codec PAKGEAMEHEP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> FGDGPGODLOH = new MapField<uint, uint>();

	public const int DCCLCAJAPAI = 4;

	private uint ECFGALPLHOL;

	public const int PPAAFPIGNHI = 5;

	private uint CMJGIAICPJE;

	public const int IAJIDDDCHFE = 6;

	private static readonly MapField<uint, uint>.Codec PCNFPOLOCOC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<uint, uint> HBGCKAOPDLN = new MapField<uint, uint>();

	public const int EBHIANBLIAH = 7;

	private static readonly MapField<uint, EKGDCOBKHNO>.Codec EPOHLGFCJCF = new MapField<uint, EKGDCOBKHNO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, EKGDCOBKHNO.IDHIIDONIOL), 58u);

	private readonly MapField<uint, EKGDCOBKHNO> GIEAMJEDOOJ = new MapField<uint, EKGDCOBKHNO>();

	public const int MCOJKOEHEHD = 8;

	private uint CCOEEDEGBBO;

	public const int PALKDLLCNKP = 9;

	private bool ELCINFPHFLA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NMNLNDLJIFA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(38);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BOKPIBODPIN
	{
		get
		{
			return EJNLPCNHJPF;
		}
		set
		{
			EJNLPCNHJPF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> CLIGFAEOBGL => JAOMDCLBLIG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> NOLHBBGCGJI => FGDGPGODLOH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CIJHLNPCKFE
	{
		get
		{
			return ECFGALPLHOL;
		}
		set
		{
			ECFGALPLHOL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BPKJGBCKEMK
	{
		get
		{
			return CMJGIAICPJE;
		}
		set
		{
			CMJGIAICPJE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> BEFEFDJMPLH => HBGCKAOPDLN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, EKGDCOBKHNO> KBDPCCEAPPC => GIEAMJEDOOJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MHIMIOHGKIP
	{
		get
		{
			return CCOEEDEGBBO;
		}
		set
		{
			CCOEEDEGBBO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PLKEIJCDHDJ
	{
		get
		{
			return ELCINFPHFLA;
		}
		set
		{
			ELCINFPHFLA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NMNLNDLJIFA);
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
				BOKPIBODPIN = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				JAOMDCLBLIG.AddEntriesFrom(ref NJLELAOLJLP, JKGNDEKBDOF);
				break;
			case 26u:
				FGDGPGODLOH.AddEntriesFrom(ref NJLELAOLJLP, PAKGEAMEHEP);
				break;
			case 32u:
				CIJHLNPCKFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BPKJGBCKEMK = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				HBGCKAOPDLN.AddEntriesFrom(ref NJLELAOLJLP, PCNFPOLOCOC);
				break;
			case 58u:
				GIEAMJEDOOJ.AddEntriesFrom(ref NJLELAOLJLP, EPOHLGFCJCF);
				break;
			case 64u:
				MHIMIOHGKIP = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				PLKEIJCDHDJ = NJLELAOLJLP.ReadBool();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NMNLNDLJIFA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BOKPIBODPIN != FAGMGGJEEDO.BOKPIBODPIN)
		{
			return false;
		}
		if (!CLIGFAEOBGL.Equals(FAGMGGJEEDO.CLIGFAEOBGL))
		{
			return false;
		}
		if (!NOLHBBGCGJI.Equals(FAGMGGJEEDO.NOLHBBGCGJI))
		{
			return false;
		}
		if (CIJHLNPCKFE != FAGMGGJEEDO.CIJHLNPCKFE)
		{
			return false;
		}
		if (BPKJGBCKEMK != FAGMGGJEEDO.BPKJGBCKEMK)
		{
			return false;
		}
		if (!BEFEFDJMPLH.Equals(FAGMGGJEEDO.BEFEFDJMPLH))
		{
			return false;
		}
		if (!KBDPCCEAPPC.Equals(FAGMGGJEEDO.KBDPCCEAPPC))
		{
			return false;
		}
		if (MHIMIOHGKIP != FAGMGGJEEDO.MHIMIOHGKIP)
		{
			return false;
		}
		if (PLKEIJCDHDJ != FAGMGGJEEDO.PLKEIJCDHDJ)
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
		if (BOKPIBODPIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOKPIBODPIN);
		}
		num += JAOMDCLBLIG.CalculateSize(JKGNDEKBDOF);
		num += FGDGPGODLOH.CalculateSize(PAKGEAMEHEP);
		if (CIJHLNPCKFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIJHLNPCKFE);
		}
		if (BPKJGBCKEMK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BPKJGBCKEMK);
		}
		num += HBGCKAOPDLN.CalculateSize(PCNFPOLOCOC);
		num += GIEAMJEDOOJ.CalculateSize(EPOHLGFCJCF);
		if (MHIMIOHGKIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHIMIOHGKIP);
		}
		if (PLKEIJCDHDJ)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMNLNDLJIFA()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BOKPIBODPIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BOKPIBODPIN);
		}
		JAOMDCLBLIG.WriteTo(ref PIDKCNDGKEF, JKGNDEKBDOF);
		FGDGPGODLOH.WriteTo(ref PIDKCNDGKEF, PAKGEAMEHEP);
		if (CIJHLNPCKFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CIJHLNPCKFE);
		}
		if (BPKJGBCKEMK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BPKJGBCKEMK);
		}
		HBGCKAOPDLN.WriteTo(ref PIDKCNDGKEF, PCNFPOLOCOC);
		GIEAMJEDOOJ.WriteTo(ref PIDKCNDGKEF, EPOHLGFCJCF);
		if (MHIMIOHGKIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(MHIMIOHGKIP);
		}
		if (PLKEIJCDHDJ)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(PLKEIJCDHDJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NMNLNDLJIFA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BOKPIBODPIN != 0)
			{
				BOKPIBODPIN = FAGMGGJEEDO.BOKPIBODPIN;
			}
			JAOMDCLBLIG.Add(FAGMGGJEEDO.JAOMDCLBLIG);
			FGDGPGODLOH.Add(FAGMGGJEEDO.FGDGPGODLOH);
			if (FAGMGGJEEDO.CIJHLNPCKFE != 0)
			{
				CIJHLNPCKFE = FAGMGGJEEDO.CIJHLNPCKFE;
			}
			if (FAGMGGJEEDO.BPKJGBCKEMK != 0)
			{
				BPKJGBCKEMK = FAGMGGJEEDO.BPKJGBCKEMK;
			}
			HBGCKAOPDLN.Add(FAGMGGJEEDO.HBGCKAOPDLN);
			GIEAMJEDOOJ.Add(FAGMGGJEEDO.GIEAMJEDOOJ);
			if (FAGMGGJEEDO.MHIMIOHGKIP != 0)
			{
				MHIMIOHGKIP = FAGMGGJEEDO.MHIMIOHGKIP;
			}
			if (FAGMGGJEEDO.PLKEIJCDHDJ)
			{
				PLKEIJCDHDJ = FAGMGGJEEDO.PLKEIJCDHDJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BOKPIBODPIN != 0)
		{
			num ^= BOKPIBODPIN.GetHashCode();
		}
		num ^= CLIGFAEOBGL.GetHashCode();
		num ^= NOLHBBGCGJI.GetHashCode();
		if (CIJHLNPCKFE != 0)
		{
			num ^= CIJHLNPCKFE.GetHashCode();
		}
		if (BPKJGBCKEMK != 0)
		{
			num ^= BPKJGBCKEMK.GetHashCode();
		}
		num ^= BEFEFDJMPLH.GetHashCode();
		num ^= KBDPCCEAPPC.GetHashCode();
		if (MHIMIOHGKIP != 0)
		{
			num ^= MHIMIOHGKIP.GetHashCode();
		}
		if (PLKEIJCDHDJ)
		{
			num ^= PLKEIJCDHDJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMNLNDLJIFA Clone()
	{
		return new NMNLNDLJIFA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMNLNDLJIFA(NMNLNDLJIFA FAGMGGJEEDO)
		: this()
	{
		EJNLPCNHJPF = FAGMGGJEEDO.EJNLPCNHJPF;
		JAOMDCLBLIG = FAGMGGJEEDO.JAOMDCLBLIG.Clone();
		FGDGPGODLOH = FAGMGGJEEDO.FGDGPGODLOH.Clone();
		ECFGALPLHOL = FAGMGGJEEDO.ECFGALPLHOL;
		CMJGIAICPJE = FAGMGGJEEDO.CMJGIAICPJE;
		HBGCKAOPDLN = FAGMGGJEEDO.HBGCKAOPDLN.Clone();
		GIEAMJEDOOJ = FAGMGGJEEDO.GIEAMJEDOOJ.Clone();
		CCOEEDEGBBO = FAGMGGJEEDO.CCOEEDEGBBO;
		ELCINFPHFLA = FAGMGGJEEDO.ELCINFPHFLA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
