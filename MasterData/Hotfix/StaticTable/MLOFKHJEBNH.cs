using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MLOFKHJEBNH : global::LINLNMOMNGG<IJCOILPJOHA>, IMessage<MLOFKHJEBNH>, IMessage, IEquatable<MLOFKHJEBNH>, IDeepCloneable<MLOFKHJEBNH>
{
	private static readonly MessageParser<MLOFKHJEBNH> MMNJJHHIGGP = new MessageParser<MLOFKHJEBNH>(() => new MLOFKHJEBNH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IJCOILPJOHA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IJCOILPJOHA.IDHIIDONIOL);

	private readonly RepeatedField<IJCOILPJOHA> LOMMLHFDEBO = new RepeatedField<IJCOILPJOHA>();

	[DebuggerNonUserCode]
	public static MessageParser<MLOFKHJEBNH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventWorldbossHpFormulaReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IJCOILPJOHA> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<IJCOILPJOHA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public MLOFKHJEBNH()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(MLOFKHJEBNH FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MLOFKHJEBNH);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public MLOFKHJEBNH(MLOFKHJEBNH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public MLOFKHJEBNH Clone()
	{
		return new MLOFKHJEBNH(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MLOFKHJEBNH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
}
