using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectPreparePVPMatchUIController : UIControllerBase
{
	public Action ActionOnMatchBtnClick;

	public Action ActionOnCloseBtnClick;

	private int m_selfCurRank;

	private Coroutine m_cooldownCoroutine;

	private const string StateNormal = "Normal";

	private const string StateGrey = "Grey";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/Item2/FindingButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_matchBtnState;

	[AutoBind("./Detail/Item2/FindingButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_matchBtn;

	[AutoBind("./Detail/IconGroup/HallDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hallDummy;

	[AutoBind("./Detail/IconGroup/PlaqueDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_plaqueDummy;

	[AutoBind("./Detail/ItemGroup/Item1/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankText;

	[AutoBind("./Detail/ItemGroup/Item2/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_forceText;

	[AutoBind("./Detail/Times/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_matchCountText;

	[AutoBind("./Detail/Item2/UnlockGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_coolDownObj;

	[AutoBind("./Detail/Item2/UnlockGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cooldownText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.AddClickListener(OnCloseBtnClick);
		m_matchBtn.AddClickListener(OnMatchBtnClick);
	}

	public void ShowUI(int p1, bool p2 = false)
	{
		m_matchBtn.SetActiveSafely(p2: true);
		m_coolDownObj.SetActiveSafely(p2: false);
		m_selfCurRank = p1;
		m_rankText.SetTextSafely(p1);
		int p3 = GameStaticVar.gamePlayer._0024yEe();
		m_forceText.SetTextSafely(p3);
		int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SBSectChallengeMax);
		int num2 = GameStaticVar.gamePlayer._0024cfe();
		m_matchCountText.SetTextSafely($"{num2}/{num}");
		if (m_hallDummy.transform.childCount > 0)
		{
			UnityEngine.Object.Destroy(m_hallDummy.transform.GetChild(0).gameObject);
		}
		SBSectDefenceInfo sBSectDefenceInfo = GameStaticVar.gamePlayer._0024VbD();
		if (sBSectDefenceInfo != null && sBSectDefenceInfo.CityDefenceInfos.ContainsKey(1))
		{
			int level = sBSectDefenceInfo.CityDefenceInfos.get_Item(1).Level;
			ConfigDataSelfBuildSectCityLevelInfo cityLevelInfo = ConfigDataSelfBuildSectCityLevelInfo.GetCityLevelInfo(1, level);
			if (cityLevelInfo != null)
			{
				GameObject asset = AssetUtility.GetAsset<GameObject>(cityLevelInfo.MainHallPrefabPath);
				if (asset != null)
				{
					GameObjectUtility.CreateObject(asset, m_hallDummy.transform);
				}
			}
		}
		if (m_plaqueDummy.transform.childCount > 0)
		{
			UnityEngine.Object.Destroy(m_plaqueDummy.transform.GetChild(0).gameObject);
		}
		int p4 = GameStaticVar.gamePlayer._0024QEe();
		ConfigDataSelfBuildSectPlaqueStyleInfo configDataSelfBuildSectPlaqueStyleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectPlaqueStyleInfo(p4);
		if (configDataSelfBuildSectPlaqueStyleInfo != null)
		{
			GameObject asset2 = AssetUtility.GetAsset<GameObject>(configDataSelfBuildSectPlaqueStyleInfo.PlaquePath);
			if (asset2 != null)
			{
				GameObjectUtility.CreateObject(asset2, m_plaqueDummy.transform);
			}
		}
		if (!GameStaticVar.gamePlayer._0024ZEe(out var p5, out var _))
		{
			if (p5 == 13527)
			{
				m_matchBtn.SetActiveSafely(p2: false);
				m_coolDownObj.SetActiveSafely(p2: true);
				if (m_cooldownCoroutine != null)
				{
					StopCoroutine(m_cooldownCoroutine);
				}
				DateTime p7 = GameStaticVar.gamePlayer._0024Bfe();
				m_cooldownCoroutine = StartCoroutine(CoolDownEnumerator(p7));
			}
			else
			{
				m_matchBtnState.SetToUIStateExtra("Grey");
			}
		}
		else
		{
			m_matchBtnState.SetToUIStateExtra("Normal");
		}
		if (!p2)
		{
			m_mainState.SetToUIStateExtra("Show");
		}
	}

	public void CloseUI(Action p1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private IEnumerator CoolDownEnumerator(DateTime p1)
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		while (currServerTime < p1)
		{
			string arg = UIUtility.TimeSpanToStringMS(p1 - currServerTime);
			string p2 = string.Format(StringTableId.StringTableId_SBSectMatchCooldownTip.GetString(), arg);
			m_cooldownText.SetTextSafely(p2);
			yield return new WaitSeconds(1f);
			currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		}
		ShowUI(m_selfCurRank, p2: true);
	}

	private void OnMatchBtnClick()
	{
		if (ActionOnMatchBtnClick != null)
		{
			ActionOnMatchBtnClick();
		}
	}

	private void OnCloseBtnClick()
	{
		if (ActionOnCloseBtnClick != null)
		{
			ActionOnCloseBtnClick();
		}
	}
}
