using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DPOBGIAFKLM : global::LINLNMOMNGG<FMAJOMGLFGL>, IMessage<DPOBGIAFKLM>, IMessage, IEquatable<DPOBGIAFKLM>, IDeepCloneable<DPOBGIAFKLM>
{
	private static readonly MessageParser<DPOBGIAFKLM> MMNJJHHIGGP = new MessageParser<DPOBGIAFKLM>(() => new DPOBGIAFKLM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FMAJOMGLFGL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FMAJOMGLFGL.IDHIIDONIOL);

	private readonly RepeatedField<FMAJOMGLFGL> LOMMLHFDEBO = new RepeatedField<FMAJOMGLFGL>();

	[DebuggerNonUserCode]
	public static MessageParser<DPOBGIAFKLM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspSkillReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FMAJOMGLFGL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public DPOBGIAFKLM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(DPOBGIAFKLM FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as DPOBGIAFKLM);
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
	public void MergeFrom(DPOBGIAFKLM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<FMAJOMGLFGL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public DPOBGIAFKLM Clone()
	{
		return new DPOBGIAFKLM(this);
	}

	[DebuggerNonUserCode]
	public DPOBGIAFKLM(DPOBGIAFKLM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
}
