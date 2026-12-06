using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LJGLKLLEFLK : global::LINLNMOMNGG<NNAAKLCDGNO>, IMessage<LJGLKLLEFLK>, IMessage, IEquatable<LJGLKLLEFLK>, IDeepCloneable<LJGLKLLEFLK>
{
	private static readonly MessageParser<LJGLKLLEFLK> MMNJJHHIGGP = new MessageParser<LJGLKLLEFLK>(() => new LJGLKLLEFLK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NNAAKLCDGNO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NNAAKLCDGNO.IDHIIDONIOL);

	private readonly RepeatedField<NNAAKLCDGNO> LOMMLHFDEBO = new RepeatedField<NNAAKLCDGNO>();

	[DebuggerNonUserCode]
	public static MessageParser<LJGLKLLEFLK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SandboxMapResourceReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NNAAKLCDGNO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LJGLKLLEFLK()
	{
	}

	public override RepeatedField<NNAAKLCDGNO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public LJGLKLLEFLK Clone()
	{
		return new LJGLKLLEFLK(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(LJGLKLLEFLK FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LJGLKLLEFLK);
	}

	[DebuggerNonUserCode]
	public LJGLKLLEFLK(LJGLKLLEFLK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public void MergeFrom(LJGLKLLEFLK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
