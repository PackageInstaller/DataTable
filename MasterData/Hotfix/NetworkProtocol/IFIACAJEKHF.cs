using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IFIACAJEKHF : IMessage<IFIACAJEKHF>, IMessage, IEquatable<IFIACAJEKHF>, IDeepCloneable<IFIACAJEKHF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IFIACAJEKHF> MMNJJHHIGGP = new MessageParser<IFIACAJEKHF>(() => new IFIACAJEKHF());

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

	public const int PALKDLLCNKP = 6;

	private bool ELCINFPHFLA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IFIACAJEKHF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(88);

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IFIACAJEKHF Clone()
	{
		return new IFIACAJEKHF(this);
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
	public IFIACAJEKHF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 29103u;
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
	public void MergeFrom(IFIACAJEKHF FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.PLKEIJCDHDJ)
			{
				PLKEIJCDHDJ = FAGMGGJEEDO.PLKEIJCDHDJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IFIACAJEKHF FAGMGGJEEDO)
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
		if (PLKEIJCDHDJ != FAGMGGJEEDO.PLKEIJCDHDJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IFIACAJEKHF(IFIACAJEKHF FAGMGGJEEDO)
		: this()
	{
		EJNLPCNHJPF = FAGMGGJEEDO.EJNLPCNHJPF;
		JAOMDCLBLIG = FAGMGGJEEDO.JAOMDCLBLIG.Clone();
		FGDGPGODLOH = FAGMGGJEEDO.FGDGPGODLOH.Clone();
		ECFGALPLHOL = FAGMGGJEEDO.ECFGALPLHOL;
		CMJGIAICPJE = FAGMGGJEEDO.CMJGIAICPJE;
		ELCINFPHFLA = FAGMGGJEEDO.ELCINFPHFLA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 48u:
				PLKEIJCDHDJ = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		if (PLKEIJCDHDJ)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(PLKEIJCDHDJ);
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
		return Equals(FAGMGGJEEDO as IFIACAJEKHF);
	}
}
