using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FKKLEDDACIL : FNJFJGIKAEC, IMessage<FKKLEDDACIL>, IMessage, IEquatable<FKKLEDDACIL>, IDeepCloneable<FKKLEDDACIL>
{
	private static readonly MessageParser<FKKLEDDACIL> MMNJJHHIGGP = new MessageParser<FKKLEDDACIL>(() => new FKKLEDDACIL());

	public const int LBCJJNBGBPO = 1;

	private uint HPCJCDKPHHL;

	public const int MJCECLKAAJK = 2;

	private uint LDGAKPEEAFH;

	public const int GPAGHDPKHML = 3;

	private static readonly FieldCodec<uint> KFEAMFNKAMA = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> IBHCLFPOHIC = new RepeatedField<uint>();

	public const int BFBHLFEHJLP = 4;

	private uint OPACHBFFCGP;

	public const int GGOECJMOCLC = 5;

	private JPKBLHJDOAI BIEBIKNGKIC;

	[DebuggerNonUserCode]
	public static MessageParser<FKKLEDDACIL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneQuestBundleReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint LDAEOACEHHM
	{
		get
		{
			return HPCJCDKPHHL;
		}
		set
		{
			HPCJCDKPHHL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint INNKIBGILFJ
	{
		get
		{
			return LDGAKPEEAFH;
		}
		set
		{
			LDGAKPEEAFH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CMGAMLEHGHL => IBHCLFPOHIC;

	[DebuggerNonUserCode]
	public uint OBFOKDJLIDJ
	{
		get
		{
			return OPACHBFFCGP;
		}
		set
		{
			OPACHBFFCGP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	public uint DADJNKCPEJC => LDAEOACEHHM;

	public uint DNBADKPPECF => INNKIBGILFJ;

	public RepeatedField<uint> LGCEFMNGCIL => CMGAMLEHGHL;

	public uint JNFJBLIFJKB => OBFOKDJLIDJ;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				LDAEOACEHHM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				INNKIBGILFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				IBHCLFPOHIC.AddEntriesFrom(NJLELAOLJLP, KFEAMFNKAMA);
				break;
			case 32u:
				OBFOKDJLIDJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LDAEOACEHHM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDAEOACEHHM);
		}
		if (INNKIBGILFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(INNKIBGILFJ);
		}
		num += IBHCLFPOHIC.CalculateSize(KFEAMFNKAMA);
		if (OBFOKDJLIDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBFOKDJLIDJ);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FKKLEDDACIL);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FKKLEDDACIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LDAEOACEHHM != 0)
		{
			LDAEOACEHHM = FAGMGGJEEDO.LDAEOACEHHM;
		}
		if (FAGMGGJEEDO.INNKIBGILFJ != 0)
		{
			INNKIBGILFJ = FAGMGGJEEDO.INNKIBGILFJ;
		}
		IBHCLFPOHIC.Add(FAGMGGJEEDO.IBHCLFPOHIC);
		if (FAGMGGJEEDO.OBFOKDJLIDJ != 0)
		{
			OBFOKDJLIDJ = FAGMGGJEEDO.OBFOKDJLIDJ;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LDAEOACEHHM != 0)
		{
			num ^= LDAEOACEHHM.GetHashCode();
		}
		if (INNKIBGILFJ != 0)
		{
			num ^= INNKIBGILFJ.GetHashCode();
		}
		num ^= IBHCLFPOHIC.GetHashCode();
		if (OBFOKDJLIDJ != 0)
		{
			num ^= OBFOKDJLIDJ.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (LDAEOACEHHM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LDAEOACEHHM);
		}
		if (INNKIBGILFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(INNKIBGILFJ);
		}
		IBHCLFPOHIC.WriteTo(PIDKCNDGKEF, KFEAMFNKAMA);
		if (OBFOKDJLIDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OBFOKDJLIDJ);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FKKLEDDACIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LDAEOACEHHM != FAGMGGJEEDO.LDAEOACEHHM)
		{
			return false;
		}
		if (INNKIBGILFJ != FAGMGGJEEDO.INNKIBGILFJ)
		{
			return false;
		}
		if (!IBHCLFPOHIC.Equals(FAGMGGJEEDO.IBHCLFPOHIC))
		{
			return false;
		}
		if (OBFOKDJLIDJ != FAGMGGJEEDO.OBFOKDJLIDJ)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FKKLEDDACIL(FKKLEDDACIL FAGMGGJEEDO)
		: this()
	{
		HPCJCDKPHHL = FAGMGGJEEDO.HPCJCDKPHHL;
		LDGAKPEEAFH = FAGMGGJEEDO.LDGAKPEEAFH;
		IBHCLFPOHIC = FAGMGGJEEDO.IBHCLFPOHIC.Clone();
		OPACHBFFCGP = FAGMGGJEEDO.OPACHBFFCGP;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return LDAEOACEHHM;
	}

	[DebuggerNonUserCode]
	public FKKLEDDACIL()
	{
	}

	[DebuggerNonUserCode]
	public FKKLEDDACIL Clone()
	{
		return new FKKLEDDACIL(this);
	}
}
