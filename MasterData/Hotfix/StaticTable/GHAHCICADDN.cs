using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GHAHCICADDN : global::LINLNMOMNGG<NECJOELNKIJ>, IMessage<GHAHCICADDN>, IMessage, IEquatable<GHAHCICADDN>, IDeepCloneable<GHAHCICADDN>
{
	private static readonly MessageParser<GHAHCICADDN> MMNJJHHIGGP = new MessageParser<GHAHCICADDN>(() => new GHAHCICADDN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NECJOELNKIJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NECJOELNKIJ.IDHIIDONIOL);

	private readonly RepeatedField<NECJOELNKIJ> LOMMLHFDEBO = new RepeatedField<NECJOELNKIJ>();

	[DebuggerNonUserCode]
	public static MessageParser<GHAHCICADDN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleResourceReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NECJOELNKIJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GHAHCICADDN Clone()
	{
		return new GHAHCICADDN(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GHAHCICADDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GHAHCICADDN);
	}

	public override RepeatedField<NECJOELNKIJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GHAHCICADDN()
	{
	}

	[DebuggerNonUserCode]
	public GHAHCICADDN(GHAHCICADDN FAGMGGJEEDO)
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
	public bool Equals(GHAHCICADDN FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
