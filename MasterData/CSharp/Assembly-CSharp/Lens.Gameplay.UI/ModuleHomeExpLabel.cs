using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleHomeExpLabel : UIModule
{
	private const string TXT_EXP = "txtExp";

	private LTextMeshProUGUIBinderWrap<string> m_txtExp;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtExp = new LTextMeshProUGUIBinderWrap<string>("txtExp", bind);
	}

	public override void Created()
	{
	}

	public void SetExp(long exp)
	{
		m_txtExp.Value = $"{exp}";
	}

	public long SetData(List<CommonItem> rewards)
	{
		long num = 0L;
		List<CommonItem> list = new List<CommonItem>();
		foreach (CommonItem reward in rewards)
		{
			if (reward != null && reward.itemType == 10 && reward.itemId == 1003)
			{
				list.Add(reward);
			}
		}
		foreach (CommonItem item in list)
		{
			num += item.itemNum;
		}
		m_txtExp.Value = num.ToString();
		return num;
	}
}
