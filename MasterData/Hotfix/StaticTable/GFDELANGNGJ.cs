using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GFDELANGNGJ : global::LINLNMOMNGG<FFOPFPEHAJF>, IMessage<GFDELANGNGJ>, IMessage, IEquatable<GFDELANGNGJ>, IDeepCloneable<GFDELANGNGJ>
{
	private static readonly MessageParser<GFDELANGNGJ> MMNJJHHIGGP = new MessageParser<GFDELANGNGJ>(() => new GFDELANGNGJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FFOPFPEHAJF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FFOPFPEHAJF.IDHIIDONIOL);

	private readonly RepeatedField<FFOPFPEHAJF> LOMMLHFDEBO = new RepeatedField<FFOPFPEHAJF>();

	[DebuggerNonUserCode]
	public static MessageParser<GFDELANGNGJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessTemplateReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FFOPFPEHAJF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GFDELANGNGJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(GFDELANGNGJ FAGMGGJEEDO)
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
	public GFDELANGNGJ()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public GFDELANGNGJ(GFDELANGNGJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<FFOPFPEHAJF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public GFDELANGNGJ Clone()
	{
		return new GFDELANGNGJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GFDELANGNGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
