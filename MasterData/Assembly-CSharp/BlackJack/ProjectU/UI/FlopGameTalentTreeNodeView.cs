using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameTalentTreeNodeView : UIControllerBase
{
	public int FacultyId;

	public ConfigDataTearlessGateFacultyInfo FacultyCfg;

	public bool m_isPlayingActiveEffect;

	public Action<bool> m_onPlayingActiveEffectFinished;

	public Transform BottomLine;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnMain;

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelStateCtrl;

	[AutoBind("./Centerimage/LowLevelFrameBGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lowLevelStateFrameStateCtrl;

	[AutoBind("./Centerimage/HighLevelFrameBGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_highLevelStateFrameStateCtrl;

	[AutoBind("./Centerimage/SpecialFrameBGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_specialLevelStateFrameStateCtrl;

	[AutoBind("./Centerimage/EffectPattern/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgIcon;

	[AutoBind("./AmountGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLevel;

	[AutoBind("./EffectGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_effectGroup;

	[AutoBind("./RedPoint", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_redPoint;

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[FlopGameTalentTreeNodeView] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[FlopGameTalentTreeNodeView] {p1}");
		}
	}

	public static void LogWarning(string p1)
	{
		Debug.LogWarning($"[FlopGameTalentTreeNodeView] {p1}");
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[FlopGameTalentTreeNodeView] {p1}");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetLevelText(string.Empty, string.Empty);
	}

	public void InitData(ConfigDataTearlessGateFacultyInfo p1)
	{
		FacultyId = p1?.ID ?? 0;
		FacultyCfg = p1;
		m_isPlayingActiveEffect = false;
		m_onPlayingActiveEffectFinished = null;
	}

	public void SetNodeViewClickListener(Action<UIControllerBase> p1)
	{
		SetButtonClickListener("m_btnMain", p1);
	}

	public void Refresh(bool p1)
	{
		int num = GameStaticVar.gamePlayer._0024Jde(FacultyId);
		int num2 = GameStaticVar.gamePlayer._0024NeD(FacultyCfg);
		ConfigDataTearlessGateFacultyLevelInfo levelCfg = FacultyCfg.GetLevelCfg(num);
		ConfigDataTearlessGateFacultyLevelInfo levelCfg2 = FacultyCfg.GetLevelCfg(num + 1);
		if (FacultyCfg.LevelConfs.IsNullOrEmpty())
		{
			LogError($"FacultyId '{FacultyId}' Not exist level configs!");
		}
		bool flag = GameStaticVar.gamePlayer._0024oeD(levelCfg2);
		bool flag2 = (num > 0) | flag;
		SetIcon(FacultyCfg.Icon);
		SetLevelText(num.ToString(), num2.ToString());
		SetLevelStyle(levelCfg, flag2);
		SetState(p1, flag2);
		SetBottomLineHighlight(flag2);
		RefreshRedPoint();
	}

	public void SetLevelText(string p1, string p2)
	{
		m_txtLevel.SetTextSafely($"{p1}/{p2}");
	}

	public void SetIcon(string p1)
	{
		Sprite sprite = AssetUtility.GetSprite(p1);
		m_imgIcon.SetSpriteSafely(sprite);
		if (sprite != null)
		{
			m_imgIcon.preserveAspect = true;
			m_imgIcon.SetNativeSize();
		}
	}

	public void SetState(bool p1, bool p2)
	{
		string stateName;
		if (p2)
		{
			stateName = (p1 ? "Selected" : "Unselected");
		}
		else
		{
			stateName = (p1 ? "Selected&Lock" : "Lock");
		}
		if (m_isPlayingActiveEffect)
		{
			m_onPlayingActiveEffectFinished = (bool flag) =>
			{
				m_stateCtrl.SetToUIStateExtra(stateName);
			};
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra(stateName);
		}
	}

	public void SetLevelStyle(ConfigDataTearlessGateFacultyLevelInfo p1, bool p2)
	{
		string text = "LowLevel";
		if (p1 != null && !string.IsNullOrEmpty(p1.ItemStateName))
		{
			text = p1.ItemStateName;
		}
		m_levelStateCtrl.SetToUIStateExtra(text);
		switch (text)
		{
		case "LowLevel":
			m_lowLevelStateFrameStateCtrl.SetToUIStateExtra(p2 ? "Unlock" : "Lock", p2: false, p3: false);
			break;
		case "HighLevel":
			m_highLevelStateFrameStateCtrl.SetToUIStateExtra(p2 ? "Unlock" : "Lock", p2: false, p3: false);
			break;
		case "Special":
			m_specialLevelStateFrameStateCtrl.SetToUIStateExtra(p2 ? "Unlock" : "Lock", p2: false, p3: false);
			break;
		}
	}

	public void SetBottomLineHighlight(bool p1)
	{
		if (!BottomLine)
		{
			return;
		}
		Transform transform = BottomLine.Find("Image");
		if ((bool)transform)
		{
			transform.SetActiveSafely(p1);
			Image component = transform.GetComponent<Image>();
			if ((bool)component && component.type == Image.Type.Filled)
			{
				component.fillAmount = (p1 ? 1f : 0f);
			}
		}
	}

	public void PlayActiveEffect()
	{
		m_isPlayingActiveEffect = true;
		m_stateCtrl.SetToUIStateExtra("Active", p2: false, p3: true, (bool p1) =>
		{
			m_isPlayingActiveEffect = false;
			if (m_onPlayingActiveEffectFinished != null)
			{
				m_onPlayingActiveEffectFinished(p1);
				m_onPlayingActiveEffectFinished = null;
			}
		});
	}

	public void RefreshRedPoint()
	{
		if ((bool)m_redPoint)
		{
			bool p = FlopGameTalentTreeHelper.HasTalentTreeNodeRedPoint(FacultyCfg);
			m_redPoint.SetActiveSafely(p);
		}
	}
}
