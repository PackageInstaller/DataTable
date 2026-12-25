using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameUICutInUIController : UIControllerBase
{
	public ConfigDataTearlessGateFaBaoFacultyInfo m_faBaoConf;

	private SpineActor m_faBaoSpine;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_panelState;

	[AutoBind("./Root/BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_blackBGButton;

	[AutoBind("./Root/SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_spineDummy;

	[AutoBind("./Root/NameGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_nameGroup;

	[AutoBind("./Root/NameGroup/PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_propertyImage;

	[AutoBind("./Root/NameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text;

	[AutoBind("./Root/NameGroup/PropertyImage/FireImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_fireImage;

	public void Show(ConfigDataTearlessGateFaBaoFacultyInfo p1, Action p2 = null)
	{
		m_faBaoConf = p1;
		m_panelState.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			if (p2 != null)
			{
				p2();
			}
		});
		m_text.text = ConfigDataUtils._0024Shb(p1.NameStrKey);
		m_fireImage.SetActiveSafely(p2: false);
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)m_faBaoConf.ActorSign);
		if (configDataActorSignInfo != null && m_faBaoConf.ActorSign != ActorSign.ActorSign_None)
		{
			m_fireImage.SetActiveSafely(p2: true);
			m_fireImage.sprite = AssetUtility.GetSprite(configDataActorSignInfo.SmallRectIconPath);
			UIUtility.SetWeakComp(m_fireImage.gameObject);
		}
		CreateFaBaoSpine();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void CreateFaBaoSpine()
	{
		ClearFaoBaoActor();
		m_faBaoSpine = FaBaoUtility.CreateSpine(m_faBaoConf.Spine, m_spineDummy.gameObject);
	}

	private void ClearFaoBaoActor()
	{
		if (m_faBaoSpine != null)
		{
			GameObject obj = m_faBaoSpine.gameObject;
			UnityEngine.Object.Destroy(m_faBaoSpine);
			UnityEngine.Object.DestroyImmediate(obj);
		}
		m_faBaoSpine = null;
	}
}
