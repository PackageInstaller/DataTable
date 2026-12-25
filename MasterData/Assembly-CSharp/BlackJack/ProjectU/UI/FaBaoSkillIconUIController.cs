using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoSkillIconUIController : UIControllerBase
{
	private IFaBaoActor m_faBaoActor;

	private ConfigDataSkillInfo m_skillInfo;

	private ConfigDataFaBaoSkillInfo m_faBaoSkillExt;

	public Action<ConfigDataFaBaoInfo> EventOnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./BG/GreyBG", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_greyBG;

	[AutoBind("./BG/NormalBG", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_normalBG;

	[AutoBind("./NumberGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	public static FaBaoSkillIconUIController CreateIcon(Transform p1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_faBaoSkillIconPrefab), p1, p3: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		return GameObjectUtility.AddControllerToGameObject<FaBaoSkillIconUIController>(gameObject);
	}

	public void ShowIcon(IFaBaoActor p1)
	{
		m_faBaoActor = p1;
		ConfigDataFaBaoInfo configDataFaBaoInfo = p1._0024Fqd();
		int p2 = ((p1._0024QOC() <= 0) ? 1 : p1._0024QOC());
		ConfigDataFaBaoLevelInfo levelInfo = configDataFaBaoInfo.GetLevelInfo(p2);
		m_skillInfo = levelInfo.SkillInfo;
		m_faBaoSkillExt = levelInfo.FaBaoSkillExt;
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClick);
	}

	private void ShowInternal()
	{
		m_normalBG.sprite = AssetUtility.GetSprite(m_skillInfo.Icon);
		m_greyBG.sprite = AssetUtility.GetSprite(m_skillInfo.Icon);
		m_text.text = m_faBaoSkillExt.SkillEnergyCost.ToString();
	}

	private void OnClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick(m_faBaoActor._0024Fqd());
		}
	}
}
