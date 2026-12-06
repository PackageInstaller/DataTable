using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using XLua.LuaUiBind;

public class OHKNCEMKGEE : global::PHEDIINGBNG<JDGNCBIHCGA>
{
	private const string BOLAOGLANID = "ES/Main/ESMainHit.prefab";

	private const float MBHOPDHCPBK = 0.24f;

	private Animator IIELBLPBLKC;

	private AJKNCHEJGEA FHCJNMMGIFO;

	public override bool AFFJPPPMDLD
	{
		get
		{
			if (HKHNLOMKDMN != null)
			{
				return IIELBLPBLKC != null;
			}
			return false;
		}
	}

	public override bool OFBIOILPPGM
	{
		get
		{
			if (AFFJPPPMDLD)
			{
				return FHCJNMMGIFO != null;
			}
			return false;
		}
	}

	public override void MHEEICBDOEE()
	{
		BNMIMODLHDJ();
		IIELBLPBLKC = null;
		base.MHEEICBDOEE();
	}

	public OHKNCEMKGEE()
		: base(new IMPPAIPJKPA())
	{
	}

	public override bool FJCKNDEFDKB(JDGNCBIHCGA DMLAAAJAFLL)
	{
		if (!AFFJPPPMDLD || DMLAAAJAFLL == null)
		{
			return false;
		}
		FHCJNMMGIFO?.OFCHJEBIIKP();
		HKHNLOMKDMN.KJKHOEOBEPE(JLDANEKNAAH: true);
		IIELBLPBLKC.SetTrigger("Hit");
		FHCJNMMGIFO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.24f, (object NAPOICNDPCB) =>
		{
			BNMIMODLHDJ();
		});
		return true;
	}

	protected override void FAGHHFMMNLH()
	{
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("ES/Main/ESMainHit.prefab");
		if (!(HKHNLOMKDMN == null))
		{
			HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.NPPKNPJMJNP.transform, worldPositionStays: false);
			NBDCJEFOPML = HKHNLOMKDMN.transform;
			LuaBindingNew component = HKHNLOMKDMN.GetComponent<LuaBindingNew>();
			IIELBLPBLKC = ((component != null) ? component.GMBACJEEACH<Animator>("mAni_Root") : null);
			HKHNLOMKDMN.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public override void BNMIMODLHDJ()
	{
		FHCJNMMGIFO?.OFCHJEBIIKP();
		FHCJNMMGIFO = null;
		HKHNLOMKDMN.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	[CompilerGenerated]
	private void DCNBGMFLNGK(object NAPOICNDPCB)
	{
		BNMIMODLHDJ();
	}
}
