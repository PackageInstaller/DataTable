using UnityEngine;
using UnityEngine.UI;

public class PKCMNFEOLNO : IDFDOGBMKJG
{
	public override bool OEMJMBAPGAO()
	{
		return OEMJMBAPGAO(KFBOGODPCPH: false);
	}

	public override bool NDHADJJPAMN(int JINOKPDFADM, int HIHDCPBDGDB)
	{
		if (NGHOHKKMNAK == null || !NGHOHKKMNAK.isActiveAndEnabled)
		{
			return OEMJMBAPGAO();
		}
		Selectable selectable = null;
		int curSelectVirtualIndex = MDOEPDEILIN.curSelectVirtualIndex;
		if (BHHDFGNPJGE.BindScroll.vertical)
		{
			switch (HIHDCPBDGDB)
			{
			case -1:
				MDOEPDEILIN.curSelectVirtualIndex = Mathf.Clamp(MDOEPDEILIN.curSelectVirtualIndex - 1, 0, MDOEPDEILIN.virtualListNormal.NDHGHLJMJKB);
				break;
			case 1:
				MDOEPDEILIN.curSelectVirtualIndex = Mathf.Clamp(MDOEPDEILIN.curSelectVirtualIndex + 1, 0, MDOEPDEILIN.virtualListNormal.NDHGHLJMJKB);
				break;
			default:
				return false;
			}
		}
		if (BHHDFGNPJGE.BindScroll.horizontal)
		{
			switch (JINOKPDFADM)
			{
			case -1:
				MDOEPDEILIN.curSelectVirtualIndex = Mathf.Clamp(MDOEPDEILIN.curSelectVirtualIndex - 1, 0, MDOEPDEILIN.virtualListNormal.NDHGHLJMJKB);
				break;
			case 1:
				MDOEPDEILIN.curSelectVirtualIndex = Mathf.Clamp(MDOEPDEILIN.curSelectVirtualIndex + 1, 0, MDOEPDEILIN.virtualListNormal.NDHGHLJMJKB);
				break;
			default:
				return false;
			}
		}
		if (MDOEPDEILIN.curSelectVirtualIndex == curSelectVirtualIndex && NGHOHKKMNAK != null)
		{
			return false;
		}
		if (MDOEPDEILIN.curSelectVirtualIndex == MDOEPDEILIN.virtualListNormal.NDHGHLJMJKB)
		{
			MDOEPDEILIN.curSelectVirtualIndex = Mathf.Clamp(MDOEPDEILIN.curSelectVirtualIndex - 1, 0, 1061109567);
		}
		GameObject dNGMPHCIJAM = MDOEPDEILIN.virtualListNormal.EAOHFPOHKPH(MDOEPDEILIN.curSelectVirtualIndex).DNGMPHCIJAM;
		if (dNGMPHCIJAM == null)
		{
			return false;
		}
		HIDInputBindPage component = dNGMPHCIJAM.GetComponent<HIDInputBindPage>();
		if (component != null && component.BAJNGKONOKI())
		{
			HPLJKFPDDLE(component);
			return true;
		}
		selectable = dNGMPHCIJAM.GetComponentInChildren<Selectable>();
		if (selectable == null)
		{
			return LEHPLLBCMIO(JINOKPDFADM, HIHDCPBDGDB);
		}
		HPLJKFPDDLE(selectable);
		return true;
	}

	public override void EAJPPNFGPKC()
	{
		if (MDOEPDEILIN.virtualListNormal.EAOHFPOHKPH(MDOEPDEILIN.curSelectVirtualIndex).DNGMPHCIJAM == null)
		{
			MDOEPDEILIN.virtualListNormal.GBLMPMMILEK(MDOEPDEILIN.curSelectVirtualIndex);
		}
		MDOEPDEILIN.virtualListNormal.FCIDLIGNAAA(MDOEPDEILIN.virtualListNormal.EAOHFPOHKPH(MDOEPDEILIN.curSelectVirtualIndex).DNGMPHCIJAM.transform as RectTransform);
	}

	public override void AFKAKMADGHJ()
	{
		MDOEPDEILIN.virtualListNormal.BKCPODLAPDI += CGECMKLPJAO;
		MDOEPDEILIN.virtualListNormal.GMPGLIMNNPH += GCCDNBOHKMK;
	}

	private void GCCDNBOHKMK(int JFDBEBMJNEE)
	{
		if (!BHHDFGNPJGE.InUse)
		{
			return;
		}
		GameObject gameObject = MDOEPDEILIN.virtualListNormal.EAOHFPOHKPH(JFDBEBMJNEE)?.DNGMPHCIJAM;
		if (gameObject != null)
		{
			EBIKHOOHOCH();
			HIDInputBindPage component = gameObject.GetComponent<HIDInputBindPage>();
			if (component != null && component.BAJNGKONOKI())
			{
				HPLJKFPDDLE(component);
			}
			else
			{
				HPLJKFPDDLE(gameObject.GetComponentInChildren<Selectable>());
			}
		}
	}

