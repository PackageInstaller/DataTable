using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaRewardMapItemUIController : UIControllerBase
{
	private ConfigDataArenaBattleInfo m_arenaBattleInfo;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_mapToggle;

	[AutoBind("./SceneMapImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_sceneMapImage;

	[AutoBind("./Detail/Title", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_title;

	[AutoBind("./Detail/WinConditionRoot/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_winConditionValue;

	[AutoBind("./Detail/SceneCharacteristicRoot/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_sceneCharacteristicValue;

	public event Action<int> EventOnSelectMapCallBack;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetToggleValueChangedListener("m_mapToggle", OnToggleValueChange);
	}

	public override void Clear()
	{
		m_arenaBattleInfo = null;
		EventOnSelectMapCallBack = null;
		base.Clear();
	}

	public void UpdateInfo(ConfigDataArenaBattleInfo _1, bool _1)
	{
		m_arenaBattleInfo = _1;
		m_sceneMapImage.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(m_arenaBattleInfo.Image);
		m_title.text = ConfigDataUtils._0024MGb(m_arenaBattleInfo.NameStrKey);
		m_winConditionValue.text = ConfigDataUtils._0024MGb(m_arenaBattleInfo.DefendWinCondStrKey);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(m_arenaBattleInfo.BattleSceneId);
		if (configDataBattleSceneInfo != null)
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(configDataBattleSceneInfo.DefendBatteAssistId);
			if (configDataBattleAssistInfo != null)
			{
				m_sceneCharacteristicValue.text = ConfigDataUtils._0024MGb(configDataBattleAssistInfo.AssistDescStrKey);
			}
		}
		m_mapToggle.isOn = _1;
	}

	public void OnToggleValueChange(UIControllerBase _1, bool _1)
	{
		if (_1)
		{
			EventOnSelectMapCallBack?.Invoke(m_arenaBattleInfo.ID);
		}
	}
}
