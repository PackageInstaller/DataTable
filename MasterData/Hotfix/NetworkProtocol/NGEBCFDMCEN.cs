using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NGEBCFDMCEN : IMessage<NGEBCFDMCEN>, IMessage, IEquatable<NGEBCFDMCEN>, IDeepCloneable<NGEBCFDMCEN>, IBufferMessage
{
	private static readonly MessageParser<NGEBCFDMCEN> MMNJJHHIGGP = new MessageParser<NGEBCFDMCEN>(() => new NGEBCFDMCEN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EDFCAIPAEHM = 1;

	private static readonly MapField<uint, JDPBIHCJPNP>.Codec BODPDGMLODG = new MapField<uint, JDPBIHCJPNP>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JDPBIHCJPNP.IDHIIDONIOL), 10u);

	private readonly MapField<uint, JDPBIHCJPNP> NOCEBEHFHMM = new MapField<uint, JDPBIHCJPNP>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NGEBCFDMCEN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LoungeMessageReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JDPBIHCJPNP> NJPCBPJJJMM => NOCEBEHFHMM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NGEBCFDMCEN(NGEBCFDMCEN FAGMGGJEEDO)
		: this()
	{
		NOCEBEHFHMM = FAGMGGJEEDO.NOCEBEHFHMM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NOCEBEHFHMM.WriteTo(ref PIDKCNDGKEF, BODPDGMLODG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NGEBCFDMCEN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NGEBCFDMCEN Clone()
	{
		return new NGEBCFDMCEN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += NOCEBEHFHMM.CalculateSize(BODPDGMLODG);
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
		return Equals(FAGMGGJEEDO as NGEBCFDMCEN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				NOCEBEHFHMM.AddEntriesFrom(ref NJLELAOLJLP, BODPDGMLODG);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NGEBCFDMCEN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NJPCBPJJJMM.Equals(FAGMGGJEEDO.NJPCBPJJJMM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NJPCBPJJJMM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NGEBCFDMCEN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NOCEBEHFHMM.Add(FAGMGGJEEDO.NOCEBEHFHMM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
