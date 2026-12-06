using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using UnityEngine;

public sealed class IMDMKIDNBDE : FNJFJGIKAEC, IMessage<IMDMKIDNBDE>, IMessage, IEquatable<IMDMKIDNBDE>, IDeepCloneable<IMDMKIDNBDE>
{
	private static readonly MessageParser<IMDMKIDNBDE> MMNJJHHIGGP = new MessageParser<IMDMKIDNBDE>(() => new IMDMKIDNBDE());

	public const int KOKDELKPCPH = 1;

	private uint FMGABIGFDCE;

	public const int DBNAOFBOIGB = 2;

	private uint BDBLFEGLLFB;

	public const int AGCFBECCNLA = 3;

	private JPKBLHJDOAI DLKABAEONGO;

	public const int GEEFBBMJGCE = 4;

	private string PDPIPDGDMJI = "";

	public const int DLDNEMIMHJB = 5;

	private uint OGDCACIPNHJ;

	public const int GPPAGIMFGCF = 6;

	private uint HIOLBIDDNIN;

	public const int FNLKMIJJKCC = 7;

	private string BJAJOEGDKMJ = "";

	public const int IEBCCKEDMFI = 8;

	private string BBEAMPINGIL = "";

	public const int LJJNAFEDFOA = 9;

	private string BGFHCOPDLBO = "";

	private Vector3 JKEMMJMAFFJ;

	private Vector3 IILEIILJELD;

	private bool LPAGHKHPIIB;

	private bool DHPOKCIFFNF;

