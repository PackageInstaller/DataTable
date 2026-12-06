using UnityEngine;

public static class HHOCJFLHOLM
{
	public static bool CMKHHKKCLCF()
	{
		return GFInputMask.GHPELHCOMMC;
	}

	public static bool LNCLNNFDEKI(HIDInputActionBinding PEGKPGKABMP, object LCHDHKPOFMB)
	{
		if (LCHDHKPOFMB is CLMNAFMCCFH cLMNAFMCCFH && PEGKPGKABMP.PrimaryAction != cLMNAFMCCFH.MJHDKPPMKFL)
		{
			return false;
		}
		switch (PEGKPGKABMP.bindingAction)
		{
		case KOMKEFDIANP.Callback:
			return true;
		case KOMKEFDIANP.Click:
			if (PEGKPGKABMP.CEJPFMDBNMC() != null)
			{
				if (PEGKPGKABMP.hintContainer != null)
				{
					return PEGKPGKABMP.hintContainer.MMEBGEMEKAN();
				}
				return true;
			}
			return false;
		case KOMKEFDIANP.SelectGrid:
			if (PEGKPGKABMP.grid.BAJNGKONOKI())
			{
				if (PEGKPGKABMP.hintContainer != null)
				{
					return HNPDKPBBNJF.JFPOPMMFDDA(PEGKPGKABMP.hintContainer);
				}
				return true;
			}
			return false;
		case KOMKEFDIANP.ActiveMainPage:
			if (PEGKPGKABMP.mainPage.BAJNGKONOKI())
			{
				return true;
			}
			return false;
		default:
			return false;
		}
	}

	public static Vector3 CMNGLGKFGCG(RectTransform APGDOBGPBLP)
	{
		Vector2 vector = APGDOBGPBLP.position;
		Rect rect = APGDOBGPBLP.rect;
		Vector2 pivot = APGDOBGPBLP.pivot;
		float num = vector.x - rect.width * pivot.x;
		float num2 = vector.y - rect.height * pivot.y;
		Vector2 vector2 = default;
		vector2.x = num + rect.width / 2f;
		vector2.y = num2 + rect.height / 2f;
		return APGDOBGPBLP.localToWorldMatrix.MultiplyPoint(vector2);
	}
}