	private bool OEMJMBAPGAO(bool KFBOGODPCPH)
	{
		if (BHHDFGNPJGE.isMemoryMode && BFDEPMFKDGP != null)
		{
			GameObject gameObject = MDOEPDEILIN.virtualListNormal.EAOHFPOHKPH(MDOEPDEILIN.curSelectVirtualIndex)?.DNGMPHCIJAM;
			if (gameObject != null && BFDEPMFKDGP.gameObject.transform.IsChildOf(gameObject.transform))
			{
				if (PJEMKGCDFIG())
				{
					return true;
				}
			}
			else
			{
				EBIKHOOHOCH();
				BFDEPMFKDGP = null;
			}
		}
		MDOEPDEILIN.curSelectVirtualIndex = 0;
		if (MDOEPDEILIN.virtualListNormal.NDHGHLJMJKB == 0)
		{
			return false;
		}
		GameObject dNGMPHCIJAM = MDOEPDEILIN.virtualListNormal.EAOHFPOHKPH(0).DNGMPHCIJAM;
		if (dNGMPHCIJAM == null)
		{
			MDOEPDEILIN.virtualListNormal.GBLMPMMILEK(0);
			if (!KFBOGODPCPH)
			{
				MDOEPDEILIN.virtualListNormal.OOBMAFNFHCM();
				MDOEPDEILIN.virtualListNormal.JGHIKIBDKHL();
			}
			dNGMPHCIJAM = MDOEPDEILIN.virtualListNormal.EAOHFPOHKPH(0).DNGMPHCIJAM;
			if (dNGMPHCIJAM == null)
			{
				return false;
			}
		}
		HIDInputBindPage component = dNGMPHCIJAM.GetComponent<HIDInputBindPage>();
		if (component != null && component.BAJNGKONOKI())
		{
			HPLJKFPDDLE(component);
			return true;
		}
		Selectable componentInChildren = dNGMPHCIJAM.GetComponentInChildren<Selectable>();
		if (componentInChildren == null)
		{
			return false;
		}
		HPLJKFPDDLE(componentInChildren);
		return NGHOHKKMNAK != null;
	}

	public override bool CIOHBKBLNPK(MonoBehaviour MMMFCJKPJBP, int JINOKPDFADM, int HIHDCPBDGDB)
	{
		return true;
	}

	protected override void FAGHHFMMNLH(bool ADONHAJJFOE = false)
	{
		base.FAGHHFMMNLH();
		if (MDOEPDEILIN.virtualListNormal == null)
		{
			MDOEPDEILIN.virtualListNormal = BHHDFGNPJGE.gameObject.GetComponent<VirtualList>();
		}
		MDOEPDEILIN.curSelectVirtualIndex = 0;
	}

	public override EAHFCLCHNPL.PDGBGJBODJB IBAJPAAAHLK()
	{
		return EAHFCLCHNPL.PDGBGJBODJB.VirtualListGridCore;
	}

	public override bool MNCIHCNFOFJ()
	{
		if (MDOEPDEILIN.virtualListNormal.NDHGHLJMJKB == 0)
		{
			return false;
		}
		MDOEPDEILIN.curSelectVirtualIndex = MDOEPDEILIN.virtualListNormal.NDHGHLJMJKB - 1;
		GameObject dNGMPHCIJAM = MDOEPDEILIN.virtualListNormal.EAOHFPOHKPH(MDOEPDEILIN.curSelectVirtualIndex).DNGMPHCIJAM;
		if (dNGMPHCIJAM == null)
		{
			return false;
		}
		HIDInputBindPage component = dNGMPHCIJAM.GetComponent<HIDInputBindPage>();
		if (component != null && component.BAJNGKONOKI())
		{
			HPLJKFPDDLE(component);
			return true;
		}
		Selectable componentInChildren = dNGMPHCIJAM.GetComponentInChildren<Selectable>();
		if (componentInChildren == null)
		{
			return false;
		}
		HPLJKFPDDLE(componentInChildren);
		return NGHOHKKMNAK != null;
	}

	private void CGECMKLPJAO()
	{
		MDOEPDEILIN.curSelectVirtualIndex = 0;
		EBIKHOOHOCH();
		BFDEPMFKDGP = null;
		if (BHHDFGNPJGE.InUse)
		{
			OEMJMBAPGAO(KFBOGODPCPH: true);
		}
	}

	private bool LEHPLLBCMIO(int JINOKPDFADM, int HIHDCPBDGDB)
	{
		if (NGHOHKKMNAK != null)
		{
			switch (BHHDFGNPJGE.groupDirection)
			{
			case NEEPHDOAPOP.Automatic:
				switch (JINOKPDFADM)
				{
				case 1:
					return OEMJMBAPGAO();
				case -1:
					return MNCIHCNFOFJ();
				}
				break;
			case NEEPHDOAPOP.Horizontal:
				switch (JINOKPDFADM)
				{
				case 1:
					return OEMJMBAPGAO();
				case -1:
					return MNCIHCNFOFJ();
				}
				break;
			case NEEPHDOAPOP.Vertical:
				switch (HIHDCPBDGDB)
				{
				case 1:
					return OEMJMBAPGAO();
				case -1:
					return MNCIHCNFOFJ();
				}
				break;
			}
		}
		return false;
	}

	protected override void EANFJGHKCNK()
	{
		if (MDOEPDEILIN != null && MDOEPDEILIN.virtualList != null)
		{
			MDOEPDEILIN.virtualList.BKCPODLAPDI -= CGECMKLPJAO;
			MDOEPDEILIN.virtualList.GMPGLIMNNPH -= GCCDNBOHKMK;
		}
	}
}
