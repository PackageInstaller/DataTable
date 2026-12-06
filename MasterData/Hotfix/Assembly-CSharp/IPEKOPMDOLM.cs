using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class IPEKOPMDOLM
{
	private ScrollRect MIGENIMNHMN;

	private GameObject EOOLAHPMMOO;

	private GameObject BPMDILPOPHO;

	private const float FHKKFDCOLJE = 25f;

	private const float ADKNBGFNLAG = 300f;

	private const float GEHBBAIEOBP = 700f;

	private bool IGMNGHIGOJL()
	{
		if (MIGENIMNHMN == null)
		{
			return false;
		}
		RectTransform component = MIGENIMNHMN.GetComponent<RectTransform>();
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(component, Input.mousePosition, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint))
		{
			return false;
		}
		Rect rect = component.rect;
		if (localPoint.x >= rect.xMin - 25f && localPoint.x <= rect.xMax + 25f && localPoint.y >= rect.yMin - 25f)
		{
			return localPoint.y <= rect.yMax + 25f;
		}
		return false;
	}

	public void GBAHFMJDMEJ(GameObject FAHNOIDBCHB, GameObject OEBOHLJOALB)
	{
		EOOLAHPMMOO = FAHNOIDBCHB;
		BPMDILPOPHO = OEBOHLJOALB;
	}

	public IPEKOPMDOLM()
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

	public void FONGNAIAEPN()
	{
		if (OMNKJEGBDFA.MCNIPAJHLGL == null || MIGENIMNHMN == null)
		{
			EOOLAHPMMOO.KJKHOEOBEPE(JLDANEKNAAH: false);
			BPMDILPOPHO.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		if (!IGMNGHIGOJL())
		{
			EOOLAHPMMOO.KJKHOEOBEPE(JLDANEKNAAH: false);
			BPMDILPOPHO.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		Vector3 mousePosition = Input.mousePosition;
		RectTransform component = MIGENIMNHMN.GetComponent<RectTransform>();
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(component, mousePosition, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint))
		{
			float height = component.rect.height;
			float num = Mathf.Max(MIGENIMNHMN.content.rect.height - height, 1f);
			float num2 = localPoint.y + height / 2f;
			float num3 = 0f;
			bool flag = MIGENIMNHMN.verticalNormalizedPosition >= 0.999f;
			bool flag2 = MIGENIMNHMN.verticalNormalizedPosition <= 0.001f;
			if (num2 < 25f)
			{
				num3 = (0f - Mathf.Lerp(300f, 700f, Mathf.InverseLerp(25f, -25f, num2))) * Time.deltaTime / num;
				BPMDILPOPHO.KJKHOEOBEPE(!flag2);
				EOOLAHPMMOO.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			else if (num2 > height - 25f)
			{
				num3 = Mathf.Lerp(300f, 700f, Mathf.InverseLerp(height - 25f, height + 25f, num2)) * Time.deltaTime / num;
				EOOLAHPMMOO.KJKHOEOBEPE(!flag);
				BPMDILPOPHO.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			else
			{
				EOOLAHPMMOO.KJKHOEOBEPE(JLDANEKNAAH: false);
				BPMDILPOPHO.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			if (num3 != 0f)
			{
				MIGENIMNHMN.verticalNormalizedPosition += num3;
				MIGENIMNHMN.verticalNormalizedPosition = Mathf.Clamp01(MIGENIMNHMN.verticalNormalizedPosition);
			}
		}
	}

	public void LOKOOMCIEGI(ScrollRect DGDEAALIDFK)
	{
		MIGENIMNHMN = DGDEAALIDFK;
	}
}
