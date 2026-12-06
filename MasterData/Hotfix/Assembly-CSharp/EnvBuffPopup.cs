using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class EnvBuffPopup : MonoBehaviour
{
	public Transform listContent;

	public Toggle toggleTemplate;

	public Button okButton;

	public Button cancelButton;

	private readonly List<(Toggle toggle, EnvBuffOption opt)> FJCKKPPFOEF = new List<(Toggle, EnvBuffOption)>();

	private Action<EnvBuffSelection> OEBEOPDKABN;

	private unsafe void Awake()
	{
		okButton.onClick.AddListener(() =>
		{
			EnvBuffSelection envBuffSelection = new EnvBuffSelection();
			foreach (var (toggle, envBuffOption) in FJCKKPPFOEF)
			{
				if (toggle.isOn)
				{
					envBuffSelection.selectedOptionIds.Add(envBuffOption.optionId);
				}
			}
			OEBEOPDKABN?.Invoke(envBuffSelection);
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
	}

	[CompilerGenerated]
	private unsafe void KCGHMADHGLP()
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

	public void FJCKNDEFDKB(List<EnvBuffOption> EGDBNFCGDDA, EnvBuffSelection JOCLPKEJGPM, Action<EnvBuffSelection> JJKNCOLEFOO)
	{
		bool flag = FJCKKPPFOEF.Count != EGDBNFCGDDA.Count;
		if (!flag)
		{
			for (int i = 0; i < EGDBNFCGDDA.Count; i++)
			{
				if (FJCKKPPFOEF.get_Item(i).Item2.optionId != EGDBNFCGDDA.get_Item(i).optionId)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			foreach (var item3 in FJCKKPPFOEF)
			{
				UnityEngine.Object.Destroy(item3.toggle.gameObject);
			}
			FJCKKPPFOEF.Clear();
			foreach (EnvBuffOption EGDBNFCGDDum in EGDBNFCGDDA)
			{
				Toggle toggle = UnityEngine.Object.Instantiate(toggleTemplate, listContent);
				toggle.gameObject.SetActive(value: true);
				toggle.GetComponentInChildren<Text>().text = EGDBNFCGDDum.displayName;
				FJCKKPPFOEF.Add((toggle, EGDBNFCGDDum));
			}
		}
		foreach (var item4 in FJCKKPPFOEF)
		{
			Toggle item = item4.toggle;
			EnvBuffOption item2 = item4.opt;
			item.isOn = JOCLPKEJGPM?.selectedOptionIds.Contains(item2.optionId) ?? false;
		}
		OEBEOPDKABN = JJKNCOLEFOO;
		gameObject.SetActive(value: true);
		transform.SetAsLastSibling();
	}

	[CompilerGenerated]
	private void ICAGCOJMIPM()
	{
		EnvBuffSelection envBuffSelection = new EnvBuffSelection();
		foreach (var (toggle, envBuffOption) in FJCKKPPFOEF)
		{
			if (toggle.isOn)
			{
				envBuffSelection.selectedOptionIds.Add(envBuffOption.optionId);
			}
		}
		OEBEOPDKABN?.Invoke(envBuffSelection);
		gameObject.SetActive(value: false);
	}
}
