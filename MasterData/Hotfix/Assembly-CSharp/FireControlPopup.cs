using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class FireControlPopup : MonoBehaviour
{
	public Text titleText;

	public Dropdown moveDropdown;

	public Dropdown condDropdown;

	public Button okButton;

	public Button cancelButton;

	public static readonly List<string> MoveOptions = new List<string> { "移动策略0", "移动策略1", "移动策略2", "移动策略3" };

	public static readonly List<string> CondOptions = new List<string> { "条件策略0", "条件策略1", "条件策略2", "条件策略3" };

	private Action<int, int> OEBEOPDKABN;

	[CompilerGenerated]
	private void JEOIPLOJBFA()
	{
		OEBEOPDKABN?.Invoke(moveDropdown.value, condDropdown.value);
		gameObject.SetActive(value: false);
	}

	private void NBHEDEPNOJA(Dropdown FIAELHBLLIL, string ILCCKGIIDBC)
	{
		if (!(FIAELHBLLIL == null) && !(FIAELHBLLIL.template == null))
		{
			int num = LayerMask.NameToLayer(ILCCKGIIDBC);
			if (num >= 0)
			{
				BFBADCOFBBE(FIAELHBLLIL.template.gameObject, num);
			}
		}
	}

	[CompilerGenerated]
	private unsafe void MJOKNBBMEKG()
	{
		//IL_0009: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
		if ((int)/*Error near IL_000b: Stack underflow*/ <= (int)((short[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public FireControlPopup()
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

	public void FJCKNDEFDKB(string FGEANDDHBBM, int MKEIIHAJJHJ, int NMDOHAIIBOH, Action<int, int> JJKNCOLEFOO)
	{
		titleText.text = FGEANDDHBBM;
		moveDropdown.ClearOptions();
		moveDropdown.AddOptions(MoveOptions);
		condDropdown.ClearOptions();
		condDropdown.AddOptions(CondOptions);
		moveDropdown.value = Mathf.Clamp(MKEIIHAJJHJ, 0, 3);
		condDropdown.value = Mathf.Clamp(NMDOHAIIBOH, 0, 3);
		moveDropdown.RefreshShownValue();
		condDropdown.RefreshShownValue();
		OEBEOPDKABN = JJKNCOLEFOO;
		gameObject.SetActive(value: true);
		transform.SetAsLastSibling();
	}

	private unsafe void Awake()
	{
		okButton.onClick.AddListener(() =>
		{
			OEBEOPDKABN?.Invoke(moveDropdown.value, condDropdown.value);
			gameObject.SetActive(value: false);
		});
		cancelButton.onClick.AddListener(() =>
		{
			//IL_0009: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
			if ((int)/*Error near IL_000b: Stack underflow*/ <= (int)((short[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		});
		NBHEDEPNOJA(moveDropdown, "UI");
		NBHEDEPNOJA(condDropdown, "UI");
	}

	private void BFBADCOFBBE(GameObject PJIBLJBPEAO, int MOOIAKONNFG)
	{
		PJIBLJBPEAO.layer = MOOIAKONNFG;
		Transform transform = PJIBLJBPEAO.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			BFBADCOFBBE(transform.GetChild(i).gameObject, MOOIAKONNFG);
		}
	}
}
