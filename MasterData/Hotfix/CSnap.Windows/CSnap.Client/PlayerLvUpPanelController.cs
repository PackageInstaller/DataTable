using CSnap.UIFramework;

namespace CSnap.Client;

public class PlayerLvUpPanelController : APanelController
{
	private MonoPlayerLvUpPanelController monoData;

	protected override void OnOpen()
	{
		if (Data != null)
		{
			PlayerLevelParamData playerLevelParamData = Data as PlayerLevelParamData;
			monoData.txtOldLv.SetText(playerLevelParamData.oldLevel.ToString("D2"));
			monoData.txtNewLv.SetText(playerLevelParamData.newLevel.ToString("D2"));
		}
	}

	private void OnBtnCloseUIClick()
	{
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoPlayerLvUpPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnCloseUI.onClick.AddListener(OnBtnCloseUIClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnCloseUI.onClick.RemoveListener(OnBtnCloseUIClick);
	}
}
