using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using XLua.LuaUiBind;

public class PNEHINGOMOJ
{
	[CompilerGenerated]
	private JDOEBBAABDG GCIBALJECAF__BackingField;

	private KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF NAJFINIHNIF;

	[CompilerGenerated]
	private readonly LuaBindingNew JCDPMEEIIGL__BackingField;

	[CompilerGenerated]
	private readonly ScrollListChild KPNLGDGGHNK__BackingField;

	[CompilerGenerated]
	private readonly Transform LJPHBGOPABI__BackingField;

	[CompilerGenerated]
	private readonly Action LOLPMHHMKDG__BackingField;

	[CompilerGenerated]
	private readonly bool FLNOOOLJKKJ__BackingField;

	public JDOEBBAABDG GIHKAGKCKEL
	{
		[CompilerGenerated]
		get
		{
			return GCIBALJECAF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GCIBALJECAF__BackingField = value;
		}
	}

	public KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF MMCIMBBDCPD
	{
		get
		{
			if (GIHKAGKCKEL == null)
			{
				return NAJFINIHNIF;
			}
			return GIHKAGKCKEL.MMCIMBBDCPD;
		}
	}

	public LuaBindingNew DEDNCPGFDKC
	{
		[CompilerGenerated]
		get
		{
			return JCDPMEEIIGL__BackingField;
		}
	}

	public ScrollListChild KKGKLEDJADN
	{
		[CompilerGenerated]
		get
		{
			return KPNLGDGGHNK__BackingField;
		}
	}

	public Transform FDDBKBEGBNL
	{
		[CompilerGenerated]
		get
		{
			return LJPHBGOPABI__BackingField;
		}
	}

	public Action JIEKJGNMANP
	{
		[CompilerGenerated]
		get
		{
			return LOLPMHHMKDG__BackingField;
		}
	}

	public bool JFJACGAEODM
	{
		[CompilerGenerated]
		get
		{
			return FLNOOOLJKKJ__BackingField;
		}
	}

	public PNEHINGOMOJ(JDOEBBAABDG AGFOOEIJDHF, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF JKDLNFGCMHA, LuaBindingNew EBPOFLJGDIC, ScrollListChild PACCLPBDBLF, Transform GLBFMEOGCKC, Action APJDEGNKAML)
	{
		GIHKAGKCKEL = AGFOOEIJDHF;
		NAJFINIHNIF = JKDLNFGCMHA;
		JCDPMEEIIGL__BackingField = EBPOFLJGDIC;
		KPNLGDGGHNK__BackingField = PACCLPBDBLF;
		LJPHBGOPABI__BackingField = GLBFMEOGCKC;
		LOLPMHHMKDG__BackingField = APJDEGNKAML;
		FLNOOOLJKKJ__BackingField = GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC;
	}

	internal void EMKOHNOLFJN(JDOEBBAABDG AGFOOEIJDHF)
	{
		GIHKAGKCKEL = AGFOOEIJDHF;
		NAJFINIHNIF = AGFOOEIJDHF?.MMCIMBBDCPD ?? default(KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF);
	}
}
