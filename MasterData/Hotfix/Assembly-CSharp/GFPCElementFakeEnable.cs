using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class GFPCElementFakeEnable : MonoBehaviour
{
	[JDIMOFDFJIA]
	public LayoutElement layoutElement;

	[JDIMOFDFJIA]
	public bool oldIgnoreLayout;

	[JDIMOFDFJIA]
	public Vector3 oldScale;

	[JDIMOFDFJIA]
	public Component mRequiredComponent;

	[JDIMOFDFJIA]
	public Animator mAnimator;

	public GFPCElementFakeEnable()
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

	public void ABDJHMBFMBN(bool NMBFAHLNFFF)
	{
		if (IKPIFIDLAMB())
		{
			gameObject.SetActive(value: true);
			if (NMBFAHLNFFF)
			{
				if (mAnimator != null)
				{
					mAnimator.enabled = true;
				}
				layoutElement.ignoreLayout = oldIgnoreLayout;
				transform.localScale = oldScale;
			}
			else
			{
				if (mAnimator != null)
				{
					mAnimator.enabled = false;
				}
				layoutElement.ignoreLayout = true;
				transform.localScale = Vector3.zero;
			}
		}
		else
		{
			if (mAnimator != null)
			{
				mAnimator.enabled = true;
			}
			layoutElement.ignoreLayout = oldIgnoreLayout;
			transform.localScale = oldScale;
			gameObject.SetActive(NMBFAHLNFFF);
		}
	}

	public bool IKPIFIDLAMB()
	{
		if (mRequiredComponent != null)
		{
			return true;
		}
		return false;
	}

	public void LPGHBBNLIFA()
	{
		if (layoutElement == null)
		{
			layoutElement = gameObject.GGIKAPJFCNL<LayoutElement>();
			mAnimator = gameObject.GetComponent<Animator>();
			mRequiredComponent = gameObject.GetComponent<Selectable>();
			if (mRequiredComponent == null)
			{
				mRequiredComponent = gameObject.GetComponent<UIContainer>();
			}
			oldIgnoreLayout = layoutElement.ignoreLayout;
			oldScale = transform.localScale;
		}
	}
}
