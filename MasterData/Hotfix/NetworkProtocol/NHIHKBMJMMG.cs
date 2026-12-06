using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NHIHKBMJMMG : IMessage<NHIHKBMJMMG>, IMessage, IEquatable<NHIHKBMJMMG>, IDeepCloneable<NHIHKBMJMMG>, IBufferMessage, DJNHOCIIBMF
{
	public enum NPFOBKFPEFD
	{
		None = 0,
		Lottyery = 3,
		Formation = 4,
		Damage = 5,
		BattleAiPreset = 6,
		LobbyShareCode = 7
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class MFDBHLIPJOC
	{
		public enum NODFENBGMMJ
		{
			[OriginalName("ShareType_None")]
			None,
			[OriginalName("ShareType_Lottery")]
			Lottery,
			[OriginalName("ShareType_Formation")]
			Formation,
			[OriginalName("ShareType_Damage")]
			Damage,
			[OriginalName("ShareType_LobbyShareCode")]
			LobbyShareCode
		}
	}

	private static readonly MessageParser<NHIHKBMJMMG> MMNJJHHIGGP = new MessageParser<NHIHKBMJMMG>(() => new NHIHKBMJMMG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FCJEJOCLNJP = 1;

	private MFDBHLIPJOC.NODFENBGMMJ OKMFAJBFKCJ;

	public const int FPHOAPANIHC = 2;

	private uint POPDACDONAC;

	public const int JJEBCEHPKGD = 3;

	public const int HINKGPMEOMP = 4;

	public const int MLECFIKKAPI = 5;

	public const int AHKFCPIALFF = 6;

	public const int MHOIPEPKADC = 7;

	public const int IAKOEGDLMHP = 8;

	private static readonly FieldCodec<ulong> DJGNNJDFMDI = FieldCodec.ForUInt64(66u);

	private readonly RepeatedField<ulong> CEDMCLBOINE = new RepeatedField<ulong>();

	private object EKMELCINGJA;

	private NPFOBKFPEFD KJOIOJOHHDP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NHIHKBMJMMG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChatChannelReflection.Descriptor.MessageTypes.get_Item(8);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public MFDBHLIPJOC.NODFENBGMMJ BPGODFHABBN
	{
		get
		{
			return OKMFAJBFKCJ;
		}
		set
		{
			OKMFAJBFKCJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public uint EIJHCFIFEOE
	{
		get
		{
			return POPDACDONAC;
		}
		set
		{
			POPDACDONAC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JNOABEKPOIL.EDFFLNLBAGP.DHPLKDLAMBB MNJLHPAKGJE
	{
		get
		{
			if (KJOIOJOHHDP != NPFOBKFPEFD.Lottyery)
			{
				return null;
			}
			return (JNOABEKPOIL.EDFFLNLBAGP.DHPLKDLAMBB)EKMELCINGJA;
		}
		set
		{
			EKMELCINGJA = value;
			KJOIOJOHHDP = ((value != null) ? NPFOBKFPEFD.Lottyery : NPFOBKFPEFD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JNOABEKPOIL.EDFFLNLBAGP.JPALLDJFNJC OMKMEFEFCGA
	{
		get
		{
			if (KJOIOJOHHDP != NPFOBKFPEFD.Formation)
			{
				return null;
			}
			return (JNOABEKPOIL.EDFFLNLBAGP.JPALLDJFNJC)EKMELCINGJA;
		}
		set
		{
			EKMELCINGJA = value;
			KJOIOJOHHDP = ((value != null) ? NPFOBKFPEFD.Formation : NPFOBKFPEFD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JNOABEKPOIL.EDFFLNLBAGP.ANDNOCAKIND DOIKNOJGGDL
	{
		get
		{
			if (KJOIOJOHHDP != NPFOBKFPEFD.Damage)
			{
				return null;
			}
			return (JNOABEKPOIL.EDFFLNLBAGP.ANDNOCAKIND)EKMELCINGJA;
		}
		set
		{
			EKMELCINGJA = value;
			KJOIOJOHHDP = ((value != null) ? NPFOBKFPEFD.Damage : NPFOBKFPEFD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JNOABEKPOIL.EDFFLNLBAGP.EJCMFJPIAMB GCIOIBPMONH
	{
		get
		{
			if (KJOIOJOHHDP != NPFOBKFPEFD.BattleAiPreset)
			{
				return null;
			}
			return (JNOABEKPOIL.EDFFLNLBAGP.EJCMFJPIAMB)EKMELCINGJA;
		}
		set
		{
			EKMELCINGJA = value;
			KJOIOJOHHDP = ((value != null) ? NPFOBKFPEFD.BattleAiPreset : NPFOBKFPEFD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JNOABEKPOIL.EDFFLNLBAGP.NFKLMLMJJFO NABBGHPPJLL
	{
		get
		{
			if (KJOIOJOHHDP != NPFOBKFPEFD.LobbyShareCode)
			{
				return null;
			}
			return (JNOABEKPOIL.EDFFLNLBAGP.NFKLMLMJJFO)EKMELCINGJA;
		}
		set
		{
			EKMELCINGJA = value;
			KJOIOJOHHDP = ((value != null) ? NPFOBKFPEFD.LobbyShareCode : NPFOBKFPEFD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ulong> IFFBGMOJJLA => CEDMCLBOINE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NPFOBKFPEFD PAOJIOPELKJ => KJOIOJOHHDP;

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
				BPGODFHABBN = (MFDBHLIPJOC.NODFENBGMMJ)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				EIJHCFIFEOE = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
			{
				JNOABEKPOIL.EDFFLNLBAGP.DHPLKDLAMBB dHPLKDLAMBB = new JNOABEKPOIL.EDFFLNLBAGP.DHPLKDLAMBB();
				if (KJOIOJOHHDP == NPFOBKFPEFD.Lottyery)
				{
					dHPLKDLAMBB.MergeFrom(MNJLHPAKGJE);
				}
				NJLELAOLJLP.ReadMessage(dHPLKDLAMBB);
				MNJLHPAKGJE = dHPLKDLAMBB;
				break;
			}
			case 34u:
			{
				JNOABEKPOIL.EDFFLNLBAGP.JPALLDJFNJC jPALLDJFNJC = new JNOABEKPOIL.EDFFLNLBAGP.JPALLDJFNJC();
				if (KJOIOJOHHDP == NPFOBKFPEFD.Formation)
				{
					jPALLDJFNJC.MergeFrom(OMKMEFEFCGA);
				}
				NJLELAOLJLP.ReadMessage(jPALLDJFNJC);
				OMKMEFEFCGA = jPALLDJFNJC;
				break;
			}
			case 42u:
			{
				JNOABEKPOIL.EDFFLNLBAGP.ANDNOCAKIND aNDNOCAKIND = new JNOABEKPOIL.EDFFLNLBAGP.ANDNOCAKIND();
				if (KJOIOJOHHDP == NPFOBKFPEFD.Damage)
				{
					aNDNOCAKIND.MergeFrom(DOIKNOJGGDL);
				}
				NJLELAOLJLP.ReadMessage(aNDNOCAKIND);
				DOIKNOJGGDL = aNDNOCAKIND;
				break;
			}
			case 50u:
			{
				JNOABEKPOIL.EDFFLNLBAGP.EJCMFJPIAMB eJCMFJPIAMB = new JNOABEKPOIL.EDFFLNLBAGP.EJCMFJPIAMB();
				if (KJOIOJOHHDP == NPFOBKFPEFD.BattleAiPreset)
				{
					eJCMFJPIAMB.MergeFrom(GCIOIBPMONH);
				}
				NJLELAOLJLP.ReadMessage(eJCMFJPIAMB);
				GCIOIBPMONH = eJCMFJPIAMB;
				break;
			}
			case 58u:
			{
				JNOABEKPOIL.EDFFLNLBAGP.NFKLMLMJJFO nFKLMLMJJFO = new JNOABEKPOIL.EDFFLNLBAGP.NFKLMLMJJFO();
				if (KJOIOJOHHDP == NPFOBKFPEFD.LobbyShareCode)
				{
					nFKLMLMJJFO.MergeFrom(NABBGHPPJLL);
				}
				NJLELAOLJLP.ReadMessage(nFKLMLMJJFO);
				NABBGHPPJLL = nFKLMLMJJFO;
				break;
			}
			case 64u:
			case 66u:
				CEDMCLBOINE.AddEntriesFrom(ref NJLELAOLJLP, DJGNNJDFMDI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NHIHKBMJMMG Clone()
	{
		return new NHIHKBMJMMG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NHIHKBMJMMG(NHIHKBMJMMG FAGMGGJEEDO)
		: this()
	{
		OKMFAJBFKCJ = FAGMGGJEEDO.OKMFAJBFKCJ;
		POPDACDONAC = FAGMGGJEEDO.POPDACDONAC;
		CEDMCLBOINE = FAGMGGJEEDO.CEDMCLBOINE.Clone();
		switch (FAGMGGJEEDO.PAOJIOPELKJ)
		{
		case NPFOBKFPEFD.Lottyery:
			MNJLHPAKGJE = FAGMGGJEEDO.MNJLHPAKGJE.Clone();
			break;
		case NPFOBKFPEFD.Formation:
			OMKMEFEFCGA = FAGMGGJEEDO.OMKMEFEFCGA.Clone();
			break;
		case NPFOBKFPEFD.Damage:
			DOIKNOJGGDL = FAGMGGJEEDO.DOIKNOJGGDL.Clone();
			break;
		case NPFOBKFPEFD.BattleAiPreset:
			GCIOIBPMONH = FAGMGGJEEDO.GCIOIBPMONH.Clone();
			break;
		case NPFOBKFPEFD.LobbyShareCode:
			NABBGHPPJLL = FAGMGGJEEDO.NABBGHPPJLL.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BPGODFHABBN != MFDBHLIPJOC.NODFENBGMMJ.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)BPGODFHABBN);
		}
		if (EIJHCFIFEOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EIJHCFIFEOE);
		}
		if (KJOIOJOHHDP == NPFOBKFPEFD.Lottyery)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MNJLHPAKGJE);
		}
		if (KJOIOJOHHDP == NPFOBKFPEFD.Formation)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(OMKMEFEFCGA);
		}
		if (KJOIOJOHHDP == NPFOBKFPEFD.Damage)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(DOIKNOJGGDL);
		}
		if (KJOIOJOHHDP == NPFOBKFPEFD.BattleAiPreset)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(GCIOIBPMONH);
		}
		if (KJOIOJOHHDP == NPFOBKFPEFD.LobbyShareCode)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(NABBGHPPJLL);
		}
		CEDMCLBOINE.WriteTo(ref PIDKCNDGKEF, DJGNNJDFMDI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NHIHKBMJMMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BPGODFHABBN != MFDBHLIPJOC.NODFENBGMMJ.None)
		{
			BPGODFHABBN = FAGMGGJEEDO.BPGODFHABBN;
		}
		if (FAGMGGJEEDO.EIJHCFIFEOE != 0)
		{
			EIJHCFIFEOE = FAGMGGJEEDO.EIJHCFIFEOE;
		}
		CEDMCLBOINE.Add(FAGMGGJEEDO.CEDMCLBOINE);
		switch (FAGMGGJEEDO.PAOJIOPELKJ)
		{
		case NPFOBKFPEFD.Lottyery:
			if (MNJLHPAKGJE == null)
			{
				MNJLHPAKGJE = new JNOABEKPOIL.EDFFLNLBAGP.DHPLKDLAMBB();
			}
			MNJLHPAKGJE.MergeFrom(FAGMGGJEEDO.MNJLHPAKGJE);
			break;
		case NPFOBKFPEFD.Formation:
			if (OMKMEFEFCGA == null)
			{
				OMKMEFEFCGA = new JNOABEKPOIL.EDFFLNLBAGP.JPALLDJFNJC();
			}
			OMKMEFEFCGA.MergeFrom(FAGMGGJEEDO.OMKMEFEFCGA);
			break;
		case NPFOBKFPEFD.Damage:
			if (DOIKNOJGGDL == null)
			{
				DOIKNOJGGDL = new JNOABEKPOIL.EDFFLNLBAGP.ANDNOCAKIND();
			}
			DOIKNOJGGDL.MergeFrom(FAGMGGJEEDO.DOIKNOJGGDL);
			break;
		case NPFOBKFPEFD.BattleAiPreset:
			if (GCIOIBPMONH == null)
			{
				GCIOIBPMONH = new JNOABEKPOIL.EDFFLNLBAGP.EJCMFJPIAMB();
			}
			GCIOIBPMONH.MergeFrom(FAGMGGJEEDO.GCIOIBPMONH);
			break;
		case NPFOBKFPEFD.LobbyShareCode:
			if (NABBGHPPJLL == null)
			{
				NABBGHPPJLL = new JNOABEKPOIL.EDFFLNLBAGP.NFKLMLMJJFO();
			}
			NABBGHPPJLL.MergeFrom(FAGMGGJEEDO.NABBGHPPJLL);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BPGODFHABBN != MFDBHLIPJOC.NODFENBGMMJ.None)
		{
			num ^= BPGODFHABBN.GetHashCode();
		}
		if (EIJHCFIFEOE != 0)
		{
			num ^= EIJHCFIFEOE.GetHashCode();
		}
		if (KJOIOJOHHDP == NPFOBKFPEFD.Lottyery)
		{
			num ^= MNJLHPAKGJE.GetHashCode();
		}
		if (KJOIOJOHHDP == NPFOBKFPEFD.Formation)
		{
			num ^= OMKMEFEFCGA.GetHashCode();
		}
		if (KJOIOJOHHDP == NPFOBKFPEFD.Damage)
		{
			num ^= DOIKNOJGGDL.GetHashCode();
		}
		if (KJOIOJOHHDP == NPFOBKFPEFD.BattleAiPreset)
		{
			num ^= GCIOIBPMONH.GetHashCode();
		}
		if (KJOIOJOHHDP == NPFOBKFPEFD.LobbyShareCode)
		{
			num ^= NABBGHPPJLL.GetHashCode();
		}
		num ^= CEDMCLBOINE.GetHashCode();
		num ^= (int)KJOIOJOHHDP;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BPGODFHABBN != MFDBHLIPJOC.NODFENBGMMJ.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BPGODFHABBN);
		}
		if (EIJHCFIFEOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EIJHCFIFEOE);
		}
		if (KJOIOJOHHDP == NPFOBKFPEFD.Lottyery)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MNJLHPAKGJE);
		}
		if (KJOIOJOHHDP == NPFOBKFPEFD.Formation)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMKMEFEFCGA);
		}
		if (KJOIOJOHHDP == NPFOBKFPEFD.Damage)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DOIKNOJGGDL);
		}
		if (KJOIOJOHHDP == NPFOBKFPEFD.BattleAiPreset)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GCIOIBPMONH);
		}
		if (KJOIOJOHHDP == NPFOBKFPEFD.LobbyShareCode)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NABBGHPPJLL);
		}
		num += CEDMCLBOINE.CalculateSize(DJGNNJDFMDI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NHIHKBMJMMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BPGODFHABBN != FAGMGGJEEDO.BPGODFHABBN)
		{
			return false;
		}
		if (EIJHCFIFEOE != FAGMGGJEEDO.EIJHCFIFEOE)
		{
			return false;
		}
		if (!object.Equals(MNJLHPAKGJE, FAGMGGJEEDO.MNJLHPAKGJE))
		{
			return false;
		}
		if (!object.Equals(OMKMEFEFCGA, FAGMGGJEEDO.OMKMEFEFCGA))
		{
			return false;
		}
		if (!object.Equals(DOIKNOJGGDL, FAGMGGJEEDO.DOIKNOJGGDL))
		{
			return false;
		}
		if (!object.Equals(GCIOIBPMONH, FAGMGGJEEDO.GCIOIBPMONH))
		{
			return false;
		}
		if (!object.Equals(NABBGHPPJLL, FAGMGGJEEDO.NABBGHPPJLL))
		{
			return false;
		}
		if (!CEDMCLBOINE.Equals(FAGMGGJEEDO.CEDMCLBOINE))
		{
			return false;
		}
		if (PAOJIOPELKJ != FAGMGGJEEDO.PAOJIOPELKJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 11725u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void DJCJNMBNNCF()
	{
		KJOIOJOHHDP = NPFOBKFPEFD.None;
		EKMELCINGJA = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NHIHKBMJMMG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NHIHKBMJMMG()
	{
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
}
