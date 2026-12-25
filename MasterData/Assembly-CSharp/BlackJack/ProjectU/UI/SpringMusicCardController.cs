using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SpringMusicCardController : EnhanceItem
{
	public enum eCardStyle
	{
		AniYellowAndLight,
		AniRedAndLight,
		UnSelected,
		UnSelectedLock,
		Gray,
		[Obsolete]
		LightYellow,
		[Obsolete]
		LightRed,
		[Obsolete]
		AniYellow,
		[Obsolete]
		AniRed
	}

	private bool m_isCenter;

	public Action<SpringMusicCardController, bool> OnSetSelectState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemButton;

	[AutoBind("./CircleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_circleGroup;

	[AutoBind("./ImageLock", AutoBindAttribute.InitState.Inactive, false)]
	public Image m_selectionLockIcon;

	[AutoBind("./Item/LevelGroup", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_evaluateStateGroup;

	[AutoBind("./Item/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	public bool IsCenter => m_isCenter;

	public ConfigDataMusicalSongInfo m_songInfo { get; private set; }

	public int m_bestScore { get; private set; }

	public MusicalEvaluateType m_evaluate { get; private set; }

	public bool m_isUnlock { get; private set; }

	public int m_dataIndex { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		gameObject.GetOrAddComponent<UDragEnhanceView>();
		HideSongEvaluateIcons();
	}

	public override void SetSelectState(bool p1)
	{
		if (m_isCenter != p1)
		{
			m_isCenter = p1;
			if (OnSetSelectState != null)
			{
				OnSetSelectState(this, m_isCenter);
			}
		}
	}

	public void SetCardClickListener(Action<UIControllerBase> p1)
	{
		SetButtonClickListener("m_itemButton", p1);
	}

	public void Inflate(int p1, ConfigDataMusicalSongInfo p2, int p3, MusicalEvaluateType p4, bool p5)
	{
		m_songInfo = p2;
		m_dataIndex = p1;
		m_bestScore = p3;
		m_evaluate = p4;
		m_isUnlock = p5;
		m_isCenter = false;
		m_txtName.SetTextSafely(ConfigDataUtils._0024Shb(m_songInfo.NameLocKey));
		RefreshCardStyle(m_songInfo.Difficulty, m_isUnlock, m_bestScore, m_evaluate);
	}

	public void RefreshCardStyle(MusicalDifficultyType p1, bool p2, int p3, MusicalEvaluateType p4)
	{
		m_bestScore = p3;
		m_evaluate = p4;
		RefreshCardStyle(p1, p2);
	}

	public void RefreshCardStyle(MusicalDifficultyType p1, bool p2)
	{
		m_isUnlock = p2;
		if (m_isCenter)
		{
			if (p2)
			{
				switch (p1)
				{
				case MusicalDifficultyType.MusicalDifficultyType_Easy:
					SetCardStyle(eCardStyle.AniYellowAndLight);
					break;
				case MusicalDifficultyType.MusicalDifficultyType_Hard:
					SetCardStyle(eCardStyle.AniRedAndLight);
					break;
				}
			}
			else
			{
				SetCardStyle(eCardStyle.Gray);
			}
		}
		else if (p2)
		{
			SetCardStyle(eCardStyle.UnSelected);
		}
		else
		{
			SetCardStyle(eCardStyle.UnSelectedLock);
		}
	}

	private void SetCardStyle(eCardStyle p1)
	{
		string p2 = p1.ToString();
		m_uiStateController.SetToUIStateExtra(p2);
		SetSongEvaluateIcon(m_bestScore > 0, m_evaluate);
	}

	private void SetSongEvaluateIcon(bool p1, MusicalEvaluateType p2)
	{
		if (p1)
		{
			switch (p2)
			{
			case MusicalEvaluateType.MusicalEvaluateType_Excellent:
				m_evaluateStateGroup.SetToUIStateExtra("Tianlai");
				break;
			case MusicalEvaluateType.MusicalEvaluateType_Perfect:
				m_evaluateStateGroup.SetToUIStateExtra("chuchen");
				break;
			case MusicalEvaluateType.MusicalEvaluateType_Miss:
			case MusicalEvaluateType.MusicalEvaluateType_Good:
				m_evaluateStateGroup.SetToUIStateExtra("shangke");
				break;
			}
			m_evaluateStateGroup.gameObject.SetActive(value: true);
		}
		else
		{
			HideSongEvaluateIcons();
		}
	}

	private void HideSongEvaluateIcons()
	{
		m_evaluateStateGroup.transform.Find("ImageR").gameObject.SetActive(value: false);
		m_evaluateStateGroup.transform.Find("ImageSR").gameObject.SetActive(value: false);
		m_evaluateStateGroup.transform.Find("ImageSSR").gameObject.SetActive(value: false);
		m_evaluateStateGroup.gameObject.SetActive(value: false);
	}
}
