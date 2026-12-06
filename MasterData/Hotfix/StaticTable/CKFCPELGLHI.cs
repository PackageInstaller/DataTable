using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CKFCPELGLHI : global::LINLNMOMNGG<ODNPKGAOBJL>, IMessage<CKFCPELGLHI>, IMessage, IEquatable<CKFCPELGLHI>, IDeepCloneable<CKFCPELGLHI>
{
	private static readonly MessageParser<CKFCPELGLHI> MMNJJHHIGGP = new MessageParser<CKFCPELGLHI>(() => new CKFCPELGLHI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ODNPKGAOBJL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ODNPKGAOBJL.IDHIIDONIOL);

	private readonly RepeatedField<ODNPKGAOBJL> LOMMLHFDEBO = new RepeatedField<ODNPKGAOBJL>();

	[DebuggerNonUserCode]
	public static MessageParser<CKFCPELGLHI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SeasonRepositoryReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ODNPKGAOBJL> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<ODNPKGAOBJL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CKFCPELGLHI FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CKFCPELGLHI);
	}

	[DebuggerNonUserCode]
	public CKFCPELGLHI()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(CKFCPELGLHI FAGMGGJEEDO)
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
	public CKFCPELGLHI Clone()
	{
		return new CKFCPELGLHI(this);
	}

	[DebuggerNonUserCode]
	public CKFCPELGLHI(CKFCPELGLHI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
