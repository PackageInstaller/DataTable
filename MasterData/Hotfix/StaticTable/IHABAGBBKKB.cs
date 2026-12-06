using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IHABAGBBKKB : FNJFJGIKAEC, IMessage<IHABAGBBKKB>, IMessage, IEquatable<IHABAGBBKKB>, IDeepCloneable<IHABAGBBKKB>
{
	private static readonly MessageParser<IHABAGBBKKB> MMNJJHHIGGP = new MessageParser<IHABAGBBKKB>(() => new IHABAGBBKKB());

	public const int LNKMEFAJMGG = 1;

	private uint CFECHJBPPKP;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int MECGPEDMJCP = 3;

	private uint LIJOMEJOHLH;

	public const int EOHEDGBLBHD = 4;

	private JPKBLHJDOAI EAHJFPAKIOH;

	public const int MHFOOOMLNEE = 5;

	private JPKBLHJDOAI OELFEJLCEMO;

	[DebuggerNonUserCode]
	public static MessageParser<IHABAGBBKKB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2EventTextReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint IHHDDDEGOLG
	{
		get
		{
			return CFECHJBPPKP;
		}
		set
		{
			CFECHJBPPKP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDJGCCLMNME
	{
		get
		{
			return LIJOMEJOHLH;
		}
		set
		{
			LIJOMEJOHLH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ODABMLGKIBL
	{
		get
		{
			return EAHJFPAKIOH;
		}
		set
		{
			EAHJFPAKIOH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MCGAKGFHJEA
	{
		get
		{
			return OELFEJLCEMO;
		}
		set
		{
			OELFEJLCEMO = value;
		}
	}

	public uint IGEOHDDMPBF => IHHDDDEGOLG;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint EMPJDKEDNAB => IDJGCCLMNME;

	public JPKBLHJDOAI EFAOABPGIJN => ODABMLGKIBL;

	public JPKBLHJDOAI OOCDACDOOPE => MCGAKGFHJEA;

	[DebuggerNonUserCode]
	public IHABAGBBKKB Clone()
	{
		return new IHABAGBBKKB(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IHABAGBBKKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IHHDDDEGOLG != 0)
		{
			IHHDDDEGOLG = FAGMGGJEEDO.IHHDDDEGOLG;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.IDJGCCLMNME != 0)
		{
			IDJGCCLMNME = FAGMGGJEEDO.IDJGCCLMNME;
		}
		if (FAGMGGJEEDO.EAHJFPAKIOH != null)
		{
			if (EAHJFPAKIOH == null)
			{
				EAHJFPAKIOH = new JPKBLHJDOAI();
			}
			ODABMLGKIBL.MergeFrom(FAGMGGJEEDO.ODABMLGKIBL);
		}
		if (FAGMGGJEEDO.OELFEJLCEMO != null)
		{
			if (OELFEJLCEMO == null)
			{
				OELFEJLCEMO = new JPKBLHJDOAI();
			}
			MCGAKGFHJEA.MergeFrom(FAGMGGJEEDO.MCGAKGFHJEA);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				IHHDDDEGOLG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IDJGCCLMNME = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (EAHJFPAKIOH == null)
				{
					EAHJFPAKIOH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EAHJFPAKIOH);
				break;
			case 42u:
				if (OELFEJLCEMO == null)
				{
					OELFEJLCEMO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OELFEJLCEMO);
				break;
			}
		}
	}

	public override long GetID()
	{
		return IHHDDDEGOLG;
	}

	[DebuggerNonUserCode]
	public IHABAGBBKKB()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IHABAGBBKKB);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IHHDDDEGOLG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHHDDDEGOLG);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (IDJGCCLMNME != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDJGCCLMNME);
		}
		if (EAHJFPAKIOH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODABMLGKIBL);
		}
		if (OELFEJLCEMO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MCGAKGFHJEA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (IHHDDDEGOLG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IHHDDDEGOLG);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (IDJGCCLMNME != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IDJGCCLMNME);
		}
		if (EAHJFPAKIOH != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(ODABMLGKIBL);
		}
		if (OELFEJLCEMO != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MCGAKGFHJEA);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IHABAGBBKKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IHHDDDEGOLG != FAGMGGJEEDO.IHHDDDEGOLG)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (IDJGCCLMNME != FAGMGGJEEDO.IDJGCCLMNME)
		{
			return false;
		}
		if (!object.Equals(ODABMLGKIBL, FAGMGGJEEDO.ODABMLGKIBL))
		{
			return false;
		}
		if (!object.Equals(MCGAKGFHJEA, FAGMGGJEEDO.MCGAKGFHJEA))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public IHABAGBBKKB(IHABAGBBKKB FAGMGGJEEDO)
		: this()
	{
		CFECHJBPPKP = FAGMGGJEEDO.CFECHJBPPKP;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		LIJOMEJOHLH = FAGMGGJEEDO.LIJOMEJOHLH;
		ODABMLGKIBL = ((FAGMGGJEEDO.EAHJFPAKIOH != null) ? FAGMGGJEEDO.ODABMLGKIBL.Clone() : null);
		MCGAKGFHJEA = ((FAGMGGJEEDO.OELFEJLCEMO != null) ? FAGMGGJEEDO.MCGAKGFHJEA.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IHHDDDEGOLG != 0)
		{
			num ^= IHHDDDEGOLG.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (IDJGCCLMNME != 0)
		{
			num ^= IDJGCCLMNME.GetHashCode();
		}
		if (EAHJFPAKIOH != null)
		{
			num ^= ODABMLGKIBL.GetHashCode();
		}
		if (OELFEJLCEMO != null)
		{
			num ^= MCGAKGFHJEA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
