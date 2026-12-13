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

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[FlopGameTalentTreeNodeView] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[FlopGameTalentTreeNodeView] {_1}");
		}
	}

	public static void LogWarning(string _1)
	{
		Debug.LogWarning($"[FlopGameTalentTreeNodeView] {_1}");
	}

	public static void LogError(string _1)
	{
		Debug.LogError($"[FlopGameTalentTreeNodeView] {_1}");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetLevelText(string.Empty, string.Empty);
	}

	public void InitData(ConfigDataTearlessGateFacultyInfo _1)
	{
		FacultyId = _1?.ID ?? 0;
		FacultyCfg = _1;
		m_isPlayingActiveEffect = false;
		m_onPlayingActiveEffectFinished = null;
	}

	public void SetNodeViewClickListener(Action<UIControllerBase> _1)
	{
		SetButtonClickListener("m_btnMain", _1);
	}

	public void Refresh(bool _1)
	{
		int num = GameStaticVar.gamePlayer._0024qWD(FacultyId);
		int num2 = GameStaticVar.gamePlayer._0024BYd(FacultyCfg);
		ConfigDataTearlessGateFacultyLevelInfo levelCfg = FacultyCfg.GetLevelCfg(num);
		ConfigDataTearlessGateFacultyLevelInfo levelCfg2 = FacultyCfg.GetLevelCfg(num + 1);
		if (FacultyCfg.LevelConfs.IsNullOrEmpty())
		{
			LogError($"FacultyId '{FacultyId}' Not exist level configs!");
		}
		bool flag = GameStaticVar.gamePlayer._0024cYd(levelCfg2);
		bool flag2 = (num > 0) | flag;
		SetIcon(FacultyCfg.Icon);
		SetLevelText(num.ToString(), num2.ToString());
		SetLevelStyle(levelCfg, flag2);
		SetState(_1, flag2);
		SetBottomLineHighlight(flag2);
		RefreshRedPoint();
	}

	public void SetLevelText(string _1, string _1)
	{
		m_txtLevel.SetTextSafely($"{_1}/{_1}");
	}

	public void SetIcon(string _1)
	{
		Sprite sprite = AssetUtility.GetSprite(_1);
		m_imgIcon.SetSpriteSafely(sprite);
		if (sprite != null)
		{
			m_imgIcon.preserveAspect = true;
			m_imgIcon.SetNativeSize();
		}
	}

	public void SetState(bool _1, bool _1)
	{
		string stateName;
		if (_1)
		{
			stateName = (_1 ? "Selected" : "Unselected");
		}
		else
		{
			stateName = (_1 ? "Selected&Lock" : "Lock");
		}
		if (m_isPlayingActiveEffect)
		{
			m_onPlayingActiveEffectFinished = delegate
			{
				m_stateCtrl.SetToUIStateExtra(stateName);
			};
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra(stateName);
		}
	}

	public void SetLevelStyle(ConfigDataTearlessGateFacultyLevelInfo _1, bool _1)
	{
		string text = "LowLevel";
		if (_1 != null && !string.IsNullOrEmpty(_1.ItemStateName))
		{
			text = _1.ItemStateName;
		}
		m_levelStateCtrl.SetToUIStateExtra(text);
		switch (text)
		{
		case "LowLevel":
			m_lowLevelStateFrameStateCtrl.SetToUIStateExtra(_1 ? "Unlock" : "Lock", false, false);
			break;
		case "HighLevel":
			m_highLevelStateFrameStateCtrl.SetToUIStateExtra(_1 ? "Unlock" : "Lock", false, false);
			break;
		case "Special":
			m_specialLevelStateFrameStateCtrl.SetToUIStateExtra(_1 ? "Unlock" : "Lock", false, false);
			break;
		}
	}

	public void SetBottomLineHighlight(bool _1)
	{
		if (!BottomLine)
		{
			return;
		}
		Transform transform = BottomLine.Find("Image");
		if ((bool)transform)
		{
			transform.SetActiveSafely(_1);
			Image component = transform.GetComponent<Image>();
			if ((bool)component && component.type == Image.Type.Filled)
			{
				component.fillAmount = (_1 ? 1f : 0f);
			}
		}
	}

	public void PlayActiveEffect()
	{
		m_isPlayingActiveEffect = true;
		m_stateCtrl.SetToUIStateExtra("Active", _1: false, _1: true, (bool obj) =>
		{
			m_isPlayingActiveEffect = false;
			if (m_onPlayingActiveEffectFinished != null)
			{
				m_onPlayingActiveEffectFinished(obj);
				m_onPlayingActiveEffectFinished = null;
			}
		});
	}

	public void RefreshRedPoint()
	{
		if ((bool)m_redPoint)
		{
			bool flag = FlopGameTalentTreeHelper.HasTalentTreeNodeRedPoint(FacultyCfg);
			m_redPoint.SetActiveSafely(flag);
		}
	}
}
