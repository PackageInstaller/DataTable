using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OHFMGGKHGOI : global::LINLNMOMNGG<FBKGHBINBAB>, IMessage<OHFMGGKHGOI>, IMessage, IEquatable<OHFMGGKHGOI>, IDeepCloneable<OHFMGGKHGOI>
{
	private static readonly MessageParser<OHFMGGKHGOI> MMNJJHHIGGP = new MessageParser<OHFMGGKHGOI>(() => new OHFMGGKHGOI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FBKGHBINBAB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FBKGHBINBAB.IDHIIDONIOL);

	private readonly RepeatedField<FBKGHBINBAB> LOMMLHFDEBO = new RepeatedField<FBKGHBINBAB>();

	[DebuggerNonUserCode]
	public static MessageParser<OHFMGGKHGOI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessCellTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FBKGHBINBAB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public OHFMGGKHGOI Clone()
	{
		return new OHFMGGKHGOI(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(OHFMGGKHGOI FAGMGGJEEDO)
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
	public void MergeFrom(OHFMGGKHGOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public OHFMGGKHGOI(OHFMGGKHGOI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public OHFMGGKHGOI()
	{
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
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<FBKGHBINBAB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OHFMGGKHGOI);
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
}
