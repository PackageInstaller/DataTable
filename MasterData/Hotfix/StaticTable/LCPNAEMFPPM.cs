using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LCPNAEMFPPM : global::LINLNMOMNGG<HGMNBDLHGPF>, IMessage<LCPNAEMFPPM>, IMessage, IEquatable<LCPNAEMFPPM>, IDeepCloneable<LCPNAEMFPPM>
{
	private static readonly MessageParser<LCPNAEMFPPM> MMNJJHHIGGP = new MessageParser<LCPNAEMFPPM>(() => new LCPNAEMFPPM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HGMNBDLHGPF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HGMNBDLHGPF.IDHIIDONIOL);

	private readonly RepeatedField<HGMNBDLHGPF> LOMMLHFDEBO = new RepeatedField<HGMNBDLHGPF>();

	[DebuggerNonUserCode]
	public static MessageParser<LCPNAEMFPPM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessTemplateReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HGMNBDLHGPF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LCPNAEMFPPM);
	}

	public override RepeatedField<HGMNBDLHGPF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public LCPNAEMFPPM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(LCPNAEMFPPM FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LCPNAEMFPPM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public LCPNAEMFPPM Clone()
	{
		return new LCPNAEMFPPM(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public LCPNAEMFPPM(LCPNAEMFPPM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
