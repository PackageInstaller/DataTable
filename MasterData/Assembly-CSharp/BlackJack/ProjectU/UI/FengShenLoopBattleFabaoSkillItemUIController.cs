using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenLoopBattleFabaoSkillItemUIController : UIControllerBase
{
	public const string UIState_Normal = "Normal";

	public const string UIState_Grey = "Grey";

	public const string UIState_Selected = "Selected";

	public const string UIState_Equipped = "Selected1";

	public const string UIState_SelectedAndEquipped = "SelectedAll";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_skillButton;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	public int FaBaoId { get; private set; }

	public event Action<FengShenLoopBattleFabaoSkillItemUIController> EventOnSkillItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skillButton.AddClickListener(OnSkillButtonClick);
	}

	public void UpdateSkillItem(int _1, string _1)
	{
		FaBaoId = _1;
		ConfigDataSkillInfo skillInfoByFaBaoId = FengShenGameUtil.GetSkillInfoByFaBaoId(_1);
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(skillInfoByFaBaoId.ID);
		m_iconImage.sprite = AssetUtility.GetAsset<Sprite>(configDataSkillInfo.Icon);
		m_mainStateController.SetToUIStateExtra(_1);
	}

	private void OnSkillButtonClick()
	{
		if (EventOnSkillItemClick != null)
		{
			EventOnSkillItemClick(this);
		}
	}
}
