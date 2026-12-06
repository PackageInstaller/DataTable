using System;
using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class ListItem12 : MonoBehaviour
{
	public Text mText;

	public GameObject mArrow;

	public Button mButton;

	private int ONDNEADKFGP = -1;

	private Action<int> CKLFMGOPPOF;

	public int CLLCFFKOKAA => ONDNEADKFGP;

	private void IHGNPBHIKJO()
	{
		if (CKLFMGOPPOF != null)
		{
			CKLFMGOPPOF(ONDNEADKFGP);
		}
	}

	public void FKMOPLFDHKC(Action<int> EOJDKAKHHMD)
	{
		CKLFMGOPPOF = EOJDKAKHHMD;
	}

	public void AGBIEHDPONB(int HPBIOLAPECE, bool NLHCIPFCDDI)
	{
		ONDNEADKFGP = HPBIOLAPECE;
		GFFJJHGALAB(NLHCIPFCDDI);
	}

	public void GFFJJHGALAB(bool NLHCIPFCDDI)
	{
		if (NLHCIPFCDDI)
		{
			mArrow.transform.localEulerAngles = new Vector3(0f, 0f, -90f);
		}
		else
		{
			mArrow.transform.localEulerAngles = new Vector3(0f, 0f, 90f);
		}
	}

	public void LPGHBBNLIFA()
	{
		mButton.onClick.AddListener(IHGNPBHIKJO);
	}
}
