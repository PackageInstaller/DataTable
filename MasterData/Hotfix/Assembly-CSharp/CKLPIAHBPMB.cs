using System;
using System.Collections.Generic;
using AVG3DSystem;
using LogEngine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CKLPIAHBPMB
{
	public enum IJKFGJDLBMN
	{
		Normal,
		PowerSaving
	}

	private AVG3DEngine KABEFJGNOMD;

	private IJKFGJDLBMN HBEPEKGAIDO;

	private List<GameObject> CPIOEAILMLD = new List<GameObject>();

	private Scene GAIJCGKOOKH;

	private static Camera KPADMDOFCMJ;

	private Dictionary<IJKFGJDLBMN, Action> LLEBAFIPLHO = new Dictionary<IJKFGJDLBMN, Action>
	{
		{
			IJKFGJDLBMN.Normal,
			PJJAMMOMIAE
		},
		{
			IJKFGJDLBMN.PowerSaving,
			IFDKDJGMLFA
		}
	};

	public AVG3DEngine AFCNKFAELJK => KABEFJGNOMD;

	public IJKFGJDLBMN IJDCELPFKJH => HBEPEKGAIDO;

	public void NIJCKENBIHJ()
	{
		LPIHJHAMCGK(IJKFGJDLBMN.Normal);
		KPADMDOFCMJ = null;
	}

	private static void PJJAMMOMIAE()
	{
		LoggerHelper.Info("[AVG3D] AVG3DBatteryManager NormalBatteryAction.");
		Camera kPADMDOFCMJ = KPADMDOFCMJ;
		if (kPADMDOFCMJ == null)
		{
			LoggerHelper.Error("[AVG3D] AVG3DBatteryManager NormalBatteryAction vCamBrain == null.");
			return;
		}
		kPADMDOFCMJ.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.HIENJGPMOIE.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void LPIHJHAMCGK(IJKFGJDLBMN JNKCNNNOIMC)
	{
		if (!KABEFJGNOMD.PKDGPAJBEAC || HBEPEKGAIDO == JNKCNNNOIMC)
		{
			return;
		}
		HBEPEKGAIDO = JNKCNNNOIMC;
		if (!LLEBAFIPLHO.ContainsKey(HBEPEKGAIDO))
		{
			return;
		}
		if (KPADMDOFCMJ == null)
		{
			GAIJCGKOOKH = SceneManager.GetActiveScene();
			GAIJCGKOOKH.GetRootGameObjects(CPIOEAILMLD);
			SceneManager.SetActiveScene(GAIJCGKOOKH);
			foreach (GameObject item in CPIOEAILMLD)
			{
				string name = item.name;
				if (name == "Camera")
				{
					KPADMDOFCMJ = item.GetComponent<Camera>();
				}
			}
		}
		LLEBAFIPLHO.get_Item(HBEPEKGAIDO)();
	}

	private static void IFDKDJGMLFA()
	{
		LoggerHelper.Info("[AVG3D] AVG3DBatteryManager PowerSavingBatteryAction.");
		Camera kPADMDOFCMJ = KPADMDOFCMJ;
		if (kPADMDOFCMJ == null)
		{
			LoggerHelper.Error("[AVG3D] AVG3DBatteryManager PowerSavingBatteryAction vCamBrain == null.");
			return;
		}
		kPADMDOFCMJ.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.HIENJGPMOIE.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public CKLPIAHBPMB(AVG3DEngine KABEFJGNOMD)
	{
		this.KABEFJGNOMD = KABEFJGNOMD;
	}
}
