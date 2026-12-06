using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class OGKCJKMAHPC : IMessage<OGKCJKMAHPC>, IMessage, IEquatable<OGKCJKMAHPC>, IDeepCloneable<OGKCJKMAHPC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<OGKCJKMAHPC> MMNJJHHIGGP = new MessageParser<OGKCJKMAHPC>(() => new OGKCJKMAHPC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HOPGIKOGNPH = 1;

	private GBBOLNIDJAI CJBCGDPLJLH;

	public const int GNAMKEAONJB = 2;

	private static readonly FieldCodec<FCBHHGEEJFJ> IKKBFFGFIGG = FieldCodec.ForMessage(18u, FCBHHGEEJFJ.IDHIIDONIOL);

	private readonly RepeatedField<FCBHHGEEJFJ> MONHMOIOGDO = new RepeatedField<FCBHHGEEJFJ>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OGKCJKMAHPC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => TutorialReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBBOLNIDJAI CFFHPHLMJFF
	{
		get
		{
			return CJBCGDPLJLH;
		}
		set
		{
			CJBCGDPLJLH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FCBHHGEEJFJ> KENLKAIOJGP => MONHMOIOGDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OGKCJKMAHPC Clone()
	{
		return new OGKCJKMAHPC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OGKCJKMAHPC()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CJBCGDPLJLH != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(CFFHPHLMJFF);
		}
		MONHMOIOGDO.WriteTo(ref PIDKCNDGKEF, IKKBFFGFIGG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CJBCGDPLJLH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CFFHPHLMJFF);
		}
		num += MONHMOIOGDO.CalculateSize(IKKBFFGFIGG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CJBCGDPLJLH != null)
		{
			num ^= CFFHPHLMJFF.GetHashCode();
		}
		num ^= MONHMOIOGDO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OGKCJKMAHPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CJBCGDPLJLH != null)
		{
			if (CJBCGDPLJLH == null)
			{
				CFFHPHLMJFF = new GBBOLNIDJAI();
			}
			CFFHPHLMJFF.MergeFrom(FAGMGGJEEDO.CFFHPHLMJFF);
		}
		MONHMOIOGDO.Add(FAGMGGJEEDO.MONHMOIOGDO);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OGKCJKMAHPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(CFFHPHLMJFF, FAGMGGJEEDO.CFFHPHLMJFF))
		{
			return false;
		}
		if (!MONHMOIOGDO.Equals(FAGMGGJEEDO.MONHMOIOGDO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 11401u;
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
			case 10u:
				if (CJBCGDPLJLH == null)
				{
					CFFHPHLMJFF = new GBBOLNIDJAI();
				}
				NJLELAOLJLP.ReadMessage(CFFHPHLMJFF);
				break;
			case 18u:
				MONHMOIOGDO.AddEntriesFrom(ref NJLELAOLJLP, IKKBFFGFIGG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OGKCJKMAHPC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OGKCJKMAHPC(OGKCJKMAHPC FAGMGGJEEDO)
		: this()
	{
		CJBCGDPLJLH = ((FAGMGGJEEDO.CJBCGDPLJLH != null) ? FAGMGGJEEDO.CJBCGDPLJLH.Clone() : null);
		MONHMOIOGDO = FAGMGGJEEDO.MONHMOIOGDO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
