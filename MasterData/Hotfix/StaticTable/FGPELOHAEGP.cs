using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FGPELOHAEGP : global::LINLNMOMNGG<CICEIHNEBKK>, IMessage<FGPELOHAEGP>, IMessage, IEquatable<FGPELOHAEGP>, IDeepCloneable<FGPELOHAEGP>
{
	private static readonly MessageParser<FGPELOHAEGP> MMNJJHHIGGP = new MessageParser<FGPELOHAEGP>(() => new FGPELOHAEGP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CICEIHNEBKK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CICEIHNEBKK.IDHIIDONIOL);

	private readonly RepeatedField<CICEIHNEBKK> LOMMLHFDEBO = new RepeatedField<CICEIHNEBKK>();

	[DebuggerNonUserCode]
	public static MessageParser<FGPELOHAEGP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitThemeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CICEIHNEBKK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FGPELOHAEGP Clone()
	{
		return new FGPELOHAEGP(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FGPELOHAEGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FGPELOHAEGP()
	{
	}

	[DebuggerNonUserCode]
	public FGPELOHAEGP(FGPELOHAEGP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<CICEIHNEBKK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FGPELOHAEGP);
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
	public bool Equals(FGPELOHAEGP FAGMGGJEEDO)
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
