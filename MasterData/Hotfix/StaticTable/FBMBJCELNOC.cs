using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FBMBJCELNOC : global::LINLNMOMNGG<APGGICGMPKM>, IMessage<FBMBJCELNOC>, IMessage, IEquatable<FBMBJCELNOC>, IDeepCloneable<FBMBJCELNOC>
{
	private static readonly MessageParser<FBMBJCELNOC> MMNJJHHIGGP = new MessageParser<FBMBJCELNOC>(() => new FBMBJCELNOC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<APGGICGMPKM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, APGGICGMPKM.IDHIIDONIOL);

	private readonly RepeatedField<APGGICGMPKM> LOMMLHFDEBO = new RepeatedField<APGGICGMPKM>();

	[DebuggerNonUserCode]
	public static MessageParser<FBMBJCELNOC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessStageSchemeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<APGGICGMPKM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(FBMBJCELNOC FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as FBMBJCELNOC);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FBMBJCELNOC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FBMBJCELNOC FAGMGGJEEDO)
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
	public FBMBJCELNOC(FBMBJCELNOC FAGMGGJEEDO)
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
	public FBMBJCELNOC Clone()
	{
		return new FBMBJCELNOC(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<APGGICGMPKM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
