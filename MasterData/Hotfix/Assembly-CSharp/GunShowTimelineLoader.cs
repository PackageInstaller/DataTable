using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class GunShowTimelineLoader : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class MNLKKJKFIHJ
	{
		public GunShowTimelineLoader _003C_003E4__this;

		public Action<GameObject> callback;

		public MNLKKJKFIHJ()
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

		internal void FMDIOKHDIFN(string s, UnityEngine.Object o, object arg3)
		{
			if ((bool)_003C_003E4__this.FGDCAIHGMAF)
			{
				_003C_003E4__this.MKJOINCKEAD();
			}
			_003C_003E4__this.FGDCAIHGMAF = (GameObject)o;
			LODCustomGroup[] componentsInChildren = _003C_003E4__this.FGDCAIHGMAF.GetComponentsInChildren<LODCustomGroup>();
			foreach (LODCustomGroup obj in componentsInChildren)
			{
				obj.MLMEEEDKBPA(DEGIKJNDPNE: true);
				obj.FMIGCLBEFLP(0, BOGLNCMNGGG: false);
				obj.FOILKELLMPC(0, EEHMCOEDBDI: true);
			}
			_003C_003E4__this.FGDCAIHGMAF.SetActive(value: false);
			callback?.Invoke(_003C_003E4__this.FGDCAIHGMAF);
		}
	}

	private GameObject FGDCAIHGMAF;

	public Action callBeforeTimeline;

	public void MKJOINCKEAD()
	{
		if (FGDCAIHGMAF != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(FGDCAIHGMAF);
			FGDCAIHGMAF = null;
		}
	}

	public GunShowTimelineLoader()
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

	public void KLFPHPCMAOF(string OICLNGFHCKK, Action<GameObject> JJKNCOLEFOO)
	{
		MNLKKJKFIHJ CS_0024_003C_003E8__locals9 = new MNLKKJKFIHJ();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.callback = JJKNCOLEFOO;
		callBeforeTimeline?.Invoke();
		MKJOINCKEAD();
		Singleton<JIHMNDGPNMF>.Instance.HLKMMMMJFMK(OICLNGFHCKK, (string s, UnityEngine.Object o, object arg3) =>
		{
			if ((bool)CS_0024_003C_003E8__locals9._003C_003E4__this.FGDCAIHGMAF)
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.MKJOINCKEAD();
			}
			CS_0024_003C_003E8__locals9._003C_003E4__this.FGDCAIHGMAF = (GameObject)o;
			LODCustomGroup[] componentsInChildren = CS_0024_003C_003E8__locals9._003C_003E4__this.FGDCAIHGMAF.GetComponentsInChildren<LODCustomGroup>();
			foreach (LODCustomGroup obj in componentsInChildren)
			{
				obj.MLMEEEDKBPA(DEGIKJNDPNE: true);
				obj.FMIGCLBEFLP(0, BOGLNCMNGGG: false);
				obj.FOILKELLMPC(0, EEHMCOEDBDI: true);
			}
			CS_0024_003C_003E8__locals9._003C_003E4__this.FGDCAIHGMAF.SetActive(value: false);
			CS_0024_003C_003E8__locals9.callback?.Invoke(CS_0024_003C_003E8__locals9._003C_003E4__this.FGDCAIHGMAF);
		}, transform);
	}
}
