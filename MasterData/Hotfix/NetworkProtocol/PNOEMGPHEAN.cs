using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PNOEMGPHEAN : IMessage<PNOEMGPHEAN>, IMessage, IEquatable<PNOEMGPHEAN>, IDeepCloneable<PNOEMGPHEAN>, IBufferMessage
{
	private static readonly MessageParser<PNOEMGPHEAN> MMNJJHHIGGP = new MessageParser<PNOEMGPHEAN>(() => new PNOEMGPHEAN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HFMOJEEKDNC = 1;

	private int MJODKFCBKAG;

	public const int JJBBIOJPBBK = 2;

	private int OPDHKOFNCHP;

	public const int NBKMHPJBLOF = 3;

	private ulong PLCOAIDPKGI;

	public const int IMIHBBMGFDP = 4;

	private int KCAAOILAMIL;

	public const int BODGJMDLDDB = 5;

	private bool JHBKCODGBGM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PNOEMGPHEAN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LNNLCJNMLAG.AJBGJDMNCDO.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ODOFLNLEEJO
	{
		get
		{
			return MJODKFCBKAG;
		}
		set
		{
			MJODKFCBKAG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CKANBPFNOLO
	{
		get
		{
			return OPDHKOFNCHP;
		}
		set
		{
			OPDHKOFNCHP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong GKEKLBEPFOE
	{
		get
		{
			return PLCOAIDPKGI;
		}
		set
		{
			PLCOAIDPKGI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HIKHCJAHPLN
	{
		get
		{
			return KCAAOILAMIL;
		}
		set
		{
			KCAAOILAMIL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool EDPMNHMFJKE
	{
		get
		{
			return JHBKCODGBGM;
		}
		set
		{
			JHBKCODGBGM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ODOFLNLEEJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ODOFLNLEEJO);
		}
		if (CKANBPFNOLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CKANBPFNOLO);
		}
		if (GKEKLBEPFOE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GKEKLBEPFOE);
		}
		if (HIKHCJAHPLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HIKHCJAHPLN);
		}
		if (EDPMNHMFJKE)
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
				ODOFLNLEEJO = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				CKANBPFNOLO = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				GKEKLBEPFOE = NJLELAOLJLP.ReadUInt64();
				break;
			case 32u:
				HIKHCJAHPLN = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				EDPMNHMFJKE = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PNOEMGPHEAN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PNOEMGPHEAN(PNOEMGPHEAN FAGMGGJEEDO)
		: this()
	{
		MJODKFCBKAG = FAGMGGJEEDO.MJODKFCBKAG;
		OPDHKOFNCHP = FAGMGGJEEDO.OPDHKOFNCHP;
		PLCOAIDPKGI = FAGMGGJEEDO.PLCOAIDPKGI;
		KCAAOILAMIL = FAGMGGJEEDO.KCAAOILAMIL;
		JHBKCODGBGM = FAGMGGJEEDO.JHBKCODGBGM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PNOEMGPHEAN Clone()
	{
		return new PNOEMGPHEAN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PNOEMGPHEAN()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ODOFLNLEEJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(ODOFLNLEEJO);
		}
		if (CKANBPFNOLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(CKANBPFNOLO);
		}
		if (GKEKLBEPFOE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt64(GKEKLBEPFOE);
		}
		if (HIKHCJAHPLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(HIKHCJAHPLN);
		}
		if (EDPMNHMFJKE)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(EDPMNHMFJKE);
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
		if (ODOFLNLEEJO != 0)
		{
			num ^= ODOFLNLEEJO.GetHashCode();
		}
		if (CKANBPFNOLO != 0)
		{
			num ^= CKANBPFNOLO.GetHashCode();
		}
		if (GKEKLBEPFOE != 0L)
		{
			num ^= GKEKLBEPFOE.GetHashCode();
		}
		if (HIKHCJAHPLN != 0)
		{
			num ^= HIKHCJAHPLN.GetHashCode();
		}
		if (EDPMNHMFJKE)
		{
			num ^= EDPMNHMFJKE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PNOEMGPHEAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ODOFLNLEEJO != 0)
			{
				ODOFLNLEEJO = FAGMGGJEEDO.ODOFLNLEEJO;
			}
			if (FAGMGGJEEDO.CKANBPFNOLO != 0)
			{
				CKANBPFNOLO = FAGMGGJEEDO.CKANBPFNOLO;
			}
			if (FAGMGGJEEDO.GKEKLBEPFOE != 0L)
			{
				GKEKLBEPFOE = FAGMGGJEEDO.GKEKLBEPFOE;
			}
			if (FAGMGGJEEDO.HIKHCJAHPLN != 0)
			{
				HIKHCJAHPLN = FAGMGGJEEDO.HIKHCJAHPLN;
			}
			if (FAGMGGJEEDO.EDPMNHMFJKE)
			{
				EDPMNHMFJKE = FAGMGGJEEDO.EDPMNHMFJKE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PNOEMGPHEAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ODOFLNLEEJO != FAGMGGJEEDO.ODOFLNLEEJO)
		{
			return false;
		}
		if (CKANBPFNOLO != FAGMGGJEEDO.CKANBPFNOLO)
		{
			return false;
		}
		if (GKEKLBEPFOE != FAGMGGJEEDO.GKEKLBEPFOE)
		{
			return false;
		}
		if (HIKHCJAHPLN != FAGMGGJEEDO.HIKHCJAHPLN)
		{
			return false;
		}
		if (EDPMNHMFJKE != FAGMGGJEEDO.EDPMNHMFJKE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