	[DebuggerNonUserCode]
	public static MessageParser<IMDMKIDNBDE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDoorReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HGDCIDANMCL
	{
		get
		{
			return FMGABIGFDCE;
		}
		set
		{
			FMGABIGFDCE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KICAPOLJJLH
	{
		get
		{
			return BDBLFEGLLFB;
		}
		set
		{
			BDBLFEGLLFB = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FOPCBDDHLAB
	{
		get
		{
			return DLKABAEONGO;
		}
		set
		{
			DLKABAEONGO = value;
		}
	}

	[DebuggerNonUserCode]
	public string ECCNCBGCAHO
	{
		get
		{
			return PDPIPDGDMJI;
		}
		set
		{
			PDPIPDGDMJI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint ELMFPICBGKN
	{
		get
		{
			return OGDCACIPNHJ;
		}
		set
		{
			OGDCACIPNHJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LAFAKKGLMGN
	{
		get
		{
			return HIOLBIDDNIN;
		}
		set
		{
			HIOLBIDDNIN = value;
		}
	}

	[DebuggerNonUserCode]
	public string KHCFBIJMGJL
	{
		get
		{
			return BJAJOEGDKMJ;
		}
		set
		{
			BJAJOEGDKMJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LAJNMOEPBJN
	{
		get
		{
			return BBEAMPINGIL;
		}
		set
		{
			BBEAMPINGIL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LMBOBPBBJPJ
	{
		get
		{
			return BGFHCOPDLBO;
		}
		set
		{
			BGFHCOPDLBO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint ONFNKGIOIAH => HGDCIDANMCL;

	public uint IPOOPDILLBG => KICAPOLJJLH;

	public JPKBLHJDOAI JOAPNCJEPOL => FOPCBDDHLAB;

	public string KBBFODEPNLK => ECCNCBGCAHO;

	public uint PMCABJDFNDH => ELMFPICBGKN;

	public uint LEJCBAAFINL => LAFAKKGLMGN;

	public string KFNMDMCJOCD => KHCFBIJMGJL;

	public string BLCOKKEIPAE => LAJNMOEPBJN;

	public string LGNOIANPOAC => LMBOBPBBJPJ;

	public Vector3 FKJCIEMPALK
	{
		get
		{
			if (!LPAGHKHPIIB)
			{
				JKEMMJMAFFJ = ODOJILNEDEL(BLCOKKEIPAE);
				LPAGHKHPIIB = true;
			}
			return JKEMMJMAFFJ;
		}
	}

	public Vector3 NNIBKKIJDIO
	{
		get
		{
			if (!DHPOKCIFFNF)
			{
				IILEIILJELD = ODOJILNEDEL(LGNOIANPOAC);
				DHPOKCIFFNF = true;
			}
			return IILEIILJELD;
		}
	}

	[DebuggerNonUserCode]
	public IMDMKIDNBDE()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HGDCIDANMCL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGDCIDANMCL);
		}
		if (KICAPOLJJLH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KICAPOLJJLH);
		}
		if (DLKABAEONGO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FOPCBDDHLAB);
		}
		if (ECCNCBGCAHO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ECCNCBGCAHO);
		}
		if (ELMFPICBGKN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ELMFPICBGKN);
		}
		if (LAFAKKGLMGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LAFAKKGLMGN);
		}
		if (KHCFBIJMGJL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KHCFBIJMGJL);
		}
		if (LAJNMOEPBJN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LAJNMOEPBJN);
		}
		if (LMBOBPBBJPJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LMBOBPBBJPJ);
		}
		return num;
	}

	private Vector3 ODOJILNEDEL(string EFBNCCHMFCE)
	{
		string[] array = EFBNCCHMFCE.Split(',');
		if (array.Length != 3)
		{
			return Vector3.zero;
		}
		return new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
	}

	public override long GetID()
	{
		return HGDCIDANMCL;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IMDMKIDNBDE);
	}

	[DebuggerNonUserCode]
	public IMDMKIDNBDE Clone()
	{
		return new IMDMKIDNBDE(this);
	}

	[DebuggerNonUserCode]
	public IMDMKIDNBDE(IMDMKIDNBDE FAGMGGJEEDO)
		: this()
	{
		FMGABIGFDCE = FAGMGGJEEDO.FMGABIGFDCE;
		BDBLFEGLLFB = FAGMGGJEEDO.BDBLFEGLLFB;
		FOPCBDDHLAB = ((FAGMGGJEEDO.DLKABAEONGO != null) ? FAGMGGJEEDO.FOPCBDDHLAB.Clone() : null);
		PDPIPDGDMJI = FAGMGGJEEDO.PDPIPDGDMJI;
		OGDCACIPNHJ = FAGMGGJEEDO.OGDCACIPNHJ;
		HIOLBIDDNIN = FAGMGGJEEDO.HIOLBIDDNIN;
		BJAJOEGDKMJ = FAGMGGJEEDO.BJAJOEGDKMJ;
		BBEAMPINGIL = FAGMGGJEEDO.BBEAMPINGIL;
		BGFHCOPDLBO = FAGMGGJEEDO.BGFHCOPDLBO;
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
				HGDCIDANMCL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KICAPOLJJLH = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (DLKABAEONGO == null)
				{
					DLKABAEONGO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DLKABAEONGO);
				break;
			case 34u:
				ECCNCBGCAHO = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				ELMFPICBGKN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				LAFAKKGLMGN = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				KHCFBIJMGJL = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				LAJNMOEPBJN = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				LMBOBPBBJPJ = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HGDCIDANMCL != 0)
		{
			num ^= HGDCIDANMCL.GetHashCode();
		}
		if (KICAPOLJJLH != 0)
		{
			num ^= KICAPOLJJLH.GetHashCode();
		}
		if (DLKABAEONGO != null)
		{
			num ^= FOPCBDDHLAB.GetHashCode();
		}
		if (ECCNCBGCAHO.Length != 0)
		{
			num ^= ECCNCBGCAHO.GetHashCode();
		}
		if (ELMFPICBGKN != 0)
		{
			num ^= ELMFPICBGKN.GetHashCode();
		}
		if (LAFAKKGLMGN != 0)
		{
			num ^= LAFAKKGLMGN.GetHashCode();
		}
		if (KHCFBIJMGJL.Length != 0)
		{
			num ^= KHCFBIJMGJL.GetHashCode();
		}
		if (LAJNMOEPBJN.Length != 0)
		{
			num ^= LAJNMOEPBJN.GetHashCode();
		}
		if (LMBOBPBBJPJ.Length != 0)
		{
			num ^= LMBOBPBBJPJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HGDCIDANMCL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HGDCIDANMCL);
		}
		if (KICAPOLJJLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KICAPOLJJLH);
		}
		if (DLKABAEONGO != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(FOPCBDDHLAB);
		}
		if (ECCNCBGCAHO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(ECCNCBGCAHO);
		}
		if (ELMFPICBGKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(ELMFPICBGKN);
		}
		if (LAFAKKGLMGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LAFAKKGLMGN);
		}
		if (KHCFBIJMGJL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(KHCFBIJMGJL);
		}
		if (LAJNMOEPBJN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(LAJNMOEPBJN);
		}
		if (LMBOBPBBJPJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(LMBOBPBBJPJ);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IMDMKIDNBDE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HGDCIDANMCL != 0)
		{
			HGDCIDANMCL = FAGMGGJEEDO.HGDCIDANMCL;
		}
		if (FAGMGGJEEDO.KICAPOLJJLH != 0)
		{
			KICAPOLJJLH = FAGMGGJEEDO.KICAPOLJJLH;
		}
		if (FAGMGGJEEDO.DLKABAEONGO != null)
		{
			if (DLKABAEONGO == null)
			{
				DLKABAEONGO = new JPKBLHJDOAI();
			}
			FOPCBDDHLAB.MergeFrom(FAGMGGJEEDO.FOPCBDDHLAB);
		}
		if (FAGMGGJEEDO.ECCNCBGCAHO.Length != 0)
		{
			ECCNCBGCAHO = FAGMGGJEEDO.ECCNCBGCAHO;
		}
		if (FAGMGGJEEDO.ELMFPICBGKN != 0)
		{
			ELMFPICBGKN = FAGMGGJEEDO.ELMFPICBGKN;
		}
		if (FAGMGGJEEDO.LAFAKKGLMGN != 0)
		{
			LAFAKKGLMGN = FAGMGGJEEDO.LAFAKKGLMGN;
		}
		if (FAGMGGJEEDO.KHCFBIJMGJL.Length != 0)
		{
			KHCFBIJMGJL = FAGMGGJEEDO.KHCFBIJMGJL;
		}
		if (FAGMGGJEEDO.LAJNMOEPBJN.Length != 0)
		{
			LAJNMOEPBJN = FAGMGGJEEDO.LAJNMOEPBJN;
		}
		if (FAGMGGJEEDO.LMBOBPBBJPJ.Length != 0)
		{
			LMBOBPBBJPJ = FAGMGGJEEDO.LMBOBPBBJPJ;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IMDMKIDNBDE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HGDCIDANMCL != FAGMGGJEEDO.HGDCIDANMCL)
		{
			return false;
		}
		if (KICAPOLJJLH != FAGMGGJEEDO.KICAPOLJJLH)
		{
			return false;
		}
		if (!object.Equals(FOPCBDDHLAB, FAGMGGJEEDO.FOPCBDDHLAB))
		{
			return false;
		}
		if (ECCNCBGCAHO != FAGMGGJEEDO.ECCNCBGCAHO)
		{
			return false;
		}
		if (ELMFPICBGKN != FAGMGGJEEDO.ELMFPICBGKN)
		{
			return false;
		}
		if (LAFAKKGLMGN != FAGMGGJEEDO.LAFAKKGLMGN)
		{
			return false;
		}
		if (KHCFBIJMGJL != FAGMGGJEEDO.KHCFBIJMGJL)
		{
			return false;
		}
		if (LAJNMOEPBJN != FAGMGGJEEDO.LAJNMOEPBJN)
		{
			return false;
		}
		if (LMBOBPBBJPJ != FAGMGGJEEDO.LMBOBPBBJPJ)
		{
			return false;
		}
		return true;
	}
}
