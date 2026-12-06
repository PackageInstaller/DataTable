using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NIDHBBMKEJN : IMessage<NIDHBBMKEJN>, IMessage, IEquatable<NIDHBBMKEJN>, IDeepCloneable<NIDHBBMKEJN>, IBufferMessage
{
	private static readonly MessageParser<NIDHBBMKEJN> MMNJJHHIGGP = new MessageParser<NIDHBBMKEJN>(() => new NIDHBBMKEJN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NBEDJHGLICA = 1;

	private ONGHHHAJHKC AKMCAOAKOPC;

	public const int GFJNMDLMBIC = 2;

	private bool BLDFNLEAPAK;

	public const int CCEBEPDAEJE = 3;

	private int HPEJMLMBCNF;

	public const int JJCDCEBLGPD = 4;

	private bool AAGKGPLNFFP;

	public const int BBKAJBPCKDD = 5;

	private bool OIEFOGDPFIK;

	public const int EHJPNHBEBHO = 6;

	private bool GDHLAGKHBAE;

	public const int JCJMFEGHEDH = 7;

	private int BAAPMGGGNNG;

	public const int PLKBCHNLBAL = 8;

	private long GDCDJKBBBPH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NIDHBBMKEJN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ONGHHHAJHKC DLKHDPHKFON
	{
		get
		{
			return AKMCAOAKOPC;
		}
		set
		{
			AKMCAOAKOPC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LADOMFNPHAO
	{
		get
		{
			return BLDFNLEAPAK;
		}
		set
		{
			BLDFNLEAPAK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int AKDAELLJHIL
	{
		get
		{
			return HPEJMLMBCNF;
		}
		set
		{
			HPEJMLMBCNF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool FBEJFMBNKBG
	{
		get
		{
			return AAGKGPLNFFP;
		}
		set
		{
			AAGKGPLNFFP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PAMKBHJJGDA
	{
		get
		{
			return OIEFOGDPFIK;
		}
		set
		{
			OIEFOGDPFIK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool NFPCBJLKFBL
	{
		get
		{
			return GDHLAGKHBAE;
		}
		set
		{
			GDHLAGKHBAE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int OEPMDDMGIJI
	{
		get
		{
			return BAAPMGGGNNG;
		}
		set
		{
			BAAPMGGGNNG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CBFABECHKAD
	{
		get
		{
			return GDCDJKBBBPH;
		}
		set
		{
			GDCDJKBBBPH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
				if (AKMCAOAKOPC == null)
				{
					DLKHDPHKFON = new ONGHHHAJHKC();
				}
				NJLELAOLJLP.ReadMessage(DLKHDPHKFON);
				break;
			case 16u:
				LADOMFNPHAO = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				AKDAELLJHIL = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				FBEJFMBNKBG = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				PAMKBHJJGDA = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				NFPCBJLKFBL = NJLELAOLJLP.ReadBool();
				break;
			case 56u:
				OEPMDDMGIJI = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				CBFABECHKAD = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NIDHBBMKEJN Clone()
	{
		return new NIDHBBMKEJN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NIDHBBMKEJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.AKMCAOAKOPC != null)
		{
			if (AKMCAOAKOPC == null)
			{
				DLKHDPHKFON = new ONGHHHAJHKC();
			}
			DLKHDPHKFON.MergeFrom(FAGMGGJEEDO.DLKHDPHKFON);
		}
		if (FAGMGGJEEDO.LADOMFNPHAO)
		{
			LADOMFNPHAO = FAGMGGJEEDO.LADOMFNPHAO;
		}
		if (FAGMGGJEEDO.AKDAELLJHIL != 0)
		{
			AKDAELLJHIL = FAGMGGJEEDO.AKDAELLJHIL;
		}
		if (FAGMGGJEEDO.FBEJFMBNKBG)
		{
			FBEJFMBNKBG = FAGMGGJEEDO.FBEJFMBNKBG;
		}
		if (FAGMGGJEEDO.PAMKBHJJGDA)
		{
			PAMKBHJJGDA = FAGMGGJEEDO.PAMKBHJJGDA;
		}
		if (FAGMGGJEEDO.NFPCBJLKFBL)
		{
			NFPCBJLKFBL = FAGMGGJEEDO.NFPCBJLKFBL;
		}
		if (FAGMGGJEEDO.OEPMDDMGIJI != 0)
		{
			OEPMDDMGIJI = FAGMGGJEEDO.OEPMDDMGIJI;
		}
		if (FAGMGGJEEDO.CBFABECHKAD != 0L)
		{
			CBFABECHKAD = FAGMGGJEEDO.CBFABECHKAD;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (AKMCAOAKOPC != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(DLKHDPHKFON);
		}
		if (LADOMFNPHAO)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(LADOMFNPHAO);
		}
		if (AKDAELLJHIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(AKDAELLJHIL);
		}
		if (FBEJFMBNKBG)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(FBEJFMBNKBG);
		}
		if (PAMKBHJJGDA)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(PAMKBHJJGDA);
		}
		if (NFPCBJLKFBL)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(NFPCBJLKFBL);
		}
		if (OEPMDDMGIJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(OEPMDDMGIJI);
		}
		if (CBFABECHKAD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt64(CBFABECHKAD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NIDHBBMKEJN()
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NIDHBBMKEJN(NIDHBBMKEJN FAGMGGJEEDO)
		: this()
	{
		AKMCAOAKOPC = ((FAGMGGJEEDO.AKMCAOAKOPC != null) ? FAGMGGJEEDO.AKMCAOAKOPC.Clone() : null);
		BLDFNLEAPAK = FAGMGGJEEDO.BLDFNLEAPAK;
		HPEJMLMBCNF = FAGMGGJEEDO.HPEJMLMBCNF;
		AAGKGPLNFFP = FAGMGGJEEDO.AAGKGPLNFFP;
		OIEFOGDPFIK = FAGMGGJEEDO.OIEFOGDPFIK;
		GDHLAGKHBAE = FAGMGGJEEDO.GDHLAGKHBAE;
		BAAPMGGGNNG = FAGMGGJEEDO.BAAPMGGGNNG;
		GDCDJKBBBPH = FAGMGGJEEDO.GDCDJKBBBPH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NIDHBBMKEJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(DLKHDPHKFON, FAGMGGJEEDO.DLKHDPHKFON))
		{
			return false;
		}
		if (LADOMFNPHAO != FAGMGGJEEDO.LADOMFNPHAO)
		{
			return false;
		}
		if (AKDAELLJHIL != FAGMGGJEEDO.AKDAELLJHIL)
		{
			return false;
		}
		if (FBEJFMBNKBG != FAGMGGJEEDO.FBEJFMBNKBG)
		{
			return false;
		}
		if (PAMKBHJJGDA != FAGMGGJEEDO.PAMKBHJJGDA)
		{
			return false;
		}
		if (NFPCBJLKFBL != FAGMGGJEEDO.NFPCBJLKFBL)
		{
			return false;
		}
		if (OEPMDDMGIJI != FAGMGGJEEDO.OEPMDDMGIJI)
		{
			return false;
		}
		if (CBFABECHKAD != FAGMGGJEEDO.CBFABECHKAD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NIDHBBMKEJN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (AKMCAOAKOPC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DLKHDPHKFON);
		}
		if (LADOMFNPHAO)
		{
			num += 2;
		}
		if (AKDAELLJHIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AKDAELLJHIL);
		}
		if (FBEJFMBNKBG)
		{
			num += 2;
		}
		if (PAMKBHJJGDA)
		{
			num += 2;
		}
		if (NFPCBJLKFBL)
		{
			num += 2;
		}
		if (OEPMDDMGIJI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OEPMDDMGIJI);
		}
		if (CBFABECHKAD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CBFABECHKAD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AKMCAOAKOPC != null)
		{
			num ^= DLKHDPHKFON.GetHashCode();
		}
		if (LADOMFNPHAO)
		{
			num ^= LADOMFNPHAO.GetHashCode();
		}
		if (AKDAELLJHIL != 0)
		{
			num ^= AKDAELLJHIL.GetHashCode();
		}
		if (FBEJFMBNKBG)
		{
			num ^= FBEJFMBNKBG.GetHashCode();
		}
		if (PAMKBHJJGDA)
		{
			num ^= PAMKBHJJGDA.GetHashCode();
		}
		if (NFPCBJLKFBL)
		{
			num ^= NFPCBJLKFBL.GetHashCode();
		}
		if (OEPMDDMGIJI != 0)
		{
			num ^= OEPMDDMGIJI.GetHashCode();
		}
		if (CBFABECHKAD != 0L)
		{
			num ^= CBFABECHKAD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
