using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IPMMNPOKGND : IMessage<IPMMNPOKGND>, IMessage, IEquatable<IPMMNPOKGND>, IDeepCloneable<IPMMNPOKGND>, IBufferMessage
{
	private static readonly MessageParser<IPMMNPOKGND> MMNJJHHIGGP = new MessageParser<IPMMNPOKGND>(() => new IPMMNPOKGND());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OHDLDDKACKN = 1;

	private KMJAGLPFFLH OHEKKFEFIIN;

	public const int PAIMCPPOHAI = 2;

	private ulong BCMPLBCHPBF;

	public const int AIPFHAADEGO = 3;

	private string LDDHMCCCLFF = "";

	public const int AELJLAJBEGI = 4;

	private LIHOAHAFLIP LKHCCGOPBPI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IPMMNPOKGND> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StoreReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KMJAGLPFFLH KMJFHKHIHJC
	{
		get
		{
			return OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
		}
	}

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string JHBBDHCGLNE
	{
		get
		{
			return LDDHMCCCLFF;
		}
		set
		{
			LDDHMCCCLFF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public LIHOAHAFLIP FBFOCLINDNN
	{
		get
		{
			return LKHCCGOPBPI;
		}
		set
		{
			LKHCCGOPBPI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPMMNPOKGND);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IPMMNPOKGND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KMJFHKHIHJC != KMJAGLPFFLH.SendSuccess)
		{
			KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		if (FAGMGGJEEDO.JHBBDHCGLNE.Length != 0)
		{
			JHBBDHCGLNE = FAGMGGJEEDO.JHBBDHCGLNE;
		}
		if (FAGMGGJEEDO.LKHCCGOPBPI != null)
		{
			if (LKHCCGOPBPI == null)
			{
				FBFOCLINDNN = new LIHOAHAFLIP();
			}
			FBFOCLINDNN.MergeFrom(FAGMGGJEEDO.FBFOCLINDNN);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IPMMNPOKGND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (JHBBDHCGLNE != FAGMGGJEEDO.JHBBDHCGLNE)
		{
			return false;
		}
		if (!object.Equals(FBFOCLINDNN, FAGMGGJEEDO.FBFOCLINDNN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KMJFHKHIHJC != KMJAGLPFFLH.SendSuccess)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)KMJFHKHIHJC);
		}
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (JHBBDHCGLNE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JHBBDHCGLNE);
		}
		if (LKHCCGOPBPI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FBFOCLINDNN);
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
				KMJFHKHIHJC = (KMJAGLPFFLH)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 26u:
				JHBBDHCGLNE = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				if (LKHCCGOPBPI == null)
				{
					FBFOCLINDNN = new LIHOAHAFLIP();
				}
				NJLELAOLJLP.ReadMessage(FBFOCLINDNN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KMJFHKHIHJC != KMJAGLPFFLH.SendSuccess)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (JHBBDHCGLNE.Length != 0)
		{
			num ^= JHBBDHCGLNE.GetHashCode();
		}
		if (LKHCCGOPBPI != null)
		{
			num ^= FBFOCLINDNN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KMJFHKHIHJC != KMJAGLPFFLH.SendSuccess)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)KMJFHKHIHJC);
		}
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (JHBBDHCGLNE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(JHBBDHCGLNE);
		}
		if (LKHCCGOPBPI != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(FBFOCLINDNN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IPMMNPOKGND Clone()
	{
		return new IPMMNPOKGND(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IPMMNPOKGND(IPMMNPOKGND FAGMGGJEEDO)
		: this()
	{
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		LDDHMCCCLFF = FAGMGGJEEDO.LDDHMCCCLFF;
		LKHCCGOPBPI = ((FAGMGGJEEDO.LKHCCGOPBPI != null) ? FAGMGGJEEDO.LKHCCGOPBPI.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IPMMNPOKGND()
	{
	}
}
