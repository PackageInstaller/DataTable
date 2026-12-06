using System.Collections.Generic;
using System.Net;
using System.Runtime.CompilerServices;

public class LIDEEFCBJNF : JCKFIGDOFFE
{
	private readonly LAHKLMJFFCE FGAIAKCJADG = new LAHKLMJFFCE();

	[CompilerGenerated]
	private IPAddress BECPLHNFGIN__BackingField;

	[CompilerGenerated]
	private int MBIOHKAEIJP__BackingField;

	public IPAddress DACCDMBGBBA
	{
		[CompilerGenerated]
		get
		{
			return BECPLHNFGIN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BECPLHNFGIN__BackingField = value;
		}
	}

	public int IHPKBMPLFPP
	{
		[CompilerGenerated]
		get
		{
			return MBIOHKAEIJP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MBIOHKAEIJP__BackingField = value;
		}
	}

	public override bool NHDMLEICHJH()
	{
		KKCKODPIGNM eFACIFFGJBB = EFACIFFGJBB;
		if (eFACIFFGJBB == null || eFACIFFGJBB.OIEEJNMMBEE != KKCKODPIGNM.ECHJPHBBCLB.Connected_Login)
		{
			return false;
		}
		KIONAMLKAFB kIONAMLKAFB = global::CBJBMMNFNCJ<KIONAMLKAFB>.BPNNBLKPKGL();
		kIONAMLKAFB.LPGHBBNLIFA(0, FGAIAKCJADG);
		OLNNFAHAHMF.LOICCCNFFCA(kIONAMLKAFB);
		return true;
	}

	public override void PBDCKMCGLBN(IPAddress IJFEJPCDBKJ, int ECMOCKMILON)
	{
		base.PBDCKMCGLBN(IJFEJPCDBKJ, ECMOCKMILON);
		DACCDMBGBBA = IJFEJPCDBKJ;
		IHPKBMPLFPP = ECMOCKMILON;
	}

	public override void NPDMGKJOMDO(EMPGHOMAFPH OLDKECHADPF)
	{
		base.NPDMGKJOMDO(OLDKECHADPF);
		FHNABEBHJAA = new HashSet<uint> { 1201u };
		EFACIFFGJBB = new KMJFEPMDGMJ();
		EFACIFFGJBB.NPDMGKJOMDO(OLDKECHADPF, this);
	}
}
