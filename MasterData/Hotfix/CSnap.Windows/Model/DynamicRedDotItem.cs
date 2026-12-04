using CSnap.Client;
using CSnap.Gameplay;
using UnityEngine;

namespace Model;

public class DynamicRedDotItem : RedDotItem
{
	[SerializeField]
	[Header("注意Root和脚本不能为同一节点！")]
	private GameObject go_root_Num;

	protected override void OnInit()
	{
		base.OnInit();
		SetRedDotActive(eRedDotType.NUMBER, show: false);
	}

	protected override void OnRedDotRefresh(int result, eRedDotType type)
	{
		if (CustomRefreshFunc != null)
		{
			result = CustomRefreshFunc(result);
		}
		if (result <= 0)
		{
			SetRedDotActive(type, show: false);
		}
		else
		{
			SetRedDotActive(type, show: true);
		}
		if (type == eRedDotType.NUMBER && txt_num != null)
		{
			txt_num.SetText(IntToStringCache.ToStringCached(result));
		}
	}

	private void SetRedDotActive(eRedDotType type, bool show)
	{
		if (!show)
		{
			UIUtils.SetActive(go_root, flag: false);
			UIUtils.SetActive(go_root_Num, flag: false);
		}
		else if (type == eRedDotType.NUMBER)
		{
			if (go_root_Num != null)
			{
				UIUtils.SetActive(go_root, flag: false);
				UIUtils.SetActive(go_root_Num, flag: true);
			}
			else
			{
				UIUtils.SetActive(go_root, flag: true);
			}
		}
		else if (go_root != null)
		{
			UIUtils.SetActive(go_root, flag: true);
			UIUtils.SetActive(go_root_Num, flag: false);
		}
		else
		{
			UIUtils.SetActive(go_root_Num, flag: true);
		}
	}
}
