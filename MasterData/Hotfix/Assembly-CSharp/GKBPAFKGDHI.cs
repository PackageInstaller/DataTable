using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GKBPAFKGDHI
{
	private GFToggle BNPBMFCMPDL;

	private Transform HNGPCDBALEO;

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		BNPBMFCMPDL.gameObject.SetActive(ECACABAAFDJ);
		if (!(HNGPCDBALEO != null))
		{
			return;
		}
		HNGPCDBALEO.gameObject.SetActive(ECACABAAFDJ);
		Transform parent = HNGPCDBALEO.parent;
		if (!(parent == null))
		{
			GFToggle component = parent.GetComponent<GFToggle>();
			if (!(component == null))
			{
				component.interactable = ECACABAAFDJ;
			}
		}
	}

	public void GIDNNCFDGLB(GFToggle BNPBMFCMPDL, Transform HNGPCDBALEO)
	{
		this.BNPBMFCMPDL = BNPBMFCMPDL;
		this.HNGPCDBALEO = HNGPCDBALEO;
	}

	public GKBPAFKGDHI()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void KFEHMMKEJLO(UnityAction<bool> JJKNCOLEFOO)
	{
		BNPBMFCMPDL.LIBEDOBEFKF();
		BNPBMFCMPDL.onValueChanged.AddListener(JJKNCOLEFOO);
	}

	public void NEKENOLFAJM(bool OLNJLCGMCGL)
	{
		if (BNPBMFCMPDL.isOn != OLNJLCGMCGL)
		{
			BNPBMFCMPDL.SetIsOnWithoutNotify(OLNJLCGMCGL);
			BNPBMFCMPDL.onValueChanged.Invoke(OLNJLCGMCGL);
		}
	}
}
