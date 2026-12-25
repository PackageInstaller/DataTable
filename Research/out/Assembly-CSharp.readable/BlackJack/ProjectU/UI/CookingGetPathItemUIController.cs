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
			if (ItemApproachExtension.CanOpenJumpFunction(m_pathData, p2: true) && EventOnJumpToAnotherFunction != null)
			{
				EventOnJumpToAnotherFunction(m_pathData);
			}
		});
	}

	public void UpdateView(GetPathData p1)
	{
		m_pathData = p1;
		m_tipsText.text = ItemApproachExtension.GetApproachName(p1);
		bool p2 = ItemApproachExtension.IsApproachHaveEnter(p1);
		m_confirmButton.SetActiveSafely(p2);
	}
}
