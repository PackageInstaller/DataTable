using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameMissionHighlightTabBar : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./LightGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_redPoint;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public override void Clear()
	{
		base.Clear();
	}

	public void SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
	}

	public void SetRedPointActive(bool _1)
	{
		m_redPoint.SetActiveSafely(_1);
	}

	public void SetBtnClick(Action<UIControllerBase> _1)
	{
		SetButtonClickListener("m_btn", _1);
	}
}
