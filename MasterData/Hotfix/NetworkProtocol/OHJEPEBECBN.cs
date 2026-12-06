using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class OHJEPEBECBN : IMessage<OHJEPEBECBN>, IMessage, IEquatable<OHJEPEBECBN>, IDeepCloneable<OHJEPEBECBN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<OHJEPEBECBN> MMNJJHHIGGP = new MessageParser<OHJEPEBECBN>(() => new OHJEPEBECBN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HGFFDEFEDDD = 1;

	private static readonly FieldCodec<CEAEFDODDFO> OGFPFEGJFPE = FieldCodec.ForMessage(10u, CEAEFDODDFO.IDHIIDONIOL);

	private readonly RepeatedField<CEAEFDODDFO> PCFEEJHLIGO = new RepeatedField<CEAEFDODDFO>();

	public const int NHODKBLNIAB = 2;

	private NNPHAKDKIAH BKIOPCGACNA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OHJEPEBECBN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(113);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CEAEFDODDFO> PJDLMKNBJGL => PCFEEJHLIGO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NNPHAKDKIAH CFAGEAGKLIM
	{
		get
		{
			return BKIOPCGACNA;
		}
		set
		{
			BKIOPCGACNA = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 20056u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OHJEPEBECBN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PCFEEJHLIGO.GetHashCode();
		if (BKIOPCGACNA != null)
		{
			num ^= CFAGEAGKLIM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OHJEPEBECBN(OHJEPEBECBN FAGMGGJEEDO)
		: this()
	{
		PCFEEJHLIGO = FAGMGGJEEDO.PCFEEJHLIGO.Clone();
		BKIOPCGACNA = ((FAGMGGJEEDO.BKIOPCGACNA != null) ? FAGMGGJEEDO.BKIOPCGACNA.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		PCFEEJHLIGO.WriteTo(ref PIDKCNDGKEF, OGFPFEGJFPE);
		if (BKIOPCGACNA != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(CFAGEAGKLIM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OHJEPEBECBN Clone()
	{
		return new OHJEPEBECBN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OHJEPEBECBN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PCFEEJHLIGO.Equals(FAGMGGJEEDO.PCFEEJHLIGO))
		{
			return false;
		}
		if (!object.Equals(CFAGEAGKLIM, FAGMGGJEEDO.CFAGEAGKLIM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += PCFEEJHLIGO.CalculateSize(OGFPFEGJFPE);
		if (BKIOPCGACNA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CFAGEAGKLIM);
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
			case 10u:
				PCFEEJHLIGO.AddEntriesFrom(ref NJLELAOLJLP, OGFPFEGJFPE);
				break;
			case 18u:
				if (BKIOPCGACNA == null)
				{
					CFAGEAGKLIM = new NNPHAKDKIAH();
				}
				NJLELAOLJLP.ReadMessage(CFAGEAGKLIM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OHJEPEBECBN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OHJEPEBECBN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		PCFEEJHLIGO.Add(FAGMGGJEEDO.PCFEEJHLIGO);
		if (FAGMGGJEEDO.BKIOPCGACNA != null)
		{
			if (BKIOPCGACNA == null)
			{
				CFAGEAGKLIM = new NNPHAKDKIAH();
			}
			CFAGEAGKLIM.MergeFrom(FAGMGGJEEDO.CFAGEAGKLIM);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
