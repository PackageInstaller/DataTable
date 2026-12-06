using CommonFrameWork;
using Framework.Model;
using LogEngine;
using UnityEngine;

public class BEKOAPLJOFP : BAHDIBOHMNH
{
	private GameObject HENCMHNKEOP;

	private GameObject MNANDDDKJII;

	private GameObject BCHIDIBKMJB;

	private GameObject OCPHLCEEHLN;

	private HBNAENDIDKG CLAMPOHNBPD;

	public override void BGEOHDGJPOC()
	{
		if (BCHIDIBKMJB != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BCHIDIBKMJB);
		}
		BCHIDIBKMJB = null;
		EMEEPMDBPBI = null;
		base.BGEOHDGJPOC();
	}

	public void OJKBDANOAGH()
	{
		if (CDKBAECEPIN == 0)
		{
			if (BCHIDIBKMJB != null)
			{
				BCHIDIBKMJB.SetActive(value: false);
			}
			return;
		}
		EJNIMGOPKGL dataById = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(CDKBAECEPIN);
		AGOJPOMBPDK aGOJPOMBPDK = (AGOJPOMBPDK)CLAMPOHNBPD.FMBAAGGNHHN;
		if (BCHIDIBKMJB == null)
		{
			BCHIDIBKMJB = Singleton<JIHMNDGPNMF>.Instance.GMPKOEHJFDB(dataById.GCHBLPNDOLC);
		}
		if (BCHIDIBKMJB == null)
		{
			return;
		}
		LODCustomGroup component = ADEEMNGBBNB.GetComponent<LODCustomGroup>();
		if (CLAMPOHNBPD.JLDINKFOIDK == 2)
		{
			CMHOPOPCEID.ENLBOFHCEDO(ADEEMNGBBNB, BCHIDIBKMJB, KAEODKBHCMG: false);
			if (component != null)
			{
				component.MLMEEEDKBPA(DEGIKJNDPNE: true);
			}
		}
		else
		{
			_ = CLPIBAHMDDP;
			if (aGOJPOMBPDK == AGOJPOMBPDK.eLeft)
			{
				Transform transform = EMEEPMDBPBI.EDMBEPIGOKE(PIMILFHPNJI.LeftHandNode);
				if (transform != null)
				{
					BCHIDIBKMJB.transform.parent = transform;
					BCHIDIBKMJB.transform.localPosition = Vector3.zero;
					BCHIDIBKMJB.transform.localRotation = Quaternion.identity;
				}
				else
				{
					LoggerHelper.Error("错误的父节点！");
				}
			}
			if (aGOJPOMBPDK == AGOJPOMBPDK.eRight)
			{
				Transform transform2 = EMEEPMDBPBI.EDMBEPIGOKE(PIMILFHPNJI.RightHandNode);
				if (transform2 != null)
				{
					BCHIDIBKMJB.transform.parent = transform2;
					BCHIDIBKMJB.transform.localPosition = Vector3.zero;
					BCHIDIBKMJB.transform.localRotation = Quaternion.identity;
				}
				else
				{
					LoggerHelper.Error("错误的父节点！");
				}
			}
		}
		component.FOILKELLMPC(0);
	}

	private void FBBFJLLKHJB()
	{
		if (ADEEMNGBBNB == null)
		{
			ADEEMNGBBNB = Singleton<JIHMNDGPNMF>.Instance.AMNIODKKPKG(CLPIBAHMDDP);
			EMEEPMDBPBI = ADEEMNGBBNB.GetComponent<ModelLgpBehaviour>();
		}
	}

	public BEKOAPLJOFP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected override void GHHMGPGKEBD()
	{
		base.GHHMGPGKEBD();
		CLAMPOHNBPD = HOMJKCMHFCE.NMLFEMACNPN(GHOANJEJADK);
		if (CLAMPOHNBPD != null)
		{
			CLPIBAHMDDP = CLAMPOHNBPD.OIHEGFCFBPG;
		}
		else
		{
			LoggerHelper.Error("missing item from [Table]: model_config tableId:" + GHOANJEJADK);
		}
		FBBFJLLKHJB();
		if (CDKBAECEPIN != 0)
		{
			OJKBDANOAGH();
		}
	}

	public void FBONDMCBEFB()
	{
	}

	public void LKBIBIOLBCO()
	{
	}
}
