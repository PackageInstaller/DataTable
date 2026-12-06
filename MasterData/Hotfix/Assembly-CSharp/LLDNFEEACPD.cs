using UnityEngine;
using UnityEngine.UI;

public class LLDNFEEACPD : IDFDOGBMKJG
{
	public override void BPJPIHBMKKP(Transform CKFNLEDBAAG, bool MJCHDMEICGH = false)
	{
		Selectable componentInChildren = CKFNLEDBAAG.GetComponentInChildren<Selectable>();
		if (!(componentInChildren != null))
		{
			return;
		}
		foreach (Selectable item in MDOEPDEILIN.buttonBind)
		{
			if (item == componentInChildren)
			{
				HPLJKFPDDLE(componentInChildren, MJCHDMEICGH);
			}
		}
	}

	private void HFMPAFNLLOM()
	{
		if (MDOEPDEILIN.direction == IMEADKLDFMI.Vertical)
		{
			for (int i = 0; i < MDOEPDEILIN.buttonBind.Count; i++)
			{
				MDOEPDEILIN.buttonBind.get_Item(i).navigation = new Navigation
				{
					mode = (Navigation.Mode.Automatic | Navigation.Mode.Explicit),
					selectOnUp = ((i == 0) ? null : MDOEPDEILIN.buttonBind.get_Item(i - 1)),
					selectOnDown = ((i == MDOEPDEILIN.buttonBind.Count - 1) ? null : MDOEPDEILIN.buttonBind.get_Item(i + 1)),
					selectOnLeft = null,
					selectOnRight = null
				};
			}
		}
		else if (MDOEPDEILIN.direction == IMEADKLDFMI.Horizontal)
		{
			for (int j = 0; j < MDOEPDEILIN.buttonBind.Count; j++)
			{
				MDOEPDEILIN.buttonBind.get_Item(j).navigation = new Navigation
				{
					mode = (Navigation.Mode.Automatic | Navigation.Mode.Explicit),
					selectOnUp = null,
					selectOnDown = null,
					selectOnLeft = ((j == 0) ? null : MDOEPDEILIN.buttonBind.get_Item(j - 1)),
					selectOnRight = ((j == MDOEPDEILIN.buttonBind.Count - 1) ? null : MDOEPDEILIN.buttonBind.get_Item(j + 1))
				};
			}
		}
	}

	public override bool CIOHBKBLNPK(MonoBehaviour MMMFCJKPJBP, int JINOKPDFADM, int HIHDCPBDGDB)
	{
		if (MMMFCJKPJBP != null)
		{
			HPLJKFPDDLE(MMMFCJKPJBP);
			return true;
		}
		return LEHPLLBCMIO(JINOKPDFADM, HIHDCPBDGDB);
	}

	public override bool OEMJMBAPGAO()
	{
		if (PJEMKGCDFIG())
		{
			return true;
		}
		if (MDOEPDEILIN.firstSelect != null && MDOEPDEILIN.firstSelect.BAJNGKONOKI() && MDOEPDEILIN.firstSelect is GFButton && MDOEPDEILIN.buttonBind.Contains(MDOEPDEILIN.firstSelect as GFButton))
		{
			HPLJKFPDDLE(MDOEPDEILIN.firstSelect);
			return true;
		}
		for (int i = 0; i < MDOEPDEILIN.buttonBind.Count; i++)
		{
			Selectable selectable = MDOEPDEILIN.buttonBind.get_Item(i);
			if (selectable.BAJNGKONOKI())
			{
				HPLJKFPDDLE(selectable);
				break;
			}
		}
		return ICOGGLOKGGK() != null;
	}

	protected override void FAGHHFMMNLH(bool ADONHAJJFOE = false)
	{
		base.FAGHHFMMNLH();
		HFMPAFNLLOM();
	}

	public override bool OGELFBACAHG(Vector3 MJKKFAGFKPA)
	{
		float num = float.PositiveInfinity;
		Selectable selectable = null;
		for (int i = 0; i < MDOEPDEILIN.buttonBind.Count; i++)
		{
			Selectable selectable2 = MDOEPDEILIN.buttonBind.get_Item(i);
			if (selectable2.BAJNGKONOKI())
			{
				RectTransform obj = selectable2.transform as RectTransform;
				float sqrMagnitude = (obj.TransformPoint(obj.rect.center) - MJKKFAGFKPA).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					selectable = selectable2;
				}
			}
		}
		if (selectable != null)
		{
			HPLJKFPDDLE(selectable);
			return true;
		}
		return false;
	}

	public override EAHFCLCHNPL.PDGBGJBODJB IBAJPAAAHLK()
	{
		return EAHFCLCHNPL.PDGBGJBODJB.GFButtonGroupGridCore;
	}

	public override bool MNCIHCNFOFJ()
	{
		for (int num = MDOEPDEILIN.buttonBind.Count - 1; num >= 0; num--)
		{
			Selectable selectable = MDOEPDEILIN.buttonBind.get_Item(num);
			if (selectable.BAJNGKONOKI())
			{
				HPLJKFPDDLE(selectable);
				break;
			}
		}
		return ICOGGLOKGGK() != null;
	}

	private bool LEHPLLBCMIO(int JINOKPDFADM, int HIHDCPBDGDB)
	{
		if (ICOGGLOKGGK() != null && DDEFHOLDBOF())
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
}
