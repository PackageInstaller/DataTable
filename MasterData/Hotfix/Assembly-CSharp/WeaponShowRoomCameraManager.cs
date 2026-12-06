using UnityEngine;

public class WeaponShowRoomCameraManager : MonoBehaviour
{
	public enum MJANEJMEDFA
	{
		None,
		Preview,
		Edit
	}

	private GameObject MKNEBOECPAG;

	private Camera IGDNDKGPKKB;

	private Transform AGIMNELEGPO;

	private Transform HILLNBABAFL;

	public Transform IJNDLEDCBNI(MJANEJMEDFA CACHKLOOJCP)
	{
		return CACHKLOOJCP switch
		{
			MJANEJMEDFA.None => null, 
			MJANEJMEDFA.Preview => AGIMNELEGPO, 
			MJANEJMEDFA.Edit => HILLNBABAFL, 
			_ => null, 
		};
	}

	public void JLKCLNKNGPK(GameObject GCMJDPMOHGA)
	{
		MKNEBOECPAG = GCMJDPMOHGA;
		if (null == AGIMNELEGPO)
		{
			AGIMNELEGPO = MKNEBOECPAG.transform.Find("_Environment/Showroom/CameraPos/CameraVMCameraPreview");
		}
		if (null == HILLNBABAFL)
		{
			HILLNBABAFL = MKNEBOECPAG.transform.Find("_Environment/Showroom/CameraPos/CameraVMCameraEdit");
		}
		if (null == IGDNDKGPKKB)
		{
			Transform transform = MKNEBOECPAG.transform.Find("_Environment/Showroom/Camera");
			if (null != transform)
			{
				IGDNDKGPKKB = transform.GetComponent<Camera>();
			}
		}
		if (null != IGDNDKGPKKB)
		{
			IGDNDKGPKKB.KJKHOEOBEPE(JLDANEKNAAH: false);
			IGDNDKGPKKB.gameObject.GGIKAPJFCNL<CameraLetterboxMono>();
		}
	}

	public void PKMCADKMLAF(MJANEJMEDFA CACHKLOOJCP)
	{
		AGIMNELEGPO.KJKHOEOBEPE(CACHKLOOJCP == MJANEJMEDFA.Preview);
		HILLNBABAFL.KJKHOEOBEPE(CACHKLOOJCP == MJANEJMEDFA.Edit);
		IGDNDKGPKKB.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public WeaponShowRoomCameraManager()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
