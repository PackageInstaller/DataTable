using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IOPAKOGMHAP : global::LINLNMOMNGG<HAJPDBCPEJG>, IMessage<IOPAKOGMHAP>, IMessage, IEquatable<IOPAKOGMHAP>, IDeepCloneable<IOPAKOGMHAP>
{
	private static readonly MessageParser<IOPAKOGMHAP> MMNJJHHIGGP = new MessageParser<IOPAKOGMHAP>(() => new IOPAKOGMHAP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HAJPDBCPEJG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HAJPDBCPEJG.IDHIIDONIOL);

	private readonly RepeatedField<HAJPDBCPEJG> LOMMLHFDEBO = new RepeatedField<HAJPDBCPEJG>();

	[DebuggerNonUserCode]
	public static MessageParser<IOPAKOGMHAP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventTaskReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HAJPDBCPEJG> MDOEPDEILIN => LOMMLHFDEBO;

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
	public bool Equals(IOPAKOGMHAP FAGMGGJEEDO)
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

	public override RepeatedField<HAJPDBCPEJG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IOPAKOGMHAP);
	}

	[DebuggerNonUserCode]
	public IOPAKOGMHAP()
	{
	}

	[DebuggerNonUserCode]
	public IOPAKOGMHAP Clone()
	{
		return new IOPAKOGMHAP(this);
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

	[DebuggerNonUserCode]
	public IOPAKOGMHAP(IOPAKOGMHAP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IOPAKOGMHAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
