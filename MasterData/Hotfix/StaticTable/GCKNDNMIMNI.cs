using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GCKNDNMIMNI : global::LINLNMOMNGG<EIFMIBHHINA>, IMessage<GCKNDNMIMNI>, IMessage, IEquatable<GCKNDNMIMNI>, IDeepCloneable<GCKNDNMIMNI>
{
	private static readonly MessageParser<GCKNDNMIMNI> MMNJJHHIGGP = new MessageParser<GCKNDNMIMNI>(() => new GCKNDNMIMNI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EIFMIBHHINA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EIFMIBHHINA.IDHIIDONIOL);

	private readonly RepeatedField<EIFMIBHHINA> LOMMLHFDEBO = new RepeatedField<EIFMIBHHINA>();

	[DebuggerNonUserCode]
	public static MessageParser<GCKNDNMIMNI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeSelectionDetailReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EIFMIBHHINA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GCKNDNMIMNI(GCKNDNMIMNI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<EIFMIBHHINA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GCKNDNMIMNI FAGMGGJEEDO)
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
	public GCKNDNMIMNI()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GCKNDNMIMNI);
	}

	[DebuggerNonUserCode]
	public bool Equals(GCKNDNMIMNI FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public GCKNDNMIMNI Clone()
	{
		return new GCKNDNMIMNI(this);
	}
}
