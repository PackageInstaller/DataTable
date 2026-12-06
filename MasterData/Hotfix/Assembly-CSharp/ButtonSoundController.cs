using System;
using UnityEngine;
using UnityEngine.UI;

public class ButtonSoundController : MonoBehaviour
{
	public enum KEEPMNFKDAO
	{
		PointDown,
		PointEnter,
		PointExit,
		PointUp
	}

	private Button BLGBCHAMPCD;

	private GFButton IGCLHLPNCEJ;

	private Toggle LOBNJAENAGA;

	private EventTriggerListener PPJPGCEDDDP;

	public bool IsGFButton;

	public KEEPMNFKDAO GfButtonSoundTriggerType;

	public int soundID;

	public int toggleOnID;

	public int toggleOffID;

	public int toggleClickOnID;

	public int toggleClickOffID;

	public int pressID;

	public int eventClickID;

	[JDIMOFDFJIA]
	public string Path;

	public bool effectByInteractable;

	private bool GDEAAECALBA;

	private void NNOOAIPJDMF(bool IMBDBDFDNLH)
	{
		if (gameObject.activeInHierarchy)
		{
			if (LOBNJAENAGA.isOn)
			{
				DKHJHPCBNON(toggleOnID, OEHIBBCOGFI: true);
			}
			else
			{
				DKHJHPCBNON(toggleOffID, OEHIBBCOGFI: true);
			}
		}
	}

	private void HGLPLLCIFCM()
	{
		if (IsGFButton && GfButtonSoundTriggerType == KEEPMNFKDAO.PointUp)
		{
			DKHJHPCBNON(soundID, OEHIBBCOGFI: true);
		}
	}

	private void KNAIEHMMJBM()
	{
		if (IsGFButton && GfButtonSoundTriggerType == KEEPMNFKDAO.PointEnter)
		{
			DKHJHPCBNON(soundID, OEHIBBCOGFI: true);
		}
	}

	private void IABMEGMKBPA(GameObject BPNAMLNEDMJ)
	{
		DKHJHPCBNON(pressID, OEHIBBCOGFI: true);
		GDEAAECALBA = true;
	}

	private void FEKHJKFFPAE()
	{
		if (IsGFButton && GfButtonSoundTriggerType == KEEPMNFKDAO.PointDown)
		{
			DKHJHPCBNON(soundID, OEHIBBCOGFI: true);
		}
	}

	public void Start()
	{
		Transform parent = transform.parent;
		while (parent != null)
		{
			Path = Path + "/" + parent.name;
			parent = parent.parent;
		}
		BLGBCHAMPCD = gameObject.GetComponent<Button>();
		IGCLHLPNCEJ = gameObject.GetComponent<GFButton>();
		if (BLGBCHAMPCD == null)
		{
			LOBNJAENAGA = gameObject.GetComponent<Toggle>();
			if (LOBNJAENAGA != null)
			{
				LOBNJAENAGA.onValueChanged.AddListener(NNOOAIPJDMF);
			}
			else
			{
				Debug.LogError($"ButtonSoundController脚本在{gameObject.name}上未找到任何有效组件(Button,Toggle)", gameObject);
			}
			return;
		}
		BLGBCHAMPCD.onClick.AddListener(IHGNPBHIKJO);
		if (IsGFButton && IGCLHLPNCEJ != null)
		{
			IGCLHLPNCEJ.KNAIEHMMJBM.AddListener(KNAIEHMMJBM);
			IGCLHLPNCEJ.FEKHJKFFPAE.AddListener(FEKHJKFFPAE);
			IGCLHLPNCEJ.JMEGNLBOCJG.AddListener(JMEGNLBOCJG);
			IGCLHLPNCEJ.HGLPLLCIFCM.AddListener(HGLPLLCIFCM);
		}
	}

	private void FHNKKIGHNGO(GameObject BPNAMLNEDMJ)
	{
		if (GDEAAECALBA)
		{
			GDEAAECALBA = false;
		}
		else
		{
			DKHJHPCBNON((soundID != 0) ? soundID : eventClickID, OEHIBBCOGFI: true);
		}
	}

