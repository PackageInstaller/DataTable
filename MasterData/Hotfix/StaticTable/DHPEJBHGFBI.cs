using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DHPEJBHGFBI : global::LINLNMOMNGG<LPPPMIAFLCN>, IMessage<DHPEJBHGFBI>, IMessage, IEquatable<DHPEJBHGFBI>, IDeepCloneable<DHPEJBHGFBI>
{
	private static readonly MessageParser<DHPEJBHGFBI> MMNJJHHIGGP = new MessageParser<DHPEJBHGFBI>(() => new DHPEJBHGFBI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LPPPMIAFLCN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LPPPMIAFLCN.IDHIIDONIOL);

	private readonly RepeatedField<LPPPMIAFLCN> LOMMLHFDEBO = new RepeatedField<LPPPMIAFLCN>();

	[DebuggerNonUserCode]
	public static MessageParser<DHPEJBHGFBI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsMainMapReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LPPPMIAFLCN> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<LPPPMIAFLCN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DHPEJBHGFBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public DHPEJBHGFBI(DHPEJBHGFBI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public DHPEJBHGFBI()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DHPEJBHGFBI);
	}

	[DebuggerNonUserCode]
	public DHPEJBHGFBI Clone()
	{
		return new DHPEJBHGFBI(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public bool Equals(DHPEJBHGFBI FAGMGGJEEDO)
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
}
