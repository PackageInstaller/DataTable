using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LPNIDMHCNHF : IMessage<LPNIDMHCNHF>, IMessage, IEquatable<LPNIDMHCNHF>, IDeepCloneable<LPNIDMHCNHF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<LPNIDMHCNHF> MMNJJHHIGGP = new MessageParser<LPNIDMHCNHF>(() => new LPNIDMHCNHF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GJEINLEGGCH = 1;

	private static readonly FieldCodec<PGCEMCDNEJI> PBFIEJOEFPK = FieldCodec.ForMessage(10u, PGCEMCDNEJI.IDHIIDONIOL);

	private readonly RepeatedField<PGCEMCDNEJI> LCMECKLNNCK = new RepeatedField<PGCEMCDNEJI>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LPNIDMHCNHF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StorageReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PGCEMCDNEJI> BGOBEEDFHOL => LCMECKLNNCK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LCMECKLNNCK.WriteTo(ref PIDKCNDGKEF, PBFIEJOEFPK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LPNIDMHCNHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LCMECKLNNCK.Equals(FAGMGGJEEDO.LCMECKLNNCK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				LCMECKLNNCK.AddEntriesFrom(ref NJLELAOLJLP, PBFIEJOEFPK);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LPNIDMHCNHF()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 11216u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LPNIDMHCNHF Clone()
	{
		return new LPNIDMHCNHF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LCMECKLNNCK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LPNIDMHCNHF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LPNIDMHCNHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LCMECKLNNCK.Add(FAGMGGJEEDO.LCMECKLNNCK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += LCMECKLNNCK.CalculateSize(PBFIEJOEFPK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LPNIDMHCNHF(LPNIDMHCNHF FAGMGGJEEDO)
		: this()
	{
		LCMECKLNNCK = FAGMGGJEEDO.LCMECKLNNCK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