	public void APAIEBDFIDK(EventTriggerListener MGECHKNIMJO)
	{
		PPJPGCEDDDP = MGECHKNIMJO;
		EventTriggerListener pPJPGCEDDDP = PPJPGCEDDDP;
		pPJPGCEDDDP.onDown = (EventTriggerListener.ADAEIOBCAMB)Delegate.Combine(pPJPGCEDDDP.onDown, new EventTriggerListener.ADAEIOBCAMB(CBEOMABCMNE));
		EventTriggerListener pPJPGCEDDDP2 = PPJPGCEDDDP;
		pPJPGCEDDDP2.onPress = (EventTriggerListener.ADAEIOBCAMB)Delegate.Combine(pPJPGCEDDDP2.onPress, new EventTriggerListener.ADAEIOBCAMB(IABMEGMKBPA));
		EventTriggerListener pPJPGCEDDDP3 = PPJPGCEDDDP;
		pPJPGCEDDDP3.onUp = (EventTriggerListener.ADAEIOBCAMB)Delegate.Combine(pPJPGCEDDDP3.onUp, new EventTriggerListener.ADAEIOBCAMB(FHNKKIGHNGO));
	}

	private void DKHJHPCBNON(int IHCHOJFOAAJ, bool OEHIBBCOGFI = false)
	{
		if (!effectByInteractable || BLGBCHAMPCD == null || BLGBCHAMPCD.IsInteractable())
		{
			CGBMGEDJEOK.GIHGGCIHBLK(IHCHOJFOAAJ, null, null, null, null, null, 1f, OEHIBBCOGFI);
		}
	}

	public ButtonSoundController()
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

	private void JMEGNLBOCJG()
	{
		if (IsGFButton && GfButtonSoundTriggerType == KEEPMNFKDAO.PointExit)
		{
			DKHJHPCBNON(soundID, OEHIBBCOGFI: true);
		}
	}

	private void OnDestroy()
	{
		if (PPJPGCEDDDP != null)
		{
			EventTriggerListener pPJPGCEDDDP = PPJPGCEDDDP;
			pPJPGCEDDDP.onDown = (EventTriggerListener.ADAEIOBCAMB)Delegate.Remove(pPJPGCEDDDP.onDown, new EventTriggerListener.ADAEIOBCAMB(CBEOMABCMNE));
			EventTriggerListener pPJPGCEDDDP2 = PPJPGCEDDDP;
			pPJPGCEDDDP2.onPress = (EventTriggerListener.ADAEIOBCAMB)Delegate.Remove(pPJPGCEDDDP2.onPress, new EventTriggerListener.ADAEIOBCAMB(IABMEGMKBPA));
			EventTriggerListener pPJPGCEDDDP3 = PPJPGCEDDDP;
			pPJPGCEDDDP3.onUp = (EventTriggerListener.ADAEIOBCAMB)Delegate.Remove(pPJPGCEDDDP3.onUp, new EventTriggerListener.ADAEIOBCAMB(FHNKKIGHNGO));
		}
		if (IGCLHLPNCEJ != null)
		{
			IGCLHLPNCEJ.KNAIEHMMJBM.RemoveAllListeners();
			IGCLHLPNCEJ.FEKHJKFFPAE.RemoveAllListeners();
			IGCLHLPNCEJ.JMEGNLBOCJG.RemoveAllListeners();
			IGCLHLPNCEJ.HGLPLLCIFCM.RemoveAllListeners();
		}
		if (BLGBCHAMPCD != null)
		{
			BLGBCHAMPCD.onClick.RemoveListener(IHGNPBHIKJO);
			BLGBCHAMPCD.onClick.RemoveAllListeners();
		}
		if (LOBNJAENAGA != null)
		{
			LOBNJAENAGA.onValueChanged.RemoveAllListeners();
		}
	}

	private void CBEOMABCMNE(GameObject BPNAMLNEDMJ)
	{
		GDEAAECALBA = false;
	}

	private void IHGNPBHIKJO()
	{
		if (!IsGFButton)
		{
			DKHJHPCBNON(soundID, OEHIBBCOGFI: true);
		}
	}
}
