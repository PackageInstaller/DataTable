using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BMGFNIGLNJI : global::LINLNMOMNGG<PPJNAAPBNKH>, IMessage<BMGFNIGLNJI>, IMessage, IEquatable<BMGFNIGLNJI>, IDeepCloneable<BMGFNIGLNJI>
{
	private static readonly MessageParser<BMGFNIGLNJI> MMNJJHHIGGP = new MessageParser<BMGFNIGLNJI>(() => new BMGFNIGLNJI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PPJNAAPBNKH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PPJNAAPBNKH.IDHIIDONIOL);

	private readonly RepeatedField<PPJNAAPBNKH> LOMMLHFDEBO = new RepeatedField<PPJNAAPBNKH>();

	[DebuggerNonUserCode]
	public static MessageParser<BMGFNIGLNJI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityCarTalentReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PPJNAAPBNKH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BMGFNIGLNJI);
	}

	[DebuggerNonUserCode]
	public BMGFNIGLNJI()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(BMGFNIGLNJI FAGMGGJEEDO)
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
	public BMGFNIGLNJI(BMGFNIGLNJI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BMGFNIGLNJI FAGMGGJEEDO)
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
	public BMGFNIGLNJI Clone()
	{
		return new BMGFNIGLNJI(this);
	}

	public override RepeatedField<PPJNAAPBNKH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
