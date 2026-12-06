using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KFMFOKIIMEP : IMessage<KFMFOKIIMEP>, IMessage, IEquatable<KFMFOKIIMEP>, IDeepCloneable<KFMFOKIIMEP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KFMFOKIIMEP> MMNJJHHIGGP = new MessageParser<KFMFOKIIMEP>(() => new KFMFOKIIMEP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AGKACFFOMEG = 1;

	private uint INNCKILGHPN;

	public const int HINKGPMEOMP = 2;

	private static readonly FieldCodec<ONBLJMJKPGA> NEHPKHEBMDI = FieldCodec.ForMessage(18u, ONBLJMJKPGA.IDHIIDONIOL);

	private readonly RepeatedField<ONBLJMJKPGA> DOEHBOONIDA = new RepeatedField<ONBLJMJKPGA>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KFMFOKIIMEP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(42);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BOFNDDFNGMD
	{
		get
		{
			return INNCKILGHPN;
		}
		set
		{
			INNCKILGHPN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ONBLJMJKPGA> OMKMEFEFCGA => DOEHBOONIDA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KFMFOKIIMEP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BOFNDDFNGMD != 0)
			{
				BOFNDDFNGMD = FAGMGGJEEDO.BOFNDDFNGMD;
			}
			DOEHBOONIDA.Add(FAGMGGJEEDO.DOEHBOONIDA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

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
		if (BOFNDDFNGMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOFNDDFNGMD);
		}
		num += DOEHBOONIDA.CalculateSize(NEHPKHEBMDI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFMFOKIIMEP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KFMFOKIIMEP Clone()
	{
		return new KFMFOKIIMEP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BOFNDDFNGMD != 0)
		{
			num ^= BOFNDDFNGMD.GetHashCode();
		}
		num ^= DOEHBOONIDA.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KFMFOKIIMEP);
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
				BOFNDDFNGMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				DOEHBOONIDA.AddEntriesFrom(ref NJLELAOLJLP, NEHPKHEBMDI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BOFNDDFNGMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BOFNDDFNGMD);
		}
		DOEHBOONIDA.WriteTo(ref PIDKCNDGKEF, NEHPKHEBMDI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KFMFOKIIMEP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BOFNDDFNGMD != FAGMGGJEEDO.BOFNDDFNGMD)
		{
			return false;
		}
		if (!DOEHBOONIDA.Equals(FAGMGGJEEDO.DOEHBOONIDA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KFMFOKIIMEP(KFMFOKIIMEP FAGMGGJEEDO)
		: this()
	{
		INNCKILGHPN = FAGMGGJEEDO.INNCKILGHPN;
		DOEHBOONIDA = FAGMGGJEEDO.DOEHBOONIDA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 23208u;
	}
}
