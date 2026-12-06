using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MBNKBIBNJJD : global::LINLNMOMNGG<AKDLDHANMCP>, IMessage<MBNKBIBNJJD>, IMessage, IEquatable<MBNKBIBNJJD>, IDeepCloneable<MBNKBIBNJJD>
{
	private static readonly MessageParser<MBNKBIBNJJD> MMNJJHHIGGP = new MessageParser<MBNKBIBNJJD>(() => new MBNKBIBNJJD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AKDLDHANMCP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AKDLDHANMCP.IDHIIDONIOL);

	private readonly RepeatedField<AKDLDHANMCP> LOMMLHFDEBO = new RepeatedField<AKDLDHANMCP>();

	[DebuggerNonUserCode]
	public static MessageParser<MBNKBIBNJJD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2SkillReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AKDLDHANMCP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MBNKBIBNJJD);
	}

	[DebuggerNonUserCode]
	public bool Equals(MBNKBIBNJJD FAGMGGJEEDO)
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
	public MBNKBIBNJJD()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MBNKBIBNJJD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public MBNKBIBNJJD(MBNKBIBNJJD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public MBNKBIBNJJD Clone()
	{
		return new MBNKBIBNJJD(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<AKDLDHANMCP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
