using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using XLua.LuaUiBind;

public class ADIALGKJJMI : global::PHEDIINGBNG<KOFFBNHDFKM>
{
	private const string BOLAOGLANID = "ES/ESComTipItem.prefab";

	private const float MBHOPDHCPBK = 1.5f;

	private ScrollListChild BPBNPJJHEKA;

	private readonly Dictionary<Transform, CPHJCKOBDKF> OFMGFJBNICC = new Dictionary<Transform, CPHJCKOBDKF>();

	private AJKNCHEJGEA NHOOJIMIECP;

	public override bool AFFJPPPMDLD
	{
		get
		{
			if (HKHNLOMKDMN != null)
			{
				return BPBNPJJHEKA != null;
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
				return NHOOJIMIECP != null;
			}
			return false;
		}
	}

	private void EOOILBHNIHH()
	{
		if (BPBNPJJHEKA.PGCCFJPCIPJ().Count <= 0)
		{
			return;
		}
		NHOOJIMIECP = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object NAPOICNDPCB) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)((uint[])/*Error near IL_0004: Stack underflow*/)[(object)null])
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
	}

	public override void BNMIMODLHDJ()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)((uint[])/*Error near IL_0004: Stack underflow*/)[(object)null])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void MHEEICBDOEE()
	{
		FPGHIMIMOON();
		foreach (CPHJCKOBDKF value in OFMGFJBNICC.Values)
		{
			value?.MHEEICBDOEE();
		}
		OFMGFJBNICC.Clear();
		BPBNPJJHEKA = null;
		base.MHEEICBDOEE();
	}

	public override void ELEAJOIOPDL()
	{
	}

	public void AJEODGCDBDF(IDFCKGJCCBC DMLAAAJAFLL)
	{
		if (AFFJPPPMDLD && DMLAAAJAFLL != null)
		{
			FPGHIMIMOON();
			LOBEDPJOEFM(DMLAAAJAFLL);
			EOOILBHNIHH();
		}
	}

	public void IHFGDHGIMHD(IList<IDFCKGJCCBC> DMLAAAJAFLL)
	{
		if (!AFFJPPPMDLD || DMLAAAJAFLL == null || DMLAAAJAFLL.Count == 0)
		{
			return;
		}
		FPGHIMIMOON();
		foreach (IDFCKGJCCBC item in DMLAAAJAFLL)
		{
			if (item != null)
			{
				LOBEDPJOEFM(item);
			}
		}
		EOOILBHNIHH();
	}

	public ADIALGKJJMI(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
	}

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "ES/ESComTipItem.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		if (!(HKHNLOMKDMN == null))
		{
			HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.NPPKNPJMJNP.transform, worldPositionStays: false);
			NBDCJEFOPML = HKHNLOMKDMN.transform;
			LuaBindingNew component = HKHNLOMKDMN.GetComponent<LuaBindingNew>();
			BPBNPJJHEKA = ((component != null) ? component.GMBACJEEACH<ScrollListChild>("mScrollListChild") : null);
		}
	}

	public override bool FJCKNDEFDKB(KOFFBNHDFKM DMLAAAJAFLL)
	{
		if (!AFFJPPPMDLD || !DHGFHPBEKHN.CCIKDEADFFH || DMLAAAJAFLL?.JIFEBAJMEEG == null || DMLAAAJAFLL.JIFEBAJMEEG.Count == 0)
		{
			return false;
		}
		IHFGDHGIMHD(DMLAAAJAFLL.JIFEBAJMEEG);
		return OFBIOILPPGM;
	}

	public override void ANHEPEABKHK()
	{
	}

	private void LOBEDPJOEFM(IDFCKGJCCBC DMLAAAJAFLL)
	{
		Transform transform = BPBNPJJHEKA.JBJILGPFMHJ();
		if (!(transform == null))
		{
			if (!OFMGFJBNICC.TryGetValue(transform, out var value) || value == null)
			{
				value = new CPHJCKOBDKF(transform);
				OFMGFJBNICC.set_Item(transform, value);
			}
			value.AGHHMENBCAK(IDJOLHPECMD: true);
			value.OOBMAFNFHCM(DMLAAAJAFLL);
			transform.SetAsLastSibling();
		}
	}

	[CompilerGenerated]
	private void CAALNKGDPMH(object NAPOICNDPCB)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)((uint[])/*Error near IL_0004: Stack underflow*/)[(object)null])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void BCHALHMDDGC()
	{
		AJEODGCDBDF(JPCDKDEOKMG?.IDFCKGJCCBC);
	}

	public override void EDAMPKILDOB(int JFDBEBMJNEE)
	{
	}

	private void FPGHIMIMOON()
	{
		NHOOJIMIECP?.OFCHJEBIIKP();
		NHOOJIMIECP = null;
		if (BPBNPJJHEKA != null)
		{
			BPBNPJJHEKA.PNIJEOPHBEE();
		}
	}
}
