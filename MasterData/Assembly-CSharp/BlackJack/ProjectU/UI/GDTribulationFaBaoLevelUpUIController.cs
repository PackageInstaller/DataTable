using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using FixMath.NET;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationFaBaoLevelUpUIController : UIControllerBase
{
	public Action actionOnBgBtnClick;

	private PropertiesId[] m_propIds = new PropertiesId[5]
	{
		PropertiesId.PropertiesId_HpMax_F,
		PropertiesId.PropertiesId_Attack_F,
		PropertiesId.PropertiesId_Spirit_F,
		PropertiesId.PropertiesId_PhysicDefend_F,
		PropertiesId.PropertiesId_MagicDefend_F
	};

	private Text[] m_propValuesText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./ShowEndButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgBtn;

	[AutoBind("./Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_quitBtn;

	[AutoBind("./Detail/TeamLevelGroup/BeforeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelBeforeText;

	[AutoBind("./Detail/TeamLevelGroup/AfterText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelAfterText;

	[AutoBind("./Detail/ShuXingGroup/QiXueItem/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemHP;

	[AutoBind("./Detail/ShuXingGroup/WuGongItem/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemAD;

	[AutoBind("./Detail/ShuXingGroup/FaGongItem/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemMag;

	[AutoBind("./Detail/ShuXingGroup/WuFangItem/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemDef;

	[AutoBind("./Detail/ShuXingGroup/FaFangItem/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemMD;

	[AutoBind("./Detail/TextGroup/CountTitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelUpDesc;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_propValuesText = new Text[5] { m_itemHP, m_itemAD, m_itemMag, m_itemDef, m_itemMD };
		m_bgBtn.AddClickListener(OnBgBtnClick);
		m_quitBtn.AddClickListener(OnBgBtnClick);
	}

	public void ShowUI(int _1, IFaBaoActor _1)
	{
		int num = _1._0024VjC();
		m_levelBeforeText.SetTextSafely(num - 1);
		m_levelAfterText.SetTextSafely(num);
		ShowProps(_1);
		string text = $"<color=#E31414>{(float)GDTribulationMainUtil.GetFabaoCharExtSlotRatio(_1) / 10000f:p0}</color>";
		m_levelUpDesc.SetTextSafely(StringTableId.StringTableId_GDFabaoLevelUpDesc.GetString() + text);
		m_mainState.SetToUIStateExtra("Show");
	}

	private void ShowProps(IFaBaoActor _1)
	{
		for (int i = 0; i < m_propIds.Length; i++)
		{
			PropertiesId propertiesId = m_propIds[i];
			Fix64 fix = _1._0024ubC(propertiesId);
			string propertyValueById = CharacterUtil.GetPropertyValueById((int)propertiesId, (int)(long)fix);
			m_propValuesText[i].SetTextSafely(propertyValueById);
		}
	}

	public void CloseUI(Action<bool> _1 = null)
	{
		if (m_mainState.CheckCurrentUIStatePlaying("Show"))
		{
			m_mainState.SetToUIStateExtra("ShowEnd", _1: false, _1: true, (bool flag) =>
			{
				if (flag)
				{
					_1?.Invoke(obj: false);
				}
			});
			return;
		}
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag)
			{
				_1?.Invoke(obj: true);
			}
		});
	}

	private void OnBgBtnClick()
	{
		actionOnBgBtnClick?.Invoke();
	}
}
