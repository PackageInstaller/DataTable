using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MGGKALIFIGN : global::LINLNMOMNGG<KBGJHDGKDMN>, IMessage<MGGKALIFIGN>, IMessage, IEquatable<MGGKALIFIGN>, IDeepCloneable<MGGKALIFIGN>
{
	private static readonly MessageParser<MGGKALIFIGN> MMNJJHHIGGP = new MessageParser<MGGKALIFIGN>(() => new MGGKALIFIGN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KBGJHDGKDMN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KBGJHDGKDMN.IDHIIDONIOL);

	private readonly RepeatedField<KBGJHDGKDMN> LOMMLHFDEBO = new RepeatedField<KBGJHDGKDMN>();

	[DebuggerNonUserCode]
	public static MessageParser<MGGKALIFIGN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventSigninReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KBGJHDGKDMN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MGGKALIFIGN Clone()
	{
		return new MGGKALIFIGN(this);
	}

	public override RepeatedField<KBGJHDGKDMN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public MGGKALIFIGN(MGGKALIFIGN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MGGKALIFIGN);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(MGGKALIFIGN FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MGGKALIFIGN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public MGGKALIFIGN()
	{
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
}
