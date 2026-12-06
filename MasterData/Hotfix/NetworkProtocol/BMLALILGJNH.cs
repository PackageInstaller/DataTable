using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BMLALILGJNH : IMessage<BMLALILGJNH>, IMessage, IEquatable<BMLALILGJNH>, IDeepCloneable<BMLALILGJNH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BMLALILGJNH> MMNJJHHIGGP = new MessageParser<BMLALILGJNH>(() => new BMLALILGJNH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KLJMNFICAFC = 1;

	private static readonly MapField<uint, DPDENFIDFMB>.Codec JJPNDJHEFPN = new MapField<uint, DPDENFIDFMB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, DPDENFIDFMB.IDHIIDONIOL), 10u);

	private readonly MapField<uint, DPDENFIDFMB> IHPPKGLJOAA = new MapField<uint, DPDENFIDFMB>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BMLALILGJNH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(154);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, DPDENFIDFMB> FELOLLKHBDD => IHPPKGLJOAA;

	public uint KGGCAEPMFHB()
	{
		return 29041u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BMLALILGJNH(BMLALILGJNH FAGMGGJEEDO)
		: this()
	{
		IHPPKGLJOAA = FAGMGGJEEDO.IHPPKGLJOAA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BMLALILGJNH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += IHPPKGLJOAA.CalculateSize(JJPNDJHEFPN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FELOLLKHBDD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IHPPKGLJOAA.WriteTo(ref PIDKCNDGKEF, JJPNDJHEFPN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				IHPPKGLJOAA.AddEntriesFrom(ref NJLELAOLJLP, JJPNDJHEFPN);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BMLALILGJNH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IHPPKGLJOAA.Add(FAGMGGJEEDO.IHPPKGLJOAA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BMLALILGJNH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!FELOLLKHBDD.Equals(FAGMGGJEEDO.FELOLLKHBDD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BMLALILGJNH Clone()
	{
		return new BMLALILGJNH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BMLALILGJNH);
	}
}
