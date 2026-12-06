using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KMEGEGMGDGG : IMessage<KMEGEGMGDGG>, IMessage, IEquatable<KMEGEGMGDGG>, IDeepCloneable<KMEGEGMGDGG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KMEGEGMGDGG> MMNJJHHIGGP = new MessageParser<KMEGEGMGDGG>(() => new KMEGEGMGDGG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int LOIKNKPJAOG = 2;

	private uint ABHPEBNHPBM;

	public const int POBINJGNKPC = 3;

	private string EFLEIHGJPCA = "";

	public const int GIGLBJFFIFL = 4;

	private JKAOKOBIJJN PDBDKIBFINM;

	public const int NOBJGGHELFA = 5;

	private PIMOMFDLNMO JGNGIEGBOBL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KMEGEGMGDGG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChatRoomReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DLAFENEMMBH
	{
		get
		{
			return ABHPEBNHPBM;
		}
		set
		{
			ABHPEBNHPBM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string FDGEILFLDCM
	{
		get
		{
			return EFLEIHGJPCA;
		}
		set
		{
			EFLEIHGJPCA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JKAOKOBIJJN KBLEFAKPPFE
	{
		get
		{
			return PDBDKIBFINM;
		}
		set
		{
			PDBDKIBFINM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PIMOMFDLNMO OIILDDECAEB
	{
		get
		{
			return JGNGIEGBOBL;
		}
		set
		{
			JGNGIEGBOBL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KMEGEGMGDGG()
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KMEGEGMGDGG Clone()
	{
		return new KMEGEGMGDGG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
		if (DLAFENEMMBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLAFENEMMBH);
		}
		if (FDGEILFLDCM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FDGEILFLDCM);
		}
		if (PDBDKIBFINM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KBLEFAKPPFE);
		}
		if (JGNGIEGBOBL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OIILDDECAEB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KMEGEGMGDGG);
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				DLAFENEMMBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				FDGEILFLDCM = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				if (PDBDKIBFINM == null)
				{
					KBLEFAKPPFE = new JKAOKOBIJJN();
				}
				NJLELAOLJLP.ReadMessage(KBLEFAKPPFE);
				break;
			case 42u:
				if (JGNGIEGBOBL == null)
				{
					OIILDDECAEB = new PIMOMFDLNMO();
				}
				NJLELAOLJLP.ReadMessage(OIILDDECAEB);
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 11700u;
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
		if (DLAFENEMMBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DLAFENEMMBH);
		}
		if (FDGEILFLDCM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(FDGEILFLDCM);
		}
		if (PDBDKIBFINM != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(KBLEFAKPPFE);
		}
		if (JGNGIEGBOBL != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(OIILDDECAEB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KMEGEGMGDGG FAGMGGJEEDO)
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
		if (DLAFENEMMBH != FAGMGGJEEDO.DLAFENEMMBH)
		{
			return false;
		}
		if (FDGEILFLDCM != FAGMGGJEEDO.FDGEILFLDCM)
		{
			return false;
		}
		if (!object.Equals(KBLEFAKPPFE, FAGMGGJEEDO.KBLEFAKPPFE))
		{
			return false;
		}
		if (!object.Equals(OIILDDECAEB, FAGMGGJEEDO.OIILDDECAEB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KMEGEGMGDGG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		if (FAGMGGJEEDO.DLAFENEMMBH != 0)
		{
			DLAFENEMMBH = FAGMGGJEEDO.DLAFENEMMBH;
		}
		if (FAGMGGJEEDO.FDGEILFLDCM.Length != 0)
		{
			FDGEILFLDCM = FAGMGGJEEDO.FDGEILFLDCM;
		}
		if (FAGMGGJEEDO.PDBDKIBFINM != null)
		{
			if (PDBDKIBFINM == null)
			{
				KBLEFAKPPFE = new JKAOKOBIJJN();
			}
			KBLEFAKPPFE.MergeFrom(FAGMGGJEEDO.KBLEFAKPPFE);
		}
		if (FAGMGGJEEDO.JGNGIEGBOBL != null)
		{
			if (JGNGIEGBOBL == null)
			{
				OIILDDECAEB = new PIMOMFDLNMO();
			}
			OIILDDECAEB.MergeFrom(FAGMGGJEEDO.OIILDDECAEB);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (DLAFENEMMBH != 0)
		{
			num ^= DLAFENEMMBH.GetHashCode();
		}
		if (FDGEILFLDCM.Length != 0)
		{
			num ^= FDGEILFLDCM.GetHashCode();
		}
		if (PDBDKIBFINM != null)
		{
			num ^= KBLEFAKPPFE.GetHashCode();
		}
		if (JGNGIEGBOBL != null)
		{
			num ^= OIILDDECAEB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KMEGEGMGDGG(KMEGEGMGDGG FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		ABHPEBNHPBM = FAGMGGJEEDO.ABHPEBNHPBM;
		EFLEIHGJPCA = FAGMGGJEEDO.EFLEIHGJPCA;
		PDBDKIBFINM = ((FAGMGGJEEDO.PDBDKIBFINM != null) ? FAGMGGJEEDO.PDBDKIBFINM.Clone() : null);
		JGNGIEGBOBL = ((FAGMGGJEEDO.JGNGIEGBOBL != null) ? FAGMGGJEEDO.JGNGIEGBOBL.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
