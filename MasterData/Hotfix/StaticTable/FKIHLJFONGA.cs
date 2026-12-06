using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FKIHLJFONGA : global::LINLNMOMNGG<HOEEAPPEANE>, IMessage<FKIHLJFONGA>, IMessage, IEquatable<FKIHLJFONGA>, IDeepCloneable<FKIHLJFONGA>
{
	private static readonly MessageParser<FKIHLJFONGA> MMNJJHHIGGP = new MessageParser<FKIHLJFONGA>(() => new FKIHLJFONGA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HOEEAPPEANE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HOEEAPPEANE.IDHIIDONIOL);

	private readonly RepeatedField<HOEEAPPEANE> LOMMLHFDEBO = new RepeatedField<HOEEAPPEANE>();

	[DebuggerNonUserCode]
	public static MessageParser<FKIHLJFONGA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoadingPicReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HOEEAPPEANE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FKIHLJFONGA);
	}

	[DebuggerNonUserCode]
	public FKIHLJFONGA()
	{
	}

	[DebuggerNonUserCode]
	public FKIHLJFONGA(FKIHLJFONGA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<HOEEAPPEANE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public bool Equals(FKIHLJFONGA FAGMGGJEEDO)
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
	public FKIHLJFONGA Clone()
	{
		return new FKIHLJFONGA(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FKIHLJFONGA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
