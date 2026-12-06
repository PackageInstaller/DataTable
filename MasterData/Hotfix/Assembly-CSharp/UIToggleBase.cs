using System;
using UnityEngine;
using UnityEngine.UI;

public abstract class UIToggleBase : MonoBehaviour
{
	protected bool JNFINIOCLBP;

	[SerializeField]
	private Button button;

	public bool FMHDOCKNKHF => JNFINIOCLBP;

	private event Action<bool> GMMBAAFAPKE;

	private void OnDestroy()
	{
		if (button != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(button).onClick = null;
		}
		GMMBAAFAPKE = null;
	}

	public void NJNMMDIHJPA(Action<bool> JJKNCOLEFOO)
	{
		GMMBAAFAPKE += JJKNCOLEFOO;
	}

	private void IGFKGFKFNOC(Action<bool> JJKNCOLEFOO)
	{
		GMMBAAFAPKE -= JJKNCOLEFOO;
	}

	protected UIToggleBase()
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

	protected abstract void GAKNGEACJAK();

	private void Awake()
	{
		if (button == null)
		{
			button = gameObject.GetComponent<Button>();
		}
		if (button != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(button).onClick = EOMCDHBNGEH;
		}
	}

	private void EOMCDHBNGEH(GameObject ILBHDFODPJI)
	{
		LPOCEAEEHPK(!JNFINIOCLBP);
	}

	public void LPOCEAEEHPK(bool JNFINIOCLBP)
	{
		if (this.JNFINIOCLBP != JNFINIOCLBP)
		{
			this.JNFINIOCLBP = JNFINIOCLBP;
			GAKNGEACJAK();
			GMMBAAFAPKE?.Invoke(JNFINIOCLBP);
		}
	}

	protected void OnEnable()
	{
		GAKNGEACJAK();
	}
}
