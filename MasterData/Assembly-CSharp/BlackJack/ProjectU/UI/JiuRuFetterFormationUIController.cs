using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuFetterFormationUIController : UIControllerBase
{
	[AutoBind("./Fetter", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_fetterButton;

	[AutoBind("./Fetter", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_fetterUIState;

	[AutoBind("./Fetter/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_levelText;

	[AutoBind("./FetterDesc", AutoBindAttribute.InitState.Inactive, false)]
	protected CommonUIStateController m_fetterDescGroup;

	[AutoBind("./FetterDesc/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_descCloseButton;

	[AutoBind("./FetterDesc/FetterGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_item1UIState;

	[AutoBind("./FetterDesc/FetterGroup/Item1/IconRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_item1LevelUIState;

	[AutoBind("./FetterDesc/FetterGroup/Item1/IconRoot/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_item1LevelText;

	[AutoBind("./FetterDesc/FetterGroup/Item1/DescText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_item1DescText;

	[AutoBind("./FetterDesc/FetterGroup/NextSignImage", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_nextSign;

	[AutoBind("./FetterDesc/FetterGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_item2UIState;

	[AutoBind("./FetterDesc/FetterGroup/Item2/IconRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_item2LevelUIState;

	[AutoBind("./FetterDesc/FetterGroup/Item2/IconRoot/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_item2LevelText;

	[AutoBind("./FetterDesc/FetterGroup/Item2/DescText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_item2DescText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_fetterButton", OnDescOpenButtonClick);
		SetButtonClickListener("m_descCloseButton", OnDescCloseButtonClick);
	}

	public static bool IsShowJiuRuBuffNotActiveTip(ConfigDataBattleSceneInfo p1, List<int> p2)
	{
		bool result = false;
		if (BattleStaticVar.battleType == BattleType.BattleType_JiuruTower && p1 != null && p1.CondBufFilter == CondBufFilterType.CondBufFilterType_FormationFetter)
		{
			int actorCount = GetActorCount(GetActorSign(p1.CondBufList), p2);
			if (GetLevel(p1.CondBufList, actorCount) == 0)
			{
				result = true;
			}
		}
		return result;
	}

	public void UpdateInfo(List<int> p1, List<int> p2)
	{
		int actorCount = GetActorCount(GetActorSign(p1), p2);
		int level = GetLevel(p1, actorCount);
		m_levelText.text = level.ToString();
		m_fetterUIState.SetToUIStateExtra((level <= 0) ? "Gray_1" : $"Light_{level}", p2: false, p3: false);
		ConfigDataCondBufInfo configDataCondBufInfo = null;
		ConfigDataCondBufInfo configDataCondBufInfo2 = null;
		foreach (int item in p1)
		{
			ConfigDataCondBufInfo configDataCondBufInfo3 = ConfigDataLoader.Instance.GetConfigDataCondBufInfo(item);
			if (configDataCondBufInfo3 != null)
			{
				if (configDataCondBufInfo3.Param3 == level)
				{
					configDataCondBufInfo = configDataCondBufInfo3;
				}
				if ((configDataCondBufInfo2 == null && configDataCondBufInfo3.Param3 > level) || (configDataCondBufInfo2 != null && configDataCondBufInfo2.Param3 > configDataCondBufInfo3.Param3))
				{
					configDataCondBufInfo2 = configDataCondBufInfo3;
				}
			}
		}
		if (configDataCondBufInfo != null)
		{
			m_item1UIState.SetToUIStateExtra("Active");
			m_item1LevelUIState.SetToUIStateExtra($"Level{configDataCondBufInfo.Param3}");
			m_item1LevelText.text = configDataCondBufInfo.Param3.ToString();
			m_item1DescText.text = ConfigDataUtils._0024Shb(configDataCondBufInfo.DescStrKey);
		}
		else
		{
			m_item1UIState.SetToUIStateExtra("Deactive");
		}
		if (configDataCondBufInfo2 != null)
		{
			m_nextSign.SetActiveSafely(p2: true);
			m_item2UIState.SetActiveSafely(p2: true);
			m_item2UIState.SetToUIStateExtra("Active");
			m_item2LevelUIState.SetToUIStateExtra($"Level{configDataCondBufInfo2.Param3}");
			m_item2LevelText.text = configDataCondBufInfo2.Param3.ToString();
			m_item2DescText.text = ConfigDataUtils._0024Shb(configDataCondBufInfo2.DescStrKey);
		}
		else
		{
			m_nextSign.SetActiveSafely(p2: false);
			m_item2UIState.SetActiveSafely(p2: false);
		}
	}

	private void OnDescOpenButtonClick(UIControllerBase p1)
	{
		m_fetterDescGroup.SetToUIStateExtra("Show", p2: false, p3: false);
		m_fetterDescGroup.SetActiveSafely(p2: true);
	}

	private void OnDescCloseButtonClick(UIControllerBase p1)
	{
		m_fetterDescGroup.SetToUIStateExtra("Close", p2: false, p3: false);
		m_fetterDescGroup.SetActiveSafely(p2: false);
	}

	public static ActorSign GetActorSign(List<int> p1)
	{
		ActorSign actorSign = ActorSign.ActorSign_None;
		foreach (int item in p1)
		{
			ConfigDataCondBufInfo configDataCondBufInfo = ConfigDataLoader.Instance.GetConfigDataCondBufInfo(item);
			if (configDataCondBufInfo != null)
			{
				if (actorSign == ActorSign.ActorSign_None)
				{
					actorSign = (ActorSign)configDataCondBufInfo.Param1;
				}
				else if (actorSign != (ActorSign)configDataCondBufInfo.Param1)
				{
					actorSign = ActorSign.ActorSign_None;
					break;
				}
			}
		}
		return actorSign;
	}

	private static int GetActorCount(ActorSign p1, List<int> p2)
	{
		int num = 0;
		foreach (int item in p2)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item);
			if (p1 == configDataCharacterInfo.ActorSign)
			{
				num++;
			}
		}
		return num;
	}

	private static int GetLevel(List<int> p1, int p2)
	{
		int num = 0;
		foreach (int item in p1)
		{
			ConfigDataCondBufInfo configDataCondBufInfo = ConfigDataLoader.Instance.GetConfigDataCondBufInfo(item);
			if (configDataCondBufInfo != null && configDataCondBufInfo.Param2 <= p2 && configDataCondBufInfo.Param3 > num)
			{
				num = configDataCondBufInfo.Param3;
			}
		}
		return num;
	}
}
