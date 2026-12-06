using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class OILHFAKNILD : IMessage<OILHFAKNILD>, IMessage, IEquatable<OILHFAKNILD>, IDeepCloneable<OILHFAKNILD>, IBufferMessage, DJNHOCIIBMF
{
	public enum MPBJPHJECCB
	{
		None = 0,
		Lottyery = 2,
		Formation = 3,
		Damage = 4,
		BattleAiPreset = 5,
		LobbyShareCode = 6
	}

	private static readonly MessageParser<OILHFAKNILD> MMNJJHHIGGP = new MessageParser<OILHFAKNILD>(() => new OILHFAKNILD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int JJEBCEHPKGD = 2;

	public const int HINKGPMEOMP = 3;

	public const int MLECFIKKAPI = 4;

	public const int AHKFCPIALFF = 5;

	public const int MHOIPEPKADC = 6;

	private object EKMELCINGJA;

	private MPBJPHJECCB KJOIOJOHHDP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OILHFAKNILD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChatRoomReflection.Descriptor.MessageTypes.get_Item(12);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JNOABEKPOIL.EDFFLNLBAGP.DHPLKDLAMBB MNJLHPAKGJE
	{
		get
		{
			if (KJOIOJOHHDP != MPBJPHJECCB.Lottyery)
			{
				return null;
			}
			return (JNOABEKPOIL.EDFFLNLBAGP.DHPLKDLAMBB)EKMELCINGJA;
		}
		set
		{
			EKMELCINGJA = value;
			KJOIOJOHHDP = ((value != null) ? MPBJPHJECCB.Lottyery : MPBJPHJECCB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JNOABEKPOIL.EDFFLNLBAGP.JPALLDJFNJC OMKMEFEFCGA
	{
		get
		{
			if (KJOIOJOHHDP != MPBJPHJECCB.Formation)
			{
				return null;
			}
			return (JNOABEKPOIL.EDFFLNLBAGP.JPALLDJFNJC)EKMELCINGJA;
		}
		set
		{
			EKMELCINGJA = value;
			KJOIOJOHHDP = ((value != null) ? MPBJPHJECCB.Formation : MPBJPHJECCB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JNOABEKPOIL.EDFFLNLBAGP.ANDNOCAKIND DOIKNOJGGDL
	{
		get
		{
			if (KJOIOJOHHDP != MPBJPHJECCB.Damage)
			{
				return null;
			}
			return (JNOABEKPOIL.EDFFLNLBAGP.ANDNOCAKIND)EKMELCINGJA;
		}
		set
		{
			EKMELCINGJA = value;
			KJOIOJOHHDP = ((value != null) ? MPBJPHJECCB.Damage : MPBJPHJECCB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JNOABEKPOIL.EDFFLNLBAGP.EJCMFJPIAMB GCIOIBPMONH
	{
		get
		{
			if (KJOIOJOHHDP != MPBJPHJECCB.BattleAiPreset)
			{
				return null;
			}
			return (JNOABEKPOIL.EDFFLNLBAGP.EJCMFJPIAMB)EKMELCINGJA;
		}
		set
		{
			EKMELCINGJA = value;
			KJOIOJOHHDP = ((value != null) ? MPBJPHJECCB.BattleAiPreset : MPBJPHJECCB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JNOABEKPOIL.EDFFLNLBAGP.NFKLMLMJJFO NABBGHPPJLL
	{
		get
		{
			if (KJOIOJOHHDP != MPBJPHJECCB.LobbyShareCode)
			{
				return null;
			}
			return (JNOABEKPOIL.EDFFLNLBAGP.NFKLMLMJJFO)EKMELCINGJA;
		}
		set
		{
			EKMELCINGJA = value;
			KJOIOJOHHDP = ((value != null) ? MPBJPHJECCB.LobbyShareCode : MPBJPHJECCB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MPBJPHJECCB PAOJIOPELKJ => KJOIOJOHHDP;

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
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (KJOIOJOHHDP == MPBJPHJECCB.Lottyery)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MNJLHPAKGJE);
		}
		if (KJOIOJOHHDP == MPBJPHJECCB.Formation)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMKMEFEFCGA);
		}
		if (KJOIOJOHHDP == MPBJPHJECCB.Damage)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DOIKNOJGGDL);
		}
		if (KJOIOJOHHDP == MPBJPHJECCB.BattleAiPreset)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GCIOIBPMONH);
		}
		if (KJOIOJOHHDP == MPBJPHJECCB.LobbyShareCode)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NABBGHPPJLL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void DJCJNMBNNCF()
	{
		KJOIOJOHHDP = MPBJPHJECCB.None;
		EKMELCINGJA = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OILHFAKNILD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 11734u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (KJOIOJOHHDP == MPBJPHJECCB.Lottyery)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MNJLHPAKGJE);
		}
		if (KJOIOJOHHDP == MPBJPHJECCB.Formation)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(OMKMEFEFCGA);
		}
		if (KJOIOJOHHDP == MPBJPHJECCB.Damage)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(DOIKNOJGGDL);
		}
		if (KJOIOJOHHDP == MPBJPHJECCB.BattleAiPreset)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(GCIOIBPMONH);
		}
		if (KJOIOJOHHDP == MPBJPHJECCB.LobbyShareCode)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(NABBGHPPJLL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (KJOIOJOHHDP == MPBJPHJECCB.Lottyery)
		{
			num ^= MNJLHPAKGJE.GetHashCode();
		}
		if (KJOIOJOHHDP == MPBJPHJECCB.Formation)
		{
			num ^= OMKMEFEFCGA.GetHashCode();
		}
		if (KJOIOJOHHDP == MPBJPHJECCB.Damage)
		{
			num ^= DOIKNOJGGDL.GetHashCode();
		}
		if (KJOIOJOHHDP == MPBJPHJECCB.BattleAiPreset)
		{
			num ^= GCIOIBPMONH.GetHashCode();
		}
		if (KJOIOJOHHDP == MPBJPHJECCB.LobbyShareCode)
		{
			num ^= NABBGHPPJLL.GetHashCode();
		}
		num ^= (int)KJOIOJOHHDP;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OILHFAKNILD(OILHFAKNILD FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		switch (FAGMGGJEEDO.PAOJIOPELKJ)
		{
		case MPBJPHJECCB.Lottyery:
			MNJLHPAKGJE = FAGMGGJEEDO.MNJLHPAKGJE.Clone();
			break;
		case MPBJPHJECCB.Formation:
			OMKMEFEFCGA = FAGMGGJEEDO.OMKMEFEFCGA.Clone();
			break;
		case MPBJPHJECCB.Damage:
			DOIKNOJGGDL = FAGMGGJEEDO.DOIKNOJGGDL.Clone();
			break;
		case MPBJPHJECCB.BattleAiPreset:
			GCIOIBPMONH = FAGMGGJEEDO.GCIOIBPMONH.Clone();
			break;
		case MPBJPHJECCB.LobbyShareCode:
			NABBGHPPJLL = FAGMGGJEEDO.NABBGHPPJLL.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OILHFAKNILD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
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
		if (PAOJIOPELKJ != FAGMGGJEEDO.PAOJIOPELKJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OILHFAKNILD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		switch (FAGMGGJEEDO.PAOJIOPELKJ)
		{
		case MPBJPHJECCB.Lottyery:
			if (MNJLHPAKGJE == null)
			{
				MNJLHPAKGJE = new JNOABEKPOIL.EDFFLNLBAGP.DHPLKDLAMBB();
			}
			MNJLHPAKGJE.MergeFrom(FAGMGGJEEDO.MNJLHPAKGJE);
			break;
		case MPBJPHJECCB.Formation:
			if (OMKMEFEFCGA == null)
			{
				OMKMEFEFCGA = new JNOABEKPOIL.EDFFLNLBAGP.JPALLDJFNJC();
			}
			OMKMEFEFCGA.MergeFrom(FAGMGGJEEDO.OMKMEFEFCGA);
			break;
		case MPBJPHJECCB.Damage:
			if (DOIKNOJGGDL == null)
			{
				DOIKNOJGGDL = new JNOABEKPOIL.EDFFLNLBAGP.ANDNOCAKIND();
			}
			DOIKNOJGGDL.MergeFrom(FAGMGGJEEDO.DOIKNOJGGDL);
			break;
		case MPBJPHJECCB.BattleAiPreset:
			if (GCIOIBPMONH == null)
			{
				GCIOIBPMONH = new JNOABEKPOIL.EDFFLNLBAGP.EJCMFJPIAMB();
			}
			GCIOIBPMONH.MergeFrom(FAGMGGJEEDO.GCIOIBPMONH);
			break;
		case MPBJPHJECCB.LobbyShareCode:
			if (NABBGHPPJLL == null)
			{
				NABBGHPPJLL = new JNOABEKPOIL.EDFFLNLBAGP.NFKLMLMJJFO();
			}
			NABBGHPPJLL.MergeFrom(FAGMGGJEEDO.NABBGHPPJLL);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OILHFAKNILD()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
			{
				JNOABEKPOIL.EDFFLNLBAGP.DHPLKDLAMBB dHPLKDLAMBB = new JNOABEKPOIL.EDFFLNLBAGP.DHPLKDLAMBB();
				if (KJOIOJOHHDP == MPBJPHJECCB.Lottyery)
				{
					dHPLKDLAMBB.MergeFrom(MNJLHPAKGJE);
				}
				NJLELAOLJLP.ReadMessage(dHPLKDLAMBB);
				MNJLHPAKGJE = dHPLKDLAMBB;
				break;
			}
			case 26u:
			{
				JNOABEKPOIL.EDFFLNLBAGP.JPALLDJFNJC jPALLDJFNJC = new JNOABEKPOIL.EDFFLNLBAGP.JPALLDJFNJC();
				if (KJOIOJOHHDP == MPBJPHJECCB.Formation)
				{
					jPALLDJFNJC.MergeFrom(OMKMEFEFCGA);
				}
				NJLELAOLJLP.ReadMessage(jPALLDJFNJC);
				OMKMEFEFCGA = jPALLDJFNJC;
				break;
			}
			case 34u:
			{
				JNOABEKPOIL.EDFFLNLBAGP.ANDNOCAKIND aNDNOCAKIND = new JNOABEKPOIL.EDFFLNLBAGP.ANDNOCAKIND();
				if (KJOIOJOHHDP == MPBJPHJECCB.Damage)
				{
					aNDNOCAKIND.MergeFrom(DOIKNOJGGDL);
				}
				NJLELAOLJLP.ReadMessage(aNDNOCAKIND);
				DOIKNOJGGDL = aNDNOCAKIND;
				break;
			}
			case 42u:
			{
				JNOABEKPOIL.EDFFLNLBAGP.EJCMFJPIAMB eJCMFJPIAMB = new JNOABEKPOIL.EDFFLNLBAGP.EJCMFJPIAMB();
				if (KJOIOJOHHDP == MPBJPHJECCB.BattleAiPreset)
				{
					eJCMFJPIAMB.MergeFrom(GCIOIBPMONH);
				}
				NJLELAOLJLP.ReadMessage(eJCMFJPIAMB);
				GCIOIBPMONH = eJCMFJPIAMB;
				break;
			}
			case 50u:
			{
				JNOABEKPOIL.EDFFLNLBAGP.NFKLMLMJJFO nFKLMLMJJFO = new JNOABEKPOIL.EDFFLNLBAGP.NFKLMLMJJFO();
				if (KJOIOJOHHDP == MPBJPHJECCB.LobbyShareCode)
				{
					nFKLMLMJJFO.MergeFrom(NABBGHPPJLL);
				}
				NJLELAOLJLP.ReadMessage(nFKLMLMJJFO);
				NABBGHPPJLL = nFKLMLMJJFO;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OILHFAKNILD Clone()
	{
		return new OILHFAKNILD(this);
	}
}
