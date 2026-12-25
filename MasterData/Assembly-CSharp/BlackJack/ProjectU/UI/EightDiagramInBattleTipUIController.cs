using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EightDiagramInBattleTipUIController : UIControllerBase
{
	public List<EightDiagramInBattleItemUI> m_assistItemList;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgBtn;

	[AutoBind("./DetailGroup/ConditionGorup/ConditionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_effectText;

	[AutoBind("./DetailGroup/HeroGroup/HeroGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroGroup1;

	[AutoBind("./DetailGroup/HeroGroup/HeroGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroGroup2;

	[AutoBind("./DetailGroup/HeroGroup/HeroGroup3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroGroup3;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/EightDiagramBattleUIPrefab/EightDiagramBattleHeroUIPrefab.prefab";

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_assistItemList = new List<EightDiagramInBattleItemUI>();
		m_assistItemList.Add(GameObjectUtility.AddControllerToGameObject<EightDiagramInBattleItemUI>(m_heroGroup1));
		m_assistItemList.Add(GameObjectUtility.AddControllerToGameObject<EightDiagramInBattleItemUI>(m_heroGroup2));
		m_assistItemList.Add(GameObjectUtility.AddControllerToGameObject<EightDiagramInBattleItemUI>(m_heroGroup3));
	}

	public UIProcess ShowMainUI(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshUI()
	{
		RefreshAssistLockEffectText();
		ConfigDataEightDiagramEntryInfo curEntryInfo = EightDiagramUtils.GetCurEntryInfo();
		int num = GameStaticVar.gamePlayer._0024KKd(0);
		for (int i = 0; i < 3; i++)
		{
			if (curEntryInfo.LevelList.get_Item(i) == num)
			{
				m_assistItemList.get_Item(i).RefreshUI(0);
				continue;
			}
			EightDiagramFightRecord eightDiagramFightRecord = GameStaticVar.gamePlayer._0024CWd(curEntryInfo.LevelList.get_Item(i));
			if (eightDiagramFightRecord == null)
			{
				m_assistItemList.get_Item(i).RefreshUI(0);
			}
			else
			{
				m_assistItemList.get_Item(i).RefreshUI(eightDiagramFightRecord.UsedAssistId);
			}
		}
	}

	private void RefreshAssistLockEffectText()
	{
		try
		{
			ConfigDataEightDiagramEntryInfo curEntryInfo = EightDiagramUtils.GetCurEntryInfo();
			int p = GameStaticVar.gamePlayer._0024KKd(0);
			int num = GameStaticVar.gamePlayer._0024DWd(p).Count((int num3) => num3 != 0);
			if (num == 0)
			{
				m_effectText.text = string.Empty;
				m_effectText.SetActiveSafely(p2: false);
			}
			else
			{
				int num2 = curEntryInfo.AssistLockEffectValue.get_Item(num - 1);
				m_effectText.SetActiveSafely(p2: true);
				m_effectText.text = string.Format(StringTableId.StringTableId_EightDiagramAssistLockEffect.GetString(), num2.ToString());
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}
}
