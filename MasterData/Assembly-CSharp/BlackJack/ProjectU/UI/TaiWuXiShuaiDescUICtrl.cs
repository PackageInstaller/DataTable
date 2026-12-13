using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiDescUICtrl : UIControllerBase
{
	public Action ActionOnClose;

	private PopWindowPositionAdjustComponent m_positionAdjust;

	private TaiWuXiShuaiCricketSpine m_cricketSpine;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_backgroundButton;

	[AutoBind("./DescPanel", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_descPanel;

	[AutoBind("./DescPanel/Detail/TopGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./DescPanel/Detail/TopGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_titleText;

	[AutoBind("./DescPanel/Detail/BGImages/Image1", AutoBindAttribute.InitState.NotInit, true)]
	private BlackJack.BJFramework.Runtime.UI.Gradient m_gradeGradient;

	[AutoBind("./DescPanel/Detail/BGImages/Image1", AutoBindAttribute.InitState.NotInit, true)]
	private Shadow m_gradeShadow;

	[AutoBind("./DescPanel/Detail/TopGroup/Item/Detail/Quality", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_qualityState;

	[AutoBind("./DescPanel/Detail/TopGroup/Item/Detail/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_spineParent;

	[AutoBind("./DescPanel/Detail/DescGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText;

	[AutoBind("./DescPanel/Detail/PropertyGroup/Item1/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_hpText;

	[AutoBind("./DescPanel/Detail/PropertyGroup/Item4/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_vigorText;

	[AutoBind("./DescPanel/Detail/PropertyGroup/Item3/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_biteText;

	[AutoBind("./DescPanel/Detail/PropertyGroup/Item2/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_spText;

	[AutoBind("./DescPanel/Detail/PropertyGroup/Item5/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_strengthText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backgroundButton.onClick.AddListener(OnBackgroundButtonClick);
		m_positionAdjust = m_descPanel.gameObject.AddComponent<PopWindowPositionAdjustComponent>();
		m_positionAdjust.Init(new Vector2(0f, 1f));
	}

	public override void Clear()
	{
		m_backgroundButton.onClick.RemoveListener(OnBackgroundButtonClick);
		ActionOnClose = null;
		base.Clear();
	}

	public void DeSpawnSpine()
	{
		if (!(m_cricketSpine == null))
		{
			TaiWuXiShuaiUIUtility.SpawnOrDeSpawnCricketSpine(null, m_cricketSpine.transform);
			m_cricketSpine = null;
		}
	}

	public void Show(TaiWuXiShuaiCricketInfo _1, GameObject _1)
	{
		if (_1 != null)
		{
			if ((object)m_cricketSpine == null)
			{
				m_cricketSpine = TaiWuXiShuaiUIUtility.SpawnOrDeSpawnCricketSpine(m_spineParent);
			}
			m_nameText.text = TaiWuXiShuaiUIUtility.GetCricketName(_1);
			SetGradeInfo(_1.Grade);
			m_qualityState.SetToUIStateExtra(TaiWuXiShuaiUIUtility.GetCricketQualityStateName(_1.Grade));
			m_descText.text = GetCricketPoemText(_1);
			if (m_cricketSpine.SetData(_1))
			{
				m_cricketSpine.PlayIdle();
			}
			if (TaiWuXiShuaiHelper.Instance._0024PJc(_1, out var _2, out var _))
			{
				SetPropertyValues(_2.Core);
			}
			else
			{
				SetPropertyValues(null);
			}
			Canvas.ForceUpdateCanvases();
			if (_1 != null)
			{
				m_positionAdjust.AdjustPosition(_1);
			}
		}
	}

	private void SetPropertyValues(TaiWuXiShuaiBattleCore? _1)
	{
		m_hpText.text = (_1.HasValue ? _1.Value.Hp.ToString() : "-");
		m_vigorText.text = (_1.HasValue ? _1.Value.Vigor.ToString() : "-");
		m_biteText.text = (_1.HasValue ? _1.Value.Bite.ToString() : "-");
		m_spText.text = (_1.HasValue ? _1.Value.Sp.ToString() : "-");
		m_strengthText.text = (_1.HasValue ? _1.Value.Strength.ToString() : "-");
	}

	private void SetGradeInfo(int _1)
	{
		ConfigDataTaiWuXiShuaiIGradeInfo configDataTaiWuXiShuaiIGradeInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiIGradeInfo(_1);
		m_titleText.text = ((configDataTaiWuXiShuaiIGradeInfo == null) ? string.Empty : configDataTaiWuXiShuaiIGradeInfo.GradeName);
		SetGradeColor((configDataTaiWuXiShuaiIGradeInfo == null) ? string.Empty : configDataTaiWuXiShuaiIGradeInfo.DisplayColor);
	}

	private void SetGradeColor(string _1)
	{
		Color color = (TryParseColor(_1, out var _2) ? _2 : Color.white);
		m_titleText.color = color;
	}

	private static bool TryParseColor(string _1, out Color _1)
	{
		_1 = Color.white;
		if (string.IsNullOrEmpty(_1))
		{
			return false;
		}
		return ColorUtility.TryParseHtmlString((_1.get_Chars(0) == '#') ? _1 : ("#" + _1), out _1);
	}

	private static string GetCricketPoemText(TaiWuXiShuaiCricketInfo _1)
	{
		if (_1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal)
		{
			ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(_1.PartId);
			if (configDataTaiWuXiShuaiCricketPartInfo != null)
			{
				return configDataTaiWuXiShuaiCricketPartInfo.PoemText;
			}
			return string.Empty;
		}
		if (_1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor)
		{
			ConfigDataTaiWuXiShuaiTrueColorCricketInfo configDataTaiWuXiShuaiTrueColorCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(_1.SpecialId);
			if (configDataTaiWuXiShuaiTrueColorCricketInfo != null)
			{
				return configDataTaiWuXiShuaiTrueColorCricketInfo.PoemText;
			}
			return string.Empty;
		}
		ConfigDataTaiWuXiShuaiRareCricketInfo configDataTaiWuXiShuaiRareCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(_1.SpecialId);
		if (configDataTaiWuXiShuaiRareCricketInfo != null)
		{
			return configDataTaiWuXiShuaiRareCricketInfo.PoemText;
		}
		return string.Empty;
	}

	private void OnBackgroundButtonClick()
	{
		ActionOnClose?.Invoke();
	}
}
