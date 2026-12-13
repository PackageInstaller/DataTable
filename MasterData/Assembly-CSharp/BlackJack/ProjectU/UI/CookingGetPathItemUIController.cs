using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CookingGetPathItemUIController : UIControllerBase
{
	private GetPathData m_pathData;

	[AutoBind("./ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_confirmButton;

	[AutoBind("./TipsText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_tipsText;

	public event Action<GetPathData> EventOnJumpToAnotherFunction;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_confirmButton.onClick.AddListener(() =>
		{
			if (ItemApproachExtension.CanOpenJumpFunction(m_pathData, _1: true) && EventOnJumpToAnotherFunction != null)
			{
				EventOnJumpToAnotherFunction(m_pathData);
			}
		});
	}

	public void UpdateView(GetPathData _1)
	{
		m_pathData = _1;
		m_tipsText.text = ItemApproachExtension.GetApproachName(_1);
		bool flag = ItemApproachExtension.IsApproachHaveEnter(_1);
		m_confirmButton.SetActiveSafely(flag);
	}
}
