using Google.Protobuf.WellKnownTypes;
using UnityEngine;
using UnityEngine.UI;

public static class DNJJFENIIHE
{
	public static int MIBOLLCJKKN(ScrollRect DGDEAALIDFK)
	{
		RectTransform content = DGDEAALIDFK.content;
		int num = content.childCount;
		if (DGDEAALIDFK is VirtualListEx virtualListEx)
		{
			num = virtualListEx.NDHGHLJMJKB;
		}
		bool horizontal = DGDEAALIDFK.horizontal;
		bool vertical = DGDEAALIDFK.vertical;
		int value = 0;
		if (horizontal)
		{
			float x = content.anchoredPosition.x;
			float num2 = content.rect.width / (float)num;
			value = Mathf.CeilToInt((0f - x) / num2 - 0.5f);
		}
		else if (vertical)
		{
			float y = content.anchoredPosition.y;
			float num3 = content.rect.height / (float)num;
			value = Mathf.CeilToInt(y / num3 - 0.5f);
		}
		return Mathf.Clamp(value, 0, num - 1);
	}

	public static bool AJGIMOHHGFP(uint DHIALHLNLFH)
	{
		PICDFLDFDMD dataById = LKPKEOCIFAI.BHEKPJEDLOH.GetDataById(DHIALHLNLFH, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		foreach (uint item in dataById.PGOHAJGIMDB)
		{
			IJMALJNDOLO dataById2 = LKPKEOCIFAI.CEHDOFKDMMH.GetDataById(item, ignoreEmpty: true);
			if (dataById2 != null)
			{
				uint num = dataById2.FABOHEPPGNP;
				IFPCCNPLCMG dataById3 = LKPKEOCIFAI.GLIGGOJOOMK.GetDataById(num, ignoreEmpty: true);
				if (dataById3 != null && dataById3.BNPJMIMLHEH == 1 && dataById3.IIGPMGCOMDM.Contains(1103))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static long GJJPNBIAEJM(this Duration MKLGCENPBKL)
	{
		return MKLGCENPBKL.Seconds * 1000 + MKLGCENPBKL.Nanos / 1000000;
	}
}
