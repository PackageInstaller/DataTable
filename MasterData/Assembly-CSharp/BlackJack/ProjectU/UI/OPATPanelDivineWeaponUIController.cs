using System.Text;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelDivineWeaponUIController : OPATPanelBaseUIController
{
	public Text m_nameTxt1;

	public Text m_nameTxt2;

	public ScrollRect m_scroll;

	public Transform m_item;

	protected override void OnInit()
	{
		base.OnInit();
		m_nameTxt1 = transform.Find("TextGroup/Text1").GetComponent<Text>();
		m_nameTxt2 = transform.Find("TextGroup/Text2").GetComponent<Text>();
		m_scroll = transform.Find("ListScrollView").GetComponent<ScrollRect>();
		m_item = transform.Find("ListScrollView/Viewport/Content/ListItem");
		m_item.gameObject.AddComponent<DivineWeaponItemUIController>();
	}

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		int num = _1._0024QIe().OperationalActivityParms.Count - 1;
		for (int i = 1; i <= num; i++)
		{
			ActivityParam activityParam = _1._0024QIe().OperationalActivityParms.get_Item(i);
			GetItem(i - 1).GetComponent<DivineWeaponItemUIController>().UpdateInfo(activityParam.P1, activityParam.P2);
		}
		int num2 = ((num > 3) ? Mathf.CeilToInt((float)num / 2f) : 0);
		StringBuilder stringBuilder = new StringBuilder();
		for (int j = 1; j <= num2; j++)
		{
			ActivityParam activityParam2 = _1._0024QIe().OperationalActivityParms.get_Item(j);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(activityParam2.P1);
			if (configDataCharacterInfo != null)
			{
				stringBuilder.Append(ConfigDataUtils._0024MGb(configDataCharacterInfo.NameStrKey));
				if (j < num2)
				{
					stringBuilder.Append("、");
				}
			}
		}
		m_nameTxt1.SetActiveSafely(stringBuilder.Length > 0);
		m_nameTxt1.text = stringBuilder.ToString();
		stringBuilder.Length = 0;
		for (int k = num2 + 1; k <= num; k++)
		{
			ActivityParam activityParam3 = _1._0024QIe().OperationalActivityParms.get_Item(k);
			ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(activityParam3.P1);
			if (configDataCharacterInfo2 != null)
			{
				stringBuilder.Append(ConfigDataUtils._0024MGb(configDataCharacterInfo2.NameStrKey));
				if (k < num)
				{
					stringBuilder.Append("、");
				}
			}
		}
		m_nameTxt2.text = stringBuilder.ToString();
	}

	private Transform GetItem(int _1)
	{
		if (m_item.parent.childCount > _1 && m_item.parent.childCount > 0)
		{
			return m_item.parent.GetChild(_1);
		}
		Transform transform = GameObjectInstanteUtil.Instantiate(m_item);
		transform.transform.SetParent(m_item.parent, worldPositionStays: false);
		return transform;
	}
}
