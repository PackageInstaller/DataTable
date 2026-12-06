using System;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class VoiceSelectionDialog_Gamepad : MonoBehaviour
{
	private const string ENIDAIMBMFK = "Root/GrpDialog/GrpAction/BtnConfirm/Btn_Confirm";

	private const string GJNNIPBEKDI = "Root/GrpDialog/GrpAction_PS";

	private const string EPFPEBAODJN = "Root/GrpDialog/GrpCenter";

	private const string ENEFIOBGBGI = "Root/GrpDialog/GrpAction_PS/BtnConfirm_PS";

	private Button EFLKPKGDCPF;

	private Transform IHGEFGHPPOC;

	private Transform JJHKIFIPJOD;

	private Transform IKNGACGPNPC;

	private PSGamepadButton LAFKKELAGDP;

	private PSGamepadNavigable ODDLGPEOPGF;

	private NHOHAMCHPIJ MOOIAKONNFG = NHOHAMCHPIJ.MessageBox;

	private JADKFKFGOGA DILPKFHPBJG = JADKFKFGOGA.Cross;

	private NoHotFixGamepadPage LHKIBIICEFP;

	private void Awake()
	{
		if (!KBEBLHEANKM.JMCMDBIOGOP())
		{
			return;
		}
		try
		{
			NDLPBGGFIIO.LMOMABHBDPI();
			EFLKPKGDCPF = transform.Find("Root/GrpDialog/GrpAction/BtnConfirm/Btn_Confirm").GetComponent<Button>();
			IHGEFGHPPOC = transform.Find("Root/GrpDialog/GrpAction_PS");
			IKNGACGPNPC = transform.Find("Root/GrpDialog/GrpCenter");
			JJHKIFIPJOD = transform.Find("Root/GrpDialog/GrpAction_PS/BtnConfirm_PS");
			NoHotFixGamepadPage component = gameObject.GetComponent<NoHotFixGamepadPage>();
			if (component != null)
			{
				UnityEngine.Object.DestroyImmediate(component);
			}
			LHKIBIICEFP = gameObject.GGIKAPJFCNL<NoHotFixGamepadPage>();
			LHKIBIICEFP.ps5ShowObj.Add(IHGEFGHPPOC);
			LAFKKELAGDP = gameObject.AddComponent<PSGamepadButton>();
			LAFKKELAGDP.gamepadKey = DILPKFHPBJG;
			LAFKKELAGDP.targetButton = EFLKPKGDCPF;
			LAFKKELAGDP.PSKey = JJHKIFIPJOD;
			LAFKKELAGDP.targetText = EFLKPKGDCPF.GetComponentInChildren<Text>(includeInactive: true);
			LAFKKELAGDP.showPCButton = false;
			LAFKKELAGDP.LDBOEPEKOOO();
			PSGamepadNavigable component2 = IKNGACGPNPC.GetComponent<PSGamepadNavigable>();
			if (component2 != null)
			{
				UnityEngine.Object.DestroyImmediate(component2);
			}
			ODDLGPEOPGF = IKNGACGPNPC.GGIKAPJFCNL<PSGamepadNavigable>();
			LHKIBIICEFP.gamepadNavs.Add(ODDLGPEOPGF);
			LHKIBIICEFP.gamepadButtons.Add(LAFKKELAGDP);
			LHKIBIICEFP.layer = MOOIAKONNFG;
			LHKIBIICEFP.LHOJMEIKEBA();
		}
		catch (Exception ex)
		{
			Debug.LogError("HotUpdateComDialog 初始化错误" + ex.ToString());
		}
	}

	public void COLDJCAAFOG()
	{
		if (!KBEBLHEANKM.JMCMDBIOGOP())
		{
			return;
		}
		try
		{
			LAFKKELAGDP?.LDBOEPEKOOO();
			LHKIBIICEFP?.LHOJMEIKEBA();
		}
		catch (Exception ex)
		{
			Debug.LogError("HotUpdateComDialog Sync错误" + ex.ToString());
		}
	}
}
