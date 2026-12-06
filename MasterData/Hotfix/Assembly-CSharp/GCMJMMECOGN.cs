using UnityEngine;
using UnityEngine.UI;

public class GCMJMMECOGN : IDFDOGBMKJG
{
	public override bool MNCIHCNFOFJ()
	{
		if (MDOEPDEILIN.virtualList.NDHGHLJMJKB == 0)
		{
			return false;
		}
		MDOEPDEILIN.curSelectVirtualIndex = MDOEPDEILIN.virtualList.NDHGHLJMJKB - 1;
		GameObject gameObject = MDOEPDEILIN.virtualList.NBLENEFDOAL(MDOEPDEILIN.curSelectVirtualIndex);
		if (gameObject == null)
		{
			return false;
		}
		HIDInputBindPage component = gameObject.GetComponent<HIDInputBindPage>();
		if (component != null && component.BAJNGKONOKI())
		{
			HPLJKFPDDLE(component);
			return true;
		}
		Selectable componentInChildren = gameObject.GetComponentInChildren<Selectable>();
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

	public override void AFKAKMADGHJ()
	{
		MDOEPDEILIN.virtualList.BKCPODLAPDI += CGECMKLPJAO;
		MDOEPDEILIN.virtualList.GMPGLIMNNPH += GCCDNBOHKMK;
	}

	protected override void FAGHHFMMNLH(bool ADONHAJJFOE = false)
	{
		if (MDOEPDEILIN.virtualList == null)
		{
			MDOEPDEILIN.virtualList = BHHDFGNPJGE.gameObject.GetComponent<VirtualListEx>();
		}
		MDOEPDEILIN.curSelectVirtualIndex = 0;
	}

	public override EAHFCLCHNPL.PDGBGJBODJB IBAJPAAAHLK()
	{
		return EAHFCLCHNPL.PDGBGJBODJB.VirtualListExGridCore;
	}

	public override void EAJPPNFGPKC()
	{
		if (MDOEPDEILIN.virtualList.NBLENEFDOAL(MDOEPDEILIN.curSelectVirtualIndex) == null)
		{
			MDOEPDEILIN.virtualList.CHMBEHKCGJE(MDOEPDEILIN.curSelectVirtualIndex);
		}
		GameObject gameObject = MDOEPDEILIN.virtualList.NBLENEFDOAL(MDOEPDEILIN.curSelectVirtualIndex);
		if ((bool)gameObject)
		{
			MDOEPDEILIN.virtualList.FCIDLIGNAAA(gameObject.transform as RectTransform);
		}
	}

	public override bool NDHADJJPAMN(int JINOKPDFADM, int HIHDCPBDGDB)
	{
		if (NGHOHKKMNAK == null || !NGHOHKKMNAK.isActiveAndEnabled)
		{
			return OEMJMBAPGAO();
		}
		Selectable selectable = null;
		int curSelectVirtualIndex = MDOEPDEILIN.curSelectVirtualIndex;
		if (MDOEPDEILIN.virtualList.vertical)
		{
			switch (HIHDCPBDGDB)
			{
			case -1:
				MDOEPDEILIN.curSelectVirtualIndex = Mathf.Clamp(MDOEPDEILIN.curSelectVirtualIndex - 1, 0, MDOEPDEILIN.virtualList.NDHGHLJMJKB);
				break;
			case 1:
				MDOEPDEILIN.curSelectVirtualIndex = Mathf.Clamp(MDOEPDEILIN.curSelectVirtualIndex + 1, 0, MDOEPDEILIN.virtualList.NDHGHLJMJKB);
				break;
			default:
				return false;
			}
		}
		if (MDOEPDEILIN.virtualList.horizontal)
		{
			switch (JINOKPDFADM)
			{
			case -1:
				MDOEPDEILIN.curSelectVirtualIndex = Mathf.Clamp(MDOEPDEILIN.curSelectVirtualIndex - 1, 0, MDOEPDEILIN.virtualList.NDHGHLJMJKB);
				break;
			case 1:
				MDOEPDEILIN.curSelectVirtualIndex = Mathf.Clamp(MDOEPDEILIN.curSelectVirtualIndex + 1, 0, MDOEPDEILIN.virtualList.NDHGHLJMJKB);
				break;
			default:
				return false;
			}
		}
		if (MDOEPDEILIN.curSelectVirtualIndex == curSelectVirtualIndex && NGHOHKKMNAK != null)
		{
			return false;
		}
		if (MDOEPDEILIN.curSelectVirtualIndex == MDOEPDEILIN.virtualList.NDHGHLJMJKB)
		{
			MDOEPDEILIN.curSelectVirtualIndex = Mathf.Clamp(MDOEPDEILIN.curSelectVirtualIndex - 1, 0, 1061109567);
		}
		GameObject gameObject = MDOEPDEILIN.virtualList.NBLENEFDOAL(MDOEPDEILIN.curSelectVirtualIndex);
		if (gameObject == null)
		{
			BHHDFGNPJGE.NMFIGDMPGNI();
			return OEMJMBAPGAO();
		}
		HIDInputBindPage component = gameObject.GetComponent<HIDInputBindPage>();
		if (component != null && component.BAJNGKONOKI())
		{
			HPLJKFPDDLE(component);
			return true;
		}
		selectable = gameObject.GetComponentInChildren<Selectable>();
		if (selectable == null)
		{
			return LEHPLLBCMIO(JINOKPDFADM, HIHDCPBDGDB);
		}
		HPLJKFPDDLE(selectable);
		return true;
	}

	private bool LEHPLLBCMIO(int JINOKPDFADM, int HIHDCPBDGDB)
	{
		if (NGHOHKKMNAK != null && DDEFHOLDBOF())
		{
			switch (BHHDFGNPJGE.groupDirection)
			{
			case NEEPHDOAPOP.Automatic:
				switch (JINOKPDFADM)
				{
				case 1:
					BFDEPMFKDGP = null;
					return OEMJMBAPGAO();
				case -1:
					return MNCIHCNFOFJ();
				}
				break;
			case NEEPHDOAPOP.Horizontal:
				switch (JINOKPDFADM)
				{
				case 1:
					BFDEPMFKDGP = null;
					return OEMJMBAPGAO();
				case -1:
					return MNCIHCNFOFJ();
				}
				break;
			case NEEPHDOAPOP.Vertical:
				switch (HIHDCPBDGDB)
				{
				case 1:
					BFDEPMFKDGP = null;
					return OEMJMBAPGAO();
				case -1:
					return MNCIHCNFOFJ();
				}
				break;
			}
		}
		return false;
	}

	private bool OEMJMBAPGAO(bool KFBOGODPCPH)
	{
		if (BHHDFGNPJGE.isMemoryMode && BFDEPMFKDGP != null)
		{
			GameObject gameObject = MDOEPDEILIN.virtualList.NBLENEFDOAL(MDOEPDEILIN.curSelectVirtualIndex);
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
		if (MDOEPDEILIN.virtualList.NDHGHLJMJKB == 0)
		{
			return false;
		}
		GameObject gameObject2 = MDOEPDEILIN.virtualList.NBLENEFDOAL(0);
		if (gameObject2 == null)
		{
			if (MDOEPDEILIN.virtualList.vertical)
			{
				MDOEPDEILIN.virtualList.verticalNormalizedPosition = 1f;
			}
			else
			{
				MDOEPDEILIN.virtualList.horizontalNormalizedPosition = 0f;
			}
			if (!KFBOGODPCPH)
			{
				MDOEPDEILIN.virtualList.OOBMAFNFHCM();
				MDOEPDEILIN.virtualList.JGHIKIBDKHL();
			}
			EBIKHOOHOCH();
			gameObject2 = MDOEPDEILIN.virtualList.NBLENEFDOAL(0);
			if (gameObject2 == null)
			{
				return false;
			}
		}
		HIDInputBindPage component = gameObject2.GetComponent<HIDInputBindPage>();
		if (component != null && component.BAJNGKONOKI())
		{
			HPLJKFPDDLE(component);
			return true;
		}
		Selectable componentInChildren = gameObject2.GetComponentInChildren<Selectable>();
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

	public override bool OEMJMBAPGAO()
	{
		return OEMJMBAPGAO(KFBOGODPCPH: false);
	}

	protected override void EANFJGHKCNK()
	{
		if (MDOEPDEILIN != null && MDOEPDEILIN.virtualList != null)
		{
			MDOEPDEILIN.virtualList.BKCPODLAPDI -= CGECMKLPJAO;
			MDOEPDEILIN.virtualList.GMPGLIMNNPH -= GCCDNBOHKMK;
		}
	}

	private void GCCDNBOHKMK(int JFDBEBMJNEE)
	{
		if (!BHHDFGNPJGE.InUse)
		{
			return;
		}
		GameObject gameObject = MDOEPDEILIN.virtualList.NBLENEFDOAL(JFDBEBMJNEE);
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
}
