using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/Lib/System UI/SystemUiDialog1Button")]
public class SystemUiDialog1Button : MonoBehaviour
{
	[SerializeField]
	protected Text titleText;

	[SerializeField]
	protected Text button1Text;

	[SerializeField]
	protected UnityEvent OnClickButton1;

	public virtual void Open(string text, string buttonText1, UnityAction callbackOnClickButton1)
	{
		titleText.text = text;
		button1Text.text = buttonText1;
		OnClickButton1.RemoveAllListeners();
		OnClickButton1.AddListener(callbackOnClickButton1);
		Open();
	}

	public virtual void OnClickButton1Sub()
	{
		OnClickButton1.Invoke();
		Close();
	}

	public virtual void Open()
	{
		gameObject.SetActive(value: true);
	}

	public unsafe virtual void Close()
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

	public SystemUiDialog1Button()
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
