using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class AddSlotItem : MonoBehaviour
{
	private static readonly List<string> EHIHJAJBNFK = new List<string> { "人型", "怪物" };

	public Dropdown typeDropdown;

	public InputField idInput;

	public Button inputConfirmButton;

	public Dropdown randomTypeDropdown;

	public Button plusButton;

	public Text posLabel;

	public Button RandomConfirmButton;

	public Button Clear;

	public Button FireControl;

	public Image unitImage;

	public int GNMALGIKFIL => typeDropdown.value;

	public int PFMGJOGLJEA => randomTypeDropdown.value;

	public string LMHEICNGPOJ
	{
		get
		{
			return idInput.text;
		}
		set
		{
			idInput.text = value;
		}
	}

	public event Action ADGMCEJMAJB;

	public event Action NBBKDIKCBIP;

	public event Action NIGLGDGPMLG;

	public event Action HMIJALIIJJB;

	public event Action CLLKBKMDIIK;

	[CompilerGenerated]
	private void PPACOMEPDAO()
	{
		HMIJALIIJJB?.Invoke();
	}

	private void Awake()
	{
		typeDropdown.ClearOptions();
		typeDropdown.AddOptions(EHIHJAJBNFK);
		typeDropdown.onValueChanged.AddListener((int NAPOICNDPCB) =>
		{
			ADGMCEJMAJB?.Invoke();
		});
		inputConfirmButton.onClick.AddListener(() =>
		{
			NBBKDIKCBIP?.Invoke();
		});
		if (RandomConfirmButton != null)
		{
			RandomConfirmButton.onClick.AddListener(() =>
			{
				NIGLGDGPMLG?.Invoke();
			});
		}
		if (Clear != null)
		{
			Clear.onClick.AddListener(() =>
			{
				HMIJALIIJJB?.Invoke();
			});
		}
		if (FireControl != null)
		{
			FireControl.onClick.AddListener(() =>
			{
				CLLKBKMDIIK?.Invoke();
			});
		}
		NBHEDEPNOJA(typeDropdown, "UI");
		NBHEDEPNOJA(randomTypeDropdown, "UI");
	}

	[CompilerGenerated]
	private void LBBHLCDBLCN()
	{
		NIGLGDGPMLG?.Invoke();
	}

	[CompilerGenerated]
	private void AMMAIJONHJD()
	{
		CLLKBKMDIIK?.Invoke();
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

	private void ONFDKPKNMEL(bool ECACABAAFDJ)
	{
		if (typeDropdown != null)
		{
			typeDropdown.gameObject.SetActive(ECACABAAFDJ);
		}
		if (idInput != null)
		{
			idInput.gameObject.SetActive(ECACABAAFDJ);
		}
		if (inputConfirmButton != null)
		{
			inputConfirmButton.gameObject.SetActive(ECACABAAFDJ);
		}
		if (randomTypeDropdown != null)
		{
			randomTypeDropdown.gameObject.SetActive(ECACABAAFDJ);
		}
		if (plusButton != null)
		{
			plusButton.gameObject.SetActive(ECACABAAFDJ);
		}
		if (RandomConfirmButton != null)
		{
			RandomConfirmButton.gameObject.SetActive(ECACABAAFDJ);
		}
	}

	[CompilerGenerated]
	private void FOOHAMNKLCG()
	{
		NBBKDIKCBIP?.Invoke();
	}

	public void JMDIALODANB(int IMBDBDFDNLH)
	{
		typeDropdown.SetValueWithoutNotify(IMBDBDFDNLH);
		typeDropdown.RefreshShownValue();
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

	public void KNMDGOFFPIB(Sprite HJANMMINPGN, bool OLLHNBLLFDL, bool KHEPIPOPNGJ = false)
	{
		if (unitImage != null)
		{
			unitImage.sprite = HJANMMINPGN;
			unitImage.gameObject.SetActive(value: true);
		}
		ONFDKPKNMEL(ECACABAAFDJ: false);
		if (Clear != null)
		{
			Clear.gameObject.SetActive(!KHEPIPOPNGJ);
		}
		if (FireControl != null)
		{
			FireControl.gameObject.SetActive(OLLHNBLLFDL && !KHEPIPOPNGJ);
		}
	}

	public void NBOILJEKBNC()
	{
		if (unitImage != null)
		{
			unitImage.sprite = null;
			unitImage.gameObject.SetActive(value: false);
		}
		ONFDKPKNMEL(ECACABAAFDJ: true);
		if (Clear != null)
		{
			Clear.gameObject.SetActive(value: false);
		}
		if (FireControl != null)
		{
			FireControl.gameObject.SetActive(value: false);
		}
	}

	[CompilerGenerated]
	private void FDEPMAEDDDN(int NAPOICNDPCB)
	{
		ADGMCEJMAJB?.Invoke();
	}

	public AddSlotItem()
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

	public void IBOKPHKMAML(List<string> EGDBNFCGDDA)
	{
		randomTypeDropdown.ClearOptions();
		randomTypeDropdown.AddOptions(EGDBNFCGDDA);
		randomTypeDropdown.value = 0;
		randomTypeDropdown.RefreshShownValue();
	}

	public void LKOCMKEFMHC(string EFAOABPGIJN)
	{
		posLabel.text = EFAOABPGIJN;
	}
}
