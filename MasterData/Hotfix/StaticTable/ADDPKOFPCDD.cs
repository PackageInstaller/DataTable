using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ADDPKOFPCDD : global::LINLNMOMNGG<IHPHEHGDGIB>, IMessage<ADDPKOFPCDD>, IMessage, IEquatable<ADDPKOFPCDD>, IDeepCloneable<ADDPKOFPCDD>
{
	private static readonly MessageParser<ADDPKOFPCDD> MMNJJHHIGGP = new MessageParser<ADDPKOFPCDD>(() => new ADDPKOFPCDD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IHPHEHGDGIB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IHPHEHGDGIB.IDHIIDONIOL);

	private readonly RepeatedField<IHPHEHGDGIB> LOMMLHFDEBO = new RepeatedField<IHPHEHGDGIB>();

	[DebuggerNonUserCode]
	public static MessageParser<ADDPKOFPCDD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneMainNewReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IHPHEHGDGIB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ADDPKOFPCDD);
	}

	[DebuggerNonUserCode]
	public bool Equals(ADDPKOFPCDD FAGMGGJEEDO)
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
	public ADDPKOFPCDD()
	{
	}

	[DebuggerNonUserCode]
	public ADDPKOFPCDD(ADDPKOFPCDD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<IHPHEHGDGIB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public ADDPKOFPCDD Clone()
	{
		return new ADDPKOFPCDD(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ADDPKOFPCDD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
}
