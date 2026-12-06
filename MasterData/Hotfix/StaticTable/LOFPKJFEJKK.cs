using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LOFPKJFEJKK : global::LINLNMOMNGG<LBFLJAKKFNM>, IMessage<LOFPKJFEJKK>, IMessage, IEquatable<LOFPKJFEJKK>, IDeepCloneable<LOFPKJFEJKK>
{
	private static readonly MessageParser<LOFPKJFEJKK> MMNJJHHIGGP = new MessageParser<LOFPKJFEJKK>(() => new LOFPKJFEJKK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LBFLJAKKFNM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LBFLJAKKFNM.IDHIIDONIOL);

	private readonly RepeatedField<LBFLJAKKFNM> LOMMLHFDEBO = new RepeatedField<LBFLJAKKFNM>();

	[DebuggerNonUserCode]
	public static MessageParser<LOFPKJFEJKK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitModuleReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LBFLJAKKFNM> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<LBFLJAKKFNM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public LOFPKJFEJKK(LOFPKJFEJKK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LOFPKJFEJKK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LOFPKJFEJKK);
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
	public LOFPKJFEJKK Clone()
	{
		return new LOFPKJFEJKK(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(LOFPKJFEJKK FAGMGGJEEDO)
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
	public LOFPKJFEJKK()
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

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
