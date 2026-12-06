using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NICODCBPJBO : global::LINLNMOMNGG<JKONGOLJKAG>, IMessage<NICODCBPJBO>, IMessage, IEquatable<NICODCBPJBO>, IDeepCloneable<NICODCBPJBO>
{
	private static readonly MessageParser<NICODCBPJBO> MMNJJHHIGGP = new MessageParser<NICODCBPJBO>(() => new NICODCBPJBO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JKONGOLJKAG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JKONGOLJKAG.IDHIIDONIOL);

	private readonly RepeatedField<JKONGOLJKAG> LOMMLHFDEBO = new RepeatedField<JKONGOLJKAG>();

	[DebuggerNonUserCode]
	public static MessageParser<NICODCBPJBO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GmMacroReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JKONGOLJKAG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NICODCBPJBO);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public NICODCBPJBO(NICODCBPJBO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(NICODCBPJBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LOMMLHFDEBO.Equals(FAGMGGJEEDO.LOMMLHFDEBO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NICODCBPJBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				NJLELAOLJLP.SkipLastField();
			}
			else
			{
				LOMMLHFDEBO.AddEntriesFrom(NJLELAOLJLP, IKCNIGOHBDJ);
			}
		}
	}

	[DebuggerNonUserCode]
	public NICODCBPJBO Clone()
	{
		return new NICODCBPJBO(this);
	}

	[DebuggerNonUserCode]
	public NICODCBPJBO()
	{
	}

	public override RepeatedField<JKONGOLJKAG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
