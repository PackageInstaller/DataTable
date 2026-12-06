using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BFOKOJJKFNO : IMessage<BFOKOJJKFNO>, IMessage, IEquatable<BFOKOJJKFNO>, IDeepCloneable<BFOKOJJKFNO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BFOKOJJKFNO> MMNJJHHIGGP = new MessageParser<BFOKOJJKFNO>(() => new BFOKOJJKFNO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GJEINLEGGCH = 2;

	private static readonly FieldCodec<PGCEMCDNEJI> PBFIEJOEFPK = FieldCodec.ForMessage(18u, PGCEMCDNEJI.IDHIIDONIOL);

	private readonly RepeatedField<PGCEMCDNEJI> LCMECKLNNCK = new RepeatedField<PGCEMCDNEJI>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BFOKOJJKFNO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(12);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PGCEMCDNEJI> BGOBEEDFHOL => LCMECKLNNCK;

	public uint KGGCAEPMFHB()
	{
		return 11509u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BFOKOJJKFNO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LCMECKLNNCK.Add(FAGMGGJEEDO.LCMECKLNNCK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BFOKOJJKFNO Clone()
	{
		return new BFOKOJJKFNO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BFOKOJJKFNO(BFOKOJJKFNO FAGMGGJEEDO)
		: this()
	{
		LCMECKLNNCK = FAGMGGJEEDO.LCMECKLNNCK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BFOKOJJKFNO FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BFOKOJJKFNO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BFOKOJJKFNO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 18)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				LCMECKLNNCK.AddEntriesFrom(ref NJLELAOLJLP, PBFIEJOEFPK);
			}
		}
	}
}
