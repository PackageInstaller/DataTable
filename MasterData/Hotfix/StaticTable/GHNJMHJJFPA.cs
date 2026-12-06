using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GHNJMHJJFPA : FNJFJGIKAEC, IMessage<GHNJMHJJFPA>, IMessage, IEquatable<GHNJMHJJFPA>, IDeepCloneable<GHNJMHJJFPA>
{
	private static readonly MessageParser<GHNJMHJJFPA> MMNJJHHIGGP = new MessageParser<GHNJMHJJFPA>(() => new GHNJMHJJFPA());

	public const int LBCJJNBGBPO = 1;

	private uint HPCJCDKPHHL;

	public const int MJCECLKAAJK = 2;

	private uint LDGAKPEEAFH;

	public const int GPAGHDPKHML = 3;

	private static readonly FieldCodec<uint> KFEAMFNKAMA = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> IBHCLFPOHIC = new RepeatedField<uint>();

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int DLGLBLBPFNP = 5;

	private uint HLOHLCDGMDN;

	[DebuggerNonUserCode]
	public static MessageParser<GHNJMHJJFPA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSystemQuestBundleReflection.Descriptor.MessageTypes.get_Item(0);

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

	[DebuggerNonUserCode]
	public uint MMDABBJGEAC
	{
		get
		{
			return HLOHLCDGMDN;
		}
		set
		{
			HLOHLCDGMDN = value;
		}
	}

	public uint DADJNKCPEJC => LDAEOACEHHM;

	public uint DNBADKPPECF => INNKIBGILFJ;

	public RepeatedField<uint> LGCEFMNGCIL => CMGAMLEHGHL;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint CNIAKPFKFJF => MMDABBJGEAC;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GHNJMHJJFPA Clone()
	{
		return new GHNJMHJJFPA(this);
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (MMDABBJGEAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMDABBJGEAC);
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
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (MMDABBJGEAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MMDABBJGEAC);
		}
	}

	[DebuggerNonUserCode]
	public GHNJMHJJFPA()
	{
	}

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
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 40u:
				MMDABBJGEAC = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (MMDABBJGEAC != 0)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GHNJMHJJFPA(GHNJMHJJFPA FAGMGGJEEDO)
		: this()
	{
		HPCJCDKPHHL = FAGMGGJEEDO.HPCJCDKPHHL;
		LDGAKPEEAFH = FAGMGGJEEDO.LDGAKPEEAFH;
		IBHCLFPOHIC = FAGMGGJEEDO.IBHCLFPOHIC.Clone();
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
	}

	public override long GetID()
	{
		return LDAEOACEHHM;
	}

	[DebuggerNonUserCode]
	public bool Equals(GHNJMHJJFPA FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GHNJMHJJFPA FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.MMDABBJGEAC != 0)
		{
			MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GHNJMHJJFPA);
	}
}
