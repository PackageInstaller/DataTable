using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleWardrobeStyleItem : UIModule
{
	private Action<int> clickCb;

	private int index;

	public override void Created()
	{
	}

	public override void OnOpen()
	{
		bind.GetComponent<LButton>("Background").onClick.AddListener(OnBtnClick);
	}

	public override void OnClose()
	{
		bind.GetComponent<LButton>("Background").onClick.RemoveListener(OnBtnClick);
	}

	public void InitStyleItem(int colorFormulaId, int idx, Action<int> cb, bool bSetColor)
	{
		TDColorFormula data = TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetData(colorFormulaId);
		if (bSetColor)
		{
			ColorUtility.TryParseHtmlString(data.color1, out var color);
			bind.GetComponent<LImage>("icon").sprite = null;
			bind.GetComponent<LImage>("icon").color = color;
		}
		else
		{
			bind.GetComponent<LImage>("icon").LoadSprite(data.icon[0]);
			bind.GetComponent<LImage>("icon").color = Color.white;
		}
		clickCb = cb;
		index = idx;
		SetSelect(isSelect: false);
	}

	public void SetSelect(bool isSelect)
	{
		bind.GetComponent<RectTransform>("Checkmark").gameObject.ActiveTrans(isSelect);
	}

	private void OnBtnClick()
	{
		clickCb?.Invoke(index);
	}
}
