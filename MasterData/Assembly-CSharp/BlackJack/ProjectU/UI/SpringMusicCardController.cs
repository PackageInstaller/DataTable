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

	public override void SetSelectState(bool _1)
	{
		if (m_isCenter != _1)
		{
			m_isCenter = _1;
			if (OnSetSelectState != null)
			{
				OnSetSelectState(this, m_isCenter);
			}
		}
	}

	public void SetCardClickListener(Action<UIControllerBase> _1)
	{
		SetButtonClickListener("m_itemButton", _1);
	}

	public void Inflate(int _1, ConfigDataMusicalSongInfo _1, int _1, MusicalEvaluateType _1, bool _1)
	{
		m_songInfo = _1;
		m_dataIndex = _1;
		m_bestScore = _1;
		m_evaluate = _1;
		m_isUnlock = _1;
		m_isCenter = false;
		m_txtName.SetTextSafely(ConfigDataUtils._0024MGb(m_songInfo.NameLocKey));
		RefreshCardStyle(m_songInfo.Difficulty, m_isUnlock, m_bestScore, m_evaluate);
	}

	public void RefreshCardStyle(MusicalDifficultyType _1, bool _1, int _1, MusicalEvaluateType _1)
	{
		m_bestScore = _1;
		m_evaluate = _1;
		RefreshCardStyle(_1, _1);
	}

	public void RefreshCardStyle(MusicalDifficultyType _1, bool _1)
	{
		m_isUnlock = _1;
		if (m_isCenter)
		{
			if (_1)
			{
				switch (_1)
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
		else if (_1)
		{
			SetCardStyle(eCardStyle.UnSelected);
		}
		else
		{
			SetCardStyle(eCardStyle.UnSelectedLock);
		}
	}

	private void SetCardStyle(eCardStyle _1)
	{
		string text = _1.ToString();
		m_uiStateController.SetToUIStateExtra(text);
		SetSongEvaluateIcon(m_bestScore > 0, m_evaluate);
	}

	private void SetSongEvaluateIcon(bool _1, MusicalEvaluateType _1)
	{
		if (_1)
		{
			switch (_1)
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
